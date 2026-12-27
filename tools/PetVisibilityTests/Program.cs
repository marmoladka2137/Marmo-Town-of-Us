using System.Reflection;
using TouMarmo.Modules.Cosmetics;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using Il2CppInterop.Runtime;
class Program {
 static int n;static void Check(bool b,string name){n++;if(!b)throw new Exception(name);}
 static PetBehaviour Template(){
  var go=new GameObject("native pet");go.transform.localScale=new(.35f,.35f,.35f);var pet=go.AddComponent<PetBehaviour>();pet.data=new(){ProductId="native.crewmate"};
  pet.animator=go.AddComponent<SpriteAnim>();var body=new GameObject("NativeBody");body.transform.SetParent(go.transform,false);body.transform.localPosition=new(0,0,-.37f);
  var renderer=body.AddComponent<SpriteRenderer>();renderer.sharedMaterial=new(Shader.Find("NativePet"));renderer.sortingLayerID=9;renderer.sortingOrder=17;renderer.maskInteraction=2;
  pet.renderers=new[]{renderer};return pet;
 }
 static (PetBehaviour pet,Completion complete,UnityEngine.ResourceManagement.AsyncOperations.LoadState<GameObject> load) Load(MiniMarmoladaProvider provider,IResourceLocation loc){
  var complete=new Completion();provider.Provide(new(loc,null,complete));
  Check(complete.Calls==1&&complete.Success&&complete.Asset is GameObject,"Untyped provide uses location's PetBehaviour type");
  return(((GameObject)complete.Asset!).GetComponent<PetBehaviour>()!,complete,Addressables.LastLoad!);
 }
 static void Main(){
  MiniMarmoladaPet.Register();MiniMarmoladaPet.Register();Check(Addressables.Locators.Count==1&&Addressables.ResourceManager.ResourceProviders.Count==1,"Registration idempotent; retained native map/provider");
  Check(Il2CppInterop.Runtime.Injection.ClassInjector.Registered.All(t=>t.Name!="MiniMarmoladaLocator"),"Failing managed locator trampoline is no longer registered");
  var map=MiniMarmoladaResourceMap.Create();
  Check(!map.Locate(null,null,out _),"Null key ignored by native-map API double");
  Check(!map.Locate("different.asset",null,out _),"Unrelated keys do not enter MTOU provider");
  for(int i=0;i<100;i++){
   Check(map.Locate(MiniMarmoladaPet.AssetId,null,out var all)&&all!.Count==1&&all[0].ResourceType.FullName==Il2CppType.Of<GameObject>().FullName,"Untyped prefab probe is unambiguous");
   Check(map.Locate(MiniMarmoladaPet.AssetId,Il2CppType.Of<GameObject>(),out var pets)&&pets!.Count==1,"Pet typed lookup separate from preview");
   Check(map.Locate(MiniMarmoladaPet.PreviewAssetId,Il2CppType.Of<PreviewViewData>(),out var previews)&&previews!.Count==1,"Preview typed lookup separate from prefab");
  }
  Check(!map.Locate(MiniMarmoladaPet.AssetId,Il2CppType.Of<Material>(),out _),"Unsupported type not resolved");
  map.Locate(MiniMarmoladaPet.AssetId,Il2CppType.Of<GameObject>(),out var locations);var loc=locations!.Single();
  Check(loc.ProviderId==typeof(MiniMarmoladaProvider).FullName&&loc.PrimaryKey==MiniMarmoladaPet.AssetId,"Native map points at existing provider/stable asset ID");
  Check(map.Locate(MiniMarmoladaPet.PreviewAssetId,null,out var untypedPreview)&&untypedPreview!.Count==1&&untypedPreview[0].PrimaryKey!=loc.PrimaryKey,"Preview and prefab use different native cache identities");
  Check(!map.Locate(MiniMarmoladaPet.AssetId,Il2CppType.Of<PreviewViewData>(),out _),"Prefab key can never resolve to a preview even after preview loads");
  try{Addressables.LoadAssetAsync<PetBehaviour>("native.prefab");throw new Exception("Wrong-type regression not detected");}catch(InvalidOperationException){Check(true,"Regression fixture rejects component requests against a GameObject catalog entry");}
  var native=Template();Addressables.NextTemplate=native;MiniMarmoladaPet.Template=native.data!;native.data!.PetPrefabRef=new("native.prefab",Il2CppType.Of<GameObject>());MiniMarmoladaPet.Data=new(){ProductId=MiniMarmoladaPet.ProductId};
  var manager=new ReferenceDataManager();manager.Refdata.pets.Add(native.data!);MiniMarmoladaPet.Install(manager);
  Check(!Equals(MiniMarmoladaPet.Data!.PetPrefabRef.RuntimeKey,MiniMarmoladaPet.Data.PreviewData.RuntimeKey),"Installed PetData cannot share prefab and preview runtime keys");
  Check(MiniMarmoladaPet.OgData!=null && MiniMarmoladaPet.OgData.ProductId==MiniMarmoladaPet.OgProductId,"OG gets independent PetData");
  MiniMarmoladaPet.Install(manager);
  Check(manager.Refdata.pets.Count==3,"Repeated installation keeps both pets once");
  Check(map.Locate(MiniMarmoladaPet.OgAssetId,Il2CppType.Of<GameObject>(),out var ogLocations)&&ogLocations!.Count==1,"OG has independent prefab address");
  Check(map.Locate(MiniMarmoladaPet.OgPreviewAssetId,Il2CppType.Of<PreviewViewData>(),out var ogPreviews)&&ogPreviews!.Count==1,"OG has independent preview address");
  var ogLoc=ogLocations!.Single();
  Check(ogLoc.PrimaryKey!=loc.PrimaryKey,"Mini and OG cannot collide in the prefab cache");
  var ogProvider=new MiniMarmoladaProvider();
  var ogPreviewResult=new Completion();ogProvider.Provide(new(ogPreviews!.Single(),null,ogPreviewResult));
  Check(ogPreviewResult.Success&&ogPreviewResult.Asset is PreviewViewData {PreviewSprite:not null},"OG preview loads its own image");
  var ogLoaded=Load(ogProvider,ogLoc);
  Check(ogLoaded.pet.data==MiniMarmoladaPet.OgData&&ogLoaded.pet.renderers[0].sprite!.name.Contains("OG Marmolada"),"OG prefab loads its own art and data");
  var ogScene=new GameObject("OG test scene");var ogClone=UnityEngine.Object.Instantiate(ogLoaded.pet,ogScene.transform,false);
  var ogSource=NativeFixture.Player();AmongUsClient.Instance=new(){PlayerPrefab=ogSource};
  var ogOwner=NativeFixture.Player();ogClone.targetPlayer=ogOwner;
  var ogView=ogClone.GetComponent<MiniMarmoladaView>()!;
  var ogFrame=typeof(MiniMarmoladaView).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic)!;
  ogFrame.Invoke(ogView,null);
  var ogRig=ogClone.transform.Find("Mini Marmolada reaction rig/Mini Marmolada native player model");
  Check(ogRig!=null&&ogClone.renderers[0].sprite==null,"OG uses the same native animated model as Mini");
  var ogCosmetics=ogRig!.gameObject.GetComponentsInChildren<CosmeticsLayer>(true).Single();
  Check(ogCosmetics.skin.data.ProdId==MiniMarmoladaNativeModel.OgSkinId&&ogCosmetics.ColorId==10,"OG uses original Police outfit and cyan body");
  var head=ogRig.gameObject.GetComponentsInChildren<SpriteRenderer>(true).Single(r=>r.gameObject.name=="OG Marmolada native head");
  Check(head.transform.IsChildOf(ogCosmetics.hat.transform),"OG head follows the genuine animated hat attachment");
  Check(head.sortingOrder==ogClone.renderers[0].sortingOrder&&head.sharedMaterial==ogCosmetics.hat.FrontLayer.sharedMaterial,"OG head uses native hat material and pet depth instead of drawing over scenery");
  var ogStanding=OgMarmoladaAssets.Standing;
  Check(Math.Abs(ogStanding.rect.height/ogStanding.pixelsPerUnit-MiniMarmoladaLayout.OgWorldHeight)<.001f&&MiniMarmoladaLayout.OgWorldHeight>MiniMarmoladaLayout.WorldHeight,"OG has larger world presentation with native outfit size");

