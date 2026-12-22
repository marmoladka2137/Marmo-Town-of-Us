using MiraAPI.Events;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Buttons.Crewmate;
using TownOfUs.Networking;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using UnityEngine;

namespace TownOfUs.Modules.Plumber;

public static class PlumberNailRuntime
{
    public static readonly VentSpikeState State = new();
    private static readonly Dictionary<byte, float> ReadyAt = new();
    public static void ReduceCooldown(byte player, float seconds)
    {
        if (ReadyAt.TryGetValue(player, out var end) && end > Time.time)
            ReadyAt[player] = Math.Max(Time.time, end - Math.Max(0, seconds));
    }
    private static readonly Dictionary<byte, int> Placed = new();
    private static readonly Dictionary<byte, int> OccupiedVents = new();
    private static readonly Dictionary<byte, float> EnteringUntil = new(), LeavingUntil = new();
    private static float nextRejectionLog;
    public static int MaxTrappedVents => (int)TouMarmo.Modules.AbilityLimits.Count(OptionGroupSingleton<PlumberOptions>.Instance.MaxTrappedVents);
    public static int HitsToKill => (int)OptionGroupSingleton<PlumberOptions>.Instance.HitsRequiredToKill;
    public static float TrapCooldown => OptionGroupSingleton<PlumberOptions>.Instance.TrapCooldown;
    public static void ResetCooldown(PlayerControl p)=>ReadyAt[p.PlayerId]=Time.time+CustomButtonSingleton<PlumberNailButton>.Instance.Cooldown;
    public static bool IsTrapped(int id) => State.Traps.ContainsKey(id);
    public static int GetHits(byte id) => State.Hits.GetValueOrDefault(id);
    public static int AvailableUses(PlayerControl player)
    {
        if (!player || !player.Data) return 0;
        if (MaxTrappedVents == int.MaxValue) return int.MaxValue;
        var extra = 0;
        if (OptionGroupSingleton<PlumberOptions>.Instance.TaskUses && player.Data.Tasks != null)
            foreach (var task in player.Data.Tasks) if (task.Complete) extra++;
        return (int)Math.Clamp((long)MaxTrappedVents + extra - Placed.GetValueOrDefault(player.PlayerId), 0, int.MaxValue);
    }
    public static void Clear() { State.Clear(); ReadyAt.Clear(); Placed.Clear(); ClearEntries(); nextRejectionLog = 0; }
    public static void ClearEntries()
    {
        State.ClearEntries(); OccupiedVents.Clear(); EnteringUntil.Clear(); LeavingUntil.Clear(); PlumberVentSense.Clear();
    }
    public static void OnVentExit(PlayerControl player, int id)
    {
        State.Exit(player.PlayerId, id);
        if (!MarmoSession.IsHost) return;
        if (OccupiedVents.Remove(player.PlayerId)) PlumberVentSense.Publish(player, id);
        EnteringUntil.Remove(player.PlayerId);
        LeavingUntil[player.PlayerId] = Time.time + .75f;
    }
    public static void OnVentEnter(PlayerControl player, int id)
    {
        if (!MarmoSession.IsHost || !MarmoSession.InRound || MeetingHud.Instance || !MarmoSession.Alive(player)) return;
        LeavingUntil.Remove(player.PlayerId);
        EnteringUntil[player.PlayerId] = Time.time + .75f;
        RegisterDestination(player, id);
    }
    private static void RegisterDestination(PlayerControl player, int id)
    {
        if (OccupiedVents.TryGetValue(player.PlayerId, out var previous))
        {
            if (previous == id) return;
            State.Exit(player.PlayerId, previous);
        }
        OccupiedVents[player.PlayerId] = id;
        PlumberVentSense.Publish(player, id);
        if (IsTrapped(id)) RpcVentEntry(player, id);
    }
    public static void LogRejected(PlayerControl player, Vent? vent, string reason)
    {
        if (Time.unscaledTime < nextRejectionLog) return;
        nextRejectionLog = Time.unscaledTime + 3f;
        if (!vent && player && ShipStatus.Instance)
            vent = ShipStatus.Instance.AllVents.Where(v => v)
                .OrderBy(v => Vector2.Distance(player.Collider.bounds.center, v.transform.position)).FirstOrDefault();
        var distance = player && vent ? Vector2.Distance(player.Collider.bounds.center, vent!.transform.position) : -1;
        var blocked = player && vent && !InRange(player, vent!);
        Warning($"Plumber nail rejected: reason={reason}, playerId={(player ? player.PlayerId : -1)}, ventId={(vent ? vent!.Id : -1)}, distance={distance:F2}, usableDistance={(vent ? vent!.UsableDistance : -1):F2}, rangeOrWallBlocked={blocked}, remainingUses={(player ? AvailableUses(player) : 0)}");
    }

