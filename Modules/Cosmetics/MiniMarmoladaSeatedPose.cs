using UnityEngine;
using Object=UnityEngine.Object;
namespace TouMarmo.Modules.Cosmetics;

// Render-only deformation of the original atlas: no outfit replacement, physics
// or player state changes. Split triangles at the hips so legs fold separately
// while the face and upper outfit keep their original proportions.
public sealed class MiniMarmoladaSeatedPose : IDisposable
{
    private readonly Transform model,headRig;
    private readonly Part[] parts;
    private readonly float worldHeight;
    private readonly bool ogOutfit;
    private bool active;
    private float floor,hip,center,width;
    private sealed class Part : IDisposable
    {
        public readonly SpriteRenderer Source;
        private readonly GameObject go;
        private readonly Mesh mesh;
        private readonly MeshRenderer renderer;
        private readonly MaterialPropertyBlock properties=new();
        private Sprite? sprite;
        private bool flipX,flipY;
        private Vector3[] rest=Array.Empty<Vector3>(),posed=Array.Empty<Vector3>();
        private Color[] colors=Array.Empty<Color>();
        private float weight=-1;
        private bool previousFacing;
        private Color color;
        private readonly record struct Vertex(Vector3 Point,Vector2 Uv);
        public Part(Transform model,SpriteRenderer source)
        {
            Source=source;go=new GameObject("Mini Marmolada folded "+source.gameObject.name);
            go.layer=source.gameObject.layer;go.transform.SetParent(model,false);
            mesh=new Mesh{name="Mini Marmolada seated outfit mesh"};mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            renderer=go.AddComponent<MeshRenderer>();renderer.enabled=false;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
        }
        public void Show(Transform model,float floor,float hip,float center,float width,float amount,bool visible,bool facingLeft)
        {
            if(!Source||!Source.sprite){renderer.enabled=false;return;}
            if(sprite!=Source.sprite||flipX!=Source.flipX||flipY!=Source.flipY)
            {
                sprite=Source.sprite;flipX=Source.flipX;flipY=Source.flipY;
                var vertices=sprite.vertices;var uv=sprite.uv;var triangles=sprite.triangles;
                var result=new List<Vertex>();
                Vertex At(int index)
                {
                    var v=vertices[index];
                    var local=new Vector3(flipX?-v.x:v.x,flipY?-v.y:v.y,0);
                    return new Vertex(model.InverseTransformPoint(Source.transform.TransformPoint(local)),uv[index]);
                }
                for(var i=0;i<triangles.Length;i+=3)
                {
                    var triangle=new[]{At(triangles[i]),At(triangles[i+1]),At(triangles[i+2])};
                    Emit(Clip(triangle,hip,true),result);
                    var lower=Clip(triangle,hip,false).ToArray();
                    if(lower.Length<3)continue;
                    var ankle=hip-(hip-floor)*.42f;
                    Emit(Clip(lower,ankle,true),result); Emit(Clip(lower,ankle,false),result);
                }
                rest=result.Select(v=>v.Point).ToArray();posed=new Vector3[rest.Length];colors=new Color[rest.Length];
                mesh.Clear();mesh.vertices=rest;mesh.uv=result.Select(v=>v.Uv).ToArray();
                mesh.triangles=Enumerable.Range(0,rest.Length).ToArray();
                weight=-1;
            }
            var foldChanged=weight!=amount;
            if(foldChanged||previousFacing!=facingLeft)
            {
                for(var i=0;i<rest.Length;i++)posed[i]=MiniMarmoladaAnatomy.Sit(rest[i],floor,hip,center,width,amount,facingLeft);
                mesh.vertices=posed;mesh.RecalculateBounds();weight=amount;previousFacing=facingLeft;
            }
            if(foldChanged||color!=Source.color)
            {
                color=Source.color;
                var ankle=hip-(hip-floor)*.42f;
                for(var i=0;i<rest.Length;i++)
                {
                    var tint=color;
                    var shoe=Mathf.InverseLerp(ankle,floor,rest[i].y);
                    tint.a*=1f-Mathf.SmoothStep(0,1,amount)*shoe;
                    colors[i]=tint;
                }
                mesh.colors=colors;
            }
            Source.GetPropertyBlock(properties);properties.SetTexture("_MainTex",sprite!.texture);
            renderer.sharedMaterial=Source.sharedMaterial;renderer.SetPropertyBlock(properties);
            renderer.sortingLayerID=Source.sortingLayerID;renderer.sortingOrder=Source.sortingOrder;
            renderer.enabled=visible;Source.enabled=false;
        }
        private static List<Vertex> Clip(Vertex[] triangle,float y,bool above)
        {
            var result=new List<Vertex>(4);
            var previous=triangle[^1];var wasInside=above?previous.Point.y>=y:previous.Point.y<y;
            foreach(var next in triangle)
            {
                var inside=above?next.Point.y>=y:next.Point.y<y;
                if(inside!=wasInside)
                {
                    var t=(y-previous.Point.y)/(next.Point.y-previous.Point.y);
                    result.Add(new Vertex(Vector3.Lerp(previous.Point,next.Point,t),Vector2.Lerp(previous.Uv,next.Uv,t)));
                }
                if(inside)result.Add(next);
                previous=next;wasInside=inside;
            }
            return result;
        }
        private static void Emit(List<Vertex> polygon,List<Vertex> output)
        {
            for(var i=1;i+1<polygon.Count;i++){output.Add(polygon[0]);output.Add(polygon[i]);output.Add(polygon[i+1]);}
        }
        public void Hide()=>renderer.enabled=false;
        public void Dispose(){if(mesh)Object.Destroy(mesh);if(go)Object.Destroy(go);}
    }
    public MiniMarmoladaSeatedPose(Transform model,SpriteRenderer body,CosmeticsLayer cosmetics,float worldHeight=MiniMarmoladaLayout.WorldHeight,bool ogOutfit=false)
    {
        this.model=model;
        this.worldHeight=worldHeight;
        this.ogOutfit=ogOutfit;
        var go=new GameObject("Mini Marmolada head pose");go.layer=model.gameObject.layer;
        headRig=go.transform;headRig.SetParent(cosmetics.transform,false);
        cosmetics.hat.transform.SetParent(headRig,true);cosmetics.visor.transform.SetParent(headRig,true);
        parts=new[]{new Part(model,body),new Part(model,cosmetics.skin.layer)};
    }
    private readonly SpriteRenderer?[] boots=new SpriteRenderer?[2];


