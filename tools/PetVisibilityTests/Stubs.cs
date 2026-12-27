global using PowerTools;
global using static TestLog;
using System.Collections;
public static class TestLog {public static List<string> Warnings=new();public static void Warning(string s)=>Warnings.Add(s);}
public static class NativeRegistry {static long next;static Dictionary<IntPtr,object> values=new();public static IntPtr Add(object o){var p=new IntPtr(++next);values[p]=o;return p;}public static object Get(IntPtr p)=>values[p];}
namespace Il2CppSystem {
 public class Object {public IntPtr Pointer{get;protected set;}public Object(){Pointer=NativeRegistry.Add(this);}public Object(IntPtr p){Pointer=p==IntPtr.Zero?NativeRegistry.Add(this):p;}public T? TryCast<T>()where T:class=>this as T ?? NativeRegistry.Get(Pointer)as T;}
 public class Type(System.Type t):Object {public System.Type Actual=t;public string? FullName=>Actual.FullName;}
 public class Exception(string s):System.Exception(s){}
}
namespace Il2CppInterop.Runtime {public static class Il2CppType {public static Il2CppSystem.Type Of<T>()=>new(typeof(T));}}
namespace Il2CppInterop.Runtime.Injection {public class Il2CppInterfaceCollection(System.Type[] a){}public class RegisterTypeOptions {public Il2CppInterfaceCollection? Interfaces;}public static class ClassInjector {public static List<System.Type> Registered=new();public static void RegisterTypeInIl2Cpp<T>(RegisterTypeOptions? o=null)=>Registered.Add(typeof(T));public static IntPtr DerivedConstructorPointer<T>()=>IntPtr.Zero;public static void DerivedConstructorBody(object o){} }}
namespace HarmonyLib {public class HarmonyPatch:Attribute{public HarmonyPatch(System.Type t,string method){}}public class HarmonyPrefix:Attribute{}public class HarmonyPostfix:Attribute{}public class HarmonyPriority(int i):Attribute{}public static class Priority {public const int First=800;}}
namespace UnityEngine {
 public class Object:Il2CppSystem.Object {public bool Destroyed;public HideFlags hideFlags;public string name="";public Object(){}public Object(IntPtr p):base(p){}public static implicit operator bool(Object? o)=>o is not null&&!o.Destroyed;public static void Destroy(Object? o){if(o!=null)o.Destroyed=true;if(o is GameObject go)foreach(var c in go.transform.children.ToArray())Destroy(c.gameObject);}public static void DontDestroyOnLoad(Object o){}public static T Instantiate<T>(T original,Transform parent,bool world)where T:Object=>original is PetBehaviour p?(T)(Object)FakeClone.Pet(p,parent):original is PowerTools.SpriteAnim sa?(T)(Object)NativeFixture.CloneAnimator(sa,parent):original is SpriteRenderer sr?(T)(Object)NativeFixture.CloneBody(sr,parent):original is CosmeticsLayer co?(T)(Object)NativeFixture.CloneCosmetics(co,parent):throw new NotSupportedException();}
 public class Component:Object {internal GameObject? owner;public Component(){}public Component(IntPtr p):base(p){}public GameObject gameObject=>owner!;public Transform transform=>gameObject.transform;public T? GetComponent<T>()where T:class=>gameObject.GetComponent<T>();public T[] GetComponentsInChildren<T>(bool inactive)where T:class=>gameObject.Descendants().SelectMany(g=>g.components).OfType<T>().ToArray();public T? GetComponentInParent<T>()where T:class {for(var t=transform;t!=null;t=t.parent)if(t.GetComponent<T>()is{} value)return value;return null;}}
 public class MonoBehaviour(IntPtr p):Component(p){}
 public class GameObject:Object {
  public int layer;public bool activeSelf=true;public bool activeInHierarchy=>activeSelf&&(transform.parent?.gameObject.activeInHierarchy??true);public Transform transform;internal List<Component> components=new();
  public GameObject(string n){name=n;transform=new(this);}
  public void SetActive(bool b)=>activeSelf=b;public IEnumerable<GameObject> Descendants(){yield return this;foreach(var child in transform.children)foreach(var item in child.gameObject.Descendants())yield return item;}
  public T AddComponent<T>()where T:Component {var c=(T)(typeof(T).GetConstructor(new[]{typeof(IntPtr)})!=null?Activator.CreateInstance(typeof(T),IntPtr.Zero)!:Activator.CreateInstance(typeof(T))!);c.owner=this;components.Add(c);return c;}
  public T? GetComponent<T>()where T:class=>components.OfType<T>().FirstOrDefault();public T[] GetComponentsInChildren<T>(bool inactive)where T:class=>Descendants().SelectMany(g=>g.components).OfType<T>().ToArray();
 }
 public partial class Transform(GameObject go):Object {public new string name=>gameObject.name;public bool IsChildOf(Transform ancestor){for(var t=this;t!=null;t=t.parent)if(t==ancestor)return true;return false;}public GameObject gameObject=go;public Transform? parent;public List<Transform> children=new();public Quaternion localRotation;public Vector3 localPosition,position;public Vector3 InverseTransformPoint(Vector3 v)=>v-position;public Vector3 localScale=new(1,1,1);public Vector3 lossyScale=>parent is null?localScale:new(localScale.x*parent.lossyScale.x,localScale.y*parent.lossyScale.y,localScale.z*parent.lossyScale.z);public void SetParent(Transform p,bool world){parent?.children.Remove(this);parent=p;p.children.Add(this);}public Transform? Find(string name){var parts=name.Split('/');Transform? t=this;foreach(var part in parts)t=t?.children.Find(c=>c.gameObject.name==part&&!c.gameObject.Destroyed);return t;}public T? GetComponent<T>()where T:class=>gameObject.GetComponent<T>();}
 public partial struct Vector2(float x,float y){public float x=x,y=y;}
 public partial struct Vector3(float x,float y,float z){public float x=x,y=y,z=z;public static Vector3 one=>new(1,1,1);public static Vector3 zero=>new(0,0,0);public static Vector3 up=>new(0,1,0);public static Vector3 operator+(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);public static Vector3 operator*(Vector3 a,float b)=>new(a.x*b,a.y*b,a.z*b);public static Vector3 operator-(Vector3 a,Vector3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);public float sqrMagnitude=>x*x+y*y+z*z;}
 public struct Rect(float x,float y,float w,float h){public float x=x,y=y,width=w,height=h;}
 public partial struct Bounds {public Vector3 center,extents;public Vector3 size=>extents*2;public Vector3 min=>new(center.x-extents.x,center.y-extents.y,0);public Vector3 max=>new(center.x+extents.x,center.y+extents.y,0);}
 public partial struct Color {public Color(float r,float g,float b,float a){this.r=r;this.g=g;this.b=b;this.a=a;}public float r,g,b,a;public static Color white=>new(1,1,1,1);}
 public struct Color32{public byte a;}
 [Flags] public enum HideFlags {None=0,DontUnloadUnusedAsset=32}
 public enum TextureFormat {RGBA32}public enum FilterMode {Bilinear}public enum TextureWrapMode{Clamp}
 public class Texture2D(int w,int h,TextureFormat f,bool mip):Object {public int width=w,height=h;public FilterMode filterMode;public TextureWrapMode wrapMode;public bool LoadImage(byte[] b,bool readable){width=System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(16,4));height=System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(20,4));return true;}public Color32[] GetPixels32()=>Enumerable.Repeat(new Color32{a=255},width*height).ToArray();public void Apply(bool a,bool b){} }
 public partial class Sprite:Object {private Texture2D tex=null!;public Texture2D texture {get {if(Destroyed)throw new NullReferenceException("Native Sprite was unloaded");return tex;}set=>tex=value;}public Bounds bounds=>new(){center=new(0,0,0),extents=new(.5f,.5f,0)};public Rect rect;public Vector2 pivot;public float pixelsPerUnit;public static Sprite Create(Texture2D t,Rect r,Vector2 pivot,float ppu)=>new(){texture=t,rect=r,pivot=pivot,pixelsPerUnit=ppu};}
 public class Shader:Object {public static Shader Find(string n)=>new();}public class Material:Object{public Material(Shader s){}public Material(Material m){}}
 public partial class SpriteRenderer:Component {public Bounds bounds=>new(){center=transform.position,extents=new(.5f*transform.lossyScale.x,.5f*transform.lossyScale.y,0)};public Sprite? sprite;public bool enabled=true,flipX;public int sortingLayerID,sortingOrder,maskInteraction;public Material? sharedMaterial;public Color color;}
 public class ScriptableObject:Object {public static T CreateInstance<T>()where T:new()=>new();}
 public static class Time {public static float time;}
 public static partial class Mathf {public static float Repeat(float v,float length)=>v-MathF.Floor(v/length)*length;public static float Max(float a,float b)=>Math.Max(a,b);public static float Min(float a,float b)=>Math.Min(a,b);public static float Abs(float v)=>Math.Abs(v);public static float Sin(float v)=>(float)Math.Sin(v);}
}
public static class FakeClone {
 public static PetBehaviour Pet(PetBehaviour original,UnityEngine.Transform parent){
  var objects=new Dictionary<UnityEngine.Component,UnityEngine.Component>();
  UnityEngine.GameObject Copy(UnityEngine.GameObject src,UnityEngine.Transform? target){
   var dst=new UnityEngine.GameObject(src.name){layer=src.layer};dst.SetActive(src.activeSelf);if(target!=null)dst.transform.SetParent(target,false);dst.transform.localPosition=src.transform.localPosition;dst.transform.localScale=src.transform.localScale;
   foreach(var comp in src.components){
    UnityEngine.Component c;
    if(comp is PetBehaviour)c=dst.AddComponent<PetBehaviour>();
    else if(comp is UnityEngine.SpriteRenderer r){var rr=dst.AddComponent<UnityEngine.SpriteRenderer>();rr.enabled=r.enabled;rr.sprite=r.sprite;rr.sharedMaterial=r.sharedMaterial;rr.sortingLayerID=r.sortingLayerID;rr.sortingOrder=r.sortingOrder;rr.maskInteraction=r.maskInteraction;c=rr;}
    else if(comp is PowerTools.SpriteAnim anim){var aa=dst.AddComponent<PowerTools.SpriteAnim>();aa.enabled=anim.enabled;c=aa;}
    else if(comp is TouMarmo.Modules.Cosmetics.MiniMarmoladaView)c=dst.AddComponent<TouMarmo.Modules.Cosmetics.MiniMarmoladaView>();
    else continue;objects[comp]=c;
   }
   foreach(var child in src.transform.children)Copy(child.gameObject,dst.transform);return dst;
  }
  var root=Copy(original.gameObject,parent);var pet=root.GetComponent<PetBehaviour>()!;pet.data=original.data;pet.visible=original.visible;pet.renderers=original.renderers.Select(r=>(UnityEngine.SpriteRenderer)objects[r]).ToArray();pet.animator=original.animator?(PowerTools.SpriteAnim)objects[original.animator]:null;return pet;
 }
}
public class PetBehaviour(IntPtr p):UnityEngine.MonoBehaviour(p){public PlayerControl? targetPlayer;public PetData? data;public UnityEngine.SpriteRenderer[] renderers=Array.Empty<UnityEngine.SpriteRenderer>();public UnityEngine.SpriteRenderer[] shadows=Array.Empty<UnityEngine.SpriteRenderer>();public PowerTools.SpriteAnim? animator;public float yOffset;public bool beingPet,flipX,viewOnly,visible=true;public bool FlipX{get=>flipX;set=>flipX=value;}public void ToggleViewOnly(bool value)=>viewOnly=value;}
public class CosmeticData:UnityEngine.ScriptableObject {public string ProductId="";public string ProdId=>ProductId;public string GetItemName()=>name;}
public enum StringNames {PetLabel}
public class PetData:CosmeticData{public bool IsEmpty,Free,PreviewCrewmateColor;public UnityEngine.AddressableAssets.AssetReference GetAssetReference()=>PetPrefabRef;public StringNames StoreName;public UnityEngine.AddressableAssets.AssetReference PetPrefabRef=null!,PreviewData=null!;}
public class PreviewViewData:UnityEngine.ScriptableObject{public UnityEngine.Sprite? PreviewSprite;}
public class Refdata {public List<PetData> pets=new();}public class ReferenceDataManager {public Refdata Refdata=new();}
namespace UnityEngine.ResourceManagement.ResourceLocations {
 public class ResourceLocationBase(string key,string internalId,string provider,Il2CppSystem.Type type):Il2CppSystem.Object {public string PrimaryKey=key,ProviderId=provider;public Il2CppSystem.Type ResourceType=type;}
 public class IResourceLocation(IntPtr p):Il2CppSystem.Object(p){ResourceLocationBase Value=>(ResourceLocationBase)NativeRegistry.Get(Pointer);public string PrimaryKey=>Value.PrimaryKey;public string ProviderId=>Value.ProviderId;public Il2CppSystem.Type ResourceType=>Value.ResourceType;}
}
namespace UnityEngine.AddressableAssets.ResourceLocators {
 using UnityEngine.ResourceManagement.ResourceLocations;
 public class IResourceLocator(IntPtr p):Il2CppSystem.Object(p){}
 // API double for the native Addressables implementation; tests exercise production registration.
 public class ResourceLocationMap(string id,int capacity):Il2CppSystem.Object {public string LocatorId=id;public Dictionary<object,List<IResourceLocation>> Locations=new();public void Add(object key,IResourceLocation location){if(!Locations.TryGetValue(key,out var list))Locations[key]=list=new();list.Add(location);}public bool Locate(object? key,Il2CppSystem.Type? type,out List<IResourceLocation>? result){result=null;if(key==null||!Locations.TryGetValue(key,out var all))return false;result=all.Where(l=>type==null||type.Actual.IsAssignableFrom(l.ResourceType.Actual)).ToList();return result.Count>0;}}
}
namespace UnityEngine.ResourceManagement.AsyncOperations {
 public class LoadState<T>where T:class{public T? Asset;public bool Valid=true;public int Releases;}
 public struct AsyncOperationHandle<T>(LoadState<T> s)where T:class {public LoadState<T> State=s;public bool IsDone=>true;public T? Result=>State.Asset;public bool IsValid()=>State.Valid;}
}
namespace UnityEngine.ResourceManagement.ResourceProviders {
 using UnityEngine.ResourceManagement.ResourceLocations;
 public class IResourceProvider(IntPtr p):Il2CppSystem.Object(p){}
 public class Completion {public UnityEngine.Object? Asset;public bool Success;public int Calls;}
 public struct ProvideHandle(IResourceLocation location,Il2CppSystem.Type? type,Completion completion) {public IResourceLocation Location=location;public Il2CppSystem.Type? Type=type;public void Complete<T>(T asset,bool success,Il2CppSystem.Exception? error)where T:UnityEngine.Object{completion.Asset=asset;completion.Success=success;completion.Calls++;}}
 public class ResourceProviderBase(IntPtr p):Il2CppSystem.Object(p){public virtual void Provide(ProvideHandle h){}public virtual void Release(IResourceLocation l,Il2CppSystem.Object a){}}
}
namespace UnityEngine.AddressableAssets {
 using UnityEngine.ResourceManagement.AsyncOperations;using UnityEngine.ResourceManagement.ResourceProviders;using UnityEngine.AddressableAssets.ResourceLocators;
 public class AssetReference(object key,Il2CppSystem.Type type){public object RuntimeKey=key;public string AssetGUID=>key.ToString()!;}
 public static class Addressables {public static Manager ResourceManager=new();public class Manager{public List<IResourceProvider> ResourceProviders=new();}public static List<IResourceLocator> Locators=new();public static PetBehaviour? NextTemplate;public static LoadState<GameObject>? LastLoad;public static void AddResourceLocator(IResourceLocator l)=>Locators.Add(l);public static AsyncOperationHandle<T> LoadAssetAsync<T>(object key)where T:class{if(typeof(T)!=typeof(GameObject))throw new InvalidOperationException("Native pet catalog stores GameObject, never PetBehaviour");var state=new LoadState<T>{Asset=NextTemplate?.gameObject as T};LastLoad=(LoadState<GameObject>)(object)state;return new(state);}public static void Release<T>(AsyncOperationHandle<T> h)where T:class{if(!h.State.Valid)throw new Exception("Double release");h.State.Valid=false;h.State.Releases++;}}
}
namespace Reactor.Utilities {public static class Coroutines {public static void Start(IEnumerator e){while(e.MoveNext()){if(e.Current is IEnumerator nested)Start(nested);}}}}

