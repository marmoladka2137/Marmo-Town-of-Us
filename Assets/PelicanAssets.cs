using UnityEngine;
namespace TouMarmo.Assets;
public static class PelicanAssets
{
 public static LoadableAsset<Sprite> Swallow {get;}=new LoadableResourceAsset("TouMarmo.Resources.Pelican.Swallow.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly,1000f);
}
