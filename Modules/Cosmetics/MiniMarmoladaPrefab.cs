using UnityEngine;
namespace TouMarmo.Modules.Cosmetics;
public static class MiniMarmoladaPrefab
{
 private static GameObject? storage;
 public static PetBehaviour Create(PetBehaviour template)
 {
  if(!storage)
  {
   storage=new GameObject("MTOU pet asset storage");
   storage.SetActive(false);
   UnityEngine.Object.DontDestroyOnLoad(storage);
  }
  // The asset itself is activeSelf=true but is parked under an inactive parent.
  // A native InstantiatePetCopy outside that parent is active immediately, even
  // when the game assigns targetPlayer directly and never calls SetTargetPlayer.
  var pet=UnityEngine.Object.Instantiate(template,storage!.transform,false);
  pet.gameObject.SetActive(true);
  pet.name="Mini Marmolada";
  return pet;
 }
}

