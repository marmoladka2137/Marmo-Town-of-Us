param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Extract([string]$text,[string]$signature){$a=$text.IndexOf($signature);if($a-lt 0){throw $signature};$b=$text.IndexOf('{',$a);$depth=1;$e=$b+1;while($depth-gt 0){if($text[$e]-eq '{'){$depth++};if($text[$e]-eq '}'){$depth--};$e++};$text.Substring($a,$e-$a)}
$engine=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/DraftEngine.cs" -Raw
$code=@'
using System;using System.Linq;using System.Collections.Generic;
namespace AmongUs.GameOptions{public enum RoleTypes{Crewmate=0,Impostor=1,Example=100}}
public enum RoleAlignment{Crewmate,NeutralKilling}
public static class DraftRolePool{
 public static int Copies=1;public static bool IsRoleUsableAndEnabled(string n)=>n=="100";
 public static ushort ResolveRoleIdFromName(string n)=>100;public static bool IsImpostorRoleId(ushort r)=>false;
 public static bool IsImpostorRoleName(string n)=>false;public static bool IsNeutralRoleName(string n)=>false;
 public static RoleAlignment GetRoleAlignment(string n)=>RoleAlignment.Crewmate;public static int GetMaxCountForRoleName(string n)=>Copies;
}
public class DraftSlotContext{
 public int PickedImps,PickedNeuts,PickedNeutKilling,MaxImps=3,MaxNeuts=3,MaxNeutKilling=3;
 public Dictionary<ushort,int> AssignedCountsById=new();public Dictionary<string,int> AssignedCountsByName=new();
 public ushort GetRepresentativeId(string n)=>100;
}
public class Stats{public Dictionary<ushort,int> assignedCountsById=new();}
public class Engine{
 public List<string> _pool=new();public Dictionary<int,List<string>> _reservedSeatsBySlot=new();public Stats stats=new();
 private Stats GetDraftStats(int slot)=>stats;
 private static string BaseRoleName(string n)=>n.Split('|')[0];private static string NormalizeRoleNameKey(string n)=>BaseRoleName(n);
 private int SeatWeightForRoleName(string n)=>1;private bool PickPreservesFactionQuotas(string n,DraftSlotContext c)=>true;
'@
foreach($signature in @('private bool CanConfirmPick','private void PruneExhaustedRoleSeats','private void RemoveAllSeatsForBaseName','private static void RemoveAllSeatsForBaseName')){
 $code+=(Extract $engine $signature).Replace('private bool CanConfirmPick','public bool CanConfirmPick').Replace('private void PruneExhaustedRoleSeats','public void PruneExhaustedRoleSeats')
}
$code+='}'
$code+=@'
public static class Checks{public static int Run(){int n=0;void Check(bool v,string s){n++;if(!v)throw new Exception(s);}
 foreach(int copies in new[]{1,2,3}){
  DraftRolePool.Copies=copies;
  for(int count=0;count<=copies+1;count++){
   var context=new DraftSlotContext();context.AssignedCountsById[100]=count;context.AssignedCountsByName["100"]=count;
   var engine=new Engine();Check(engine.CanConfirmPick("100|seat",context)==(count<copies),"Real host validation obeys configured role amount");
   engine.stats.assignedCountsById[100]=count;engine._pool.Add("100|remaining");engine._reservedSeatsBySlot[2]=new(){"100|reserved","200|other"};
   engine.PruneExhaustedRoleSeats(100,"100");
   Check(engine._pool.Count==(count<copies?1:0),"A remaining role seat is kept until its configured copy limit is reached");
   Check(engine._reservedSeatsBySlot[2].Contains("100|reserved")== (count<copies),"Reserved offers are removed only after the final allowed role copy");
   Check(engine._reservedSeatsBySlot[2].Contains("200|other"),"Pruning exhausted role does not remove other roles");
  }
 }
 DraftRolePool.Copies=1;var byName=new DraftSlotContext();byName.AssignedCountsByName["100"]=1;
 Check(!new Engine().CanConfirmPick("100|another-seat",byName),"Name/seat alias cannot evade a consumed role limit");
 return n;}}
'@
Add-Type -TypeDefinition $code
"PASS $([Checks]::Run()) production role-copy validation and pool/reservation pruning checks (role API doubles)."
if($engine.Contains('TryResolveFirst(DraftPoolBuilder.GetAllowedCrewFallbackNames(),out emergencyId)')){throw 'Uncapped role fallback remains'}
'PASS emergency assignment has no uncapped role fallback.'
