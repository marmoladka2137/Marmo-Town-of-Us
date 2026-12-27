using System.Collections;
using System.Text.RegularExpressions;
using HarmonyLib;
using MiraAPI.Utilities;
using Reactor.Utilities;
using TouMarmo.Patches;
using UnityEngine;

namespace TownOfUs.Patches;

[HarmonyPatch]
public static class AntiRichTextNamePatch
{
    private static readonly Regex RichTextPattern = new(
        @"<[^>]+>",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CheckName))]
    [HarmonyPostfix]
    public static void CheckNamePostfix(PlayerControl __instance)
    {
        var client = AmongUsClient.Instance;
        if (!client || !client.AmHost || !__instance || __instance.AmOwner ||
            __instance.OwnerId < 0 || __instance.OwnerId == client.ClientId) return;
        string name = __instance.Data?.PlayerName ?? "";
        if (!RichTextPattern.IsMatch(name)) return;

        Coroutines.Start(KickAfterDelay(__instance, client, LobbySpawnWindow.Epoch, __instance.OwnerId));
    }

    private static IEnumerator KickAfterDelay(PlayerControl player, AmongUsClient client, uint epoch, int owner)
    {
        yield return new WaitForSeconds(1.5f);
        if (!LobbySpawnWindow.Connected(epoch, client) || !client.AmHost || client.ClientId == owner ||
            !player || player.AmOwner || player.OwnerId != owner || client.GetClient(owner)?.Character != player ||
            !player.Data || player.Data.Disconnected || !RichTextPattern.IsMatch(player.Data.PlayerName ?? "")) yield break;
        var name = player.Data.PlayerName;
        client.KickPlayer(owner, false);
        Helpers.CreateAndShowNotification(
            $"<b>{name}</b> was kicked for having Unity Rich Text tags in name.",
            Color.red
        );
    }
}
