global using static RecoveryLog;
using System.Collections;
using UnityEngine;
using InnerNet;

public static class RecoveryLog
{
    public static readonly List<string> Warnings = [];
    public static void Warning(string text) => Warnings.Add(text);
}
namespace Reactor.Utilities
{
    public static class Coroutines
    {
        public static IEnumerator Pending = null!;
        public static void Start(IEnumerator iterator) => Pending = iterator;
    }
}
namespace UnityEngine
{
    public class Object
    {
        public bool Destroyed;
        public static implicit operator bool(Object? obj) => obj != null && !obj.Destroyed;
        public static void Destroy(Object obj) => obj.Destroyed = true;
    }
    public class Camera : Object { public static Camera? main; }
    public static class Time { public static float unscaledTime; }
}
namespace UnityEngine.SceneManagement
{
    public record struct Scene(int handle, string name, bool isLoaded);
    public static class SceneManager
    {
        public static Scene Active;
        public static readonly List<string> Loaded = [];
        public static Scene GetActiveScene() => Active;
        public static void LoadSceneAsync(string scene) => Loaded.Add(scene);
    }
}
namespace InnerNet
{
    public class InnerNetClient : UnityEngine.Object
    {
        public enum GameStates { NotJoined, Joined }
        public GameStates GameState;
        public bool isConnecting, AmConnected;
        public NetworkModes NetworkMode = NetworkModes.OnlineGame;
    }
}
public enum NetworkModes { LocalGame, OnlineGame, FreePlay }
public class AmongUsClient : InnerNetClient
{
    public static AmongUsClient Instance = null!;
    public string OnlineScene = "Online";
    public string MainMenuScene = "Menu";
}
public static class TutorialManager { public static bool InstanceExists; }
public class ModManager : UnityEngine.Object
{
    public static ModManager _instance = null!;
    public Camera? localCamera;
}
public class HudManager : UnityEngine.Object
{
    public static HudManager _instance = null!;
    public UnityEngine.Object? UICamera, PlayerCam, KillButton;
}
