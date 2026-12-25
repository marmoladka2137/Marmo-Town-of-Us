using MiraAPI.Utilities.Assets;
using UnityEngine;
namespace TownOfUs.Assets;
internal static class SoulImportAssets
{
    private sealed class Asset<T>(string name):LoadableAsset<T> where T:UnityEngine.Object
    {
        public override T LoadAsset()=>LoadedAsset ??= TouAssets.MainBundle.LoadAsset(name,Il2CppInterop.Runtime.Il2CppType.Of<T>()).TryCast<T>()!;
    }
    public static LoadableAsset<Sprite> Portrait {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.SoulCollectorPlayer.png",100f);
    public static LoadableAsset<Sprite> RoleIcon {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.SoulCollector.png",200f);
    public static LoadableAsset<Sprite> DeathIcon {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.Death.png",200f);
    public static LoadableAsset<Sprite> ReapSprite {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.ReapButton.png",100f);
    public static LoadableAsset<Sprite> VentSprite {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.ReaperVentButton.png",100f);
    public static LoadableAsset<GameObject> ScReapRadius {get;}=new Asset<GameObject>("ScReapRadius");
    public static LoadableAsset<GameObject> SoulCollectorReap {get;}=new Asset<GameObject>("SoulCollectorReap");
    public static LoadableAsset<GameObject> SoulCollectorCollect {get;}=new Asset<GameObject>("SoulCollectorCollect");
    private static readonly LoadableAsset<GameObject> FirstSoul=new Asset<GameObject>("LooseSoul1");
    private static readonly LoadableAsset<GameObject> SecondSoul=new Asset<GameObject>("LooseSoul2");
    public static GameObject LooseSoul1 => FirstSoul.LoadAsset();
    public static GameObject LooseSoul2 => SecondSoul.LoadAsset();
    public static LoadableAsset<Sprite> CollectSprite {get;}=new LoadableResourceAsset("TouMarmo.Resources.SoulCollector.CollectButton.png", 100f);
}
