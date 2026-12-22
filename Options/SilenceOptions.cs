using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.GameOptions.OptionTypes;
using UnityEngine;

namespace TouMarmo.Options;

public sealed class SilenceOptions : AbstractOptionGroup
{
    public override string GroupName => "Assailant Modifiers — Silence";
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override uint GroupPriority => TouMarmo.Modules.Settings.ModifierMenuOrder.Silence;
    public override Color GroupColor => Color.gray;
    public override Func<bool> GroupVisible => () => TownOfUs.Options.RoleOptions.GetIsClassicRoleAssignment();

    public ModdedNumberOption Chance { get; } = new("Spawn Chance", 0, 0, 100, 5, MiraNumberSuffixes.Percent, "0");
    public ModdedNumberOption Amount { get; } = new("Maximum Amount", 1, 1, 24, 1, MiraNumberSuffixes.None, "0");
}
