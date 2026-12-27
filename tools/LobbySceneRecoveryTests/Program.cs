using InnerNet;
using Reactor.Utilities;
using TouMarmo.Patches;
using UnityEngine;
using UnityEngine.SceneManagement;

int checks = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
    checks++;
}

void Start(string scene = "Online")
{
    RecoveryLog.Warnings.Clear();
    SceneManager.Loaded.Clear();
    Time.unscaledTime = 0;
    SceneManager.Active = new(1, scene, true);
    AmongUsClient.Instance = new();
    TutorialManager.InstanceExists = false;
    HudManager._instance = new();
    ModManager._instance = new();
    Camera.main = new();
    LobbySceneRecovery.OnDisconnect(AmongUsClient.Instance);
    if (!Coroutines.Pending.MoveNext() || !Coroutines.Pending.MoveNext())
        throw new Exception("Recovery did not give the native disconnect handler time to finish.");
}
bool Tick(float now)
{
    Time.unscaledTime = now;
    return Coroutines.Pending.MoveNext();
}
bool Untouched() => SceneManager.Loaded.Count == 0 && !HudManager._instance.Destroyed &&
                    RecoveryLog.Warnings.Count == 0;

Start();
Check(Tick(.9f) && Untouched(), "No premature action during normal native unload.");
Check(!Tick(1.1f) && SceneManager.Loaded.SequenceEqual(["Menu"]) &&
      RecoveryLog.Warnings.Count == 1, "Stuck disconnected lobby exits once.");
Check(!Tick(2f) && SceneManager.Loaded.Count == 1, "No repeated scene loads.");

Start();
HudManager._instance.Destroyed = true;
SceneManager.Active = new(2, "Menu", true);
Check(Tick(2) && !Tick(11) && SceneManager.Loaded.Count == 0 &&
      RecoveryLog.Warnings.Count == 0, "Successful native cleanup requires no action.");

Start();
SceneManager.Active = new(2, "Menu", true);
HudManager._instance = new();
Check(Tick(1.2f) && Untouched(), "A second HUD appearing after menu load gets its own grace period.");
Check(!Tick(2.3f) && HudManager._instance.Destroyed && ModManager._instance.localCamera == Camera.main &&
      SceneManager.Loaded.Count == 0, "Post-kick orphan removed without reloading the menu.");

Start("Menu");
HudManager._instance.UICamera = new();
Check(!Tick(2) && Untouched(), "A functioning HUD stays intact.");
Start("Menu");
Camera saved = ModManager._instance.localCamera = new();
Check(!Tick(2) && ModManager._instance.localCamera == saved, "A valid mod stamp camera survives.");
Start();
HudManager._instance = new();
Check(Tick(2) && Untouched(), "Replacement HUD restarts the grace period.");
Start();
SceneManager.Active = new(2, "Online", true);
Check(Tick(2) && Untouched(), "Replacement scene restarts the grace period.");
Start();
SceneManager.Active = new(1, "Online", false);
Check(Tick(2) && !Tick(11) && Untouched(), "Scene in transition is left alone.");
Start();
SceneManager.Active = new(1, "Online", false);
Tick(.1f);
SceneManager.Active = new(1, "Online", true);
Check(Tick(2f) && Untouched(), "Time spent loading does not count towards the stable HUD grace period.");
Start("Other");
Check(Tick(2) && !Tick(11) && Untouched(), "Other scenes are never replaced.");
Start();
AmongUsClient.Instance.MainMenuScene = "";
Check(Tick(2) && !Tick(11) && Untouched(), "No attempt to load an empty scene name.");

foreach (Action interrupt in new Action[] {
    LobbySceneRecovery.Cancel,
    () => AmongUsClient.Instance.isConnecting = true,
    () => AmongUsClient.Instance.AmConnected = true,
    () => AmongUsClient.Instance.GameState = InnerNetClient.GameStates.Joined,
    () => AmongUsClient.Instance.NetworkMode = NetworkModes.FreePlay,
    () => TutorialManager.InstanceExists = true,
    () => AmongUsClient.Instance = new(),
    () => AmongUsClient.Instance.Destroyed = true
})
{
    Start();
    interrupt();
    Check(!Tick(2) && Untouched(), "A new connection, offline practice or client teardown cancels recovery.");
}
Start();
var first = Coroutines.Pending;
LobbySceneRecovery.OnDisconnect(AmongUsClient.Instance);
Time.unscaledTime = 2;
Check(!first.MoveNext() && Untouched(), "A stale disconnect cannot act on a newer one.");
Console.WriteLine($"PASS {checks} lobby scene recovery checks.");
