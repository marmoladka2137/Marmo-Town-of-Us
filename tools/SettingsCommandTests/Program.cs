global using TouMarmo.Modules;
global using TownOfUs.Utilities;
global using static TestLog;
using MiraAPI.Roles;
using TouMarmo.Modules.Settings;
using TouMarmo.Patches;
using UnityEngine;
using Object=UnityEngine.Object;
int checks=0;void Check(bool ok,string m){checks++;if(!ok)throw new Exception(m);}
// Reproduce IL2CPP's patch resolver initializing the target type at plugin load,
// before any native RoleManager exists. Resolving the former managed target
// would permanently poison CustomRoleManager before roles can be registered.
var startupPatch=(HarmonyLib.HarmonyPatch)Attribute.GetCustomAttribute(typeof(RoleCommandReceiveRefresh),typeof(HarmonyLib.HarmonyPatch))!;
Check(startupPatch.Target==typeof(LobbyInfoPane)&&startupPatch.Method==nameof(LobbyInfoPane.RefreshPane),"Settings refresh must hook the native pane, not early managed role initialization");
System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(startupPatch.Target.TypeHandle);
Check(!RoleBoot.Touched,"Plugin-load patch resolution must not initialize the role registry");
RoleBoot.Ready=true;
foreach(var (text,name,count,chance) in new[]{("/role Pelican","Pelican",1,100),("/ROLE Time Lord 2 50","Time Lord",2,50),("/enablerole \"Time Lord\" 2 50%","Time Lord",2,50),("/role\tGravedigger 3","Gravedigger",3,100)}){
 Check(RoleCommandSyntax.TryParse(text,out var r,out _)&&r.Name==name&&r.Count==count&&r.Chance==chance,"Names with spaces, quotes, case and numeric settings parse correctly");
}
foreach(var text in new[]{"/role","/role Sheriff 0","/role Sheriff -1 50","/role Sheriff 1 0","/role Sheriff 1 101"})Check(!RoleCommandSyntax.TryParse(text,out _,out _),"Malformed command cannot change settings");
Check(!RoleCommandSyntax.Recognizes("/roles")&&!RoleCommandSyntax.Recognizes("/rolefoo")&&!RoleCommandSyntax.Recognizes("ordinary chat"),"Existing chat/roles commands are not intercepted");
Check(RoleCommandSyntax.Key("Time-Lord")==RoleCommandSyntax.Key("time lord"),"Role identifiers tolerate spacing and punctuation");
var crew=new RoleOptionsGroup("crew",default,1);var evil=new RoleOptionsGroup("evil",default,2);
var pelican=new TouMarmo.Roles.FakeMarmo{Role=10,Name="Pelican",NiceName="Pelican",IdPart="Pelican",Group=evil};
var lord=new TownOfUs.Roles.FakeTou{Role=11,Name="Time Lord",NiceName="Time Lord",IdPart="TimeLord",Group=crew};lord.Configuration.MaxRoleCount=3;
CustomRoleManager.AllRoles.AddRange(new RoleBehaviour[]{pelican,lord});var chat=new ChatController();
RoleOptionSetting row=new(){Role=pelican};GameSettingMenu.Instance.RoleSettingsTab.Rows.Add(row);
bool Command(string value)=>RoleEnableCommands.Handle(chat,value);
Check(Command("/role Pelican")&&pelican.Count==1&&pelican.Chance==100,"Host command enables role through native setters");
Check(CustomRoleManager.SyncCalls==1&&CustomRoleManager.LastTarget==-1&&CustomRoleManager.Peers.All(p=>p[10]==(1,100)),"Native single-role RPC broadcasts host count/chance to all peers");
Check(CustomRoleManager.Peers.All(p=>p.Count==1),"Command does not resend every role or flood change notifications");
Check(chat.freeChatField.Clears==1&&row.Refreshes==1&&row.Shown==(1,100),"Command stays private, clears input and refreshes cached UI row");
Check(Command("/role TimeLord 2 50")&&lord.Count==2&&lord.Chance==50,"Stable IdPart alias works and preserves requested values");
RoleCommandReceiveRefresh.Postfix();Check(row.Refreshes==3,"Pane refresh after received role RPC refreshes cached settings rows");
int calls=CustomRoleManager.SyncCalls;
AmongUsClient.Instance.AmHost=false;Command("/role Pelican 2 50");Check(CustomRoleManager.SyncCalls==calls&&pelican.Count==1,"Nonhost cannot enable or mutate roles");AmongUsClient.Instance.AmHost=true;
LobbyBehaviour.Instance=null;Command("/role Pelican 2 50");Check(CustomRoleManager.SyncCalls==calls,"No role setting changes outside lobby");LobbyBehaviour.Instance=new();
MarmoSession.GameActive=true;Command("/role Pelican 2 50");Check(CustomRoleManager.SyncCalls==calls,"In-game role changes are rejected");MarmoSession.GameActive=false;
TownOfUs.Modules.DraftMode.DraftManager.IsDraftActive=true;Command("/role Pelican 2 50");Check(CustomRoleManager.SyncCalls==calls,"Active draft is immutable");TownOfUs.Modules.DraftMode.DraftManager.IsDraftActive=false;
TownOfUs.Modules.DraftMode.DraftApplier.PendingDraftStates.Add(1);Command("/role Pelican 2 50");Check(CustomRoleManager.SyncCalls==calls,"Committed draft cannot be modified between recap and countdown");TownOfUs.Modules.DraftMode.DraftApplier.PendingDraftStates.Clear();
GameStartManager.Instance.startState=GameStartManager.StartingStates.Countdown;Command("/role Pelican 2 50");Check(CustomRoleManager.SyncCalls==calls,"Countdown rejects setting edits");GameStartManager.Instance.startState=GameStartManager.StartingStates.None;
foreach(var invalid in new[]{"/role Time Lord 4 100","/role Pelican 0","/role Pelican 1 110","/role Unknown","/role !!!"}){Command(invalid);Check(CustomRoleManager.SyncCalls==calls&&pelican.Count==1,"Invalid or unknown request cannot mutate settings");}
var duplicate=new TownOfUs.Roles.FakeTou{Role=12,Name="Pelican",IdPart="Other"};CustomRoleManager.AllRoles.Add(duplicate);Command("/role Pelican");Check(CustomRoleManager.SyncCalls==calls,"Ambiguous role names are refused");CustomRoleManager.AllRoles.Remove(duplicate);
pelican.Available=false;Command("/role Pelican");Check(CustomRoleManager.SyncCalls==calls,"Wrong game mode cannot force unavailable role");pelican.Available=true;
pelican.Configuration.HideSettings=true;Command("/role Pelican");Check(CustomRoleManager.SyncCalls==calls,"Hidden/internal roles are not force-enabled");pelican.Configuration.HideSettings=false;
pelican.Name="<color=#FF0000>Pelican</color>";pelican.NiceName=null!;Command("/role pelican 2 80");Check(pelican.Count==2&&pelican.Chance==80,"Rich-text names and missing NiceName do not break matching");
CustomRoleManager.ThrowSyncOnce=true;Command("/role Pelican 3 90");Check(pelican.Count==2&&pelican.Chance==80&&CustomRoleManager.Peers.All(p=>p[10]==(2,80)),"Sync failure restores host settings and reconciles previous values on peers");
Check(!Command("hello everyone"),"Non-command message remains ordinary chat");
// Regression: native Mira creates no children for a folded role category.
MiraLocaleManager.Text["crew"]="Crewmate Support";MiraLocaleManager.Text["evil"]="Neutral Killing";
var a=new CategoryHeaderMasked("A","Crewmate Support",0);var b=new CategoryHeaderMasked("B","Neutral Killing",1);
var container=new Transform();container.Children.AddRange(new Component[]{a,b});
MiraAPI.Patches.Options.RoleSettingMenuPatches.Hidden[crew]=false;MiraAPI.Patches.Options.RoleSettingMenuPatches.Hidden[evil]=true;
var entry=new ExtractedCategoryFilter.RoleEntry{Header=a,Setting=new(){Role=lord},Order=0,Tou=true};
var result=ExtractedCategoryFilter.OrderGrouped(new(){entry},container);
Check(result.Contains(a)&&result.Contains(b)&&result.Contains(entry.Setting),"Collapsing one group keeps its header beside expanded groups");
Check(result.Count(x=>x is RoleOptionSetting)==1,"Collapsed category does not recreate or force-enable hidden role rows");
MiraAPI.Patches.Options.RoleSettingMenuPatches.Hidden[crew]=true;result=ExtractedCategoryFilter.OrderGrouped(new(),container);
Check(result.Count==2&&result.Contains(a)&&result.Contains(b),"All categories can be collapsed without losing their reopen controls");
ExtractedCategoryFilter._roleSearch="peli";result=ExtractedCategoryFilter.OrderGrouped(new(),container);Check(result.SequenceEqual(new object[]{b}),"Search retains a matching folded group using role metadata, even without child rows");
ExtractedCategoryFilter._roleSearch="no-match";Check(ExtractedCategoryFilter.OrderGrouped(new(),container).Count==0,"Search still hides truly nonmatching collapsed groups");
ExtractedCategoryFilter._roleSearch="";Check(ExtractedCategoryFilter.OrderGrouped(new(),container).Count==2,"Clearing search restores folded headers");
ExtractedCategoryFilter._filter=ExtractedCategoryFilter.RoleOriginFilter.MarmoTownOfUs;result=ExtractedCategoryFilter.OrderGrouped(new(),container);Check(result.Count==1&&result.Contains(b),"MTOU origin filter works for folded groups");
ExtractedCategoryFilter._filter=ExtractedCategoryFilter.RoleOriginFilter.All;
MiraAPI.Patches.Options.RoleSettingMenuPatches.Hidden[evil]=false;
var restored=new ExtractedCategoryFilter.RoleEntry{Header=b,Setting=new(){Role=pelican},Marmo=true,Order=1};result=ExtractedCategoryFilter.OrderGrouped(new(){restored},container);
Check(result.Contains(b)&&result.Contains(restored.Setting),"Reopening a folded group restores normal role rows");
Check(!MiraAPI.Patches.Options.RoleSettingMenuPatches.Hidden[evil],"Filter never changes native fold state or forces it open");
Console.WriteLine($"PASS {checks} production command parser/host/sync/rollback and extracted role-category collapse/filter regressions (API doubles)");

