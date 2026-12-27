using System.Collections;
using HarmonyLib;
using InnerNet;
using MiraAPI.Hud;
using MiraAPI.Patches;
using Mono.Cecil;
using Reactor.Utilities;
using TouMarmo.Patches;

int checks = 0;
void Check(bool ok, string why)
{
    if (!ok) throw new Exception(why);
    checks++;
}

// Verify the installed dependency and exercise the real HarmonyX patches on
// the same managed postfix shape without requiring a running Unity game.
using (var mira = AssemblyDefinition.ReadAssembly(args[0]))
{
    var method = mira.MainModule.GetType("MiraAPI.Patches.HudManagerPatches").Methods.Single(m => m.Name == "StartPostfix");
    var calls = method.Body.Instructions.Select(i => i.Operand as MethodReference).OfType<MethodReference>().ToList();
    var create = calls.Single(c => c.FullName == "System.Void MiraAPI.Hud.CustomActionButton::CreateButton(UnityEngine.Transform)");
    var resize = calls.Single(c => c.FullName == "System.Collections.IEnumerator MiraAPI.Patches.HudManagerPatches::CoResizeUI()");
    Check(calls.IndexOf(create) < calls.IndexOf(resize), "Mira must build the buttons before scaling");
}
new Harmony("test.mira").CreateClassProcessor(typeof(HudManagerPatches)).Patch();
var patcher = new Harmony("test.mtoulobby");
foreach (var type in new[] {typeof(LobbySpawnWindow), typeof(LobbyButtonResize), typeof(LobbySettingsResize)})
    patcher.CreateClassProcessor(type).Patch();

var client = AmongUsClient.Instance;
void Setup(NetworkModes mode, bool host)
{
    Log.Clear();
    UnityEngine.Time.unscaledTime = 0;
    client.NetworkMode = mode;
    client.AmHost = host;
    HudManager._instance = new();
    HudManagerPatches.Buttons = Enumerable.Range(0, 160).Select(_ => new CustomActionButton()).ToArray();
    PlayerControl.LocalPlayer = null!;
    if (host)
    {
        LobbySpawnWindow.Request(client, true);
    }
    var beforeJoin = LobbySpawnWindow.Epoch;
    client.JoinGame();
    if (host && mode == NetworkModes.OnlineGame)
        Check(beforeJoin == LobbySpawnWindow.Epoch, "Host joins own room in same attempt");
    HudManager._instance.Start();
}
void Drain(IEnumerator work)
{
    int ticks = 0;
    while (work.MoveNext() && ++ticks < 60) { }
    Check(ticks < 60, "Work must terminate");
}
bool Created(int n) => HudManagerPatches.Buttons.All(b => b.Created == n);
foreach (bool host in new[] { true, false })
{
    LegacyAssets.IsLegacy = !host;
    Setup(NetworkModes.OnlineGame, host);
    var jobs = HudManagerPatches.Pending;
    Check(Created(1) && LobbySpawnWindow.Waiting, "Every button exists before the first player update");
    PlayerControl.LocalPlayer = new() { AmOwner = false };
    Check(!LobbySpawnWindow.LocalReady(), "No release on remote spawn");
    PlayerControl.LocalPlayer.AmOwner = true;
    PlayerControl.LocalPlayer.Data.Disconnected = true;
    Check(!LobbySpawnWindow.LocalReady(), "No release on stale player");
    PlayerControl.LocalPlayer.Data.Disconnected = false;
    LobbySpawnWindow.Ready();
    Drain(jobs);
    Check(!LobbySpawnWindow.Waiting && Created(1) && Log.Last()=="resize", "Native resize never recreates controls");
    Drain(MiraAPI.MiraApiSettings.CoResizeSettingsUI());
    Check(Log.Last() == "settings", "Valid HUD can resize");
    LobbySpawnWindow.Disconnected(client);
}
Check(LobbySceneRecovery.Recoveries == 0, "Normal exit must not trigger recovery");
Setup(NetworkModes.OnlineGame, true);
var old = HudManagerPatches.Pending;
var oldSettings = MiraAPI.MiraApiSettings.CoResizeSettingsUI();
var oldButtons = HudManagerPatches.Buttons;
uint epoch = LobbySpawnWindow.Epoch;
Check(old.MoveNext() && oldSettings.MoveNext(), "Both resize jobs started");
LobbySpawnWindow.Disconnected(client);
Check(LobbySceneRecovery.Recoveries == 1, "Kick before spawn cancels UI and starts recovery");
Setup(NetworkModes.OnlineGame, false);
Check(!LobbySpawnWindow.Connected(epoch, client), "Reusing the client cannot revive callbacks");
Check(!old.MoveNext() && !oldSettings.MoveNext() && !Log.Contains("settings"), "No old UI work after reconnect");
Check(oldButtons.All(b => b.Created == 1) && Created(1), "Both HUDs built exactly once");
PlayerControl.LocalPlayer = new();
LobbySpawnWindow.Ready();
Drain(HudManagerPatches.Pending);
Check(Created(1), "New HUD works after reconnect");
Setup(NetworkModes.OnlineGame, true);
var changing = HudManagerPatches.Pending;
Check(changing.MoveNext(), "Wait before HUD replacement");
HudManager._instance = new();
Drain(changing);
Check(Created(1) && !Log.Contains("resize"), "No destroyed HUD access");
LobbySpawnWindow.Disconnected(client);
foreach (var mode in new[] { NetworkModes.LocalGame, NetworkModes.FreePlay })
{
    Setup(mode, true);
    Check(Created(1), "Offline HUD remains synchronous");
    Drain(HudManagerPatches.Pending);
    Check(Log.Last() == "resize", "Offline UI resize still runs");
}
patcher.CreateClassProcessor(typeof(TownOfUs.Patches.AntiRichTextNamePatch)).Patch();
Setup(NetworkModes.OnlineGame, true);
var flagged = new PlayerControl { OwnerId = client.ClientId, Data = new() { PlayerName = "<b>name</b>" } };
flagged.CheckName();
flagged.AmOwner = false;
flagged.CheckName();
Check(Coroutines.Job == null, "A host cannot be removed by its own name check");
flagged.OwnerId = 12;
client.Peer = new() { Id = 12, Character = flagged };
flagged.CheckName();
Check(Coroutines.Job!.MoveNext(), "Existing peer check waits");
LobbySpawnWindow.Disconnected(client);
Drain(Coroutines.Job);
Check(!Log.Contains("kick 12"), "A previous room cannot kick a new peer");
Setup(NetworkModes.OnlineGame, true);
flagged.CheckName();
Drain(Coroutines.Job!);
Check(Log.Contains("kick 12"), "Existing rich text policy still applies to a connected peer");
Console.WriteLine($"PASS {checks} lobby spawn/HarmonyX checks with test doubles and installed Mira IL.");
