using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
namespace TouMarmo.Options;

public sealed class EnigmaOptions : AbstractRoleOptionGroup<EnigmaRole>
{
    public override string GroupName => "Enigma";
    public ModdedNumberOption Cooldown { get; } = new("Inspect Cooldown",15,5,60,2.5f,MiraNumberSuffixes.Seconds,"0.0");
    public ModdedNumberOption Common { get; } = new("Common Tasks",0,0,4,1,MiraNumberSuffixes.None,"0");
    public ModdedNumberOption Short { get; } = new("Short Tasks",2,0,8,1,MiraNumberSuffixes.None,"0");
    public ModdedNumberOption Long { get; } = new("Long Tasks",0,0,4,1,MiraNumberSuffixes.None,"0");
}
