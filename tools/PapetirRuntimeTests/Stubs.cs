global using TouMarmo.Modules;
global using TouMarmo.Options;
global using TouMarmo.Roles;
global using UnityEngine;
global using MiraAPI.Utilities;
using TouMarmo.Modules.Papetir;

namespace HarmonyLib {
 [AttributeUsage(AttributeTargets.Class|AttributeTargets.Method,AllowMultiple=true)]public class HarmonyPatch(Type type,string name):Attribute {public Type Type=type;public string Name=name;}
 public class HarmonyFinalizer:Attribute{}public class HarmonyPrefix:Attribute{}public class HarmonyPostfix:Attribute{}public class HarmonyPriority(int value):Attribute{}public static class Priority{public const int First=800;}
}
namespace MiraAPI.Events{public class RegisterEvent(int priority=0):Attribute{}}
namespace MiraAPI.Events.Vanilla.Meeting{public class StartMeetingEvent(MeetingHud hud){public MeetingHud MeetingHud=hud;}}
namespace MiraAPI.Events.Vanilla.Player{public class PlayerDeathEvent(PlayerControl p){public PlayerControl Player=p;}public class PlayerLeaveEvent{}}
namespace MiraAPI.Events.Vanilla.Gameplay{public class GameEndEvent{}public class AfterMurderEvent(PlayerControl p){public PlayerControl Target=p;}}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}}
namespace MiraAPI.Networking{public class Placeholder{}}
namespace Reactor.Networking.Attributes{public class MethodRpc(uint id):Attribute{public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace Reactor.Networking.Rpc{public enum RpcLocalHandling{Before,After}}
namespace TownOfUs.Events.TouEvents{public class Placeholder{}}
namespace TownOfUs.Utilities{public class Placeholder{}}
namespace BepInEx.Logging{public class ManualLogSource{public void LogInfo(object msg){}public void LogWarning(object msg){}}public static class Logger{public static ManualLogSource CreateLogSource(string name)=>new();}}
namespace TownOfUs.Networking {
 public enum MeetingCheck{Ignore} public enum MeetingAnimation{PlayerNameplateAnimation}
 public static class Murder {
  public static int Calls;public static string? LastCause;
  public static void RpcMeetingMurder(this PlayerControl owner,PlayerControl victim,MeetingAnimation animationType,string causeOfDeath){Calls++;LastCause=causeOfDeath;victim.Data.IsDead=true;PapetirRuntime.Murder(new(victim));PapetirRuntime.Death(new(victim));}
 }
}
namespace MiraAPI.Utilities {
 public static class Extensions{public static DeadBody? GetNearestDeadBody(PlayerControl playerControl,float radius)=>null;}
 public static class Helpers{public static object CreateFilter(int mask)=>new();public static List<DeadBody> GetNearestDeadBodies(Vector2 position,float radius,object filter)=>UnityEngine.Object.Bodies.ToList();}
}
namespace UnityEngine {
 public class Obj {public bool Gone;public static implicit operator bool(Obj? o)=>o is not null&&!o.Gone;}
 public class GameObject:Obj{public bool activeInHierarchy=true;public Obj? Owner;}
 public struct Vector2(float x,float y){public float x=x,y=y;public static float Distance(Vector2 a,Vector2 b)=>MathF.Sqrt((a.x-b.x)*(a.x-b.x)+(a.y-b.y)*(a.y-b.y));public static implicit operator Vector2(Vector3 v)=>new(v.x,v.y);}
 public struct Vector3(float x,float y,float z){public float x=x,y=y,z=z;}
 public struct Color{public static Color white=>new();}
 public class Renderer{public Color color;}
 public class Transform{public Vector3 position;}
 public static class Mathf{public static float Max(float a,float b)=>Math.Max(a,b);}
 public static class Time{public static float time;}
 public static class Object {
  public static readonly List<DeadBody> Bodies=new();
  public static int Scans; public static T[] FindObjectsOfType<T>(){Scans++;return Bodies.Where(b=>b).Cast<T>().ToArray();}
  public static DeadBody Instantiate(DeadBody prefab){var b=new DeadBody();Bodies.Add(b);return b;}
  public static void Destroy(GameObject go){go.Gone=true;if(go.Owner is{} o)o.Gone=true;}
 }
}
public class NetworkedPlayerInfo:Obj{public byte PlayerId;public object Role=new();public bool IsDead,Disconnected;}
public class DeadBody:Obj {public DeadBody(){gameObject.Owner=this;}public void OnClick(){byte? state=null;try{if(PaperBodyClickPatch.Prefix(this,out state)){Reported=true;PlayerControl.LocalPlayer.CmdReportDeadBody(new NetworkedPlayerInfo{PlayerId=ParentId});}}finally{PaperBodyClickPatch.Restore(state);}}public byte ParentId;public bool Reported;public string name="";public GameObject gameObject=new();public Transform transform=new();public Vector2 TruePosition=>transform.position;public Renderer[] bodyRenderers={new()};}
public class ShipStatus:Obj{public static ShipStatus Instance=new();}
public class MeetingHud:Obj{public static MeetingHud? Instance;public byte reporterId;}
public class GameManager:Obj{public static GameManager Instance=new();public DeadBody[] deadBodyPrefab={new()};}
public static class Constants{public const int NotShipMask=1;}
public class PlayerControl:Obj{
 public static PlayerControl LocalPlayer=null!;public static List<PlayerControl> AllPlayerControls=new();
 public byte PlayerId;public NetworkedPlayerInfo Data=new();public bool AmOwner,Host,moveable=true,inVent;public float MaxReportDistance=2;public Vector2 Position;
 public bool IsHost()=>Host;public bool HasDied()=>Data.IsDead;public int MeetingsStarted;public NetworkedPlayerInfo? LastReported;
 public void SetPlayerMaterialColors(Renderer r){}public Vector2 GetTruePosition()=>Position;
 public void RpcStartMeeting(NetworkedPlayerInfo target){MeetingsStarted++;LastReported=target;}
 public int NativeReports;public void CmdReportDeadBody(NetworkedPlayerInfo target){if(PaperReportPatch.Prefix(this,target))NativeReports++;}public void ReportDeadBody(NetworkedPlayerInfo target){}
}
namespace TouMarmo.Roles{public class PapetirRole{}}
namespace TouMarmo.Options{public class Number(float value){public float Value=value;}public class PapetirOptions{public Number BodyLimit=new(6),CreateDelay=new(0),CreateCooldown=new(0),ReportsRequired=new(2);}}
namespace TouMarmo.Modules {
 public static class AbilityLimits{public static int Count(float n)=>n==0?int.MaxValue:(int)n;}
 public static class FurasRuntime{public static bool Path=true;public static bool ClearPath(Vector2 a,Vector2 b)=>Path;}
 public static class MarmoSession{
  public static bool IsHost=true,InRound=true;public static List<string> Notices=new();
  public static PlayerControl? Player(byte id)=>PlayerControl.AllPlayerControls.FirstOrDefault(p=>p.PlayerId==id);
  public static bool Alive(PlayerControl? p)=>p&&p!.Data&&!p.Data.IsDead&&!p.Data.Disconnected;
  public static void Notify(string msg)=>Notices.Add(msg);
 }
 public static class DelayedRoleActions{public const byte Paper=1;public static void Request(PlayerControl owner,byte kind,byte target,float delay){}}
}
namespace TouMarmo.Modules.Papetir{public static class PaperBodyAppearance{public static void Apply(DeadBody b){}}}

public class MeetingRoomManager{public static MeetingRoomManager Instance=new();public void AssignSelf(PlayerControl source,NetworkedPlayerInfo target){}}public class HudManager:Obj{public static HudManager Instance=new();public void OpenMeetingRoom(PlayerControl p){}}

namespace TouMarmo.Modules
{
    internal static class DynamicRequirements { internal static void Invalidate() { } }
    internal static class ScaledGoalCompletion
    {
        internal static (byte Owner, int Victims)? Checked;
        internal static void CheckPapetir(PlayerControl owner, TouMarmo.Roles.PapetirRole role) =>
            Checked = (owner.PlayerId, Papetir.PapetirRuntime.Ledger.Victims(owner.PlayerId));
    }
}
