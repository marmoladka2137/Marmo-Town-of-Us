param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$source=Get-Content (Join-Path $Root 'Modules/TrollLobby/TrollRuntime.cs') -Raw
$members=[regex]::Match($source,'(?s)public static void NewLobby\(bool enabled\).*?(?=    public static void EndGame\()')
if(!$members.Success){throw 'Missing production lobby lifecycle'}
$code=@'
using System;using System.Collections.Generic;
public class AmongUsClient{public static AmongUsClient Instance=new();public bool AmHost=true;public static implicit operator bool(AmongUsClient c)=>c!=null;}
public static class LobbyBehaviour{public static bool Instance;}
public static class MarmoSession{public static bool GameActive;}
public static class TrollAnnouncements{public static bool? Last;public static void Reset(){Last=null;}public static void Publish(bool enabled,string command){Last=enabled;}}
public class TrollPolicy{
 public Dictionary<int,int> Roles=new(),Modifiers=new(),Blocks=new();
 public void Reset(){Roles.Clear();Modifiers.Clear();Blocks.Clear();}
}
public static class TrollRuntime{
 public static bool Enabled{get;private set;}
 public static bool DisabledForRoom{get;private set;}
 public static bool CreationEnabled;
 public static bool Host=>Enabled&&AmongUsClient.Instance&&AmongUsClient.Instance.AmHost;
 public static readonly TrollPolicy Policy=new();
 private static readonly Dictionary<int,ushort> Proposals=new(),committedRoles=new();
 private static bool collecting,modifiersAssigned;
 public static bool Pending=>collecting||modifiersAssigned||Proposals.Count>0||committedRoles.Count>0;
'@
$code+=$members.Value+'}'
$code+=@'
public static class TrollTests{
 public static int Run(){
  int n=0;
  Action<bool,string> check=(valid,message)=>{if(!valid)throw new Exception(message);n++;};
  TrollRuntime.Clear();TrollRuntime.NewLobby(true);LobbyBehaviour.Instance=true;
  TrollRuntime.Policy.Roles[1]=5;TrollRuntime.Policy.Modifiers[1]=7;TrollRuntime.Policy.Blocks[1]=9;
  check(TrollRuntime.Host,"Mode starts only with enabled creation");
  AmongUsClient.Instance.AmHost=false;TrollRuntime.Disable();
  check(TrollRuntime.Enabled,"Non-host cannot disable");
  AmongUsClient.Instance.AmHost=true;TrollRuntime.Disable();
  check(!TrollRuntime.Enabled&&TrollRuntime.DisabledForRoom,"Host disable locks state");
  check(TrollRuntime.Policy.Roles.Count==0&&TrollRuntime.Policy.Modifiers.Count==0&&TrollRuntime.Policy.Blocks.Count==0,"All private assignment state cleared");
  check(!TrollRuntime.Pending,"No pending assignment left");
  check(TrollAnnouncements.Last==false,"OFF confirmation broadcast");
  TrollRuntime.NewLobby(true);
  check(!TrollRuntime.Enabled&&TrollRuntime.DisabledForRoom,"Repeated host creation callback cannot re-enable existing lobby");
  LobbyBehaviour.Instance=false;MarmoSession.GameActive=true;TrollRuntime.NewLobby(true);
  check(!TrollRuntime.Enabled,"Active game retains room lock");
  MarmoSession.GameActive=false;TrollRuntime.Clear();
  TrollRuntime.NewLobby(true);
  check(TrollRuntime.Enabled&&!TrollRuntime.DisabledForRoom,"New room after disconnect can enable");
  TrollRuntime.ObserveDisabled();LobbyBehaviour.Instance=true;TrollRuntime.NewLobby(true);
  check(!TrollRuntime.Enabled,"Migrated host retains observed OFF lock");
  return n;
 }
}
'@
Add-Type -TypeDefinition $code -Language CSharp
"PASS $([TrollTests]::Run()) production Troll Lobby host lifecycle checks."
