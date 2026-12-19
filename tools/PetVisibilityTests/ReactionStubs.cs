namespace UnityEngine {
 public struct Quaternion {public float Degrees;public static Quaternion Euler(float x,float y,float z)=>new(){Degrees=z};public static Quaternion identity=>new();public static Quaternion Slerp(Quaternion a,Quaternion b,float t)=>b;}
 public struct Keyframe(float t,float v){public float time=t,value=v;}
 public class AnimationCurve(Keyframe[] k){public Keyframe[] keys=k;}
 public class LineRenderer:Component {public Material? sharedMaterial;public bool enabled,useWorldSpace;public int positionCount,numCapVertices,sortingLayerID,sortingOrder;public float startWidth,endWidth;public Color startColor,endColor;public Vector3[] Points=new Vector3[3];public void SetPosition(int i,Vector3 p)=>Points[i]=p;}
}
public class PlayerInfo:UnityEngine.Object{public bool IsDead;}
