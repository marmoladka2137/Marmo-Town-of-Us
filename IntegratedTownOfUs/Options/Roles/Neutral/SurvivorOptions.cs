using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUs.Roles.Neutral;

namespace TownOfUs.Options.Roles.Neutral;

public sealed class SurvivorOptions : AbstractRoleOptionGroup<SurvivorRole>
{
    public override string GroupName => MiraLocaleManager.Get("TownOfUsMira.Role.Survivor", "Survivor");

    [ModdedNumberOption("Check Cooldown", 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float CheckCooldown { get; set; } = 25f;

    [ModdedNumberOption("Checks Per Round", 0f, 30f, 1f, MiraNumberSuffixes.None, "0", zeroInfinity: true)]
    public float ChecksPerRound { get; set; } = 1f;

    [ModdedToggleOption("Can Join Impostors")]
    public bool CanJoinImpostors { get; set; } = true;

    [ModdedToggleOption("Can Join Neutrals")]
    public bool CanJoinNeutrals { get; set; } = true;

    [ModdedToggleOption("TouOptionSurvivorScatterEnabled")]
    public bool ScatterOn { get; set; } = false;

    public ModdedNumberOption ScatterTimer { get; } =
        new("TouOptionSurvivorScatterTimer", 25f, 5f, 120f, 2.5f, MiraNumberSuffixes.Seconds, "0.0")
        {
            Visible = () => OptionGroupSingleton<SurvivorOptions>.Instance.ScatterOn
        };
}
