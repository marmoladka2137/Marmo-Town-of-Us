param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$patch=Get-Content (Join-Path $Root 'Events/WladcaPatches.cs') -Raw
$patch=[regex]::Replace($patch,'(?m)^using .*;\r?\n','')
$patch=$patch.Replace('namespace TouMarmo.Events;','namespace TouMarmo.Events {')+'}'
$role=Get-Content (Join-Path $Root 'Roles/WladcaRole.cs') -Raw
$vision=[regex]::Match($role,'public bool HasImpostorVision =>[^;]+;').Value
$immunity=[regex]::Match($role,'public bool HasCommsImmunity =>[^;]+;').Value
$observer=[regex]::Match($role,'public static bool IgnoreCamouflageComms =>[^;]+;').Value
$affected=[regex]::Match($role,'public override bool IsAffectedByComms =>[^;]+;').Value.Replace('override ','')
if(!$vision){throw 'Production vision property missing'}
$code=@'
using System;using HarmonyLib;using MiraAPI.GameOptions;using TouMarmo.Options;using TouMarmo.Roles;using TownOfUs.Options.Maps;using UnityEngine;
namespace HarmonyLib {
 public class HarmonyPatch:Attribute {public HarmonyPatch(Type type,string name){}}
 public class HarmonyPostfix:Attribute {} public class HarmonyPriority:Attribute{public HarmonyPriority(int priority){}}
 public static class Priority{public const int Last=0;}
}
namespace MiraAPI.GameOptions { public static class OptionGroupSingleton<T> where T:new(){ public static T Instance=new(); } }
namespace TouMarmo.Options { public class Toggle {public bool Value;} public class WladcaOptions { public Toggle IgnoreComms=new(),SeeInLights=new(),ImpostorVision=new();} }
namespace TownOfUs.Options.Maps {public static class TownOfUsMapOptions{public static float GetMapBasedCrewmateVision()=>.8f;}}
namespace TownOfUs.Patches {public static class HudManagerPatches {public static bool Camo;public static bool CommsSaboActive()=>Camo;}}
namespace UnityEngine {public static class Mathf{public static float Max(float a,float b)=>Math.Max(a,b);}}
public class Data {public object Role;}
public class PlayerControl {public static PlayerControl LocalPlayer;public Data Data=new();public bool AreCommsAffected()=>true;}
public class NetworkedPlayerInfo {public PlayerControl Object=new();}
public class ShipStatus {public float MaxLightRadius=6;public float CalculateLightRadius()=>0;}
public class NormalOptions {public float CrewLightMod=1.25f;}
public class GameOptionsManager {public static GameOptionsManager Instance=new();public NormalOptions currentNormalGameOptions=new();}
'@
$code+='namespace TouMarmo.Roles {public class WladcaRole {public bool Empowered;'+$vision+$immunity+$observer+$affected+'}}'
$code+=$patch
$code+=@'
public static class Checks {
 public static int Run(){int checks=0;
 var options=OptionGroupSingleton<WladcaOptions>.Instance;var player=new PlayerControl();var info=new NetworkedPlayerInfo{Object=player};PlayerControl.LocalPlayer=player;
 foreach(bool camo in new[]{false,true})foreach(bool empowered in new[]{false,true})foreach(bool ignore in new[]{false,true})foreach(bool vision in new[]{false,true})foreach(bool see in new[]{false,true}){
  TownOfUs.Patches.HudManagerPatches.Camo=camo;options.IgnoreComms.Value=ignore;options.ImpostorVision.Value=vision;options.SeeInLights.Value=see;
  var role=new WladcaRole{Empowered=empowered};player.Data.Role=role;
  if(WladcaRole.IgnoreCamouflageComms!=(empowered&&ignore))throw new Exception("Observer-only camo immunity");checks++;
  if(role.IsAffectedByComms==(empowered&&ignore))throw new Exception("Inactive role must have normal comms disruption");checks++;
  foreach(bool initial in new[]{false,true}){
   bool affected=initial;TouMarmo.Events.WladcaCommsPatch.Postfix(player,ref affected);
   bool expected=!(empowered&&ignore)&&initial;
   if(affected!=expected)throw new Exception("Comms/camouflage state leaked");checks++;
  }
  if(role.HasImpostorVision!=(empowered&&vision))throw new Exception("Impostor vision bypass");checks++;
  float radius=2;TouMarmo.Events.WladcaLightPatch.Postfix(new ShipStatus(),info,ref radius);
  if(Math.Abs(radius-(empowered&&see?6:2))>.001f)throw new Exception("Crew light override bypass");checks++;
 }
 foreach(bool camo in new[]{false,true})foreach(bool initial in new[]{false,true}){
  TownOfUs.Patches.HudManagerPatches.Camo=camo;player.Data.Role=new object();bool affected=initial;TouMarmo.Events.WladcaCommsPatch.Postfix(player,ref affected);
  if(affected!=initial)throw new Exception("Other role changed");checks++;
 }
 return checks;
 }
}
'@
Add-Type -TypeDefinition $code
"PASS $([Checks]::Run()) checks of actual Wladca patches and vision property against API doubles."
$hud=Get-Content (Join-Path $Root 'IntegratedTownOfUs/Modules/Components/HudManagerHelper.cs') -Raw
if($hud -notmatch 'WladcaRole \{ HasCommsImmunity: false \}' -or $hud -notmatch 'CommsSaboActive\(\) && !TouMarmo.Roles.WladcaRole.IgnoreCamouflageComms' -or $hud -notmatch 'playerName = string.Empty;'){throw 'Wladca name masking guard missing'}
'PASS inactive Wladca retains name masking; empowered observer bypasses only local camouflage. Unity/multiplayer not run.'
