global using TouMarmo.Modifiers;
global using TouMarmo.Modules;
global using MiraAPI.Utilities;
public class RoleBehaviour { public PlayerControl Player=null!; public bool Impostor,Crew=true;public bool IsCrewmate()=>Crew; }
public class AssignmentBase{public bool BaseAllowed=true;public virtual bool IsModifierValidOn(RoleBehaviour role)=>BaseAllowed;}
public class Info { public RoleBehaviour Role=new(); public bool Dead,Disconnected; }
public class ModifierComponent(PlayerControl owner){ public T? GetModifier<T>() where T:class=>owner.GetModifier<T>(); }
public class PlayerControl
{
 public bool TryGetComponent<T>(out T component){component=(T)(object)new ModifierComponent(this);return true;}
 public static List<PlayerControl> AllPlayerControls=new();public static PlayerControl LocalPlayer=null!;
 public byte PlayerId;public Info Data=new();public bool Host,moveable=true,inVent,isKilling;
 public List<object> Modifiers=new();public int Murders;
 public bool AmOwner=>this==LocalPlayer; public bool HasDied()=>Data.Dead; public bool IsHost()=>Host;
 public T? GetModifier<T>() where T:class=>Modifiers.OfType<T>().FirstOrDefault();
 public bool HasModifier<T>()=>Modifiers.OfType<T>().Any();
 public bool TryGetModifier<T>(out T? mod) where T:class{mod=GetModifier<T>();return mod!=null;}
 public void RpcMeetingMurder(PlayerControl victim,MeetingAnimation anim,int id,string causeOfDeath=""){Murders++;victim.Data.Dead=true;}
 public static implicit operator bool(PlayerControl? p)=>p!=null;
}
public class MeetingHud{public static MeetingHud? Instance;public MeetingStates state=MeetingStates.NotVoted;public enum MeetingStates{Discussion,NotVoted,Voted,Proceeding,Results}public static implicit operator bool(MeetingHud? m)=>m!=null;}
public enum MeetingAnimation{PlayerNameplateAnimation}public enum DeathAnimType{Nameplate}
public static class CustomTouMurderRpcs{public static int GetRandomMeetingAnim(DeathAnimType type)=>0;}
public class DummyMenu{public int Closed,Hidden;public void Close()=>Closed++;public void HideButtons()=>Hidden++;public void HideSingle(byte id)=>Hidden++;}
public static class MeetingMenu{public static List<DummyMenu> Instances=new();}
public static class Seq{public static void Do<T>(this IEnumerable<T> items,Action<T> action){foreach(var item in items)action(item);}}
public class DummyNotification{public void AdjustNotification(){}}
public static class Helpers{public static DummyNotification CreateAndShowNotification(string s,UnityEngine.Color color,UnityEngine.Vector3 position,object? spr=null)=>new();}
public class DummyAsset{public object LoadAsset()=>new();}
public static class TouModifierIcons{public static DummyAsset DoubleShot=new();}public static class TouRoleIcons{public static DummyAsset Vigilante=new();}
public static class TownOfUsColors{public static UnityEngine.Color Impostor,ImpSoft,Vigilante;}
public static class TextColor{public static string ToTextColor(this UnityEngine.Color c)=>"";}
public static class TownOfUsPlugin{public static System.Globalization.CultureInfo Culture=>System.Globalization.CultureInfo.InvariantCulture;}
public static class MiraLocaleManager{public static string Get(string s,string fallback="")=>fallback;}
public static class MiscUtils{public static System.Collections.IEnumerator CoFlash(UnityEngine.Color color){yield break;}}
namespace UnityEngine{public struct Color{public static Color white;}public struct Vector3(float x,float y,float z){}}
namespace MiraAPI.Modifiers{}
namespace MiraAPI.Utilities{public static class Utils{public static bool IsImpostorAligned(this PlayerControl p)=>p.Data.Role.Impostor;}}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}}
namespace MiraAPI.Networking{}
namespace MiraAPI.Events{public class RegisterEventAttribute(int priority=0):System.Attribute{}}
namespace MiraAPI.Events.Vanilla.Gameplay{public class RoundStartEvent{public bool TriggeredByIntro;}public class GameEndEvent{}}
namespace MiraAPI.Events.Vanilla.Meeting{public class StartMeetingEvent{}public class EndMeetingEvent{}}
namespace MiraAPI.Events.Vanilla.Meeting.Voting{public class VotingCompleteEvent{}}
namespace Reactor.Networking.Attributes{public class MethodRpcAttribute(uint id):System.Attribute{public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace Reactor.Networking.Rpc{public enum RpcLocalHandling{Before}}
namespace Reactor.Utilities{public static class Coroutines{public static void Start(System.Collections.IEnumerator e){while(e.MoveNext()){}}}}
namespace TouMarmo.Modifiers{public class BallisticShieldModifier{public TouMarmo.Modules.BallisticShield.BallisticShieldState State=new();}}
namespace TouMarmo.Modules{
 public static class MarmoSession{
  public static bool GameActive=true;public static bool InRound=>GameActive&&!MeetingHud.Instance;
  public static bool IsHost=>PlayerControl.LocalPlayer.Host;
  public static bool Alive(PlayerControl? p)=>p!=null&&!p.Data.Dead&&!p.Data.Disconnected;
  public static PlayerControl? Player(byte id)=>PlayerControl.AllPlayerControls.FirstOrDefault(p=>p.PlayerId==id);
  public static List<(byte Reader,string Text)> Notifications=new();public static void Notify(string text)=>Notifications.Add((PlayerControl.LocalPlayer.PlayerId,text));
 }
}
namespace TownOfUs.Options{public class Toggle{public bool Value=true;}public class AssassinOptions{public Toggle ImpAssassinMultiKill=new(),NeutAssassinMultiKill=new();}}
namespace TownOfUs.Options.Roles.Crewmate{public class VigilanteOptions{public bool VigilanteMultiKill=true,InfiniteSafeShots;}}
namespace TownOfUs.Modifiers.Crewmate{public class OracleBlessedModifier{public PlayerControl Oracle=null!;}public class ImitatorCacheModifier{}}
namespace TownOfUs.Roles.Crewmate{
 public class VigilanteRole:RoleBehaviour{public int MaxKills=3,SafeShotsLeft=2,BlockedUi;public void OnBallisticShieldBlock()=>BlockedUi++;}
 public static class OracleRole{public static void RpcOracleBlessNotify(PlayerControl p,PlayerControl oracle,PlayerControl victim){}}
}
namespace TownOfUs.Roles.Neutral{public class DoomsayerRole:RoleBehaviour{public int Guesses,BlockedUi;public void OnBallisticShieldBlock(byte target)=>BlockedUi++;}}
namespace TownOfUs.Modifiers.Game.Assailant{
 public class DoubleShotModifier{public bool Used;}
 public class AssassinModifier{public PlayerControl Player=null!;public int maxKills=3,BlockedUi;public bool IsImpostorAssassin=>Player.Data.Role.Impostor;public string LastGuessedItem="";public PlayerControl? LastAttemptedVictim;public void OnBallisticShieldBlock()=>BlockedUi++;}
}
namespace TownOfUs.Modules{}
