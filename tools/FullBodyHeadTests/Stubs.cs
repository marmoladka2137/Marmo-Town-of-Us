global using UnityEngine;

namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.All,AllowMultiple=true)]
    public class HarmonyPatch : Attribute
    {
        public HarmonyPatch(){}
        public HarmonyPatch(Type type,string method,params Type[] args){}
    }
    public class HarmonyPrefix : Attribute;
    public class HarmonyPostfix : Attribute;
}
namespace UnityEngine
{
    public class Object
    {
        private static int next;
        private readonly int id=++next;
        public bool destroyed;
        public int GetInstanceID()=>id;
        public static implicit operator bool(Object? value)=>value!=null&&!value.destroyed;
    }
    public record struct Vector3(float x,float y,float z)
    {
        public static Vector3 up=>new(0,1,0);
        public static Vector3 operator +(Vector3 left,Vector3 right)=>new(left.x+right.x,left.y+right.y,left.z+right.z);
        public static Vector3 operator *(Vector3 v,float n)=>new(v.x*n,v.y*n,v.z*n);
    }
    public sealed class Transform
    {
        public Vector3 localPosition,localScale=new(1,1,1);
        public Vector3 position { get=>localPosition; set=>localPosition=value; }
    }
    public class GameObject { public bool activeInHierarchy=true; }
    public class Sprite(string name,float height):Object
    {
        public string name=name;
        public float Height=height;
    }
    public record struct Bounds(Vector3 size,Vector3 min);
    public class SpriteRenderer:Object
    {
        public Sprite? sprite;
        public bool enabled=true, forceRenderingOff, flipX;
        public GameObject gameObject=new();
        public Transform transform=new();
        public Bounds bounds
        {
            get
            {
                var h=(sprite?.Height??0)*Math.Abs(transform.localScale.y);
                return new(new(1,h,0),transform.position+new Vector3(0,-h/2,0));
            }
        }
    }
}
public class HatData(string id):UnityEngine.Object { public string ProductId=id; }
public class HatParent:UnityEngine.Object
{
    public HatData? Hat;
    public SpriteRenderer FrontLayer=new();
    public SpriteRenderer Parent=new();
    public CosmeticsLayer? Cosmetics;
    public T? GetComponentInParent<T>() where T:class=>Cosmetics as T;
    public void LateUpdate(){}
    public void SetHat(HatData hat,int color) => Hat=hat;
    public void OnDestroy(){}
}
public class PlayerControl:UnityEngine.Object { public CosmeticsLayer? cosmetics; }
public class PoolablePlayer:UnityEngine.Object { public CosmeticsLayer? cosmetics; }
public class SkinLayer:UnityEngine.Object { public SpriteRenderer layer=new(); }
public class VisorLayer:UnityEngine.Object { public SpriteRenderer Image=new(); }
public class PlayerBodySprite { public SpriteRenderer BodySprite=new(); public SpriteRenderer[] LongModeParts=[]; }
public class CosmeticsLayer:UnityEngine.Object
{
    public HatParent hat=new(); public SkinLayer skin=new(); public VisorLayer visor=new();
    public PlayerBodySprite currentBodySprite=new();
    public void SetBodyCosmeticsVisible(bool visible){}
    public void SetHatVisorVisible(bool visible){}
}
