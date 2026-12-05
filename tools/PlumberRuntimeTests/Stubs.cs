global using TouMarmo.Modules;
global using static TestLog;
using UnityEngine;
public static class TestLog{public static List<string> Warnings=new();public static void Warning(string s)=>Warnings.Add(s);public static void Error(string s)=>throw new Exception(s);}
namespace UnityEngine{
 public class Object{public bool Destroyed;public static implicit operator bool(Object? o)=>o is not null&&!o.Destroyed;public static void Destroy(Object? o){if(o!=null)o.Destroyed=true;}}
 public class Transform:Object{public Vector3 position;}
 public class GameObject:Object{public bool active=true;public void SetActive(bool a)=>active=a;}
 public struct Vector2(float x,float y){public float x=x,y=y;public float sqrMagnitude=>x*x+y*y;public static Vector2 operator-(Vector2 a,Vector2 b)=>new(a.x-b.x,a.y-b.y);public static float Distance(Vector2 a,Vector2 b)=>MathF.Sqrt((a-b).sqrMagnitude);public static implicit operator Vector3(Vector2 v)=>new(v.x,v.y,0);}
 public struct Vector3(float x,float y,float z){public float x=x,y=y,z=z;public static implicit operator Vector2(Vector3 v)=>new(v.x,v.y);}
 public struct Color{}
 public class Sprite{}
 public class Collider2D{public Bounds bounds=new();}public class Bounds{public Vector3 center;}
 public static class Mathf{public static float Max(float a,float b)=>Math.Max(a,b);}
 public static class Time{public static float time=100,unscaledTime=100;}
}
public class BaseKeybind{}public static class Keybinds{public static BaseKeybind PrimaryAction=new(),SecondaryAction=new();}
public class LoadableAsset<T>where T:new(){public T LoadAsset()=>new();}
public interface ILegacyCapable{}
public static class MiraLocaleManager{public static string Get(string a,string fallback)=>fallback;}
public static class TownOfUsColors{public static Color Plumber=new();}
public class RoleBehaviour:UnityEngine.Object{}
public class TaskInfo{public bool Complete;}
public class Info:UnityEngine.Object{public RoleBehaviour Role=new();public bool Disconnected;public List<TaskInfo> Tasks=new();}
public class PlayerControl:UnityEngine.Object{
 public static List<PlayerControl> AllPlayerControls=new();public static PlayerControl LocalPlayer=null!;public byte PlayerId;public Info Data=new();public Collider2D Collider=new();public Transform transform=new();public bool Host,Dead,inVent,moveable=true,CanMove=true,AmOwner;public Vector2 Position;
 public bool IsHost()=>Host;public Vector2 GetTruePosition()=>Position;public List<TownOfUs.Modifiers.DisabledModifier> Disabled=new();public IEnumerable<T> GetModifiers<T>()=>Disabled.OfType<T>();
}
public class Vent:UnityEngine.Object{public int Id;public Transform transform=new();public float UsableDistance=.8f;}
public class ShipStatus:UnityEngine.Object{public static ShipStatus? Instance=new();public List<Vent> AllVents=new();}
public class MeetingHud:UnityEngine.Object{public static MeetingHud? Instance;}
public static class Helpers{public static Vent? GetVentById(int id)=>ShipStatus.Instance?.AllVents.FirstOrDefault(v=>v.Id==id);}
public static class Constants{public const int ShipOnlyMask=512,ShipAndAllObjectsMask=6656;}
public static class PhysicsHelpers{public static bool Wall;public static int LastMask;public static bool AnythingBetween(Collider2D c,Vector3 start,Vector3 end,int mask,bool trigger){LastMask=mask;return Wall||mask!=Constants.ShipOnlyMask;}}
public class ArrowBehaviour:UnityEngine.Object{public GameObject gameObject=new();public Vector3 target;public void Update(){}}
public static class MiscUtils{public static List<ArrowBehaviour> Created=new();public static ArrowBehaviour CreateArrow(Transform parent,Color c){var a=new ArrowBehaviour();Created.Add(a);return a;}}
namespace TouMarmo.Modules{
 public static class MarmoSession{public static bool IsHost=true,InRound=true;public static PlayerControl? Player(byte id)=>PlayerControl.AllPlayerControls.FirstOrDefault(p=>p.PlayerId==id);public static bool Alive(PlayerControl? p)=>p&&!p!.Dead&&p.Data&&!p.Data.Disconnected;public static void Notify(string s){} }
 public static class AbilityLimits{public static int Count(float v)=>v<=0?int.MaxValue:(int)v;}
}
namespace TouMarmo.Assets{public static class MarmoAssets{public static LoadableAsset<Sprite> PlumberNail=new();}}
namespace MiraAPI.Events{}
namespace MiraAPI.Utilities{}
namespace MiraAPI.Modifiers{}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T>where T:new(){public static T Instance=new();}}
namespace MiraAPI.Networking{public enum MeetingCheck{OutsideMeeting}}
namespace Reactor.Networking.Rpc{public enum RpcLocalHandling{Before}}
namespace Reactor.Networking.Attributes{public class MethodRpcAttribute(uint id):Attribute{public uint Id=id;public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace TownOfUs.Modifiers{public class DisabledModifier{public bool CanUseAbilities;}}
namespace TownOfUs.Options.Roles.Crewmate{public class PlumberOptions{public float MaxTrappedVents=3,HitsRequiredToKill=3,TrapCooldown=25,VentSenseDelay=1;public float FlushCooldown=25,FlushDuration=3;public bool TaskUses=true,VentSenseArrows=true;}}
namespace TownOfUs.Roles.Crewmate{public class PlumberRole:RoleBehaviour{public static int Flushes;public static void RpcPlumberFlush(PlayerControl p)=>Flushes++;}}
namespace TownOfUs.Networking{
 public enum TownOfUsRpc:uint{PlumberPlaceNail=1101,PlumberVentEntry=1102}
 public static class Network{public static int Kills;public static bool IgnoredShield;public static void RpcSpecialMurder(this PlayerControl p,PlayerControl victim,MiraAPI.Networking.MeetingCheck check,bool isIndirect,bool ignoreShield,bool resetKillTimer,bool teleportMurderer,bool showKillAnim,bool playKillSound,string causeOfDeath){Kills++;IgnoredShield=ignoreShield;victim.Dead=true;}}
}
namespace MiraAPI.Hud{
 public class CustomActionButton{public float Timer;public int UsesLeft;public virtual float Cooldown=>25;public virtual int MaxUses=>3;public virtual bool ZeroIsInfinite{get;set;}public bool LimitedUses=>!(ZeroIsInfinite&&MaxUses==0);public void SetUses(int n)=>UsesLeft=n;public void SetTimer(float t)=>Timer=t;}
 public static class CustomButtonSingleton<T>where T:new(){public static T Instance=new();}
}
namespace TownOfUs.Buttons{
 public class TownOfUsVentRoleButton<T>:MiraAPI.Hud.CustomActionButton{
  public virtual string Name=>"";public virtual BaseKeybind Keybind=>new();public virtual Color TextOutlineColor=>new();public virtual float EffectDuration=>0;public virtual LoadableAsset<Sprite> Sprite=>new();public GameObject? DisableSprite;public float MapCooldown;public Vent? Target;
  public virtual Vent? GetTarget()=>null;public virtual bool IsTargetValid(Vent? v)=>v!=null;public virtual bool CanUse(){Target=GetTarget();return PlayerControl.LocalPlayer.CanMove&&!MeetingHud.Instance&&!PlayerControl.LocalPlayer.Disabled.Any(m=>!m.CanUseAbilities)&&Timer<=0&&Target!=null&&(!LimitedUses||UsesLeft>0);}
  public bool CanClick()=>CanUse();public virtual void ClickHandler(){OnClick();}protected virtual void OnClick(){}public virtual void FixedUpdateHandler(PlayerControl p){CanUse();}
 }
}
public static class LegacyAssets{public static bool IsLegacy;}
public static class LegacyCrewAssets{public static LoadableAsset<Sprite> FlushSprite=new();}
public static class TouCrewAssets{public static LoadableAsset<Sprite> FlushSprite=new();}
