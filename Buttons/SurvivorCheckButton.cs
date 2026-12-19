using TownOfUs;
using TownOfUs.Buttons;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TouMarmo.Buttons;

public sealed class SurvivorCheckButton : TownOfUsRoleButton<SurvivorRole, PlayerControl>
{
    public override string Name => "Check";
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Survivor;
    public override LoadableAsset<Sprite> Sprite => MarmoAssets.SurvivorAssess;
    public override float Cooldown => SurvivorAssessmentRuntime.Options.CheckCooldown;
    public override float InitialCooldown => 0;
    public override int MaxUses => (int)SurvivorAssessmentRuntime.Options.ChecksPerRound;
    public override bool ZeroIsInfinite { get; set; } = true;
    public override bool Enabled(RoleBehaviour? role) => base.Enabled(role) && !SurvivorTeamRuntime.Joined(PlayerControl.LocalPlayer);
    public override PlayerControl? GetTarget() => PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance,
        predicate: p => !SurvivorAssessmentRuntime.CheckedThisRound(PlayerControl.LocalPlayer, p.PlayerId));
    public override bool CanUse() => base.CanUse() && SurvivorAssessmentRuntime.CanCheck(PlayerControl.LocalPlayer, Target);
    public override void ClickHandler()
    {
        // The host commits usage and cooldown only after validating the target.
        if (CanClick() && Target) SurvivorAssessmentRuntime.Check(PlayerControl.LocalPlayer, Target!);
    }
    protected override void OnClick() { }
    public override void FixedUpdateHandler(PlayerControl player)
    {
        SetUses(MaxUses == 0 ? 0 : Math.Max(0, MaxUses - SurvivorAssessmentRuntime.Used(player)));
        SetTimer(SurvivorAssessmentRuntime.Remaining(player));
        base.FixedUpdateHandler(player);
    }
}
