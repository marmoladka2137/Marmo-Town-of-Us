using UnityEngine;
namespace TouMarmo.Modules.Cosmetics;

public static class MiniMarmoladaAnatomy
{
    // Fubuki's sprite includes the ears. Contact belongs to the forehead below
    // them, not the top/centre of the complete outfit or the hidden base body.
    public static Vector3 Forehead(SpriteRenderer head)=>Point(head,.53f,.58f);
    public static Vector3 Eye(SpriteRenderer head)=>Point(head,.68f,.25f);
    public static Vector3 OgForehead(SpriteRenderer head)=>Point(head,.42f,.61f);
    public static Vector3 OgEye(SpriteRenderer head)=>Point(head,.32f,.25f);
    private static Vector3 Point(SpriteRenderer head,float u,float v)
    {
        var bounds=head.sprite.bounds;
        var p=new Vector3(bounds.min.x+bounds.size.x*u,bounds.min.y+bounds.size.y*v,bounds.center.z);
        if(head.flipX)p.x=-p.x;
        if(head.flipY)p.y=-p.y;
        return head.transform.TransformPoint(p);
    }
    public static bool FaceOwner(float ownerX,float petX,bool current)=>
        Mathf.Abs(ownerX-petX)<.01f?current:ownerX<petX;
    public static float SittingWeight(MiniMarmoladaReaction state,float elapsed)=>state switch
    {
        MiniMarmoladaReaction.Sad=>1f,
        MiniMarmoladaReaction.Death=>Settle(elapsed),
        _=>0f
    };
    private static float Settle(float elapsed)
    {
        var t=Mathf.InverseLerp(.12f,MiniMarmoladaReactionClock.DeathDuration,elapsed);
        return t*t*t*(t*(6f*t-15f)+10f);
    }
    public static float HipShift(float width,float weight,bool left)=>(left?1f:-1f)*width*.055f*weight;

    // x and y are fractions of standing height; z is the angle about the heel.
    public static Vector3 BootPose(float weight,bool far,bool left)
    {
        var t=Mathf.SmoothStep(0f,1f,far?Mathf.InverseLerp(.04f,.85f,weight):Mathf.InverseLerp(.19f,1f,weight));
        var arc=4f*t*(1f-t);
        var sign=left?-1f:1f;
        var reach=far?.055f+.213f*t:-.079f+.137f*t;
        var angle=7f*t+14f*arc;
        var lift=(far?.023f:.002f)+.036f*arc;
        return new Vector3(sign*reach,lift,sign*angle);
    }

    // Fold only the lower body. Upper body/head retain their dimensions.
    public static Vector3 Sit(Vector3 p,float floor,float hip,float centerX,float width,float weight,bool facingLeft=false)
    {
        var leg=Mathf.Max(.001f,hip-floor);
        var below=Mathf.Clamp01((hip-p.y)/leg);
        var drop=leg*.72f*weight;
        p.y-=drop*(1f-below);
        p.x+=HipShift(width,weight,facingLeft)*(1f-below);
        // Bend at the ankle and project both boots towards the gaze. The
        // near foot reaches a little farther, so their silhouettes stay distinct.
        var forward=facingLeft?-1f:1f;
        var toe=Mathf.Clamp01((below-.42f)/.58f);
        var near=Mathf.Clamp01(.5f+forward*(p.x-centerX)/Mathf.Max(.001f,width));
        p.x+=forward*width*(.24f+.19f*near)*toe*weight;
        p.y+=leg*.08f*toe*weight;
        return p;
    }
}
