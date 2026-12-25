using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Roles;
using HarmonyLib;
using UnityEngine;

namespace TouMarmo.Modules;
public static class SupportRoleRuntime
{
    private sealed class State
    {
        public readonly LoanLedger Loans = new();
        public float ReadyAt;
    }

    private sealed class TuneUp(PlayerControl recipient, float amount, float duration)
    {
        private readonly RoleBehaviour role = recipient.Data.Role;
        private readonly float startedAt = Time.time;
        private float applied;

        public bool Tick(float now)
        {
            if (!MarmoSession.Alive(recipient) || recipient.Data.Role != role) return false;
            float total = amount * Math.Clamp((now - startedAt) / duration, 0f, 1f);
            if (total > applied)
            {
                CooldownSupport.Reduce(recipient, total - applied, false);
                applied = total;
            }
            return total < amount;
        }
    }

    private static readonly Dictionary<byte, State> owners = new();
    private static readonly List<TuneUp> tuneUps = new();
    private static readonly Dictionary<byte, int> acceptedSequences = new();
    private static readonly Dictionary<byte, int> collectedRounds = new();
    private static readonly Dictionary<byte, int> overtimeMeetings = new();
    private static readonly Dictionary<byte, int> overtimeAwardedRound = new();
    private static readonly HashSet<byte> aliveAtMeeting = new();
    private static readonly HashSet<byte> overtimeAtMeeting = new();
    private static int nextSequence;
    private static int resetToken;
    private static int epoch;
    private static int meetingsSeen;
    private static bool roundClosed;
    private static bool localRoundReady;
    public static bool RoundClosed => roundClosed;
    public static int OvertimeMeetings(byte id) => overtimeMeetings.GetValueOrDefault(id);
    private static int lastMeeting = int.MinValue;
    public static MechanicOptions Mechanic => OptionGroupSingleton<MechanicOptions>.Instance;
    public static LoanSharkOptions Loan => OptionGroupSingleton<LoanSharkOptions>.Instance;
    public static int LoanRequired => DynamicRequirements.Effective(Loan.Required.Value);
    private static State For(byte owner)
    {
        if (!owners.TryGetValue(owner, out var state)) owners[owner] = state = new();
        return state;
    }
    public static float Remaining(PlayerControl player) =>
        owners.TryGetValue(player.PlayerId, out var state) ? Math.Max(0, state.ReadyAt - Time.time) : 0;
    public static int Points(byte player) => owners.TryGetValue(player, out var state) ? state.Loans.Points : 0;
    public static bool LoanAvailable(byte owner, byte target) => !owners.TryGetValue(owner, out var state) || !state.Loans.Used(target);
    public static void ResetOwner(byte id) => owners.Remove(id);
    public static void Clear()
    {
        owners.Clear();
        tuneUps.Clear();
        acceptedSequences.Clear();
        collectedRounds.Clear();
        overtimeMeetings.Clear();
        overtimeAwardedRound.Clear();
        aliveAtMeeting.Clear();
        overtimeAtMeeting.Clear();
        nextSequence = epoch = meetingsSeen = resetToken = 0;
        roundClosed = false;
        localRoundReady = false;
        lastMeeting = int.MinValue;
    }
    public static void ReduceCooldown(PlayerControl player, float seconds)
    {
        if (owners.TryGetValue(player.PlayerId, out var state))
            state.ReadyAt = OvertimeRules.ReduceDeadline(state.ReadyAt, Time.time, seconds);
    }
    private static bool ValidRole(PlayerControl player) => player.Data.Role is MechanicRole or LoanSharkRole;
    public static bool CanTarget(PlayerControl owner, PlayerControl? target)
    {
        if (DelayedRoleActions.Active(owner) || roundClosed || !MarmoSession.InRound || MeetingHud.Instance || ExileController.Instance ||
            !MarmoSession.Alive(owner) || !ValidRole(owner) || !owner.moveable || owner.inVent ||
            !MarmoSession.Alive(target) || owner == target || target!.inVent || Remaining(owner) > 0) return false;
        if (owner.Data.Role is LoanSharkRole && (!LoanAvailable(owner.PlayerId, target.PlayerId) || Points(owner.PlayerId) >= LoanRequired)) return false;
        // Match the native targeting ray used by GetClosestLivingPlayer.
        // Furas uses a wider circle cast for movement and can reject a valid target beside a wall.
        var position = owner.GetTruePosition();
        var delta = target.GetTruePosition() - position;
        return delta.magnitude <= owner.Data.Role.GetAbilityDistance() &&
            !PhysicsHelpers.AnyNonTriggersBetween(position, delta.normalized, delta.magnitude, Constants.ShipAndObjectsMask);
    }
    public static void Use(PlayerControl owner, PlayerControl target) => RpcRequest(owner, target.PlayerId, epoch);

