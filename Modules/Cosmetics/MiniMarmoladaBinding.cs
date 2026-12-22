using HarmonyLib;
namespace TouMarmo.Modules.Cosmetics;

[HarmonyPatch(typeof(CosmeticsLayer),nameof(CosmeticsLayer.InstantiatePetCopy))]
public static class MiniMarmoladaBinding
{
 [HarmonyPostfix]
 public static void Postfix(CosmeticsLayer __instance)
 {
  var pet=__instance.currentPet;
  if(__instance.uiPet||!pet||!pet.data||pet.data.ProductId!=MiniMarmoladaPet.ProductId)return;
  // A custom asynchronous load can finish after SetPetSource ran on an empty
  // cosmetics layer. Bind the finished world instance through the native path.
  var owner=__instance.GetComponentInParent<PlayerControl>();
  if(!owner)return;
  // PrepareForUI on a cached native template must not leave the world clone
  // in view-only mode: that path intentionally displays a static preview.
  pet.ToggleViewOnly(false);
  if(pet.targetPlayer==owner)return;
  __instance.SetPetSource(owner);
  if(MiniMarmoladaPet.Diagnostics)Warning("Mini Marmolada world pet bound to player "+owner.PlayerId);
 }
}
