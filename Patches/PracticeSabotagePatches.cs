using HarmonyLib;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers;
using TownOfUs.Modules;
using TownOfUs.Patches;

namespace TouMarmo.Patches;

// Debug permission is scoped to actual training sessions, never the local UI preference.
[HarmonyPatch]
public static class PracticeSabotagePatches
{
    public static bool Active => ShipStatus.Instance && ShipStatus.Instance.Systems != null && !LobbyBehaviour.Instance &&
        (TutorialManager.InstanceExists || MultiplayerFreeplayMode.Enabled);

    public static bool Available => Active && PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.Data &&
        !PlayerControl.LocalPlayer.Data.Disconnected && !MeetingHud.Instance && !ExileController.Instance &&
        !IntroCutscene.Instance && !PlayerControl.LocalPlayer.inVent &&
        !PlayerControl.LocalPlayer.IsInTargetingAnimState() && !TimeLordRewindSystem.IsRewinding &&
        !PlayerControl.LocalPlayer.GetModifiers<DisabledModifier>().Any(m => !m.CanUseAbilities);

    // Do NOT patch GameManager.SabotagesEnabled. In Among Us 2026.9.29 its
    // native true-return stub is shared with PassiveUiElement.HandleOverOut,
    // SlideBar.HandleDrag and Stream.CanWrite (among many other methods).
    // Training sabotage is enabled at the specific overlay/button below.

    [HarmonyPatch(typeof(InfectedOverlay), nameof(InfectedOverlay.CanUseSabotage), MethodType.Getter)]
    [HarmonyPostfix]
    public static void EnableTrainingOverlay(ref bool __result)
    {
        if (Active) __result = Available;
    }

    [HarmonyPatch(typeof(SabotageButton), nameof(SabotageButton.DoClick))]
    [HarmonyPrefix, HarmonyPriority(Priority.Last)]
    public static bool OpenTrainingMap()
    {
        if (!Active) return true;
        if (Available && HudManager.Instance && ButtonClickPatches.CanUseAbilities())
            HudManager.Instance.ToggleMapVisible(new MapOptions { Mode = MapOptions.Modes.Sabotage });
        return false;
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    public static void ShowTrainingButton(HudManager __instance)
    {
        if (!Active || !__instance.SabotageButton) return;
        var button = __instance.SabotageButton;
        button.ToggleVisible(Available);
        if (Available) button.SetEnabled();
    }
}
