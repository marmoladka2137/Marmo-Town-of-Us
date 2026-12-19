param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
[xml]$locale=Get-Content (Join-Path $Root 'Resources/Locale/en_US.xml') -Raw
$items=$locale.SelectNodes('//string') | Where-Object { $_.name -match '^(TouMarmo|ComposterAddon)\.Role\.[^.]+\.WikiDescription$' }
if($items.Count -lt 16){throw 'Missing role preview descriptions'}
foreach($item in $items){
 if([string]::IsNullOrWhiteSpace($item.InnerText) -or $item.InnerText.Length -gt 220){throw ('Preview not concise: '+$item.name)}
 if($item.InnerText -match '^Neutral Killing\.') {throw 'Alignment repeated as description prose'}
}
$raw=Get-Content (Join-Path $Root 'Patches/AbilityVisualSizes.cs') -Raw
$match=[regex]::Match($raw,'CooldownTextScale\s*=\s*([^;]+);')
$constant=$match.Groups[1].Value.Replace('f','')
$actual=[double](Invoke-Expression $constant)
if([Math]::Abs($actual-(1.30*.92*1.10)) -gt .000001){throw 'Cooldown increase is not 10% of existing baseline'}
"PASS $($items.Count) compact English role descriptions and exact cooldown multiplier. Source check only; no UI render."
