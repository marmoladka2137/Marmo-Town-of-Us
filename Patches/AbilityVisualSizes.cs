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
    private static readonly List<ActionButton> NativeButtons = new();
    private static readonly List<ActionButton> Buttons = new();
    private static readonly HashSet<ActionButton> PracticeButtons = new();
    private static readonly HashSet<ActionButton> SeenButtons = new();
    private static readonly List<(ActionButton Button, Vector3 Position)> VisibleLabels = new();
    private static HudManager? nativeHud;
    private static MeetingHud? nativeMeeting;
    private static float refreshNativeAt;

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
                // Casting Color to Color32 per pixel is an IL2CPP call each time and
                // froze the first lobby frame for seconds on Android. Read it in one call.
                int width=(int)rect.width, height=(int)rect.height, stride=sprite.texture.width;
                var texture=sprite.texture.GetPixels32().AsSpan();
                var pixels=new Color32[width*height];
                for(var y=0;y<height;y++) texture.Slice(((int)rect.y+y)*stride+(int)rect.x,width).CopyTo(pixels.AsSpan(y*width));
                var visible = VisiblePixelExtent(pixels, width, height);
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
    public static void CollectButtons(IEnumerable<CustomActionButton> custom, IEnumerable<ActionButton> native,
        List<ActionButton> result, HashSet<ActionButton> practice, HashSet<ActionButton> seen)
    {
        result.Clear();
        practice.Clear();
        seen.Clear();
        foreach (var item in custom)
        {
            if (item.Button is not { } button) continue;
            if (IsPracticeTool(item.GetType())) practice.Add(button);
            if (seen.Add(button)) result.Add(button);
        }
        foreach (var button in native)
            if (button != null && seen.Add(button)) result.Add(button);
        if (practice.Count != 0) result.RemoveAll(practice.Contains);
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
        var meeting = MeetingHud.Instance;
        if (nativeHud != hud || nativeMeeting != meeting || Time.unscaledTime >= refreshNativeAt)
        {
            nativeHud = hud;
            nativeMeeting = meeting;
            refreshNativeAt = Time.unscaledTime + .25f;
            NativeButtons.Clear();
            foreach (var button in hud.GetComponentsInChildren<ActionButton>(true)) NativeButtons.Add(button);
            if (meeting)
                foreach (var button in meeting.GetComponentsInChildren<ActionButton>(true)) NativeButtons.Add(button);
        }
        // Report is never fitted, so it is a stable original-Mira-sized anchor
        // even when Mira's UI-size setting changes the button parents.
        var report=hud.ReportButton ? hud.ReportButton.graphic : null;
        var diameter=report && report!.sprite ? Mathf.Max(
            report.sprite.bounds.size.x*Mathf.Abs(report.transform.lossyScale.x),
            report.sprite.bounds.size.y*Mathf.Abs(report.transform.lossyScale.y)) : MiraAbilityDiameter;
        if(!MeetingHud.Instance&&report is not null&&report&&hud.ReportButton.buttonLabelText)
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
        CollectButtons(CustomButtonManager.Buttons, NativeButtons, Buttons, PracticeButtons, SeenButtons);
        VisibleLabels.Clear();
        foreach (var button in Buttons)
            if (button && button.gameObject.activeInHierarchy && button.buttonLabelText)
                VisibleLabels.Add((button, button.buttonLabelText.transform.position));
        foreach(var b in Buttons)
        {
            if(b==null || !b) continue;
            if (b.graphic && b.graphic!=report && b.graphic.transform != b.transform) FitGraphic(b.graphic,diameter);
            CooldownVisualStyle.Apply(b.cooldownTimerText, sample, cooldownFontSize * CooldownTextScale, worldScale);
            CooldownTextBounds.Fit(b.cooldownTimerText,b.graphic,hud.UICamera,diameter);
            if (b.buttonLabelText && b.gameObject.activeInHierarchy)
            {
                var space=new Vector2(diameter*.92f,diameter*.48f);
                var position=b.buttonLabelText.transform.position;
                foreach(var other in VisibleLabels)
                {
                    if(other.Button==b)continue;
                    var delta=other.Position-position;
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
