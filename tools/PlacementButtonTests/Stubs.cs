using UnityEngine;
public class RoleBehaviour:UnityEngine.Object{}
public class Info {public RoleBehaviour Role=new();public bool Disconnected;}
public class PlayerControl:UnityEngine.Object {public static PlayerControl LocalPlayer=new();public Transform transform=new();public Info Data=new();public Collider2D Collider=new();public bool Dead,AmOwner=true;}
public class MeetingHud:UnityEngine.Object {public static MeetingHud? Instance;}
public class ShipStatus:UnityEngine.Object {public static ShipStatus? Instance=new();public Dictionary<int,Room> FastRooms=new();public List<Vent> AllVents=new(){new(){Id=0},new(){Id=1}};}
public class Room {public Collider2D? roomArea;public SystemTypes RoomId;}
public enum SystemTypes{Outside,Hallway}
public class Vent:UnityEngine.Object {public int Id;public Transform transform=new();public T GetComponent<T>()where T:new()=>new();}
public class BaseKeybind{}
public static class Keybinds{public static BaseKeybind SecondaryAction=new();}
public class LoadableAsset<T>where T:new(){public T LoadAsset()=>new();}
public interface IAftermathableButton{}public interface ILegacyCapable{}
public static class MiraLocaleManager{public static string Get(string key,string fallback="")=>fallback;}
public static class LegacyAssets{public static bool IsLegacy;}
public static class LegacyCrewAssets{public static LoadableAsset<Sprite> DeployCamSprite=new();}
public static class TouCrewAssets{public static LoadableAsset<Sprite> DeployCamSprite=new();}
public static class LegacyImpAssets{public static LoadableAsset<Sprite> MineSprite=new();}
public static class TouImpAssets{public static LoadableAsset<Sprite> MineSprite=new();}
public static class TouRoleIcons{public static LoadableAsset<Sprite> Sentry=new();}
public static class TouAudio{public static object DenySound=new(),SentryPlaceSound=new(),MineSound=new();public static void PlaySound(object sound,float volume=1){} }
public static class Helpers{public static Notification CreateAndShowNotification(string s,Color c,Vector3 p,Sprite? spr=null)=>new();}
public class Notification{public void AdjustNotification(){}}
public static class TownOfUsColors {public static Color Sentry=new(),Impostor=new();}
public static class ModCompatibility{public static (bool,object?) GetPlayerElevator(PlayerControl p)=>(false,null);}
public static class PhysicsHelpers{public static bool AnythingBetween(Collider2D c,Vector3 a,Vector3 b,int mask,bool x)=>false;}
public static class Constants{public const int ShipAndAllObjectsMask=0;}
namespace UnityEngine{
 public class Object{public static implicit operator bool(Object? o)=>o is not null;public static List<T> FindObjectsOfType<T>()where T:new()=>new(){new()};}
 public class Transform:Object{public Vector3 position,localScale=new(1,1,1);}
 public struct Vector2(float x,float y){public float x=x,y=y;public static Vector2 one=>new(1,1);public static Vector2 operator*(Vector2 v,float s)=>new(v.x*s,v.y*s);public static Vector2 Scale(Vector2 a,Vector3 b)=>new(a.x*b.x,a.y*b.y);}
 public struct Vector3(float x,float y,float z){public float x=x,y=y,z=z;public static implicit operator Vector2(Vector3 v)=>new(v.x,v.y);}
 public struct Color {public static Color white=>new();public string ToTextColor()=>"";}
 public class Sprite{}
 public class GameObject {public int layer;}
 public struct Bounds {public Vector3 center;}
 public class Collider2D{public string name="";public bool isTrigger;public GameObject gameObject=new();public Bounds bounds;public bool OverlapPoint(Vector3 p)=>false;}
 public class BoxCollider2D{public Vector2 size=new(1,1);}
 public class Hits:List<Collider2D>{public Hits Where(Func<Collider2D,bool> p)=>this;public new Hits ToArray()=>this;}
 public static class Physics2D{public static Hits OverlapBoxAll(Vector3 p,Vector2 size,float angle)=>new();}
 public static class Time{public static float time;}
}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T>where T:new(){public static T Instance=new();}}
namespace MiraAPI.Utilities{}
namespace MiraAPI.Hud{
 public class CustomActionButton{public bool EffectActive;public float Timer;public int UsesLeft=5;public virtual float Cooldown=>20;public bool LimitedUses=true;public void SetTimer(float f)=>Timer=f;public void SetUses(int n)=>UsesLeft=n;}
 public static class CustomButtonManager{public static List<CustomActionButton> Buttons=new();}
 public static class CustomButtonSingleton<T>where T:new(){public static T Instance=new();}
}
namespace TownOfUs.Buttons{
 public class TownOfUsRoleButton<T>:MiraAPI.Hud.CustomActionButton{
  public virtual string Name=>"";public virtual BaseKeybind Keybind=>new();public virtual Color TextOutlineColor=>new();public virtual float EffectDuration=>3;public virtual int MaxUses=>5;public virtual LoadableAsset<Sprite> Sprite=>new();public virtual bool ZeroIsInfinite{get;set;}
  public float MapCooldown;public virtual bool Enabled(RoleBehaviour? role)=>true;public virtual void CreateButton(Transform t){}public virtual bool CanUse()=>true;public bool CanClick()=>CanUse();public virtual void ClickHandler(){OnClick();EffectActive=true;Timer=EffectDuration;UsesLeft--;}
  protected virtual void OnClick(){}protected virtual void FixedUpdate(PlayerControl p){}public void Tick(PlayerControl p)=>FixedUpdate(p);public virtual void OnEffectEnd(){EffectActive=false;Timer=Cooldown;}
 }
}
namespace TownOfUs.Modules{}
namespace TownOfUs.Options.Crewmate{}
namespace TownOfUs.Options.Roles.Crewmate{
 public enum SentryDeployedCamerasVisibility{Immediately,AfterMeeting}
 public class Setting(float v){public float Value=v;}
 public class Toggle{public bool Value;}
 public class SentryOptions{
  public float PlacementCooldown=30,MaxCamerasPlaced=4;public Setting CamerasVisibleAfter=new(3),InitialCameras=new(2),BlindspotsCount=new(0);public Toggle CanMoveWhilePlacingCameras=new();public SentryDeployedCamerasVisibility DeployedCamerasVisibility;
  public Setting Blindspot1Room=new(0),Blindspot2Room=new(0),Blindspot3Room=new(0),Blindspot4Room=new(0),Blindspot5Room=new(0),Blindspot6Room=new(0),Blindspot7Room=new(0),Blindspot8Room=new(0),Blindspot9Room=new(0),Blindspot10Room=new(0);
 }
}
namespace TownOfUs.Options.Roles.Impostor{
 public enum MineVisiblityOptions{Immediate,AfterMeeting}
 public class Setting(float v){public float Value=v;}
 public class MinerOptions{public float MineCooldown=25,MaxMines=3;public Setting MineDelay=new(3);public MineVisiblityOptions MineVisibility;}
}
namespace TownOfUs.Roles.Crewmate{
 public class SentryRole:RoleBehaviour{public bool CompletedAllTasks;public static List<Vector2> Placed=new();public static List<int> Cameras=new();public static int Reveals;public static void RpcPlaceCamera(PlayerControl p,Vector2 v)=>Placed.Add(v);public static void RpcRevealCamera(PlayerControl p,Vector2 v,float z)=>Reveals++;}
}
namespace TownOfUs.Roles.Impostor{
 public class MinerRole:RoleBehaviour{public static List<Vector3> Placed=new();public static void RpcPlaceVent(PlayerControl p,int id,Vector3 v,float z,bool immediate)=>Placed.Add(v);}
}
namespace TownOfUs.Buttons.Crewmate{
 public class SentryPortableCameraButton{public void SetActive(bool b,RoleBehaviour r){}}public class SentryPortableCameraSecondaryButton{public void SetActive(bool b,RoleBehaviour r){}}
}
namespace TouMarmo.Modules{
 public static class MarmoSession{public static bool InRound=true;public static bool Alive(PlayerControl? p)=>p!=null&&!p.Dead&&!p.Data.Disconnected;}
}
namespace MiraAPI.Events{public class RegisterEventAttribute(int priority=1000):Attribute{public int Priority=priority;}}
namespace MiraAPI.Events.Vanilla.Meeting{public class StartMeetingEvent{}}
namespace MiraAPI.Events.Vanilla.Gameplay{public class GameEndEvent{}}
namespace MiraAPI.Events.Vanilla.Player{public class PlayerDeathEvent{public PlayerControl Player=PlayerControl.LocalPlayer;}}
