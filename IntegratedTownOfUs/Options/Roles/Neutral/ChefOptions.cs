using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUs.Roles.Neutral;

namespace TownOfUs.Options.Roles.Neutral;

public sealed class ChefOptions : AbstractRoleOptionGroup<ChefRole>
{
    public override string GroupName => MiraLocaleManager.Get("TownOfUsMira.Role.Chef", "Chef");

    [ModdedEnumOption<TouMarmo.Modules.LoanCompletionMode>("After Required Servings", (TouMarmo.Modules.LoanCompletionMode[]?)null, ["End Game And Win", "Win With Others", "Nothing"])]
    public TouMarmo.Modules.LoanCompletionMode CompletionMode { get; set; } = TouMarmo.Modules.LoanCompletionMode.WinWithOthers;

    [ModdedNumberOption("TouOptionChefCookCooldown", 5f, 120f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float CookCooldown { get; set; } = 25f;

    [ModdedNumberOption("TouOptionChefServeCooldown", 5f, 120f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float ServeCooldown { get; set; } = 25f;

    [ModdedToggleOption("TouOptionChefLinkedCooldowns")]
    public bool ResetCooldowns { get; set; } = true;

    [ModdedNumberOption("TouOptionChefServingAmount", 1f, 30f)]
    public float ServingsNeeded { get; set; } = 3f;

    public ModdedNumberOption SideEffectDuration { get; set; } =
        new("TouOptionChefServingSideEffects", 60f, 0f, 120f, 10f, MiraNumberSuffixes.Seconds);

    [ModdedToggleOption("TouOptionChefArrowsToBodies")]
    public bool ChefArrows { get; set; } = true;

    public ModdedNumberOption ChefArrowDelay { get; set; } =
        new("TouOptionChefArrowDelay", 0.5f, 0f, 15f, 0.5f, MiraNumberSuffixes.Seconds, "0.0")
        {
            Visible = () => OptionGroupSingleton<ChefOptions>.Instance.ChefArrows
        };

    public ModdedNumberOption ChefArrowDuration { get; set; } =
        new("TouOptionChefArrowDuration", 10f, 0.5f, 15f, 0.5f, MiraNumberSuffixes.Seconds, "0.0", zeroInfinity: true)
        {
            Visible = () => OptionGroupSingleton<ChefOptions>.Instance.ChefArrows
        };

    [ModdedToggleOption("TouOptionNeutAnonymousVictoryWin")]
    public bool ChefAnonymizeWin { get; set; } = false;
}