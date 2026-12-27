using System.Reflection;
using HarmonyLib;
using Reactor;

namespace TouMarmo.Patches;

[HarmonyPatch]
internal static class RegionSaveContentionPatch
{
    private static bool reported;

    private static MethodBase? TargetMethod() => AccessTools.Method(
        typeof(ReactorPlugin).Assembly.GetType("Reactor.Utilities.RegionInfoWatcher+WriteAllTextPatch"),
        "Prefix", [typeof(string), typeof(string)]);

    private static bool Prepare() => TargetMethod() != null;

    [HarmonyFinalizer]
    private static Exception? Finalizer(string path, Exception? __exception, ref bool __result)
    {
        if (__exception is not IOException error || (error.HResult & 0xFFFF) is not (32 or 33) ||
            !string.Equals(Path.GetFileName(path), "regionInfo.json", StringComparison.OrdinalIgnoreCase))
            return __exception;

        // The game already owns the in-memory selection. Leave the other
        // process's file alone and let a later normal save persist the selection.
        __result = false;
        if (!reported)
        {
            reported = true;
            Warning("[MTOU regions] Region settings were busy. Skipped this disk write.");
        }
        return null;
    }
}
