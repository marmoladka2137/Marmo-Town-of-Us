using MiraAPI.Utilities.Assets;
using UnityEngine;
namespace TownOfUs.Assets;
internal static class SoulImportAssets
{
    private static AssetBundle? bundle;
    internal static AssetBundle Bundle
    {
        get
        {
            if (bundle) return bundle!;
            using var stream=typeof(SoulImportAssets).Assembly.GetManifestResourceStream("TouMarmo.Resources.SoulCollector.souls.bundle")!;
            using var memory=new MemoryStream();stream.CopyTo(memory);
            bundle=AssetBundle.LoadFromMemory(memory.ToArray());
            return bundle ?? throw new InvalidDataException("Soul Collector asset bundle could not be loaded.");
        }
    }
    private sealed class Asset<T>(string name):LoadableAsset<T> where T:UnityEngine.Object
    {
        public override T LoadAsset()=>LoadedAsset ??= Bundle.LoadAsset(name,Il2CppInterop.Runtime.Il2CppType.Of<T>()).TryCast<T>()!;
    }
    public static LoadableAsset<Sprite> Portrait {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.SoulCollectorPlayer.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,100f);
    public static LoadableAsset<Sprite> RoleIcon {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.SoulCollector.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,200f);
    public static LoadableAsset<Sprite> DeathIcon {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.Death.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,200f);
    public static LoadableAsset<Sprite> ReapSprite {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.ReapButton.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,100f);
    public static LoadableAsset<Sprite> VentSprite {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.ReaperVentButton.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,100f);
    public static LoadableAsset<GameObject> ScReapRadius {get;}=new Asset<GameObject>("ScReapRadius");
    public static LoadableAsset<GameObject> SoulCollectorReap {get;}=new Asset<GameObject>("SoulCollectorReap");
    public static LoadableAsset<GameObject> SoulCollectorCollect {get;}=new Asset<GameObject>("SoulCollectorCollect");
    private static readonly LoadableAsset<GameObject> FirstSoul=new Asset<GameObject>("LooseSoul1");
    private static readonly LoadableAsset<GameObject> SecondSoul=new Asset<GameObject>("LooseSoul2");
    public static GameObject LooseSoul1 => FirstSoul.LoadAsset();
    public static GameObject LooseSoul2 => SecondSoul.LoadAsset();
    public static LoadableAsset<Sprite> CollectSprite {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.CollectButton.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 100f);
}
