using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace TownOfUs.Assets;

// The imported Soul Collector bundle contains Mira 1.8.0's original assets.
// Load the new presentation assets from that same bundle, with the old asset
// as a fallback if Unity cannot load an imported asset.
internal static class Mira180PresentationAssets
{
    private static LoadableBundleSubAssetHolder? abilityHolder;

    internal static LoadableAsset<Sprite> RoleIcon(string name, LoadableAsset<Sprite> fallback) =>
        new ImportedAsset<Sprite>(name,
            () => new LoadableBundleAsset<Sprite>(name, SoulImportAssets.Bundle).LoadAsset(), () => fallback);

    internal static LoadableAsset<Sprite> AbilityIcon(string name, LoadableAsset<Sprite> fallback) =>
        new ImportedAsset<Sprite>(name, () => new LoadableBundleSubAsset(name,
            abilityHolder ??= new LoadableBundleSubAssetHolder("AbilitySprites", SoulImportAssets.Bundle)).LoadAsset(),
            () => fallback);

    internal static LoadableAsset<AudioClip> Audio(string name, Func<LoadableAsset<AudioClip>> fallback) =>
        new ImportedAsset<AudioClip>(name,
            () => new LoadableBundleAsset<AudioClip>(name, SoulImportAssets.Bundle).LoadAsset(), fallback);

    private sealed class ImportedAsset<T>(string name, Func<T> load, Func<LoadableAsset<T>> fallback) : LoadableAsset<T>
        where T : UnityEngine.Object
    {
        private bool failed;

        public override T LoadAsset()
        {
            if (LoadedAsset) return LoadedAsset!;
            if (!failed)
            {
                try
                {
                    var asset = load();
                    if (asset) return LoadedAsset = asset;
                    throw new InvalidOperationException("The imported asset is missing or destroyed.");
                }
                catch (Exception ex)
                {
                    failed = true;
                    Warning($"[MTOU assets] Failed to load Mira 1.8.0 presentation asset '{name}': {ex.Message}");
                }
            }

            return fallback().LoadAsset();
        }
    }
}
