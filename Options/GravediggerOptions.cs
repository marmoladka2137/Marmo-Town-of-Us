using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using TouMarmo.Modules.Gravedigger;
using MiraAPI.GameOptions.OptionTypes;
using TouMarmo.Roles;
namespace TouMarmo.Options;

public sealed class GravediggerOptions : AbstractRoleOptionGroup<GravediggerRole>
{
    public override string GroupName => "Gravedigger";
    [ModdedEnumOption<BurialCompletionMode>("After Required Bodies", (BurialCompletionMode[]?)null, ["Win Without Ending Game", "End Game And Win", "Nothing", "Choose Buried Role And Win"])]
    public BurialCompletionMode AfterRequiredBodies { get; set; } = BurialCompletionMode.EndGameAndWin;
    public ModdedNumberOption RequiredBodies { get; } = new("Bodies Required to Win", 3f, 1f, 30f, 1f, "#", "#", MiraNumberSuffixes.None, "0", halfIncrements: false);
    public ModdedNumberOption BuryCooldown { get; } = new("Bury Cooldown", 15f, 0f, 120f, 2.5f, "#", "#", MiraNumberSuffixes.Seconds, null, halfIncrements: false);
    public ModdedToggleOption ShowBodyArrows { get; } = new("TouMarmo.Option.GravediggerShowBodyArrows", true);
    public ModdedToggleOption ScaleRequiredBodies { get; } = new("Scale Bodies Required With Alive Players", true) { Visible = () => false };
}
