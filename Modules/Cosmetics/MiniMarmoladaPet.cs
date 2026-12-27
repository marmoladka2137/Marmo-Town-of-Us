using System.Collections;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Reactor.Utilities;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object=UnityEngine.Object;
namespace TouMarmo.Modules.Cosmetics;
public static class MiniMarmoladaPet
{
 public const string ProductId="mtou.pet.mini_marmolada",AssetId="74c97870-5498-4da5-9ab5-8e5321110ca4";
 public const string PreviewAssetId="dc1e498f-1a63-4300-9b3b-c529448623ad";
 internal const string OgProductId="mtou.pet.og_marmolada",OgAssetId="31585a92-139d-4768-a1cc-970c46a9ee30",OgPreviewAssetId="da948b91-3fce-4ce9-a4f8-465fe6d839ca";
 internal static PetData? Template,Data,OgData;
 public static bool IsMtouPet(string id)=>id==ProductId||id==OgProductId;
 private static Sprite[]? frames;
 private static Texture2D? sheet;
 private static Sprite[]? walkFrames;
 private static Texture2D? walkSheet;
 private static ResourceLocationMap? locator;
 private static MiniMarmoladaProvider? provider;
 private static Sprite? previewSprite;
 // Exact alpha bounds of Frames.png in Unity's bottom-left coordinates.
 private static readonly Rect[] EmbeddedFrameRects =
 [
  new(143,706,377,480), new(769,707,377,485),
  new(140,82,391,477), new(767,79,388,480)
 ];
 internal static readonly bool Diagnostics=Environment.GetEnvironmentVariable("MTOU_PET_DIAGNOSTICS")=="1";
 private static Sprite? seatedLeg;
 private static Texture2D? legTexture;
 internal static Sprite SeatedLeg()
 {
  if(seatedLeg&&legTexture)return seatedLeg!;
  if(seatedLeg)Object.Destroy(seatedLeg);
  if(legTexture)Object.Destroy(legTexture);
  using var stream=typeof(MiniMarmoladaPet).Assembly.GetManifestResourceStream("TouMarmo.Resources.MiniMarmolada.SeatedLeg.png")??throw new FileNotFoundException("Mini Marmolada seated leg");
  using var reader=new BinaryReader(stream);
  var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
  try
  {
   if(!texture.LoadImage(reader.ReadBytes(checked((int)stream.Length)),true))throw new InvalidDataException("Mini Marmolada seated leg");
   texture.filterMode=FilterMode.Bilinear;
   texture.wrapMode=TextureWrapMode.Clamp;
   seatedLeg=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.04f),texture.width);
   seatedLeg.name="Mini Marmolada seated leg";
   seatedLeg.hideFlags=texture.hideFlags=HideFlags.DontUnloadUnusedAsset;
   legTexture=texture;
   return seatedLeg;
  }
  catch{Object.Destroy(texture);throw;}
 }
 public static Sprite Preview()
 {
  var first=Frame(0);
  if(previewSprite&&previewSprite!.texture)return previewSprite;
  previewSprite=Sprite.Create(first.texture,first.rect,new Vector2(.5f,.5f),MiniMarmoladaLayout.PixelsPerUnit(first.rect.height,true));
  previewSprite.hideFlags=HideFlags.DontUnloadUnusedAsset;
  previewSprite.name="Mini Marmolada inventory preview";return previewSprite;
 }
 public static Sprite Frame(int i)
 {
  if((uint)i>=4)throw new ArgumentOutOfRangeException(nameof(i));
  if(frames!=null&&sheet&&frames[0]&&frames[1]&&frames[2]&&frames[3])return frames[i];
  // IL2CPP's unused-asset collector does not see these managed static roots.
  // Pin the native texture AND sprites, and recover if a prior scene unloaded them.
  if(previewSprite)Object.Destroy(previewSprite);previewSprite=null;
  if(frames!=null)foreach(var sprite in frames)if(sprite)Object.Destroy(sprite);
  frames=null;
  if(sheet)Object.Destroy(sheet);sheet=null;
  using var stream=typeof(MiniMarmoladaPet).Assembly.GetManifestResourceStream("TouMarmo.Resources.MiniMarmolada.Frames.png")??throw new FileNotFoundException("Mini Marmolada sprite sheet");
  using var reader=new BinaryReader(stream);var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
  if(!tex.LoadImage(reader.ReadBytes(checked((int)stream.Length)),false)){Object.Destroy(tex);throw new InvalidDataException("Mini Marmolada sprite sheet");}
  tex.name="MTOU Mini Marmolada";tex.hideFlags=HideFlags.DontUnloadUnusedAsset;tex.filterMode=FilterMode.Bilinear;tex.wrapMode=TextureWrapMode.Clamp;
  var built=new Sprite[4];
  try
  {
  var bundledLayout=tex.width==1254&&tex.height==1254;
  var pixels=bundledLayout?null:tex.GetPixels32();
  for(var cell=0;cell<4;cell++)
  {
   var rect=EmbeddedFrameRects[cell];
   if(pixels!=null)
   {
    var w=tex.width/2;var h=tex.height/2;var ox=(cell%2)*w;var oy=(1-cell/2)*h;
    var minX=w;var minY=h;var maxX=0;var maxY=0;
    for(var y=0;y<h;y++)for(var x=0;x<w;x++)if(pixels[(oy+y)*tex.width+ox+x].a>30){minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}
    if(minX>maxX||minY>maxY)throw new InvalidDataException("Empty Mini Marmolada animation frame");
    rect=new Rect(ox+minX,oy+minY,maxX-minX+1,maxY-minY+1);
   }
   built[cell]=Sprite.Create(tex,rect,new Vector2(.5f,0),MiniMarmoladaLayout.PixelsPerUnit(rect.height,false));
   built[cell].name=$"MiniMarmolada_{cell}";
   built[cell].hideFlags=HideFlags.DontUnloadUnusedAsset;
  }
  tex.Apply(false,true);sheet=tex;frames=built;return frames[i];
  }
  catch
  {
   foreach(var sprite in built)if(sprite)Object.Destroy(sprite);
   Object.Destroy(tex);throw;
  }
 }
 public static void Register()
 {
  if(locator!=null)return;
  ClassInjector.RegisterTypeInIl2Cpp<MiniMarmoladaView>();
  ClassInjector.RegisterTypeInIl2Cpp<MiniMarmoladaProvider>(new RegisterTypeOptions{Interfaces=new Il2CppInterfaceCollection(new[]{typeof(IResourceProvider)})});
  provider=new MiniMarmoladaProvider();Addressables.ResourceManager.ResourceProviders.Insert(0,new IResourceProvider(provider.Pointer));
  locator=MiniMarmoladaResourceMap.Create();Addressables.AddResourceLocator(new IResourceLocator(locator.Pointer));
 }
 public static Sprite WalkFrame(int i)
 {
  if((uint)i>=MiniMarmoladaWalk.FrameCount)throw new ArgumentOutOfRangeException(nameof(i));
  if(walkFrames!=null&&walkSheet&&walkFrames[i])return walkFrames[i];
  if(walkFrames!=null)foreach(var sprite in walkFrames)if(sprite)Object.Destroy(sprite);
  walkFrames=null;
  if(walkSheet)Object.Destroy(walkSheet);walkSheet=null;
  using var stream=typeof(MiniMarmoladaPet).Assembly.GetManifestResourceStream("TouMarmo.Resources.MiniMarmolada.Walk.png")??throw new FileNotFoundException("Mini Marmolada walk cycle");
  using var reader=new BinaryReader(stream);
  var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
  var built=new Sprite[MiniMarmoladaWalk.FrameCount];
  try
  {
   if(!tex.LoadImage(reader.ReadBytes(checked((int)stream.Length)),false)||tex.width<4||tex.height<2)
    throw new InvalidDataException("Invalid Mini Marmolada walk atlas");
   tex.name="MTOU Mini Marmolada walk";tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
   tex.filterMode=FilterMode.Bilinear;tex.wrapMode=TextureWrapMode.Clamp;
   var pixels=tex.GetPixels32();
   var minX=tex.width;var minY=tex.height;var maxX=-1;var maxY=-1;
   for(var cell=0;cell<built.Length;cell++)
   {
    // Integer cell boundaries also support odd-sized atlases without dropping
    // their final row/column or sampling pixels from the adjacent pose.
    var ox=(cell%4)*tex.width/4;var oy=tex.height-(cell/4+1)*tex.height/2;
    var w=(cell%4+1)*tex.width/4-ox;var h=tex.height-cell/4*tex.height/2-oy;
    var occupied=false;
    for(var y=0;y<h;y++)for(var x=0;x<w;x++)if(pixels[(oy+y)*tex.width+ox+x].a>30)
    {occupied=true;minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}
    if(!occupied)throw new InvalidDataException("Empty Mini Marmolada walk frame");
   }
   // A shared crop, baseline and PPU prevent feet from floating and body size
   // from pumping as the extended leg changes each frame's opaque bounds.
   var height=maxY-minY+1;
   for(var cell=0;cell<built.Length;cell++)
   {
    built[cell]=Sprite.Create(tex,new Rect((cell%4)*tex.width/4+minX,tex.height-(cell/4+1)*tex.height/2+minY,maxX-minX+1,height),new Vector2(.5f,0),MiniMarmoladaLayout.PixelsPerUnit(height,false));
    built[cell].name=$"MiniMarmolada_Walk_{cell}";built[cell].hideFlags=HideFlags.DontUnloadUnusedAsset;
   }
   tex.Apply(false,true);walkSheet=tex;walkFrames=built;return built[i];
  }
  catch
  {
   foreach(var sprite in built)if(sprite)Object.Destroy(sprite);
   Object.Destroy(tex);throw;
  }
 }
 public static void Install(ReferenceDataManager manager)
 {
  var pets=manager.Refdata.pets.ToArray();
  Template=pets.FirstOrDefault(p=>p&&!IsMtouPet(p.ProductId)&&!p.IsEmpty&&p.PetPrefabRef!=null&&p.ProductId.Contains("crewmate",StringComparison.OrdinalIgnoreCase))
   ??pets.FirstOrDefault(p=>p&&!IsMtouPet(p.ProductId)&&!p.IsEmpty&&p.PetPrefabRef!=null);
  if(!Template){Warning("Mini Marmolada cannot load: no native pet prefab is available.");return;}
  Data=pets.FirstOrDefault(p=>p.ProductId==ProductId);
  if(!Data){Data=ScriptableObject.CreateInstance<PetData>();manager.Refdata.pets.Add(Data);}
  Data!.name="Mini Marmolada";Data.StoreName=StringNames.PetLabel;Data.ProductId=ProductId;Data.Free=true;Data.PreviewCrewmateColor=false;
  Data.PetPrefabRef=new AssetReference(AssetId,Il2CppType.Of<PetBehaviour>());
  Data.PreviewData=new AssetReference(PreviewAssetId,Il2CppType.Of<PreviewViewData>());
  OgData=pets.FirstOrDefault(p=>p.ProductId==OgProductId);
  if(!OgData){OgData=ScriptableObject.CreateInstance<PetData>();manager.Refdata.pets.Add(OgData);}
  OgData!.name=OgMarmoladaAssets.Name;OgData.StoreName=StringNames.PetLabel;OgData.ProductId=OgProductId;OgData.Free=true;OgData.PreviewCrewmateColor=false;
  OgData.PetPrefabRef=new AssetReference(OgAssetId,Il2CppType.Of<PetBehaviour>());
  OgData.PreviewData=new AssetReference(OgPreviewAssetId,Il2CppType.Of<PreviewViewData>());
 }
 internal static void Customize(PetBehaviour pet,bool og=false)
 {
  var reference=pet.renderers.FirstOrDefault(r=>r);
  foreach(var r in pet.renderers)if(r)r.enabled=false;
  if(pet.animator)pet.animator.enabled=false;
  var art=new GameObject("Mini Marmolada artwork");art.layer=pet.gameObject.layer;art.transform.SetParent(pet.transform,false);
  // The native Mini Crewmate prefab is scaled to 0.35. Our frames already
  // specify world height in their pixels-per-unit, so undo that scale on art
  // only; keep native physics, following distance and the pet root untouched.
  var nativeScale=pet.transform.localScale;
  art.transform.localScale=new Vector3(1f/Mathf.Max(.001f,Mathf.Abs(nativeScale.x)),1f/Mathf.Max(.001f,Mathf.Abs(nativeScale.y)),1);
  var renderer=art.AddComponent<SpriteRenderer>();renderer.sprite=og?OgMarmoladaAssets.Standing:Frame(0);
  if(reference)
  {
   renderer.sortingLayerID=reference!.sortingLayerID;renderer.sortingOrder=reference.sortingOrder;
   renderer.maskInteraction=reference.maskInteraction;
   var shadow=pet.shadows.FirstOrDefault(r=>r);
   var groundY=shadow?pet.transform.InverseTransformPoint(shadow!.bounds.center).y:0;
   art.transform.localPosition=new Vector3(0,groundY,reference.transform.localPosition.z);
  }
  renderer.sharedMaterial=new Material(Shader.Find("Sprites/Default"));renderer.color=Color.white;
  pet.renderers=new[]{renderer};pet.data=og?OgData:Data;pet.yOffset=0;
  if(og)pet.name=OgMarmoladaAssets.Name;
  var view=pet.gameObject.AddComponent<MiniMarmoladaView>();view.Pet=pet;view.Art=renderer;
 }
}
public sealed class MiniMarmoladaView(IntPtr ptr):MonoBehaviour(ptr)
{
 internal PetBehaviour? Pet;
 internal SpriteRenderer? Art;
 private MiniMarmoladaWalk? walkState;
 private PlayerControl? previousOwner;
 private MiniMarmoladaNativeModel? nativeModel;
 private bool IsOg=>Pet&&Pet!.data&&Pet.data.ProductId==MiniMarmoladaPet.OgProductId;
 private Sprite Standing()=>IsOg?OgMarmoladaAssets.Standing:MiniMarmoladaPet.Frame(0);
 private bool nativeFailed, nativeShown;
 private bool? mourningFacing;
 private MiniMarmoladaHand? hand;
 private bool sourceWaitWarning;
 private float enabledAt;
 private bool diagnosed;
 private bool poseInitialized;
 private float groundY;
 private float diagnosticAt=-1;
 private int diagnosticSamples;
 private MiniMarmoladaReactionClock reactions=new();
 public void Scared()=>reactions.Scared(Time.time);
 public void SetPetting(bool value)
 {
  reactions.Petting(value,Time.time);
  if(value)FacePettingOwner();else hand?.Release();
 }
 public bool TryHeadContact(out Vector3 world)
 {
  world=Vector3.zero;
  return nativeModel?.TryHeadContact(out world)??false;
 }
 private bool PettingFacing(PlayerControl owner,bool fallback)
 {
  var x=TryHeadContact(out var point)?point.x:Art?Art!.transform.position.x:transform.position.x;
  return MiniMarmoladaAnatomy.FaceOwner(owner.transform.position.x,x,fallback);
 }
 private bool presentationHidden;
 private bool BehindWall()
 {
  var viewer=PlayerControl.LocalPlayer;
  if(!viewer || !viewer!.Data || viewer.Data.IsDead || !Pet || Pet!.viewOnly) return false;
  // Use the native pet position, independent of the sprite's trailing and
  // vertical offsets. Short props are handled by the native rendering order.
  var ground=Pet.transform.position;
  return PhysicsHelpers.AnythingBetween(viewer.GetTruePosition(),new Vector2(ground.x,ground.y),Constants.ShipOnlyMask,false);
 }
 private bool HidePresentation() => Pet && !Pet!.viewOnly && (!Pet.visible || BehindWall());
 private void SetPresentationHidden(bool hide)
 {
  // Native pet callbacks can touch renderers between frames. Keep our
  // occlusion enforced while hidden, restoring only our own hidden state.
  if(!hide&&!presentationHidden)return;
  presentationHidden=hide;
  if(Art&&Art!.forceRenderingOff!=hide)Art.forceRenderingOff=hide;
  if(Pet)foreach(var shadow in Pet!.shadows)if(shadow&&shadow.forceRenderingOff!=hide)shadow.forceRenderingOff=hide;
 }
 private void FacePettingOwner()
 {
  if(!Pet)Pet=GetComponent<PetBehaviour>();
  if(!Pet||!Pet!.targetPlayer)return;
  var owner=Pet.targetPlayer;
  var flip=PettingFacing(owner,Pet.FlipX);
  Pet.FlipX=flip;
  if(Art)Art!.flipX=flip;
  SetPresentationHidden(HidePresentation());
  var visible=Art&&Art!.enabled&&Pet.visible&&!presentationHidden;
  nativeModel?.Tick(owner,false,flip,visible,Art?Art!.color.a:1,reactions.Observe(owner.Data&&owner.Data.IsDead,Time.time),reactions.Elapsed(Time.time));
 }
 private void OnEnable()
 {
  // Unity clones native component data, not a dependable managed field graph.
  // Never animate a reference retained from the stored addressable prefab.
  Pet=GetComponent<PetBehaviour>();
  Art=transform.Find("Mini Marmolada artwork")?.GetComponent<SpriteRenderer>();
  poseInitialized=false;previousOwner=null;
  mourningFacing=null;
  reactions=new MiniMarmoladaReactionClock();
  sourceWaitWarning=false;enabledAt=Time.time;
  nativeModel?.Dispose();nativeModel=null;nativeFailed=nativeShown=false;
  (walkState??=new MiniMarmoladaWalk()).Reset();
 }
 private void LateUpdate()
 {
  // Prefab clones receive serialized native fields; managed fields are rebound lazily.
  if(!Pet)Pet=GetComponent<PetBehaviour>();
  if(!Pet)return;
  if(!Art)Art=transform.Find("Mini Marmolada artwork")?.GetComponent<SpriteRenderer>();
  if(!Art)return;
  if(!poseInitialized){groundY=Art!.transform.localPosition.y;poseInitialized=true;}
  if(!diagnosed&&MiniMarmoladaPet.Diagnostics)
  {
   diagnosed=true;
   diagnosticAt=Time.time+3;
   Warning($"Mini Marmolada instance: active={gameObject.activeInHierarchy}, viewOnly={Pet!.viewOnly}, renderer={Art!.enabled}, sprite={Art.sprite}, position={Art.transform.position}, scale={Art.transform.lossyScale}");
  }
  if(diagnosticAt>=0&&Time.time>=diagnosticAt)
  {
   diagnosticAt=++diagnosticSamples<4?Time.time+8:-1;
   Warning($"Mini Marmolada settled: componentOwner={Pet!.gameObject==gameObject}, visible={Pet.visible}, enabled={Art!.enabled}, alpha={Art.color.a}, target={(Pet.targetPlayer?Pet.targetPlayer.PlayerId:-1)}, petPosition={Pet.transform.position}, artPosition={Art.transform.position}, material={(bool)Art.sharedMaterial}");
  }
  if(Pet!.animator)Pet.animator.enabled=false;
  var position=transform.position;
  var owner=Pet.viewOnly?null:Pet.targetPlayer;
  // Native pets can clear targetPlayer when left mourning at the death site.
  if(!Pet.viewOnly&&!owner&&previousOwner&&previousOwner!.Data&&previousOwner.Data.IsDead)owner=previousOwner;
  var ownerPosition=owner?owner!.transform.position:position;
  var motion=walkState??=new MiniMarmoladaWalk();
  if(owner!=previousOwner){motion.Reset();previousOwner=owner;}
  if(Pet.viewOnly)motion.Reset();
  else motion.Sample(Time.time,position.x,position.y,(bool)owner,ownerPosition.x,ownerPosition.y);
  var reaction=MiniMarmoladaReaction.None;
  if(owner)
  {
   reactions.Petting(Pet.beingPet,Time.time);
   reaction=reactions.Observe(owner!.Data&&owner.Data.IsDead,Time.time,motion.Moving);
  }
  var body=owner&&owner!.cosmetics?owner.cosmetics.currentBodySprite?.BodySprite:null;
  var flip=body?body!.flipX:Pet.FlipX;
  if(owner&&owner!.Data&&owner.Data.IsDead)flip=mourningFacing??=flip;
  else mourningFacing=null;
  if(owner&&(Pet.beingPet||reaction is MiniMarmoladaReaction.Petting or MiniMarmoladaReaction.PettingEnd))
      flip=PettingFacing(owner!,Pet.FlipX);
  if(Pet.beingPet)Pet.FlipX=flip;
  Art!.flipX=flip;
  if(!nativeShown){Art.sprite=Standing();if(IsOg)Art.flipX=!flip;}
  // Keep the forehead planted while the hand is touching it.
  if(!Pet.beingPet&&reaction is not MiniMarmoladaReaction.PettingEnd)
      Art.transform.localPosition=new Vector3(Pet.viewOnly?0:(flip?MiniMarmoladaLayout.TrailingOffset:-MiniMarmoladaLayout.TrailingOffset),groundY,Art.transform.localPosition.z);
  // Hide every presentation of the pet, including the static fallback
  // during asset loading and the transition out of a reaction.
  SetPresentationHidden(HidePresentation());
  MiniMarmoladaShadow.Align(Pet,Art,IsOg?MiniMarmoladaLayout.OgWorldHeight/MiniMarmoladaLayout.WorldHeight:1f);
  if(!owner && nativeModel!=null)
  {
   nativeModel?.Dispose();nativeModel=null;nativeShown=false;
   Art.sprite=Standing();if(IsOg)Art.flipX=!flip;
  }
  if(Pet.viewOnly||!owner)hand?.Release();
  if(!Pet.viewOnly&&owner)
  {
   if(nativeModel==null&&!nativeFailed&&MiniMarmoladaNativeModel.CanCreate(owner!))
   {
    try { nativeModel=new MiniMarmoladaNativeModel(transform,Art,owner!,IsOg); }
    catch(Exception error){nativeFailed=true;Warning("Mini Marmolada player model failed: "+error);}
   }
   var visible=Art.enabled&&Pet.visible&&!presentationHidden;
   nativeShown=nativeModel?.Tick(owner!,motion.Moving,flip,visible,Art.color.a,reaction,reactions.Elapsed(Time.time))??false;
   Art.flipX=IsOg&&!nativeShown?!flip:flip;
   if(reaction==MiniMarmoladaReaction.Petting && visible && nativeShown &&
      owner!.cosmetics && owner.cosmetics.PettingHand && TryHeadContact(out var head))
       (hand??=new()).Draw(owner.cosmetics.PettingHand.HandSprite,Art,head,reactions.Elapsed(Time.time),presentationHidden || !Art.enabled,IsOg?0:2);
   else hand?.Release();
   if(nativeModel==null&&!nativeFailed&&!sourceWaitWarning&&Time.time-enabledAt>10f)
   {
    sourceWaitWarning=true;
    Warning("MTOU pet is still showing its static preview: initialized player animation source unavailable.");
   }
   // Keep the renderer as the native pet's visibility/alpha sentinel. Clearing
   // its sprite, rather than disabling it, avoids hiding the model next frame.
   Art.sprite=nativeShown?null:Standing();
  }
 }
 private void OnDisable(){SetPresentationHidden(false);hand?.Dispose();hand=null;nativeModel?.Dispose();nativeModel=null;nativeShown=false;if(MiniMarmoladaPet.Diagnostics)Warning("Mini Marmolada view disabled: "+gameObject.activeInHierarchy);}
 private void OnDestroy(){hand?.Dispose();hand=null;nativeModel?.Dispose();nativeModel=null;if(MiniMarmoladaPet.Diagnostics)Warning("Mini Marmolada view destroyed");}
}
public sealed class MiniMarmoladaProvider:ResourceProviderBase
{
 private static readonly Dictionary<IntPtr,AsyncOperationHandle<GameObject>> templateLeases=new();
 public MiniMarmoladaProvider(IntPtr ptr):base(ptr){}
 public MiniMarmoladaProvider():base(ClassInjector.DerivedConstructorPointer<MiniMarmoladaProvider>())=>ClassInjector.DerivedConstructorBody(this);
 public override void Provide(ProvideHandle handle)
 {
  var requested=handle.Location.ResourceType??handle.Type;
  if(MiniMarmoladaPet.Diagnostics)Warning("Mini Marmolada provide: "+requested?.FullName);
  if(requested!=null&&requested.FullName==Il2CppType.Of<PreviewViewData>().FullName)
  {
   try{var preview=ScriptableObject.CreateInstance<PreviewViewData>();preview.PreviewSprite=handle.Location.PrimaryKey==MiniMarmoladaPet.OgPreviewAssetId?OgMarmoladaAssets.Preview:MiniMarmoladaPet.Preview();handle.Complete(preview,true,null);}
   catch(Exception e){Warning("Mini Marmolada preview failed: "+e);handle.Complete<Object>(null!,false,new Il2CppSystem.Exception(e.Message));}
   return;
  }
  Coroutines.Start(Load(handle));
 }
 private static IEnumerator Load(ProvideHandle handle)
 {
  if(!MiniMarmoladaPet.Template){handle.Complete<Object>(null!,false,new Il2CppSystem.Exception("Native pet template unavailable"));yield break;}
  // Addressables catalog entries for native pets are GameObjects, not components.
  var op=Addressables.LoadAssetAsync<GameObject>(MiniMarmoladaPet.Template!.PetPrefabRef.RuntimeKey);
  while(!op.IsDone)yield return null;
  PetBehaviour? pet=null;
  var retained=false;
  try
  {
   if(!op.Result)throw new InvalidDataException("Native pet template failed to load");
   var template=op.Result.GetComponent<PetBehaviour>();
   if(!template)throw new InvalidDataException("Native pet prefab has no PetBehaviour");
   pet=MiniMarmoladaPrefab.Create(template);
   MiniMarmoladaPet.Customize(pet,handle.Location.PrimaryKey==MiniMarmoladaPet.OgAssetId);
   if(MiniMarmoladaPet.Diagnostics)Warning($"Mini Marmolada prefab loaded: template={MiniMarmoladaPet.Template!.ProductId}, activeSelf={pet.gameObject.activeSelf}, sprite={pet.renderers[0].sprite}");
   // Keep native animation/physics dependencies alive for the addressable asset.
   templateLeases.Add(pet.gameObject.Pointer,op);retained=true;
   handle.Complete(pet.gameObject,true,null);
  }
  catch(Exception e)
  {
   if(pet){templateLeases.Remove(pet!.gameObject.Pointer);retained=false;DestroyAsset(pet);}
   Warning("Mini Marmolada pet failed: "+e);handle.Complete<Object>(null!,false,new Il2CppSystem.Exception(e.Message));
  }
  finally{if(!retained&&op.IsValid())Addressables.Release(op);}
 }
 public override void Release(IResourceLocation location,Il2CppSystem.Object asset)
 {
  if(asset?.TryCast<GameObject>() is { } prefab)
  {
   var pointer=prefab.Pointer;
   // Addressables can release a prefab after Unity has already destroyed its
   // native object. A non-null IL2CPP wrapper does not make GetComponent safe.
   try
   {
    if(prefab)
    {
     var pet=prefab.GetComponent<PetBehaviour>();
     if(pet)DestroyAsset(pet);else Object.Destroy(prefab);
    }
   }
   finally
   {
    if(templateLeases.Remove(pointer,out var lease)&&lease.IsValid())Addressables.Release(lease);
   }
  }
  else if(asset?.TryCast<PreviewViewData>() is { } preview && preview)Object.Destroy(preview);
 }
 private static void DestroyAsset(PetBehaviour pet)
 {
  if(!pet)return;
  // A failed Customize can still have native renderers in the array. Only
  // the named MTOU child owns a material; never destroy the template's material.
  var art=pet.transform.Find("Mini Marmolada artwork")?.GetComponent<SpriteRenderer>();
  if(art&&art!.sharedMaterial)Object.Destroy(art.sharedMaterial);
  Object.Destroy(pet.gameObject);
 }
}
[HarmonyPatch(typeof(CosmeticData),nameof(CosmeticData.GetItemName))]
public static class MiniMarmoladaName
{
 [HarmonyPrefix,HarmonyPriority(Priority.First)]
 public static bool Prefix(CosmeticData __instance,ref string __result)
 {if(!MiniMarmoladaPet.IsMtouPet(__instance.ProductId))return true;__result=__instance.ProductId==MiniMarmoladaPet.OgProductId?OgMarmoladaAssets.Name:"Mini Marmolada";return false;}
}
