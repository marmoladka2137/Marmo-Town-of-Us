using UnityEngine;
using Object=UnityEngine.Object;
namespace TouMarmo.Modules.Cosmetics;

public sealed class MiniMarmoladaTears : IDisposable
{
    private readonly LineRenderer tear;
    private readonly Material material;
    private readonly Transform model;

    public MiniMarmoladaTears(Transform model,SpriteRenderer reference)
    {
        this.model=model;
        material=new Material(Shader.Find("Sprites/Default"));
        var go=new GameObject("Mini Marmolada cheek tear");
        go.layer=model.gameObject.layer;
        go.transform.SetParent(model,false);
        tear=go.AddComponent<LineRenderer>();
        tear.sharedMaterial=material;
        tear.useWorldSpace=false;
        tear.positionCount=3;
        tear.startWidth=.014f;
        tear.endWidth=.023f;
        tear.numCapVertices=6;
        tear.sortingLayerID=reference.sortingLayerID;
        tear.sortingOrder=reference.sortingOrder+1;
        tear.enabled=false;
    }

    public void Tick(Vector3 eye,bool flip,bool visible,float time,float alpha)
    {
        tear.enabled=visible;
        if(!visible)return;
        var cheek=model.InverseTransformPoint(eye);
        var side=flip?-1f:1f;
        var z=cheek.z-.01f;
        tear.SetPosition(0,new Vector3(cheek.x,cheek.y-.014f,z));
        tear.SetPosition(1,new Vector3(cheek.x+side*.008f,cheek.y-.043f,z));
        tear.SetPosition(2,new Vector3(cheek.x+side*.009f,cheek.y-.067f,z));
        var opacity=alpha*Mathf.SmoothStep(0,.68f,time/.85f);
        tear.startColor=new Color(.69f,.84f,.92f,opacity*.65f);
        tear.endColor=new Color(.65f,.84f,.96f,opacity);
    }
    public void Dispose(){if(material)Object.Destroy(material);}
}
