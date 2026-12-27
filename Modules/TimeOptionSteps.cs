using HarmonyLib;
using MiraAPI.GameOptions;
using UnityEngine;
namespace TouMarmo.Modules;

// HarmonyX executes all prefixes even if an earlier prefix returned false.
// Temporarily supply the step to the native/Mira handler instead of performing
// a second edit or sending another OnValueChanged notification ourselves.
[HarmonyPatch]
internal static class TimeOptionSteps
{
    internal static float Next(float value,float min,float max,bool increase,bool precise)
    {
        float step=precise ? 1f : 5f;
        return Math.Clamp(value+(increase ? step : -step),min,max);
    }

    private static void ConfigureIncrement(NumberOption option,bool increase,out float? previousIncrement)
    {
        previousIncrement=null;
        bool seconds = option.SuffixType == NumberSuffixes.Seconds;
        bool scalar = option.SuffixType == NumberSuffixes.Multiplier;
        if (!seconds && !scalar) return;
        bool left=Input.GetKey(KeyCode.LeftShift);
        bool precise=left||Input.GetKey(KeyCode.RightShift);
        bool halfStep = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        if (!seconds && !precise && !halfStep) return;
        previousIncrement = option.Increment;
        if (seconds && option.FormatString is "0" or "0.0") option.FormatString = "0.##";
        bool hasComponent=option.TryGetComponent<MiraNumberOptionComponent>(out var component);
        bool tuneUpDuration=hasComponent && component.NumberOption?.Title == Options.MechanicOptions.ReductionDurationTitle;
        // Fit the last step inside the range so Mira does not wrap to the
        // opposite boundary when only part of a step remains.
        float step = halfStep ? 0.5f : precise ? 1f : tuneUpDuration ? option.Increment : 5f;
        float target = Math.Clamp(option.Value + (increase ? step : -step), option.ValidRange.min, option.ValidRange.max);
        float delta=MathF.Abs(target-option.Value);
        // Mira halves the increment for Left Shift on eligible custom options.
        // Compensate only for that existing behavior; Right Shift and vanilla
        // settings already consume the requested delta directly.
        if(left && hasComponent && component.ShiftIncrementToggle)
            delta*=2f;
        option.Increment=delta;
    }

    private static void Restore(NumberOption option,float? previousIncrement)
    {
        if(previousIncrement.HasValue && option!=null)option.Increment=previousIncrement.Value;
    }

    [HarmonyPrefix,HarmonyPriority(Priority.First),HarmonyPatch(typeof(NumberOption),nameof(NumberOption.Increase))]
    private static void Increase(NumberOption __instance,out float? __state)=>ConfigureIncrement(__instance,true,out __state);

    [HarmonyPrefix,HarmonyPriority(Priority.First),HarmonyPatch(typeof(NumberOption),nameof(NumberOption.Decrease))]
    private static void Decrease(NumberOption __instance,out float? __state)=>ConfigureIncrement(__instance,false,out __state);

    // Restore even if a different handler throws; the original exception is
    // left intact. Stored option increments and configuration are not changed.
    [HarmonyFinalizer,HarmonyPriority(Priority.Last),HarmonyPatch(typeof(NumberOption),nameof(NumberOption.Increase))]
    private static void AfterIncrease(NumberOption __instance,float? __state)=>Restore(__instance,__state);

    [HarmonyFinalizer,HarmonyPriority(Priority.Last),HarmonyPatch(typeof(NumberOption),nameof(NumberOption.Decrease))]
    private static void AfterDecrease(NumberOption __instance,float? __state)=>Restore(__instance,__state);
}
