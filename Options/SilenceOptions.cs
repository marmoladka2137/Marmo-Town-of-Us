using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Modifiers;

namespace TouMarmo.Options;

public sealed class SilenceOptions : AbstractOptionGroup
{
    public override string GroupName => "Silence";
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override uint GroupPriority => 22;
    public ModdedToggleOption Enabled { get; } = new("Silence", false);
    public ModdedNumberOption Chance { get; } = new("Spawn Chance", 0, 0, 100, 1, MiraNumberSuffixes.Percent, "0");
    public ModdedNumberOption Amount { get; } = new("Maximum Amount", 1, 1, 24, 1, MiraNumberSuffixes.None, "0");
}
