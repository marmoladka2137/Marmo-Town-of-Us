using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Networking;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TouMarmo.Modules;

public static class SurvivorAssessmentRuntime
{
    private sealed class State
    {
        public readonly Dictionary<byte, RoleAlignment> Pending = new();
        public readonly Dictionary<byte, RoleAlignment> Revealed = new();
        public readonly HashSet<byte> Checked = new();
        public int Used;
        public float ReadyAt;
    }
    private static readonly Dictionary<byte, State> states = new();
    public static void ReduceCooldown(byte player, float seconds)
    {
        if (states.TryGetValue(player, out var state) && state.ReadyAt > Time.time)
            state.ReadyAt = Math.Max(Time.time, state.ReadyAt - Math.Max(0, seconds));
    }
    private static int round;
    public static SurvivorOptions Options => OptionGroupSingleton<SurvivorOptions>.Instance;
    private static State For(PlayerControl owner)
    {
        if (!states.TryGetValue(owner.PlayerId, out var state)) states[owner.PlayerId] = state = new();
        return state;
    }
    public static int Used(PlayerControl owner) => For(owner).Used;
    public static float Remaining(PlayerControl owner) => Mathf.Max(0, For(owner).ReadyAt - Time.time);
    public static bool CheckedThisRound(PlayerControl owner, byte target) => For(owner).Checked.Contains(target);
    public static bool CanCheck(PlayerControl owner, PlayerControl? target) =>
        MarmoSession.InRound && !MeetingHud.Instance && !ExileController.Instance &&
        MarmoSession.Alive(owner) && owner.Data.Role is SurvivorRole && !SurvivorTeamRuntime.Joined(owner) &&
        owner.moveable && !owner.inVent && MarmoSession.Alive(target) && target != owner && !target!.inVent &&
        (Options.ChecksPerRound == 0 || Used(owner) < (int)Options.ChecksPerRound) && Remaining(owner) <= 0 &&
        !CheckedThisRound(owner, target.PlayerId) &&
        Vector2.Distance(owner.GetTruePosition(), target.GetTruePosition()) <= owner.Data.Role.GetAbilityDistance() &&
        FurasRuntime.ClearPath(owner.GetTruePosition(), target.GetTruePosition());

    public static void Check(PlayerControl owner, PlayerControl target) => RpcCheckRequest(owner, target.PlayerId, round);

    [MethodRpc(4902, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcCheckRequest(PlayerControl owner, byte targetId, int epoch)
    {
        var target = MarmoSession.Player(targetId);
        if (!MarmoSession.IsHost || epoch != round || !CanCheck(owner, target)) return;
        RpcChecked(PlayerControl.LocalPlayer, owner.PlayerId, targetId, (int)target!.Data.Role.GetRoleAlignment(), epoch);
    }

    [MethodRpc(4903, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcChecked(PlayerControl host, byte ownerId, byte targetId, int alignment, int epoch)
    {
        var owner = MarmoSession.Player(ownerId);
        if (!host || !host.IsHost() || epoch != round || !owner || owner!.Data?.Role is not SurvivorRole ||
            ownerId == targetId || !Enum.IsDefined(typeof(RoleAlignment), alignment)) return;
        var state = For(owner);
        if (!state.Checked.Add(targetId)) return;
        EchoRuntime.Record(owner,MarmoSession.Player(targetId));
        state.Pending[targetId] = (RoleAlignment)alignment;
        state.Used++;
        state.ReadyAt = Time.time + Options.CheckCooldown;
    }

    public static bool HasRevealed(PlayerControl owner, byte target) =>
        states.TryGetValue(owner.PlayerId, out var state) && state.Revealed.ContainsKey(target);

    public static bool CanJoin(PlayerControl owner, PlayerControl? target) =>
        MeetingHud.Instance && MeetingHud.Instance!.state is not (MeetingHud.MeetingStates.Proceeding or MeetingHud.MeetingStates.Results) &&
        SurvivorTeamRuntime.CanChoose(owner) && target && HasRevealed(owner, target!.PlayerId) &&
        SurvivorTeamRuntime.Candidate(target) && owner != target;

    // Called by the existing meeting name formatter. No full role, avatar or
    // globally visible reveal modifier is created by an assessment.
    public static string MeetingLabel(PlayerControl observer, PlayerControl target)
    {
        if (!MeetingHud.Instance || !observer.AmOwner || !MarmoSession.Alive(observer) || observer.Data.Role is not SurvivorRole ||
            !states.TryGetValue(observer.PlayerId, out var state) || !state.Revealed.TryGetValue(target.PlayerId, out var alignment)) return string.Empty;
        return "\n<size=70%>" + MiscUtils.GetParsedRoleAlignment(alignment, true) + "</size>";
    }

    [RegisterEvent(-500)]
    public static void Meeting(StartMeetingEvent e)
    {
        round++;
        foreach (var state in states.Values)
        {
            foreach (var result in state.Pending) state.Revealed[result.Key] = result.Value;
            state.Pending.Clear();
        }
    }

    [RegisterEvent(1000001)]
    public static void Round(RoundStartEvent e)
    {
        if (e.TriggeredByIntro) { Clear(); return; }
        foreach (var state in states.Values)
        {
            state.Checked.Clear();
            state.Used = 0;
            state.ReadyAt = Time.time + Options.CheckCooldown;
        }
    }
    public static void Remove(byte owner) => states.Remove(owner);
    public static void Clear() { states.Clear(); round = 0; }
    [RegisterEvent] public static void End(GameEndEvent e) => Clear();
}
