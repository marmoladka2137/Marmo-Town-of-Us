using HarmonyLib;
using MiraAPI.Hud;
using UnityEngine;
namespace TouMarmo.Patches;

// Presentation only: never write Timer, Cooldown, UsesLeft or effect duration.
[HarmonyPatch(typeof(HudManager),nameof(HudManager.Update))]
public static class AbilityVisualSizes
{
    private static ActionButton? typographyReference;
    private static float cooldownFontSize, labelFontSize;
    private static Vector3 cooldownLocalScale, labelLocalScale;
    public const float CooldownTextScale = 1.30f * .92f * 1.10f;
    // MiraAPI clones HudManager.AbilityButton without changing its typography.
    // Capture before TMP can shrink the inactive custom Fix button's digits.
    public static void CaptureNative(HudManager hud)
    {
        var reference=hud.AbilityButton;
        if(!reference || !reference.cooldownTimerText || !reference.buttonLabelText) return;
        var sample=reference.cooldownTimerText;
        cooldownFontSize=sample.fontSize;
        cooldownLocalScale=sample.transform.localScale;
        labelFontSize=reference.buttonLabelText.fontSize;
        labelLocalScale=reference.buttonLabelText.transform.localScale;
        typographyReference=reference;
        CooldownTextBounds.Clear();
    }
    // Fallback only; live HUD fitting uses the unmodified native Report graphic.
    public const float MiraAbilityDiameter = 1.10f;
    private static readonly Dictionary<int, float> VisibleExtents = new();

