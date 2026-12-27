using MiraAPI.GameOptions;
using TouMarmo.Options;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using UnityEngine;

namespace TouMarmo.Modifiers;

public sealed class OpenBookModifier : TouGameModifier
{
    private static UniversalModifiersOptions Options => OptionGroupSingleton<UniversalModifiersOptions>.Instance;
    private static Color Tint => new Color32(91, 178, 221, 255);
    private static readonly LoadableAsset<Sprite> Icon = new LoadableResourceAsset("TouMarmo.Resources.Icons.OpenBook.png", 256f);

    public override string IdPrefix => "TouMarmo.Modifier";
    public override string IdPart => "OpenBook";
    public override string ModifierName => "Open Book";
    public override string GetDescription() => "Your role is revealed to everyone when you’re voted out.";
    public override string IntroInfo => GetDescription();
    public override ModifierFaction FactionType => ModifierFaction.UniversalPassive;
    public override bool PreventsOtherModifiers => false;
    public override LoadableAsset<Sprite>? ModifierIcon => Icon;
    public override Color FreeplayFileColor => Tint;
    public override ModifierUiConfiguration Configuration => new(Tint,
        TmpSpriteUtils.CreateSpriteAsset(Icon.LoadAsset(), ModifierNameLocale, 1.45f));
    public override int GetAssignmentChance() => (int)Options.OpenBookChance.Value;
    public override int GetAmountPerGame() => (int)Options.OpenBookAmount.Value;
}
