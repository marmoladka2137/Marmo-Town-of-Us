using HarmonyLib;
using UnityEngine;

namespace TouMarmo.Modules.Cosmetics;

// Fit the cutout over most of the native character while retaining the body,
// skin and visor beneath it. The cutout faces opposite to its original image.
[HarmonyPatch]
internal static class FullBodyHeadVisual
{
    private sealed class State(CosmeticsLayer? cosmetics)
    {
        internal readonly CosmeticsLayer? Cosmetics = cosmetics;
        private SpriteRenderer? front;
        private Vector3 previousPosition, previousScale, appliedPosition, appliedScale;
        private bool positioned, previousFlip, appliedFlip;

        internal void RestorePose()
        {
            if (!positioned) return;
            if (front)
            {
                var transform = front!.transform;
                // Do not overwrite another animation's change between updates.
                if (transform.localPosition == appliedPosition) transform.localPosition = previousPosition;
                if (transform.localScale == appliedScale) transform.localScale = previousScale;
                if (front.flipX == appliedFlip) front.flipX = previousFlip;
            }
            positioned = false;
        }

        internal void Apply(SpriteRenderer image, SpriteRenderer source)
        {
            front = image;
            previousFlip = image.flipX;
            image.flipX = !source.flipX;
            appliedFlip = image.flipX;
            var transform = image.transform;
            previousPosition = transform.localPosition;
            previousScale = transform.localScale;
            float factor = HeadHatLayout.BodyScale(source.bounds.size.y, image.bounds.size.y);
            transform.localScale = new Vector3(previousScale.x * factor, previousScale.y * factor, previousScale.z);
            transform.position += Vector3.up * HeadHatLayout.FeetOffset(source.bounds.min.y, image.bounds.min.y);
            appliedPosition = transform.localPosition;
            appliedScale = transform.localScale;
            positioned = true;
        }

        internal void Restore()
        {
            RestorePose();

        }
    }

    private static readonly Dictionary<int, State> active = [];

    private static void Release(HatParent hat)
    {
        if (active.Remove(hat.GetInstanceID(), out var state)) state.Restore();
    }

    [HarmonyPrefix, HarmonyPatch(typeof(HatParent), nameof(HatParent.LateUpdate))]
    private static void BeforeLateUpdate(HatParent __instance)
    {
        if (active.Count > 0 && active.TryGetValue(__instance.GetInstanceID(), out var state))
            state.RestorePose();
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HatParent), nameof(HatParent.LateUpdate))]
    private static void AfterLateUpdate(HatParent __instance)
    {
        var hat = __instance.Hat;
        var image = __instance.FrontLayer;
        if (!hat || hat.ProductId != HeadHatLayout.FullBodyProductId ||
            !image || !image.sprite || image.sprite.name != "Kopie sobie" ||
            !image.enabled || image.forceRenderingOff || !image.gameObject.activeInHierarchy)
        {
            if (active.Count > 0) Release(__instance);
            return;
        }

        int id = __instance.GetInstanceID();
        if (!active.TryGetValue(id, out var state))
        {
            var cosmetics = __instance.GetComponentInParent<CosmeticsLayer>();
            if (!cosmetics)
            {
                var player = __instance.GetComponentInParent<PlayerControl>();
                if (player) cosmetics = player!.cosmetics;
            }
            if (!cosmetics)
            {
                var preview = __instance.GetComponentInParent<PoolablePlayer>();
                if (preview) cosmetics = preview!.cosmetics;
            }
            state = new State(cosmetics);
            active.Add(id, state);
        }
        var body = state.Cosmetics ? state.Cosmetics!.currentBodySprite?.BodySprite : null;
        if (!body) body = __instance.Parent;
        if (!body || !body!.sprite || !body.enabled || !body.gameObject.activeInHierarchy || body.transform == image.transform)
        {
            Release(__instance);
            return;
        }

        state.Apply(image, body);
    }

    [HarmonyPrefix, HarmonyPatch(typeof(HatParent), nameof(HatParent.SetHat), typeof(HatData), typeof(int))]
    private static void BeforeSetHat(HatParent __instance, HatData __0)
    {
        if (active.Count > 0 && (!__0 || __0.ProductId != HeadHatLayout.FullBodyProductId))
            Release(__instance);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(CosmeticsLayer), nameof(CosmeticsLayer.SetHatVisorVisible))]
    private static void HatVisibilityChanged(CosmeticsLayer __instance, bool __0)
    {
        if (!__0 && active.Count > 0 && __instance.hat) Release(__instance.hat);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(CosmeticsLayer), nameof(CosmeticsLayer.SetBodyCosmeticsVisible))]
    private static void BodyVisibilityChanged(CosmeticsLayer __instance, bool __0)
    {
        if (!__0 && active.Count > 0 && __instance.hat) Release(__instance.hat);
    }

    [HarmonyPrefix, HarmonyPatch(typeof(HatParent), nameof(HatParent.OnDestroy))]
    private static void OnDestroy(HatParent __instance)
    {
        if (active.Count > 0) Release(__instance);
    }
}
