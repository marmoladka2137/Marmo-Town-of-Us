param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Extract([string]$text,[string]$start){
 $a=$text.IndexOf($start);if($a-lt 0){throw $start}
 $b=$text.IndexOf('{',$a);$depth=1;$e=$b+1
 while($depth-gt 0){if($text[$e]-eq '{'){$depth++};if($text[$e]-eq '}'){$depth--};$e++}
 $text.Substring($a,$e-$a)
}
$manager=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/DraftManager.cs" -Raw
$engine=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/DraftEngine.cs" -Raw
$state=Extract $manager 'public class DraftSlotState'
$confirm=Extract $manager 'public static void ConfirmPick'
$remaining=Extract $engine 'public float RemainingFor'
$offered=(Extract $engine 'private static bool IsSubmittedRoleOffered').Replace('private static bool','public static bool')
$bot=(Extract $manager 'private static bool IsBotLikePlayer').Replace('private static bool','public static bool')
$pool=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/DraftRolePool.cs" -Raw
$code=@'
using System;using System.Linq;using System.Collections.Generic;using System.Reflection;using AmongUs.GameOptions;
public class PlayerControl{public static PlayerControl LocalPlayer;public byte PlayerId;public object Data;}
public class BotData{public bool IsBot{get;set;}public bool IsDummy{get;set;}}
public class DummyPlayer:PlayerControl{public bool IsDummy=>true;}
public static class DraftStatusOverlay{public static void NotifyLocalPlayerPicked(ushort id){}public static void Refresh(){}}
public static class DraftSidebarManager{public static void InvalidateCache(){}}
public static class Events{public static class TownOfUsEventHandlers{public enum LogLevel{Warning}}}
public static class MiscUtils{public static int Logs;public static void LogInfo(object l,string s){Logs++;} public static Dictionary<AmongUs.GameOptions.RoleTypes,RoleBehaviour> Roles=new();public static RoleBehaviour GetRegisteredRole(AmongUs.GameOptions.RoleTypes role)=>Roles.GetValueOrDefault(role);}
public static class Mathf{public static float Max(float x,float y)=>Math.Max(x,y);}
public static class Time{public static float time,realtimeSinceStartup;}
public class Flag{public bool Value;}
public class RoleOptions{public Flag ShowRandomOption=new();}
public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}
public class RoleBehaviour{public AmongUs.GameOptions.RoleTypes Role;public string NiceName;public string GetRoleName()=>NiceName;}
namespace AmongUs.GameOptions{public enum RoleTypes{Crewmate=0,Engineer=100}}
'@
$code+=$state
$code+='public static class DraftManager{ public static List<DraftSlotState> States=new();public static float TurnDuration=10; public static DraftSlotState GetStateForSlot(int slot)=>States.FirstOrDefault(x=>x.SlotNumber==slot); public static DraftSlotState GetStateForPlayer(byte p)=>States.FirstOrDefault(x=>x.PlayerId==p);'
$code+=$confirm+$bot+'}'
$code+='public class Engine{ public Dictionary<int,float> _turnDeadlines=new();'+$remaining+$offered+'}'
$code+='public static class DraftRolePool{private static RoleBehaviour FindRoleByName(string name)=>MiscUtils.Roles.Values.FirstOrDefault(r=>r.NiceName==name||((ushort)r.Role).ToString()==name);'
foreach($signature in @('public static string BaseRoleName','public static bool TryResolveRoleIdFromName','public static bool TryResolveFirst','public static ushort ChooseRepresentativeRoleId','public static string GetRoleNameFromId')){
 $code+=Extract $pool $signature
}
$code+='}'
$code+=@'
public static class DraftChecks{
 public static int Run(){
 int n=0;void Check(bool v,string s){n++;if(!v)throw new Exception(s);}
 foreach(ushort role in new ushort[]{0,110,990}){
 DraftManager.States.Clear();var s=new DraftSlotState{PlayerId=1,SlotNumber=1};DraftManager.States.Add(s);
 DraftManager.ConfirmPick(1,role);Check(s.HasPicked&&s.ChosenRoleId==role,"First confirmation accepted including vanilla zero");
 DraftManager.ConfirmPick(1,777);Check(s.ChosenRoleId==role,"Conflicting confirmation never overwrites role");
 DraftManager.ConfirmPick(1,role);Check(s.ChosenRoleId==role&&!s.IsPickingNow,"Replay cannot reopen selected slot");
 }
 DraftManager.States.Clear();
 var a=new DraftSlotState{PlayerId=1,SlotNumber=1,IsPickerReady=true};
 var b=new DraftSlotState{PlayerId=2,SlotNumber=2,IsPickerReady=true};
 DraftManager.States.Add(a);DraftManager.States.Add(b);
 var engine=new Engine();engine._turnDeadlines[1]=10;engine._turnDeadlines[2]=14;Time.time=2;Time.realtimeSinceStartup=6;
 Check(engine.RemainingFor(1)==4&&engine.RemainingFor(2)==8,"Each concurrent picker has own remaining time");
 a.IsPickerReady=false;Check(engine.RemainingFor(1)==10,"Card opening never consumes advertised duration");
 a.IsPickerReady=true;Time.realtimeSinceStartup=10;Check(engine.RemainingFor(1)==0,"Expiry follows the real-time deadline even when scaled time is frozen");
 DraftManager.ConfirmPick(1,110);Check(engine.RemainingFor(1)==0,"Confirmed player has no active deadline");
 var offers=new List<ushort>{0,110,990};
 foreach(bool random in new[]{false,true}){
  OptionGroupSingleton<RoleOptions>.Instance.ShowRandomOption.Value=random;
  for(byte i=0;i<offers.Count;i++)Check(Engine.IsSubmittedRoleOffered(i,offers[i],offers),"Every actual role ID, including zero, is validated by its offered index");
  Check(Engine.IsSubmittedRoleOffered(3,0,offers)==random,"Random card is identified by its separate index, not by zero alone");
  Check(!Engine.IsSubmittedRoleOffered(1,0,offers)&&!Engine.IsSubmittedRoleOffered(255,0,offers),"Wrong index/ID combination cannot impersonate Crewmate or Random");
 }
 var crew=new RoleBehaviour{Role=AmongUs.GameOptions.RoleTypes.Crewmate,NiceName="Crewmate"};
 var engineer=new RoleBehaviour{Role=AmongUs.GameOptions.RoleTypes.Engineer,NiceName="Engineer"};
 MiscUtils.Roles[crew.Role]=crew;MiscUtils.Roles[engineer.Role]=engineer;
 Check(DraftRolePool.TryResolveRoleIdFromName("Crewmate",out var crewId)&&crewId==0,"Crewmate has a successful resolution with zero ID");
 Check(!DraftRolePool.TryResolveRoleIdFromName("Unknown",out var missing)&&missing==0,"Failed lookup is distinguished by success flag");
 Check(DraftRolePool.TryResolveFirst(new[]{"Unknown","Crewmate|seat","Engineer"},out var first)&&first==0,"Fallback accepts the first real role even when its ID is zero");
 Check(!DraftRolePool.TryResolveFirst(new[]{"Unknown"},out _),"Unknown fallback never silently becomes Crewmate");
 Check(DraftRolePool.ChooseRepresentativeRoleId(new(){"Unknown","Crewmate","Engineer"})==0,"Representative selection does not skip valid zero ID");
 Check(DraftRolePool.GetRoleNameFromId(0)=="Crewmate","Sidebar/recap resolves the real name of vanilla zero ID");
 int logs=MiscUtils.Logs;
 Check(!DraftManager.IsBotLikePlayer(null)&&!DraftManager.IsBotLikePlayer(new PlayerControl()),"Missing player/data is safely handled");
 Check(!DraftManager.IsBotLikePlayer(new PlayerControl{Data=new BotData()}),"Normal player is not classified as a dummy");
 Check(DraftManager.IsBotLikePlayer(new PlayerControl{Data=new BotData{IsBot=true}}),"Bot flag on network data is detected");
 Check(DraftManager.IsBotLikePlayer(new PlayerControl{Data=new BotData{IsDummy=true}}),"False IsBot must not hide a true IsDummy");
 Check(DraftManager.IsBotLikePlayer(new DummyPlayer{Data=new BotData()}),"PlayerControl property must be read from the player, not from its data");
 Check(MiscUtils.Logs==logs,"Bot detection should not throw reflection target exceptions");
 return n;}}
'@
Add-Type -TypeDefinition $code
"PASS $([DraftChecks]::Run()) production Draft confirmation/deadline regressions."
$rpcs=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/DraftRPCS.cs" -Raw
if(!$rpcs.Contains('existingState.OfferRevision=data.Revision') -or !$rpcs.Contains('data.Revision<=seen') -or !$rpcs.Contains('OfferRevision!=revision')){throw 'Offer revision guards missing'}
'PASS stale announcement/ready packet guards are present on the real RPC path.'
