namespace UnityEngine {
 public class Object {private static int next;private readonly int id=++next;public int GetInstanceID()=>id;public static implicit operator bool(Object? x)=>x is not null;}
 public class GameObject {public bool activeInHierarchy=true;}
 public class Transform:Object {public Transform? parent;public Vector3 localScale=Vector3.one,position,forward=new(0,0,1);public Vector3 lossyScale=>parent is null?localScale:Vector3.Scale(parent.lossyScale,localScale);public Vector3 TransformPoint(Vector3 p)=>position+Vector3.Scale(p,lossyScale);}
 public struct Vector3(float x,float y,float z){public float x=x,y=y,z=z;public static Vector3 one=>new(1,1,1);public static Vector3 Scale(Vector3 a,Vector3 b)=>new(a.x*b.x,a.y*b.y,a.z*b.z);public static float Dot(Vector3 a,Vector3 b)=>a.x*b.x+a.y*b.y+a.z*b.z;public static Vector3 operator+(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);public static Vector3 operator-(Vector3 a,Vector3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);public static bool operator==(Vector3 a,Vector3 b)=>a.x==b.x&&a.y==b.y&&a.z==b.z;public static bool operator!=(Vector3 a,Vector3 b)=>!(a==b);public override bool Equals(object? o)=>o is Vector3 v&&this==v;public override int GetHashCode()=>HashCode.Combine(x,y,z);}
 public struct Bounds {public Vector3 center,extents;public Vector3 min=>center-extents;public Vector3 max=>center+extents;public Vector3 size=>new(extents.x*2,extents.y*2,extents.z*2);}
 public class Sprite:Object {}
 public class SpriteRenderer:Object {public Sprite? sprite=new();public Bounds bounds=new(){center=new(0,0,0),extents=new(.55f,.55f,0)};}
 public class Camera:Object {public Transform transform=new();public float nearClipPlane=.1f;public Vector3 ScreenToWorldPoint(Vector3 p)=>new(-4+p.x/Screen.width*8,-3+p.y/Screen.height*6,p.z);}
 public static class Screen {public static float width=1280,height=720;}
 public static class Mathf {public static float Abs(float x)=>Math.Abs(x);public static float Min(float a,float b)=>Math.Min(a,b);public static float Max(float a,float b)=>Math.Max(a,b);}
}
namespace TMPro {
 public enum FontStyles{Normal,Bold}public enum FontWeight{Normal,Bold}public enum TextOverflowModes{Overflow}
 public class Font:UnityEngine.Object{}
 public class TextMeshPro:UnityEngine.Object {
  public UnityEngine.GameObject gameObject=new();public UnityEngine.Transform transform=new();public string text="";public Font font=new();public FontStyles fontStyle;public FontWeight fontWeight;public float fontSize=3,fontSizeMin=3,fontSizeMax=3;public bool enableAutoSizing,enableWordWrapping;public TextOverflowModes overflowMode;public UnityEngine.Bounds textBounds;public int Measures;
  // Layout double: wider strings exercise actual production fitting/clamping.
  // It intentionally does not claim to emulate an actual TMP font atlas.
  public void ForceMeshUpdate(){Measures++;textBounds=new(){center=new(0,0,0),extents=new(text.Length*fontSize*.075f,fontSize*.15f,0)};}
 }
}
