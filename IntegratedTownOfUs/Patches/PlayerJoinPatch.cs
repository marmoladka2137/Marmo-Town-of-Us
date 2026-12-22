using System.Collections;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Reactor.Networking.Rpc;
using Reactor.Utilities;
using Rewired;
using TownOfUs.Modules;
using TownOfUs.Networking;
using TownOfUs.Roles.Other;
using UnityEngine;

namespace TownOfUs.Patches;

[HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
public static class PlayerJoinPatch
{
    public static bool SentOnce { get; private set; }

    public static void Zoom(bool zoomOut)
    {
        if (!HudManagerPatches.CanZoom)
        {
            return;
        }
        HudManagerPatches.ScrollZoom(zoomOut);
    }

    internal static void Postfix()
    {
        TouKeybinds.ZoomIn.OnActivate(() =>
        {
            Zoom(false);
        });
        TouKeybinds.ZoomInKeypad.OnActivate(() =>
        {
            Zoom(false);
        });
        TouKeybinds.ZoomOut.OnActivate(() =>
        {
            Zoom(true);
        });
        TouKeybinds.ZoomOutKeypad.OnActivate(() =>
        {
            Zoom(true);
        });
        TouKeybinds.Wiki.OnActivate(() =>
        {
            if (Minigame.Instance)
            {
                return;
            }
            if (ModCompatibility.MciLoaded && TouKeybinds.Wiki.CurrentKey == KeyboardKeyCode.F1)
            {
                // disabled here!
                return;
            }

            IngameWikiMinigame.Create().Begin(null);
        });
        Coroutines.Start(CoSendJoinMsg());
    }

    internal static IEnumerator CoSendJoinMsg()
    {
        var lobby = LobbyBehaviour.Instance;
        float deadline = Time.unscaledTime + 30f;
        // A player object can be destroyed and replaced while joining.
        // Never keep waiting on the old object or send after leaving this scene.
        while (lobby && LobbyBehaviour.Instance == lobby &&
               Time.unscaledTime < deadline &&
               (!AmongUsClient.Instance || !PlayerControl.LocalPlayer || !PlayerControl.LocalPlayer.Data))
            yield return null;

        var player = PlayerControl.LocalPlayer;
        if (!lobby || LobbyBehaviour.Instance != lobby || !AmongUsClient.Instance ||
            !player || !player.Data)
        {
            Warning("[MTOU lobby] Join announcement cancelled before the local player became ready.");
            yield break;
        }

        if (!player.AmOwner)
        {
            yield break;
        }

        var mods = IL2CPPChainloader.Instance.Plugins;
        var modDictionary = new Dictionary<byte, string>() { {0, Application.version}};
        byte modByte = 1;
        foreach (var mod in mods)
        {
            if (modByte >= TouMarmo.Modules.BuildCompatibility.ManifestKey) break;
            modDictionary.Add(modByte, $"{mod.Value.Metadata.Name}: {mod.Value.Metadata.Version}"); 
            modByte++;
        }

        Rpc<SendClientModInfoRpc>.Instance.Send(PlayerControl.LocalPlayer, modDictionary);

        TouRoleManagerPatches.ReplaceRoleManager = false;
        SpectatorRole.TrackedPlayers.Clear();
        SpectatorRole.FixedCam = false;
        var systemName = $"<color=#8BFDFD>{MiraLocaleManager.Get("SystemChatTitle")}</color>";

        var time = 0f;
        var summary = GameHistory.EndGameSummary;
        switch (LocalSettingsTabSingleton<TouLocalTabPractice>.Instance.SummaryMessageAppearance.Value)
        {
            case GameSummaryAppearance.Advanced:
                summary = GameHistory.EndGameSummaryAdvanced;
                break;
            case GameSummaryAppearance.Simplified:
                summary = GameHistory.EndGameSummarySimple;
                break;
        }
        if (summary != string.Empty && LocalSettingsTabSingleton<TouLocalTabPractice>.Instance
                .ShowSummaryMessageToggle.Value)
        {
            systemName = $"<color=#8BFDFD>{MiraLocaleManager.Get("EndGameSummary")}</color>";
            var factionText = string.Empty;
            var msg = string.Empty;
            if (GameHistory.WinningFaction != string.Empty)
            {
                factionText = $"<size=80%>{MiraLocaleManager.Get("EndResult").Replace("<victoryType>", GameHistory.WinningFaction)}</size>\n";
            }

            var title =
                $"{systemName}\n<size=62%>{factionText}{summary}</size>";
            MiscUtils.AddSimpleSystemChat(title, msg);
        }

        // No automatic welcome advertisement, including for existing saved configurations.
        time = 2.48f;

        if (time == 0)
        {
            yield break;
        }

        yield return new WaitForSeconds(time);
        if (lobby && LobbyBehaviour.Instance == lobby) SentOnce = true;
    }
}
