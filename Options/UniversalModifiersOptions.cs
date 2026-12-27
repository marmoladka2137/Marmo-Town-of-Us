// Keep the exact option object shared by the UI, configuration, RPC sync and gameplay.
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;

namespace TouMarmo.Options;

public sealed class UniversalModifiersOptions : AbstractOptionGroup
{
    public override string GroupName => "Universal Modifiers — MTOU";
    public override Func<bool> GroupVisible => () => TownOfUs.Options.RoleOptions.GetIsClassicRoleAssignment();
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override uint GroupPriority => TouMarmo.Modules.Settings.ModifierMenuOrder.UniversalMarmo;

    public ModdedNumberOption OvertimeChance { get; } = new("Overtime Chance", 0, 0, 100, 5, "#", "#", MiraNumberSuffixes.Percent, null, halfIncrements: false);
    public ModdedNumberOption OvertimeAmount { get; } = new("Overtime Amount", 1, 0, 15, 1, "#", "#", MiraNumberSuffixes.None, "0", halfIncrements: true);
    public ModdedNumberOption OvertimePerMeeting { get; } = new("Overtime Reduction Per Meeting", 5, 1, 25, 1, "#", "#", MiraNumberSuffixes.Percent, "0", halfIncrements: false);
    public ModdedNumberOption OvertimeMaximum { get; } = new("Overtime Maximum Reduction", 30, 5, 90, 5, "#", "#", MiraNumberSuffixes.Percent, "0", halfIncrements: false);

    public ModdedNumberOption BalloonAmount { get; } = new("ComposterAddon.Option.BalloonAmount", 1f, 0f, 15f, 1f, "#", "#", MiraNumberSuffixes.None, "0", halfIncrements: true);


    public ModdedNumberOption BalloonChance { get; } = new("ComposterAddon.Option.BalloonChance", 0f, 0f, 100f, 5f, "#", "#", MiraNumberSuffixes.Percent, null, halfIncrements: false);
public ModdedNumberOption BalloonDuration { get; } = new("ComposterAddon.Option.BalloonDuration", 3f, 1f, 15f, 0.5f, "#", "#", MiraNumberSuffixes.Seconds, null, halfIncrements: false);


    public ModdedNumberOption KemadaAmount { get; } = new("TouMarmo.Option.KemadaAmount", 1f, 0f, 15f, 1f, "#", "#", MiraNumberSuffixes.None, "0", halfIncrements: true);


    public ModdedNumberOption KemadaChance { get; } = new("TouMarmo.Option.KemadaChance", 0f, 0f, 100f, 5f, "#", "#", MiraNumberSuffixes.Percent, null, halfIncrements: false);
public ModdedToggleOption KemadaGuessable { get; } = new("Kemada Can Be Guessed", true);

    public ModdedNumberOption BigBrainChance { get; } = new("Big Brain Chance", 0f, 0, 100, 5, "#", "#", MiraNumberSuffixes.Percent, null, halfIncrements: false);
public ModdedNumberOption BigBrainAmount { get; } = new("Big Brain Maximum Players", 1, 0, 15, 1, "#", "#", MiraNumberSuffixes.None, null, halfIncrements: true);

    public ModdedNumberOption BigBrainDetections { get; } = new("Big Brain Detections Per Round", 3, 0f, 30f, 1f, "∞", "#", MiraNumberSuffixes.None, null, halfIncrements: true);

    public ModdedToggleOption BigBrainFailed { get; } = new("Big Brain Detects Failed Abilities", false);
public ModdedToggleOption BigBrainCrew { get; } = new("Big Brain For Crewmates", true);

    public ModdedToggleOption BigBrainImpostor { get; } = new("Big Brain For Impostors", true);

    public ModdedToggleOption BigBrainNeutral { get; } = new("Big Brain For Neutrals", true);


    public ModdedNumberOption HungerAmount { get; } = new("Hunger Maximum Players", 1f, 0f, 15f, 1f, "#", "#", MiraNumberSuffixes.None, null, halfIncrements: true);
    public ModdedNumberOption HungerChance { get; } = new("Hunger Chance", 0f, 0f, 100f, 5f, "#", "#", MiraNumberSuffixes.Percent, null, halfIncrements: false);
    public ModdedNumberOption HungerSpeedPerReport { get; } = new("Hunger Speed Added Per Body Report", .25f, 0f, 2f, .05f, "#", "#", MiraNumberSuffixes.None, "0.00", halfIncrements: false);

    public ModdedNumberOption SwapAmount { get; } = new("Swap Maximum Players", 1f, 0f, 15f, 1f, "#", "#", MiraNumberSuffixes.None, null, halfIncrements: true);
    public ModdedNumberOption SwapChance { get; } = new("Swap Chance", 0f, 0f, 100f, 5f, "#", "#", MiraNumberSuffixes.Percent, null, halfIncrements: false);
    public ModdedNumberOption OpenBookChance { get; } = new("Open Book Chance", 0, 0, 100, 5,
        "#", "#", MiraNumberSuffixes.Percent, "0", halfIncrements: false);
    public ModdedNumberOption OpenBookAmount { get; } = new("Open Book Amount", 1, 1, 15, 1,
        "#", "#", MiraNumberSuffixes.None, "0", halfIncrements: false);
}