    private void DrawBoots(float weight,bool visible,bool left,float toeLift=0)
    {
        var skin=parts[1].Source;
        for(var i=0;i<boots.Length;i++)
        {
            if(weight<=0||!visible){if(boots[i])boots[i]!.enabled=false;continue;}
            if(!boots[i])
            {
                var obj=new GameObject("Mini Marmolada seated boot "+i);
                obj.layer=skin.gameObject.layer;
                obj.transform.SetParent(model,false);
                boots[i]=obj.AddComponent<SpriteRenderer>();
                boots[i]!.sprite=MiniMarmoladaPet.SeatedLeg();
            }
            var boot=boots[i]!;
            var height=worldHeight/Mathf.Max(.001f,Mathf.Abs(model.lossyScale.y));
            var pose=MiniMarmoladaAnatomy.BootPose(weight,i==0,left);
            var size=height*(i==0?.29f:.315f);
            if(ogOutfit)
            {
                // Use the rounded Mini shoe silhouette, with short navy boots
                // proportioned to the actual Police uniform instead of a tall trouser cuff.
                size*=.78f;
                pose.x*=.88f;
            }
            if(i==1)pose.z+=(left?-1:1)*toeLift*weight;
            // The sprite pivots at the middle of its sole. Keep the lower
            // corner above the floor as the toes roll up.
            var heelLift=.5f*size*Mathf.Abs(Mathf.Sin(pose.z*.017453293f));
            boot.transform.localPosition=new Vector3(center+height*pose.x,floor+height*pose.y+heelLift,-.012f);
            boot.transform.localRotation=Quaternion.Euler(0,0,pose.z);
            boot.transform.localScale=new Vector3(size,size,1);
            boot.flipX=left;
            boot.sortingLayerID=skin.sortingLayerID;
            boot.sortingOrder=skin.sortingOrder+(ogOutfit?0:(i==0?1:2));
            boot.maskInteraction=skin.maskInteraction;
            var tint=skin.color;
            if(ogOutfit)tint=new Color(.36f,.46f,.66f,tint.a);
            tint.a*=Mathf.SmoothStep(0,1,weight);boot.color=tint;
            boot.enabled=true;
        }
    }

    public void ResetHead()
    {
        headRig.localPosition=Vector3.zero;
        headRig.localRotation=Quaternion.identity;
    }

    public void AnimateHead(float angle,SpriteRenderer head)
    {
        // Keep the neck fixed as the hair, ears and visor nod together.
        var basePosition=headRig.localPosition;
        var neck=head.bounds.center-Vector3.up*(head.bounds.size.y*.32f);
        var pivot=headRig.InverseTransformPoint(neck);
        headRig.localRotation=Quaternion.Euler(0,0,angle);
        headRig.localPosition=basePosition;
        headRig.position+=neck-headRig.TransformPoint(pivot);
    }
    public void Apply(float weight,bool visible,bool facingLeft,float toeLift=0)
    {
        if(weight<=0){DrawBoots(0,false,facingLeft);foreach(var part in parts)part.Hide();active=false;return;}
        if(!active)
        {
            var bounds=parts[0].Source.bounds;bounds.Encapsulate(parts[1].Source.bounds);
            var low=model.InverseTransformPoint(bounds.min);var high=model.InverseTransformPoint(bounds.max);
            floor=low.y;hip=floor+(high.y-floor)*.28f;center=(low.x+high.x)*.5f;width=high.x-low.x;
            active=true;
        }
        foreach(var part in parts)part.Show(model,floor,hip,center,width,weight,visible,facingLeft);
        DrawBoots(weight,visible,facingLeft,toeLift);
        var drop=(hip-floor)*.72f*weight;
        var world=model.TransformVector(new Vector3(MiniMarmoladaAnatomy.HipShift(width,weight,facingLeft),-drop,0));
        headRig.localPosition=headRig.parent.InverseTransformVector(world);
    }
    public void Dispose()
    {
        foreach(var part in parts)part.Dispose();

    }
}
