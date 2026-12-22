using UnityEngine;
using Object=UnityEngine.Object;
namespace TouMarmo.Modules.Cosmetics;

// Draw the current native animated glove in the pet's sorting context. The
// native renderer keeps animating while its pixels are supplied by the copy.
public sealed class MiniMarmoladaHand : IDisposable
{
    private SpriteRenderer? source, glove;
    private readonly MaterialPropertyBlock properties=new();
    private bool previousHidden;

    public void Draw(SpriteRenderer? hand, SpriteRenderer pet, Vector3 contact, float time, bool hidden=false,int sortingOffset=2)
    {
        if(!hand || !hand!.enabled || !hand.gameObject.activeInHierarchy || !hand.sprite)
        { Release(); return; }
        if(source!=hand)
        {
            Release();
            source=hand;
            previousHidden=hand.forceRenderingOff;
        }
        if(previousHidden)return;
        // Keep the original hand suppressed while the pet is occluded.
        // Skip pose calculations entirely until it is visible again.
        if(hidden)
        {
            hand.forceRenderingOff=true;
            if(glove)glove!.enabled=false;
            return;
        }
        if(!glove)
        {
            var obj=new GameObject("Mini Marmolada petting glove");
            obj.layer=pet.gameObject.layer;
            obj.transform.SetParent(pet.transform,false);
            glove=obj.AddComponent<SpriteRenderer>();
        }
        var copy=glove!;
        copy.sprite=hand.sprite;
        copy.sharedMaterial=hand.sharedMaterial;
        hand.GetPropertyBlock(properties);
        copy.SetPropertyBlock(properties);
        copy.color=hand.color;
        copy.flipX=hand.flipX;
        copy.flipY=hand.flipY;
        copy.maskInteraction=pet.maskInteraction;
        copy.sortingLayerID=pet.sortingLayerID;
        copy.sortingOrder=pet.sortingOrder+sortingOffset;
        var stroke=MiniMarmoladaReactionClips.Stroke(time);
        var direction=pet.flipX?-1f:1f;
        copy.transform.rotation=hand.transform.rotation;
        var parent=pet.transform.lossyScale;
        var scale=hand.transform.lossyScale;
        if(Mathf.Abs(parent.x)<.001f || Mathf.Abs(parent.y)<.001f){Release();return;}
        copy.transform.localScale=new Vector3(scale.x/parent.x,scale.y/parent.y,1);
        copy.forceRenderingOff=false;
        copy.enabled=true;
        var bounds=copy.bounds;
        var palm=new Vector3(bounds.center.x,bounds.min.y+bounds.size.y*.16f,bounds.center.z);
        var target=contact+new Vector3(direction*(.019f-.052f*stroke.x),
            .017f*stroke.z-.004f*stroke.y,-.015f);
        copy.transform.position+=target-palm;
        hand.forceRenderingOff=true;
    }

    public void Release()
    {
        if(source)source!.forceRenderingOff=previousHidden;
        source=null;
        if(glove)glove!.enabled=false;
    }

    public void Dispose()
    {
        Release();
        if(glove)Object.Destroy(glove!.gameObject);
        glove=null;
    }
}
