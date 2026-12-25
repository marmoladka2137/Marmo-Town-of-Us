using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;

namespace TouMarmo.Options;
public sealed class MechanicOptions : AbstractRoleOptionGroup<MechanicRole>
{
    internal const string ReductionDurationTitle = "Reduction Duration";
    public override string GroupName => "Mechanic";
    public ModdedNumberOption Delay { get; } = new("Tune Up Delay", 3, 0, 30, 1, MiraNumberSuffixes.Seconds, "0.0");
    public ModdedNumberOption Cooldown { get; } = new("Tune Up Cooldown", 25, 5, 60, 2.5f, MiraNumberSuffixes.Seconds, "0.0");
    public ModdedNumberOption Reduction { get; } = new("Cooldown Reduction", 5, 1, 30, 1, MiraNumberSuffixes.Seconds, "0");
    public ModdedNumberOption ReductionDuration { get; } = new(ReductionDurationTitle, 1.5f, 0.5f, 5f, 0.5f, MiraNumberSuffixes.Seconds, "0.0");
}
