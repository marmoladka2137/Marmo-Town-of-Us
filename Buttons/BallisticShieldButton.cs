using MiraAPI.MeetingAbilities;
using MiraAPI.Modifiers;
using TownOfUs.Buttons;
using TouMarmo.Modules.BallisticShield;
using UnityEngine;

namespace TouMarmo.Buttons;

public sealed class BallisticShieldButton : MeetingActionButton, IAurialBypassButton
{
    public override string Name => "Shield";
    public override LoadableAsset<Sprite> Sprite => MarmoAssets.BallisticShield;
    public override Color TextOutlineColor => BallisticShieldModifier.ShieldColor;
    public override float Cooldown => .15f;
    public override float InitialCooldown => 0;
    public override int MaxUses => 0; // The host consumes the modifier on confirmation.
    public override bool HideUponWrapUp => true;
    public override bool DisableUponVoting => false;
    public override bool Enabled(RoleBehaviour? role) => MarmoSession.Alive(PlayerControl.LocalPlayer)
        && PlayerControl.LocalPlayer.GetModifier<BallisticShieldModifier>() is { State.Used:false };
    public override bool CanUse() => base.CanUse() && BallisticShieldRuntime.CanArm(PlayerControl.LocalPlayer);
    protected override void OnClick() => BallisticShieldRuntime.RpcArmRequest(PlayerControl.LocalPlayer);
    public override void CreateButton(Transform parent)
    {
        base.CreateButton(parent);
        if (!Button) return;
        TouMarmo.Patches.AbilityVisualSizes.FitGraphic(Button!.graphic);
        BallisticShieldMeetingButton.Attach(Button,parent);
    }
}