public class TestLog{public static void Error(string text){}public void LogWarning(string text){}}
namespace UnityEngine{
 public class Object{public static implicit operator bool(Object? value)=>value!=null;}
 public class Component:Object{
  private static int seq;private int id=++seq;public string name="";public Transform transform=new();public int GetInstanceID()=>id;
  public virtual T? GetComponent<T>() where T:class=>this as T;
 }
 public class Transform{public int Index;public List<Component> Children=new();public int GetSiblingIndex()=>Index;public T[] GetComponentsInChildren<T>(bool inactive)=>Children.OfType<T>().ToArray();}
}
public class PassiveButton:UnityEngine.Object{}
public class FakeText{public string text="";}
public class CategoryHeaderMasked:Component{
 public FakeText Title=new();public CategoryHeaderMasked(string name,string title,int index){this.name=name;Title.text=title;transform.Index=index;}
 public override T? GetComponent<T>() where T:class=>typeof(T)==typeof(PassiveButton)?new PassiveButton() as T:base.GetComponent<T>();
}
public class RoleOptionSetting:Component{public RoleBehaviour Role=null!;public int Refreshes;public (int,int) Shown;public void UpdateValuesAndText(object options){Refreshes++;var r=(FakeRole)Role;Shown=(r.Count,r.Chance);}}
public class RoleBehaviour:Object{public ushort Role;public string Name="",NiceName="";public string GetRoleName()=>Name;public bool Available=true;}
public class FakeRole:RoleBehaviour,MiraAPI.Roles.ICustomRole,TownOfUs.Roles.ITownOfUsRole{
 public MiraAPI.Roles.RoleConfig Configuration{get;}=new();public RoleOptionsGroup Group;public RoleOptionsGroup RoleOptionsGroup=>Group;public string IdPart{get;set;}="";public int Count,Chance;
 public bool VisibleInSettings()=>true;public int? GetCount()=>Count;public int? GetChance()=>Configuration.CanModifyChance?Chance:Configuration.DefaultChance;
 public void SetCount(int count)=>Count=Math.Clamp(count,0,Configuration.MaxRoleCount);public void SetChance(int chance)=>Chance=Math.Clamp(chance,0,100);
}
namespace TownOfUs.Roles{public interface ITownOfUsRole{string IdPart{get;}}public class FakeTou:FakeRole{}}
namespace TouMarmo.Roles{public class FakeMarmo:FakeRole{}}
namespace MiraAPI.Roles{
 public record struct RoleOptionsGroup(string Name,int Color,int Priority);
 public class RoleConfig{public bool HideSettings;public int MaxRoleCount=15;public bool CanModifyChance=true;public int DefaultChance=100;}
 public interface ICustomRole{RoleConfig Configuration{get;}RoleOptionsGroup RoleOptionsGroup{get;}bool VisibleInSettings();int? GetCount();int? GetChance();void SetCount(int value);void SetChance(int value);}
 public static class CustomRoleUtils{public static bool CanSpawnOnCurrentMode(RoleBehaviour role)=>role.Available;}
 public static class CustomRoleManager{
  static CustomRoleManager(){RoleBoot.Touched=true;if(!RoleBoot.Ready)throw new InvalidOperationException("RoleManager not yet available during plugin load");}
  public static List<RoleBehaviour> AllRoles=new();public static int SyncCalls,LastTarget;public static bool ThrowSyncOnce;
  public static List<Dictionary<ushort,(int,int)>> Peers=new(){new(),new(),new()};
  public static void SyncPacket(MiraAPI.Networking.NetData[] data){SyncCalls++;LastTarget=-1;if(ThrowSyncOnce){ThrowSyncOnce=false;throw new InvalidOperationException("transport test");}foreach(var peer in Peers)foreach(var packet in data)peer[(ushort)packet.Id]=(BitConverter.ToInt32(packet.Data,0),BitConverter.ToInt32(packet.Data,4));}

 }
}
namespace MiraAPI.Patches.Options{public static class RoleSettingMenuPatches{public static Dictionary<RoleOptionsGroup,bool> Hidden=new();private static Dictionary<RoleOptionsGroup,bool> RoleGroupHidden=>Hidden;}}
public static class MiraLocaleManager{public static Dictionary<string,string> Text=new();public static string Get(string key)=>Text.GetValueOrDefault(key,key);}
public class AmongUsClient:Object{public static AmongUsClient Instance=new();public bool AmHost=true;}
public class LobbyBehaviour:Object{public static LobbyBehaviour? Instance=new();}
public class GameStartManager:Object{public static GameStartManager Instance=new();public enum StartingStates{None,Countdown}public StartingStates startState;}
public class PlayerControl{public static PlayerControl LocalPlayer=new();public object Data=new();}
public class Field{public int Clears;public void Clear()=>Clears++;}
public class ChatController{public Field freeChatField=new(),quickChatMenu=new(),quickChatField=new();public void UpdateChatMode(){}}
public class GameOptions{public object RoleOptions=new();}
public class GameOptionsManager{public static GameOptionsManager Instance=new();public GameOptions CurrentGameOptions=new();public GameOptions? GameHostOptions;}
public class RolesSettingsMenu:Object{public List<RoleOptionSetting> Rows=new();public T[] GetComponentsInChildren<T>(bool inactive)=>Rows.OfType<T>().ToArray();}
public class GameSettingMenu:Object{public static GameSettingMenu Instance=new();public RolesSettingsMenu RoleSettingsTab=new();}
public class LobbyInfoPane:Object{public static LobbyInfoPane Instance=new();public void RefreshPane(){}}
namespace TownOfUs.Modules.DraftMode{public static class DraftManager{public static bool IsDraftActive;}public static class DraftRolePool{public static void ClearCaches(){}}}
namespace TownOfUs.Modules.DraftMode{public static class DraftApplier{public static List<int> PendingDraftStates=new();}}
namespace TouMarmo.Modules{public static class MarmoSession{public static bool GameActive;}}
namespace TownOfUs.Utilities{public static class MiscUtils{public static void AddSystemChat(object data,string title,string message){}}public static class TextExtensions{public static string WithoutRichText(this string text)=>System.Text.RegularExpressions.Regex.Replace(text,"<[^>]*>","");}}
namespace HarmonyLib{
 public class HarmonyPatch(Type type,string method):Attribute{public Type Target=>type;public string Method=>method;}public class HarmonyPostfix:Attribute{}
 public static class AccessTools{
  public static System.Reflection.MethodInfo? Method(Type type,string name,Type[]? parameters=null)=>type.GetMethod(name,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static);
  public static System.Reflection.PropertyInfo? Property(Type type,string name)=>type.GetProperty(name,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static);
 }
}

namespace MiraAPI{public class MiraApiPlugin{}}
namespace MiraAPI.Networking{
 public record struct NetData(uint Id,byte[] Data);
 internal sealed class SyncRoleOptionsRpc:Reactor.Networking.Rpc.PlayerCustomRpc<MiraAPI.MiraApiPlugin,NetData[]>{}
}
namespace MiraAPI.Utilities{public static class Extensions{internal static MiraAPI.Networking.NetData GetNetData(MiraAPI.Roles.ICustomRole role){var r=(FakeRole)role;return new(r.Role,BitConverter.GetBytes(role.GetCount()??0).Concat(BitConverter.GetBytes(role.GetChance()??0)).ToArray());}}}
namespace Reactor.Networking.Rpc{
 public static class Rpc<T>{public static T Instance{get;}=(T)Activator.CreateInstance(typeof(T),true)!;}
 public class PlayerCustomRpc<TPlugin,TData>{public void Send(PlayerControl sender,TData data,bool immediate)=>MiraAPI.Roles.CustomRoleManager.SyncPacket((MiraAPI.Networking.NetData[])(object)data!);}
}
