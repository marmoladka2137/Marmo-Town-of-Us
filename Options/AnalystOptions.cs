using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;

namespace TouMarmo.Options;

public sealed class AnalystOptions : AbstractRoleOptionGroup<AnalystRole>
{
    public override string GroupName => "Analyst";

    public ModdedToggleOption ReportAtGameStart { get; } = new("Report at Game Start", false);
    public ModdedNumberOption MeetingsBetweenReports { get; } =
        new("Meetings Between Reports", 1, 1, 5, 1, "#", "#", MiraNumberSuffixes.None, "0", halfIncrements: false);
    public ModdedToggleOption ShowNeutralCount { get; } = new("Show Neutral Count", true);
}
