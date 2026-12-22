using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Roles;
using TownOfUs.Buttons;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using UnityEngine;

namespace TouMarmo.Modifiers;

public sealed class SilenceModifier : TouGameModifier
{
    public override LoadableAsset<Sprite>? ModifierIcon => SilenceAssets.Icon;
    public override string IdPrefix => "TouMarmo.Modifier";
    public override string IdPart => "Silence";
    public override string ModifierName => "Silence";
    public override string ModifierNameLocale => "TouMarmo.Modifier.Silence";
    public override string ModifierMedDescriptionLocale => "TouMarmo.Modifier.Silence.MedDescription";
    public override string ModifierWikiDescriptionLocale => "TouMarmo.Modifier.Silence.WikiDescription";
    public override ModifierFaction FactionType => ModifierFaction.AssailantUtility;
    public override bool PreventsOtherModifiers => false;
    public override bool AppearsInSummary => false;
    // No nameplate icon, reveal modifier, broadcast notification or sound.
    public override ModifierUiConfiguration Configuration => new(Color.gray,
        TmpSpriteUtils.CreateSpriteAsset(SilenceAssets.Icon.LoadAsset(), "TouMarmo.Modifier.Silence", 1.45f));
    public override string GetDescription() => "Kill without lunging.";
    public override int GetAssignmentChance() => OptionGroupSingleton<SilenceOptions>.Instance.Enabled
        ? (int)OptionGroupSingleton<SilenceOptions>.Instance.Chance.Value : 0;
    public override int GetAmountPerGame() => (int)OptionGroupSingleton<SilenceOptions>.Instance.Amount.Value;
    public override bool IsModifierValidOn(RoleBehaviour role) => CanReceive(role) && base.IsModifierValidOn(role);

    public static bool CanReceive(RoleBehaviour? role)
    {
        if (role == null || !role || RoleManager.IsGhostRole(role.Role)) return false;
        if (role is ICustomRole custom ? custom.Configuration.UseVanillaKillButton : role.CanUseKillButton) return true;
        if (role is CowboyRole or GamblerRole or NecromancerRole or HuggerRole) return true;
        // Use the registered role-specific kill buttons. Do not query Enabled:
        // some modifier buttons read the LOCAL player instead of the candidate.
        foreach (var button in CustomButtonManager.Buttons)
        {
            if (button is not IKillButton) continue;
            for (var type = button.GetType(); type != null; type = type.BaseType)
                if (type.IsGenericType && type.Name.Contains("RoleButton", StringComparison.Ordinal) &&
                    type.GetGenericArguments().Any(t => typeof(RoleBehaviour).IsAssignableFrom(t) && t.IsInstanceOfType(role))) return true;
        }
        return false;
    }
}
