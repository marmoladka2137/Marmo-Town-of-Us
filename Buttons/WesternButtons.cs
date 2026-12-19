using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Buttons;
using TouMarmo.Modules.Western;
using UnityEngine;
namespace TouMarmo.Buttons;
public sealed class CowboyShootButton:TownOfUsButton
{
    public override string Name=>"Shoot";
    public override BaseKeybind Keybind=>Keybinds.PrimaryAction;
    public override LoadableAsset<Sprite> Sprite=>WesternAssets.Cowboy;
    public override Color TextOutlineColor=>TownOfUs.TownOfUsColors.Impostor;
    public override float Cooldown=>OptionGroupSingleton<CowboyOptions>.Instance.ShootCooldown.Value;
    public override float InitialCooldown=>Cooldown;
    public override bool Enabled(RoleBehaviour? role)=>!Disabled&&role is CowboyRole;
    public override bool CanUse()=>base.CanUse()&&!WesternRuntime.Aiming(PlayerControl.LocalPlayer);
    public override void ClickHandler(){if(CanClick())WesternRuntime.RpcAim(PlayerControl.LocalPlayer);}
    protected override void OnClick(){}
    public override void FixedUpdateHandler(PlayerControl p)
    {SetTimer(WesternRuntime.ShootRemaining(p));base.FixedUpdateHandler(p);}
}
public sealed class SelfDestructButton:TownOfUsButton
{
    public override MiraAPI.Hud.ButtonLocation Location=>MiraAPI.Hud.ButtonLocation.BottomLeft;
    public override string Name=>"Self-Destruct";
    public override BaseKeybind Keybind=>Keybinds.ModifierAction;
    public override LoadableAsset<Sprite> Sprite=>WesternAssets.SelfDestruct;
    public override Color TextOutlineColor=>TownOfUs.TownOfUsColors.Impostor;
    public override float Cooldown=>WesternRuntime.Fuse;
    public override float InitialCooldown=>0;
    public override bool Enabled(RoleBehaviour? role)=>!Disabled&&PlayerControl.LocalPlayer&&PlayerControl.LocalPlayer.HasModifier<SelfDestructModifier>()&&!WesternRuntime.Spent(PlayerControl.LocalPlayer);
    public override bool CanUse()=>base.CanUse()&&WesternRuntime.CanExplode(PlayerControl.LocalPlayer);
    public override void ClickHandler(){if(CanClick())WesternRuntime.RpcArm(PlayerControl.LocalPlayer);}
    protected override void OnClick(){}
    public override void FixedUpdateHandler(PlayerControl p)
    {SetTimer(WesternRuntime.ExplosionRemaining(p));base.FixedUpdateHandler(p);}
}
