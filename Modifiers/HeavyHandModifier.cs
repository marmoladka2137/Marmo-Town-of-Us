using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using UnityEngine;
namespace TouMarmo.Modifiers;

public sealed class HeavyHandModifier : TouGameModifier
{
    public override LoadableAsset<Sprite>? ModifierIcon => AnalystHeavyHandAssets.HeavyHand;
    public override string IdPrefix => "TouMarmo.Modifier";
    public override string IdPart => "HeavyHand";
    public override string ModifierName => "Heavy Hand";
    public override string ModifierNameLocale => "TouMarmo.Modifier.HeavyHand";
    public override string ModifierMedDescriptionLocale => ModifierNameLocale + ".MedDescription";
    public override string ModifierWikiDescriptionLocale => ModifierNameLocale + ".WikiDescription";
    public override ModifierFaction FactionType => ModifierFaction.AssailantUtility;
    public override bool PreventsOtherModifiers => false;
    public override Color FreeplayFileColor => new Color32(232, 153, 71, 255);
    public override Color GeneralColor => FreeplayFileColor;
    public override ModifierUiConfiguration Configuration => new(new Color32(232, 153, 71, 255),
        TmpSpriteUtils.CreateSpriteAsset(AnalystHeavyHandAssets.HeavyHand.LoadAsset(), ModifierNameLocale, 1.45f));
    public override string GetDescription() => "Knock bodies away when killing.";
    public override int GetAssignmentChance() => (int)OptionGroupSingleton<HeavyHandOptions>.Instance.Chance.Value;
    public override int GetAmountPerGame() => (int)OptionGroupSingleton<HeavyHandOptions>.Instance.Amount.Value;
    public override bool IsModifierValidOn(RoleBehaviour role) => SilenceModifier.CanReceive(role) && base.IsModifierValidOn(role);
}

