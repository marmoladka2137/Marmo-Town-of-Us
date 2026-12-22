using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using UnityEngine;
namespace TouMarmo.Options;
public sealed class HeavyHandOptions : AbstractOptionGroup
{
    public override string GroupName => "Assailant Modifiers — Heavy Hand";
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override uint GroupPriority => TouMarmo.Modules.Settings.ModifierMenuOrder.HeavyHand;
    public override Color GroupColor => new Color32(232, 153, 71, 255);
    public override Func<bool> GroupVisible => () => TownOfUs.Options.RoleOptions.GetIsClassicRoleAssignment();
    public ModdedNumberOption Chance { get; } = new("Spawn Chance", 0, 0, 100, 5, MiraNumberSuffixes.Percent, "0");
    public ModdedNumberOption Amount { get; } = new("Maximum Amount", 1, 1, 24, 1, MiraNumberSuffixes.None, "0");
}

