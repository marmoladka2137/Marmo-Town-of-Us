param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Read-Method([string]$path,[string]$signature) {
 $raw=Get-Content (Join-Path $Root $path) -Raw
 $start=$raw.IndexOf($signature)
 if($start -lt 0){throw "Missing method: $signature"}
 $open=$raw.IndexOf('{',$start);$depth=1;$end=$open+1
 while($depth -gt 0 -and $end -lt $raw.Length){if($raw[$end] -eq '{'){$depth++};if($raw[$end] -eq '}'){$depth--};$end++}
 if($depth -ne 0){throw 'Unbalanced method'}
 return $raw.Substring($start,$end-$start)
}
$lifecycle=Get-Content (Join-Path $Root 'IntegratedTownOfUs/Modules/BodyArrowLifecycle.cs') -Raw
$lifecycle=$lifecycle -replace '(?m)^using .*;\s*','' -replace 'namespace TownOfUs.Modules;','' -replace '\[RegisterEvent\([^\]]*\)\]',''
$code=@'
using System;using System.Linq;using System.Collections;using System.Collections.Generic;
public class Obj { public bool Gone;public static implicit operator bool(Obj o)=>o!=null&&!o.Gone; }
public class ShipStatus:Obj { public static ShipStatus Instance=new ShipStatus(); }
public class MeetingHud:Obj { public static MeetingHud Instance; }
public class ExileController:Obj { public static ExileController Instance; }
public class StartMeetingEvent{}public class GameEndEvent{}public class RoundStartEvent{public bool TriggeredByIntro;}
public class Go{public bool activeInHierarchy=true;}
public class DeadBody:Obj {public byte ParentId;public bool Reported;public Go gameObject=new Go();}
public class Data:Obj {public bool Disconnected;}
public class PlayerControl:Obj {public Data Data=new Data();public byte PlayerId=7;public bool Dead=true;public bool AmOwner=true;public int Granted;public bool HasDied()=>Dead;public void AddModifier<T>(DeadBody b,int c){Granted++;}}
public class WaitForSeconds {public WaitForSeconds(float value){}}
public class Number{public float Value;}
public class ChefOptions{public bool ChefArrows=true;public Number ChefArrowDelay=new Number();}
public class AmnesiacOptions{public bool RememberArrows=true;public Number RememberArrowDelay=new Number();}
public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new T();}
public class ChefRole{public PlayerControl Player;}public class AmnesiacRole{public PlayerControl Player;}
public static class CustomRoleUtils{public static ChefRole[] Chefs;public static AmnesiacRole[] Amnesiacs;public static IEnumerable<T> GetActiveRolesOfType<T>()=>typeof(T)==typeof(ChefRole)?Chefs.Cast<T>():Amnesiacs.Cast<T>();}
public class ChefArrowModifier{}public class AmnesiacArrowModifier{}
public static class TownOfUsColors{public const int Chef=1;}public static class Color{public const int white=1;}
public static class Object{public static DeadBody[] Bodies;public static DeadBody[] FindObjectsOfType<T>()=>Bodies;}
namespace UnityEngine{public static class Object{public static DeadBody[] FindObjectsOfType<T>()=>global::Object.Bodies;}}
namespace TouMarmo.Modules{public static class MarmoSession{public static bool InRound=true;}}
'@
$code+=$lifecycle
$code+='public static class ChefEvents {'+(Read-Method 'IntegratedTownOfUs/Events/Neutral/ChefEvents.cs' 'public static IEnumerator CoCreateChefArrow(')+'}'
$code+='public static class AmnesiacEvents {'+(Read-Method 'IntegratedTownOfUs/Events/Neutral/AmnesiacEvents.cs' 'private static IEnumerator CoCreateArrow(').Replace('private static IEnumerator','public static IEnumerator')+'}'
$code+=@'
public static class Tests {
 static int count;static void Check(bool ok,string message){count++;if(!ok)throw new Exception(message);}
 static PlayerControl target,owner;static DeadBody body;
 static void Reset(){ShipStatus.Instance=new ShipStatus();MeetingHud.Instance=null;ExileController.Instance=null;TouMarmo.Modules.MarmoSession.InRound=true;OptionGroupSingleton<ChefOptions>.Instance=new ChefOptions();OptionGroupSingleton<AmnesiacOptions>.Instance=new AmnesiacOptions();target=new PlayerControl();owner=new PlayerControl{Dead=false};body=new DeadBody{ParentId=7};Object.Bodies=new[]{body};CustomRoleUtils.Chefs=new[]{new ChefRole{Player=owner}};CustomRoleUtils.Amnesiacs=new[]{new AmnesiacRole{Player=owner}};}
 static void Complete(IEnumerator e){while(e.MoveNext()){} }
 static void Scenario(bool chef,Action mutate,string name,bool grants=false){Reset();var e=chef?ChefEvents.CoCreateChefArrow(target):AmnesiacEvents.CoCreateArrow(target);Check(e.MoveNext(),name+": queued delay");mutate();Complete(e);Check(owner.Granted==(grants?1:0),name);}
 public static int Run(){foreach(var chef in new[]{true,false}){
 Scenario(chef,()=>{},"normal corpse",true);
 Scenario(chef,()=>BodyArrowLifecycle.Meeting(new StartMeetingEvent()),"meeting generation cancels even after HUD closes");
 Scenario(chef,()=>BodyArrowLifecycle.End(new GameEndEvent()),"game end cancels");
 Scenario(chef,()=>BodyArrowLifecycle.Round(new RoundStartEvent{TriggeredByIntro=true}),"new game cancels");
 Scenario(chef,()=>ShipStatus.Instance=new ShipStatus(),"new ship cancels");
 Scenario(chef,()=>TouMarmo.Modules.MarmoSession.InRound=false,"inactive round cancels");
 Scenario(chef,()=>MeetingHud.Instance=new MeetingHud(),"meeting HUD cancels");
 Scenario(chef,()=>ExileController.Instance=new ExileController(),"exile cancels");
 Scenario(chef,()=>target.Dead=false,"revived target cancels");
 Scenario(chef,()=>target.Gone=true,"destroyed target cancels");
 Scenario(chef,()=>target.Data.Disconnected=true,"disconnected target cancels");
 Scenario(chef,()=>body.Reported=true,"reported corpse ignored");
 Scenario(chef,()=>body.Gone=true,"destroyed corpse ignored");
 Scenario(chef,()=>body.gameObject.activeInHierarchy=false,"inactive corpse ignored");
 Scenario(chef,()=>Object.Bodies=Array.Empty<DeadBody>(),"cleaned corpse ignored");
 Scenario(chef,()=>owner.Dead=true,"dead recipient ignored");
 Scenario(chef,()=>owner.Data.Disconnected=true,"disconnected recipient ignored");
 Scenario(chef,()=>owner.AmOwner=false,"remote recipient ignored");
 Scenario(chef,()=>{CustomRoleUtils.Chefs=Array.Empty<ChefRole>();CustomRoleUtils.Amnesiacs=Array.Empty<AmnesiacRole>();},"role changed during delay");
 Scenario(chef,()=>{OptionGroupSingleton<ChefOptions>.Instance.ChefArrows=false;OptionGroupSingleton<AmnesiacOptions>.Instance.RememberArrows=false;},"option disabled during delay");
 Reset();var invalid=chef?ChefEvents.CoCreateChefArrow(null):AmnesiacEvents.CoCreateArrow(null);Check(!invalid.MoveNext(),"null target never queued");
 }return count;}
}
'@
Add-Type -TypeDefinition $code
"PASS $([Tests]::Run()) production delayed corpse-arrow lifecycle checks with game API doubles. No game launched."

