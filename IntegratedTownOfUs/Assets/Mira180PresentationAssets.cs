using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace TownOfUs.Assets;

// Share the main Mira bundle with the rest of the mod so Unity only loads its
// serialized files once.
internal static class Mira180PresentationAssets
{
    internal static LoadableAsset<Sprite> RoleIcon(string name, LoadableAsset<Sprite> fallback) =>
        new ImportedAsset<Sprite>(name,
            () => new LoadableBundleAsset<Sprite>(name, TouAssets.MainBundle).LoadAsset(), () => fallback);

    internal static LoadableAsset<Sprite> AbilityIcon(string name, LoadableAsset<Sprite> fallback) =>
        new ImportedAsset<Sprite>(name, () => new LoadableBundleSubAsset(name,
            TouAssets.AbilityHolder).LoadAsset(),
            () => fallback);

    internal static LoadableAsset<AudioClip> Audio(string name, Func<LoadableAsset<AudioClip>> fallback) =>
        new ImportedAsset<AudioClip>(name,
            () => TouAssets.UsesAndroidAssets && !TouAssets.MainBundle.Contains(name)
                ? fallback().LoadAsset()
                : new LoadableBundleAsset<AudioClip>(name, TouAssets.MainBundle).LoadAsset(),
            fallback);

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
