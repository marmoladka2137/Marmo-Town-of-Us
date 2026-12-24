using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;

namespace TouMarmo.Options;
public sealed class LoanSharkOptions : AbstractRoleOptionGroup<LoanSharkRole>
{
    public override string GroupName => "Loan Shark";
    [ModdedEnumOption<LoanCompletionMode>("After Required Loans", (LoanCompletionMode[]?)null, ["End Game And Win", "Win With Others", "Nothing"])]
    public LoanCompletionMode AfterRequiredLoans { get; set; } = LoanCompletionMode.EndGameAndWin;
    public ModdedNumberOption Delay { get; } = new("Loan Delay", 3, 0, 30, 1, MiraNumberSuffixes.Seconds, "0.0");
    public ModdedNumberOption Cooldown { get; } = new("Loan Cooldown", 25, 5, 60, 2.5f, MiraNumberSuffixes.Seconds, "0.0");
    public ModdedNumberOption SpeedBonus { get; } = new("Speed Bonus", 15, 5, 100, 5, MiraNumberSuffixes.Percent, "0");
    public ModdedNumberOption Required { get; } = new("Loans Required To Win", 4, 1, 30, 1, MiraNumberSuffixes.None, "0");
}
