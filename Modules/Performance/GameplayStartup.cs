using HarmonyLib;
using System.Diagnostics;

namespace TouMarmo.Modules.Performance;

[HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
internal static class MenuStartupTiming
{
    private static readonly Stopwatch ToMenu = new();
    internal static void BeginTiming() => ToMenu.Restart();
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void MenuReady()
    {
        if (!ToMenu.IsRunning) return;
        ToMenu.Stop();
        Info($"[MTOU startup] Plugin load to main menu Start: {ToMenu.ElapsedMilliseconds} ms.");
    }
}
