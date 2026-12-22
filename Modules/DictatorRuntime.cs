using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Modifiers.Types;
using MiraAPI.Networking;
using MiraAPI.Voting;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using UnityEngine;

namespace TouMarmo.Modules;

public static class DictatorRuntime
{
    private sealed class State
    {
        public readonly DictatorVotes Votes = new();
        public float ReadyAt;
    }

    private static readonly Dictionary<byte, State> owners = new();
    public static void ReduceCooldown(byte player, float seconds)
    {
        if (owners.TryGetValue(player, out var state) && state.ReadyAt > Time.time)
            state.ReadyAt = Math.Max(Time.time, state.ReadyAt - Math.Max(0, seconds));
    }
    private static readonly HashSet<byte> resolving = new();
    private static int epoch;
    public static DictatorOptions Options => OptionGroupSingleton<DictatorOptions>.Instance;
    public static int Limit => (int)Options.Maximum.Value;
    public static void Remove(byte owner) => owners.Remove(owner);
    public static void Clear() { owners.Clear(); resolving.Clear(); epoch = 0; }
    public static int Used(byte owner) => owners.TryGetValue(owner, out var s) ? s.Votes.Count : 0;
    public static bool Taken(byte owner, byte target) => owners.TryGetValue(owner, out var s) && s.Votes.Contains(target);
    public static float Remaining(byte owner) => owners.TryGetValue(owner, out var s) ? Mathf.Max(0, s.ReadyAt - Time.time) : 0;

    public static bool CanTake(PlayerControl owner, PlayerControl? target) =>
        !DelayedRoleActions.Active(owner) && MarmoSession.InRound && !MeetingHud.Instance && !ExileController.Instance &&
        MarmoSession.Alive(owner) && owner.Data.Role is DictatorRole && !owner.inVent &&
        MarmoSession.Alive(target) && target != owner && !target!.inVent &&
        Used(owner.PlayerId) < Limit && !Taken(owner.PlayerId, target.PlayerId) &&
        Remaining(owner.PlayerId) <= 0 &&
        Vector2.Distance(owner.GetTruePosition(), target.GetTruePosition()) <= owner.Data.Role.GetAbilityDistance() &&
        FurasRuntime.ClearPath(owner.GetTruePosition(), target.GetTruePosition());

    public static void Request(PlayerControl owner, PlayerControl target) => RpcRequest(owner, target.PlayerId, epoch);

    [MethodRpc(4912, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcRequest(PlayerControl owner, byte target, int round)
    {
        if (MarmoSession.IsHost && round == epoch && CanTake(owner, MarmoSession.Player(target)))
            DelayedRoleActions.Request(owner, DelayedRoleActions.StealVote, target, Options.Delay.Value);
    }

    public static bool CanFinish(PlayerControl owner, byte target) =>
        MarmoSession.InRound && !MeetingHud.Instance && !ExileController.Instance &&
        MarmoSession.Alive(owner) && owner.Data.Role is DictatorRole &&
        MarmoSession.Alive(MarmoSession.Player(target)) && target != owner.PlayerId &&
        Used(owner.PlayerId)<Limit && !Taken(owner.PlayerId,target) && Remaining(owner.PlayerId)<=0;

    public static void Complete(PlayerControl owner, byte target)
    {
        if (MarmoSession.IsHost && CanFinish(owner,target))
            RpcTaken(PlayerControl.LocalPlayer,owner.PlayerId,target,epoch);
    }

    [MethodRpc(4913, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcTaken(PlayerControl host, byte id, byte target, int round)
    {
        if (!host || !host.IsHost() || round != epoch) return;
        var owner = MarmoSession.Player(id);
        if (!MarmoSession.Alive(owner) || owner!.Data.Role is not DictatorRole) return;
        if (!owners.TryGetValue(id, out var state)) owners[id] = state = new();
        if (!state.Votes.Take(id, target, Limit)) return;
        EchoRuntime.Record(owner,MarmoSession.Player(target));
        state.ReadyAt = Time.time + Options.Cooldown.Value;
        if (PlayerControl.LocalPlayer.PlayerId != target) return;
        var notice = Helpers.CreateAndShowNotification(
            $"<b>{MiraLocaleManager.Get("TouMarmo.Role.Dictator.Stolen", "Your vote has been stolen by the Dictator!")}</b>",
            Color.white, new Vector3(0f, 1f, -20f), spr: MarmoAssets.Dictator.LoadAsset());
        notice.Text.SetOutlineThickness(0.35f);
    }

    // Remind the affected voter privately once the meeting opens.
    [RegisterEvent]
    public static void Meeting(StartMeetingEvent e)
    {
        var local = PlayerControl.LocalPlayer;
        if (!MarmoSession.Alive(local)) return;
        if (!owners.Any(pair => pair.Value.Votes.Contains(local.PlayerId) &&
            MarmoSession.Alive(MarmoSession.Player(pair.Key)) &&
            MarmoSession.Player(pair.Key)!.Data.Role is DictatorRole)) return;
        var notice = Helpers.CreateAndShowNotification(
            "<b>Your vote has been stolen by the Dictator!</b>",
            Color.white, new Vector3(0f,1f,-20f), spr: MarmoAssets.Dictator.LoadAsset());
        notice.Text.SetOutlineThickness(0.35f);
    }

    [RegisterEvent]
    public static void Death(PlayerDeathEvent e) => Remove(e.Player.PlayerId);

    [RegisterEvent]
    public static void Round(RoundStartEvent e)
    {
        if (e.TriggeredByIntro) { Clear(); return; }
        epoch++;
        foreach (var state in owners.Values) state.ReadyAt = Time.time + Options.Cooldown.Value;
    }

    // Final host ballot, after prosecution but before Mira calculates the tally.
    [RegisterEvent(10000)]
    public static void Redirect(CheckForEndVotingEvent e)
    {
        if (owners.Count == 0 || !MarmoSession.IsHost ||
            (!e.ForceEndVoting && (e.IsCancelled || !e.IsVotingComplete))) return;
        foreach (var (id, state) in owners)
        {
            var owner = MarmoSession.Player(id);
            if (!MarmoSession.Alive(owner) || owner!.Data.Role is not DictatorRole) continue;
            state.Votes.Redirect(id, owner.GetVoteData().Votes, target =>
            {
                var player = MarmoSession.Player(target);
                return MarmoSession.Alive(player) ? player!.GetVoteData().Votes : null;
            });
        }
    }

    // Mirror Mira's winner precedence, including explicit modifier losses.
    // A linked neutral can ask about our own win while resolving theirs.
    public static bool Won(PlayerControl owner, GameOverReason reason)
    {
        if (!owner || !owners.TryGetValue(owner.PlayerId, out var state) || !resolving.Add(owner.PlayerId)) return false;
        try
        {
            return state.Votes.SharesWin(MarmoSession.Alive(owner), id =>
            {
                var p = MarmoSession.Player(id);
                if (!p || !p!.Data || p.Data.Disconnected || !p.Data.Role) return false;
                foreach (var mod in p.GetModifiers<GameModifier>().OrderByDescending(m => m.Priority()))
                    if (mod.DidWin(reason) is bool result) return result;
                return p.Data.Role.DidWin(reason);
            });
        }
        finally { resolving.Remove(owner.PlayerId); }
    }
}
