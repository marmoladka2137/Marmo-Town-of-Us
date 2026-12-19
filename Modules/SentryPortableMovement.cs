using HarmonyLib;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers;
using TownOfUs.Buttons.Crewmate;
namespace TouMarmo.Modules;
[HarmonyPatch(typeof(PlayerControl),nameof(PlayerControl.CanMove),MethodType.Getter)]
public static class SentryPortableMovement
{
    [HarmonyPostfix] public static void Postfix(PlayerControl __instance,ref bool __result)
    {
        if(!__instance.AmOwner||!(SentryPortableCameraButtonBase.AllowsMovement || TouMarmo.Modules.Sentry.PlayerCameraViewer.AllowsMovement)||
            __instance.inVent||__instance.onLadder||__instance.inMovingPlat||
            TownOfUs.Modules.TimeLordRewindSystem.IsRewinding)return;
        if(HudManager.Instance && HudManager.Instance.Chat.IsOpenOrOpening)return;
        if(__instance.GetModifiers<DisabledModifier>().Any(m=>!m.CanUseAbilities))return;
        __result=true;
    }
}
