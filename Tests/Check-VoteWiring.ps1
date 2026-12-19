param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Extract([string]$text,[string]$start){
 $a=$text.IndexOf($start);if($a-lt 0){throw $start}
 $b=$text.IndexOf('{',$a);$depth=1;$e=$b+1
 while($depth-gt 0){if($text[$e]-eq '{'){$depth++};if($text[$e]-eq '}'){$depth--};$e++}
 $text.Substring($a,$e-$a)
}
$knights=Get-Content "$Root/IntegratedTownOfUs/Events/Misc/KnightedEvents.cs" -Raw
$mayor=Get-Content "$Root/IntegratedTownOfUs/Events/Crewmate/MayorEvents.cs" -Raw
$miraRoot=Join-Path $Root '../../work/TOU-Mira/GitSubmodules/MiraAPI/MiraAPI'
$mira=Get-Content "$miraRoot/Voting/VotingUtils.cs" -Raw
$handle=Extract $mira 'private static void HandleVote('
$handle=$handle.Replace('private static void','public static void')
$code=@'
using System;using System.Linq;using System.Collections.Generic;
public class Role {}
public class MonarchRole:Role{public bool BonusVote;}
public class MayorRole:Role{public bool Revealed;}
public class KnightedModifier{}
public class Info{public Role Role=new Role();}
public class PlayerControl{public Info Data=new Info();public bool Knighted;public bool HasModifier<T>()=>Knighted;}
public class PlayerVoteData{
 public PlayerControl Owner=new PlayerControl();public int VotesRemaining=1;public List<byte> Votes=new List<byte>();
 public void SetRemainingVotes(int n)=>VotesRemaining=n;
 public void DecreaseRemainingVotes(int n)=>VotesRemaining=Math.Max(0,VotesRemaining-n);
 public bool VotedFor(byte id)=>Votes.Contains(id);
 public void VoteForPlayer(byte id)=>Votes.Add(id);
}
public class HandleVoteEvent{
 public PlayerVoteData VoteData;public byte TargetId;public bool IsCancelled,PreventVote;
 public HandleVoteEvent(PlayerVoteData data,byte target,bool overruling=false){VoteData=data;TargetId=target;}
 public void Cancel()=>IsCancelled=true;
}
public static class MiraEventManager{
 public static bool Reverse;
 public static void InvokeEvent(HandleVoteEvent e){
  if(Reverse){MayorEvents.HandleVoteEvent(e);KnightedEvents.HandleVoteEvent(e);}
  else{KnightedEvents.HandleVoteEvent(e);MayorEvents.HandleVoteEvent(e);}
 }
}
public static class KnightedEvents{public static bool ShowVotes;public static int TotalVotes=2;
'@
$code+=(Extract $knights 'public static void HandleVoteEvent(')+'}'
$code+='public static class MayorEvents{'+(Extract $mayor 'public static void HandleVoteEvent(')+'}'
$code+='public static class VotingUtils{'+$handle+'}'
$code+=@'
public static class VoteChecks{
 public static int Run(){
 int n=0;void Check(bool v,string s){n++;if(!v)throw new Exception(s);}
 foreach(bool reverse in new[]{false,true})
 foreach(bool visible in new[]{false,true})
 foreach(bool knighted in new[]{false,true})
 foreach(Role role in new Role[]{new Role(),new MonarchRole{BonusVote=false},new MonarchRole{BonusVote=true},new MayorRole{Revealed=true}}){
 MiraEventManager.Reverse=reverse;KnightedEvents.ShowVotes=visible;
 var data=new PlayerVoteData{Owner=new PlayerControl{Data=new Info{Role=role},Knighted=knighted}};
 int expected=role is MayorRole?3:role is MonarchRole monarch&&monarch.BonusVote?2:1;
 if(visible&&knighted)expected++;
 VotingUtils.HandleVote(data,7,false,out var rejected);
 Check(!rejected&&data.Votes.Count==expected,"Full ballot count, including Mira's VotedFor guard: "+role.GetType().Name);
 Check(data.VotesRemaining==0,"Ballot must consume ordinary voting opportunity");
 Check(data.Votes.All(id=>id==7),"Every extra vote targets the selected player");
 }
 return n;}}
'@
Add-Type -TypeDefinition $code
"PASS $([VoteChecks]::Run()) production Monarch/Knight/Mayor and Mira vote-pipeline checks."
$rules=Get-Content "$Root/Modules/RoleUpdateRules.cs" -Raw
if($rules.Contains('public static void MonarchVote(')){throw 'Duplicate Monarch vote handler remains registered.'}
'PASS Monarch has one registered voting path.'
