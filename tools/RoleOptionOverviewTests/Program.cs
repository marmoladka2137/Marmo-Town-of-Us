using System.Collections.ObjectModel;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using TouMarmo.Patches;
using TouMarmo.Modules;
using TouMarmo.Options;
using TownOfUs.Roles.Neutral;

class TimeLord{}class Executioner{}class Jester{}
class Group(Type type,params IModdedOption[] options):AbstractOptionGroup{
 public override Type OptionableType=>type;
 public void Attach()=>Children=options.ToList().AsReadOnly();
}
class SummaryGroup:AbstractOptionGroup,ISummarizedOptions{
 public IReadOnlySet<StringNames> WikiHiddenOptionKeys=>new HashSet<StringNames>{StringNames.Summary,StringNames.Secret};
 public IEnumerable<string> GetWikiOptionSummaryLines()=>new[]{"Summary: combined",""};
}
static class Program{
 static int checks;static void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
 static Group Add(Type type,params IModdedOption[] options){var g=new Group(type,options);g.Attach();ModdedOptionsManager.Groups.Add(g);return g;}
 static int Occurs(string text,string token)=>text.Split(token).Length-1;
 public static void Main(){
  ModdedOptionsManager.Groups.Clear();
  var cooldown=new ModdedNumberOption{StringName=StringNames.Cooldown,Value=25};var risk=new ModdedNumberOption{StringName=StringNames.Risk,Value=42};var invisible=new ModdedNumberOption{StringName=StringNames.Unused,Value=99,Visible=()=>false};
  Add(typeof(TimeLord),cooldown);Add(typeof(TimeLord),risk,invisible);
  var output="native";Check(!RoleOptionTextOverviewPatch.Prefix(typeof(TimeLord),ref output),"Multiple role groups use combined overview");Check(output.Contains("Cooldown: 25%")&&output.Contains("Risk: 42%"),"Time Lord risk appears alongside native settings");Check(!output.Contains("Unused"),"Hidden options remain hidden");Check(Occurs(output,"<b><color=#29D7B5>Options")==1,"Single native Options header");
  ReadOnlyCollection<IModdedOption>? list=null;RoleOptionListOverviewPatch.Postfix(typeof(TimeLord),ref list);Check(list!.Contains(risk)&&ReferenceEquals(list[1],risk),"Overview contains original synchronized option instance");Check(risk.Value==42&&cooldown.Value==25,"Reading never changes values");
  risk.Value=17;RoleOptionTextOverviewPatch.Prefix(typeof(TimeLord),ref output);Check(output.Contains("Risk: 17%")&&!output.Contains("Risk: 42%"),"Next read shows updated host value, no stale text cache");
  Add(typeof(TimeLord),risk);RoleOptionTextOverviewPatch.Prefix(typeof(TimeLord),ref output);Check(Occurs(output,"Risk:")==1,"Same option object appears once");RoleOptionListOverviewPatch.Postfix(typeof(TimeLord),ref list);Check(list!.Count==3,"Duplicate registration does not duplicate list entries");
  foreach(var type in new[]{typeof(Executioner),typeof(Jester)}){Add(type,new ModdedToggleOption(StringNames.Enabled,true));Add(type,new ModdedToggleOption(StringNames.Second,false));RoleOptionTextOverviewPatch.Prefix(type,ref output);Check(output.Contains("Enabled: True")&&output.Contains("Second: False"),"Other reworked roles combine both groups");}
  output="untouched";Check(RoleOptionTextOverviewPatch.Prefix(typeof(string),ref output)&&output=="untouched","No groups retains native behavior");Add(typeof(string),cooldown);Check(RoleOptionTextOverviewPatch.Prefix(typeof(string),ref output)&&output=="untouched","Single group retains native behavior and formatting");
  var summary=new SummaryGroup{Children=new List<IModdedOption>{new ModdedNumberOption{StringName=StringNames.Summary,Value=10},new ModdedNumberOption{StringName=StringNames.Secret,Value=11}}.AsReadOnly()};
  var text=RoleOptionOverview.Text(new[]{summary});Check(text.Contains("Summary: combined")&&!text.Contains("Secret")&&Occurs(text,"combined")==1,"Native summary provider replaces hidden keys once");
  var finite=new ModdedNumberOption{StringName=StringNames.Number,Value=0,ZeroWordValue="Unlimited"};var pick=new ModdedEnumOption{StringName=StringNames.Choice,Value=1,Values=new[]{"off","on"}};var g=new Group(typeof(object),finite,pick);g.Attach();text=RoleOptionOverview.Text(new[]{g});Check(text.Contains("Number: Unlimited")&&text.Contains("Choice: on"),"Number special values and enum labels preserved");finite.Value=-1;finite.NegativeWordValue="Unlimited negative";text=RoleOptionOverview.Text(new[]{g});Check(text.Contains("Number: Unlimited negative"),"Negative special value preserved");
  var pestOptions=OptionGroupSingleton<MeetingGuessingOptions>.Instance;Check(pestOptions.OptionableType==typeof(PestilenceRole)&&pestOptions.ParentMenu==MenuCategory.Roles,"Existing saved toggle now belongs to Pestilence role");Check(pestOptions.GroupName=="Pestilence","Own Pestilence group title");Check(!pestOptions.PestilenceGuessable.Value,"Default guessing remains disabled");
  foreach(var enabled in new[]{false,true}){
   pestOptions.PestilenceGuessable.Value=enabled;bool result=!enabled;PestilenceGuessability.Postfix(ref result);Check(result==enabled,"Role getter uses saved Pestilence toggle");result=!enabled;Check(!AssassinPestilenceGuess.Prefix(new PestilenceRole(),ref result)&&result==enabled,"Assassin uses same toggle");result=true;Check(AssassinPestilenceGuess.Prefix(new RoleBehaviour(),ref result)&&result,"Other role guessing untouched");
   TownOfUs.Utilities.MiscUtils.AllRegisteredRoles=new(){new PestilenceRole()};IEnumerable<RoleBehaviour> roles=new[]{new PlaguebearerRole()};PestilenceGuessMenu.Postfix(ref roles);Check(roles.Any(r=>r is PestilenceRole)==enabled,"Guess menu follows toggle");
  }
  Console.WriteLine($"PASS {checks} production combined option overview and Pestilence option/guessing checks with API doubles. No Unity UI or live network test.");
 }
}
