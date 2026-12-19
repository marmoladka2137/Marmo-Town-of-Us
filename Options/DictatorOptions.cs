using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;

namespace TouMarmo.Options;

public sealed class DictatorOptions : AbstractRoleOptionGroup<DictatorRole>
{
    public override string GroupName => "Dictator";
    public ModdedNumberOption Cooldown { get; } = new("Steal Vote Cooldown", 30, 10, 60, 1, MiraNumberSuffixes.Seconds, "0");
    public ModdedNumberOption Maximum { get; } = new("Maximum Stolen Votes", 3, 1, 15, 1, MiraNumberSuffixes.None, "0");
}
