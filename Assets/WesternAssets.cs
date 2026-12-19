using UnityEngine;
namespace TouMarmo.Assets;
public static class WesternAssets
{
    private static readonly LoadableResourceAsset Atlas=new("TouMarmo.Resources.Western.Icons.png",1000f);
    public static LoadableAsset<Sprite> Cowboy {get;}=new AtlasIcon(false);
    public static LoadableAsset<Sprite> SelfDestruct {get;}=new AtlasIcon(true);
    public static LoadableAudioResourceAsset Countdown {get;}=new("TouMarmo.Resources.Western.SelfDestruct.wav");
    private sealed class AtlasIcon(bool right):LoadableAsset<Sprite>
    {
        public override Sprite LoadAsset()
        {
            if(LoadedAsset)return LoadedAsset!;
            var s=Atlas.LoadAsset();var r=s.rect;float w=r.width/2;
            LoadedAsset=Sprite.Create(s.texture,new Rect(r.x+(right?w:0),r.y,w,r.height),new Vector2(.5f,.5f),1000f);
            return LoadedAsset;
        }
    }
}
