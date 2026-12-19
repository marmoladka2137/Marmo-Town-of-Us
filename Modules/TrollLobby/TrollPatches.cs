using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace TouMarmo.Modules.TrollLobby;

[HarmonyPatch]
public static class TrollPatches
{
    [HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.Start)), HarmonyPostfix]
    public static void Creation(CreateGameOptions __instance)
    {
        TrollRuntime.CreationEnabled = false;
        if (__instance.transform.Find("TrollLobbyToggle")) return;
        var source = __instance.chatTypeButtons.FirstOrDefault(b => b);
        if (source == null || !source) return;
        var button = Object.Instantiate(source, __instance.transform);
        button.name = "TrollLobbyToggle";
        button.transform.localPosition = new Vector3(-3.3f, -2.35f, -20f);
        button.transform.localScale = Vector3.one * .72f;
        foreach (var tr in button.GetComponentsInChildren<TextTranslatorTMP>(true)) Object.Destroy(tr);
        var label = button.GetComponentInChildren<TextMeshPro>(true);
        button.OnClick = new Button.ButtonClickedEvent();
        button.OnMouseOver = new UnityEvent(); button.OnMouseOut = new UnityEvent();
        button.OnMouseOver.AddListener((UnityAction)(() => { if (label) label.color = Color.green; }));
        button.OnMouseOut.AddListener((UnityAction)(() => { if (label) label.color = Color.white; }));
        void Refresh() { if (label) { label.text = "TROLL LOBBY: " + (TrollRuntime.CreationEnabled ? "ON" : "OFF"); label.fontSize = 2.2f; } }
        button.OnClick.AddListener((UnityAction)(() => { TrollRuntime.CreationEnabled = !TrollRuntime.CreationEnabled; Refresh(); }));
        Refresh(); button.gameObject.SetActive(true);
    }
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

