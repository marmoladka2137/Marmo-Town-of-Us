param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Extract([string]$text,[string]$signature){
 $a=$text.IndexOf($signature);if($a-lt 0){throw "Missing: $signature"}
 $b=$text.IndexOf('{',$a);$depth=1;$e=$b+1
 while($depth-gt 0){if($text[$e]-eq '{'){$depth++};if($text[$e]-eq '}'){$depth--};$e++}
 $text.Substring($a,$e-$a)
}
$doctor=Get-Content "$Root/Modules/Doctor/DoctorRuntime.cs" -Raw
$network=Get-Content "$Root/IntegratedTownOfUs/Networking/CustomTouMurderRpcs.cs" -Raw
$protection=Get-Content "$Root/Modules/ProtectionRuntime.cs" -Raw
$code=@'
using System;using System.Linq;using System.Collections.Generic;
[Flags]public enum MurderResultFlags{Succeeded=1,FailedError=2,FailedProtected=4,DecisionByHost=8}
public enum MeetingAnimation{RoleSpecific,PlayerNameplateAnimation}
public enum MeetingCheck{ForMeeting,OutsideMeeting,Ignore}
public enum ProtectionKind{Doctor}
public static class LobbyBehaviour{public static bool Instance;}
public static class MeetingHud{public static bool Instance=true;}
public static class ExileController{public static bool Instance;}
public class DoctorShieldModifier{}
public class PlayerData{public object Role=new();}
public class PlayerControl{
 public static PlayerControl LocalPlayer;public byte PlayerId;public bool AmOwner,Dead,Shield,Bypass,isKilling,Host;
 public PlayerData Data=new();public bool HasModifier<T>()=>Shield;public void RemoveModifier<T>(){Shield=false;}
 public bool IsHost()=>Host;
}
public class BeforeMurderEvent{
 public PlayerControl Source,Target;public bool IgnoreDefense,IsCancelled;
 public BeforeMurderEvent(PlayerControl s,PlayerControl t,bool indirect,bool ignore,MeetingCheck check){Source=s;Target=t;IgnoreDefense=ignore;}
 public void Cancel()=>IsCancelled=true;
}
public static class MiraEventManager{public static bool CancelEarly;public static void InvokeEvent(BeforeMurderEvent e){if(CancelEarly)e.Cancel();DoctorRuntime.Shield(e);}}
public static class MiscUtils{public static int Warnings;public static void RunAnticheatWarning(PlayerControl p){Warnings++;}}
public static class MarmoSession{
 public static bool IsHost=>PlayerControl.LocalPlayer.Host;
 public static Dictionary<byte,PlayerControl> Players=new();
 public static PlayerControl Player(byte id)=>Players.GetValueOrDefault(id);
 public static bool Alive(PlayerControl p)=>p!=null&&!p.Dead;
}
public class DoctorState{public HashSet<byte> Shields=new();}
namespace TownOfUs.Roles.Crewmate{public class VigilanteRole{public int MaxKills=2,UiRefreshes;public void OnBallisticShieldBlock(){UiRefreshes++;}}}
public static class ProtectionRuntime{
 public static int Blocks;
 public static bool MayDefend(BeforeMurderEvent e,PlayerControl target)=>!e.IsCancelled&&!target.Bypass;
 public static bool Block(BeforeMurderEvent e,PlayerControl source,PlayerControl target,ProtectionKind kind,PlayerControl provider){if(!MayDefend(e,target))return false;e.Cancel();Blocks++;return true;}
'@
$code+=(Extract $protection 'public static void Prepare')+'}'
$code+='public static class DoctorRuntime{public static Dictionary<byte,DoctorState> States=new();'
foreach($signature in @('public static void RpcBreakShield','public static void Shield','public static bool BlockMeetingAttack','private static bool TryBlockShield','public static void ConsumeBlockedMeetingShot')){
 $code+=Extract $doctor $signature
}
$code+='}'
$code+='public static class MurderNetwork{public static int Confirmations;public static MurderResultFlags LastResult;'
$code+=Extract $network 'public static void RpcMeetingMurder('
$code+=@'
 // Transport/death API double: real request and Doctor methods above produce the host result.
 public static void RpcConfirmMeetingMurder(PlayerControl host,PlayerControl source,PlayerControl target,MurderResultFlags flags,MeetingAnimation animation,int associated,string cause){
  if(!host.IsHost())throw new Exception("Untrusted confirmation");
  Confirmations++;LastResult=flags;
  var result=flags|MurderResultFlags.DecisionByHost;
  DoctorRuntime.ConsumeBlockedMeetingShot(source,result,cause);
  source.isKilling=false;
  if(result.HasFlag(MurderResultFlags.Succeeded)&&!result.HasFlag(MurderResultFlags.FailedProtected)&&!result.HasFlag(MurderResultFlags.FailedError))target.Dead=true;
 }
}
public static class Checks{
 public static int Run(){int n=0;void Check(bool v,string s){n++;if(!v)throw new Exception(s);}
 (PlayerControl,PlayerControl) Setup(bool shield=true,bool remote=false){
  LobbyBehaviour.Instance=false;MeetingHud.Instance=true;ExileController.Instance=false;MiraEventManager.CancelEarly=false;
  ProtectionRuntime.Blocks=0;MurderNetwork.Confirmations=0;MarmoSession.Players.Clear();DoctorRuntime.States.Clear();
  var host=new PlayerControl{PlayerId=0,Host=true,AmOwner=true};PlayerControl.LocalPlayer=host;
  var shooter=remote?new PlayerControl{PlayerId=1}:host;
  var target=new PlayerControl{PlayerId=2,Shield=shield};MarmoSession.Players[2]=target;
  var doctor=new PlayerControl{PlayerId=3};MarmoSession.Players[3]=doctor;
  DoctorRuntime.States[3]=new DoctorState();if(shield)DoctorRuntime.States[3].Shields.Add(2);
  return(shooter,target);
 }
 foreach(var cause in new[]{"Guess","Hugger","Deputy","Doomsayer"})foreach(bool remote in new[]{false,true}){
  var(s,t)=Setup(remote:remote);var vigi=new TownOfUs.Roles.Crewmate.VigilanteRole();s.Data.Role=vigi;
  MurderNetwork.RpcMeetingMurder(s,t,MeetingAnimation.RoleSpecific,causeOfDeath:cause);
  Check(!s.Dead&&!t.Dead,"Protected target and attacker survive: "+cause);
  Check(!t.Shield&&!DoctorRuntime.States[3].Shields.Contains(2),"Host consumes exactly the existing Doctor shield");
  Check(MurderNetwork.Confirmations==1&&MurderNetwork.LastResult==MurderResultFlags.FailedProtected,"Host broadcasts blocked status rather than success/error");
  Check(vigi.MaxKills==(cause=="Guess"?1:2),"Only Vigilante guesses need the missing AfterMurder shot cost");
  Check(vigi.UiRefreshes==(!remote&&cause=="Guess"?1:0),"Private shooter UI refresh stays local");
  Check(!s.isKilling,"Failed meeting death releases the killer flag");
  MurderNetwork.RpcMeetingMurder(s,t,MeetingAnimation.RoleSpecific,causeOfDeath:cause);
  Check(t.Dead&&ProtectionRuntime.Blocks==1,"Second attempt follows normal death once single-hit shield is gone");
 }
 foreach(var cause in new[]{"Jailor","Papetir","Gambler","Misguess","null"}){
  var(s,t)=Setup();MurderNetwork.RpcMeetingMurder(s,t,MeetingAnimation.RoleSpecific,causeOfDeath:cause);
  Check(t.Dead&&t.Shield&&ProtectionRuntime.Blocks==0,"Unrelated meeting deaths keep previous rules: "+cause);
 }
 {
  var(s,t)=Setup(false);MurderNetwork.RpcMeetingMurder(s,t,MeetingAnimation.RoleSpecific,causeOfDeath:"Guess");
  Check(t.Dead&&ProtectionRuntime.Blocks==0,"Unshielded target remains killable");
 }
 {
  var(s,t)=Setup();MeetingHud.Instance=false;MurderNetwork.RpcMeetingMurder(s,t,MeetingAnimation.RoleSpecific,causeOfDeath:"Guess");
  Check(!t.Dead&&t.Shield&&ProtectionRuntime.Blocks==0,"Stale meeting request never consumes shield");
 }
 {
  var(s,t)=Setup();MiraEventManager.CancelEarly=true;MurderNetwork.RpcMeetingMurder(s,t,MeetingAnimation.RoleSpecific,causeOfDeath:"Guess");
  Check(t.Shield&&ProtectionRuntime.Blocks==0&&MurderNetwork.LastResult==MurderResultFlags.FailedError,"Earlier rejection does not consume Doctor shield or a new protected-shot cost");
 }
 {
  var(s,t)=Setup();t.Bypass=true;MurderNetwork.RpcMeetingMurder(s,t,MeetingAnimation.RoleSpecific,causeOfDeath:"Guess");
  Check(t.Dead&&t.Shield,"Dirtek/bond bypass remains honored");
 }
 {
  var(s,t)=Setup();s.Shield=true;MurderNetwork.RpcMeetingMurder(s,s,MeetingAnimation.RoleSpecific,causeOfDeath:"Guess");
  Check(s.Dead&&s.Shield,"Own shield does not cancel a self-misguess");
 }
 foreach(bool ignore in new[]{false,true}){
  var(s,t)=Setup();MeetingHud.Instance=false;var e=new BeforeMurderEvent(s,t,false,ignore,MeetingCheck.OutsideMeeting);
  DoctorRuntime.Shield(e);Check(e.IsCancelled==!ignore&&t.Shield==ignore,"Ordinary-round shield keeps IgnoreDefense semantics");
 }
 {
  var(s,t)=Setup();PlayerControl.LocalPlayer.Host=false;var e=new BeforeMurderEvent(s,t,true,true,MeetingCheck.ForMeeting);
  Check(DoctorRuntime.BlockMeetingAttack(e,"Hugger")&&t.Shield&&DoctorRuntime.States[3].Shields.Contains(2),"Non-host never locally consumes shared shield state");
 }
 foreach(var result in new[]{MurderResultFlags.Succeeded|MurderResultFlags.DecisionByHost,MurderResultFlags.FailedProtected,MurderResultFlags.FailedError|MurderResultFlags.DecisionByHost}){
  var(s,t)=Setup();var vigi=new TownOfUs.Roles.Crewmate.VigilanteRole();s.Data.Role=vigi;
  DoctorRuntime.ConsumeBlockedMeetingShot(s,result,"Guess");Check(vigi.MaxKills==2,"Only a host-confirmed shield block spends the missing shot");
 }
 {
  var(s,t)=Setup();var vigi=new TownOfUs.Roles.Crewmate.VigilanteRole{MaxKills=0};s.Data.Role=vigi;
  DoctorRuntime.ConsumeBlockedMeetingShot(s,MurderResultFlags.DecisionByHost|MurderResultFlags.FailedProtected,"Guess");Check(vigi.MaxKills==0,"Shot count never becomes negative");
 }
 return n;}
}
'@
Add-Type -TypeDefinition $code
"PASS $([Checks]::Run()) production Doctor-shield/request/cost regressions (transport/death API doubles)."
if($doctor.Contains('DoctorDirectMurderPatch') -or $doctor.Contains('Immortal(')){throw 'Doctor immortality remains in runtime'}
$options=Get-Content "$Root/Options/NewCrewOptions.cs" -Raw
if($options.Contains('Invulnerable After Reveal')){throw 'Removed invulnerability setting still exposed'}
'PASS removed Doctor invulnerability runtime and setting.'
