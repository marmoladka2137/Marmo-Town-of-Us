using UnityEngine;

namespace TouMarmo.Modules.Cosmetics;

public static class MiniMarmoladaShadow
{
    public const float Width = .32f, Height = .075f;
    public static void Align(PetBehaviour pet, SpriteRenderer artwork, float size=1f)
    {
        var primary = true;
        foreach (var shadow in pet.shadows)
        {
            if (!shadow || !shadow.sprite) continue;
            // Keep the native shadow renderer/visibility list, but only one oval.
            // Do not let a second template shadow draw under the new model.
            if (!primary) { shadow.enabled = false; continue; }
            primary = false;
            var parent = shadow.transform.parent;
            if (!parent || shadow.transform == pet.transform) continue;
            var scale = parent.lossyScale;
            var bounds = shadow.sprite.bounds;
            shadow.transform.localScale = new Vector3(
                Width * size / Mathf.Max(.001f, bounds.size.x * Mathf.Abs(scale.x)),
                Height * size / Mathf.Max(.001f, bounds.size.y * Mathf.Abs(scale.y)), 1f);
            // Artwork/model use a trailing offset; the original pet shadow did
            // not, leaving it beside the feet (and far too large for this model).
            var position = parent.InverseTransformPoint(artwork.transform.position);
            var center = bounds.center;
            shadow.transform.localPosition = new Vector3(
                position.x - center.x * shadow.transform.localScale.x,
                position.y - center.y * shadow.transform.localScale.y,
                shadow.transform.localPosition.z);
        }
    }
}
