using PowerTools;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TouMarmo.Modules.Cosmetics;

// Render-only player parts. Never instantiate PlayerControl/PlayerPhysics or a
// network object to make a pet. All assets are loaded through the game's cache.
public sealed class MiniMarmoladaNativeModel : IDisposable
{
    public const string HatId = "hat_hl_fubuki", SkinId = "skin_hl_pekora", VisorId = "visor_claws_knife";
    public const string OgSkinId = "skin_Police";
    private const int White = 7, Cyan = 10;
    private readonly bool og;
    private readonly string outfitSkin;
    private readonly SpriteRenderer? ogHead;
    private Vector3 ogHeadOffset;
    private readonly float worldHeight;
    private readonly GameObject root;
    private readonly GameObject reactionRig;
    private readonly MiniMarmoladaReactionClips reactions;
    private MiniMarmoladaTears? tears;
    private MiniMarmoladaSeatedPose? seated;
    private readonly CosmeticsLayer cosmetics;
    private readonly SpriteRenderer body;
    private readonly SpriteAnim animator;
    private readonly AnimationClip run, idle;
    private readonly Material bodyMaterial;
    private readonly SpriteRenderer[] renderers;
    private readonly Sprite?[]? lastOgSprites;
    private readonly SpriteRenderer reference;
    private readonly SpriteAnimNodeSync[] attachmentNodes;
    private readonly MiniMarmoladaGait gait = new();
    private float baseline;
    private readonly float started = Time.time;
    private bool ready, disposed, loadWarning;
    private bool? running, facing;

    public static bool Available => CanCreate(null);

    public static bool CanCreate(PlayerControl? owner)
    {
        if (!AmongUsClient.Instance || !AmongUsClient.Instance.PlayerPrefab || !HatManager.Instance) return false;
        var source = owner ? owner! : AmongUsClient.Instance.PlayerPrefab;
        var physics = source.MyPhysics ? source.MyPhysics : source.GetComponent<PlayerPhysics>();
        var animations = physics && physics!.Animations ? physics.Animations : source.GetComponentsInChildren<PlayerAnimations>(true).FirstOrDefault();
        var prefab = AmongUsClient.Instance.PlayerPrefab;
        return source.cosmetics && animations && animations!.animationGroups != null && animations.animationGroups.Count > 0 &&
            (prefab.cosmetics || prefab.GetComponentsInChildren<CosmeticsLayer>(true).Any());
    }

