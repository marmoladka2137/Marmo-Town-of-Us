using TMPro;
using UnityEngine;
namespace TouMarmo.Patches;

// Measure only when digits or typography change. Never alter the timer value.
public static class CooldownTextBounds
{
    private sealed class Measurement
    {
        public string Text="";
        public float Size,FontSize;
        public int Font;
        public FontStyles Style;
        public FontWeight Weight;
        public Vector3 Scale;
        public Bounds Bounds;
        public float Width,Height;
    }
    private static readonly Dictionary<int,Measurement> cache=new();
    public static void Clear()=>cache.Clear();
    public static float FitRatio(float width,float height,float availableWidth,float availableHeight)=>
        Mathf.Min(1f,Mathf.Min(availableWidth/Mathf.Max(.001f,width),availableHeight/Mathf.Max(.001f,height)));

    public static void Fit(TextMeshPro? text,SpriteRenderer? graphic,Camera? camera,float diameter)
    {
        if(!text||!graphic||!graphic!.sprite||!text!.gameObject.activeInHierarchy||string.IsNullOrEmpty(text.text))return;
        var target=text!;
        var scale=target.transform.lossyScale;
        var size=target.fontSize;
        var font=target.font?target.font.GetInstanceID():0;
        var box=graphic.bounds;
        var left=box.center.x-diameter*.46f;
        var right=box.center.x+diameter*.46f;
        var bottom=box.center.y-diameter*.44f;
        var top=box.center.y+diameter*.44f;
        if(camera)
        {
            var depth=Mathf.Max(camera!.nearClipPlane,Vector3.Dot(target.transform.position-camera.transform.position,camera.transform.forward));
            var screenMin=camera.ScreenToWorldPoint(new Vector3(0,0,depth));
            var screenMax=camera.ScreenToWorldPoint(new Vector3(Screen.width,Screen.height,depth));
            left=Mathf.Max(left,screenMin.x+.03f);right=Mathf.Min(right,screenMax.x-.03f);
            bottom=Mathf.Max(bottom,screenMin.y+.03f);top=Mathf.Min(top,screenMax.y-.03f);
        }
        if(right<=left||top<=bottom)return; // Button itself is outside the viewport.
        var width=Mathf.Min(diameter*.88f,right-left);
        var height=Mathf.Min(diameter*.65f,top-bottom);
        var id=target.GetInstanceID();
        if(!cache.TryGetValue(id,out var m)||m.Text!=target.text||m.Size!=size||m.Font!=font||
           m.Style!=target.fontStyle||m.Weight!=target.fontWeight||m.Scale!=scale||m.Width!=width||m.Height!=height)
        {
            target.ForceMeshUpdate();
            var bounds=target.textBounds;
            var ratio=FitRatio(bounds.size.x*Mathf.Abs(scale.x),bounds.size.y*Mathf.Abs(scale.y),width,height);
            target.fontSize=target.fontSizeMin=target.fontSizeMax=size*ratio;
            if(ratio<1f)target.ForceMeshUpdate();
            m=new Measurement{Text=target.text,Size=size,FontSize=target.fontSize,Font=font,Style=target.fontStyle,
                Weight=target.fontWeight,Scale=scale,Bounds=target.textBounds,Width=width,Height=height};
            cache[id]=m;
        }
        target.fontSize=target.fontSizeMin=target.fontSizeMax=m.FontSize;
        var local=m.Bounds;
        var min=target.transform.TransformPoint(local.min);
        var max=target.transform.TransformPoint(local.max);
        var x=min.x<left?left-min.x:max.x>right?right-max.x:0;
        var y=min.y<bottom?bottom-min.y:max.y>top?top-max.y:0;
        target.transform.position+=new Vector3(x,y,0);
    }
}
