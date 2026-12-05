param([Parameter(Mandatory=$true)][string]$Assembly,[Parameter(Mandatory=$true)][string]$Cecil)
$ErrorActionPreference='Stop'
Add-Type -Path (Resolve-Path $Cecil)
$aliases=@(Get-Content (Join-Path $PSScriptRoot 'Fixtures/shared-boolean-stubs-2026.9.29.json') -Raw | ConvertFrom-Json)
$a=[Mono.Cecil.AssemblyDefinition]::ReadAssembly((Resolve-Path $Assembly))
$checked=0;$bad=@()
try {
 foreach($t in $a.MainModule.GetTypes()){
  $providers=@($t)+@($t.Methods)
  foreach($p in $providers){foreach($attr in $p.CustomAttributes){
   if($attr.AttributeType.Name -ne 'HarmonyPatch'){continue}
   $args=@($attr.ConstructorArguments)
   if($args.Count -lt 2 -or $args[0].Type.FullName -ne 'System.Type' -or $args[1].Type.FullName -ne 'System.String'){continue}
   $typeName=$args[0].Value.Name;$method=$args[1].Value
   if($args.Count -ge 3 -and $args[2].Type.Name -eq 'MethodType'){
    if([int]$args[2].Value -eq 1){$method='get_'+$method}
    if([int]$args[2].Value -eq 2){$method='set_'+$method}
   }
   $checked++
   $symbol=$typeName+'$$'+$method
   if($aliases -contains $symbol){$bad+="$symbol ($($p.FullName))"}
  }}
 }
 if($bad.Count){throw "Unsafe shared native boolean target(s): $($bad -join ', ')"}
 "PASS: $checked explicit compiled Harmony targets checked against $($aliases.Count) shared native boolean aliases"
}finally{$a.Dispose()}