    public MiniMarmoladaNativeModel(Transform parent, SpriteRenderer reference, PlayerControl? owner = null, bool og = false)
    {
        this.reference = reference;
        this.og = og;
        outfitSkin = og ? OgSkinId : SkinId;
        worldHeight = og ? MiniMarmoladaLayout.OgWorldHeight : MiniMarmoladaLayout.WorldHeight;
        // PlayerPrefab is an asset: cached MyPhysics/Animations fields need not
        // be populated. Use the actual player's initialized animation group.
        var source = owner ? owner! : AmongUsClient.Instance.PlayerPrefab;
        var physics = source.MyPhysics ? source.MyPhysics : source.GetComponent<PlayerPhysics>();
        var animations = physics && physics!.Animations ? physics.Animations : source.GetComponentsInChildren<PlayerAnimations>(true).FirstOrDefault();
        if (!animations) throw new InvalidOperationException("Player animation component unavailable.");
        var template = AmongUsClient.Instance.PlayerPrefab;
        var templateCosmetics = template.cosmetics ? template.cosmetics : template.GetComponentsInChildren<CosmeticsLayer>(true).FirstOrDefault();
        if (!templateCosmetics) throw new InvalidOperationException("Player cosmetic template unavailable.");
        PlayerAnimationGroup? group = null;
        for (var i = 0; i < animations!.animationGroups.Count; i++)
        {
            var candidate = animations.animationGroups[i];
            if (candidate != null && candidate.BodyType == PlayerBodyTypes.Normal && candidate.RunAnim && candidate.IdleAnim)
            { group = candidate; break; }
        }
        if (group == null) throw new InvalidOperationException("Normal player idle/run animations are unavailable.");
        run = group.RunAnim; idle = group.IdleAnim;
        var sourceAnimator = group.SpriteAnimator;
        // Normal and Classic are separate body models with separate animators.
        // Select the renderer definition belonging to the SAME Normal group.
        // Prefab caches can be empty until EnsureInitialized, even though its
        // serialized bodySprites collection already contains these definitions.
        PlayerBodySprite? original = null;
        if (source.cosmetics.bodySprites != null)
            foreach (var candidate in source.cosmetics.bodySprites)
                if (candidate.Type == PlayerBodyTypes.Normal) { original = candidate; break; }
        original ??= source.cosmetics.normalBodySprite ?? source.cosmetics.currentBodySprite
            ?? throw new InvalidOperationException("Normal player body definition unavailable.");
        var sourceBody = original.BodySprite;
        if (!sourceAnimator || !sourceBody || !sourceBody!.transform.IsChildOf(sourceAnimator.transform) ||
            sourceAnimator.GetComponentsInChildren<PlayerControl>(true).Length != 0 || sourceAnimator.GetComponentsInChildren<PlayerPhysics>(true).Length != 0 ||
            sourceBody.GetComponent<PlayerControl>() || sourceBody.GetComponent<PlayerPhysics>() ||
            templateCosmetics!.GetComponent<PlayerControl>() || templateCosmetics.GetComponent<PlayerPhysics>() ||
            sourceAnimator.GetComponentsInChildren<PetBehaviour>(true).Length != 0)
            throw new InvalidOperationException("Player visual prefab is not isolated from gameplay components.");

        reactionRig = new GameObject("Mini Marmolada reaction rig");
        reactionRig.layer=parent.gameObject.layer;reactionRig.transform.SetParent(parent,false);
        reactions=new MiniMarmoladaReactionClips();
        root = new GameObject("Mini Marmolada native player model");
        root.layer = parent.gameObject.layer; root.transform.SetParent(reactionRig.transform, false);
        try
        {
            // Preserve the animator's original subtree and binding paths, even
            // when the body renderer is a child rather than its own GameObject.
            animator = Object.Instantiate(sourceAnimator, root.transform, false);
            CopyPose(source.transform, sourceAnimator.transform, animator.transform);
            animator.gameObject.SetActive(true);
            body = Resolve<SpriteRenderer>(animator.transform, RelativePath(sourceAnimator.transform, sourceBody!.transform));
            bodyMaterial = new Material(HatManager.Instance.PlayerMaterial);
            body.sharedMaterial = bodyMaterial;
            var nodes = animator.GetComponent<SpriteAnimNodes>() ?? body.GetComponent<SpriteAnimNodes>() ?? animator.gameObject.AddComponent<SpriteAnimNodes>();
            nodes.m_spriteRenderer = body;

            cosmetics = Object.Instantiate(templateCosmetics!, root.transform, false);
            CopyPose(template.transform, templateCosmetics!.transform, cosmetics.transform);
            cosmetics.gameObject.SetActive(true);
            var modelBody = new PlayerBodySprite
            {
                BodySprite = body, Type = PlayerBodyTypes.Normal, LongModeParts = new SpriteRenderer[0],
                normalCosmeticOffset = original.normalCosmeticOffset, flippedCosmeticOffset = original.flippedCosmeticOffset
            };
            cosmetics.currentBodySprite = cosmetics.normalBodySprite = modelBody;
            cosmetics.bodySprites = new Il2CppSystem.Collections.Generic.List<PlayerBodySprite>();
            cosmetics.bodySprites.Add(modelBody);
            cosmetics.bodyType = PlayerBodyTypes.Normal;
            cosmetics.initialized = true;
            cosmetics.currentPet = null;
            cosmetics.petAsset = null;
            cosmetics.petParent = root.transform;
            cosmetics.hat.Parent = body;
            attachmentNodes = cosmetics.GetComponentsInChildren<SpriteAnimNodeSync>(true);
            foreach (var sync in attachmentNodes)
            {
                sync.Parent = nodes; sync.ParentRenderer = body;
                sync.normalOffset = original.normalCosmeticOffset; sync.flipOffset = original.flippedCosmeticOffset;
            }
            cosmetics.SetMaskType(PlayerMaterial.MaskType.None);
            int color = og ? Cyan : White;
            cosmetics.SetColor(color);
            // The original hat/visor provide native attachment nodes. OG
            // draws its own illustrated head on the same animated hat node.
            cosmetics.SetHat(HatId, color);
            cosmetics.SetVisor(VisorId, color);
            cosmetics.SetSkin(outfitSkin, color, null);
            cosmetics.ToggleName(false); cosmetics.TogglePet(false);
            if (cosmetics.colorBlindText) cosmetics.colorBlindText.gameObject.SetActive(false);
            if (cosmetics.nameText) cosmetics.nameText.gameObject.SetActive(false);
            PlayerMaterial.SetColors(color, body);
            if (og)
            {
                var art = new GameObject("OG Marmolada native head");
                art.layer = root.layer;
                art.transform.SetParent(cosmetics.hat.FrontLayer.transform, false);
                ogHead = art.AddComponent<SpriteRenderer>();
                ogHead.sprite = OgMarmoladaAssets.Head;
                ogHead.sharedMaterial = cosmetics.hat.FrontLayer.sharedMaterial;
                ogHead.color = Color.white;
                renderers = new[] { body, cosmetics.skin.layer, ogHead };
                lastOgSprites = new Sprite?[renderers.Length];
            }
            else renderers = new[] { body, cosmetics.skin.layer, cosmetics.hat.FrontLayer, cosmetics.hat.BackLayer, cosmetics.visor.Image };
            // A player visual subtree may also contain its own shadow or other
            // body variants. The pet already has a native shadow; never draw both.
            foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
                if (!renderers.Contains(renderer)) renderer.enabled = false;
            foreach (var renderer in renderers)
            {
                if (!renderer) continue;
                // Inactive player body variants/cosmetic containers are not
                // activated by PlayerAnimations in this render-only clone.
                for (var item = renderer.transform; item && item != root.transform; item = item.parent)
                    item.gameObject.SetActive(true);
                renderer.gameObject.layer = root.layer;
                renderer.sortingLayerID = reference.sortingLayerID;
                renderer.sortingOrder = reference.sortingOrder;
                renderer.maskInteraction = reference.maskInteraction;
                renderer.enabled = false;
            }
            // All OG parts stay in the native pet sorting order. Raising the
            // custom head above that order also raises it above map obstacles.
            PrepareAnimator(animator);
            PrepareAnimator(cosmetics.skin.animator);
            animator.Play(idle);
            tears=new MiniMarmoladaTears(root.transform,reference,og?0:1);
            seated=new MiniMarmoladaSeatedPose(root.transform,body,cosmetics,worldHeight,og);
        }
        catch
        {
            if (bodyMaterial) Object.Destroy(bodyMaterial);
            seated?.Dispose();tears?.Dispose();Object.Destroy(reactionRig); throw;
        }
    }

