global using TouMarmo.Modules;
global using TouMarmo.Roles;
global using TouMarmo.Options;
global using TouMarmo.Buttons;
namespace UnityEngine {
 public class Object {public static implicit operator bool(Object? o)=>o is not null;public static void Destroy(Object o){} }
 public class Transform:Object {public Object gameObject=new();public Transform? Find(string n)=>null;}
 public class GameObject:Object {public void SetActive(bool b){} }
 public struct Vector2(float x,float y) {public float x=x,y=y;public static float Distance(Vector2 a,Vector2 b)=>(float)Math.Sqrt(Math.Pow(a.x-b.x,2)+Math.Pow(a.y-b.y,2));}
 public static class Time{public static float time,unscaledTime;}
 public static class Mathf{public static float Max(float a,float b)=>Math.Max(a,b);}
}
public class RoleBehaviour:UnityEngine.Object {public bool CanUseKillButton;}
public class Info:UnityEngine.Object {public RoleBehaviour Role=new();public bool Disconnected;}
public class PlayerControl:UnityEngine.Object {
 public static PlayerControl LocalPlayer=null!;public static List<PlayerControl> AllPlayerControls=new();
 public byte PlayerId;public bool moveable=true,inVent,Dead,Host;public Info Data=new();public UnityEngine.Vector2 Position;
 public float killTimer;public float GetKillCooldown()=>28;public void SetKillTimer(float n)=>killTimer=n;
 public UnityEngine.Vector2 GetTruePosition()=>Position;
 public bool IsHost()=>Host;
 public List<TownOfUs.Modifiers.DisabledModifier> Disabled=new();
 public IEnumerable<T> GetModifiers<T>()=>Disabled.OfType<T>();
}
public class MeetingHud:UnityEngine.Object {public static MeetingHud? Instance;}
public class LogicOptions {public float GetPlayerSpeedMod(PlayerControl pc)=>1;}
public class InventoryTab:UnityEngine.Object{}
public class PetsTab:InventoryTab {}
public class HatsTab:InventoryTab {public UnityEngine.Transform transform=new();public void OnEnable(){} }
namespace HarmonyLib {
 [AttributeUsage(AttributeTargets.Class|AttributeTargets.Method,AllowMultiple=true)]public class HarmonyPatch:Attribute{public HarmonyPatch(){}public HarmonyPatch(Type t,string m){}}
 public class HarmonyPostfix:Attribute{}public class HarmonyPrefix:Attribute{}public class HarmonyPriority(int n):Attribute{}
 public static class Priority{public const int First=800,Last=0;}
}
namespace MiraAPI.Events {public class RegisterEventAttribute(int p=1000):Attribute{public int Priority=p;}}
namespace MiraAPI.Events.Vanilla.Meeting {public class StartMeetingEvent{}}
namespace MiraAPI.Events.Vanilla.Gameplay {public class GameEndEvent{}public class RoundStartEvent{public bool TriggeredByIntro;}}
namespace MiraAPI.GameOptions {public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}}
namespace MiraAPI.Networking{public enum MeetingCheck{Ignore}}
namespace MiraAPI.Modifiers{}
namespace Reactor.Networking.Rpc {public enum RpcLocalHandling{Before}}
namespace Reactor.Networking.Attributes {public class MethodRpcAttribute(int id):Attribute{public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace TownOfUs.Events.TouEvents{}
namespace TownOfUs.Modifiers{public class DisabledModifier{public bool CanUseAbilities;}}
namespace TownOfUs.Networking {
 public static class Network {
  public static List<(byte owner,byte victim)> Kills=new();
  public static void RpcSpecialMurder(this PlayerControl p,PlayerControl victim,MiraAPI.Networking.MeetingCheck meeting,bool isIndirect,bool ignoreShield,bool resetKillTimer,bool createDeadBody,bool teleportMurderer,bool showKillAnim,string causeOfDeath){victim.Dead=true;Kills.Add((p.PlayerId,victim.PlayerId));}
 }
}
namespace TouMarmo.Options {
 public class Setting(float v){public float Value=v;}
 public class Toggle(bool value){public bool Value=value;} public class PelicanOptions {public Toggle ReduceBelowFive=new(false); public Setting RequiredSwallows=new(4),SwallowCooldown=new(25),SwallowDelay=new(3),SwallowedSpeed=new(.85f);}
}
namespace TouMarmo.Roles {
 public class PelicanRole:RoleBehaviour{}public class PapetirRole:RoleBehaviour{}public class BanditRole:RoleBehaviour{}public class DoctorRole:RoleBehaviour{}public class ExorcistRole:RoleBehaviour{}public class FurasRole:RoleBehaviour{}public class NecromancerRole:RoleBehaviour{}public class SweetsRole:RoleBehaviour{}public class GravediggerRole:RoleBehaviour{}public class ManipulatorRole:RoleBehaviour{}public class ComposterRole:RoleBehaviour{}
}
namespace TownOfUs.Roles.Crewmate {public class PlumberRole:RoleBehaviour{}}
namespace TouMarmo.Modules {
 public static class DynamicRequirements {public static int AliveNow()=>PlayerControl.AllPlayerControls.Count(MarmoSession.Alive);public static int Effective(float n)=>RequirementRules.Effective((int)n,AliveNow());} public static class MarmoSession {
  public static bool IsHost=true,InRound=true;
  public static PlayerControl? Player(byte id)=>PlayerControl.AllPlayerControls.Find(p=>p.PlayerId==id);
  public static bool Alive(PlayerControl? p)=>p!=null&&!p.Dead&&!p.Data.Disconnected;
 }
 public class Opts {public TouMarmo.Options.Setting Cooldown=new(21),PrayerCooldown=new(23),ControlCooldown=new(24),PlaceCooldown=new(26),KillCooldown=new(27),FlowerCooldown=new(29),BuryCooldown=new(31);}
 public class State {public float ReadyAt,DragReadyAt,PlaceReadyAt,KillReadyAt,KillAt;public int Uses=2,Progress=7;}
 public class StateStore {private readonly Dictionary<byte,State> values=new();public State For(PlayerControl p){if(!values.TryGetValue(p.PlayerId,out var s))values[p.PlayerId]=s=new();return s;}}
 public static class FurasRuntime {static StateStore store=new();public static State For(PlayerControl p)=>store.For(p);public static Opts Options=new();public static bool Path=true;public static bool ClearPath(UnityEngine.Vector2 a,UnityEngine.Vector2 b)=>Path;}
 public static class BanditRuntime {static StateStore store=new();public static State For(PlayerControl p)=>store.For(p);public static Opts Options=new();}
 public static class DoctorRuntime {static StateStore store=new();public static State For(PlayerControl p)=>store.For(p);public static Opts Options=new();}
 public static class ExorcistRuntime {static StateStore store=new();public static State For(PlayerControl p)=>store.For(p);public static Opts Options=new();}
 public static class NecromancerRuntime {static StateStore store=new();public static State For(PlayerControl p)=>store.For(p);public static Opts Options=new();}
 public static class SweetsRuntime {static StateStore store=new();public static State For(PlayerControl p)=>store.For(p);public static Opts Options=new();}
}
namespace TouMarmo.Modules.Gravedigger {public static class GravediggerRuntime{static StateStore store=new();public static State For(PlayerControl p)=>store.For(p);public static Opts Options=new();}}
namespace TouMarmo.Modules.Manipulator {public static class ManipulatorRuntime{public static float Range=>1.5f;public static Dictionary<byte,float> Ready=new();public static void ResetCooldown(PlayerControl p)=>Ready[p.PlayerId]=UnityEngine.Time.time+32;}}
namespace TownOfUs.Modules.Plumber {public static class PlumberNailRuntime{public static Dictionary<byte,float> Ready=new();public static void ResetCooldown(PlayerControl p)=>Ready[p.PlayerId]=UnityEngine.Time.time+33;}}
namespace TouMarmo.Modules.Papetir {
 public static class PapetirRuntime {
  public static Dictionary<byte,float> Ready=new();public static int Created;public static UnityEngine.Vector2 SpawnPosition;public static bool CanCreate(PlayerControl p)=>MarmoSession.InRound&&MarmoSession.Alive(p)&&p.Data.Role is PapetirRole&&p.moveable&&!p.inVent&&UnityEngine.Time.time>=Ready.GetValueOrDefault(p.PlayerId);
  public static bool CanFinishCreate(PlayerControl p)=>MarmoSession.InRound&&!MeetingHud.Instance&&MarmoSession.Alive(p)&&p.Data.Role is PapetirRole&&UnityEngine.Time.time>=Ready.GetValueOrDefault(p.PlayerId);
  public static void CompleteCreate(PlayerControl p,UnityEngine.Vector2 position){if(CanFinishCreate(p)){SpawnPosition=position;Created++;ResetCooldown(p);}}
  public static void ResetCooldown(PlayerControl p)=>Ready[p.PlayerId]=UnityEngine.Time.time+34;
 }
}
namespace MiraAPI.Hud {
 public class Text {public string text="";public UnityEngine.GameObject gameObject=new();}
 public class Button:UnityEngine.Object {public Text cooldownTimerText=new();public void SetFillUp(float a,float b){} }
 public class CustomActionButton {public float Timer,Cooldown=18;public int UsesLeft=2;public bool EffectActive=true;public RoleBehaviour? ForRole;public Button Button=new();public bool Enabled(RoleBehaviour r)=>r==ForRole;public void SetTimer(float n)=>Timer=n;}
 public static class CustomButtonManager {public static List<CustomActionButton> Buttons=new();}
 public static class CustomButtonSingleton<T> where T:new(){public static T Instance=new();}
}
namespace TouMarmo.Buttons {public class ExorcistDragDropButton:MiraAPI.Hud.CustomActionButton{}public class TestButton:MiraAPI.Hud.CustomActionButton{}}
namespace TownOfUs.Buttons.Crewmate {public class PlumberNailButton:MiraAPI.Hud.CustomActionButton{}}
namespace CorsacCosmetics.Components {public class InventoryTabPaginationBehaviour:UnityEngine.Object {public int CurrentTab;public void Setup(InventoryTab inventoryTab,int maxTab,Func<string> getTextFunction){} }}
namespace CorsacCosmetics.Patches {public static class HatsTabPatches{} public static class PetsTabPatches{}}
namespace TouMarmo.Modules.Cosmetics {public static class HeadHatCollection{public static bool Contains(string id)=>id.StartsWith("mtou.head");}}



namespace TouMarmo.Modules.Cosmetics {public static class MiniMarmoladaPet { public const string ProductId="mtou.pet.mini_marmolada"; public static bool IsMtouPet(string id)=>id==ProductId||id=="mtou.pet.og_marmolada";} }

namespace TouMarmo.Roles{public class MechanicRole:RoleBehaviour{}public class LoanSharkRole:RoleBehaviour{}}
namespace TouMarmo.Modules{public static class SupportRoleRuntime{
 public static int Completed;public static byte Target;
 public static bool CanTarget(PlayerControl p,PlayerControl? t)=>MarmoSession.Alive(p)&&MarmoSession.Alive(t);
 public static bool CanFinish(PlayerControl p,byte t,bool loan)=>MarmoSession.Alive(p)&&MarmoSession.Alive(MarmoSession.Player(t))&&(loan?p.Data.Role is LoanSharkRole:p.Data.Role is MechanicRole);
 public static void Complete(PlayerControl p,byte t,bool loan){Completed++;Target=t;}
}}

namespace TouMarmo.Roles{public class DictatorRole:RoleBehaviour{}}
namespace TouMarmo.Modules{public static class DictatorRuntime{
 public static int Completed;public static bool CanTake(PlayerControl p,PlayerControl? t)=>MarmoSession.Alive(p)&&MarmoSession.Alive(t);
 public static bool CanFinish(PlayerControl p,byte t)=>MarmoSession.Alive(p)&&MarmoSession.Alive(MarmoSession.Player(t))&&p.Data.Role is DictatorRole;
 public static void Complete(PlayerControl p,byte t){Completed++;}
}}
