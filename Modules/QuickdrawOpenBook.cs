using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Modifiers;
using TouMarmo.Modifiers;
using TownOfUs.Utilities.Appearances;
using TownOfUs.Modules;

namespace TouMarmo.Modules;

internal static class QuickdrawEvents
{
    [RegisterEvent]
    public static void StartMeeting(StartMeetingEvent _)
    {
        if (PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.TryGetModifier<QuickdrawModifier>(out var mod))
            mod.Clear();
    }

    [RegisterEvent]
    public static void RoundStarted(RoundStartEvent e)
    {
        if (!e.TriggeredByIntro && PlayerControl.LocalPlayer &&
            PlayerControl.LocalPlayer.TryGetModifier<QuickdrawModifier>(out var mod)) mod.Arm();
    }

    [RegisterEvent]
    public static void Killed(AfterMurderEvent e)
    {
        if (e.Source && e.Source.AmOwner && e.Target && e.Source != e.Target && e.Target.HasDied() &&
            e.Source.TryGetModifier<QuickdrawModifier>(out var mod)) mod.Clear();
    }
}

[HarmonyPatch(typeof(ExileController), nameof(ExileController.HandleText))]
[HarmonyPatch(typeof(AirshipExileController), nameof(AirshipExileController.HandleText))]
internal static class OpenBookExileText
{
    [HarmonyPrefix]
    private static void Prefix(ExileController __instance)
    {
        var voted = __instance.initData?.networkedPlayer;
        var player = voted?.Object;
        if (player is null || !player || !player.HasModifier<OpenBookModifier>()) return;
        var role = player.GetRoleWhenAlive();
        if (!role) return;
        var name = player.GetDefaultAppearance().PlayerName.WithoutRichText();
        var roleName = role.GetRoleName().WithoutRichText();
        __instance.completeString = $"{name} was {roleName}.";
    }
}