    [MethodRpc(4960, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcRequest(PlayerControl owner, byte target, int round)
    {
        if (!MarmoSession.IsHost || round != epoch || !CanTarget(owner, MarmoSession.Player(target))) return;
        bool loan = owner.Data.Role is LoanSharkRole;
        DelayedRoleActions.Request(owner, loan ? DelayedRoleActions.Loan : DelayedRoleActions.TuneUp, target,
            loan ? Loan.Delay.Value : Mechanic.Delay.Value);
    }

    public static bool CanFinish(PlayerControl owner, byte target, bool loan) =>
        !roundClosed && MarmoSession.InRound && !MeetingHud.Instance && !ExileController.Instance &&
        MarmoSession.Alive(owner) && MarmoSession.Alive(MarmoSession.Player(target)) &&
        (loan ? owner.Data.Role is LoanSharkRole && LoanAvailable(owner.PlayerId,target) && Points(owner.PlayerId)<LoanRequired
              : owner.Data.Role is MechanicRole) && Remaining(owner)<=0;

    public static void Complete(PlayerControl owner, byte target, bool loan)
    {
        if (!MarmoSession.IsHost || !CanFinish(owner,target,loan)) return;
        RpcAccepted(PlayerControl.LocalPlayer, owner.PlayerId, target, ++nextSequence, epoch, loan);
    }

    [MethodRpc(4961, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcAccepted(PlayerControl host, byte source, byte target, int sequence, int round, bool loan)
    {
        // The host already validated distance, alive status and round state.
        // Apply its accepted decision even if a peer opened the meeting first.
        if (!host || !host.IsHost() || round != epoch || source == target || sequence <= 0) return;
        // A later host must continue the room-wide confirmation sequence
        // even if this peer has already observed a source role change.
        nextSequence = Math.Max(nextSequence, sequence);
        var owner = MarmoSession.Player(source);
        var recipient = MarmoSession.Player(target);
        if (!owner || !owner!.Data || (loan ? owner.Data.Role is not LoanSharkRole : owner.Data.Role is not MechanicRole)) return;
        var state = For(source);
        if (sequence <= acceptedSequences.GetValueOrDefault(source)) return;
        if (loan && !state.Loans.Issue(source, target)) return;
        acceptedSequences[source] = sequence;
        state.ReadyAt = Time.time + (loan ? Loan.Cooldown.Value : Mechanic.Cooldown.Value);
        if (!recipient || !recipient!.Data) return;
        bool tuneUpStarted = !loan && !roundClosed && !MeetingHud.Instance && !ExileController.Instance &&
            MarmoSession.Alive(recipient);
        if (tuneUpStarted)
        {
            tuneUps.Add(new TuneUp(recipient, Mechanic.Reduction.Value, Mechanic.ReductionDuration.Value));
        }
        EchoRuntime.Record(owner, recipient);
        if ((loan || tuneUpStarted) && PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.PlayerId == target)
            MarmoSession.Notify(loan ? "You received a loan! Move faster until the meeting." : "Your ability cooldowns are recovering faster!");
    }

    public static bool HasLoan(byte owner,byte target)=>!roundClosed&&owners.TryGetValue(owner,out var state)&&state.Loans.Pending(target);

    public static float Speed(PlayerControl player)
    {
        if (roundClosed || !MarmoSession.Alive(player) || MeetingHud.Instance || ExileController.Instance) return 1f;
        foreach (var (id, state) in owners)
        {
            if (!state.Loans.Pending(player.PlayerId)) continue;
            var owner = MarmoSession.Player(id);
            if (MarmoSession.Alive(owner) && owner!.Data.Role is LoanSharkRole)
                return 1f + Loan.SpeedBonus.Value / 100f;
        }
        return 1f;
    }

    [RegisterEvent(100000)]
    public static void Meeting(StartMeetingEvent e)
    {
        int meeting = e.MeetingHud.GetInstanceID();
        if (lastMeeting == meeting) return;
        lastMeeting = meeting;
        tuneUps.Clear();
        meetingsSeen++;
        localRoundReady = false;
        // The host alone advances the shared round. A client can finish the
        // exile/spawn transition earlier; its local event must not reopen it.
        roundClosed = epoch < meetingsSeen;
        aliveAtMeeting.Clear();
        overtimeAtMeeting.Clear();
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (!MarmoSession.Alive(player)) continue;
            aliveAtMeeting.Add(player.PlayerId);
            if (player.GetModifier<OvertimeModifier>() != null) overtimeAtMeeting.Add(player.PlayerId);
        }
        if (!MarmoSession.IsHost) return;
        roundClosed = true;
        CollectMeeting();
    }

    private static void CollectMeeting()
    {
        if (!MarmoSession.IsHost) return;
        foreach (var (id, state) in owners.ToArray())
        {
            var owner = MarmoSession.Player(id);
            if (!aliveAtMeeting.Contains(id) || !MarmoSession.Alive(owner) || owner!.Data.Role is not LoanSharkRole ||
                state.Loans.PendingCount == 0 || collectedRounds.GetValueOrDefault(id, -1) >= epoch) continue;
            var total = state.Loans.Collect(aliveAtMeeting.Contains);
            RpcCollected(PlayerControl.LocalPlayer, id, total, epoch);
        }
        foreach (var id in overtimeAtMeeting)
            if (overtimeAwardedRound.GetValueOrDefault(id, -1) < epoch)
                RpcOvertimeProgress(PlayerControl.LocalPlayer, id, OvertimeMeetings(id) + 1, epoch);
    }

    [MethodRpc(4962, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcCollected(PlayerControl host, byte owner, int total, int round)
    {
        if (!host || !host.IsHost() || round > epoch || round < 0 || MarmoSession.Player(owner)?.Data?.Role is not LoanSharkRole) return;
        var state = For(owner);
        if (round <= collectedRounds.GetValueOrDefault(owner, -1)) return;
        collectedRounds[owner] = round;
        state.Loans.Resolve(total, clearPending: round == epoch);
        if (MarmoSession.IsHost) CheckCompletion(MarmoSession.Player(owner));

        if (PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.PlayerId == owner)
            MarmoSession.Notify($"Loans repaid: {state.Loans.Points}/{LoanRequired}");
    }

    [RegisterEvent(1000001)]
    public static void Round(RoundStartEvent e)
    {
        if (e.TriggeredByIntro)
        {
            // Practice can restart without visiting the lobby. The host
            // announces a fresh session to clients, while a later local
            // intro event never discards that host's confirmed actions.
            if (MarmoSession.IsHost)
            {
                int token;
                do token = System.Random.Shared.Next(1, int.MaxValue);
                while (token == resetToken);
                RpcResetSession(PlayerControl.LocalPlayer, token);
            }
            localRoundReady = true;
            return;
        }
        localRoundReady = true;
        OpenRoundIfHost();
    }

    public static void Tick()
    {
        if (tuneUps.Count != 0)
        {
            if (roundClosed || MeetingHud.Instance || ExileController.Instance || !MarmoSession.GameActive)
                tuneUps.Clear();
            else
            {
                float now = Time.time;
                for (int i = tuneUps.Count - 1; i >= 0; i--)
                    if (!tuneUps[i].Tick(now)) tuneUps.RemoveAt(i);
            }
        }
        // Host migration can happen after the new host's own RoundStartEvent.
        // Recover the missing host announcement once gameplay has resumed.
        if (roundClosed && localRoundReady && MarmoSession.InRound) OpenRoundIfHost();
        if (!MarmoSession.IsHost || !MarmoSession.GameActive) return;
        foreach (var id in owners.Keys) CheckCompletion(MarmoSession.Player(id));
    }

    public static void CheckCompletion(PlayerControl? player)
    {
        if (!MarmoSession.IsHost || !LoanCompletion.GrantsWin(Loan.AfterRequiredLoans) ||
            !MarmoSession.Alive(player) || player!.Data.Role is not LoanSharkRole ||
            Points(player.PlayerId) < LoanRequired || player.HasModifier<LoanSharkVictoryModifier>()) return;
        RpcLoanVictory(PlayerControl.LocalPlayer,player.PlayerId);
    }

    [MethodRpc(4966, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcLoanVictory(PlayerControl host,byte id)
    {
        if (!host || !host.IsHost() || !LoanCompletion.GrantsWin(Loan.AfterRequiredLoans)) return;
        var player=MarmoSession.Player(id);
        if (player && player!.Data.Role is LoanSharkRole && !player.HasModifier<LoanSharkVictoryModifier>())
            player.AddModifier<LoanSharkVictoryModifier>();
    }

    private static void OpenRoundIfHost()
    {
        if (!MarmoSession.IsHost || !roundClosed) return;
        CollectMeeting();
        RpcRoundOpened(PlayerControl.LocalPlayer, epoch + 1);
    }

    [MethodRpc(4963, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcRoundOpened(PlayerControl host, int round)
    {
        if (!host || !host.IsHost() || round <= epoch) return;
        epoch = round;
        roundClosed = false;
        aliveAtMeeting.Clear();
        overtimeAtMeeting.Clear();
        foreach (var state in owners.Values) state.Loans.Resolve(state.Loans.Points);
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (!player || !player.Data || !ValidRole(player)) continue;
            var state = For(player.PlayerId);
            state.ReadyAt = Time.time + (player.Data.Role is LoanSharkRole ? Loan.Cooldown.Value : Mechanic.Cooldown.Value);
        }
    }

    [MethodRpc(4965, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcResetSession(PlayerControl host, int token)
    {
        if (!host || !host.IsHost() || token <= 0 || token == resetToken) return;
        bool wasReady = localRoundReady;
        Clear();
        resetToken = token;
        localRoundReady = wasReady;
    }

    [MethodRpc(4964, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcOvertimeProgress(PlayerControl host, byte owner, int meetings, int round)
    {
        if (!host || !host.IsHost() || round < 0 || round > epoch || meetings < 0 ||
            round <= overtimeAwardedRound.GetValueOrDefault(owner, -1)) return;
        overtimeAwardedRound[owner] = round;
        overtimeMeetings[owner] = Math.Max(OvertimeMeetings(owner), meetings);
    }
    [RegisterEvent] public static void Death(PlayerDeathEvent e) => ResetOwner(e.Player.PlayerId);
    [RegisterEvent] public static void End(GameEndEvent e)
    {
        tuneUps.Clear();
        foreach (var state in owners.Values) state.Loans.Resolve(state.Loans.Points);
    }

    [HarmonyPatch(typeof(LogicOptions), nameof(LogicOptions.GetPlayerSpeedMod))]
    private static class LoanSpeedPatch
    {
        [HarmonyPostfix] private static void Postfix(PlayerControl pc, ref float __result)
        {
            if (pc && owners.Count != 0) __result *= Speed(pc);
        }
    }
}
