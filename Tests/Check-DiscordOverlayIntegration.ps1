param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$start=Get-Content (Join-Path $Root 'IntegratedTownOfUs/Patches/Misc/DiscordPlatformPatch.cs') -Raw
$status=Get-Content (Join-Path $Root 'IntegratedTownOfUs/Patches/Misc/DiscordStatus.cs') -Raw
if($start -notmatch 'public static void Prefix\(\)'){throw 'Discord Start must not be suppressed'}
if($start -match 'new Discord\.Discord|DiscordManager\.ClientId\s*=|return false|catch'){throw 'Native SDK lifecycle/identity replaced or errors swallowed'}
if($status -match 'activity\.Assets\s*='){throw 'Custom-app asset keys override native SDK identity assets'}
if($status -notmatch 'activity.Details = ModVersion' -or $status -notmatch 'activity.State = GetState'){throw 'MTOU presence text removed'}
Write-Output 'PASS: native Discord Start/identity/lifecycle preserved, no swallowed setup failure or custom-app assets; MTOU presence text retained. Overlay visibility requires actual Discord/game testing.'