    private static void PrepareAnimator(SpriteAnim animation)
    {
        // PlayerAnimations normally activates the selected body's Animator.
        // A render-only pet has no PlayerAnimations component to do that.
        animation.gameObject.SetActive(true);
        animation.enabled = true;
        animation.Initialize();
        animation.Resume();
        animation.SetSpeed(1f);
        var unityAnimator = animation.GetComponent<Animator>();
        if (!unityAnimator) throw new InvalidOperationException("Native player visual has no Animator.");
        unityAnimator!.enabled = true;
        unityAnimator.speed = 1f;
        unityAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    }

    private static void SampleAnimator(SpriteAnim animation, AnimationClip clip, float phase)
    {
        // Sample actual sprite/node curves, independently of the cloned
        // AnimatorOverrideController. SetNormalizedTime + Animator.Update(0)
        // was not a guarantee that the bound sprite pose was evaluated.
        if (animation.m_animator) animation.m_animator.enabled = false;
        clip.SampleAnimation(animation.gameObject, phase * clip.length);
    }

    private static string RelativePath(Transform root, Transform child)
    {
        var path = new Stack<string>();
        for (var item = child; item != root; item = item.parent)
        {
            if (!item) throw new InvalidOperationException("Player renderer lies outside its native animator.");
            path.Push(item.name);
        }
        return string.Join("/", path);
    }

