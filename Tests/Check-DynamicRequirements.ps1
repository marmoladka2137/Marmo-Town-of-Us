param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$rules=(Get-Content (Join-Path $Root 'Modules/RequirementRules.cs') -Raw).Replace('namespace TouMarmo.Modules;','namespace TouMarmo.Modules {')+'}'
Add-Type -TypeDefinition ('using System;'+$rules+@"
public static class RequirementTests {
 public static int Run() {
  int checks=0;
  for(int configured=1;configured<=30;configured++) for(int alive=0;alive<=60;alive++) {
   int result=TouMarmo.Modules.RequirementRules.Effective(configured,alive);
   if(result<1||result>configured||result!=Math.Max(1,Math.Min(configured,alive-2))) throw new Exception("Range invariant");
   if(alive>0&&result<TouMarmo.Modules.RequirementRules.Effective(configured,alive-1))throw new Exception("Monotonicity");
   checks+=2;
  }
  int[] counts={10,5,4,3};int[] expected={3,3,2,1};
  for(int i=0;i<4;i++){if(TouMarmo.Modules.RequirementRules.Effective(3,counts[i])!=expected[i])throw new Exception("Example");checks++;}
  for(int configured=1;configured<=30;configured++)for(int alive=0;alive<=60;alive++){
   int fixedValue=TouMarmo.Modules.RequirementRules.BelowFive(configured,alive,false);
   int scaledValue=TouMarmo.Modules.RequirementRules.BelowFive(configured,alive,true);
   if(fixedValue!=configured)throw new Exception("Disabled Pelican toggle changed configured requirement");
   if(scaledValue!=(alive<5?Math.Max(1,Math.Min(configured,alive-2)):configured))throw new Exception("Pelican below-five threshold");
   checks+=2;
  }
  for(int configured=0;configured<=30;configured++)for(int limit=0;limit<=30;limit++)foreach(int alive in new[]{3,4,5,6}){
   int normal=configured==0?int.MaxValue:configured;
   int capped=limit==0?normal:Math.Min(normal,limit);
   if(TouMarmo.Modules.RequirementRules.StealLimit(configured,limit,alive,false)!=normal)throw new Exception("Bandit disabled cap");
   if(TouMarmo.Modules.RequirementRules.StealLimit(configured,limit,alive,true)!=(alive<5?capped:normal))throw new Exception("Bandit total cap or infinity");
   checks+=2;
  }
  return checks;
 }
}
"@)
"PASS $([RequirementTests]::Run()) production dynamic requirement checks. No Unity or network transport."
