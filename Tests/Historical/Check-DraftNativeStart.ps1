param([string]$Root=(Split-Path $PSScriptRoot -Parent))
$source=Get-Content -LiteralPath "$Root/IntegratedTownOfUs/Modules/DraftMode/DraftEngine.cs" -Raw
$start=$source.IndexOf('private IEnumerator CoAutoStartGame(int session,float delay = 0f)')
if($start-lt 0){throw 'Missing native draft start method'}
$open=$source.IndexOf('{',$start);$depth=1;$end=$open+1
while($depth-gt 0){if($source[$end]-eq '{'){$depth++}elseif($source[$end]-eq '}'){$depth--};$end++}
$generated='using System.Collections;using UnityEngine;using TownOfUs.Patches.DraftMode;namespace TownOfUs.Modules.DraftMode {public partial class DraftEngineBehaviour {'+$source.Substring($start,$end-$start)+'}}'
$generated | Set-Content -LiteralPath "$Root/tools/DraftNativeStartTests/GeneratedStart.cs" -Encoding UTF8
& "$Root/../../work/.dotnet-sdk/dotnet.exe" run --project "$Root/tools/DraftNativeStartTests/DraftNativeStartTests.csproj" -c Release
if($LASTEXITCODE-ne 0){throw 'Draft native-start regression failed'}
