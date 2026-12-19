using TouMarmo.Modules.Sentry;
using TownOfUs.Buttons;
using TownOfUs.Roles.Crewmate;
using UnityEngine;
using TownOfUs;

namespace TouMarmo.Buttons;

public sealed class SentryPlayerCameraButton : TownOfUsRoleButton<SentryRole,PlayerControl>
{
    public override string Name=>"Player Camera";
    public override BaseKeybind Keybind=>Keybinds.PrimaryAction;
    public override Color TextOutlineColor=>TownOfUsColors.Sentry;
    public override LoadableAsset<Sprite> Sprite=>TouCrewAssets.DeployCamSprite;
    public override float Cooldown=>PlayerCameraRuntime.Options.PlayerCameraCooldown;
    public override int MaxUses=>(int)PlayerCameraRuntime.Options.PlayerCamerasPerRound;
    public override float Distance=>PlayerCameraRuntime.MountRange;
    public override PlayerControl? GetTarget()=>PlayerControl.LocalPlayer.GetClosestLivingPlayer(true,Distance,
        predicate:p=>!PlayerCameraRuntime.For(PlayerControl.LocalPlayer.PlayerId).Contains(p.PlayerId));
    public override bool CanUse()=>base.CanUse()&&PlayerCameraRuntime.CanMount(PlayerControl.LocalPlayer,Target);
    public override void ClickHandler(){if(CanClick()&&Target)PlayerCameraRuntime.Mount(PlayerControl.LocalPlayer,Target!);}
    protected override void OnClick(){}
    public override void FixedUpdateHandler(PlayerControl p)
    {
        SetUses(Math.Max(0,MaxUses-PlayerCameraRuntime.For(p.PlayerId).Used));
        SetTimer(PlayerCameraRuntime.Remaining(p));
        base.FixedUpdateHandler(p);
    }
}
public sealed class SentryViewPlayersButton : TownOfUsRoleButton<SentryRole>
{
    public override string Name=>"View Players";
    public override BaseKeybind Keybind=>Keybinds.VentAction;
    public override Color TextOutlineColor=>TownOfUsColors.Sentry;
    public override LoadableAsset<Sprite> Sprite=>TouAssets.CameraSprite;
    public override float Cooldown=>0;
    public override float InitialCooldown=>0;
    public override bool CanUse()=>base.CanUse()&&!Minigame.Instance&&
        PlayerCameraRuntime.For(PlayerControl.LocalPlayer.PlayerId).Cameras.Count>0;
    protected override void OnClick()=>PlayerCameraViewer.Open();
}
