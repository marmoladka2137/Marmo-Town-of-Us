namespace UnityEngine {
 public partial class Transform { public Quaternion rotation;
  public Vector3 TransformPoint(Vector3 p)=>p+position;
  public Vector3 TransformVector(Vector3 p)=>p;
  public Vector3 InverseTransformVector(Vector3 p)=>p;
 }
 public partial struct Vector2 {public static Vector2 Lerp(Vector2 a,Vector2 b,float t)=>new(a.x+(b.x-a.x)*t,a.y+(b.y-a.y)*t);}
 public partial struct Vector3 {public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>a+(b-a)*t;}
 public partial struct Bounds {public void Encapsulate(Bounds b){var lo=new Vector3(Math.Min(min.x,b.min.x),Math.Min(min.y,b.min.y),0);var hi=new Vector3(Math.Max(max.x,b.max.x),Math.Max(max.y,b.max.y),0);center=(lo+hi)*.5f;extents=(hi-lo)*.5f;}}
 public partial struct Color {public static bool operator==(Color a,Color b)=>a.r==b.r&&a.g==b.g&&a.b==b.b&&a.a==b.a;public static bool operator!=(Color a,Color b)=>!(a==b);public override bool Equals(object? b)=>b is Color c&&c==this;public override int GetHashCode()=>HashCode.Combine(r,g,b,a);}
 public partial class Sprite {
  public Vector2[] vertices=>new[]{new Vector2(-.5f,-.5f),new Vector2(.5f,-.5f),new Vector2(.5f,.5f),new Vector2(-.5f,.5f)};
  public Vector2[] uv=>new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(0,1)};
  public ushort[] triangles=>new ushort[]{0,1,2,0,2,3};
 }
 public partial class SpriteRenderer {public bool forceRenderingOff;public void SetPropertyBlock(MaterialPropertyBlock p){}public bool flipY;public void GetPropertyBlock(MaterialPropertyBlock p){} }
 public class MaterialPropertyBlock {public Dictionary<string,Texture2D> Textures=new();public void SetTexture(string name,Texture2D t)=>Textures[name]=t;}
 public class Mesh:Object {public Vector3[] vertices=Array.Empty<Vector3>();public Vector2[] uv=Array.Empty<Vector2>();public int[] triangles=Array.Empty<int>();public Color[] colors=Array.Empty<Color>();public int Writes;public void MarkDynamic(){}public void RecalculateBounds()=>Writes++;public void Clear(){vertices=Array.Empty<Vector3>();uv=Array.Empty<Vector2>();triangles=Array.Empty<int>();}}
 public class MeshFilter:Component {public Mesh? sharedMesh;}
 public class MeshRenderer:Component {public bool enabled,receiveShadows;public Rendering.ShadowCastingMode shadowCastingMode;public Material? sharedMaterial;public int sortingLayerID,sortingOrder;public MaterialPropertyBlock? Properties;public void SetPropertyBlock(MaterialPropertyBlock p)=>Properties=p;}
 public static partial class Mathf {public static float Cos(float t)=>MathF.Cos(t); public static float Lerp(float a,float b,float t)=>a+(b-a)*Math.Clamp(t,0,1);
  public static float Clamp01(float v)=>Math.Clamp(v,0,1);
  public static float InverseLerp(float a,float b,float v)=>Clamp01((v-a)/(b-a));
  public static float SmoothStep(float a,float b,float t){t=Clamp01(t);return a+(b-a)*t*t*(3-2*t);}
 }
}
namespace UnityEngine.Rendering {public enum ShadowCastingMode {Off}}

public partial class CosmeticsLayer {public PlayerPettingHand? PettingHand;}
public class PlayerPettingHand:UnityEngine.Component{public UnityEngine.SpriteRenderer HandSprite=null!;}
