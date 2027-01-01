using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using Reactor.Utilities.Extensions;
using TownOfUs.Networking;
using TownOfUs.Options.Maps;
using UnityEngine;
using Object=UnityEngine.Object;
namespace TouMarmo.Modules.Western;

public static class WesternRuntime
{
    public const float Fuse=7;
    private static readonly Dictionary<byte,float> aims=new(),ready=new();
    public static void ReduceCooldown(byte player, float seconds)
    {
        if (ready.TryGetValue(player, out var end) && end > Time.realtimeSinceStartup)
            ready[player] = Math.Max(Time.realtimeSinceStartup, end - Math.Max(0, seconds));
    }
    private readonly record struct FuseState(float End,float Radius);
    private static readonly Dictionary<byte,FuseState> bombs=new();
    internal static float RadiusOverride;
    internal static float ResolveRadius(float configured,float lobby) =>
        float.IsFinite(configured) && configured>0 ? Math.Clamp(configured,.25f,10f) : lobby;
    private static readonly Dictionary<byte,GameObject> circles=new();
    private static readonly Dictionary<byte,AudioSource> sounds=new();
    private static readonly HashSet<byte> spent=new();
    private static readonly Dictionary<byte,HashSet<byte>> explosionVictims=new();
    private static bool firstRound=true;
    private static float aimGrace;
    private static Coroutine? ownerShake;
    private static byte ownerShakeId=255;
    private static PlayerControl? hover;
    private static SelfDestructOptions Options=>OptionGroupSingleton<SelfDestructOptions>.Instance;
    public static bool BypassShield(PlayerControl p)=>p&&explosionVictims.Values.Any(v=>v.Contains(p.PlayerId));
    public static bool ExplosionPair(PlayerControl a,PlayerControl b)=>a&&b&&explosionVictims.TryGetValue(a.PlayerId,out var v)&&v.Contains(b.PlayerId);
    public static bool Aiming(PlayerControl p)=>p&&aims.ContainsKey(p.PlayerId);
    public static float ShootRemaining(PlayerControl p)=>!p?0:Mathf.Max(0,(aims.TryGetValue(p.PlayerId,out var end)?end:ready.GetValueOrDefault(p.PlayerId))-Time.realtimeSinceStartup);
    private static TMPro.TextMeshPro? countdown;
    private static byte countdownOwner=255;
    public static bool Spent(PlayerControl p)=>p && spent.Contains(p.PlayerId);
    private static void ShowFuse(float remaining)
    {
        if (!HudManager.Instance || !HudManager.Instance.KillButton) return;
        if (!countdown)
        {
            countdown=Object.Instantiate(HudManager.Instance.KillButton.cooldownTimerText,HudManager.Instance.transform);
            countdown.name="SelfDestructCountdown";
            countdown.transform.localPosition=new Vector3(0,1.6f,-30);
            countdown.transform.localScale=Vector3.one;
            countdown.rectTransform.sizeDelta=new Vector2(4,1);
            countdown.alignment=TMPro.TextAlignmentOptions.Center;
            countdown.gameObject.SetActive(true);
        }
        var seconds=Mathf.CeilToInt(remaining);
        if (seconds!=lastSecond) countdown!.text=seconds.ToString();
        lastSecond=seconds;
    }
    private static int lastSecond=-1;
    public static float ExplosionRemaining(PlayerControl p)=>p&&bombs.TryGetValue(p.PlayerId,out var end)?Mathf.Max(0,end.End-Time.realtimeSinceStartup):0;
    public static bool CanExplode(PlayerControl p)=>MarmoSession.InRound&&MarmoSession.Alive(p)&&p.HasModifier<SelfDestructModifier>()&&p.IsImpostor()&&!spent.Contains(p.PlayerId)&&!bombs.ContainsKey(p.PlayerId)&&(!firstRound||Options.AllowFirstRound.Value);
    public static float Vision(ShipStatus ship,NetworkedPlayerInfo player)
    {
        float lights=1;
        if(ship.Systems.TryGetValue(SystemTypes.Electrical,out var system)&&system.TryCast<SwitchSystem>() is{} sw)lights=sw.Level;
        return Mathf.Lerp(ship.MinLightRadius,ship.MaxLightRadius,lights)*GameOptionsManager.Instance.currentNormalGameOptions.CrewLightMod*
            TownOfUsMapOptions.GetMapBasedCrewmateVision()*OptionGroupSingleton<CowboyOptions>.Instance.Vision.Value;
    }
    public static bool Visible(PlayerControl source,PlayerControl target)
    {
        if(!MarmoSession.InRound||!MarmoSession.Alive(source)||!MarmoSession.Alive(target)||source==target||source.Data.Role is not CowboyRole||source.inVent||target.inVent||target.IsImpostor()||AllianceCombatRuntime.Blocked(source,target)||!ShipStatus.Instance)return false;
        var renderer=target.cosmetics.currentBodySprite.BodySprite;
        if(!renderer||!renderer.enabled||!renderer.gameObject.activeInHierarchy||renderer.color.a<.1f)return false;
        var distance=Vector2.Distance(source.GetTruePosition(),target.GetTruePosition());
        return distance<=ShipStatus.Instance.CalculateLightRadius(source.Data)&&
            !PhysicsHelpers.AnythingBetween(source.Collider,source.Collider.bounds.center,target.GetTruePosition(),Constants.ShipAndAllObjectsMask,false);
    }
    [MethodRpc(4930,LocalHandling=RpcLocalHandling.Before)] public static void RpcAim(PlayerControl player)
    {
        if(!MarmoSession.IsHost||!MarmoSession.InRound||!MarmoSession.Alive(player)||player.inVent||player.Data.Role is not CowboyRole||Aiming(player)||ShootRemaining(player)>0)return;
        RpcAimState(PlayerControl.LocalPlayer,player.PlayerId,true,OptionGroupSingleton<CowboyOptions>.Instance.ShootDuration.Value);
    }
    [MethodRpc(4931,LocalHandling=RpcLocalHandling.Before)] public static void RpcAimState(PlayerControl host,byte id,bool active,float seconds)
    {
        if(!host||!host.IsHost())return;
        if(active){aims[id]=Time.realtimeSinceStartup+seconds;aimGrace=Time.realtimeSinceStartup+.2f;}
        else{aims.Remove(id);ready[id]=Time.realtimeSinceStartup+seconds;}
    }
    [MethodRpc(4932,LocalHandling=RpcLocalHandling.Before)] public static void RpcShoot(PlayerControl player,byte targetId)
    {
        var target=MarmoSession.Player(targetId);
        if(!MarmoSession.IsHost||!Aiming(player)||ShootRemaining(player)<=0||!target||!Visible(player,target!))return;
        // Consume before requesting the murder: shields and retries cannot grant another shot.
        RpcAimState(PlayerControl.LocalPlayer,player.PlayerId,false,OptionGroupSingleton<CowboyOptions>.Instance.ShootCooldown.Value);
        player.RpcSpecialMurder(target!,MeetingCheck.OutsideMeeting,resetKillTimer:false,teleportMurderer:false,causeOfDeath:"Cowboy");
    }
    [MethodRpc(4933,LocalHandling=RpcLocalHandling.Before)] public static void RpcArm(PlayerControl player)
    {
        if(!MarmoSession.IsHost||!CanExplode(player))return;
        RpcArmed(PlayerControl.LocalPlayer,player.PlayerId,ResolveRadius(RadiusOverride,Options.Radius.Value));
    }
    [MethodRpc(4934,LocalHandling=RpcLocalHandling.Before)] public static void RpcArmed(PlayerControl host,byte id,float radius)
    {
        if(!host||!host.IsHost()||bombs.ContainsKey(id)||spent.Contains(id))return;
        if(!float.IsFinite(radius)||radius is <.25f or >10f)return;
        spent.Add(id);bombs[id]=new FuseState(Time.realtimeSinceStartup+Fuse,radius);
        var owner=MarmoSession.Player(id);if(!owner)return;
        if(owner!.AmOwner)
        {
            try { circles[id]=CreateRing(owner); }
            catch(Exception error){Error($"Self-Destruct Bomber radius visual failed: {error}");}
        }
        if(owner.AmOwner&&HudManager.Instance){ownerShakeId=id;ownerShake=HudManager.Instance.StartCoroutine(HudManager.Instance.PlayerCam.CoShakeScreen(Fuse,.035f));}
        if(SoundManager.Instance&&Constants.ShouldPlaySfx())
        {
            try
            {
                var root=new GameObject("SelfDestructAudio_"+id);
                var audio=root.AddComponent<AudioSource>();
                sounds[id]=audio;
                audio.playOnAwake=false;
                audio.spatialBlend=0; // Listener-distance attenuation is updated below on each client.
                audio.loop=false;
                audio.clip=WesternAssets.Countdown.LoadAsset();
                var mixer=SoundManager.Instance.GetComponentsInChildren<AudioSource>(true)
                    .FirstOrDefault(a=>a&&a!=audio&&a.outputAudioMixerGroup&&
                        (a.outputAudioMixerGroup.name.Contains("SFX",StringComparison.OrdinalIgnoreCase)||a.outputAudioMixerGroup.name.Contains("Effects",StringComparison.OrdinalIgnoreCase)));
                if(mixer)audio.outputAudioMixerGroup=mixer!.outputAudioMixerGroup;
                audio.volume=Volume(owner);
                audio.Play();
            }
            catch(Exception error)
            {Error($"Self-Destruct countdown audio failed for player {id}: {error}");}

        }
    }
    [MethodRpc(4935,LocalHandling=RpcLocalHandling.Before)] public static void RpcCancel(PlayerControl host,byte id)
    {if(host&&host.IsHost())StopBomb(id);}
    [MethodRpc(4936,LocalHandling=RpcLocalHandling.Before)] public static void RpcDetonate(PlayerControl host,byte id,string payload)
    {
        if(!host||!host.IsHost()||!bombs.ContainsKey(id))return;
        if(!ExplosionVictimPacket.TryDecode(payload,out var victims))
        {Warning($"Invalid Self-Destruct victim packet for {id}.");StopBomb(id);return;}
        var owner=MarmoSession.Player(id);
        StopBomb(id);
        if(!MarmoSession.Alive(owner))return;
        explosionVictims[id]=victims.ToHashSet();
        TouAudio.PlaySound(TouAudio.BombExplode);
        if(HudManager.Instance)HudManager.Instance.StartCoroutine(HudManager.Instance.PlayerCam.CoShakeScreen(.4f,1.5f));
        if(MarmoSession.IsHost)
        {
            var targets=victims.Select(MarmoSession.Player).Where(p=>MarmoSession.Alive(p)).Cast<PlayerControl>().ToList();
            owner!.RpcSpecialMultiMurder(targets,MeetingCheck.OutsideMeeting,isIndirect:true,ignoreShields:true,
                resetKillTimer:false,teleportMurderer:false,showKillAnim:false,causeOfDeath:"SelfDestruct");
        }
    }
    public static void Tick()
    {
        if(!MarmoSession.InRound||!ShipStatus.Instance)
        {foreach(var id in bombs.Keys.ToArray())StopBomb(id);return;}
        float now=Time.realtimeSinceStartup;
        foreach(var victims in explosionVictims.Values)victims.RemoveWhere(id=>!MarmoSession.Alive(MarmoSession.Player(id)));
        foreach(var pair in aims.ToArray())
        {
            var p=MarmoSession.Player(pair.Key);
            if(MarmoSession.IsHost&&(!MarmoSession.Alive(p)||p!.Data.Role is not CowboyRole||now>=pair.Value))
                RpcAimState(PlayerControl.LocalPlayer,pair.Key,false,OptionGroupSingleton<CowboyOptions>.Instance.ShootCooldown.Value);
        }
        var local=PlayerControl.LocalPlayer;
        if(hover){hover!.cosmetics.currentBodySprite.BodySprite.SetOutline(null);hover=null;}
        if(local&&Aiming(local)&&now>aimGrace&&Camera.main&&HudManager.Instance&&!TownOfUs.Patches.HudManagerPatches.IsAnyMenuOpen&&!Minigame.Instance&&!HudManager.Instance.Chat.IsOpenOrOpening)
        {
            var pressed = TouMarmo.Modules.ActionPointer.Pressed(out var pointer, TouchHitsHud);
            var mouse=(Vector2)Camera.main.ScreenToWorldPoint(pointer);
            var target=PlayerControl.AllPlayerControls.ToArray().Where(p=>Visible(local,p))
                .OrderBy(p=>Vector2.Distance(mouse,p.GetTruePosition())).FirstOrDefault();
            if((pressed || !TownOfUs.TownOfUsPlugin.IsAndroid) && target&&Vector2.Distance(mouse,target!.GetTruePosition())<.65f)
            {
                hover=target;target.cosmetics.currentBodySprite.BodySprite.SetOutline(TownOfUs.TownOfUsColors.Impostor);
                if(pressed)RpcShoot(local,target.PlayerId);
            }
        }
        foreach(var pair in bombs.ToArray())
        {
            var p=MarmoSession.Player(pair.Key);
            if(MarmoSession.IsHost&&(!MarmoSession.Alive(p)||!p!.HasModifier<SelfDestructModifier>())){RpcCancel(PlayerControl.LocalPlayer,pair.Key);continue;}
            if(!p)continue;
            if(p!.AmOwner){countdownOwner=pair.Key;ShowFuse(ExplosionRemaining(p));}
            if(circles.TryGetValue(pair.Key,out var circle)&&circle)circle.transform.position=p!.transform.position;
            if(sounds.TryGetValue(pair.Key,out var audio)&&audio&&local)
                audio.volume=Volume(p!);
            if(MarmoSession.IsHost&&now>=pair.Value.End)
            {
                float radius=pair.Value.Radius;
                var ids=PlayerControl.AllPlayerControls.ToArray().Where(q=>MarmoSession.Alive(q)&&(q==p||Vector2.Distance(q.GetTruePosition(),(Vector2)p!.transform.position)<=radius)).Select(q=>q.PlayerId).ToArray();
                RpcDetonate(PlayerControl.LocalPlayer,pair.Key,ExplosionVictimPacket.Encode(ids));
            }
        }
    }
    private static bool TouchHitsHud(Vector3 screenPosition)
    {
        var hud = HudManager.Instance;
        if (!hud || !hud.UICamera)
            return true;

        var camera = hud.UICamera;
        bool Hit(Collider2D collider)
        {
            if (!collider || !collider.enabled || !collider.gameObject.activeInHierarchy)
                return false;

            var depth = camera.WorldToScreenPoint(collider.transform.position).z;
            return collider.OverlapPoint(camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, depth)));
        }

        if (Hit(hud.LeftStickDeadZone) || Hit(hud.RightStickDeadZone))
            return true;

        foreach (var joystick in hud.GetComponentsInChildren<VirtualJoystick>())
        {
            if (Hit(joystick.Outer))
                return true;
        }

        foreach (var button in hud.GetComponentsInChildren<PassiveButton>())
        {
            // ClickMask clips the button hitboxes and is not itself a button.
            if (button.ClickMask && !Hit(button.ClickMask))
                continue;

            var colliders = button.Colliders;
            if (colliders == null)
                continue;

            foreach (var collider in colliders)
            {
                if (Hit(collider))
                    return true;
            }
        }

        return false;
    }

    private static float Volume(PlayerControl owner)
    {
        var local=PlayerControl.LocalPlayer;
        return local&&Constants.ShouldPlaySfx()?Mathf.Clamp01(1-Vector2.Distance(local.GetTruePosition(),owner.GetTruePosition())/Mathf.Max(6,bombs[owner.PlayerId].Radius*3)):0;
    }
    private static GameObject CreateRing(PlayerControl owner)
    {
        // The exact Bomber renderer/material. Preload before native creation:
        // a missing bundle asset must not leave an untracked primitive behind.
        if(TownOfUs.Assets.AuAvengersAnims.BombMaterial==null)TownOfUs.Assets.AuAvengersAnims.Initialize();
        var material=TownOfUs.Assets.AuAvengersAnims.BombMaterial?.LoadAsset();
        if(!material)throw new InvalidOperationException("Bomber bomb material is unavailable.");
        var multiplier=BomberRangeGeometry.WorldToBomberMultiplier(bombs[owner.PlayerId].Radius,ShipStatus.Instance.MaxLightRadius);
        var root=MiscUtils.CreateSpherePrimitive(owner.transform.position,multiplier);
        root.name="SelfDestructBomberRadius";
        // Keep the native world-space object: player scale/mirroring must not
        // resize the radius. Tick follows the same transform position as Bomber.
        return root;
    }
    private static void StopBomb(byte id)
    {
        if (countdownOwner==id)
        {
            if(countdown)Object.Destroy(countdown!.gameObject);
            countdown=null;lastSecond=-1;countdownOwner=255;
        }

        bombs.Remove(id);
        if(circles.Remove(id,out var circle)&&circle){circle.SetActive(false);Object.Destroy(circle);}
        if(sounds.Remove(id,out var audio)&&audio){audio.Stop();Object.Destroy(audio.gameObject);}

        if(id==ownerShakeId&&ownerShake!=null&&HudManager.Instance){HudManager.Instance.StopCoroutine(ownerShake);ownerShake=null;ownerShakeId=255;}
    }
    public static void Clear()
    {foreach(var id in bombs.Keys.ToArray())StopBomb(id);aims.Clear();ready.Clear();spent.Clear();explosionVictims.Clear();firstRound=true;
        if(hover){hover!.cosmetics.currentBodySprite.BodySprite.SetOutline(null);hover=null;}}
    [RegisterEvent] public static void Meeting(StartMeetingEvent e)
    {foreach(var id in bombs.Keys.ToArray())StopBomb(id);aims.Clear();
        if(hover){hover!.cosmetics.currentBodySprite.BodySprite.SetOutline(null);hover=null;}}
    [RegisterEvent] public static void Round(RoundStartEvent e)
    {
        if(e.TriggeredByIntro)Clear();else firstRound=false;
        foreach(var p in PlayerControl.AllPlayerControls)if(p&&p.Data?.Role is CowboyRole)ready[p.PlayerId]=Time.realtimeSinceStartup+OptionGroupSingleton<CowboyOptions>.Instance.ShootCooldown.Value;
        explosionVictims.Clear();
    }
    [RegisterEvent] public static void End(GameEndEvent e)=>Clear();
}
[HarmonyPatch(typeof(ShipStatus),nameof(ShipStatus.CalculateLightRadius))]
public static class CowboyVisionPatch
{
    [HarmonyPostfix,HarmonyPriority(Priority.Last)] public static void Postfix(ShipStatus __instance,NetworkedPlayerInfo player,ref float __result)
    {if(player?.Role is CowboyRole&&!player.IsDead)__result=WesternRuntime.Vision(__instance,player);}
}