# Exercise the production cleanup branches, separately from coroutine scheduling.
$cleanup=@'
using System;using System.Linq;using System.Collections.Generic;
namespace Cleanup {
public class Obj {public bool Gone;public static implicit operator bool(Obj o)=>o!=null&&!o.Gone;}
public class Data:Obj{public bool Disconnected;public object Role;}
public class PlayerControl:Obj{public Data Data=new Data();public bool Dead;public bool HasDied()=>Dead;}
public class Go{public bool activeInHierarchy=true;}public class Transform{public int position;}
public class DeadBody:Obj{public bool Reported;public Go gameObject=new Go();public Transform transform=new Transform();}
public class Arrow:Obj{public int target;public int Updates;public void Update(){Updates++;}}
public class Component{public int Removed;public void RemoveModifier(object m){Removed++;}}
public class ChefOptions{public bool ChefArrows=true;}
public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new T();}
public abstract class Base{public PlayerControl Player=new PlayerControl();public Component ModifierComponent=new Component();public int BaseUpdates;public virtual void FixedUpdate(){BaseUpdates++;}}
public class ChefWatcher:Base{public DeadBody DeadBody=new DeadBody();public Arrow _arrow=new Arrow();
'@
$cleanup+=(Read-Method 'IntegratedTownOfUs/Modifiers/Neutral/ChefArrowModifier.cs' 'public override void FixedUpdate()')+'}'
$cleanup+='public class AmnesiacWatcher:Base {'+(Read-Method 'IntegratedTownOfUs/Modifiers/Neutral/AmnesiacArrowModifier.cs' 'public override void FixedUpdate()')+'}'
$cleanup+='public class BodyWatcher:Base {public DeadBody DeadBody=new DeadBody();public Arrow _arrow=new Arrow();public float _updateInterval;public DateTime _time=DateTime.UnixEpoch;'+(Read-Method 'IntegratedTownOfUs/Modifiers/ArrowDeadBodyModifier.cs' 'public override void FixedUpdate()')+'}'
$cleanup+=@'
public static class CleanupTests{
 static int count;static void Check(bool ok,string s){count++;if(!ok)throw new Exception(s);}
 public static int Run(){
 foreach(var reason in Enumerable.Range(0,8)){
  OptionGroupSingleton<ChefOptions>.Instance.ChefArrows=true;
  var c=new ChefWatcher();c.Player.Data.Role=new TownOfUs.Roles.Neutral.ChefRole();
  switch(reason){case 0:c.Player.Gone=true;break;case 1:c.Player.Data.Disconnected=true;break;case 2:c.Player.Dead=true;break;case 3:c.Player.Data.Role=new object();break;case 4:OptionGroupSingleton<ChefOptions>.Instance.ChefArrows=false;break;case 5:c.DeadBody.Gone=true;break;case 6:c.DeadBody.Reported=true;break;case 7:c.DeadBody.gameObject.activeInHierarchy=false;break;}
  c.FixedUpdate();Check(c.ModifierComponent.Removed==1&&c._arrow.Updates==0,"Chef cleanup "+reason);
 }
 foreach(var reason in Enumerable.Range(0,6)){
  MiraAPI.GameOptions.OptionGroupSingleton<TownOfUs.Options.Roles.Neutral.AmnesiacOptions>.Instance.RememberArrows=true;
  var a=new AmnesiacWatcher();a.Player.Data.Role=new TownOfUs.Roles.Neutral.AmnesiacRole();
  switch(reason){case 0:a.Player.Gone=true;break;case 1:a.Player.Data.Gone=true;break;case 2:a.Player.Data.Disconnected=true;break;case 3:a.Player.Dead=true;break;case 4:a.Player.Data.Role=new object();break;case 5:MiraAPI.GameOptions.OptionGroupSingleton<TownOfUs.Options.Roles.Neutral.AmnesiacOptions>.Instance.RememberArrows=false;break;}
  a.FixedUpdate();Check(a.ModifierComponent.Removed==1&&a.BaseUpdates==0,"Amnesiac cleanup "+reason);
 }
 foreach(var reason in Enumerable.Range(0,3)){
  var b=new BodyWatcher();switch(reason){case 0:b.DeadBody.Gone=true;break;case 1:b.DeadBody.Reported=true;break;case 2:b.DeadBody.gameObject.activeInHierarchy=false;break;}
  b.FixedUpdate();Check(b.ModifierComponent.Removed==1&&b._arrow.Updates==0,"Base corpse cleanup "+reason);
 }
 OptionGroupSingleton<ChefOptions>.Instance.ChefArrows=true;var chef=new ChefWatcher();chef.Player.Data.Role=new TownOfUs.Roles.Neutral.ChefRole();chef.FixedUpdate();Check(chef.ModifierComponent.Removed==0&&chef._arrow.Updates==1,"Valid Chef arrow follows body");
 MiraAPI.GameOptions.OptionGroupSingleton<TownOfUs.Options.Roles.Neutral.AmnesiacOptions>.Instance.RememberArrows=true;var amne=new AmnesiacWatcher();amne.Player.Data.Role=new TownOfUs.Roles.Neutral.AmnesiacRole();amne.FixedUpdate();Check(amne.ModifierComponent.Removed==0&&amne.BaseUpdates==1,"Valid Amnesiac arrow updates");
 var valid=new BodyWatcher();valid.DeadBody.transform.position=42;valid.FixedUpdate();Check(valid.ModifierComponent.Removed==0&&valid._arrow.target==42,"Valid base arrow follows body");
 return count;
 }
}
}
namespace TownOfUs.Roles.Neutral{public class ChefRole{}public class AmnesiacRole{}}
namespace TownOfUs.Options.Roles.Neutral{public class AmnesiacOptions{public bool RememberArrows=true;}}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new T();}}
'@
Add-Type -TypeDefinition $cleanup
"PASS $([Cleanup.CleanupTests]::Run()) production corpse-arrow cleanup checks with game API doubles."
