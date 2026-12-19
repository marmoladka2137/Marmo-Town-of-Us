using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
namespace TouMarmo.Options;
public sealed class CowboyOptions:AbstractRoleOptionGroup<CowboyRole>
{
    public override string GroupName=>"Cowboy";
    public ModdedNumberOption ShootCooldown {get;}=new("Shoot Cooldown",30,5,120,2.5f,MiraNumberSuffixes.Seconds,"0.0");
    public ModdedNumberOption ShootDuration {get;}=new("Shoot Duration",5,1,30,1,MiraNumberSuffixes.Seconds,"0");
    public ModdedNumberOption Vision {get;}=new("Cowboy Vision",1,.25f,5,.25f,MiraNumberSuffixes.Multiplier,"0.00");
}
