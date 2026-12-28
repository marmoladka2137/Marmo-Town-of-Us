using HarmonyLib;
namespace TownOfUs.Patches.Misc;

// Keep native SDK identity, initialization, callbacks and lifetime intact.
// MTOU customizes activity text separately; it must not replace the game SDK
// connection with an unrelated Discord application or swallow initialization errors.
[HarmonyPatch(typeof(DiscordManager), "Start")]
public static class DiscordPlatformPatch
{
    [HarmonyPrepare]
    public static bool Prepare() => !OperatingSystem.IsAndroid() && AccessTools.Method(typeof(DiscordManager), "Start") != null;

    [HarmonyPrefix]
    public static void Prefix() =>
        BepInEx.Logging.Logger.CreateLogSource("MTOU.Discord").LogInfo($"Native Among Us SDK initialization (application {DiscordManager.ClientId}).");
}
