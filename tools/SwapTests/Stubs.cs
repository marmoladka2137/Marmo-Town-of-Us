global using TouMarmo.Options;
global using TownOfUs.Modules;
using System.Collections;
using UnityEngine;
public class LoadableAsset<T>{public T LoadAsset()=>Activator.CreateInstance<T>();}
public static class TmpSpriteUtils{public static object CreateSpriteAsset(Sprite s,string n,float f)=>new();}
public class ModifierUiConfiguration(Color color,object icon){}
namespace UnityEngine{
 public class Object{public static implicit operator bool(Object? x)=>x is not null;}
 public struct Color{}
 public struct Vector3(float x,float y,float z){public float x=x,y=y,z=z;public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>b;}
 public class Sprite{}
 public static class Mathf{public static float Abs(float x)=>Math.Abs(x);}
 public class Transform:Object{public Vector3 position,localPosition;public string name="";public int childCount;public Transform GetChild(int i)=>new();public T GetComponent<T>()where T:new()=>new();}
 public class Component:Object{public Transform transform=new();}
 public class SpriteRenderer:Component{public Material material=new();}
 public class Material{public void SetInt(int a,int b){}}
 public class WaitForSeconds(float t){}
}
public static class PlayerMaterial{public const int MaskLayer=1;}
public enum DeathReason{Kill}
public class RoleBehaviour:UnityEngine.Object{public PlayerControl Player=null!;}
public class PlayerInfo:UnityEngine.Object{public bool Disconnected,IsDead;public RoleBehaviour Role=null!;public PlayerControl Object=null!;}
public class PlayerControl:UnityEngine.Object{
 public static List<PlayerControl> AllPlayerControls=new();public static PlayerControl LocalPlayer=null!;public bool Host;public bool IsHost()=>Host;public byte PlayerId;public bool AmOwner;public PlayerInfo Data=null!;public bool HasDied()=>Data.IsDead;
 public Dictionary<Type,object> Mods=new();public bool HasModifier<T>()=>Mods.ContainsKey(typeof(T));public T? GetModifier<T>()where T:class=>Mods.GetValueOrDefault(typeof(T))as T;
}
public class PlayerVoteArea:UnityEngine.Object{
 public byte PlayerId;public int MaskLayer;public PlayerControl? GetPlayer()=>PlayerControl.AllPlayerControls.FirstOrDefault(x=>x.PlayerId==PlayerId);
 public Component PlayerIcon=new(),NameText=new(),Background=new(),MaskArea=new(),PlayerButton=new(),LevelNumberText=new(),ColorBlindName=new(),Overlay=new(),Megaphone=new();public Transform transform=new();
}
public class MeetingHud:UnityEngine.Object{public static MeetingHud? Instance;public enum MeetingStates{Discussion,NotVoted,Voted,Results}public MeetingStates state=MeetingStates.NotVoted;public List<PlayerVoteArea> playerStates=new();}
public class GameData{public static GameData Instance=new();public PlayerInfo? GetPlayerById(byte id)=>PlayerControl.AllPlayerControls.FirstOrDefault(x=>x.PlayerId==id)?.Data;}
namespace MiraAPI.Modifiers{public static class Placeholder{}}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T>where T:new(){public static T Instance=new();}}
namespace TouMarmo.Options{public class Number{public float Value;}public class UniversalModifiersOptions{public Number SwapChance=new(){Value=100},SwapAmount=new(){Value=1};}}
namespace TownOfUs{public static class TownOfUsColors{public static Color Swapper;}}
namespace TownOfUs.Modifiers{public enum ModifierFaction{Universal}}
namespace TownOfUs.Modifiers.Crewmate{public class JailedModifier{}}
namespace TownOfUs.Modifiers.Game{
 public class TouGameModifier{
  public PlayerControl Player=null!;public virtual string IdPrefix=>"";public virtual string IdPart=>"";public virtual string ModifierName=>"";public virtual string ModifierNameLocale=>"";public virtual string ModifierMedDescriptionLocale=>"";public virtual string ModifierWikiDescriptionLocale=>"";public virtual TownOfUs.Modifiers.ModifierFaction FactionType=>default;
  public virtual bool PreventsOtherModifiers=>true;public virtual bool HideFromGuessing=>false;public virtual LoadableAsset<Sprite>? ModifierIcon=>null;public virtual ModifierUiConfiguration Configuration=>new(default,new());public virtual Color FreeplayFileColor=>default;
  public virtual int GetAssignmentChance()=>0;public virtual int GetAmountPerGame()=>0;public virtual string GetDescription()=>"";public virtual void OnMeetingStart(){}public virtual void Update(){}public virtual void OnDeath(DeathReason reason){}public virtual void OnDeactivate(){}
 }
}
namespace TownOfUs.Modules{
 public enum MeetingAbilityType{Toggle}
 public class MeetingMenu:IDisposable{
  public static List<MeetingMenu> Instances=new();public readonly RoleBehaviour Owner;public Dictionary<byte,Component> Buttons=new();public Dictionary<byte,bool> Actives=new();public bool Hidden;public Vector3 Position;private readonly Func<PlayerVoteArea,bool> exempt;public readonly Action<PlayerVoteArea,MeetingHud> Click;
  public MeetingMenu(RoleBehaviour owner,Action<PlayerVoteArea,MeetingHud> click,MeetingAbilityType type,LoadableAsset<Sprite> active,LoadableAsset<Sprite> disabled,Func<PlayerVoteArea,bool> exempt){Owner=owner;this.exempt=exempt;Click=click;Instances.Add(this);}
  public void GenButtons(MeetingHud? hud,bool usable){foreach(var area in hud!.playerStates)if(!exempt(area)){Actives.Add(area.PlayerId,false);Buttons.Add(area.PlayerId,new());}}
  public void HideButtons(){Hidden=true;Actives.Clear();Buttons.Clear();}public void Dispose()=>HideButtons();
 }
 public static class TouAssets{public static LoadableAsset<Sprite> SwapActive=new(),SwapInactive=new();}
 public static class LegacyAssets{public static bool IsLegacy;public static LoadableAsset<Sprite> SwapActive=new(),SwapInactive=new();}
}
namespace Reactor.Networking.Attributes{public class MethodRpcAttribute(uint id):Attribute{public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace Reactor.Networking.Rpc{public enum RpcLocalHandling{Before}}
namespace MiraAPI.Events{public class RegisterEventAttribute(int priority=0):Attribute{}}
namespace MiraAPI.Events.Vanilla.Meeting.Voting{
 public class ProcessVotesEvent{public List<MiraAPI.Voting.CustomVote> Votes=new();public PlayerInfo? ExiledPlayer;}
 public class PopulateResultsEvent{public List<MiraAPI.Voting.CustomVote> Votes=new();}
 public class VotingCompleteEvent{}
}
namespace MiraAPI.Roles{public static class CustomRoleUtils{public static List<RoleBehaviour> Roles=new();public static IEnumerable<T> GetActiveRolesOfType<T>()=>Roles.OfType<T>();}}
namespace MiraAPI.Utilities{public static class VotingUtils{
 public static PlayerInfo? GetExiled(List<MiraAPI.Voting.CustomVote> votes,out bool tie){var counts=votes.GroupBy(x=>x.Suspect).OrderByDescending(x=>x.Count()).ToArray();tie=counts.Length>1&&counts[0].Count()==counts[1].Count();return counts.Length==0||tie?null:GameData.Instance.GetPlayerById(counts[0].Key);}
}}
namespace MiraAPI.Voting{public readonly record struct CustomVote(byte Voter,byte Suspect);}
namespace Reactor.Utilities{public static class Coroutines{public static int Starts;public static void Start(IEnumerator routine)=>Starts++;}}
namespace TownOfUs.Events.Modifiers{public static class TiebreakerEvents{public static MiraAPI.Voting.CustomVote? TiebreakingVote;}}
namespace TownOfUs.Roles.Crewmate{
 public class SwapperRole:RoleBehaviour{public PlayerVoteArea Swap1=null!,Swap2=null!;}
 public class ProsecutorRole:RoleBehaviour{public bool HasProsecuted;public byte ProsecuteVictim=255;}
}
public static class MiscUtils{public static IEnumerator PerformTimedAction(float duration,Action<float> a){a(1);yield break;}}
namespace TownOfUs.Events.Misc { public static class KnightedEvents { public static List<MiraAPI.Voting.CustomVote> ExtraKnightVotes = new(); } }
