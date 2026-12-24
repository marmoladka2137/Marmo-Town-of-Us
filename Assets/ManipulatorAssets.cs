using UnityEngine;
namespace TouMarmo.Assets;
public static class ManipulatorAssets
{
    public static LoadableAsset<Sprite> Role { get; } = new LoadableResourceAsset("TouMarmo.Resources.Manipulator.Role.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 1000f);
    public static LoadableAsset<Sprite> Tablet { get; } = new LoadableResourceAsset("TouMarmo.Resources.Manipulator.Tablet.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 1000f);
}
