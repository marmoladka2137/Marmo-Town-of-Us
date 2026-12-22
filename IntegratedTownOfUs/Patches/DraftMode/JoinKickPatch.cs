using System.Collections;
using Hazel;
using HarmonyLib;
using InnerNet;
using Reactor.Networking;
using Reactor.Utilities;
using TownOfUs.Modules.DraftMode;

namespace TownOfUs.Patches.DraftMode;

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerJoined))]
public static class KickOnJoinWhileLockedPatch
{
    [HarmonyPostfix]
    public static void Postfix(AmongUsClient __instance, [HarmonyArgument(0)] ClientData client)
    {
        if (!DraftManager.IsDraftActive && DraftApplier.PendingDraftStates.Count == 0) return;
        if (!AmongUsClient.Instance.AmHost) return;

        var reason = MiraLocaleManager.Get("TouDraftKickReason", "You were kicked because you tried to join mid-draft. Please try again when lobby is open");

        Error($"Client {client.Id} ({client.PlayerName}) was kicked due to joining mid-draft.");

        Coroutines.Start(KickWithReason(__instance, client.Id, __instance.GameId, reason));
    }

    private static IEnumerator KickWithReason(InnerNetClient innerNetClient, int targetClientId, int lobbyId, string reason)
    {
        var writer = MessageWriter.Get(SendOption.Reliable);
        writer.StartMessage(Tags.GameDataTo);
        writer.Write(innerNetClient.GameId);
        writer.WritePacked(targetClientId);
        writer.StartMessage(byte.MaxValue);
        writer.Write((byte)ReactorGameDataFlag.SetKickReason);
        writer.Write(reason);
        writer.EndMessage();
        writer.EndMessage();
        innerNetClient.SendOrDisconnect(writer);
        writer.Recycle();

        yield return null;
        yield return new UnityEngine.WaitForSeconds(0.5f);

        // The draft can be cancelled or the host can leave while this delay
        // is running. Do not kick a client from a different/unlocked lobby.
        if (innerNetClient && innerNetClient.AmHost && innerNetClient.GameId==lobbyId &&
            (DraftManager.IsDraftActive || DraftApplier.PendingDraftStates.Count!=0))
            innerNetClient.KickPlayer(targetClientId, false);
    }
}
// Keep the native Mira UI and clear the assignment state after its cleanup.
[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnDisconnected))]
public static class DraftDisconnectCleanupPatch
{
    [HarmonyPostfix,HarmonyPriority(Priority.Last)]
    public static void Postfix()
    {
        if (DraftManager.IsDraftActive || DraftApplier.PendingDraftStates.Count!=0)
            DraftManager.Reset(cancelledBeforeCompletion:true);
    }
}
