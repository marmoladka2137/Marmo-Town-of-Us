using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Modules.Components;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TownOfUs.Modules;

internal static class SoulCollectorSync
{
    private static readonly HashSet<byte> collected = [];
    private static readonly HashSet<(byte Owner,int Meeting)> passiveAwards = [];
    internal static void Clear()
    {
        collected.Clear();
        passiveAwards.Clear();
    }
    internal static bool AwardPassive(byte owner,int meeting) => passiveAwards.Add((owner,meeting));
    internal static bool Collected(byte player) => collected.Contains(player);

    internal static void Publish(SoulCollectorRole role, int victim = -1)
        => RpcProgress(PlayerControl.LocalPlayer, role.Player.PlayerId, role.NumberOfSouls, victim);

    [MethodRpc(4973u, LocalHandling = RpcLocalHandling.Before)]
    internal static void RpcProgress(PlayerControl host, byte owner, int total, int victim)
    {
        if (!host || !host.IsHost() || total < 0 || !TouMarmo.Modules.MarmoSession.GameActive) return;
        var player = TouMarmo.Modules.MarmoSession.Player(owner);
        if (!player || player!.Data?.Role is not SoulCollectorRole role || total < role.NumberOfSouls) return;
        role.NumberOfSouls = total;
        if (victim < 0 || victim > byte.MaxValue || !collected.Add((byte)victim)) return;
        foreach (var soul in SoulCollectibleObject._collectableSouls.ToArray())
            if (soul && soul.Player && soul.Player.PlayerId == victim && !soul.WasCollected) soul.Collect();
        if (role.ShowOutfit) role.PlayCollectAnimation();
    }

    [MethodRpc(4974u, LocalHandling = RpcLocalHandling.Before)]
    internal static void RpcReaped(PlayerControl host, byte owner, byte[] targets)
    {
        if (!host || !host.IsHost() || !TouMarmo.Modules.MarmoSession.GameActive) return;
        var player = TouMarmo.Modules.MarmoSession.Player(owner);
        if (!player || player!.Data?.Role is not SoulCollectorRole role) return;
        foreach (var id in targets.Distinct())
        {
            var target = TouMarmo.Modules.MarmoSession.Player(id);
            if (target is null || !target || target == player) continue;
            collected.Remove(id);
            if (target!.TryGetModifier(out ReapedModifier? existing))
            {
                existing.OwnerId = owner;
                existing.WasCollected = false;
            }
            else target.AddModifier<ReapedModifier>(owner);
        }
        if (role.ShowOutfit) role.PlayReapAnimation();
    }

    [MethodRpc(4972u, LocalHandling = RpcLocalHandling.Before)]
    internal static void RpcTransformed(PlayerControl host, byte owner, int total)
    {
        if (!host || !host.IsHost() || !TouMarmo.Modules.MarmoSession.GameActive ||
            total < 1) return;
        var player = TouMarmo.Modules.MarmoSession.Player(owner);
        if (player is null || !player || player.Data?.Role is not SoulCollectorRole role || player.HasDied()) return;
        role.NumberOfSouls = Math.Max(role.NumberOfSouls, total);
        foreach (var mark in ModifierUtils.GetActiveModifiers<ReapedModifier>().Where(x => x.OwnerId == owner).ToArray())
            mark.RemoveSelf();
        player.ChangeRole(MiraAPI.Roles.RoleId.Get<DeathRole>());
    }
}