    public static void ObserveVent(PlayerControl player)
    {
        if (!MarmoSession.IsHost || !MarmoSession.InRound || MeetingHud.Instance || !player || !player.Data) return;
        if (!player.inVent || !MarmoSession.Alive(player))
        {
            if (MarmoSession.Alive(player) && Time.time < EnteringUntil.GetValueOrDefault(player.PlayerId)) return;
            if (OccupiedVents.Remove(player.PlayerId, out var exited))
            {
                State.Exit(player.PlayerId, exited);
                if (MarmoSession.Alive(player)) PlumberVentSense.Publish(player, exited);
            }
            EnteringUntil.Remove(player.PlayerId); LeavingUntil.Remove(player.PlayerId);
            return;
        }
        if (Time.time < LeavingUntil.GetValueOrDefault(player.PlayerId)) return;
        EnteringUntil.Remove(player.PlayerId);
        if (!ShipStatus.Instance) return;
        var position = player.GetTruePosition();
        Vent? destination = null;
        var nearest = .65f * .65f;
        foreach (var vent in ShipStatus.Instance.AllVents)
        {
            if (!vent) continue;
            var delta = (Vector2)vent.transform.position - position;
            var squared = delta.sqrMagnitude;
            if (squared > nearest) continue;
            nearest = squared; destination = vent;
        }
        if (!destination) return;
        RegisterDestination(player, destination!.Id);
    }

    public static bool InRange(PlayerControl player, Vent vent) => player && vent &&
        Vector2.Distance(player.Collider.bounds.center, vent.transform.position) <= vent.UsableDistance + .1f &&
        // Match vanilla Vent.CanUse: vent/short-object geometry must not block
        // interacting with the vent itself. Ship walls still block placement.
        !PhysicsHelpers.AnythingBetween(player.Collider, player.Collider.bounds.center, vent.transform.position, Constants.ShipOnlyMask, false);

    [MethodRpc((uint)TownOfUsRpc.PlumberPlaceNail, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcPlaceNail(PlayerControl plumber, int ventId)
    {
        if (!MarmoSession.IsHost || !MarmoSession.InRound || !MarmoSession.Alive(plumber) ||
            plumber.Data.Role is not PlumberRole || plumber.inVent || !plumber.moveable || MeetingHud.Instance ||
            plumber.GetModifiers<TownOfUs.Modifiers.DisabledModifier>().Any(m=>!m.CanUseAbilities))
        { if (MarmoSession.IsHost) LogRejected(plumber, null, "player state"); return; }
        var vent = Helpers.GetVentById(ventId);
        if (!vent || !InRange(plumber, vent!) || !State.CanPlace(ventId, plumber.PlayerId, MaxTrappedVents) ||
            Time.time < ReadyAt.GetValueOrDefault(plumber.PlayerId))
        { LogRejected(plumber, vent, "range, wall, occupied vent, active-nail limit or cooldown"); return; }
        if (AvailableUses(plumber) <= 0) { LogRejected(plumber, vent, "no nails remaining"); return; }
        RpcApplyNail(PlayerControl.LocalPlayer, plumber, ventId);
    }

    [MethodRpc(1145, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcApplyNail(PlayerControl host, PlayerControl plumber, int ventId) => ApplyNail(host, plumber, ventId);

    internal static void ApplyNail(PlayerControl host, PlayerControl plumber, int ventId)
    {
        if (!host.IsHost() || !State.Place(ventId, plumber.PlayerId, MaxTrappedVents)) return;
        ReadyAt[plumber.PlayerId] = Time.time + CustomButtonSingleton<PlumberNailButton>.Instance.Cooldown;
        Placed[plumber.PlayerId] = Placed.GetValueOrDefault(plumber.PlayerId) + 1;
        if (!plumber.AmOwner) return;
        var button = CustomButtonSingleton<PlumberNailButton>.Instance;
        button.SetUses(button.ZeroIsInfinite && button.MaxUses==0 ? 0 :
            AvailableUses(plumber));
        button.SetTimer(button.Cooldown);
        MarmoSession.Notify("Nail dropped into vent.");
    }

    // The host observes EVERY player's native vent animation, not only its own entry.
    [MethodRpc((uint)TownOfUsRpc.PlumberVentEntry, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcVentEntry(PlayerControl player, int ventId)
    {
        if (!MarmoSession.IsHost || !MarmoSession.InRound || !MarmoSession.Alive(player) || MeetingHud.Instance || !IsTrapped(ventId)) return;
        RpcTriggerNail(PlayerControl.LocalPlayer, player, ventId);
    }

    [MethodRpc(1146, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcTriggerNail(PlayerControl host, PlayerControl player, int ventId) => TriggerNail(host, player, ventId);

    internal static void TriggerNail(PlayerControl host, PlayerControl player, int ventId)
    {
        if (!host.IsHost() || !State.Trigger(ventId, player.PlayerId, HitsToKill, out var owner, out var lethal)) return;
        if (!lethal || !MarmoSession.IsHost || !MarmoSession.Alive(player)) return;
        var plumber = MarmoSession.Player(owner);
        if (!plumber) return;
        // Attribute the attack to the trap owner so normal shields are evaluated.
        plumber!.RpcSpecialMurder(player, MeetingCheck.OutsideMeeting, isIndirect: true,
            ignoreShield: false, resetKillTimer: false, teleportMurderer: false,
            showKillAnim: true, playKillSound: true, causeOfDeath: "Got Impaled");
    }
}

