param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Extract([string]$text,[string]$start){
 $a=$text.IndexOf($start);if($a-lt 0){throw $start}
 $b=$text.IndexOf('{',$a);$depth=1;$e=$b+1
 while($depth-gt 0){if($text[$e]-eq '{'){$depth++};if($text[$e]-eq '}'){$depth--};$e++}
 $text.Substring($a,$e-$a)
}
$assassin=Get-Content "$Root/IntegratedTownOfUs/Modifiers/Game/Assailant/AssassinModifier.cs" -Raw
$vigi=Get-Content "$Root/IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/VigilanteRole.cs" -Raw
$feedback=Get-Content "$Root/Modules/BallisticShield/BallisticShieldFeedback.cs" -Raw
$modifier=Get-Content "$Root/Modifiers/BallisticShieldModifier.cs" -Raw
$code=@'
using MiraAPI.GameOptions;using MiraAPI.Modifiers;using Reactor.Utilities;using UnityEngine;
using TownOfUs.Modifiers.Crewmate;using TownOfUs.Modifiers.Game.Assailant;using TownOfUs.Roles.Crewmate;
using TownOfUs.Modules;using TownOfUs.Options;using TownOfUs.Options.Roles.Crewmate;
using TouMarmo.Modules.BallisticShield;
public class AssassinHarness:AssassinModifier {
 public PlayerControl player=null!;public DummyMenu shapeMenu=new();public DummyMenu meetingMenu=new();
'@
$code+=(Extract $assassin 'bool ClickHandler(PlayerControl victim)').Replace('bool ClickHandler(', 'public bool ClickHandler(')+'}'
$code+='public class VigilanteHarness:VigilanteRole {public PlayerControl player=null!;public DummyMenu shapeMenu=new();public DummyMenu meetingMenu=new();'
$code+=(Extract $vigi 'bool ClickHandler(PlayerControl victim)').Replace('bool ClickHandler(', 'public bool ClickHandler(')+'}'
$code+='namespace TouMarmo.Modules.BallisticShield { public static class BallisticShieldFeedback {private static int generation;'
$code+=($feedback -split "`n" | Where-Object {$_ -match 'public const string BlockedMessage'})
$code+=(Extract $feedback 'public static void Blocked(')
$code+='public static List<byte> Flashes=new(); private static System.Collections.IEnumerator Flash(int token){Flashes.Add(PlayerControl.LocalPlayer.PlayerId);yield break;}public static void Clear(){generation++;Flashes.Clear();}}}'
$assignmentStart=$modifier.IndexOf('public override bool IsModifierValidOn(')
$assignmentEnd=$modifier.IndexOf(';',$assignmentStart)
$code+='public class AssignmentHarness:AssignmentBase{'+$modifier.Substring($assignmentStart,$assignmentEnd-$assignmentStart+1)+'}'
Set-Content "$Root/tools/BallisticShieldTests/GeneratedHandlers.cs" $code -Encoding utf8
& "$Root/../../work/.dotnet-sdk/dotnet.exe" run --project "$Root/tools/BallisticShieldTests/BallisticShieldTests.csproj" -c Release
if($LASTEXITCODE-ne 0){throw 'Ballistic Shield production regression failed'}
