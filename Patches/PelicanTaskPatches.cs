using HarmonyLib;
using TouMarmo.Roles;

namespace TouMarmo.Patches;

// Keep the normal fake-task list, but never let a Pelican operate task consoles.
// Resolve the current role on every interaction so inheriting/changing roles is safe.
[HarmonyPatch]
public static class PelicanTaskPatches
{
    private static bool IsBlocked(Console console, PlayerControl player)
    {
        if (!player || player.Data?.Role is not PelicanRole) return false;
        var task = console.FindTask(player);
        return task && !PlayerTask.TaskIsEmergency(task) && !task.GetComponent<SabotageTask>()
            && !task.TryCast<ImportantTextTask>();
    }

    [HarmonyPatch(typeof(Console), nameof(Console.CanUse))]
    [HarmonyPostfix]
    public static void CanUse(Console __instance, [HarmonyArgument(0)] NetworkedPlayerInfo player,
        [HarmonyArgument(1)] ref bool canUse, [HarmonyArgument(2)] ref bool couldUse, ref float __result)
    {
        if (player == null || !IsBlocked(__instance, player.Object)) return;
        canUse = couldUse = false;
        __result = float.MaxValue;
    }

    [HarmonyPatch(typeof(Console), nameof(Console.Use))]
    [HarmonyPrefix]
    public static bool Use(Console __instance) => !IsBlocked(__instance, PlayerControl.LocalPlayer);
}
