using UnityEngine;
namespace TouMarmo.Assets;
public static class AnalystHeavyHandAssets
{
    public static LoadableAsset<Sprite> Analyst { get; } = new LoadableResourceAsset("TouMarmo.Resources.Analyst.Icon.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 256f);
    public static LoadableAsset<Sprite> HeavyHand { get; } = new LoadableResourceAsset("TouMarmo.Resources.HeavyHand.Icon.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 256f);
}

