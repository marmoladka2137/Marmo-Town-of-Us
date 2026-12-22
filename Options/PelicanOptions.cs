using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
namespace TouMarmo.Options;
public sealed class PelicanOptions : AbstractRoleOptionGroup<PelicanRole>
{
 public override string GroupName=>MiraLocaleManager.Get("TouMarmo.Role.Pelican","Pelican");
 public ModdedNumberOption SwallowCooldown {get;}=new("TouMarmo.Option.SwallowCooldown",25f,0f,120f,2.5f,"#","#",MiraNumberSuffixes.Seconds,null,halfIncrements:false);
 public ModdedNumberOption SwallowDelay {get;}=new("TouMarmo.Option.SwallowDelay",3f,0f,15f,.5f,"#","#",MiraNumberSuffixes.Seconds,null,halfIncrements:false);
 public ModdedNumberOption RequiredSwallows {get;}=new("TouMarmo.Option.RequiredSwallows",4f,1f,30f,1f,"#","#",MiraNumberSuffixes.None,null,halfIncrements:false);
 public ModdedNumberOption SwallowedSpeed {get;}=new("TouMarmo.Option.SwallowedSpeed",.85f,.1f,2f,.05f,"#","#",MiraNumberSuffixes.Multiplier,"0.00",halfIncrements:false);
 public ModdedToggleOption CanVent {get;}=new("TouMarmo.Option.PelicanCanVent",false);
 public ModdedToggleOption ReduceBelowFive {get;}=new("Reduce Required Swallows Below 5 Players",true) { Visible = () => false };
}
