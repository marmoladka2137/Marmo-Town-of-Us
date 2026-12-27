using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using UnityEngine;

namespace TouMarmo.Options;

public sealed class QuickdrawOptions : AbstractOptionGroup
{
    public override string GroupName => "Impostor Modifiers — Quickdraw";
    public override uint GroupPriority => TouMarmo.Modules.Settings.ModifierMenuOrder.Quickdraw;
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override Func<bool> GroupVisible => TownOfUs.Options.RoleOptions.GetIsClassicRoleAssignment;
    public override Color GroupColor => new Color32(230, 68, 61, 255);

    public ModdedNumberOption Chance { get; } = new("Spawn Chance", 0, 0, 100, 5,
        MiraNumberSuffixes.Percent, "0");
    public ModdedNumberOption Amount { get; } = new("Maximum Amount", 1, 1, 15, 1,
        MiraNumberSuffixes.None, "0");
    public ModdedNumberOption Reduction { get; } = new("Kill Cooldown Reduction", 5f, 0.5f, 30f, 0.5f,
        "#", "#", MiraNumberSuffixes.Seconds, "0.##", halfIncrements: false);
}