  ogOwner.MyPhysics!.Animations.Animator.Play(ogOwner.MyPhysics.Animations.group.RunAnim);
  ogOwner.MyPhysics.Animations.Animator.Phase=.42f;
  ogOwner.transform.position=new(.25f,0,0);Time.time+=.1f;ogFrame.Invoke(ogView,null);
  var nativeAnimator=ogRig.Find("cloned native body")!.GetComponent<PowerTools.SpriteAnim>()!;
  Check(nativeAnimator.GetCurrentAnimation()==ogOwner.MyPhysics.Animations.group.RunAnim&&ogCosmetics.skin.animator.GetCurrentAnimation()==ogCosmetics.skin.Run,"OG body and exact Police skin use native running animations");
  Check(Math.Abs(ogOwner.MyPhysics.Animations.group.RunAnim.LastTime-.42f)<.001f&&Math.Abs(ogCosmetics.skin.Run.LastTime-.42f)<.001f,"OG follows the owner's actual animation phase");
  // A different visible full-body outfit may animate while the underlying
  // native body is idle. Use that outfit's actual phase as well.
  ogOwner.MyPhysics.Animations.Animator.Play(ogOwner.MyPhysics.Animations.group.IdleAnim);
  ogOwner.cosmetics!.skin.data.ProdId=MiniMarmoladaNativeModel.SkinId;
  ogOwner.cosmetics.skin.animator.Play(ogOwner.cosmetics.skin.Run);
  ogOwner.cosmetics.skin.animator.Phase=.73f;
  Time.time+=.1f;ogFrame.Invoke(ogView,null);
  Check(Math.Abs(ogOwner.MyPhysics.Animations.group.RunAnim.LastTime-.73f)<.001f&&Math.Abs(ogCosmetics.skin.Run.LastTime-.73f)<.001f,"OG uses actual steps even when owner wears different full-body outfit");
  var leftClip=new AnimationClip(){name="owner left run"};
  ogOwner.cosmetics.skin.skin.RunLeftAnim=leftClip;
  ogOwner.cosmetics.skin.animator.Play(leftClip);ogOwner.cosmetics.skin.animator.Phase=.31f;
  Time.time+=.1f;ogFrame.Invoke(ogView,null);
  Check(Math.Abs(ogCosmetics.skin.Run.LastTime-.31f)<.001f,"OG copies the native left-running animation phase");
  ogOwner.cosmetics.skin.animator.Play(ogOwner.cosmetics.skin.Idle);
  // Reproduce a clip temporarily clearing/disabling its renderer without
  // changing actual game visibility. All three required OG parts recover.
  ogOwner.MyPhysics.Animations.Animator.Play(ogOwner.MyPhysics.Animations.group.RunAnim);
  ogOwner.MyPhysics.Animations.group.RunAnim.OnSample=target=>
  {
   var r=target.GetComponent<SpriteRenderer>()!;r.enabled=false;r.sprite=null;
  };
  ogCosmetics.skin.Run.OnSample=target=>
  {
   var r=target.GetComponent<SpriteRenderer>()!;r.enabled=false;r.sprite=null;target.SetActive(false);
  };
  head.transform.parent!.gameObject.SetActive(false);
  Time.time+=.1f;ogFrame.Invoke(ogView,null);
  var ogBody=ogRig.Find("cloned native body")!.GetComponent<SpriteRenderer>()!;
  Check(ogBody.enabled&&ogBody.sprite!=null&&ogCosmetics.skin.layer.enabled&&ogCosmetics.skin.layer.sprite!=null&&
    ogCosmetics.skin.layer.gameObject.activeInHierarchy&&head.gameObject.activeInHierarchy&&head.enabled,
    "Temporary native animation renderer or sprite changes cannot blank OG on clear ground");
  Check(!ogCosmetics.hat.FrontLayer.enabled&&!ogCosmetics.visor.Image.enabled,"Restored native head anchor does not expose hidden original hair or visor");
  ogOwner.MyPhysics.Animations.group.RunAnim.OnSample=null;ogCosmetics.skin.Run.OnSample=null;
  ogOwner.MyPhysics.Animations.Animator.Play(ogOwner.MyPhysics.Animations.group.IdleAnim);
  var cornerObserver=new GameObject("corner observer").AddComponent<PlayerControl>();PlayerControl.LocalPlayer=cornerObserver;
  // Elevated artwork must not be interpreted as a second position on the map.
  int cornerRays=0;PhysicsHelpers.BlockAt=_=>++cornerRays>=2;
  ogOwner.transform.position=new(.43f,0,0);Time.time+=.1f;ogFrame.Invoke(ogView,null);
  Check(cornerRays==1&&head.enabled&&!head.forceRenderingOff&&ogCosmetics.skin.layer.enabled,
    "OG stays visible while walking when its ground anchor is clear");
  Check(PhysicsHelpers.End.x==ogClone.transform.position.x&&PhysicsHelpers.End.y==ogClone.transform.position.y,
    "OG uses the same ground-only visibility test as Mini");
  PhysicsHelpers.BlockAt=null;PhysicsHelpers.Blocked=true;ogFrame.Invoke(ogView,null);
  Check(!head.enabled&&head.forceRenderingOff&&ogClone.renderers[0].forceRenderingOff,"Blocked ground anchor hides whole OG");
  Check(!ogCosmetics.skin.layer.enabled&&ogCosmetics.skin.layer.forceRenderingOff,"Blocked ground hides Police outfit as well");
  PhysicsHelpers.Blocked=false;ogFrame.Invoke(ogView,null);
  Check(head.enabled&&!head.forceRenderingOff&&!ogClone.renderers[0].forceRenderingOff,"All OG parts recover when corner is clear");
  PhysicsHelpers.ShortProp=true;ogFrame.Invoke(ogView,null);
  Check(head.enabled&&!head.forceRenderingOff,"A short prop does not hide the entire nearby OG pet");
  PhysicsHelpers.ShortProp=false;
  // Exercise a moving pet through repeated clear/blocked intervals.
  var ogShadow=new GameObject("OG shadow").AddComponent<SpriteRenderer>();ogShadow.sprite=ogStanding;
  ogShadow.transform.SetParent(ogClone.transform,false);ogClone.shadows=new[]{ogShadow};
  ogOwner.MyPhysics.Animations.Animator.Play(ogOwner.MyPhysics.Animations.group.RunAnim);
  for(int step=0;step<96;step++)
  {
   bool blocked=step%24>=12;
   PhysicsHelpers.Blocked=blocked;
   // Native pet visibility callbacks can overwrite the sentinel/shadow flag.
   if(blocked){ogClone.renderers[0].forceRenderingOff=false;ogShadow.forceRenderingOff=false;}
   ogOwner.transform.position=new(.43f+step*.03f,0,0);
   ogClone.transform.position=new(.15f+step*.03f,0,0);
   ogOwner.MyPhysics.Animations.Animator.Phase=(step%16)/16f;
   Time.time+=.025f;ogFrame.Invoke(ogView,null);
   Check(head.enabled==!blocked&&head.forceRenderingOff==blocked&&ogBody.forceRenderingOff==blocked&&
    ogCosmetics.skin.layer.forceRenderingOff==blocked&&ogClone.renderers[0].forceRenderingOff==blocked&&ogShadow.forceRenderingOff==blocked,
    "OG visible and occluded as expected throughout moving frame "+step);
  }
  PhysicsHelpers.Blocked=false;ogOwner.MyPhysics.Animations.Animator.Play(ogOwner.MyPhysics.Animations.group.IdleAnim);
  Time.time+=.2f;ogFrame.Invoke(ogView,null);
  Check(head.enabled&&!head.forceRenderingOff&&!ogShadow.forceRenderingOff,"Walking back into clear ground restores all parts");
  ogClone.visible=false;ogFrame.Invoke(ogView,null);
  Check(!head.enabled&&head.forceRenderingOff&&ogShadow.forceRenderingOff,"Native pet visibility remains authoritative even on clear ground");
  ogClone.visible=true;ogFrame.Invoke(ogView,null);
  Check(head.enabled&&!head.forceRenderingOff&&!ogShadow.forceRenderingOff,"Native visibility restoration shows complete OG");
  PlayerControl.LocalPlayer=null;
  var gloveObject=new GameObject("native OG owner hand");var ownerHand=gloveObject.AddComponent<PlayerPettingHand>();
  ownerHand.HandSprite=gloveObject.AddComponent<SpriteRenderer>();ownerHand.HandSprite.sprite=ogStanding;ownerHand.HandSprite.color=Color.white;
  ogOwner.cosmetics.PettingHand=ownerHand;
  ogView.SetPetting(true);ogClone.beingPet=true;Time.time+=.1f;ogFrame.Invoke(ogView,null);Time.time+=.8f;ogFrame.Invoke(ogView,null);
  var boots=ogRig.gameObject.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.gameObject.name.StartsWith("Mini Marmolada seated boot")).ToArray();
  Check(boots.Length==2&&boots.All(r=>r.enabled)&&ogView.TryHeadContact(out _),"OG uses the same seated pose and real forehead anchor during petting");
  Check(boots.All(r=>r.sprite==MiniMarmoladaPet.SeatedLeg()),"OG seated boots share the established rounded Mini shoe silhouette");
  Check(boots.All(r=>r.transform.localScale.x*Math.Abs(ogRig.lossyScale.y)/MiniMarmoladaLayout.OgWorldHeight<.25f),
    "OG seated shoes are shorter than the previous oversized trouser cuff");
  Check(boots.All(r=>r.color.r<.5f&&r.color.b>r.color.r&&r.sortingOrder==ogClone.renderers[0].sortingOrder),
    "OG shoes have navy tint and native depth");
  var ogGlove=ogClone.renderers[0].transform.Find("Mini Marmolada petting glove")!.GetComponent<SpriteRenderer>()!;
  Check(ogGlove.enabled&&ownerHand.HandSprite.forceRenderingOff&&ogGlove.sortingOrder==ogClone.renderers[0].sortingOrder,"OG uses the same native animated glove without duplicate hand or overdraw");
  Check(ogView.TryHeadContact(out var ogContact)&&Math.Abs(ogGlove.bounds.min.y+ogGlove.bounds.size.y*.16f-ogContact.y)<.06f,"OG native glove stays at its forehead");
  ogOwner.transform.position=new(ogContact.x-.25f,0,0);Time.time+=.05f;ogFrame.Invoke(ogView,null);
  Check(ogClone.FlipX&&!head.flipX,"OG turns toward an owner on its left during contact");
  ogView.TryHeadContact(out ogContact);ogOwner.transform.position=new(ogContact.x+.25f,0,0);Time.time+=.05f;ogFrame.Invoke(ogView,null);
  Check(!ogClone.FlipX&&head.flipX,"OG turns toward an owner on its right during contact");
  Time.time+=.2f;ogFrame.Invoke(ogView,null);
  var observerOg=new GameObject("OG observer").AddComponent<PlayerControl>();PlayerControl.LocalPlayer=observerOg;
  PhysicsHelpers.Blocked=true;ogFrame.Invoke(ogView,null);
  Check(!head.enabled&&head.forceRenderingOff&&boots.All(r=>!r.enabled)&&!ogGlove.enabled&&ogShadow.forceRenderingOff,"OG entire seated pose, glove and shadow hidden behind wall while petting");
  PhysicsHelpers.Blocked=false;ogFrame.Invoke(ogView,null);
  Check(head.enabled&&boots.All(r=>r.enabled)&&ogGlove.enabled&&!ogShadow.forceRenderingOff,"Seated OG and hand return when clear");
  ogView.SetPetting(false);ogClone.beingPet=false;
  Time.time+=.08f;ogFrame.Invoke(ogView,null);
  Check(boots.Any(r=>r.enabled)&&!ogGlove.enabled&&!ownerHand.HandSprite.forceRenderingOff,"OG rises from sitting after release and restores native hand");
  Time.time+=.35f;ogFrame.Invoke(ogView,null);
  Check(boots.All(r=>!r.enabled)&&head.enabled,"OG completes standing transition");
  ogOwner.MyPhysics.Animations.Animator.Play(ogOwner.MyPhysics.Animations.group.RunAnim);
  ogOwner.transform.position+=new Vector3(.1f,0,0);Time.time+=.08f;ogFrame.Invoke(ogView,null);
  Check(nativeAnimator.GetCurrentAnimation()==ogOwner.MyPhysics.Animations.group.RunAnim&&head.enabled&&!head.forceRenderingOff&&boots.All(r=>!r.enabled),"OG can walk again immediately after petting");
  PhysicsHelpers.Blocked=true;ogOwner.Data.IsDead=true;ogView.Scared();Time.time+=1;ogFrame.Invoke(ogView,null);Time.time+=2;ogFrame.Invoke(ogView,null);
  ogClone.targetPlayer=null;PhysicsHelpers.Blocked=false;ogFrame.Invoke(ogView,null);
  Check(head.enabled&&boots.All(r=>r.enabled),"OG remains seated while mourning detached owner");
  var ogTear=ogRig.gameObject.GetComponentsInChildren<LineRenderer>(true).Single();
  Check(ogTear.enabled&&ogTear.sortingOrder==ogClone.renderers[0].sortingOrder,"OG mourning tear uses native depth");
  PhysicsHelpers.Blocked=true;ogFrame.Invoke(ogView,null);
  Check(!ogTear.enabled&&!head.enabled&&boots.All(r=>!r.enabled),"OG mourning pose including tear is concealed behind walls");
  PhysicsHelpers.Blocked=false;ogFrame.Invoke(ogView,null);
  Check(ogTear.enabled&&head.enabled&&boots.All(r=>r.enabled),"OG mourning pose and tear return after cover");
  Check(boots.All(r=>r.sprite!.pivot.y<.1f),"OG boots use the same anchored sole pivot as Mini");
  PlayerControl.LocalPlayer=null;PhysicsHelpers.Blocked=false;AmongUsClient.Instance=null;
  typeof(MiniMarmoladaView).GetMethod("OnDisable",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(ogView,null);
  ogProvider.Release(ogLoc,ogLoaded.pet.gameObject);
  Check(ogLoaded.load.Releases==1,"OG releases its own native dependency");
  var provider=new MiniMarmoladaProvider();var (prefab,completed,lease)=Load(provider,loc);
  Check(prefab.gameObject.activeSelf&&!prefab.gameObject.activeInHierarchy,"Prefab is active-self and parked under inactive storage");
  Check(prefab.transform.parent!=null&&!prefab.transform.parent.gameObject.activeSelf,"Asset cannot run gameplay while stored");
  Check(lease.Valid&&lease.Releases==0,"Native template dependencies retained after load completion");
  Check(native.gameObject.activeSelf&&native.renderers[0].enabled&&native.animator!.enabled,"Original native pet was not disabled or modified");
  Check(Math.Abs(prefab.renderers[0].transform.localScale.x*prefab.transform.localScale.x-1)<.001f,"Native 0.35 prefab scale cannot shrink custom world art a second time");
  Check(prefab.renderers.Length==1&&prefab.renderers[0].sprite!=null&&prefab.renderers[0].enabled,"Exactly one visible MTOU renderer");
  Check(prefab.renderers[0].sortingLayerID==9&&prefab.renderers[0].sortingOrder==17&&prefab.renderers[0].maskInteraction==2,"World sorting/mask copied from native renderer");
  Check(prefab.animator!=null&&!prefab.animator.enabled,"Native animation cannot overwrite custom frames");
  var scene=new GameObject("world or UI parent");var clone=UnityEngine.Object.Instantiate(prefab,scene.transform,false);
  Check(clone.gameObject.activeSelf&&clone.gameObject.activeInHierarchy,"Game clone is immediately active WITHOUT SetTargetPlayer or activation patches");
  var view=clone.GetComponent<MiniMarmoladaView>()!;Check(view.Pet==null&&view.Art==null,"Managed fields are absent after native clone (IL2CPP lifecycle double)");
  var art=clone.renderers[0];art.transform.localPosition=new(0,-.6f,-.75f);
  void Frame()=>typeof(MiniMarmoladaView).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(view,null);
  view.Pet=prefab;view.Art=prefab.renderers[0];
  typeof(MiniMarmoladaView).GetMethod("OnEnable",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(view,null);
  Check(view.Pet==clone&&view.Art==art,"OnEnable discards managed references inherited from a prefab or pooled instance");
  Frame();Check(view.Pet==clone&&view.Art==art,"View rebinds cloned components without serialized managed references");
  Check(art.sprite!=null&&art.transform.localPosition.z==-.75f,"Animation preserves native cosmetic depth");
  Check(Math.Abs(art.transform.localPosition.y+.6f)<.03f,"Animation retains the native ground offset instead of floating above its shadow");
  art.enabled=false;Frame();Check(!art.enabled,"Frame update respects native hide/death/vent visibility");
  art.enabled=true;clone.flipX=true;Time.time=.5f;Frame();Check(art.flipX&&art.transform.localPosition.x>0,"Native flip drives custom art");
  var observer=new GameObject("viewer").AddComponent<PlayerControl>();PlayerControl.LocalPlayer=observer;
  var subject=new GameObject("owner").AddComponent<PlayerControl>();clone.targetPlayer=subject;
  var petShadow=new GameObject("test shadow").AddComponent<SpriteRenderer>();
  petShadow.enabled=true;clone.shadows=new[]{petShadow};
  PhysicsHelpers.Blocked=true;Frame();Check(art.forceRenderingOff,"Standing or walking pet behind wall is hidden");
  clone.beingPet=true;Frame();
  Check(art.forceRenderingOff&&petShadow.forceRenderingOff,"Petting and its shadow hidden behind wall");
  Check(PhysicsHelpers.End.x==clone.transform.position.x&&PhysicsHelpers.End.y==clone.transform.position.y,"Wall ray uses the native pet position instead of its art offset");
  art.enabled=false;PhysicsHelpers.Blocked=false;Frame();
  Check(!art.forceRenderingOff&&!petShadow.forceRenderingOff&&!art.enabled,"Leaving cover preserves native visibility");
  art.enabled=true;Frame();Check(!art.forceRenderingOff,"Visible on leaving cover");
  PhysicsHelpers.ShortProp=true;Frame();Check(!art.forceRenderingOff&&!petShadow.forceRenderingOff,"A short prop does not hide nearby Mini or its shadow");
  PhysicsHelpers.ShortProp=false;
  clone.visible=false;Frame();Check(art.forceRenderingOff&&petShadow.forceRenderingOff,"Native invisible state hides fallback and shadow");
  clone.visible=true;Frame();Check(!art.forceRenderingOff,"Native visible state restores pet outside cover");
  clone.beingPet=false;Time.time+=1;PhysicsHelpers.Blocked=true;Frame();Check(art.forceRenderingOff,"Pet stays hidden when petting animation ends");
  PhysicsHelpers.Blocked=true;clone.beingPet=false;subject.Data.IsDead=true;Frame();Check(art.forceRenderingOff,"Death behind wall hidden");
  Time.time+=2;clone.targetPlayer=null;Frame();Check(art.forceRenderingOff,"Detached sad pet stays behind wall");
  observer.Data.IsDead=true;Frame();Check(!art.forceRenderingOff,"Ghost uses native visibility");
  observer.Data.IsDead=false;clone.viewOnly=true;Frame();Check(!art.forceRenderingOff,"Preview unaffected");
  PlayerControl.LocalPlayer=null;PhysicsHelpers.Blocked=false;
  var second=Load(provider,loc);provider.Release(loc,prefab.gameObject);
  Check(!lease.Valid&&lease.Releases==1,"First asset releases native dependency exactly once");
  Check(second.load.Valid&&second.load.Releases==0,"Releasing one asset leaves another asset's dependency alive");
  Check(prefab.gameObject.Destroyed&&prefab.renderers[0].sharedMaterial!.Destroyed,"Released prefab and owned material destroyed");
  Check(!native.renderers[0].sharedMaterial!.Destroyed,"Native pet material not destroyed");
  provider.Release(loc,second.pet.gameObject);Check(second.load.Releases==1,"Second asset release isolated");
  var partial=MiniMarmoladaPrefab.Create(native);provider.Release(loc,partial.gameObject);
  Check(!native.renderers[0].sharedMaterial!.Destroyed,"Cleanup of a partially customized prefab never destroys native shared materials");
  // Reproduce the previous state that made native InstantiatePetCopy invisible.
  var old=Template();old.gameObject.SetActive(false);var oldClone=UnityEngine.Object.Instantiate(old,scene.transform,false);
  Check(!oldClone.gameObject.activeSelf&&!oldClone.gameObject.activeInHierarchy,"Old inactive-self prefab reproduces invisible native clone");
  map.Locate(MiniMarmoladaPet.PreviewAssetId,Il2CppType.Of<PreviewViewData>(),out var previewLocs);var previewResult=new Completion();provider.Provide(new(previewLocs!.Single(),null,previewResult));
  Check(previewResult.Success&&previewResult.Asset is PreviewViewData {PreviewSprite:not null},"Inventory preview still loads independently");
  var cached=MiniMarmoladaPet.Frame(0);var oldPreview=MiniMarmoladaPet.Preview();
  Check(cached.hideFlags.HasFlag(HideFlags.DontUnloadUnusedAsset)&&cached.texture.hideFlags.HasFlag(HideFlags.DontUnloadUnusedAsset),"Native frame AND sheet pinned against IL2CPP unused asset collection");
  Check(oldPreview.hideFlags.HasFlag(HideFlags.DontUnloadUnusedAsset),"Inventory sprite pinned between scene transitions");
  UnityEngine.Object.Destroy(cached);
  var rebuilt=MiniMarmoladaPet.Frame(0);
  Check(rebuilt&&!ReferenceEquals(cached,rebuilt),"Destroyed cached native Sprite rebuilt before texture dereference");
  Check(!oldPreview&&MiniMarmoladaPet.Preview(),"Rebuild invalidates preview with old texture");
  var oldSheet=rebuilt.texture;UnityEngine.Object.Destroy(oldSheet);
  Check(MiniMarmoladaPet.Frame(0).texture&&!ReferenceEquals(oldSheet,MiniMarmoladaPet.Frame(0).texture),"Destroyed texture recovered even when managed Sprite array remains");
  Check(MiniMarmoladaPet.Preview().texture,"Preview recovers after texture loss");
  var walking=Enumerable.Range(0,MiniMarmoladaWalk.FrameCount).Select(MiniMarmoladaPet.WalkFrame).ToArray();
  Check(walking.Distinct().Count()==8,"Eight independently addressable walking sprites");
  Check(walking[0].texture.width%4!=0&&walking[0].texture.height%2!=0,"Production walk loader accepts real odd-sized atlas dimensions read from PNG header");
  Check(walking.All(s=>s.rect.width==walking[0].rect.width&&s.rect.height==walking[0].rect.height&&s.pixelsPerUnit==walking[0].pixelsPerUnit&&s.pivot.y==0),"Walk frames share size, ground baseline and scale");
  Check(walking.All(s=>s.hideFlags.HasFlag(HideFlags.DontUnloadUnusedAsset))&&walking[0].texture.hideFlags.HasFlag(HideFlags.DontUnloadUnusedAsset),"Walk sprites and texture survive native unused asset collection");
  UnityEngine.Object.Destroy(walking[3]);Check(MiniMarmoladaPet.WalkFrame(3)&&!ReferenceEquals(walking[3],MiniMarmoladaPet.WalkFrame(3)),"Destroyed walk sprite rebuilt");
  var walkTexture=MiniMarmoladaPet.WalkFrame(0).texture;UnityEngine.Object.Destroy(walkTexture);
  Check(MiniMarmoladaPet.WalkFrame(0).texture&&!ReferenceEquals(walkTexture,MiniMarmoladaPet.WalkFrame(0).texture),"Destroyed walk texture rebuilt");
  Check(Math.Abs(MiniMarmoladaLayout.WorldHeight/.6f-.9f)<.001,"World pet reduced by ten percent; preview unchanged");
  var gait=new MiniMarmoladaWalk();gait.Sample(0,0,0,true,0,0);
  gait.Sample(.02f,0,0,true,.15f,0);Check(gait.Moving&&gait.Frame==1,"Owner movement animates pet before native follower catches up");
  gait.Sample(.04f,.01f,0,true,.15f,0);Check(gait.Moving,"Native follower keeps walking while catching up");
  gait.Sample(.3f,.01f,0,true,.15f,0);Check(!gait.Moving&&gait.Frame==0,"Idle resumes shortly after motion stops");
  gait.Sample(.32f,8,0,true,8,0);Check(!gait.Moving,"Teleport cannot generate running animation");
  gait.Reset();gait.Sample(0,0,0,true,0,0);var slowFrames=new HashSet<int>();
  for(int i=1;i<=80;i++){gait.Sample(i*.02f,i*.02f,0,true,i*.02f,0);slowFrames.Add(gait.Frame);}
  Check(slowFrames.Count==8,"Walking traverses entire cycle");
  var fast=new MiniMarmoladaWalk();fast.Sample(0,0,0,true,0,0);fast.Sample(.02f,.3f,0,true,.3f,0);
  var slow=new MiniMarmoladaWalk();slow.Sample(0,0,0,true,0,0);slow.Sample(.02f,.15f,0,true,.15f,0);
  Check(fast.Frame>slow.Frame,"Faster motion advances gait further in same time");
  gait.Reset();gait.Sample(0,0,0,false,0,0);gait.Sample(.02f,.1f,0,false,0,0);Check(gait.Moving,"Unbound native follower still animates actual movement");
  gait.Sample(.04f,.1f,0,true,50,50);Check(!gait.Moving,"New owner initializes without old positional delta");
  Addressables.NextTemplate=null;var failed=new Completion();provider.Provide(new(loc,null,failed));
  Check(failed.Calls==1&&!failed.Success&&Addressables.LastLoad!.Releases==1,"Failed load completes once and releases acquired dependency");
  Check(TestLog.Warnings.Count==1,"A failed load logs one useful warning");
  var playerRoot=new GameObject("player");var owner=playerRoot.AddComponent<PlayerControl>();
  var cosmeticObject=new GameObject("cosmetics");cosmeticObject.transform.SetParent(playerRoot.transform,false);var layer=cosmeticObject.AddComponent<CosmeticsLayer>();
  MiniMarmoladaBinding.Postfix(layer);Check(layer.Bindings==0,"Missing pet during asynchronous load does not bind or throw");
  layer.currentPet=clone;MiniMarmoladaBinding.Postfix(layer);Check(layer.Bindings==1&&clone.targetPlayer==owner,"Finished asynchronous world pet binds its owner through native SetPetSource");
  clone.viewOnly=true;MiniMarmoladaBinding.Postfix(layer);Check(layer.Bindings==1&&!clone.viewOnly,"Already-bound world pet leaves static preview mode without resetting follow state");
  owner.cosmetics=layer;var body=playerRoot.AddComponent<SpriteRenderer>();layer.currentBodySprite=new(){BodySprite=body};
  body.flipX=true;clone.flipX=false;owner.transform.position=new(.2f,0,0);Time.time=1;Frame();
  owner.transform.position=new(.4f,0,0);Time.time=1.02f;Frame();
  Check(art.flipX&&art.sprite!.name=="MiniMarmolada_0","World pet mirrors owner facing and keeps fallback visible while native player assets are unavailable");
  Time.time=1.3f;Frame();Check(art.sprite!.name=="MiniMarmolada_0","Stopping owner restores idle");
  clone.viewOnly=true;clone.transform.position=new(1,0,0);Time.time=1.32f;Frame();
  Check(art.sprite!.name=="MiniMarmolada_0"&&art.transform.localPosition.x==0,"Inventory preview never walks due to UI repositioning");clone.viewOnly=false;
  clone.targetPlayer=null;layer.uiPet=true;MiniMarmoladaBinding.Postfix(layer);Check(layer.Bindings==1&&clone.targetPlayer==null,"UI pet never follows a gameplay player");
  layer.uiPet=false;clone.data=new(){ProductId="vanilla.pet"};MiniMarmoladaBinding.Postfix(layer);Check(layer.Bindings==1,"Other pets unchanged");
  AmongUsClient.Instance=new(){PlayerPrefab=NativeFixture.Player()};AmongUsClient.Instance.PlayerPrefab.MyPhysics=null!;var nativeOwner=NativeFixture.Player();clone.targetPlayer=nativeOwner;clone.data=MiniMarmoladaPet.Data;clone.viewOnly=false;art.enabled=true;
  Time.time=2;Frame();var nativeRoot=clone.transform.Find("Mini Marmolada reaction rig/Mini Marmolada native player model")!.gameObject;
  Check(art.sprite==null&&art.enabled,"World model replaces flat art even when PlayerPrefab.MyPhysics was never initialized");
  Time.time=2.02f;Frame();Check(nativeRoot.GetComponentsInChildren<SpriteRenderer>(true).Any(r=>r.enabled),"Native model stays visible on subsequent frames");
  art.enabled=false;Time.time=2.04f;Frame();Check(nativeRoot.GetComponentsInChildren<SpriteRenderer>(true).All(r=>!r.enabled),"Native hide propagates to whole player model");
  art.enabled=true;Time.time=2.06f;Frame();Check(nativeRoot.GetComponentsInChildren<SpriteRenderer>(true).Any(r=>r.enabled),"Native model reappears when pet is shown again");
  typeof(MiniMarmoladaView).GetMethod("OnDisable",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(view,null);
  Check(nativeRoot.Destroyed,"Disabling pet disposes render-only player clone");
  Console.WriteLine($"PASS {n} checks against production pet registration, prefab creation, provider lifecycle and renderer rebinding with Unity/IL2CPP/Addressables API doubles. No Among Us or live multiplayer launched.");
 }
}

