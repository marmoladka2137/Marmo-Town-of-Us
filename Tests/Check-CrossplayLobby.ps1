# Compile the production RPC filter and intro resolver against minimal game doubles.
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot '..'
$rpc = Get-Content "$root/IntegratedTownOfUs/Networking/SendModInfoRpc.cs" -Raw
$intro = Get-Content "$root/Modules/Executioner/ExecutionerChoice.cs" -Raw
$filter = [regex]::Match($rpc,'(?ms)internal static HashSet<string> MissingRequiredMods\(.*?^    }').Value
$resolver = [regex]::Match($intro,'(?s)public static System.Reflection.MethodBase TargetMethod\(\).*?;').Value
$code = @"
using System;
using System.Collections.Generic;
using System.Reflection;
namespace TouMarmo.Modules { public static class BuildCompatibility {public const byte ManifestKey=250;} }
public class IntroCutscene { public void OnDestroy(){} public void CoBegin(){} }
public static class AccessTools {
    public static bool Mobile;
    public static MethodInfo Method(Type t,string name) =>
        Mobile && name=="OnDestroy" ? null : t.GetMethod(name);
}
public static class LobbyTest {
    $filter
    $resolver
    public static void Run() {
        var required=new[]{"AleLuduMod","Submerged"};
        var list=new Dictionary<byte,string>{{0,"Submerged"},{250,"Submerged"},{1,"aleludumod: 1.2.3"},{2,"AleLuduMod: 1.2.3"},{3,"SubmergedHelper: 1"}};
        if(!MissingRequiredMods(required,list).SetEquals(new[]{"Submerged"})) throw new Exception("Duplicate or substring matched");
        list.Add(4,"Submerged: 2");
        if(MissingRequiredMods(required,list).Count!=0) throw new Exception("Valid player rejected");
        if(MissingRequiredMods(Array.Empty<string>(),list).Count!=0) throw new Exception("Optional plugin required");
        if(TargetMethod().Name!="OnDestroy") throw new Exception("PC reset");
        AccessTools.Mobile=true;
        if(TargetMethod().Name!="CoBegin") throw new Exception("Fallback reset");
    }
}
"@
Add-Type -TypeDefinition $code
[LobbyTest]::Run()
'PASS: required plugin matching and Executioner intro targets (API doubles)'