    private static T Resolve<T>(Transform root, string path) where T : Component =>
        (path.Length == 0 ? root : root.Find(path))?.GetComponent<T>()
        ?? throw new InvalidOperationException("Missing cloned player part: " + typeof(T).Name);

    private static void CopyPose(Transform sourceRoot, Transform source, Transform target)
    {
        target.localPosition = sourceRoot.InverseTransformPoint(source.position);
        var a = source.lossyScale; var b = sourceRoot.lossyScale;
        target.localScale = new Vector3(a.x / Mathf.Max(.001f, Mathf.Abs(b.x)), a.y / Mathf.Max(.001f, Mathf.Abs(b.y)), 1);
    }

    public bool Tick(PlayerControl owner, bool moving, bool flip, bool visible, float alpha,
        MiniMarmoladaReaction reaction=MiniMarmoladaReaction.None,float reactionTime=0)
    {
        if (disposed || !root) return false;
        if (ready && !visible)
        {
            foreach (var renderer in renderers)
            {
                if (!renderer) continue;
                if (renderer.enabled) renderer.enabled = false;
                if (og && !renderer.forceRenderingOff) renderer.forceRenderingOff = true;
            }
            seated?.Apply(0f, false, flip);
            tears?.Tick(Vector3.zero, flip, false, 0f, alpha);
            return true;
        }
        // Clear the last visual pose before sampling native attachment nodes.
        reactionRig.transform.localPosition=Vector3.zero;
        reactionRig.transform.localRotation=Quaternion.identity;
        reactionRig.transform.localScale=Vector3.one;
        seated?.ResetHead();
        if (!ready)
        {
            ready = cosmetics.skin.IsLoaded && cosmetics.hat.IsLoaded && cosmetics.visor.IsLoaded &&
                cosmetics.skin.data && cosmetics.skin.data.ProdId == outfitSkin && cosmetics.hat.Hat && cosmetics.hat.Hat.ProdId == HatId &&
                cosmetics.visor.visorData && cosmetics.visor.visorData.ProdId == VisorId;
            ready = ready && body.sprite && cosmetics.skin.layer.sprite && cosmetics.hat.FrontLayer.sprite && cosmetics.visor.Image.sprite;
            if (ready)
            {
                if (ogHead) FitOgHead();
                if (lastOgSprites != null)
                    for (int i = 0; i < renderers.Length; i++) lastOgSprites[i] = renderers[i].sprite;
                // Fit the WHOLE outfit (including ears) to the established pet size,
                // once, using idle. Run poses must retain that same scale/baseline.
                var min = float.MaxValue; var max = float.MinValue;
                foreach (var renderer in renderers)
                    if (renderer && renderer.sprite) { min = Mathf.Min(min, renderer.bounds.min.y); max = Mathf.Max(max, renderer.bounds.max.y); }
                var scale = worldHeight / Mathf.Max(.01f, max - min);
                var parentScale = Mathf.Max(.001f, Mathf.Abs(root.transform.parent.lossyScale.y));
                root.transform.localScale = Vector3.one * scale;
                // Bounds were measured in world space with local scale one.
                baseline = -(min - root.transform.position.y) / parentScale * scale;
            }
            else if (!loadWarning && Time.time - started > 10)
            { loadWarning = true; Warning("Mini Marmolada native outfit is not ready; keeping its preview visible."); }
        }
        foreach (var renderer in renderers) if (renderer) renderer.enabled = ready && visible;
        if (!ready) return false;

        var alignment = reference.transform.localPosition;
        root.transform.localPosition = new Vector3(alignment.x, baseline + alignment.y, alignment.z - .001f);
        var turn = facing != flip;
        if (turn)
        {
            cosmetics.SetFlipXWithoutPet(flip); body.flipX = flip; facing = flip;
            if (ogHead)
            {
                ogHead!.flipX = !flip;
                ogHead.transform.localPosition = new Vector3(flip ? -ogHeadOffset.x : ogHeadOffset.x, ogHeadOffset.y, ogHeadOffset.z);
            }
        }
        var source = owner.MyPhysics ? owner.MyPhysics.Animations : null;
        var sourceAnimator = source ? source!.group?.SpriteAnimator : null;
        bool sourceAnimatorReady = sourceAnimator;
        var ownerSkin = owner.cosmetics ? owner.cosmetics.skin : null;
        var ownerSkinAnimator = ownerSkin && ownerSkin!.IsLoaded && ownerSkin.data ? ownerSkin.animator : null;
        var ownerSkinClip = ownerSkinAnimator ? ownerSkinAnimator!.GetCurrentAnimation() : null;
        // A visible native outfit may run while the underlying body animator
        // is culled. OG copies the phase of any running outfit, including left clips.
        var outfitRunning = ownerSkinAnimator && (og || ownerSkin!.data.ProdId == outfitSkin) &&
            (ownerSkin!.IsPlayingRunAnim() || ownerSkin.skin && ownerSkin.skin.RunLeftAnim && ownerSkinClip == ownerSkin.skin.RunLeftAnim);
        var sourceRunning = (sourceAnimatorReady && source!.IsPlayingRunAnimation()) || outfitRunning;
        var walk = reaction==MiniMarmoladaReaction.None && (moving || sourceRunning);
        var clip = walk ? run : idle;
        if (animator.GetCurrentAnimation() != clip) animator.Play(clip);
        if (running != walk || turn || !cosmetics.skin.animator.GetCurrentAnimation())
        {
            // Cosmetic assets can finish loading after the render-only clone.
            PrepareAnimator(cosmetics.skin.animator);
            if (walk) cosmetics.AnimateSkinRun(); else cosmetics.AnimateSkinIdle();
            running = walk;
        }
        var skin = cosmetics.skin.skin;
        var skinClip = skin
            ? (walk ? (flip && skin.RunLeftAnim ? skin.RunLeftAnim : skin.RunAnim)
                    : (flip && skin.IdleLeftAnim ? skin.IdleLeftAnim : skin.IdleAnim))
            : null;
        var sourcePhase = sourceAnimatorReady ? sourceAnimator!.GetNormalisedTime() : 0f;
        // A visible outfit gives a reliable advancing phase even if the body is culled.
        if (outfitRunning)
        {
            sourceRunning = true;
            sourcePhase = ownerSkinAnimator!.GetNormalisedTime();
        }
        var phase = gait.Sample(Time.time, walk, skinClip ? skinClip!.length : clip.length, sourceRunning, sourcePhase);
        SampleAnimator(animator, clip, phase);
        if (skinClip) SampleAnimator(cosmetics.skin.animator, skinClip!, phase);
        // Body curves include the hat/visor attachment nodes. Apply them after
        // sampling, independent of Unity's order of LateUpdate callbacks.
        foreach (var sync in attachmentNodes) if (sync) sync.LateUpdate();
        for (int i = 0; i < renderers.Length; i++)
        {
            var renderer = renderers[i];
            if (!renderer) continue;
            if (lastOgSprites != null)
            {
                // Native idle/run sampling can touch renderer flags. OG's
                // body, Police outfit and head are three required visual
                // parts: retain the last valid sprite on a missing frame.
                if (renderer.sprite) lastOgSprites[i] = renderer.sprite;
                else if (lastOgSprites[i]) renderer.sprite = lastOgSprites[i];
                if (visible && !renderer.gameObject.activeInHierarchy)
                    for (var item = renderer.transform; item && item != root.transform; item = item.parent)
                        if (!item.gameObject.activeSelf) item.gameObject.SetActive(true);
                renderer.enabled = visible;
                renderer.forceRenderingOff = !visible;
            }
            else if (!visible) renderer.enabled = false;
            var color = renderer.color;
            if (color.a != alpha)
            {
                color.a = alpha;
                renderer.color = color;
            }
        }
        if (og)
        {
            // Keep the native attachment nodes alive but draw only OG's head.
            // Do this after sampling/reactivation so the hidden hat cannot flash.
            cosmetics.hat.FrontLayer.enabled = false;
            cosmetics.hat.BackLayer.enabled = false;
            cosmetics.visor.Image.enabled = false;
        }
        var pose=reactions.Sample(reaction,reactionTime);
        seated?.Apply(pose.x,visible,flip,reactions.ToeLift);
        var head = ogHead ? ogHead! : cosmetics.hat.FrontLayer;
        seated?.AnimateHead(flip?-pose.y:pose.y,head);

        if (tears != null)
        {
            var showTear = visible && reaction == MiniMarmoladaReaction.Sad;
            var eye = showTear
                ? (og ? MiniMarmoladaAnatomy.OgEye(head) : MiniMarmoladaAnatomy.Eye(head))
                : Vector3.zero;
            tears.Tick(eye, flip, showTear, reactionTime, alpha);
        }
        return true;
    }

