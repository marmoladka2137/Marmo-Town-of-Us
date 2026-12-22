using TouMarmo.Modules;
using TouMarmo.Roles;
using TownOfUs.Buttons;
using TownOfUs.Modules;
using UnityEngine;
namespace TouMarmo.Buttons;
public sealed class NecromancerControlButton : TownOfUsRoleButton<NecromancerRole,DeadBody>
{
    private bool? showingRelease;
    private static bool Releasing
    {
        get
        {
            var p=PlayerControl.LocalPlayer;
            return p && p.Data && p.Data.Role is NecromancerRole && NecromancerRuntime.For(p).Active;
        }
    }
    public override void FixedUpdateHandler(PlayerControl p)
    {
        var state=NecromancerRuntime.For(p);
        var release=state.Active;
        if(release && Target){SetOutline(false);Target=null;}
        SetTimer(release?0:Mathf.Max(0,state.ReadyAt-Time.time));
        base.FixedUpdateHandler(p);
        if(!Button)return;
        if(showingRelease!=release)
        {
            showingRelease=release;
            OverrideName(Name);OverrideSprite(Sprite.LoadAsset());
        }
        var timer=Button!.cooldownTimerText;
        if(release)
        {
            var remaining=state.Paused?state.Remaining:Mathf.Max(0,state.EndsAt-Time.time);
            if(float.IsPositiveInfinity(remaining)){timer.text="∞";timer.gameObject.SetActive(true);}
            else Button.SetCooldownFormat(remaining,Mathf.Max(.01f,NecromancerRuntime.Options.ControlDuration.Value),CooldownTimerFormatString);
        }
        else
        {
            var scale=CooldownSupport.DisplayScale(p,this);
            Button.SetCooldownFormat(Mathf.Max(0,state.ReadyAt-Time.time)*scale,Mathf.Max(.01f,Cooldown)*scale,CooldownTimerFormatString);
            Button.SetUsesRemaining(Math.Max(0,AbilityLimits.Count(NecromancerRuntime.Options.ControlUses.Value)-state.Controls));
            if(NecromancerRuntime.Options.ControlUses.Value==0 && Button.usesRemainingText)Button.usesRemainingText.text="∞";
        }
        if(Button.usesRemainingText)Button.usesRemainingText.gameObject.SetActive(!release);
        if(Button.usesRemainingSprite)Button.usesRemainingSprite.gameObject.SetActive(!release);
        timer.enableWordWrapping=false;timer.rectTransform.sizeDelta=new Vector2(2f,1f);
    }
    protected override void FixedUpdate(PlayerControl p)
    {
        var s=NecromancerRuntime.For(p);
        if(MarmoSession.InRound && s.Active && !s.Paused)Button?.gameObject.SetActive(true);
        else base.FixedUpdate(p);
    }
    public override string Name=>Releasing?"Release Corpse":"Control Corpse";
    public override BaseKeybind Keybind=>Keybinds.SecondaryAction;
    public override Color TextOutlineColor=>new Color32(119,76,157,255);
    public override float Cooldown=>NecromancerRuntime.Options.Cooldown.Value;
    public override float InitialCooldown=>0;
    public override float Distance=>2.25f;
    public override LoadableAsset<Sprite> Sprite=>Releasing?TouMarmo.Assets.MarmoAssets.ReleaseCorpse:TouMarmo.Assets.MarmoAssets.Necromancer;
    public override DeadBody? GetTarget()=>Releasing?null:NecromancerRuntime.Nearest(PlayerControl.LocalPlayer,false);
    public override bool CanUse()
    {
        var p=PlayerControl.LocalPlayer;
        if(Releasing)return MarmoSession.Alive(p) && MarmoSession.InRound && !MeetingHud.Instance && !NecromancerRuntime.For(p).Paused &&
            !TimeLordRewindSystem.IsRewinding && !Minigame.Instance && !(HudManager.Instance && HudManager.Instance.Chat.IsOpenOrOpening);
        return base.CanUse() && Target && NecromancerRuntime.CanUse(p,Target!,false);
    }
    // Releasing must not require a target or the movement lock used to control it.
    public override bool CanClick()=>Releasing?CanUse():base.CanClick();
    protected override void OnClick()
    {
        if(Releasing)NecromancerRuntime.RpcStop(PlayerControl.LocalPlayer);
        else if(Target)NecromancerRuntime.RpcRequest(PlayerControl.LocalPlayer,Target!.ParentId,false);
    }
}
public sealed class NecromancerCorpseKillButton : TownOfUsRoleButton<NecromancerRole>
{
    public override void FixedUpdateHandler(PlayerControl p)
    {
        var state = NecromancerRuntime.For(p);
        // Use the same deadline as the host instead of retaining a previous control's timer.
        SetTimer(state.Active && !state.Killed ? Mathf.Max(0, state.KillAt - Time.time) : 0);
        base.FixedUpdateHandler(p);
        if (Button && state.Active)
        {
            var scale=CooldownSupport.DisplayScale(p,this);
            Button!.SetCooldownFormat(state.Killed ? 0 : Mathf.Max(0, state.KillAt - Time.time)*scale, Mathf.Max(0.01f, NecromancerRuntime.Options.KillCooldown.Value)*scale, CooldownTimerFormatString);
            Button!.SetUsesRemaining(Math.Max(0, AbilityLimits.Count(NecromancerRuntime.Options.KillsPerControl.Value)-state.Kills));
            if (NecromancerRuntime.Options.KillsPerControl.Value == 0 && Button.usesRemainingText) Button.usesRemainingText.text="∞";
        }
    }

    protected override void FixedUpdate(PlayerControl p)
    {
        if (MarmoSession.InRound && NecromancerRuntime.For(p).Active && !NecromancerRuntime.For(p).Paused)
            Button?.gameObject.SetActive(true);
        else
            base.FixedUpdate(p);
    }

    public override string Name=>"Corpse Kill";
    public override BaseKeybind Keybind=>Keybinds.PrimaryAction;
    public override Color TextOutlineColor=>new Color32(119,76,157,255);
    public override float InitialCooldown=>0;
    public override float Cooldown=>NecromancerRuntime.Options.KillCooldown.Value;
    public override LoadableAsset<Sprite> Sprite=>TouMarmo.Assets.MarmoAssets.CorpseKill;
    public override bool CanUse()
    {
        var p=PlayerControl.LocalPlayer; if(!MarmoSession.Alive(p) || !MarmoSession.InRound || TimeLordRewindSystem.IsRewinding ||
            Minigame.Instance || HudManager.Instance && HudManager.Instance.Chat.IsOpenOrOpening) return false;
        var s=NecromancerRuntime.For(p); return s.Active && !s.Paused && !s.Automatic && !s.Killed && !s.KillPermanentlyDisabled && !s.AttackPending && Time.time>=s.KillAt && NecromancerRuntime.Target(p)!=null;
    }
    protected override void OnClick(){var p=PlayerControl.LocalPlayer;var target=NecromancerRuntime.Target(p);if(target) { NecromancerRuntime.RpcMove(p,NecromancerRuntime.For(p).Position); NecromancerRuntime.RpcAttack(p,target!); }}
}
