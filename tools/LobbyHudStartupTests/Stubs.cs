namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public sealed class HarmonyPatch : Attribute
    {
        public HarmonyPatch() { }
        public HarmonyPatch(Type type, string name) { }
    }
    public sealed class HarmonyPrefix : Attribute;
    public sealed class HarmonyPostfix : Attribute;
    public static class AccessTools
    {
        public static System.Reflection.MethodBase? Method(Type? type, string name, Type[] args) => null;
    }
}

namespace MiraAPI { public sealed class MiraApiPlugin; }
namespace TMPro { public sealed class TextMeshPro : UnityEngine.Object; }
namespace UnityEngine
{
    public class Object
    {
        public static implicit operator bool(Object? value) => value != null;
    }
    public sealed class WaitUntil;
    public static class Time { public static float unscaledTime; }
    public sealed class Transform : Object
    {
        public bool Ready { get; set; }
        public Transform? Find(string path) => Ready ? this : null;
        public T GetComponent<T>() where T : new() => new();
    }
}

public sealed class HudManager : UnityEngine.Object
{
    public static HudManager _instance => Instance;
    public static HudManager Instance { get; set; } = null!;
    public UnityEngine.Transform transform { get; } = new();
}
namespace TouMarmo.Patches
{
    internal static class LobbySpawnWindow { public static void Disconnected(AmongUsClient client) { } }
}
public sealed class GameManager : UnityEngine.Object
{
    public static GameManager? Instance { get; set; }
}
public sealed class AmongUsClient
{
    public string LastDisconnectReason => "";
    public string GameState => "";
    public void OnDisconnected() { }
    public void OnGameCreated() { }
    public void CoCreateOnlineGame() { }
}
public sealed class ServerManager
{
    public static ServerManager? Instance => null;
    public Region? CurrentRegion => null;
}
public sealed class Region { public string Name => ""; }
public static class TestLog
{
    public static List<string> Warnings { get; } = [];
    public static void Warning(string text) => Warnings.Add(text);
    public static void Info(string text) { }
}
