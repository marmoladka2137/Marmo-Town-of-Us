using Il2CppInterop.Runtime;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
namespace TouMarmo.Modules.Cosmetics;
public static class MiniMarmoladaResourceMap
{
 public static ResourceLocationMap Create()
 {
  // Native Addressables handles both typed loads and untyped (null-Type) probes.
  // No managed Locate callback, mutable per-wrapper cache or interface-list cast.
  var map=new ResourceLocationMap("MTOU.MiniMarmolada",4);
  // Native cosmetic loading also probes without a type. One key must identify
  // exactly one asset; a preview and prefab sharing a key can return the preview
  // to AddressableAsset<PetBehaviour> and silently produce no pet.
  // Native AddressableAsset<PetBehaviour> loads a GameObject, then its component.
  Add(map,MiniMarmoladaPet.AssetId,Il2CppType.Of<UnityEngine.GameObject>());
  Add(map,MiniMarmoladaPet.PreviewAssetId,Il2CppType.Of<PreviewViewData>());
  Add(map,MiniMarmoladaPet.OgAssetId,Il2CppType.Of<UnityEngine.GameObject>());
  Add(map,MiniMarmoladaPet.OgPreviewAssetId,Il2CppType.Of<PreviewViewData>());
  return map;
 }
 private static void Add(ResourceLocationMap map,string key,Il2CppSystem.Type type)
 {
  var location=new ResourceLocationBase(key,key,typeof(MiniMarmoladaProvider).FullName,type);
  map.Add(key,new IResourceLocation(location.Pointer));
 }
}
