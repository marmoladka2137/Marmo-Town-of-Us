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
  return checks;
 }
}
"@)
"PASS $([RequirementTests]::Run()) production dynamic requirement checks. No Unity or network transport."
