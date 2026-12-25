using HarmonyLib;
using MiraAPI.GameOptions;
using MiraAPI.Presets;

namespace TouMarmo.Patches;

[HarmonyPatch]
internal static class LobbyPresetPersistencePatches
{
    [HarmonyPatch(typeof(OptionPreset), nameof(OptionPreset.LoadPreset))]
    [HarmonyPostfix]
    private static void AfterLoadPreset(OptionPreset __instance) => SaveAppliedOptions(__instance, null);

    [HarmonyPatch(typeof(OptionPreset), nameof(OptionPreset.ResetOption))]
    [HarmonyPostfix]
    private static void AfterResetOption(OptionPreset __instance, OptionBehaviour baseOption) =>
        SaveAppliedOptions(__instance, baseOption);

    private static void SaveAppliedOptions(OptionPreset preset, OptionBehaviour? resetOption)
    {
        if (preset.Plugin.PluginId != TouMarmoPlugin.PluginId ||
            !AmongUsClient.Instance || !AmongUsClient.Instance.AmHost)
            return;

        Persist(preset, resetOption);
    }

    internal static void Persist(OptionPreset preset, OptionBehaviour? resetOption)
    {
        var config = preset.PluginConfig;
        var saveOnSet = config.SaveOnConfigSet;
        config.SaveOnConfigSet = false;
        try
        {
            var applied = false;
            foreach (IModdedOption option in preset.Plugin.Options)
            {
                if (!option.IncludeInPreset || option.ConfigDefinition is not { } key ||
                    !preset.PresetConfig.ContainsKey(key) ||
                    (resetOption != null && option.OptionBehaviour != resetOption))
                    continue;

                // Mira applies these values without updating the bound config. Serialize
                // the applied value so the same option and configured bounds are used.
                option.SaveToPreset(config);
                applied = true;
            }

            if (applied)
                config.Save();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Warning($"[MTOU lobby] Could not save the applied preset: {error.Message}");
        }
        finally
        {
            config.SaveOnConfigSet = saveOnSet;
        }
    }
}