    private void FitOgHead()
    {
        // Align the head once in the neutral, right-facing native idle pose.
        // Subsequent movement comes entirely from its native hat attachment.
        cosmetics.SetFlipXWithoutPet(false);
        body.flipX = false;
        SampleAnimator(animator, idle, 0);
        foreach (var sync in attachmentNodes) if (sync) sync.LateUpdate();
        var art = ogHead!;
        // Use the loaded native hat material rather than the unlit preview shader.
        art.sharedMaterial = cosmetics.hat.FrontLayer.sharedMaterial;
        art.sortingOrder = reference.sortingOrder;
        art.flipX = true; // the transparent reference faces left
        var bodyBounds = body.bounds;
        var hatBounds = cosmetics.hat.FrontLayer.bounds;
        float bottom = bodyBounds.min.y + bodyBounds.size.y * .55f;
        float top = Math.Clamp(hatBounds.max.y, bottom + bodyBounds.size.y * .78f, bottom + bodyBounds.size.y * .85f);
        float height = Mathf.Max(.01f, top - bottom);
        var parent = art.transform.parent;
        var parentScale = parent.lossyScale;
        float scale = height / Mathf.Max(.001f, art.sprite.bounds.size.y);
        art.transform.localScale = new Vector3(scale / Mathf.Max(.001f, Mathf.Abs(parentScale.x)),
            scale / Mathf.Max(.001f, Mathf.Abs(parentScale.y)), 1);
        var center = new Vector3(bodyBounds.center.x + bodyBounds.size.x * .07f,
            bottom + height * .5f, hatBounds.center.z - .01f);
        ogHeadOffset = parent.InverseTransformPoint(center);
        art.transform.localPosition = ogHeadOffset;
    }

    public bool TryHeadContact(out Vector3 world)
    {
        world=Vector3.zero;
        if (disposed || !ready) return false;
        var head = ogHead ? ogHead! : cosmetics.hat.FrontLayer;
        if (!head || !head.sprite) return false;
        world = og ? MiniMarmoladaAnatomy.OgForehead(head) : MiniMarmoladaAnatomy.Forehead(head);
        return true;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        if (bodyMaterial) Object.Destroy(bodyMaterial);
        
        seated?.Dispose();
        tears?.Dispose();
        if (reactionRig) Object.Destroy(reactionRig);
    }
}
