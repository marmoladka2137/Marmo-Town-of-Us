global using MiraAPI.Translation;
using System.Collections.ObjectModel;
using System.Reflection;
using MiraAPI.GameOptions;

namespace HarmonyLib {
 public enum MethodType{Getter}
 public class HarmonyPatch:Attribute{public HarmonyPatch(Type type,string name){}public HarmonyPatch(Type type,string name,MethodType method){}}
 public class HarmonyPrefix:Attribute{}public class HarmonyPostfix:Attribute{}
 public static class AccessTools{public static FieldInfo Field(Type type,string name)=>type.GetField(name,BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public)!;}
}
public enum StringNames{Cooldown,Risk,Enabled,Unused,Summary,Secret,Second,Choice,Number}
public class TranslationController{public static TranslationController Instance=new();public string GetString(StringNames key)=>key.ToString();}
public class RoleBehaviour{public static implicit operator bool(RoleBehaviour? r)=>r is not null;}
namespace TownOfUs.Roles.Neutral{public class PestilenceRole:RoleBehaviour{public bool IsGuessable=>false;}public class PlaguebearerRole:RoleBehaviour{}}
namespace TownOfUs.Modifiers.Game.Assailant{public class AssassinModifier{}}
namespace TownOfUs.Utilities{public static class MiscUtils{public static List<RoleBehaviour> AllRegisteredRoles=new();public static IEnumerable<RoleBehaviour> GetPotentialRoles()=>Array.Empty<RoleBehaviour>();}}
namespace MiraAPI.Utilities{public static class Helpers{public static ReadOnlyCollection<IModdedOption>? GetModdedOptionsForType(Type type)=>null;public static string GetOptionsText(Type type)=>"native";}}
namespace MiraAPI.Translation{public static class MiraLocaleManager{public static string Get(string key,string? fallback=null)=>fallback??key;}}
namespace MiraAPI.GameOptions.Attributes{public class Placeholder{}}
namespace MiraAPI.GameOptions {
 public interface IModdedOption{Func<bool> Visible{get;} StringNames StringName{get;} Type GetValueType()=>typeof(object); string GetDisplayValue()=>"";}
 public interface ISummarizedOptions{IReadOnlySet<StringNames> WikiHiddenOptionKeys{get;}IEnumerable<string> GetWikiOptionSummaryLines();}
 public enum MenuCategory{Game,Roles}
 public class AbstractOptionGroup{public virtual string GroupName=>"";public virtual Type? OptionableType=>null;public virtual MenuCategory ParentMenu=>MenuCategory.Game;public ReadOnlyCollection<IModdedOption> Children{get;set;}=new List<IModdedOption>().AsReadOnly();}
 public class AbstractRoleOptionGroup<T>:AbstractOptionGroup{public override Type OptionableType=>typeof(T);public override MenuCategory ParentMenu=>MenuCategory.Roles;}
 public static class ModdedOptionsManager{internal static List<AbstractOptionGroup> Groups=new();}
 public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}
}
namespace MiraAPI.GameOptions.OptionTypes {
 public class ModdedToggleOption:IModdedOption{
  public ModdedToggleOption(string title,bool value){Title=title;Value=value;}public ModdedToggleOption(StringNames key,bool value){StringName=key;Value=value;}
  public string Title="";public StringNames StringName{get;set;}public bool Value;public Func<bool> Visible{get;set;}=()=>true;
 }
 public class ModdedEnumOption:IModdedOption{public StringNames StringName{get;set;}public int Value;public string[] Values={"a","b"};public Type GetValueType()=>typeof(StringNames);public string GetDisplayValue()=>Values[Value];public Func<bool> Visible{get;set;}=()=>true;}
 public class NumberData{public string GetValueString(float value)=>value.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+"%";}
 public class ModdedNumberOption:IModdedOption{public StringNames StringName{get;set;}public float Value;public string NegativeWordValue="#",ZeroWordValue="#";public NumberData Data=new();public Func<bool> Visible{get;set;}=()=>true;}
}
