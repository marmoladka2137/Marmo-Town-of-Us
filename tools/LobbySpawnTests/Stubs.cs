global using static SpawnTest;
using System.Collections;
using System.Runtime.CompilerServices;
using HarmonyLib;
using InnerNet;
using UnityEngine;

public static class SpawnTest
{
    public static List<string> Log = new();
    public static void Warning(string msg) => Log.Add(msg);
    public static void Info(string msg) => Log.Add(msg);
    public static void Error(string msg) => Log.Add(msg);
}
namespace UnityEngine
{
    public class Object
    {
        public static implicit operator bool(Object? x) => x is not null;
    }
    public class Transform : Object
    {
        public int Last;
        public void SetAsLastSibling() => Last++;
    }
    public static class Time { public static float unscaledTime; }
    public class WaitForSeconds { public WaitForSeconds(float time) { } }
    public class Color { public static Color red = new(); }
}
namespace InnerNet
{
    public sealed class ClientData { public int Id; public PlayerControl? Character; }
    public class InnerNetClient : UnityEngine.Object
    {
        public enum GameStates { Joined, NotJoined }
        public NetworkModes NetworkMode;
        public bool AmConnected = true, AmHost;
        public int ClientId = 1;
        public GameStates GameState;
        [MethodImpl(MethodImplOptions.NoInlining)] public void JoinGame() { }
    }
}
public enum NetworkModes { OnlineGame, LocalGame, FreePlay }
public class AmongUsClient : InnerNetClient
{
    public static AmongUsClient Instance = new();
    public ClientData? Peer;
    public ClientData? GetClient(int id) => Peer?.Id == id ? Peer : null;
    public void KickPlayer(int id, bool ban) => Log.Add("kick " + id);
    [MethodImpl(MethodImplOptions.NoInlining)] public void OnGameCreated() { }
    [MethodImpl(MethodImplOptions.NoInlining)] public void OnGameJoined() { }
    [MethodImpl(MethodImplOptions.NoInlining)] public void CreatePlayer(ClientData data) { }
}
public class PlayerControl : UnityEngine.Object
{
    public static PlayerControl LocalPlayer = null!;
    public bool AmOwner = true;
    public int OwnerId;
    [MethodImpl(MethodImplOptions.NoInlining)] public void CheckName() { }
    public class Info : UnityEngine.Object { public bool Disconnected; public string PlayerName = "normal"; }
    public Info Data = new();
}
public class HudManager : UnityEngine.Object
{
    public static HudManager _instance = null!;
    public Button ImpostorVentButton = new();
    [MethodImpl(MethodImplOptions.NoInlining)] public void Start() { }
}
public static class LobbyBehaviour { public static bool Instance = true; }
public static class ShipStatus { public static bool Instance; }
public static class LegacyAssets { public static bool IsLegacy; }
public class Button : UnityEngine.Object
{
    public Transform transform = new();
    public bool Visible = true;
    public void ToggleVisible(bool value) => Visible = value;
}
namespace TouMarmo { public static class TouMarmoPlugin { } }
namespace MiraAPI.Utilities
{
    public static class Helpers { public static void CreateAndShowNotification(string s, Color c) => Log.Add("notice"); }
}
namespace Reactor.Utilities
{
    public static class Coroutines
    {
        public static IEnumerator? Job;
        public static void Start(IEnumerator job) => Job = job;
    }
}
namespace TouMarmo.Patches
{
    internal static class LobbySceneRecovery
    {
        public static int Recoveries;
        public static void Cancel() { }
        public static void OnDisconnect(AmongUsClient client) => Recoveries++;
    }
}
namespace TownOfUs.Patches
{
    internal static class VanillaAssetsPatch { public static void ApplyButtonLabels() => Log.Add("labels"); }
}
namespace TownOfUs.Modules.Components
{
    internal static class HudManagerHelper { public static void BindButtons() => Log.Add("bind"); }
}
namespace MiraAPI.Hud
{
    public class CustomActionButton
    {
        public Button? Button;
        public int Created;
        public virtual void CreateButton(Transform parent) { Created++; Button = new(); }
    }
}
namespace MiraAPI.Patches
{
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    public static class HudManagerPatches
    {
        public static Hud.CustomActionButton[] Buttons = Array.Empty<Hud.CustomActionButton>();
        public static IEnumerator Pending = null!;
        [HarmonyPostfix, MethodImpl(MethodImplOptions.NoInlining)]
        public static void StartPostfix(HudManager __instance)
        {
            foreach (var b in Buttons)
            {
                try { b.CreateButton(new Transform()); }
                catch (Exception ex) { Error(ex.Message); }
            }
            Pending = CoResizeUI();
        }
        public static IEnumerator CoResizeUI() { yield return null; Log.Add("resize"); }
    }
}
namespace MiraAPI
{
    public class MiraApiSettings
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static IEnumerator CoResizeSettingsUI() { yield return null; Log.Add("settings"); }
    }
}
