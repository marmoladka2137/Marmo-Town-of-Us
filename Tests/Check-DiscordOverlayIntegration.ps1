param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$start=Get-Content (Join-Path $Root 'IntegratedTownOfUs/Patches/Misc/DiscordPlatformPatch.cs') -Raw
$status=Get-Content (Join-Path $Root 'IntegratedTownOfUs/Patches/Misc/DiscordStatus.cs') -Raw
if($start -notmatch 'public static void Prefix\(\)'){throw 'Discord Start must not be suppressed'}
if($start -match 'new Discord\.Discord|DiscordManager\.ClientId\s*=|return false|catch'){throw 'Native SDK lifecycle/identity replaced or errors swallowed'}
if(!$status.Contains('assets.LargeImage = "https://cdn.discordapp.com/app-assets/1571528434805510255/1571542621472423986.png";') -or !$status.Contains('var assets = activity.Assets') -or !$status.Contains('activity.Assets = assets;')){throw 'Missing MTOU CDN artwork or native assets discarded'}
if($status -match 'assets\.SmallImage\s*=|activity\.Party\s*=|activity\.Secrets\s*='){throw 'Native Discord party or badge overridden'}
if($status -notmatch 'activity.Details = ModVersion' -or $status -notmatch 'activity.State = GetState'){throw 'MTOU presence text removed'}
Write-Output 'PASS: native Discord Start/identity/lifecycle preserved, MTOU artwork uses the public CDN; MTOU presence text retained. Overlay visibility requires actual Discord/game testing.'
