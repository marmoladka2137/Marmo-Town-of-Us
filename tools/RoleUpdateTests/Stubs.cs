global using MiraAPI.Utilities;
global using TownOfUs.Utilities;
public class RoleBehaviour
{
 public AmongUs.GameOptions.RoleTeamTypes TeamType;
 public bool Wins;
 public float AbilityDistance=1.8f;public float GetAbilityDistance()=>AbilityDistance;
 public virtual bool DidWin(AmongUs.GameOptions.GameOverReason r)=>Wins;
 public string GetRoleName()=>GetType().Name;
}
public class Info
{
 public RoleBehaviour Role=new();public bool Disconnected,Dead;public string PlayerName="Player";public List<TaskInfo> Tasks=new();
 public static implicit operator bool(Info? d)=>d!=null;
}
public class TaskInfo{public bool Complete;}
public class PlayerControl
{
 public static PlayerControl LocalPlayer=null!;
 public static List<PlayerControl> AllPlayerControls=new();
 public byte PlayerId;public Info Data=new();public bool Host;public float killTimer;
 public bool moveable=true,inVent;public UnityEngine.Vector2 Position;public UnityEngine.Vector2 GetTruePosition()=>Position;
 public bool AmOwner=>this==LocalPlayer;
 public bool HasDied()=>Data.Dead;
 public List<MiraAPI.Modifiers.BaseModifier> Modifiers=new();
 public bool HasModifier<T>()=>Modifiers.OfType<T>().Any();
 public IEnumerable<T> GetModifiers<T>()=>Modifiers.OfType<T>();
 public void RemoveModifier(MiraAPI.Modifiers.BaseModifier modifier)=>Modifiers.Remove(modifier);
 public void RemoveModifier(TownOfUs.Modifiers.ArrowTargetModifier modifier)=>Modifiers.Remove(modifier);
 public void AddModifier<T>(params object[] args) where T:MiraAPI.Modifiers.BaseModifier
 {var mod=(T)Activator.CreateInstance(typeof(T),args)!;mod.Player=this;mod.ModifierComponent=new(){Player=this};Modifiers.Add(mod);mod.OnActivate();}
 public void SetKillTimer(float t)=>killTimer=t;
 public static implicit operator bool(PlayerControl? p)=>p!=null;
}
public class MeetingHud{public static MeetingHud? Instance;public MeetingStates state;public enum MeetingStates{Discussion,NotVoted,Voted,Proceeding,Results}public static implicit operator bool(MeetingHud? m)=>m!=null;}
public static class ExileController{public static bool Instance;}
namespace AmongUs.GameOptions
{
 public enum RoleTeamTypes{Crewmate,Impostor}
 public enum GameOverReason{CrewmatesByVote,CrewmatesByTask,ImpostorsByKill,ImpostorsByVote,ImpostorsBySabotage,CrewmateDisconnect,Custom}
}
namespace MiraAPI.Modifiers{
 public class BaseModifier{public PlayerControl Player=null!;public ModifierComponent? ModifierComponent;public virtual void OnActivate(){}}
 public class ModifierComponent{public PlayerControl Player=null!;public void RemoveModifier(BaseModifier mod)=>Player.Modifiers.Remove(mod);}
}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}}
namespace MiraAPI.Utilities{public static class Ext{public static bool IsImpostorAligned(this PlayerControl p)=>p.Data.Role.TeamType==AmongUs.GameOptions.RoleTeamTypes.Impostor;}}
namespace MiraAPI.Events{public class RegisterEventAttribute(int priority=0):System.Attribute{}}
namespace MiraAPI.Events.Mira{public class MiraButtonClickEvent{public object Button=new();}}
namespace TownOfUs.Events{public class ExtendedMiraButtonClickEvent:MiraAPI.Events.Mira.MiraButtonClickEvent{public bool IgnoreDefense;}}
namespace MiraAPI.Events.Vanilla.Gameplay
{
 public class BeforeMurderEvent{public bool IgnoreDefense;public PlayerControl Source=null!,Target=null!;}
 public class AfterMurderEvent{public PlayerControl Source=null!,Target=null!;}
 public class RoundStartEvent{public bool TriggeredByIntro;}public class GameEndEvent{}
}
namespace MiraAPI.Events.Vanilla.Meeting{public class StartMeetingEvent{}}
namespace MiraAPI.Events.Vanilla.Meeting.Voting
{
 public class VoteData{public PlayerControl Owner=null!;public int Count;public void VoteForPlayer(byte id)=>Count++;}
 public class HandleVoteEvent{public VoteData VoteData=new();public byte TargetId;}
}
namespace TownOfUs.Buttons{public interface IKillButton{}}
namespace MiraAPI.Hud
{
 public class CustomActionButton<T>{public T? Target;public bool CanClick()=>true;}
 public class Button{public float Timer;public bool Enabled(RoleBehaviour r)=>true;public void SetTimer(float t)=>Timer=t;}
 public static class CustomButtonManager{public static List<Button> Buttons=new();}
}
namespace TownOfUs.Modifiers.Game.Assailant{public class DoubleShotModifier:MiraAPI.Modifiers.BaseModifier{}public class OverclockerModifier:MiraAPI.Modifiers.BaseModifier{}}
namespace TownOfUs.Modifiers.Game.Impostor{public class TelepathModifier:MiraAPI.Modifiers.BaseModifier{}}
namespace TouMarmo.Modifiers{public class TripleShotModifier:TownOfUs.Modifiers.Game.Assailant.DoubleShotModifier{}}
namespace TouMarmo.Options{public class AssailantModifiersOptions{public bool DoubleShotGuessable,TripleShotGuessable;}}
namespace TownOfUs.Options.Modifiers.Assailant{public class OverclockerOptions{public bool CanBeGuessed;}}
namespace TownOfUs.Options.Modifiers.Impostor{public class TelepathOptions{public float KillCooldownReduction;}}
namespace TownOfUs.Options.Roles.Crewmate{public class SnitchOptions{public bool ProtectedUntilRevealed;}public class HaunterOptions{public float TasksRequiredForArrows=3;public bool SeesImpostorArrows,ImpostorsSeeArrow;}}
namespace TownOfUs.Roles.Crewmate{public class SnitchRole:RoleBehaviour{public bool OnLastTask;}public class MonarchRole:RoleBehaviour{public bool BonusVote;}public class HaunterRole:RoleBehaviour{public PlayerControl Player=null!;public bool GhostActive=true;}}
namespace TownOfUs.Roles
{
 public enum RoleAlignment{NeutralBenign,NeutralKilling,NeutralEvil,NeutralOutlier,Crewmate,ImpostorKilling}
 public interface ITownOfUsRole{MiraAPI.Roles.ModdedRoleTeams Team{get;}RoleAlignment RoleAlignment{get;}}
}
namespace TownOfUs.Roles.Neutral{public class SurvivorRole:RoleBehaviour{}public class ChefRole:RoleBehaviour{}public class MercenaryRole:RoleBehaviour{}}
namespace TownOfUs.Roles.Neutral{public class VampireRole:RoleBehaviour,TownOfUs.Roles.ITownOfUsRole{public MiraAPI.Roles.ModdedRoleTeams Team=>MiraAPI.Roles.ModdedRoleTeams.Custom;public TownOfUs.Roles.RoleAlignment RoleAlignment=>TownOfUs.Roles.RoleAlignment.NeutralKilling;}}
namespace TownOfUs.Options.Roles.Neutral{public class SurvivorOptions{public bool CanJoinImpostors=true,CanJoinNeutrals=true;public float CheckCooldown=25,ChecksPerRound=1;}}
class SoloRole:RoleBehaviour,TownOfUs.Roles.ITownOfUsRole
{public MiraAPI.Roles.ModdedRoleTeams Team=>MiraAPI.Roles.ModdedRoleTeams.Custom;public TownOfUs.Roles.RoleAlignment RoleAlignment=>TownOfUs.Roles.RoleAlignment.NeutralKilling;}
namespace MiraAPI.Roles{public enum ModdedRoleTeams{Custom}}
namespace TownOfUs.Modules{public static class History{public static RoleBehaviour GetRoleWhenAlive(this PlayerControl p)=>p.Data.Role;}}
namespace MiraAPI.Networking{public static class Net{public static bool IsHost(this PlayerControl p)=>p.Host;}}
namespace Reactor.Networking.Attributes{public class MethodRpcAttribute(uint id):System.Attribute{public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace Reactor.Networking.Rpc{public enum RpcLocalHandling{Before}}
namespace UnityEngine{public static class Mathf{public static float Max(float x,float y)=>System.Math.Max(x,y);}public static class Time{public static float time;}public struct Vector2{public float x,y;public Vector2(float x,float y){this.x=x;this.y=y;}public static float Distance(Vector2 a,Vector2 b)=>(float)Math.Sqrt((a.x-b.x)*(a.x-b.x)+(a.y-b.y)*(a.y-b.y));}}
namespace TownOfUs.Utilities{public static class MiscUtils{public static TownOfUs.Roles.RoleAlignment GetRoleAlignment(this RoleBehaviour r)=>r is TownOfUs.Roles.ITownOfUsRole role?role.RoleAlignment:r.TeamType==AmongUs.GameOptions.RoleTeamTypes.Impostor?TownOfUs.Roles.RoleAlignment.ImpostorKilling:TownOfUs.Roles.RoleAlignment.Crewmate;public static string GetParsedRoleAlignment(TownOfUs.Roles.RoleAlignment a,bool color=false)=>System.Text.RegularExpressions.Regex.Replace(a.ToString(),"([a-z])([A-Z])","$1 $2");}}
namespace TouMarmo.Modules
{
 public static class MarmoSession
 {public static bool GameActive=true;public static bool InRound=>GameActive&&!MeetingHud.Instance&&!ExileController.Instance;public static bool IsHost=>PlayerControl.LocalPlayer.Host;public static PlayerControl? Player(byte id)=>PlayerControl.AllPlayerControls.FirstOrDefault(p=>p.PlayerId==id);public static bool Alive(PlayerControl? p)=>p!=null&&!p.Data.Dead&&!p.Data.Disconnected;public static void Notify(string s){}}
 public enum ProtectionKind{Snitch}
 public static class ProtectionRuntime{public static void Block(object e,PlayerControl s,PlayerControl t,ProtectionKind k){}}
 public static class FurasRuntime{public static bool Clear=true;public static bool ClearPath(UnityEngine.Vector2 a,UnityEngine.Vector2 b)=>Clear;}
}
namespace TownOfUs{public static class TownOfUsColors{public static int Haunter;}}
namespace TownOfUs.Modifiers{
 public abstract class ArrowTargetModifier(PlayerControl owner,int color,float interval):MiraAPI.Modifiers.BaseModifier{
  public PlayerControl Owner=owner;public bool Arrow;public virtual string ModifierName=>"";
  public override void OnActivate()=>Arrow=true;public virtual void FixedUpdate(){}
 }
}

namespace TouMarmo.Roles{public class GravediggerRole:RoleBehaviour{} public class LoanSharkRole:RoleBehaviour,TownOfUs.Roles.ITownOfUsRole{public MiraAPI.Roles.ModdedRoleTeams Team=>MiraAPI.Roles.ModdedRoleTeams.Custom;public TownOfUs.Roles.RoleAlignment RoleAlignment=>TownOfUs.Roles.RoleAlignment.NeutralBenign;}}
