using TownOfUs.Buttons;
using UnityEngine;

namespace TouMarmo.Buttons;
public sealed class MechanicTuneUpButton : TownOfUsRoleButton<MechanicRole, PlayerControl>
{
    private float lastRequest = -10;
    public override string Name => "Tune Up";
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => MechanicRole.Color;
    public override LoadableAsset<Sprite> Sprite => SupportRoleAssets.TuneUp;
    public override float Cooldown => SupportRoleRuntime.Mechanic.Cooldown.Value;
    public override float InitialCooldown => 0;
    public override PlayerControl? GetTarget() => PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance);
    public override bool CanUse() => base.CanUse() && SupportRoleRuntime.CanTarget(PlayerControl.LocalPlayer, Target);
    public override void ClickHandler()
    {
        if (!CanClick() || !Target || Time.unscaledTime - lastRequest < .25f) return;
        lastRequest = Time.unscaledTime;
        SupportRoleRuntime.Use(PlayerControl.LocalPlayer, Target!);
    }
    protected override void OnClick() { }
    public override void FixedUpdateHandler(PlayerControl player)
    {
        SetTimer(SupportRoleRuntime.Remaining(player));
        base.FixedUpdateHandler(player);
        DelayedRoleActions.Draw(this,player);
    }
}
