using TouMarmo.Patches;
using TouMarmo.Roles;

var player = new PlayerControl();
PlayerControl.LocalPlayer = player;
var console = new Console { Task = new PlayerTask() };
int checks = 0;
void Check(bool expected, string message)
{
    bool can = true, could = true; float distance = 1;
    PelicanTaskPatches.CanUse(console, player.Data, ref can, ref could, ref distance);
    if (can != expected || could != expected || PelicanTaskPatches.Use(console) != expected ||
        distance != (expected ? 1 : float.MaxValue)) throw new Exception(message);
    checks++;
}
Check(true, "Other roles retain tasks");
player.Data.Role = new PelicanRole();
Check(false, "Pelican cannot use or highlight a normal task");
console.Task.Emergency = true;
Check(true, "Emergency repairs remain available");
console.Task = new PlayerTask { Sabotage = true };
Check(true, "Custom sabotage repairs remain available");
console.Task = new ImportantTextTask();
Check(true, "Role information is not a task console");
console.Task = null;
Check(true, "Non-task interactions remain available");
console.Task = new PlayerTask();
player.Data.Role = new object();
Check(true, "Changing away from Pelican restores tasks immediately");
player.Data.Role = new PelicanRole();
Check(false, "Inheriting Pelican immediately blocks previous tasks");
PlayerControl.LocalPlayer = null!;
if (!PelicanTaskPatches.Use(console)) throw new Exception("Missing local player should not block unrelated initialization");
checks++;
System.Console.WriteLine($"PASS {checks} production Pelican console interaction checks (API doubles)");

public class GameObject { public static implicit operator bool(GameObject? value) => value != null; }
public class PlayerTask : GameObject
{
    public bool Emergency, Sabotage;
    public static bool TaskIsEmergency(PlayerTask task) => task.Emergency;
    public T? GetComponent<T>() where T : class => Sabotage ? new SabotageTask() as T : null;
    public T? TryCast<T>() where T : class => this as T;
}
public class SabotageTask : GameObject { }
public class ImportantTextTask : PlayerTask { }
public class PlayerControl : GameObject
{
    public static PlayerControl LocalPlayer = null!;
    public NetworkedPlayerInfo Data;
    public PlayerControl() { Data = new() { Object = this }; }
}
public class NetworkedPlayerInfo { public PlayerControl Object = null!; public object Role = new(); }
public class Console
{
    public PlayerTask? Task;
    public PlayerTask FindTask(PlayerControl player) => Task!;
    public float CanUse(NetworkedPlayerInfo player, out bool canUse, out bool couldUse) { canUse = couldUse = true; return 1; }
    public void Use() { }
}
namespace TouMarmo.Roles { public class PelicanRole { } }
namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)] public class HarmonyPatch : Attribute { public HarmonyPatch() { } public HarmonyPatch(Type type, string method) { } }
    [AttributeUsage(AttributeTargets.Method)] public class HarmonyPostfix : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] public class HarmonyPrefix : Attribute { }
    [AttributeUsage(AttributeTargets.Parameter)] public class HarmonyArgument(int index) : Attribute { }
}
