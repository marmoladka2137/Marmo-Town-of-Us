// Keep the exact option object shared by the UI, configuration, RPC sync and gameplay.
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using TouMarmo.Roles;

namespace TouMarmo.Options;

public sealed class GamblerOptions : AbstractRoleOptionGroup<GamblerRole>
{
    public override string GroupName => MiraLocaleManager.Get("TouMarmo.Role.Gambler", "Gambler");

    [ModdedEnumOption<TouMarmo.Modules.LoanCompletionMode>("After Successful Cash Out", (TouMarmo.Modules.LoanCompletionMode[]?)null, ["End Game And Win", "Win With Others", "Nothing"])]
    public TouMarmo.Modules.LoanCompletionMode CompletionMode { get; set; } = TouMarmo.Modules.LoanCompletionMode.WinWithOthers;

    public ModdedNumberOption RequiredKills { get; } = new("Cash Out Kills Required", 1, 1, 30, 1, MiraNumberSuffixes.None, "0");
    public ModdedNumberOption MaxMarks { get; } = new("TouMarmo.Option.MaxMarks", 3f, 0f, 30f, 1f, "∞", "#", MiraNumberSuffixes.None, "0", halfIncrements: true);


    public ModdedNumberOption ShootCooldown { get; } = new("TouMarmo.Option.ShootCooldown", 15f, 5f, 120f, 5f, "#", "#", MiraNumberSuffixes.Seconds, null, halfIncrements: false);

}

