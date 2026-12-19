using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Modifiers.Game.Assailant;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Neutral;

namespace TouMarmo.Modules.BallisticShield;

public enum GuessShotKind : byte { Assassin, Vigilante, Doomsayer }

public static class BallisticShieldRuntime
{
    private static int meeting, nextRequest;
    private static readonly HashSet<(byte, int)> received = new(), applied = new();
    private static readonly HashSet<(byte, byte)> doomTargets = new();
    private static readonly HashSet<byte> pending = new();
    public static bool CanArm(PlayerControl owner) => MarmoSession.GameActive && MeetingHud.Instance && MarmoSession.Alive(owner) &&
        MeetingHud.Instance.state is MeetingHud.MeetingStates.NotVoted or MeetingHud.MeetingStates.Voted &&
        owner.GetModifier<BallisticShieldModifier>() is { State.Used: false };
    public static bool IsProtected(PlayerControl target) => MarmoSession.GameActive && MeetingHud.Instance && MarmoSession.Alive(target) &&
        target.GetModifier<BallisticShieldModifier>() is { State.Active: true };
    private static bool CanShoot(PlayerControl shooter, PlayerControl target, GuessShotKind kind) => kind switch
    {
        GuessShotKind.Assassin => shooter.GetModifier<AssassinModifier>() is { maxKills: > 0 },
        GuessShotKind.Vigilante => shooter.Data.Role is VigilanteRole { MaxKills: > 0 },
        GuessShotKind.Doomsayer => shooter.Data.Role is DoomsayerRole && !doomTargets.Contains((shooter.PlayerId, target.PlayerId)),
        _ => false
    };
    // Intercept the selected target before incorrect-guess/self-kill handling.
    // Returning true never sends a murder RPC, even for an exhausted shooter.
    public static bool TryBlockGuess(PlayerControl shooter, PlayerControl target, GuessShotKind kind)
    {
        // Reserve the pending shot until the host replies; otherwise a fast
        // second guess at an unshielded target could spend that same last shot.
        if (pending.Contains(shooter.PlayerId)) return true;
        if (!IsProtected(target) || !MarmoSession.Alive(shooter) || shooter == target) return false;
        if (!shooter.AmOwner || !CanShoot(shooter, target, kind)) return true;
        pending.Add(shooter.PlayerId);
        RpcBlockRequest(shooter, target.PlayerId, meeting, ++nextRequest, (byte)kind);
        return true;
    }
    [MethodRpc(4904, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcArmRequest(PlayerControl owner)
    {
        if (MarmoSession.IsHost && CanArm(owner)) RpcArmed(PlayerControl.LocalPlayer, owner.PlayerId, meeting);
    }
    [MethodRpc(4905, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcArmed(PlayerControl host, byte ownerId, int epoch)
    {
        if (!host || !host.IsHost() || !MarmoSession.GameActive || epoch < meeting || epoch > meeting + 1) return;
        var shield = MarmoSession.Player(ownerId)?.GetModifier<BallisticShieldModifier>();
        if (shield == null) return;
        if (epoch == meeting)
        {
            if (!MeetingHud.Instance || MeetingHud.Instance.state is MeetingHud.MeetingStates.Results or MeetingHud.MeetingStates.Proceeding) return;
            shield.State.ArmForMeeting();
        }
        else shield.State.Arm(); // Waiting peer activates it in its StartMeetingEvent.
    }
    [MethodRpc(4906, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcBlockRequest(PlayerControl shooter, byte targetId, int epoch, int request, byte kind)
    {
        if (!MarmoSession.IsHost || epoch != meeting || !shooter || !received.Add((shooter.PlayerId, request))) return;
        var target = MarmoSession.Player(targetId);
        var blocked = target && MarmoSession.GameActive && MarmoSession.Alive(shooter) && shooter != target &&
            IsProtected(target!) && CanShoot(shooter, target!, (GuessShotKind)kind) &&
            MeetingHud.Instance!.state is MeetingHud.MeetingStates.NotVoted or MeetingHud.MeetingStates.Voted;
        RpcDecision(PlayerControl.LocalPlayer, shooter.PlayerId, targetId, epoch, request, kind, blocked);
    }
    [MethodRpc(4907, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcDecision(PlayerControl host, byte shooterId, byte targetId, int epoch, int request, byte kind, bool blocked)
    {
        if (!host || !host.IsHost() || epoch != meeting || !MarmoSession.GameActive || !applied.Add((shooterId, request))) return;
        pending.Remove(shooterId);
        if (!blocked) return;
        var shooter = MarmoSession.Player(shooterId);
        var target = MarmoSession.Player(targetId);
        if (!shooter || !target) return;
        switch ((GuessShotKind)kind)
        {
            case GuessShotKind.Assassin:
                if (shooter!.GetModifier<AssassinModifier>() is not { } assassin) return;
                assassin.maxKills = Math.Max(0, assassin.maxKills - 1);
                if (shooter!.AmOwner) assassin.OnBallisticShieldBlock();
                break;
            case GuessShotKind.Vigilante:
                if (shooter!.Data.Role is not VigilanteRole vigilante) return;
                vigilante.MaxKills = Math.Max(0, vigilante.MaxKills - 1);
                if (shooter!.AmOwner) vigilante.OnBallisticShieldBlock();
                break;
            case GuessShotKind.Doomsayer:
                if (shooter!.Data.Role is not DoomsayerRole doom) return;
                doomTargets.Add((shooterId, targetId));
                if (shooter!.AmOwner) doom.OnBallisticShieldBlock(targetId);
                break;
            default: return;
        }
        // Only these two local recipients get feedback; no public/team chat,
        // death event, guess result, shield marker or kill animation is emitted.
        BallisticShieldFeedback.Blocked(shooter!, target!);
    }
    [RegisterEvent(-100000)] public static void Start(StartMeetingEvent e)
    {
        meeting++; received.Clear(); applied.Clear(); doomTargets.Clear(); pending.Clear();
        foreach (var player in PlayerControl.AllPlayerControls)
            ShieldForLifecycle(player)?.State.BeginMeeting();
    }
    [RegisterEvent] public static void VotingEnded(VotingCompleteEvent e) => FinishMeeting();
    [RegisterEvent] public static void MeetingEnded(EndMeetingEvent e) => FinishMeeting();
    [RegisterEvent(1000001)] public static void Round(RoundStartEvent e)
    {
        if (e.TriggeredByIntro) { Clear(); return; }
        FinishMeeting(); pending.Clear();
    }
    private static void FinishMeeting()
    {
        foreach (var player in PlayerControl.AllPlayerControls)
            ShieldForLifecycle(player)?.State.EndMeeting();
        BallisticShieldFeedback.Clear();
    }
    private static BallisticShieldModifier? ShieldForLifecycle(PlayerControl player) =>
        player && player.TryGetComponent<ModifierComponent>(out var component)
            ? component.GetModifier<BallisticShieldModifier>() : null;
    public static void Clear()
    {
        FinishMeeting();
        foreach (var player in PlayerControl.AllPlayerControls)
            ShieldForLifecycle(player)?.State.Expire();
        meeting = nextRequest = 0; received.Clear(); applied.Clear(); doomTargets.Clear(); pending.Clear();
    }
    [RegisterEvent] public static void End(GameEndEvent e) => Clear();
}
