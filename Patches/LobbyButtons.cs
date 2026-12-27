using System.Collections;
using HarmonyLib;

namespace TouMarmo.Patches;

// MiraAPI owns button creation. Keep only the stale-HUD guard for delayed resizing.
[HarmonyPatch(typeof(MiraAPI.Patches.HudManagerPatches), nameof(MiraAPI.Patches.HudManagerPatches.CoResizeUI))]
internal static class LobbyButtonResize
{
    [HarmonyPostfix]
    internal static void Postfix(ref IEnumerator __result) =>
        __result = LobbySettingsResize.Guard(__result, HudManager._instance, LobbySpawnWindow.Epoch);
}

// The resize coroutine reads the singleton again after a delay. In the main
// menu that getter can instantiate an empty HUD with no camera or buttons.
[HarmonyPatch(typeof(MiraAPI.MiraApiSettings), nameof(MiraAPI.MiraApiSettings.CoResizeSettingsUI))]
internal static class LobbySettingsResize
{
    [HarmonyPostfix]
    internal static void Postfix(ref IEnumerator __result) =>
        __result = Guard(__result, HudManager._instance, LobbySpawnWindow.Epoch);

    internal static IEnumerator Guard(IEnumerator original, HudManager hud, uint epoch)
    {
        try
        {
            while (epoch == LobbySpawnWindow.Epoch && hud && HudManager._instance == hud && original.MoveNext())
                yield return original.Current;
        }
        finally { (original as IDisposable)?.Dispose(); }
    }
}
