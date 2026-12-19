using MiraAPI.GameOptions;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using TownOfUs.Options.Modifiers;
using UnityEngine;

namespace TouMarmo.Modifiers;

public sealed class EchoModifier : TouGameModifier
{
    public static Color Tint => new Color32(87, 232, 210, 255);
    public override string IdPrefix => "TouMarmo.Modifier";
    public override string IdPart => "Echo";
    public override string ModifierName => "Echo";
    public override string ModifierNameLocale => "TouMarmo.Modifier.Echo";
    public override string ModifierMedDescriptionLocale => ModifierNameLocale + ".MedDescription";
    public override string ModifierWikiDescriptionLocale => ModifierNameLocale + ".WikiDescription";
    public override string IntroInfo => GetDescription();
    public override string GetDescription() => "On death, reveal which roles interacted with you.";
    public override ModifierFaction FactionType => ModifierFaction.CrewmatePostmortem;
    public override LoadableAsset<Sprite>? ModifierIcon => MarmoAssets.Echo;
    public override Color FreeplayFileColor => Tint;
    public override ModifierUiConfiguration Configuration => new(Tint,
        TmpSpriteUtils.CreateSpriteAsset(MarmoAssets.Echo.LoadAsset(), ModifierNameLocale, 1.45f));
    public override int GetAssignmentChance() => (int)OptionGroupSingleton<CrewmateModifierOptions>.Instance.EchoChance;
    public override int GetAmountPerGame() => 1;
    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && role.IsCrewmate();
    public override void OnDeath(DeathReason reason)
    {
        EchoRuntime.Died(Player);
        base.OnDeath(reason);
    }
}
