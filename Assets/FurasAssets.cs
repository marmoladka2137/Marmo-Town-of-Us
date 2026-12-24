using UnityEngine;
namespace TouMarmo.Assets;
public static class FurasAssets
{
    public static LoadableAsset<Sprite> Pet { get; } = new LoadableResourceAsset("TouMarmo.Resources.Furas.Pet.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 1000f);
    public static LoadableAsset<Sprite> Paw { get; } = new LoadableResourceAsset("TouMarmo.Resources.Furas.Paw.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 1000f);
    public static LoadableAsset<Sprite> PlaceSpawn { get; } = new LoadableResourceAsset("TouMarmo.Resources.Furas.PlaceSpawn.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 205f);
    public static LoadableAsset<Sprite> NextSpawn { get; } = new LoadableResourceAsset("TouMarmo.Resources.Furas.NextSpawn.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 205f);
    public static LoadableAsset<Sprite> PetAttack { get; } = new LoadableResourceAsset("TouMarmo.Resources.Furas.PetAttack.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 205f);
}
