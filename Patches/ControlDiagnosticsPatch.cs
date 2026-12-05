using HarmonyLib;
namespace TouMarmo.Patches;
[HarmonyPatch]
public static class ControlDiagnosticsPatch
{
    public static IEnumerable<System.Reflection.MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(TouMarmo.Modules.Necromancer.NecromancerRuntime),"Tick");
        yield return AccessTools.Method(typeof(TouMarmo.Modules.Manipulator.ManipulatorRuntime),"Tick");
        yield return AccessTools.Method(typeof(TouMarmo.Modules.Furas.FurasRuntime),"Tick");
    }
    [HarmonyFinalizer]
    public static Exception? Finalizer(Exception? __exception, System.Reflection.MethodBase __originalMethod)
    {
        if(__exception != null) TouMarmo.Modules.StabilityDiagnostics.Exception(__exception,__originalMethod.DeclaringType!.Name);
        return __exception;
    }
}
