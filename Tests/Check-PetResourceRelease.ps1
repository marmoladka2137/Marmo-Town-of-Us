param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$raw=Get-Content (Join-Path $Root 'Modules/Cosmetics/MiniMarmoladaPet.cs') -Raw
$start=$raw.IndexOf('public override void Release(');$open=$raw.IndexOf('{',$start);$depth=1;$end=$open+1
while($depth -gt 0){if($raw[$end] -eq '{'){$depth++};if($raw[$end] -eq '}'){$depth--};$end++}
$method=$raw.Substring($start,$end-$start).Replace('public override void Release','public void Release')
$code=@'
using System;
using System.Collections.Generic;
using Object=NativeObject;
namespace Il2CppSystem {public class Object {public object Value;public T TryCast<T>() where T:class=>Value as T;}}
public class NativeObject {public bool Alive=true;public static implicit operator bool(NativeObject o)=>o!=null&&o.Alive;public static int Destroyed;public static void Destroy(NativeObject o){Destroyed++;o.Alive=false;}}
public class PetBehaviour:NativeObject {}
public class PreviewViewData:NativeObject {}
public class GameObject:NativeObject {public IntPtr Pointer;public PetBehaviour Pet;public int Calls;public T GetComponent<T>() where T:class {Calls++;if(!Alive)throw new NullReferenceException("destroyed native object");return Pet as T;}}
public class IResourceLocation {}
public class Lease {public bool Valid=true;public bool IsValid()=>Valid;}
public static class Addressables {public static int Releases;public static void Release(Lease lease){Releases++;lease.Valid=false;}}
public class ReleaseProduction {
 public static Dictionary<IntPtr,Lease> templateLeases=new();
 public static int PetsDestroyed;public static bool FailDestroy;
 static void DestroyAsset(PetBehaviour pet){PetsDestroyed++;if(FailDestroy)throw new InvalidOperationException("dispose failure");pet.Alive=false;}
'@
$code+=$method+'} '
$code+=@'
public static class ReleaseChecks {
 static int checks;static void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
 public static int Run(){
  var provider=new ReleaseProduction();var stale=new GameObject{Pointer=(IntPtr)1,Alive=false};
  ReleaseProduction.templateLeases[stale.Pointer]=new Lease();provider.Release(null,new Il2CppSystem.Object{Value=stale});
  Check(stale.Calls==0,"Destroyed Unity prefab is never dereferenced");
  Check(Addressables.Releases==1&&ReleaseProduction.templateLeases.Count==0,"Destroyed prefab still releases its template lease");
  provider.Release(null,new Il2CppSystem.Object{Value=stale});Check(Addressables.Releases==1,"Duplicate callback never releases a lease twice");
  var live=new GameObject{Pointer=(IntPtr)2,Pet=new PetBehaviour()};ReleaseProduction.templateLeases[live.Pointer]=new Lease();
  provider.Release(null,new Il2CppSystem.Object{Value=live});Check(ReleaseProduction.PetsDestroyed==1&&!live.Pet.Alive,"Live pet is disposed normally");
  Check(Addressables.Releases==2,"Live pet releases native template");
  var noPet=new GameObject{Pointer=(IntPtr)3};provider.Release(null,new Il2CppSystem.Object{Value=noPet});Check(!noPet.Alive,"Unexpected live prefab is still destroyed");
  var preview=new PreviewViewData();provider.Release(null,new Il2CppSystem.Object{Value=preview});Check(!preview.Alive,"Live preview is disposed");
  var count=NativeObject.Destroyed;provider.Release(null,new Il2CppSystem.Object{Value=preview});Check(NativeObject.Destroyed==count,"Already-destroyed preview is skipped");
  var failing=new GameObject{Pointer=(IntPtr)4,Pet=new PetBehaviour()};ReleaseProduction.templateLeases[failing.Pointer]=new Lease();ReleaseProduction.FailDestroy=true;
  bool thrown=false;try{provider.Release(null,new Il2CppSystem.Object{Value=failing});}catch(InvalidOperationException){thrown=true;}
  Check(thrown,"Unexpected disposal exceptions remain visible");Check(Addressables.Releases==3&&ReleaseProduction.templateLeases.Count==0,"Template lease released even if disposal fails");
  provider.Release(null,null);Check(true,"Missing asset is safe");return checks;
 }
}
'@
Add-Type -TypeDefinition $code -WarningAction SilentlyContinue
"PASS: $([ReleaseChecks]::Run()) production resource-release assertions"
