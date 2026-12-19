param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Method([string]$file,[string]$signature){$raw=Get-Content (Join-Path $Root $file) -Raw;$start=$raw.IndexOf($signature);if($start -lt 0){throw $signature};$open=$raw.IndexOf('{',$start);$i=$open+1;$depth=1;while($depth){if($raw[$i] -eq '{'){$depth++};if($raw[$i] -eq '}'){$depth--};$i++};$raw.Substring($start,$i-$start)}
$extensions=Get-Content (Join-Path $Root 'IntegratedTownOfUs/Utilities/Extensions.cs') -Raw
$start=$extensions.IndexOf('    public static bool HasEvilCrewAlliance(');$end=$extensions.IndexOf('    public static bool IsCrewmate(this RoleBehaviour', $start)
$helpers=$extensions.Substring($start,$end-$start)
$seer=Method 'IntegratedTownOfUs/Buttons/Classic/Crewmate/CrewmateInvestigative/SeerRevealButton.cs' 'public static bool IsEvil('
$oracle=(Method 'IntegratedTownOfUs/Buttons/Classic/Crewmate/CrewmateProtective/OracleConfessButton.cs' 'private static int ChooseRevealedFaction(').Replace('private static','public static')
$code=@'
using System;using System.Linq;using System.Collections.Generic;
public class CrewpostorModifier{}public class EgotistModifier{}
public enum RoleAlignment{CrewmateKilling,NeutralBenign,NeutralEvil,NeutralKilling,NeutralOutlier,Other}
public class PlayerControl{public bool Data=true;public int Team;public bool Traitor;public RoleAlignment Alignment;public HashSet<Type> Mods=new();public static implicit operator bool(PlayerControl p)=>p!=null;public bool HasModifier<T>()=>Mods.Contains(typeof(T));public bool IsCrewmate()=>Team==0;public bool IsImpostor()=>Team==1;public bool IsTraitor()=>Traitor;public bool Is(RoleAlignment a)=>Alignment==a;}
public class Flag{public bool Value;}
public class SeerOptions{public Flag ShowCrewmateKillingAsRed=new(),ShowNeutralBenignAsRed=new(),ShowNeutralEvilAsRed=new(),ShowNeutralKillingAsRed=new(),ShowNeutralOutlierAsRed=new(),SwapTraitorColors=new();}
public class OracleOptions{public int RevealAccuracyPercentage=100;}
public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}
public static class Random{public static int RandomRangeInt(int a,int b)=>a;}
public static class Extensions{
'@ + $helpers + '}' + 'public static class Detection{' + $seer + $oracle + '}' + @'
public static class Tests{public static int Run(){int n=0;void Check(bool ok){n++;if(!ok)throw new Exception("Evil detection regression "+n);}
for(int team=0;team<3;team++)for(int mods=0;mods<4;mods++){
 var p=new PlayerControl{Team=team,Alignment=RoleAlignment.Other};if((mods&1)!=0)p.Mods.Add(typeof(CrewpostorModifier));if((mods&2)!=0)p.Mods.Add(typeof(EgotistModifier));
 Check(p.HasEvilCrewAlliance()==(mods!=0));Check(p.IsInnocentCrewmate()==(team==0&&mods==0));
 Check(Detection.IsEvil(p)==(mods!=0||team==1));
 Check(Detection.ChooseRevealedFaction(p)==(mods!=0||team==1?2:team==0?0:1));
 Check(p.Team==team&&p.Alignment==RoleAlignment.Other);
}
return n;}}
'@
Add-Type -TypeDefinition $code
$count=[Tests]::Run()
Write-Output "PASS $count production Evil-alliance/Seer/Oracle classification checks; teams and role alignment unchanged."
