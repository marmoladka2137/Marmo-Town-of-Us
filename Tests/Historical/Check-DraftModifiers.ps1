param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
& "$Root/../../work/.dotnet-sdk/dotnet.exe" run --project "$Root/tools/DraftModifierTests/DraftModifierTests.csproj" -c Release
if($LASTEXITCODE-ne 0){throw 'Draft modifier regressions failed'}
