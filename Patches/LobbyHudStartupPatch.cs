using System.Collections;
using System.Reflection;
using HarmonyLib;
using MiraAPI;
using TMPro;
using UnityEngine;

namespace TouMarmo.Patches;

// MiraAPI 0.6.x checks GameManager in WaitUntil and dereferences it on a later
// frame. During a lobby transition that instance may have been destroyed.
[HarmonyPatch]
internal static class LobbyHudStartupPatch
{
    private const float ReadyTimeout = 10f;

    private static MethodBase? TargetMethod() => AccessTools.Method(
        typeof(MiraApiPlugin).Assembly.GetType("MiraAPI.Patches.GameModes.HudPatches"), "CoPostHudStart",
        [typeof(HudManager)]);

    private static bool Prepare() => TargetMethod() != null;

    [HarmonyPostfix]
    private static void Postfix(HudManager instance, ref IEnumerator __result) =>
        __result = WaitForHud(instance, __result);

    internal static IEnumerator WaitForHud(HudManager hud, IEnumerator original)
    {
        try
        {
            if (!original.MoveNext()) yield break;
            if (original.Current is not WaitUntil)
            {
                // Leave an upstream iterator with a different startup contract alone.
                do { yield return original.Current; } while (original.MoveNext());
                yield break;
            }

            var deadline = Time.unscaledTime + ReadyTimeout;
            yield return null;
            while (IsCurrent(hud) && Time.unscaledTime < deadline && !IsReady(hud))
                yield return null;

            if (!IsCurrent(hud))
            {
                Warning("[MTOU lobby] HUD changed before MiraAPI initialization.");
                yield break;
            }
            if (!IsReady(hud))
            {
                Warning("[MTOU lobby] MiraAPI HUD initialization timed out waiting for the game manager and lobby HUD.");
                yield break;
            }

            // Resume the original immediately after validating its dependencies.
            // Hide and Seek yields an extra frame, so check the scene again then.
            var manager = GameManager.Instance;
            while (IsCurrent(hud) && manager && manager == GameManager.Instance && IsReady(hud))
            {
                if (!original.MoveNext()) yield break;
                yield return original.Current;
            }
            Warning("[MTOU lobby] HUD or game manager changed during MiraAPI initialization.");
        }
        finally
        {
            (original as IDisposable)?.Dispose();
        }
    }

    private static bool IsCurrent(HudManager hud) => hud && HudManager.Instance == hud;

    private static bool IsReady(HudManager hud)
    {
        if (!GameManager.Instance) return false;
        var aspect = hud.transform.Find("LobbyInfoPane/AspectSize");
        if (!aspect) return false;
        var label = aspect.Find("ModeLabel/Text_TMP");
        var value = aspect.Find("ModeValue/GameModeText");
        return label && value && label.GetComponent<TextMeshPro>() && value.GetComponent<TextMeshPro>();
    }
}

[HarmonyPatch]
internal static class LobbyConnectionDiagnostics
{
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.CoCreateOnlineGame)), HarmonyPrefix]
    private static void Creating() =>
        Info($"[MTOU lobby] Creating online lobby in {ServerManager.Instance?.CurrentRegion?.Name ?? "unknown region"}.");

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameCreated)), HarmonyPostfix]
    private static void Created() => Info("[MTOU lobby] Server acknowledged lobby creation.");

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnDisconnected)), HarmonyPrefix]
    private static void Disconnected(AmongUsClient __instance) =>
        Info($"[MTOU lobby] Disconnect reason: {__instance.LastDisconnectReason}; state: {__instance.GameState}.");
}
