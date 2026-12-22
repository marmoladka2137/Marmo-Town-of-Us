using System.Globalization;
using HarmonyLib;

namespace TownOfUs.Patches.Options;

[HarmonyPatch]
public static class KillButtonCooldownPatch
{
    [HarmonyPatch(typeof(ActionButton), nameof(ActionButton.SetCoolDown))]
    [HarmonyPostfix]
    public static void Postfix(ActionButton __instance, ref float timer)
    {
        if (__instance != HudManager.Instance.KillButton)
        {
            return;
        }

        if (!__instance.isActiveAndEnabled)
        {
            return;
        }

        if (!__instance.isCoolingDown) return;
        var scale = TouMarmo.Modules.CooldownSupport.DisplayScale(PlayerControl.LocalPlayer);
        var display = timer * scale;
        bool precise = LocalSettingsTabSingleton<TouLocalTabButtons>.Instance.PreciseCooldownsToggle.Value;
        if (precise && display <= 10f)
        {
            __instance.cooldownTimerText.text = display.ToString("0.0", NumberFormatInfo.InvariantInfo);
        }
        else if (scale < 1f)
        {
            __instance.cooldownTimerText.text = Math.Ceiling(display).ToString("0", NumberFormatInfo.InvariantInfo);
        }
    }
}