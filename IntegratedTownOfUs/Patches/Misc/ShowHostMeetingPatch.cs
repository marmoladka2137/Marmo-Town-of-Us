using HarmonyLib;
using TMPro;
using UnityEngine;

namespace TownOfUs.Patches.Misc;

[HarmonyPatch(typeof(MeetingHud))]
public static class ShowHostMeetingPatch
{
    private static TextMeshPro? HostName { get; set; }

    private static int lastColor = -1;
    private static string? lastName, lastLabel;
    [HarmonyPatch(nameof(MeetingHud.Update))]
    [HarmonyPostfix]
    public static void MeetingUpdatePatch(MeetingHud __instance)
    {
        if (AmongUsClient.Instance.NetworkMode != NetworkModes.OnlineGame)
        {
            return;
        }

        var host = GameData.Instance.GetHost();

        if (!host || !HostName || !__instance.HostIcon || host.DefaultOutfit == null) return;
        var color = host.DefaultOutfit.ColorId;
        if (lastColor != color)
        {
            PlayerMaterial.SetColors(color, __instance.HostIcon);
            lastColor = color;
        }
        var name = host.PlayerName;
        var label = HudManagerPatches.StoredHostLocale;
        if (lastName == name && lastLabel == label) return;
        HostName!.text = $"{label}: {name}";
        lastName = name;
        lastLabel = label;
    }

    [HarmonyPatch(nameof(MeetingHud.Start))]
    [HarmonyPostfix]
    public static void Setup(MeetingHud __instance)
    {
        if (AmongUsClient.Instance.NetworkMode != NetworkModes.OnlineGame)
        {
            return;
        }

        __instance.ProceedButton.transform.localPosition = new Vector3(-2.5f, 2.2f, 0);
        __instance.ProceedButton.GetComponent<SpriteRenderer>().enabled = false;
        __instance.ProceedButton.enabled = false;
        __instance.HostIcon.enabled = true;
        __instance.HostIcon.gameObject.SetActive(true);
        __instance.ProceedButton.gameObject.SetActive(true);
        lastColor = -1;
        lastName = lastLabel = null;
        HostName = __instance.ProceedButton.GetComponentInChildren<TextMeshPro>();
    }
}