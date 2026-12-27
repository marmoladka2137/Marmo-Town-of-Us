using System.Collections;
using InnerNet;
using Reactor.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TouMarmo.Patches;

// A disconnect during the initial spawn can race the async lobby scene load.
// Only the interrupted connection owns this short-lived cleanup.
internal static class LobbySceneRecovery
{
    private static uint generation;

    internal static void Cancel() => generation++;

    internal static void OnDisconnect(AmongUsClient client)
    {
        Cancel();
        Coroutines.Start(Observe(client, generation));
    }

    private static IEnumerator Observe(AmongUsClient client, uint ticket)
    {
        // Let the game's own OnDisconnected finish and unload the lobby first.
        yield return null;
        var deadline = Time.unscaledTime + 10f;
        HudManager? previous = null;
        var sceneHandle = 0;
        var stableSince = 0f;
        while (generation == ticket && Time.unscaledTime < deadline && client &&
               AmongUsClient.Instance == client && !client.AmConnected && !client.isConnecting &&
               client.GameState == InnerNetClient.GameStates.NotJoined &&
               client.NetworkMode != NetworkModes.FreePlay && !TutorialManager.InstanceExists)
        {
            // Never use HudManager.Instance for a probe. Its getter can create
            // a new singleton without the scene's camera or prefab references.
            var hud = HudManager._instance;
            if (!hud)
            {
                previous = null;
                yield return null;
                continue;
            }
            var scene = SceneManager.GetActiveScene();
            if (!scene.isLoaded || hud != previous || scene.handle != sceneHandle)
            {
                previous = scene.isLoaded ? hud : null;
                sceneHandle = scene.handle;
                stableSince = Time.unscaledTime;
            }
            else if (Time.unscaledTime - stableSince >= 1f && !string.IsNullOrEmpty(client.MainMenuScene))
            {
                if (scene.name == client.MainMenuScene)
                {
                    // The menu already loaded. Only remove the uninitialized
                    // component, never its parent, a valid HUD or the mod stamp.
                    if (!hud.UICamera && !hud.PlayerCam && !hud.KillButton)
                    {
                        var stamp = ModManager._instance;
                        if (stamp && !stamp.localCamera)
                        {
                            var main = Camera.main;
                            if (main) stamp.localCamera = main;
                        }
                        UnityEngine.Object.Destroy(hud);
                        Warning("[MTOU lobby] Removed an uninitialized HUD left in the main menu after disconnect.");
                    }
                    yield break;
                }
                if (scene.name == client.OnlineScene)
                {
                    Warning("[MTOU lobby] Disconnected during spawn and still in the online scene. Returning to the main menu.");
                    SceneManager.LoadSceneAsync(client.MainMenuScene);
                    yield break;
                }
            }
            yield return null;
        }
    }
}