    public static int VisiblePixelExtent(Color32[] pixels, int width, int height)
    {
        if (width <= 0 || height <= 0 || pixels.Length != (long)width * height) return 0;
        var left = width; var right = -1; var bottom = height; var top = -1;
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            if (pixels[y * width + x].a <= 32) continue;
            left = Math.Min(left, x); right = Math.Max(right, x);
            bottom = Math.Min(bottom, y); top = Math.Max(top, y);
        }
        return right < left ? 0 : Math.Max(right - left + 1, top - bottom + 1);
    }

    public static void FitGraphic(SpriteRenderer? graphic,float worldDiameter=MiraAbilityDiameter)
    {
        if (!graphic || !graphic!.sprite) return;
        var sprite = graphic.sprite;
        if (!sprite.texture || !float.IsFinite(worldDiameter) || worldDiameter<=0) return;
        var id = sprite.GetInstanceID();
        if (!VisibleExtents.TryGetValue(id, out var extent))
        {
            extent = Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y);
            // A native atlas contains other icons too; its mesh bounds provide
            // the sprite's extent. Read only MTOU's standalone resource textures.
            if (sprite.texture.isReadable && sprite.texture.name.StartsWith("TouMarmo.Resources.", StringComparison.Ordinal))
            {
                var rect=sprite.rect;
                var pixels = sprite.texture.GetPixels((int)rect.x,(int)rect.y,(int)rect.width,(int)rect.height).ToArray().Select(c=>(Color32)c).ToArray();
                var visible = VisiblePixelExtent(pixels, (int)rect.width, (int)rect.height);
                if (visible > 0 && sprite.pixelsPerUnit > 0) extent = visible / sprite.pixelsPerUnit;
            }
            VisibleExtents[id] = extent;
        }
        if (extent <= .001f) return;
        graphic.drawMode = SpriteDrawMode.Simple;
        var parent=graphic.transform.parent;
        var inherited=parent ? parent!.lossyScale : Vector3.one;
        if(Mathf.Abs(inherited.x)<=.001f || Mathf.Abs(inherited.y)<=.001f) return;
        var scale=worldDiameter/extent;
        graphic.transform.localScale=new Vector3(scale/Mathf.Abs(inherited.x),scale/Mathf.Abs(inherited.y),1f);
    }
    public static bool IsPracticeTool(Type type) => type.Namespace=="TownOfUs.Buttons.BaseFreeplay";
    public static IEnumerable<ActionButton> SelectButtons(IEnumerable<CustomActionButton> custom,IEnumerable<ActionButton> native)
    {
        var all=custom.ToArray();
        var tools=all.Where(a=>IsPracticeTool(a.GetType()) && a.Button!=null).Select(a=>a.Button!).ToHashSet();
        return all.Select(a=>a.Button).Where(b=>b!=null).Select(b=>b!).Concat(native).Distinct().Where(b=>!tools.Contains(b));
    }
    [HarmonyPostfix,HarmonyPriority(Priority.Last)]
    public static void Postfix()
    {
        var hud=HudManager.Instance;
        if(!hud) return;
        var reference=hud!.AbilityButton;
        if (reference==null || !reference || !reference.cooldownTimerText || !reference.buttonLabelText) return;
        var sample=reference.cooldownTimerText;
        var label=reference.buttonLabelText;
        if (typographyReference != reference) CaptureNative(hud);
        var worldScale=Vector3.Scale(cooldownLocalScale, sample.transform.parent ? sample.transform.parent.lossyScale : Vector3.one);
        var labelWorldScale=Vector3.Scale(labelLocalScale, label.transform.parent ? label.transform.parent.lossyScale : Vector3.one);
        var native=hud ? hud.GetComponentsInChildren<ActionButton>(true).ToArray() : Array.Empty<ActionButton>();
        // Report is never fitted, so it is a stable original-Mira-sized anchor
        // even when Mira's UI-size setting changes the button parents.
        var report=hud.ReportButton ? hud.ReportButton.graphic : null;
        var diameter=report && report!.sprite ? Mathf.Max(
            report.sprite.bounds.size.x*Mathf.Abs(report.transform.lossyScale.x),
            report.sprite.bounds.size.y*Mathf.Abs(report.transform.lossyScale.y)) : MiraAbilityDiameter;
        if(!MeetingHud.Instance&&report&&hud.ReportButton.buttonLabelText)
        {
            var graphicOffset=report.transform.position-hud.ReportButton.transform.position;
            var labelOffset=hud.ReportButton.buttonLabelText.transform.position-hud.ReportButton.transform.position;
            foreach(var custom in CustomButtonManager.Buttons)
            {
                var button=custom.Button;
                if(!button||!button!.graphic||!button.buttonLabelText)continue;
                var center=button.transform.position;
                var graphicPosition=center+graphicOffset;
                graphicPosition.z=button.graphic.transform.position.z;
                if(button.graphic.transform!=button.transform)button.graphic.transform.position=graphicPosition;
                var labelPosition=center+labelOffset;
                labelPosition.z=button.buttonLabelText.transform.position.z;
                button.buttonLabelText.transform.position=labelPosition;
                if(button.cooldownTimerText)
                {
                    var number=graphicPosition;number.z=button.cooldownTimerText.transform.position.z;
                    button.cooldownTimerText.transform.position=number;
                }
            }
        }
        if (MeetingHud.Instance)
            native = native.Concat(MeetingHud.Instance.GetComponentsInChildren<ActionButton>(true)).ToArray();
        var buttons=SelectButtons(CustomButtonManager.Buttons,native).ToArray();
        var visible=buttons.Where(b=>b && b.gameObject.activeInHierarchy && b.buttonLabelText).ToArray();
        foreach(var b in buttons)
        {
            if(b==null || !b) continue;
            if (b.graphic && b.graphic!=report && b.graphic.transform != b.transform) FitGraphic(b.graphic,diameter);
            CooldownVisualStyle.Apply(b.cooldownTimerText, sample, cooldownFontSize * CooldownTextScale, worldScale);
            CooldownTextBounds.Fit(b.cooldownTimerText,b.graphic,hud.UICamera,diameter);
            if (b.buttonLabelText && b.gameObject.activeInHierarchy)
            {
                var space=new Vector2(diameter*.92f,diameter*.48f);
                var position=b.buttonLabelText.transform.position;
                foreach(var other in visible)
                {
                    if(other==b)continue;
                    var delta=other.buttonLabelText.transform.position-position;
                    space=AbilityLabelVisualStyle.ConstrainSpace(space,diameter,new Vector2(delta.x,delta.y));
                }
                AbilityLabelVisualStyle.Apply(b.buttonLabelText,label,labelFontSize,labelWorldScale,space.x,space.y);
            }
        }
    }
}

[HarmonyPatch(typeof(HudManager),nameof(HudManager.Start))]
public static class NativeAbilityTypographyCapture
{
    [HarmonyPostfix,HarmonyPriority(Priority.First)]
    public static void Postfix(HudManager __instance)=>AbilityVisualSizes.CaptureNative(__instance);
}
