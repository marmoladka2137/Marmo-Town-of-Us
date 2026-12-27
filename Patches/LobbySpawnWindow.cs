using System.Diagnostics;
using HarmonyLib;
using InnerNet;

namespace TouMarmo.Patches;

// HostGame and JoinGame share one attempt. Avoid native OnGameCreated and
// OnGameJoined hooks: IL2CPP can share their entry points. Scene changes and
// returning from a match are not new attempts. Never log a code, name or address.
[HarmonyPatch]
internal static class LobbySpawnWindow
{
    private static readonly Stopwatch Clock = new();
    private static string phase = "idle";
    private static bool joiningOwnRoom;
    internal static uint Epoch { get; private set; }
    internal static bool Waiting => Clock.IsRunning;

    internal static void Request(InnerNetClient client, bool hosting)
    {
        if (!hosting && Waiting && joiningOwnRoom && client.NetworkMode == NetworkModes.OnlineGame)
        {
            joiningOwnRoom = false;
            Mark("join own room");
            return;
        }
        Epoch++;
        Clock.Reset();
        joiningOwnRoom = hosting;
        if (client.NetworkMode != NetworkModes.OnlineGame) return;
        Clock.Start();
        Mark(hosting ? "host request" : "join request");
    }

    [HarmonyPatch(typeof(InnerNetClient), nameof(InnerNetClient.JoinGame)), HarmonyPrefix]
    private static void Joining(InnerNetClient __instance) => Request(__instance, hosting: false);

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start)), HarmonyPrefix]
    private static void StartingHud()
    {
        var client = AmongUsClient.Instance;
        if (!Waiting && client && client.NetworkMode == NetworkModes.OnlineGame &&
            client.AmConnected && !PlayerControl.LocalPlayer)
            Request(client, client.AmHost);
        Mark("HUD start");
    }

    internal static void Ready()
    {
        if (!Waiting) return;
        Mark("local player ready");
        Clock.Stop();
    }

    internal static void Disconnected(AmongUsClient client)
    {
        Epoch++;
        if (Waiting)
        {
            Warning($"[MTOU lobby] Disconnected before spawn after {Clock.ElapsedMilliseconds} ms. Last stage: {phase}.");
            LobbySceneRecovery.OnDisconnect(client);
        }
        else LobbySceneRecovery.Cancel();
        Clock.Reset();
    }

    private static void Mark(string stage)
    {
        if (!Waiting) return;
        phase = stage;
        Info($"[MTOU lobby] +{Clock.ElapsedMilliseconds} ms: {stage}.");
    }

    internal static bool Connected(uint epoch, AmongUsClient client) =>
        epoch == Epoch && client && client == AmongUsClient.Instance && client.AmConnected &&
        client.GameState != InnerNetClient.GameStates.NotJoined;

    internal static bool LocalReady()
    {
        var player = PlayerControl.LocalPlayer;
        return player && player.AmOwner && player.Data && !player.Data.Disconnected;
    }
}
