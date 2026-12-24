using UnityEngine;

namespace TouMarmo.Assets;

public static class SupportRoleAssets
{
    private static readonly LoadableResourceAsset Atlas = new("TouMarmo.Resources.SupportRoles.Icons.png", typeof(global::TouMarmo.TouMarmoPlugin).Assembly, 512f);
    public static LoadableAsset<Sprite> Mechanic { get; } = new Icon(0, 0);
    public static LoadableAsset<Sprite> LoanShark { get; } = new Icon(1, 0);
    public static LoadableAsset<Sprite> Overtime { get; } = new Icon(2, 0);
    public static LoadableAsset<Sprite> TuneUp { get; } = new Icon(0, 1);
    public static LoadableAsset<Sprite> Loan { get; } = new Icon(1, 1);

    private sealed class Icon(int column, int row) : LoadableAsset<Sprite>
    {
        public override Sprite LoadAsset()
        {
            if (LoadedAsset) return LoadedAsset!;
            var atlas = Atlas.LoadAsset();
            var rect = atlas.rect;
            float w = rect.width / 3, h = rect.height / 2;
            LoadedAsset = Sprite.Create(atlas.texture, new Rect(rect.x + column * w, rect.y + (1 - row) * h, w, h),
                new Vector2(.5f, .5f), w);
            return LoadedAsset;
        }
    }
}
