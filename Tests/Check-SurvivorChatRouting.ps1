param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Extract([string]$text,[string]$start){
 $a=$text.IndexOf($start);if($a-lt 0){throw $start}
 $b=$text.IndexOf('{',$a);$depth=1;$e=$b+1
 while($depth-gt 0){if($text[$e]-eq '{'){$depth++};if($text[$e]-eq '}'){$depth--};$e++}
 $text.Substring($a,$e-$a)
}
$native=Get-Content "$Root/IntegratedTownOfUs/Patches/Options/TeamChatPatches.cs" -Raw
$code=@'
using MiraAPI.GameOptions;
using TouMarmo.Modules;
using TownOfUs.Roles.Neutral;
public static partial class TeamChatPatches {
 public static partial class TeamChatManager {
'@
foreach($method in @('public static void RegisterBuiltInChats(', 'public static List<AvailableTeamChat> GetAllAvailableChats(', 'public static AvailableTeamChat? GetCurrentChat(', 'public static bool SendMessage(')){
 $code+=(Extract $native $method)+"`n"
}
$code+='}'+"`n"
$code+=(Extract $native 'public static void RpcSendVampTeamChat(').Replace('void RpcSendVampTeamChat(', 'void DeliverVampTeamChat(')+"`n"
$code+=(Extract $native 'public static void RpcSendImpTeamChat(').Replace('void RpcSendImpTeamChat(', 'void DeliverImpTeamChat(')+"`n"+'}'
Set-Content "$Root/tools/SurvivorChatRoutingTests/GeneratedHandlers.cs" $code -Encoding utf8
& "$Root/../../work/.dotnet-sdk/dotnet.exe" run --project "$Root/tools/SurvivorChatRoutingTests/SurvivorChatRoutingTests.csproj" -c Release
if($LASTEXITCODE-ne 0){throw 'Survivor chat routing regression failed'}
