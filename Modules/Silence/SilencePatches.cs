using HarmonyLib;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using Reactor.Utilities.Extensions;

namespace TouMarmo.Modules.Silence;

[HarmonyPatch]
public static class SilenceCustomKillPatch
{
    [HarmonyTargetMethod]
    public static System.Reflection.MethodBase TargetMethod()
    {
        var factory = AccessTools.Method(typeof(CustomMurderRpc), nameof(CustomMurderRpc.CoPerformCustomKill));
        return AccessTools.EnumeratorMoveNext(factory);
    }

    // The iterator factory can be inlined by Mira's caller. Intercept the
    // first MoveNext, before Unity can play the blur or change the position.
    [HarmonyPrefix]
    public static void Prefix(PlayerControl ___source, PlayerControl ___target, ref bool ___teleportMurderer)
    {
        if (___teleportMurderer && ___source && ___target &&
            SilenceRules.SuppressLunge(___source.HasModifier<SilenceModifier>(), ___source == ___target))
            ___teleportMurderer = false;
    }
}

[HarmonyPatch(typeof(KillAnimation), nameof(KillAnimation.CoPerformKill))]
public static class SilenceVanillaKillPatch
{
    [HarmonyPrefix]
    public static bool Prefix(KillAnimation __instance, PlayerControl source, PlayerControl target,
        ref Il2CppSystem.Collections.IEnumerator __result)
    {
        if (!source || !target || !SilenceRules.SuppressLunge(source.HasModifier<SilenceModifier>(), source == target)) return true;
        // Keep the existing death, body creation, animation setup and murder
        // events; only disable the attacker's movement in Mira's native path.
        __result = CustomMurderRpc.CoPerformCustomKill(__instance, source, target, null, false, false, true, false).WrapToIl2Cpp();
        return false;
    }
}
