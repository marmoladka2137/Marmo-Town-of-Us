using MiraAPI.GameOptions;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using TownOfUs.Options.Modifiers;
using TouMarmo.Modules.BallisticShield;
using UnityEngine;

namespace TouMarmo.Modifiers;

public sealed class BallisticShieldModifier : TouGameModifier
{
    public BallisticShieldState State { get; } = new();
    public static Color ShieldColor => new Color32(65, 145, 255, 255);
    public override string IdPrefix => "TouMarmo.Modifier";
    public override string IdPart => "BallisticShield";
    public override string ModifierName => "Ballistic Shield";
    public override string ModifierNameLocale => "TouMarmo.Modifier.BallisticShield";
    public override string ModifierMedDescriptionLocale => "TouMarmo.Modifier.BallisticShield.MedDescription";
    public override string ModifierWikiDescriptionLocale => "TouMarmo.Modifier.BallisticShield.WikiDescription";
    public override ModifierFaction FactionType => ModifierFaction.Crewmate;
    public override bool HideFromGuessing => false;
    public override bool PreventsOtherModifiers => false;
    public override LoadableAsset<Sprite>? ModifierIcon => MarmoAssets.BallisticShield;
    public override Color FreeplayFileColor => ShieldColor;
    public override ModifierUiConfiguration Configuration => new(ShieldColor,
        TmpSpriteUtils.CreateSpriteAsset(MarmoAssets.BallisticShield.LoadAsset(), "TouMarmo.Modifier.BallisticShield", 1.45f));
    public override string GetDescription() => "Activate during a meeting to block guesses until it ends.";
    public override int GetAssignmentChance() => (int)OptionGroupSingleton<CrewmateModifierOptions>.Instance.BallisticShieldChance;
    public override int GetAmountPerGame() => (int)OptionGroupSingleton<CrewmateModifierOptions>.Instance.BallisticShieldAmount;
    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && role.IsCrewmate();
    public override void OnDeath(DeathReason reason) { State.Expire(); if (Player.AmOwner) BallisticShieldFeedback.Clear(); base.OnDeath(reason); }
    public override void OnDeactivate() { State.Expire(); if (Player.AmOwner) BallisticShieldFeedback.Clear(); base.OnDeactivate(); }
}
