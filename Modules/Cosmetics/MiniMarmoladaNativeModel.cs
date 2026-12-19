using PowerTools;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TouMarmo.Modules.Cosmetics;

// Render-only player parts. Never instantiate PlayerControl/PlayerPhysics or a
// network object to make a pet. All assets are loaded through the game's cache.
public sealed class MiniMarmoladaNativeModel : IDisposable
{
    public const string HatId = "hat_hl_fubuki", SkinId = "skin_hl_pekora", VisorId = "visor_claws_knife";
    private const int White = 7;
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

    public MiniMarmoladaNativeModel(Transform parent, SpriteRenderer reference, PlayerControl? owner = null)
    {
        this.reference = reference;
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
            cosmetics.SetColor(White);
            cosmetics.SetHat(HatId, White);
            cosmetics.SetVisor(VisorId, White);
            cosmetics.SetSkin(SkinId, White, null);
            cosmetics.ToggleName(false); cosmetics.TogglePet(false);
            if (cosmetics.colorBlindText) cosmetics.colorBlindText.gameObject.SetActive(false);
            if (cosmetics.nameText) cosmetics.nameText.gameObject.SetActive(false);
            PlayerMaterial.SetColors(White, body);
            renderers = new[] { body, cosmetics.skin.layer, cosmetics.hat.FrontLayer, cosmetics.hat.BackLayer, cosmetics.visor.Image };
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
            PrepareAnimator(animator);
            PrepareAnimator(cosmetics.skin.animator);
            animator.Play(idle);
            tears=new MiniMarmoladaTears(root.transform,reference);
            seated=new MiniMarmoladaSeatedPose(root.transform,body,cosmetics);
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
        // Clear the last visual pose before sampling native attachment nodes.
        reactionRig.transform.localPosition=Vector3.zero;
        reactionRig.transform.localRotation=Quaternion.identity;
        reactionRig.transform.localScale=Vector3.one;
        seated?.ResetHead();
        if (!ready)
        {
            ready = cosmetics.skin.IsLoaded && cosmetics.hat.IsLoaded && cosmetics.visor.IsLoaded &&
                cosmetics.skin.data && cosmetics.skin.data.ProdId == SkinId && cosmetics.hat.Hat && cosmetics.hat.Hat.ProdId == HatId &&
                cosmetics.visor.visorData && cosmetics.visor.visorData.ProdId == VisorId;
            ready = ready && body.sprite && cosmetics.skin.layer.sprite && cosmetics.hat.FrontLayer.sprite && cosmetics.visor.Image.sprite;
            if (ready)
            {
                // Fit the WHOLE outfit (including ears) to the established pet size,
                // once, using idle. Run poses must retain that same scale/baseline.
                var min = float.MaxValue; var max = float.MinValue;
                foreach (var renderer in renderers)
                    if (renderer && renderer.sprite) { min = Mathf.Min(min, renderer.bounds.min.y); max = Mathf.Max(max, renderer.bounds.max.y); }
                var scale = MiniMarmoladaLayout.WorldHeight / Mathf.Max(.01f, max - min);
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
        if (turn) { cosmetics.SetFlipXWithoutPet(flip); body.flipX = flip; facing = flip; }
        var source = owner.MyPhysics ? owner.MyPhysics.Animations : null;
        var sourceAnimatorReady = source && source!.group != null && source.group.SpriteAnimator;
        var ownerSkin = owner.cosmetics ? owner.cosmetics.skin : null;
        var matchingSkinRun = ownerSkin && ownerSkin!.IsLoaded && ownerSkin.data &&
            ownerSkin.data.ProdId == SkinId && ownerSkin.IsPlayingRunAnim();
        var sourceRunning = (sourceAnimatorReady && source!.IsPlayingRunAnimation()) || matchingSkinRun;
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
        var sourcePhase = sourceAnimatorReady ? source!.group.SpriteAnimator.GetNormalisedTime() : 0f;
        // A full-body outfit can animate while the owner's hidden base body is
        // culled. Use that outfit's actual run phase when it matches Marmolada.
        if (matchingSkinRun)
        {
            sourceRunning = true;
            sourcePhase = ownerSkin!.animator.GetNormalisedTime();
        }
        var phase = gait.Sample(Time.time, walk, skinClip ? skinClip!.length : clip.length, sourceRunning, sourcePhase);
        SampleAnimator(animator, clip, phase);
        if (skinClip) SampleAnimator(cosmetics.skin.animator, skinClip!, phase);
        // Body curves include the hat/visor attachment nodes. Apply them after
        // sampling, independent of Unity's order of LateUpdate callbacks.
        foreach (var sync in attachmentNodes) if (sync) sync.LateUpdate();
        foreach (var renderer in renderers)
            if (renderer) { var color = renderer.color; color.a = alpha; renderer.color = color; }
        var pose=reactions.Sample(reaction,reactionTime);
        seated?.Apply(pose.x,visible,flip,reactions.ToeLift);
        seated?.AnimateHead(flip?-pose.y:pose.y,cosmetics.hat.FrontLayer);

        tears?.Tick(MiniMarmoladaAnatomy.Eye(cosmetics.hat.FrontLayer),flip,visible&&reaction==MiniMarmoladaReaction.Sad,reactionTime,alpha);
        return true;
    }

    public bool TryHeadContact(out Vector3 world)
    {
        world=Vector3.zero;
        if(disposed||!ready||!cosmetics.hat.FrontLayer||!cosmetics.hat.FrontLayer.sprite)return false;
        world=MiniMarmoladaAnatomy.Forehead(cosmetics.hat.FrontLayer);return true;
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
