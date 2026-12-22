param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
# Execute production victory members and the successful-shot handler with API doubles.
if(Test-Path (Join-Path $Root 'Patches/GamblerSharedVictoryPatch.cs')){throw 'Automatic Neutral victory patch remains'}
$role=Get-Content (Join-Path $Root 'Roles/GamblerRole.cs') -Raw
$members=''
foreach($pattern in @('public bool HasWon\s*=>[^;]+;','public bool MetWinCon\s*=>[^;]+;','public bool WinConditionMet\(\)\s*=>[^;]+;','public override bool DidWin\(GameOverReason reason\)\s*=>[^;]+;')){
 $m=[regex]::Match($role,$pattern)
 if(!$m.Success){throw "Missing production member: $pattern"}
 $members+=$m.Value+[Environment]::NewLine
}
$eventSource=Get-Content (Join-Path $Root 'Events/MarmoEvents.cs') -Raw
$shot=[regex]::Match($eventSource,'(?s)public static void SuccessfulGamblerShot\(AfterMurderEvent @event\)\s*\{.*?\n    \}')
if(!$shot.Success){throw 'Missing successful Cash Out handler'}
$code=@'
#nullable enable annotations
using System;using MiraAPI.GameOptions;using TouMarmo.Options;using TouMarmo.Modules;using TouMarmo.Roles;
public enum GameOverReason{End}
public class Obj{public static implicit operator bool(Obj o)=>o!=null;}
public class Info:Obj{public BaseRole Role;public bool IsDead,Disconnected;}
public class PlayerControl:Obj{public byte PlayerId;public Info Data=new Info();public bool HasDied()=>Data.IsDead;}
public class BaseRole{public virtual bool DidWin(GameOverReason reason)=>false;}
public class AfterMurderEvent{public PlayerControl Source,Target;}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new T();}}
namespace TouMarmo.Options{public class GamblerOptions{public LoanCompletionMode CompletionMode=LoanCompletionMode.WinWithOthers;}}
'@
$policy=Get-Content (Join-Path $Root 'Modules/LoanCompletion.cs') -Raw
$code+=([regex]::Replace($policy,'namespace ([\w.]+);','namespace $1 {'))+'}'
$credit=[regex]::Match($role,'(?s)public void CreditShot\(byte target\)\s*\{.*?\n    \}')
if(!$credit.Success){throw 'Missing shot credit'}
$members+=$credit.Value
$code+='namespace TouMarmo.Roles { public class GamblerRole:BaseRole { public PlayerControl Player;public bool EarnedGoal;public int SuccessfulKills;public int RequiredKills=2;public byte LastShotTargetId=255;'+$members+'}}'
$code+='public static class ShotHandler {'+$shot.Value+'}'
$code+=@'
public static class GamblerTests{
 static int checks;
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
 public static int Run(){
  foreach(var mode in new[]{LoanCompletionMode.EndGameAndWin,LoanCompletionMode.WinWithOthers,LoanCompletionMode.Nothing}){
   var p=new PlayerControl{PlayerId=1};var role=new GamblerRole{Player=p};p.Data.Role=role;
   var victim=new PlayerControl{PlayerId=2};victim.Data.Role=new BaseRole();
   OptionGroupSingleton<GamblerOptions>.Instance.CompletionMode=mode;
   Check(!role.DidWin(GameOverReason.End)&&!role.WinConditionMet()&&!role.MetWinCon,"No unearned victory in any mode");
   role.LastShotTargetId=2;
   ShotHandler.SuccessfulGamblerShot(new AfterMurderEvent{Source=p,Target=victim});
   Check(!role.HasWon,"A shot without confirmed victim death does not complete goal");
   victim.Data.IsDead=true;role.LastShotTargetId=3;
   ShotHandler.SuccessfulGamblerShot(new AfterMurderEvent{Source=p,Target=victim});
   Check(!role.HasWon,"An unrelated kill does not complete Cash Out");
   role.LastShotTargetId=2;
   ShotHandler.SuccessfulGamblerShot(new AfterMurderEvent{Source=p,Target=victim});
   Check(role.SuccessfulKills==1&&!role.HasWon,"First successful shot counts but does not complete quota");
   ShotHandler.SuccessfulGamblerShot(new AfterMurderEvent{Source=p,Target=victim});
   Check(role.SuccessfulKills==1,"Duplicate death cannot count again");
   victim.PlayerId=3;role.LastShotTargetId=3;
   ShotHandler.SuccessfulGamblerShot(new AfterMurderEvent{Source=p,Target=victim});
   Check(role.HasWon,"Second confirmed kill completes quota");
   Check(role.WinConditionMet()==(mode==LoanCompletionMode.EndGameAndWin),"Only selected ending mode ends game");
   Check(role.DidWin(GameOverReason.End)==(mode!=LoanCompletionMode.Nothing),"Completed goal follows reward mode");
   Check(role.MetWinCon==(mode!=LoanCompletionMode.Nothing),"Ghost message follows reward mode");
   p.Data.IsDead=true;
   Check(role.DidWin(GameOverReason.End)==(mode!=LoanCompletionMode.Nothing),"Earned result survives later death");
   p.Data.Disconnected=true;
   Check(!role.DidWin(GameOverReason.End)&&!role.WinConditionMet(),"Disconnected Gambler excluded");
  }
  return checks;
 }
}
'@
Add-Type -TypeDefinition $code -Language CSharp
"PASS $([GamblerTests]::Run()) production Gambler victory and Cash Out checks with API doubles. No live multiplayer."
