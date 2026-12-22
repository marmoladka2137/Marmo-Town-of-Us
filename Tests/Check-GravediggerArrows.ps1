param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$raw=Get-Content (Join-Path $Root 'Modules/Gravedigger/GravediggerRuntime.cs') -Raw
function Read-Method([string]$signature) {
 $start=$raw.IndexOf($signature)
 if($start -lt 0){throw "Missing production method: $signature"}
 $open=$raw.IndexOf('{',$start);$depth=1;$end=$open+1
 while($depth -gt 0 -and $end -lt $raw.Length){if($raw[$end] -eq '{'){$depth++};if($raw[$end] -eq '}'){$depth--};$end++}
 if($depth -ne 0){throw 'Unbalanced method'}
 return $raw.Substring($start,$end-$start)
}
$code=@'
using System;using System.Linq;using System.Collections.Generic;
public class Obj { public bool Gone;public static implicit operator bool(Obj o)=>o!=null&&!o.Gone; }
public class Go:Obj { public bool activeInHierarchy=true; }
public class Transform{}
public class ArrowBehaviour:Obj{public Go gameObject=new Go();public int target;public int Updates;public void Update(){Updates++;}}
public class DeadBody:Obj { public byte ParentId;public Go gameObject=new Go();public bool Reported;public int TruePosition; }
public static class Object {public static DeadBody[] Bodies=new DeadBody[0];public static int Scans,Destroyed;public static DeadBody[] FindObjectsOfType<T>(){Scans++;return Bodies;}public static void Destroy(Go go){go.Gone=true;Destroyed++;}}
public class GravediggerRole{}public class Data:Obj{public object Role=new GravediggerRole();}
public class PlayerControl:Obj{public static PlayerControl LocalPlayer=new PlayerControl();public static List<PlayerControl> AllPlayerControls=new List<PlayerControl>();public Transform transform=new Transform();public Data Data=new Data();public bool Dead;}
public static class ShipStatus{public static bool Instance=true;}public static class LobbyBehaviour{public static bool Instance;}
public static class Time{public static float unscaledTime=1;}
public static class MarmoSession{public static bool IsHost=false;public static bool InRound=true;public static bool Alive(PlayerControl p)=>p&&!p.Dead;}
public static class Color{public const int white=1;}
public static class MiscUtils{public static int Created;public static ArrowBehaviour CreateArrow(Transform parent,int color){Created++;return new ArrowBehaviour();}}
public class Toggle{public bool Value=true;}public class ArrowOptions{public Toggle ShowBodyArrows=new Toggle();}
public static class Runtime{
 public static ArrowOptions Options=new ArrowOptions();public static Dictionary<DeadBody,ArrowBehaviour> arrows=new Dictionary<DeadBody,ArrowBehaviour>();public static HashSet<byte> removed=new HashSet<byte>();public static object menu;public static bool Choose=true;public static float nextBodyRefresh;public static int BurialsRemoved,MenusClosed;
 public static void CheckCompletion(PlayerControl player){}
 public static void RemoveBodies(){BurialsRemoved++;}public static bool Choosing(PlayerControl p)=>Choose;public static void CloseMenu(){MenusClosed++;menu=null;}
'@
$code+=(Read-Method 'private static void ClearArrows()')
$code+=(Read-Method 'public static void Tick()')
$code+=(Read-Method 'private static void UpdateArrows(')
$code+='}'
$code+=@'
public static class ArrowTests{
 static int n;static void Check(bool value,string name){n++;if(!value)throw new Exception(name);}
 public static int Run(){
  var a=new DeadBody{ParentId=1,TruePosition=10};var b=new DeadBody{ParentId=2,TruePosition=20};Object.Bodies=new[]{a,b};
  Runtime.Tick();Check(Runtime.arrows.Count==2&&MiscUtils.Created==2,"Enabled option creates arrows for both bodies");Check(Runtime.arrows[a].target==10&&Runtime.arrows[b].target==20,"Arrows target correct bodies");
  var first=Runtime.arrows[a];var second=Runtime.arrows[b];Time.unscaledTime=1.01f;Runtime.Options.ShowBodyArrows.Value=false;Runtime.Tick();Check(Runtime.arrows.Count==0&&first.gameObject.Gone&&second.gameObject.Gone,"Turning off destroys existing arrows before scan throttle expires");Check(Object.Scans==1,"Disabled arrows avoid an extra body scan");
  Time.unscaledTime=1.3f;Runtime.menu=new object();Runtime.Choose=false;Runtime.Tick();Check(Runtime.BurialsRemoved==2,"Turning arrows off does not disable accepted burial cleanup");Check(Runtime.MenusClosed==1,"Turning arrows off does not disable role menu cleanup");Check(MiscUtils.Created==2&&Object.Scans==1,"Disabled option creates and scans no arrows");
  Runtime.Options.ShowBodyArrows.Value=true;Time.unscaledTime=1.5f;Runtime.Tick();Check(Runtime.arrows.Count==2&&MiscUtils.Created==4,"Re-enable rebuilds current body arrows");
  a.TruePosition=42;Time.unscaledTime=1.7f;Runtime.Tick();Check(Runtime.arrows[a].target==42&&MiscUtils.Created==4,"Existing arrows track moved bodies without duplication");
  b.Reported=true;Time.unscaledTime=1.9f;Runtime.Tick();Check(Runtime.arrows.Count==1&&!Runtime.arrows.ContainsKey(b),"Reported body loses arrow");
  b.Reported=false;b.gameObject.activeInHierarchy=false;Time.unscaledTime=2.1f;Runtime.Tick();Check(Runtime.arrows.Count==1,"Inactive body has no arrow");
  Runtime.removed.Add(1);Time.unscaledTime=2.3f;Runtime.Tick();Check(Runtime.arrows.Count==0,"Buried body loses arrow");
  Runtime.removed.Clear();b.gameObject.activeInHierarchy=true;Time.unscaledTime=2.5f;Runtime.Tick();PlayerControl.LocalPlayer.Dead=true;Time.unscaledTime=2.7f;Runtime.Tick();Check(Runtime.arrows.Count==0,"Death clears arrows");PlayerControl.LocalPlayer.Dead=false;
  Time.unscaledTime=2.9f;Runtime.Tick();PlayerControl.LocalPlayer.Data.Role=new object();Time.unscaledTime=3.1f;Runtime.Tick();Check(Runtime.arrows.Count==0,"Inherited role no longer receives Gravedigger arrows");PlayerControl.LocalPlayer.Data.Role=new GravediggerRole();
  Time.unscaledTime=3.3f;Runtime.Tick();MarmoSession.InRound=false;Time.unscaledTime=3.5f;Runtime.Tick();Check(Runtime.arrows.Count==0,"Meeting clears arrows");MarmoSession.InRound=true;
  Time.unscaledTime=3.7f;Runtime.Tick();LobbyBehaviour.Instance=true;Time.unscaledTime=3.71f;Runtime.Tick();Check(Runtime.arrows.Count==0,"Lobby clears arrows immediately");LobbyBehaviour.Instance=false;
  Time.unscaledTime=3.9f;Runtime.Tick();ShipStatus.Instance=false;Runtime.Tick();Check(Runtime.arrows.Count==0,"Unloaded map clears arrows");ShipStatus.Instance=true;
  Time.unscaledTime=4.1f;Runtime.Tick();PlayerControl.LocalPlayer=null;Runtime.Tick();Check(Runtime.arrows.Count==0,"Missing local player clears arrows");
  return n;
 }
}
'@
Add-Type -TypeDefinition $code
"PASS $([ArrowTests]::Run()) production Gravedigger Tick/arrow lifecycle checks with game API doubles. No game launched."
$option=Get-Content (Join-Path $Root 'Options/GravediggerOptions.cs') -Raw
if($option -notmatch 'ModdedToggleOption ShowBodyArrows.*GravediggerShowBodyArrows.*, true\)'){throw 'Shared default-on toggle missing'}
[xml]$locale=Get-Content (Join-Path $Root 'Resources/Locale/en_US.xml') -Raw
$label=$locale.resources.string | Where-Object name -eq 'TouMarmo.Option.GravediggerShowBodyArrows'
if($label.'#text' -ne 'Show Body Arrows'){throw 'Missing English option label'}
foreach($suffix in 'MedDescription','TabDescription','WikiDescription'){
 $entry=$locale.resources.string | Where-Object name -eq "TouMarmo.Role.Gravedigger.$suffix"
 if($entry.'#text' -match '(?i)arrows?'){throw "Fixed Gravedigger arrow description remains: $suffix"}
}
'PASS shared option object/default, English label and role descriptions.'
