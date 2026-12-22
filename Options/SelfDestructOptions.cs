using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Modifiers;
namespace TouMarmo.Options;
public sealed class SelfDestructOptions:AbstractOptionGroup
{
    public override string GroupName => "Impostor Modifiers — Self-Destruct";
    public override Func<bool> GroupVisible => () => TownOfUs.Options.RoleOptions.GetIsClassicRoleAssignment();
    public override UnityEngine.Color GroupColor => TownOfUs.TownOfUsColors.Impostor;
    public override MenuCategory ParentMenu=>MenuCategory.Modifiers;
    public override uint GroupPriority => TouMarmo.Modules.Settings.ModifierMenuOrder.SelfDestruct;
    public ModdedNumberOption Amount {get;}=new("Self-Destruct Amount",1,0,15,1,MiraNumberSuffixes.None,"0");
    public ModdedNumberOption Chance {get;}=new("Self-Destruct Chance",0,0,100,5,MiraNumberSuffixes.Percent,"0");
    public ModdedNumberOption Radius {get;}=new("Explosion Radius",1,.25f,10,.25f,MiraNumberSuffixes.None,"0.00");
    public ModdedToggleOption AllowFirstRound {get;}=new("Allow First Round Activation",false);
}
