using CorsacCosmetics.Components;
using CorsacCosmetics.Patches;
using HarmonyLib;
namespace TouMarmo.Modules.Cosmetics;
[HarmonyPatch]
public static class MtouPetWardrobe
{
 private static InventoryTabPaginationBehaviour? pets;
 private static int mtouPage;
 [HarmonyPatch(typeof(InventoryTabPaginationBehaviour),nameof(InventoryTabPaginationBehaviour.Setup)),HarmonyPrefix]
 public static void Setup(InventoryTabPaginationBehaviour __instance,InventoryTab inventoryTab,ref int maxTab,ref Func<string> getTextFunction)
 {
  if(inventoryTab is not PetsTab)return;
  pets=__instance;mtouPage=++maxTab;
  var original=getTextFunction;var total=maxTab+1;
  getTextFunction=()=>
  {
   if(!__instance)return string.Empty;
   if(__instance.CurrentTab==mtouPage)return $"MTOU Pets ({__instance.CurrentTab+1} / {total})";
   var label=original();var bracket=label.LastIndexOf('(');
   return bracket>=0?label[..bracket]+$"({__instance.CurrentTab+1} / {total})":label;
  };
 }
 [HarmonyPatch(typeof(PetsTabPatches),"ShowOnPage"),HarmonyPrefix]
 public static bool Filter(string id,ref bool __result)
 {
  if(!pets)return true;
  if(id==MiniMarmoladaPet.ProductId){__result=pets!.CurrentTab==mtouPage;return false;}
  if(pets!.CurrentTab==mtouPage){__result=false;return false;}
  return true;
 }
}
