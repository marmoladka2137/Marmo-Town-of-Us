param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$raw=Get-Content (Join-Path $Root 'Modules/Necromancer/NecromancerRuntime.cs') -Raw
function Method([string]$signature){$start=$raw.IndexOf($signature);if($start -lt 0){throw $signature};$open=$raw.IndexOf('{',$start);$i=$open+1;$depth=1;while($depth){if($raw[$i] -eq '{'){$depth++};if($raw[$i] -eq '}'){$depth--};$i++};$raw.Substring($start,$i-$start)}
$methods=(Method 'public static void Killed(')+(Method 'public static void RpcDisableKill(')+(Method 'public static void RpcAttackState(')
$code=@'
using System;using System.Collections.Generic;
public class NecromancerRole{}
public class Data{public object Role=new NecromancerRole();}
public class PlayerControl{public static PlayerControl LocalPlayer=new(){Host=true};public byte PlayerId;public Data Data=new();public bool Host,Dead;public bool IsHost()=>Host;public bool HasDied()=>Dead;public static implicit operator bool(PlayerControl p)=>p!=null;}
public class AfterMurderEvent{public PlayerControl Source,Target;public AfterMurderEvent(PlayerControl s,PlayerControl t){Source=s;Target=t;}}
public class RegisterEvent:Attribute{}public class MethodRpc(uint id):Attribute{public uint Id=id;public RpcLocalHandling LocalHandling{get;set;}}public enum RpcLocalHandling{Before}
public static class MarmoSession{public static bool IsHost=true;}
public class Flag{public bool Value;}public class Number{public float Value;}
public class OptionsType{public Flag DisableKillAfterCrewmate=new();public Number KillsPerControl=new(){Value=10},KillCooldown=new(){Value=3};}
public class State{public bool Active=true,AttackPending=true,PendingInnocentCrewmate=true,KillPermanentlyDisabled,Killed;public byte PendingVictim=2;public int Kills;public float KillAt;}
public static class Time{public static float time;}public static class Mathf{public static float Max(float a,float b)=>Math.Max(a,b);public static float Clamp(float v,float a,float b)=>Math.Clamp(v,a,b);}
public static class AbilityLimits{public static int Count(float v)=>v==0?int.MaxValue:(int)v;}
public static class FeedbackRules{public static int CorpseKills(int n,bool pending,bool killed)=>pending&&killed?n+1:n;}
public static class Runtime{public static OptionsType Options=new();public static State S=new();public static State For(PlayerControl p)=>S;
'@+$methods+@'
}
public static class Tests{public static int Run(){int n=0;void Check(bool ok){n++;if(!ok)throw new Exception("Necromancer lock regression "+n);}
var owner=new PlayerControl{PlayerId=1};var victim=new PlayerControl{PlayerId=2,Dead=true};
foreach(var enabled in new[]{false,true})foreach(var crew in new[]{false,true})foreach(var dead in new[]{false,true}){
 Runtime.S=new(){PendingInnocentCrewmate=crew};Runtime.Options.DisableKillAfterCrewmate.Value=enabled;victim.Dead=dead;Runtime.Killed(new(owner,victim));
 Check(Runtime.S.KillPermanentlyDisabled==(enabled&&crew&&dead));
 Check(Runtime.S.Kills==(dead?1:0));
}
Runtime.S=new(){Active=false};Runtime.RpcDisableKill(new(){Host=false},owner);Check(!Runtime.S.KillPermanentlyDisabled);
Runtime.RpcDisableKill(PlayerControl.LocalPlayer,owner);Check(Runtime.S.KillPermanentlyDisabled);
Runtime.S.Active=true;Runtime.RpcAttackState(PlayerControl.LocalPlayer,owner,false,false,0);Check(Runtime.S.KillPermanentlyDisabled);
MarmoSession.IsHost=false;Runtime.S=new();Runtime.Options.DisableKillAfterCrewmate.Value=true;Runtime.Killed(new(owner,victim));Check(!Runtime.S.KillPermanentlyDisabled);
Runtime.RpcDisableKill(PlayerControl.LocalPlayer,owner);Check(Runtime.S.KillPermanentlyDisabled);return n;}}
'@
Add-Type -TypeDefinition $code
$count=[Tests]::Run()
if($raw -match 'KillPermanentlyDisabled\s*=\s*false'){throw 'Permanent lock is explicitly reset mid-game'}
if($raw -notmatch 's\.KillPermanentlyDisabled \|\|'){throw 'Host does not enforce lock'}
$options=Get-Content (Join-Path $Root 'Options/NewCrewOptions.cs') -Raw
if($options -notmatch 'Disable Kill Ability After Killing a Crewmate", false'){throw 'Option text/default changed'}
Write-Output "PASS $count production confirmed-kill/host-auth/replication checks plus lock lifecycle/default guards. No live RPC transport executed."
