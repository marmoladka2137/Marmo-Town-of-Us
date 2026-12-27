using HarmonyLib;
using System.Runtime.CompilerServices;
using TouMarmo.Modules;
int checks=0;
void Check(bool v,string why){checks++;if(!v)throw new Exception(why);}
var mira=new Harmony("test.mira.options");mira.CreateClassProcessor(typeof(MiraOptions)).Patch();
var mod=new Harmony("test.marmo.options");mod.CreateClassProcessor(typeof(TimeOptionSteps)).Patch();
foreach(var method in new[]{nameof(NumberOption.Increase),nameof(NumberOption.Decrease)})
 foreach(var patch in Harmony.GetPatchInfo(typeof(NumberOption).GetMethod(method)!).Prefixes)
  Console.WriteLine($"{method}: {patch.owner} {patch.PatchMethod.Name} priority={patch.priority}");
foreach(bool half in new[]{true,false})
foreach(float originalIncrement in new[]{.5f,1f,2.5f,5f,10f})
foreach(float start in new[]{1f,6f,12.5f,20f,31f})
foreach(var shift in new[]{UnityEngine.KeyCode.None,UnityEngine.KeyCode.LeftShift,UnityEngine.KeyCode.RightShift})
{
 UnityEngine.Input.Pressed=shift;float step=shift==UnityEngine.KeyCode.None?5:1;
 var o=new NumberOption{Value=start,Increment=originalIncrement,SuffixType=NumberSuffixes.Seconds,Half=half};
 o.Increase();
 Check(o.Value==start+step,$"Single patched Increase: expected {start+step}, got {o.Value}; old step {originalIncrement}; shift {shift}; Mira {o.MiraCalls}; native {o.NativeCalls}; callbacks {o.Changes}");
 Check(o.Changes==1&&o.Synced==start+step,"One update callback synchronizes the final value");
 Check(o.NativeCalls==0&&o.MiraCalls==1,"Mira alone edits the custom value");
 Check(o.Increment==originalIncrement,"Original configured increment restored");
 o.Decrease();
 Check(o.Value==start&&o.Changes==2&&o.Synced==start,"Single patched Decrease reverses same step");
}
UnityEngine.Input.Pressed=UnityEngine.KeyCode.None;
var tuneUp=new NumberOption{Value=1.5f,Increment=.5f,SuffixType=NumberSuffixes.Seconds,Title="Reduction Duration"};
tuneUp.Increase();
Check(tuneUp.Value==2f,"Mechanic reduction duration allows half-second menu steps");
UnityEngine.Input.Pressed=UnityEngine.KeyCode.LeftShift;
tuneUp.Decrease();
Check(tuneUp.Value==1f,"Shift subtracts one second from Mechanic duration");
UnityEngine.Input.Pressed=UnityEngine.KeyCode.None;
foreach (var key in new[]{UnityEngine.KeyCode.LeftControl,UnityEngine.KeyCode.RightControl})
{
 UnityEngine.Input.Pressed=key;
 var seconds=new NumberOption{Value=12.5f,Increment=5,SuffixType=NumberSuffixes.Seconds};
 seconds.Increase();Check(seconds.Value==13f && seconds.Changes==1,"Control increases by half a second");
 seconds.Decrease();Check(seconds.Value==12.5f && seconds.Changes==2,"Control decreases by half a second");
 var multiplier=new NumberOption{Value=1.5f,Increment=.25f,SuffixType=NumberSuffixes.Multiplier};
 multiplier.Increase();Check(multiplier.Value==2f,"Control increases multiplier by half");
 UnityEngine.Input.Pressed=UnityEngine.KeyCode.LeftShift;
 multiplier.Increase();Check(multiplier.Value==3f,"Shift increases multiplier by one");
}
UnityEngine.Input.Pressed=UnityEngine.KeyCode.None;
var capped=new NumberOption{Value=58,SuffixType=NumberSuffixes.Seconds};capped.Increase();
Check(capped.Value==60&&capped.Changes==1,"Maximum remains enforced");
var vanilla=new NumberOption{Value=10,Increment=3,SuffixType=NumberSuffixes.Other,Custom=false};vanilla.Increase();
Check(vanilla.Value==13&&vanilla.NativeCalls==1&&vanilla.Changes==1,"Non-time vanilla settings retain native behavior");
var custom=new NumberOption{Value=10,Increment=3,SuffixType=NumberSuffixes.Other,Custom=true};custom.Increase();
Check(custom.Value==13&&custom.MiraCalls==1&&custom.NativeCalls==0&&custom.Changes==1,"Non-time custom settings retain Mira behavior");
foreach(var shift in new[]{UnityEngine.KeyCode.None,UnityEngine.KeyCode.LeftShift,UnityEngine.KeyCode.RightShift})
{
 UnityEngine.Input.Pressed=shift;
 var native=new NumberOption{Value=12.5f,Increment=10,Custom=false,SuffixType=NumberSuffixes.Seconds};
 native.Increase();float step=shift==UnityEngine.KeyCode.None?5:1;
 Check(native.Value==12.5f+step&&native.NativeCalls==1&&native.MiraCalls==0&&native.Changes==1,"Vanilla seconds use one native edit");
 Check(native.Increment==10,"Vanilla increment restored");
}
UnityEngine.Input.Pressed=UnityEngine.KeyCode.None;
var repeated=new NumberOption{Value=1,Increment=10,SuffixType=NumberSuffixes.Seconds};
for(int n=1;n<=5;n++){repeated.Increase();Check(repeated.Value==1+5*n&&repeated.Changes==n,"Every repeated click adds exactly five once");}
var throwing=new NumberOption{Value=10,Increment=2.5f,SuffixType=NumberSuffixes.Seconds};
throwing.OnValueChanged=_=>throw new InvalidOperationException("test callback failure");
bool propagated=false;try{throwing.Increase();}catch(InvalidOperationException){propagated=true;}
Check(propagated&&throwing.Increment==2.5f,"Failure preserves the exception and restores the original increment");
Console.WriteLine($"PASS {checks} real Harmony composition checks against native/Mira API doubles; no game started.");
public enum NumberSuffixes{Seconds,Other,Multiplier,Distance}
public class Range{public float min=0,max=60;}
public class NumberOption
{
 public string FormatString="0";
 public float Value,Increment=1,Synced;public int Changes,NativeCalls,MiraCalls;public bool Custom=true,Half=true;
 public NumberSuffixes SuffixType;public Range ValidRange=new();
 public string Title="";
 public Action<NumberOption> OnValueChanged=o=>{o.Changes++;o.Synced=o.Value;};
 public bool TryGetComponent<T>(out T component)
 {
  component=Custom?(T)(object)new MiraAPI.GameOptions.MiraNumberOptionComponent{ShiftIncrementToggle=Half,NumberOption=new(){Title=Title}}:default!;
  return Custom;
 }
 public void AdjustButtonsActiveState(){}
 [MethodImpl(MethodImplOptions.NoInlining)]public void Increase(){NativeCalls++;Value+=Increment;OnValueChanged(this);}
 [MethodImpl(MethodImplOptions.NoInlining)]public void Decrease(){NativeCalls++;Value-=Increment;OnValueChanged(this);}
}
namespace UnityEngine{public enum KeyCode{None,LeftShift,RightShift,LeftControl,RightControl}public static class Input{public static KeyCode Pressed;public static bool GetKey(KeyCode k)=>Pressed==k;}}
[HarmonyPatch]
public static class MiraOptions
{
 // Same control-flow as the installed MiraAPI NumberIncrease/NumberDecrease prefixes.
 [HarmonyPrefix,HarmonyPatch(typeof(NumberOption),nameof(NumberOption.Increase))]
 public static bool Increase(NumberOption __instance)=>Edit(__instance,true);
 [HarmonyPrefix,HarmonyPatch(typeof(NumberOption),nameof(NumberOption.Decrease))]
 public static bool Decrease(NumberOption __instance)=>Edit(__instance,false);
 private static bool Edit(NumberOption option,bool increase)
 {
  if(!option.Custom)return true;option.MiraCalls++;
  float step=option.Increment;if(UnityEngine.Input.GetKey(UnityEngine.KeyCode.LeftShift)&&option.Half)step/=2;
  option.Value+=increase?step:-step;option.OnValueChanged(option);option.AdjustButtonsActiveState();return false;
 }
}

namespace MiraAPI.GameOptions{public class MiraNumberOptionComponent{public bool ShiftIncrementToggle;public NumberOptionMetadata? NumberOption;}public class NumberOptionMetadata{public string Title="";}}
namespace TouMarmo.Options{public static class MechanicOptions{public const string ReductionDurationTitle="Reduction Duration";}}
