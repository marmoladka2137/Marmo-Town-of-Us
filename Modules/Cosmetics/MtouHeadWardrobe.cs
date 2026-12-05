using CorsacCosmetics.Components;
using CorsacCosmetics.Patches;
using HarmonyLib;
using UnityEngine;
namespace TouMarmo.Modules.Cosmetics;
[HarmonyPatch]
public static class MtouHeadWardrobe
{
 private static InventoryTabPaginationBehaviour? hats;
 private static int mtouPage;
 [HarmonyPatch(typeof(InventoryTabPaginationBehaviour),nameof(InventoryTabPaginationBehaviour.Setup)),HarmonyPrefix]
 public static void Setup(InventoryTabPaginationBehaviour __instance,InventoryTab inventoryTab,ref int maxTab,ref Func<string> getTextFunction)
 {
  if(inventoryTab is not HatsTab)return;
  hats=__instance;mtouPage=++maxTab;
  var original=getTextFunction;var total=maxTab+1;
  getTextFunction=()=>
  {
   if(!__instance)return string.Empty;
   if(__instance.CurrentTab==mtouPage)return $"MTOU Hats ({__instance.CurrentTab+1} / {total})";
   var label=original();var bracket=label.LastIndexOf('(');
   return bracket>=0?label[..bracket]+$"({__instance.CurrentTab+1} / {total})":label;
  };
 }
 [HarmonyPatch(typeof(HatsTabPatches),"ShowOnPage"),HarmonyPrefix]
 public static bool Filter(string id,ref bool __result)
 {
  if(!hats)return true;
  if(HeadHatCollection.Contains(id)){__result=hats!.CurrentTab==mtouPage;return false;}
  if(hats!.CurrentTab==mtouPage){__result=false;return false;}
  return true;
 }
 [HarmonyPatch(typeof(HatsTab),nameof(HatsTab.OnEnable)),HarmonyPrefix]
 public static void RemoveOldLabel(HatsTab __instance)
 {var old=__instance.transform.Find("MTOU Heads Category");if(old)UnityEngine.Object.Destroy(old.gameObject);}
}