public static class Constants {public const int ShipOnlyMask=16,ShipAndObjectsMask=17;}
public static class PhysicsHelpers {public static bool Blocked,ShortProp;public static Func<UnityEngine.Vector2,bool>? BlockAt;public static UnityEngine.Vector2 End;public static bool AnythingBetween(UnityEngine.Vector2 from,UnityEngine.Vector2 to,int mask,bool triggers){End=to;return Blocked||(ShortProp&&mask==Constants.ShipAndObjectsMask)||(BlockAt?.Invoke(to)??false);}}
public class PlayerControl:UnityEngine.Component{public static PlayerControl? LocalPlayer;public UnityEngine.Vector2 GetTruePosition()=>new(0,0);public PlayerInfo Data=new();public byte PlayerId;public CosmeticsLayer? cosmetics;public PlayerPhysics? MyPhysics;}
public class PlayerBodySprite {public UnityEngine.SpriteRenderer? BodySprite;public PlayerBodyTypes Type;public UnityEngine.SpriteRenderer[] LongModeParts=Array.Empty<UnityEngine.SpriteRenderer>();public UnityEngine.Vector3 normalCosmeticOffset,flippedCosmeticOffset;}
public partial class CosmeticsLayer:UnityEngine.Component{public PlayerBodySprite? currentBodySprite;public PetBehaviour? currentPet;public bool uiPet;public int Bindings;public void InstantiatePetCopy(){}public void SetPetSource(PlayerControl player){Bindings++;currentPet!.targetPlayer=player;}}
