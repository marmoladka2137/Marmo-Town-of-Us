using MiraAPI.GameOptions;
using MiraAPI.Hud;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using TownOfUs.Roles.Other;
using UnityEngine;

namespace TouMarmo.Modifiers;
public sealed class OvertimeModifier : TouGameModifier
{
    public int Meetings => Player ? SupportRoleRuntime.OvertimeMeetings(Player.PlayerId) : 0;
    public override string IdPrefix => "TouMarmo.Modifier";
    public override string IdPart => "Overtime";
    public override string ModifierNameLocale => "TouMarmo.Modifier.Overtime";
    public override string ModifierMedDescriptionLocale => ModifierNameLocale + ".MedDescription";
    public override string ModifierWikiDescriptionLocale => ModifierNameLocale + ".WikiDescription";
    public override LoadableAsset<Sprite>? ModifierIcon => SupportRoleAssets.Overtime;
    public override ModifierUiConfiguration Configuration => new(new Color32(240, 156, 43, 255),
        TmpSpriteUtils.CreateSpriteAsset(SupportRoleAssets.Overtime.LoadAsset(), ModifierNameLocale, 1.45f));
    public override ModifierFaction FactionType => ModifierFaction.UniversalPassive;
    public override bool PreventsOtherModifiers => false;
    public override Color FreeplayFileColor => new Color32(240, 156, 43, 255);
    public override bool IsModifierValidOn(RoleBehaviour role) => role is not SpectatorRole;
    private static UniversalModifiersOptions Options => OptionGroupSingleton<UniversalModifiersOptions>.Instance;
    public override int GetAssignmentChance() => (int)Options.OvertimeChance.Value;
    public override int GetAmountPerGame() => (int)Options.OvertimeAmount.Value;
    public float Reduction => OvertimeRules.Reduction(Meetings, Options.OvertimePerMeeting.Value, Options.OvertimeMaximum.Value);
    public override string GetDescription() => $"Cooldowns shorten after each meeting ({Reduction * 100:0}%).";
    public override void FixedUpdate()
    {
        if (Meetings == 0 || !MarmoSession.Alive(Player) || !MarmoSession.InRound ||
            SupportRoleRuntime.RoundClosed || MeetingHud.Instance || ExileController.Instance) return;
        float extra = OvertimeRules.ExtraElapsed(Time.fixedDeltaTime, Reduction);
        if (extra > 0) CooldownSupport.Reduce(Player, extra, true);
    }
}
