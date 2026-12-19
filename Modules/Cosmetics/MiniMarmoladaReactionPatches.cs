using HarmonyLib;
using UnityEngine;
namespace TouMarmo.Modules.Cosmetics;

[HarmonyPatch(typeof(PetBehaviour),nameof(PetBehaviour.SetScared))]
public static class MiniMarmoladaScaredPatch
{
    [HarmonyPostfix] public static void Postfix(PetBehaviour __instance)=>
        __instance.GetComponent<MiniMarmoladaView>()?.Scared();
}
[HarmonyPatch(typeof(PetBehaviour),nameof(PetBehaviour.SetGettingPet))]
public static class MiniMarmoladaPettingPatch
{
    [HarmonyPrefix] public static void Prefix(PetBehaviour __instance,bool petting)=>
        __instance.GetComponent<MiniMarmoladaView>()?.SetPetting(petting);
}

[HarmonyPatch(typeof(PetBehaviour),nameof(PetBehaviour.PettingHandPosition),MethodType.Getter)]
public static class MiniMarmoladaPettingHeadPatch
{
    [HarmonyPostfix] public static void Postfix(PetBehaviour __instance,ref Vector3 __result)
    {
        var view=__instance.GetComponent<MiniMarmoladaView>();
        if(view!=null&&view.TryHeadContact(out var head))__result=head;
    }
}
