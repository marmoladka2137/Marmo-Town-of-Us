// Keep the exact option object shared by the UI, configuration, RPC sync and gameplay.
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
namespace TouMarmo.Options;
// Keep the type/property names so existing configuration values and presets survive.
public sealed class MeetingGuessingOptions : AbstractRoleOptionGroup<TownOfUs.Roles.Neutral.PestilenceRole>
{
    public override string GroupName => MiraLocaleManager.Get("TownOfUsMira.Role.Pestilence", "Pestilence");
    public ModdedToggleOption PestilenceGuessable { get; } = new("Pestilence Can Be Guessed", false);
}

