using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;

namespace TouMarmo.Patches;

// MiraAPI's editable role menu combines all groups, but its read-only helper
// selects only the first one. Keep the same option instances and synced values.
public static class RoleOptionOverview
{
    private static readonly FieldInfo? GroupsField = AccessTools.Field(typeof(ModdedOptionsManager), "Groups");
    private static readonly Regex TrailingZero = new(@"\.0+(?!\d)", RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));

    public static AbstractOptionGroup[] Groups(Type type) =>
        ((IEnumerable<AbstractOptionGroup>?)GroupsField?.GetValue(null) ?? Array.Empty<AbstractOptionGroup>())
        .Where(group => group.OptionableType == type).ToArray();

    public static ReadOnlyCollection<IModdedOption> Options(IEnumerable<AbstractOptionGroup> groups) =>
        groups.SelectMany(group => group.Children).Distinct().ToList().AsReadOnly();

    public static string Text(IEnumerable<AbstractOptionGroup> groups)
    {
        var lines = new List<string>();
        var seen = new HashSet<IModdedOption>();
        foreach (var group in groups)
        {
            var summary = group as ISummarizedOptions;
            var hidden = summary?.WikiHiddenOptionKeys;
            var insertedSummary = false;
            foreach (var option in group.Children)
            {
                if (!seen.Add(option)) continue;
                StringNames? key = option switch
                {
                    ModdedToggleOption toggle => toggle.StringName,
                    ModdedEnumOption choice => choice.StringName,
                    ModdedNumberOption number => number.StringName,
                    _ => null
                };
                if (!insertedSummary && summary != null && hidden != null && key.HasValue && hidden.Contains(key.Value))
                {
                    lines.AddRange(summary.GetWikiOptionSummaryLines().Where(line => !string.IsNullOrWhiteSpace(line)));
                    insertedSummary = true;
                }
                if (!option.Visible() || (key.HasValue && hidden?.Contains(key.Value) == true)) continue;
                if (!key.HasValue) continue;
                var title = TranslationController.Instance.GetString(key.Value);
                switch (option)
                {
                    case ModdedToggleOption toggle:
                        lines.Add(title + ": " + toggle.Value);
                        break;
                    case ModdedEnumOption choice:
                        lines.Add(title + ": " + MiraLocaleManager.Get(choice.Values[choice.Value], choice.Values[choice.Value]));
                        break;
                    case ModdedNumberOption number:
                        var value = number is { NegativeWordValue: not "#", Value: -1 } ? number.NegativeWordValue
                            : number is { ZeroWordValue: not "#", Value: 0 } ? number.ZeroWordValue
                            : TrailingZero.Replace(number.Data.GetValueString(number.Value), string.Empty);
                        lines.Add(title + ": " + value);
                        break;
                }
            }
        }
        if (lines.Count == 0) return string.Empty;
        return new StringBuilder().AppendLine($"\n<size=50%> \n</size><b><color=#29D7B5>{MiraLocaleManager.Get("Options")}</color></b>")
            .AppendLine(string.Join(Environment.NewLine, lines)).ToString();
    }
}

[HarmonyPatch(typeof(MiraAPI.Utilities.Helpers), nameof(MiraAPI.Utilities.Helpers.GetModdedOptionsForType))]
public static class RoleOptionListOverviewPatch
{
    [HarmonyPostfix]
    public static void Postfix(Type classType, ref ReadOnlyCollection<IModdedOption>? __result)
    {
        var groups = RoleOptionOverview.Groups(classType);
        if (groups.Length > 1) __result = RoleOptionOverview.Options(groups);
    }
}

[HarmonyPatch(typeof(MiraAPI.Utilities.Helpers), nameof(MiraAPI.Utilities.Helpers.GetOptionsText))]
public static class RoleOptionTextOverviewPatch
{
    [HarmonyPrefix]
    public static bool Prefix(Type classType, ref string __result)
    {
        var groups = RoleOptionOverview.Groups(classType);
        if (groups.Length <= 1) return true;
        __result = RoleOptionOverview.Text(groups);
        return false;
    }
}
