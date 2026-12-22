using TouMarmo.Options;
using TouMarmo.Modules.Settings;
using MiraAPI.GameOptions.OptionTypes;
int checks=0;
void Check(bool v,string label){checks++;if(!v)throw new Exception(label);}
var o=new SilenceOptions();
Check(typeof(SilenceOptions).GetProperties().All(p=>p.Name!="Enabled"),"No duplicate enable switch");
Check(o.Chance.Value==0&&o.Chance.Min==0&&o.Chance.Max==100&&o.Chance.Step==5,"Chance 0-100%, default disabled");
Check(o.Amount.Value==1&&o.Amount.Min==1&&o.Amount.Max==24,"Player cap preserved");
foreach(float chance in new[]{0f,5f,15f,50f,100f})
{ o.Chance.Value=chance;Check(o.Chance.Value==chance,"Chance remains independently configurable");}
foreach(float amount in new[]{1f,2f,10f,24f})
{o.Amount.Value=amount;Check(o.Amount.Value==amount,"Player cap remains configurable");}
Check(o.GroupPriority==ModifierMenuOrder.Silence,"Silence uses assailant section");
var categories=new uint[]{
 ModifierMenuOrder.Alliance,ModifierMenuOrder.Universal,ModifierMenuOrder.UniversalMarmo,ModifierMenuOrder.Crewmate,
 ModifierMenuOrder.Impostor,ModifierMenuOrder.ImpostorMarmo,ModifierMenuOrder.SelfDestruct,
 ModifierMenuOrder.Assailant,ModifierMenuOrder.ExtraShots,ModifierMenuOrder.Silence,ModifierMenuOrder.Hiders,ModifierMenuOrder.Seekers};
Check(categories.SequenceEqual(categories.Order()),"Faction and utility groups remain contiguous");
Check(categories.Distinct().Count()==categories.Length,"No ambiguous sort priorities");
Check(o.GroupVisible(),"Classic mode visible");
TownOfUs.Options.RoleOptions.Classic=false;Check(!o.GroupVisible(),"Classic modifiers hidden in other modes");
Console.WriteLine($"PASS {checks} production Silence options and modifier menu order checks.");
namespace MiraAPI.Modifiers {}
namespace UnityEngine{public struct Color{public static Color gray=>new();}}
namespace MiraAPI.GameOptions{
 public enum MenuCategory{Modifiers}
 public abstract class AbstractOptionGroup{
  public abstract string GroupName{get;}
  public abstract MenuCategory ParentMenu{get;}
  public abstract uint GroupPriority{get;}
  public virtual UnityEngine.Color GroupColor=>new();
  public virtual Func<bool> GroupVisible=>()=>true;
 }
}
namespace MiraAPI.GameOptions.OptionTypes{
 public enum MiraNumberSuffixes{None,Percent}
 public class ModdedNumberOption{
 public float Value,Min,Max,Step;
 public ModdedNumberOption(string n,float v,float min,float max,float step,MiraNumberSuffixes suffix,string format){Value=v;Min=min;Max=max;Step=step;}
 }
}
namespace TownOfUs.Options{public static class RoleOptions{public static bool Classic=true;public static bool GetIsClassicRoleAssignment()=>Classic;}}
