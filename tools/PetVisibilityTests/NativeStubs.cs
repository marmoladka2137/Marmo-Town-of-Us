using UnityEngine;
using PowerTools;
namespace UnityEngine{public class AnimationClip:Object{public bool legacy;public float frameRate;public Dictionary<string,AnimationCurve> Curves=new();public void SetCurve(string path,Il2CppSystem.Type type,string field,AnimationCurve curve){Curves[field]=curve;length=Curves.Values.Max(c=>c.keys.Max(k=>k.time));}public float length=1;public int Samples;public float LastTime;public GameObject? LastTarget;public Sprite[] Frames=Array.Empty<Sprite>();public Action<GameObject>? OnSample;public void SampleAnimation(GameObject target,float time){Samples++;LastTarget=target;LastTime=time;var renderer=target.GetComponent<SpriteRenderer>()??target.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault();if(renderer!=null&&Frames.Length>0)renderer.sprite=Frames[Math.Min(Frames.Length-1,(int)(time/length*Frames.Length))];OnSample?.Invoke(target);}} public enum AnimatorCullingMode{AlwaysAnimate,CullCompletely} public class Animator:Component{public bool enabled;public float speed;public int Samples;public AnimatorCullingMode cullingMode=AnimatorCullingMode.CullCompletely;public void Update(float delta)=>Samples++;}}
namespace PowerTools{
 public class SpriteAnim:Component{public bool enabled=true;public AnimationClip? Clip;public float Phase;public Animator? m_animator;public bool Paused=true;public float Speed;public void Initialize(){m_animator=GetComponent<Animator>()??gameObject.AddComponent<Animator>();}public void Resume()=>Paused=false;public void SetSpeed(float v)=>Speed=v;public void Play(AnimationClip clip){Clip=clip;}public AnimationClip? GetCurrentAnimation()=>Clip;public float GetNormalisedTime()=>Phase;public void SetNormalizedTime(float p)=>Phase=p;}
 public class SpriteAnimNodes:Component{public SpriteRenderer? m_spriteRenderer;}
 public class SpriteAnimNodeSync:Component{public SpriteAnimNodes? Parent;public SpriteRenderer? ParentRenderer;public Vector3 normalOffset,flipOffset;public int Syncs;public void LateUpdate()=>Syncs++;}
}
public enum PlayerBodyTypes{Normal,Classic,Other}
public class PlayerAnimationGroup{public PlayerBodyTypes BodyType;public AnimationClip RunAnim=new(){name="native run"},IdleAnim=new(){name="native idle"};public SpriteAnim SpriteAnimator=null!;}
public class PlayerAnimations:Component{public List<PlayerAnimationGroup> animationGroups=new();public PlayerAnimationGroup group=null!;public SpriteAnim Animator=>group.SpriteAnimator;public bool IsPlayingRunAnimation()=>Animator.Clip==group.RunAnim;}
public class PlayerPhysics:Component{public PlayerAnimations Animations=null!;}
public class AmongUsClient:UnityEngine.Object{public static AmongUsClient? Instance;public PlayerControl PlayerPrefab=null!;}
public class HatManager:UnityEngine.Object{public static HatManager Instance=new();public Material PlayerMaterial=new(Shader.Find("Player"));}
public static class PlayerMaterial{public enum MaskType{None}public static void SetColors(int color,SpriteRenderer renderer){}}
public class CosmeticItem:UnityEngine.Object{public string ProdId="";}
public class TextPart:Component{}
public class HatParent:Component{public SpriteRenderer? Parent;public SpriteRenderer FrontLayer=null!,BackLayer=null!;public CosmeticItem Hat=new();public bool IsLoaded=>NativeFixture.AssetsReady;}
public class VisorLayer:Component{public SpriteRenderer Image=null!;public CosmeticItem visorData=new();public bool IsLoaded=>NativeFixture.AssetsReady;}
public class SkinViewData:UnityEngine.Object{public AnimationClip RunAnim=new(){name="skin run"},IdleAnim=new(){name="skin idle"};public AnimationClip? RunLeftAnim,IdleLeftAnim;}
public class SkinLayer:Component{public SpriteRenderer layer=null!;public SpriteAnim animator=null!;public CosmeticItem data=new();public SkinViewData skin=new();public AnimationClip Run=>skin.RunAnim;public AnimationClip Idle=>skin.IdleAnim;public bool IsPlayingRunAnim()=>animator.Clip==Run;public bool IsLoaded=>NativeFixture.AssetsReady;}
public partial class CosmeticsLayer{
 public Il2CppSystem.Collections.Generic.List<PlayerBodySprite> bodySprites=new();public object? petAsset;public int ColorId;public void SetColor(int color)=>ColorId=color;public PlayerBodySprite? normalBodySprite;public PlayerBodyTypes bodyType;public bool initialized;public Transform? petParent;public HatParent hat=null!;public VisorLayer visor=null!;public SkinLayer skin=null!;public TextPart? colorBlindText,nameText;public bool FlipX;public int RunCalls,IdleCalls;
 public void SetMaskType(PlayerMaterial.MaskType t){}public void SetHat(string id,int color)=>hat.Hat.ProdId=id;public void SetVisor(string id,int color)=>visor.visorData.ProdId=id;public void SetSkin(string id,int color,object? callback)=>skin.data.ProdId=id;public void ToggleName(bool active){}public void TogglePet(bool active){}public void SetFlipXWithoutPet(bool flip)=>FlipX=flip;
 public void AnimateSkinRun(){RunCalls++;skin.animator.Play(skin.Run);}public void AnimateSkinIdle(){IdleCalls++;skin.animator.Play(skin.Idle);}
}
public static class NativeFixture{
 public static bool AssetsReady=true;public static List<GameObject> Created=new();
 static T Part<T>(string name,Transform parent)where T:Component{var go=new GameObject(name);go.transform.SetParent(parent,false);return go.AddComponent<T>();}
 public static SpriteRenderer CloneBody(SpriteRenderer src,Transform parent){var r=Part<SpriteRenderer>("cloned native body",parent);r.sprite=src.sprite;r.sharedMaterial=src.sharedMaterial;r.gameObject.AddComponent<Animator>().enabled=false;var anim=r.gameObject.AddComponent<SpriteAnim>();anim.Clip=src.GetComponent<SpriteAnim>()?.Clip;r.gameObject.AddComponent<SpriteAnimNodes>();Created.Add(r.gameObject);return r;}
 public static SpriteAnim CloneAnimator(SpriteAnim src,Transform parent){
  var local=src.GetComponent<SpriteRenderer>();if(local!=null)return CloneBody(local,parent).GetComponent<SpriteAnim>()!;
  var go=new GameObject("cloned native animation");go.transform.SetParent(parent,false);go.AddComponent<Animator>().enabled=false;var animation=go.AddComponent<SpriteAnim>();animation.Clip=src.Clip;go.AddComponent<SpriteAnimNodes>();
  foreach(var renderer in src.GetComponentsInChildren<SpriteRenderer>(true)){
   var path=new Stack<string>();for(var t=renderer.transform;t!=src.transform;t=t.parent!)path.Push(t.name);var target=go.transform;
   foreach(var part in path){var child=target.Find(part);if(child==null){var g=new GameObject(part);g.transform.SetParent(target,false);child=g.transform;}target=child;}
   var image=target.gameObject.AddComponent<SpriteRenderer>();image.sprite=renderer.sprite;image.sharedMaterial=renderer.sharedMaterial;
  }
  Created.Add(go);return animation;
 }
 public static CosmeticsLayer CloneCosmetics(CosmeticsLayer src,Transform parent){var c=CreateCosmetics(parent);Created.Add(c.gameObject);return c;}
 public static CosmeticsLayer CreateCosmetics(Transform parent){var c=Part<CosmeticsLayer>("native cosmetics",parent);c.hat=Part<HatParent>("hat",c.transform);c.hat.FrontLayer=Part<SpriteRenderer>("front",c.hat.transform);c.hat.BackLayer=Part<SpriteRenderer>("back",c.hat.transform);c.hat.gameObject.AddComponent<SpriteAnimNodeSync>();c.visor=Part<VisorLayer>("visor",c.transform);c.visor.Image=Part<SpriteRenderer>("visor image",c.visor.transform);c.visor.gameObject.AddComponent<SpriteAnimNodeSync>();c.skin=Part<SkinLayer>("skin",c.transform);c.skin.layer=Part<SpriteRenderer>("skin image",c.skin.transform);c.skin.layer.gameObject.SetActive(false);c.skin.layer.gameObject.AddComponent<Animator>().enabled=false;c.skin.animator=c.skin.layer.gameObject.AddComponent<SpriteAnim>();c.nameText=Part<TextPart>("name",c.transform);c.colorBlindText=Part<TextPart>("colorblind",c.transform);var texture=new Texture2D(8,8,TextureFormat.RGBA32,false);foreach(var r in c.GetComponentsInChildren<SpriteRenderer>(true)){r.sprite=Sprite.Create(texture,new Rect(0,0,8,8),new Vector2(0,0),1);r.sharedMaterial=new Material(Shader.Find("Sprites/Default"));}return c;}
 public static PlayerControl Player(){var root=new GameObject("real source player");var p=root.AddComponent<PlayerControl>();var body=Part<SpriteRenderer>("normal body",root.transform);var tex=new Texture2D(8,8,TextureFormat.RGBA32,false);body.sprite=Sprite.Create(tex,new Rect(0,0,8,8),new Vector2(0,0),1);body.sharedMaterial=new(Shader.Find("NativePlayer"));body.gameObject.AddComponent<SpriteAnim>();body.gameObject.AddComponent<SpriteAnimNodes>();p.cosmetics=CreateCosmetics(root.transform);p.cosmetics.currentBodySprite=p.cosmetics.normalBodySprite=new(){BodySprite=body,Type=PlayerBodyTypes.Normal};p.MyPhysics=root.AddComponent<PlayerPhysics>();p.MyPhysics.Animations=root.AddComponent<PlayerAnimations>();p.MyPhysics.Animations.group=new(){SpriteAnimator=body.GetComponent<SpriteAnim>()!};p.MyPhysics.Animations.animationGroups.Add(p.MyPhysics.Animations.group);p.MyPhysics.Animations.Animator.Play(p.MyPhysics.Animations.group.IdleAnim);return p;}
}

namespace Il2CppSystem.Collections.Generic{public class List<T>:System.Collections.Generic.List<T>{}}
