using UnityEngine;
namespace TouMarmo.Assets;
public static class GravediggerAssets
{
    public static LoadableAsset<Sprite> Role { get; } = new LoadableResourceAsset("TouMarmo.Resources.Gravedigger.Role.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,1000f);
    public static LoadableAsset<Sprite> Bury { get; } = new LoadableResourceAsset("TouMarmo.Resources.Gravedigger.Bury.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,1000f);
    public static LoadableAsset<Sprite> Inherit { get; } = new LoadableResourceAsset("TouMarmo.Resources.Gravedigger.Inherit.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,1000f);
}
