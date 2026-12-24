using UnityEngine;

namespace TouMarmo.Assets;

public static class SilenceAssets
{
    public static LoadableAsset<Sprite> Icon { get; } = new CenteredIcon();
    private sealed class CenteredIcon : LoadableAsset<Sprite>
    {
        private readonly LoadableResourceAsset source = new("TouMarmo.Resources.Silence.Icon.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 1000f);
        public override Sprite LoadAsset()
        {
            if (LoadedAsset) return LoadedAsset!;
            var raw = source.LoadAsset();
            // Original PNG is 1254x1254, top-left visible bounds at alpha>1:
            // (259,242)-(980,1144). A centered 1024-square UV rect retains
            // 61px vertical padding and the complete outline. Unity uses Y-up.
            LoadedAsset = Sprite.Create(raw.texture, new Rect(108, 49, 1024, 1024),
                new Vector2(.5f, .5f), 1000f, 0, SpriteMeshType.FullRect);
            LoadedAsset.name = "TouMarmo.Modifier.Silence.Icon";
            return LoadedAsset;
        }
    }
}
