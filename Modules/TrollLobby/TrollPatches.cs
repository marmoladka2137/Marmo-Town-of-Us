using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using UnityEngine;

namespace TouMarmo.Modules.TrollLobby;

[HarmonyPatch]
public static class TrollPatches
{
    [HarmonyPatch(typeof(InnerNet.InnerNetClient), nameof(InnerNet.InnerNetClient.HostGame)), HarmonyPrefix]
    public static void Hosting() => TrollRuntime.NewLobby(TrollRuntime.CreationEnabled);

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnDisconnected)), HarmonyPostfix]
    public static void Disconnected() => TrollRuntime.Clear();

    [RegisterEvent]
    public static void End(GameEndEvent e) => TrollRuntime.EndGame();

    [HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.BeginGame)), HarmonyPrefix, HarmonyPriority(Priority.First)]
    public static bool Start()
    {
        if (TrollRuntime.Preflight(out var error)) return true;
        TrollRuntime.Notice(error); return false;
    }
    [HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.ReallyBegin)), HarmonyPrefix, HarmonyPriority(Priority.First)]
    public static bool FinalStart(GameStartManager __instance)
    {
        if (TrollRuntime.Preflight(out var error)) return true;
        __instance.ResetStartState(); TrollRuntime.Notice(error); return false;
    }
    [HarmonyPatch(typeof(ModifierManager), nameof(ModifierManager.AssignModifiers)), HarmonyPrefix]
    public static bool Modifiers(List<PlayerControl> __0) => !TrollRuntime.AssignModifiers(__0);

    [HarmonyPatch(typeof(ChatController), nameof(ChatController.Update)), HarmonyPostfix]
    public static void Completion(ChatController __instance)
    {
        if (!TrollRuntime.Host || !LobbyBehaviour.Instance || !__instance.IsOpenOrOpening ||
            !Input.GetKeyDown(KeyCode.Tab) || !__instance.freeChatField || !__instance.freeChatField.textArea) return;
        var result = TrollCommands.Complete(__instance.freeChatField.Text);
        if (result != null) __instance.freeChatField.textArea.SetText(result);
    }
}

