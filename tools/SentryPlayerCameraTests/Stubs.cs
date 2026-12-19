global using static Logs;
namespace UnityEngine
{
 public static class Time{public static float time;}
 public static class Mathf{public static float Max(float x,float y)=>Math.Max(x,y);}
 public record struct Vector2(float x,float y)
 {public static float Distance(Vector2 a,Vector2 b)=>MathF.Sqrt((a.x-b.x)*(a.x-b.x)+(a.y-b.y)*(a.y-b.y));}
}
public class Info
{
 public object Role=new();public bool Disconnected,IsDead;
 public static implicit operator bool(Info? v)=>v!=null;
}
public class PlayerControl
{
 public static PlayerControl LocalPlayer=null!;
 public Info Data=new();public byte PlayerId;
 public bool moveable=true,inVent,Host;
 public bool AmOwner=>this==LocalPlayer;
 public UnityEngine.Vector2 position;
 public UnityEngine.Transform transform=>new(){position=new(position.x,position.y,0)};
 public NetTransform NetTransform=new();
 public UnityEngine.Vector2 GetTruePosition()=>position;
 public static implicit operator bool(PlayerControl? p)=>p!=null;
}
public static class MeetingHud{public static bool Instance;}
namespace TownOfUs.Roles.Crewmate{public class SentryRole{}}
namespace TownOfUs.Options.Roles.Crewmate
{public class SentryOptions{public bool CanMoveWhileViewingCameras;public float PlayerCamerasPerRound=2,PlayerCameraCooldown=25,PlayerCameraSignalDuration=5,PlayerCameraSignalLossDuration=3;}}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}}
namespace MiraAPI.Networking{public static class Net{public static bool IsHost(this PlayerControl p)=>p.Host;}}
namespace MiraAPI.Events{public class RegisterEventAttribute(int priority=0):System.Attribute{}}
namespace MiraAPI.Events.Vanilla.Meeting{public class StartMeetingEvent{}}
namespace MiraAPI.Events.Vanilla.Gameplay{public class GameEndEvent{}public class RoundStartEvent{public bool TriggeredByIntro;}}
namespace Reactor.Networking.Rpc{public enum RpcLocalHandling{Before}}
namespace Reactor.Networking.Attributes
{public class MethodRpcAttribute(uint id):System.Attribute{public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace TouMarmo.Modules
{
 public static class MarmoSession
 {
  public static bool Host=true,InRound=true;public static bool IsHost=>Host;
  public static Dictionary<byte,PlayerControl> Players=new();
  public static PlayerControl? Player(byte id)=>Players.GetValueOrDefault(id);
  public static bool Alive(PlayerControl? p)=>p!=null&&!p.Data.IsDead&&!p.Data.Disconnected;
 }
 public static class FurasRuntime{public static bool Path=true;public static bool ClearPath(UnityEngine.Vector2 a,UnityEngine.Vector2 b)=>Path;}
}

namespace TownOfUs.Options{}
public class NetTransform{public void Halt(){}}
public enum StringNames{None}
public interface IHudOverrideTask{}
public static class PlayerTask{public static bool Comms;public static bool PlayerHasTaskOfType<T>(PlayerControl p)=>Comms;}
public class SystemConsole:UnityEngine.Object{public Minigame MinigamePrefab=new PlanetSurveillanceMinigame();}
public class ShipStatus:UnityEngine.Object
{
 public static ShipStatus Instance=new();
 public SurvCamera[] AllCameras=Array.Empty<SurvCamera>();
 public SystemConsole[] Consoles={new()};
 public T[] GetComponentsInChildren<T>(bool include)=>Consoles.Cast<T>().ToArray();
}
public class SurvCamera:UnityEngine.Object
{
 public PowerTools.SpriteAnim[] Images=Array.Empty<PowerTools.SpriteAnim>();
 public UnityEngine.GameObject gameObject=new();
 public string CamName="";public StringNames NewName;public float CamSize,CamAspect;
 public UnityEngine.Vector3 Offset;
}
public class Minigame:UnityEngine.Object
{
 public static Minigame? Instance;
 public T? TryCast<T>() where T:class=>this as T;
 public virtual void Close(){Instance=null;}
}
public class Label{public UnityEngine.GameObject gameObject=new();public string text="";}
public class PlanetSurveillanceMinigame:Minigame
{
 public UnityEngine.Camera Camera=new();
 public UnityEngine.Material DefaultMaterial=new(),StaticMaterial=new();
 public UnityEngine.MeshRenderer ViewPort=new();
 public Label SabText=new(),LocationName=new();
 public UnityEngine.RenderTexture texture=new();
 public int currentCamera;
 public SurvCamera[] survCameras=Array.Empty<SurvCamera>();
 public void Begin(object? task){Instance=this;survCameras=ShipStatus.Instance.AllCameras;ViewPort.sharedMaterial=DefaultMaterial;}
 public void Update(){}
 public override void Close(){TouMarmo.Modules.Sentry.PlayerCameraClosePatch.Prefix(this);base.Close();}
 public void OnDestroy(){}
}
namespace PowerTools{public class SpriteAnim{public bool enabled;}}
namespace TownOfUs.Patches.PrefabChanging{public static class PrefabLoader{public static ShipStatus Polus=new();}}
namespace HarmonyLib
{
 [System.AttributeUsage(System.AttributeTargets.Class|System.AttributeTargets.Method)]
 public class HarmonyPatch:System.Attribute{public HarmonyPatch(System.Type t,string m){}}
 public class HarmonyPostfix:System.Attribute{}
 public class HarmonyPrefix:System.Attribute{}
 public class HarmonyPriority(int p):System.Attribute{}
 public static class Priority{public const int Last=0;}
}
namespace UnityEngine
{
 public class Object
 {
  public bool Destroyed;
  public Transform transform=new();
  public string name="";
  public static implicit operator bool(Object? o)=>o!=null&&!o.Destroyed;
  public static void Destroy(Object? o){if(o!=null)o.Destroyed=true;}
  public static T Instantiate<T>(T prefab,Transform parent,bool world) where T:Object,new()=>(T)System.Activator.CreateInstance(prefab.GetType())!;
 }
 public class GameObject:Object
 {
  public GameObject(string n=""){name=n;}
  public bool activeSelf;public void SetActive(bool active)=>activeSelf=active;
 public T[] GetComponentsInChildren<T>(bool include)=>Array.Empty<T>();
  public T AddComponent<T>() where T:Object,new()=>new(){transform=transform};
 }
 public class Transform{public Vector3 position,localPosition;public void SetParent(Transform parent,bool world){}}
 public record struct Vector3(float x,float y,float z){public static Vector3 zero=>new();}
 public class Camera:Object{public static Camera main=new();public bool enabled=true;}
 public class RenderTexture:Object{}
 public class Material:Object
 {
  public Material(){}public Material(Material m){}
  public void SetTexture(string key,RenderTexture value){}
 }
 public class Renderer:Object{public bool enabled=true;}
 public class Collider2D:Object{public bool enabled=true;}
 public class MeshRenderer:Object{public Material sharedMaterial=new();}
}
namespace UnityEngine{public static partial class Dummy{}}
public static class Logs{public static void Warning(string t){}public static void Error(string t)=>throw new Exception(t);}

namespace TownOfUs.Utilities{public static class SentryCameraUtilities{public static SurvCamera FindCameraTemplate()=>new();}}