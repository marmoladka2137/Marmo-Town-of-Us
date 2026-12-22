using UnityEngine;
using Object = UnityEngine.Object;

namespace TouMarmo.Modules.Cosmetics;

internal static class OgMarmoladaAssets
{
    internal const string Name = "Og marmolada";
    private static readonly Dictionary<string, (Sprite Sprite, Texture2D Texture)> sprites = new();
    private static Sprite? preview;
    private static Texture2D? previewTexture;

    internal static Sprite Standing => Load("Standing", MiniMarmoladaLayout.OgWorldHeight, new Vector2(.5f, 0));
    internal static Sprite Preview
    {
        get
        {
            var standing = Standing;
            if (preview && previewTexture && previewTexture == standing.texture) return preview!;
            if (preview) Object.Destroy(preview);
            previewTexture = standing.texture;
            preview = Sprite.Create(previewTexture, standing.rect, new Vector2(.5f, .5f),
                standing.rect.height / MiniMarmoladaLayout.PreviewHeight);
            preview.name = "OG Marmolada Preview";
            preview.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return preview;
        }
    }

    internal static Sprite Head => Load("Head", 1, new Vector2(.5f, .5f));

    private static Sprite Load(string key, float height, Vector2 pivot)
    {
        if (sprites.TryGetValue(key, out var cached))
        {
            if (cached.Sprite && cached.Texture) return cached.Sprite;
            if (cached.Sprite) Object.Destroy(cached.Sprite);
            if (cached.Texture) Object.Destroy(cached.Texture);
            sprites.Remove(key);
        }
        using var stream = typeof(OgMarmoladaAssets).Assembly.GetManifestResourceStream(
            $"TouMarmo.Resources.OgMarmolada.{key}.png") ?? throw new FileNotFoundException($"OG Marmolada {key}");
        using var reader = new BinaryReader(stream);
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        try
        {
            if (!texture.LoadImage(reader.ReadBytes(checked((int)stream.Length)), true))
                throw new InvalidDataException($"Invalid OG Marmolada {key}");
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.hideFlags = HideFlags.DontUnloadUnusedAsset;
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), pivot, texture.height / height);
            sprite.name = $"OG Marmolada {key}";
            sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            sprites[key] = (sprite, texture);
            return sprite;
        }
        catch { Object.Destroy(texture); throw; }
    }
}
