using TMPro;
using UnityEngine;
namespace TouMarmo.Patches;

// Bound each caption in world space. Unlike numeric countdowns, captions may
// wrap/shrink; they must never overflow into another button's caption.
public static class AbilityLabelVisualStyle
{
    public static Vector2 ConstrainSpace(Vector2 space, float diameter, Vector2 delta)
    {
        var dx=Mathf.Abs(delta.x);var dy=Mathf.Abs(delta.y);var epsilon=diameter*.0001f;
        if(dx>epsilon && dy<diameter*.48f)space.x=Mathf.Min(space.x,dx*.9f);
        if(dy>epsilon && dx<diameter*.92f)space.y=Mathf.Min(space.y,dy*.9f);
        return space;
    }

    public static void Apply(TextMeshPro? text, TextMeshPro sample, float size, Vector3 worldScale, float width, float height)
    {
        if (!text || !sample || !float.IsFinite(size) || size<=0 ||
            !float.IsFinite(width) || !float.IsFinite(height) || width<=0 || height<=0) return;
        var target=text!;
        var parent=target.transform.parent;
        var inherited=parent?parent!.lossyScale:Vector3.one;
        if(Mathf.Abs(inherited.x)<=.001f || Mathf.Abs(inherited.y)<=.001f ||
            Mathf.Abs(worldScale.x)<=.001f || Mathf.Abs(worldScale.y)<=.001f) return;
        target.transform.localScale=new Vector3(worldScale.x/inherited.x,worldScale.y/inherited.y,
            Mathf.Abs(inherited.z)>.001f?worldScale.z/inherited.z:1f);
        if(sample.font && target.font!=sample.font)target.font=sample.font;
        target.fontStyle=sample.fontStyle;target.fontWeight=sample.fontWeight;
        target.enableAutoSizing=true;
        target.fontSizeMax=size;target.fontSizeMin=size*.65f;
        target.enableWordWrapping=true;
        target.maxVisibleLines=2;
        target.alignment=TextAlignmentOptions.Center;
        target.overflowMode=TextOverflowModes.Truncate;
        target.rectTransform.pivot=new Vector2(.5f,.5f);
        // Use the requested world scale, not a possibly stale TMP bounds value.
        var rect=target.rectTransform;
        var localWidth=width/Mathf.Abs(worldScale.x);var localHeight=height/Mathf.Abs(worldScale.y);
        if(Mathf.Abs(rect.rect.width-localWidth)>.001f)rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,localWidth);
        if(Mathf.Abs(rect.rect.height-localHeight)>.001f)rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,localHeight);
    }
}
