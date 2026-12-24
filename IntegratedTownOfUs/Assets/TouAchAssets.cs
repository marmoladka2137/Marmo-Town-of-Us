using UnityEngine;

namespace TownOfUs.Assets;

public static class TouAchAssets
{
    internal const string ShortPath = "TownOfUs.Resources.Achievements";

    public static LoadableAsset<Sprite> AchievementBox { get; } =
        new LoadableResourceAsset($"{ShortPath}.AchievementBox.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);
    public static LoadableAsset<Sprite> AchievementToast { get; } =
        new LoadableResourceAsset($"{ShortPath}.AchievementToast.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);

    // Tried My Best
    public static LoadableAsset<Sprite> LuckyDice { get; } =
    new LoadableResourceAsset($"{ShortPath}.LuckyDice.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);

    // Crewmates
    public static LoadableAsset<Sprite> BloodyHands { get; } =
        new LoadableResourceAsset($"{ShortPath}.BloodyHands.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);
    public static LoadableAsset<Sprite> RightOnTime { get; } =
        new LoadableResourceAsset($"{ShortPath}.RightOnTime.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);
    public static LoadableAsset<Sprite> DeathByDemocracy { get; } =
        new LoadableResourceAsset($"{ShortPath}.DeathByDemocracy.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);

    // Neutrals
    public static LoadableAsset<Sprite> FairlyBadParent { get; } =
        new LoadableResourceAsset($"{ShortPath}.FairlyBadParent.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);
    public static LoadableAsset<Sprite> AllBarkNoBite { get; } =
        new LoadableResourceAsset($"{ShortPath}.AllBarkNoBite.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);
    public static LoadableAsset<Sprite> FullCourseMeal { get; } =
        new LoadableResourceAsset($"{ShortPath}.FullCourseMeal.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly);
}
