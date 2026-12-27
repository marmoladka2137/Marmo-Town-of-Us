using System.Collections;
using System.Runtime.InteropServices;
using AmongUs.GameOptions;
using BepInEx;
using HarmonyLib;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.Roles;
using Reactor.Utilities;
using UnityEngine;

namespace TownOfUs.Patches.Misc;

[HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
[HarmonyAfter(MiraAPI.MiraApiPlugin.Id)]
public static class LogoPatch
{
    public static SpriteRenderer GameLogo;
    public const string BepInVersionPrefix = "6.0.0-be.";
    public const int BepInVersionMinimum = 738;
#pragma warning disable S1075 // URIs should not be hardcoded
    public const string BepInExDownloadUrl32 = "https://builds.bepinex.dev/projects/bepinex_be/752/BepInEx-Unity.IL2CPP-win-x86-6.0.0-be.752%2Bdd0655f.zip";
    public const string BepInExDownloadUrl64 = "https://builds.bepinex.dev/projects/bepinex_be/752/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.752%2Bdd0655f.zip";
#pragma warning restore S1075
    public static string BepInExDownloadUrl => Environment.Is64BitProcess ? BepInExDownloadUrl64 : BepInExDownloadUrl32;

    //public static bool UpdateRequired => !TownOfUsPlugin.IsMobile && Paths.BepInExVersion.ToString().Remove(BepInVersionPrefix.Length);
    [HarmonyPriority(Priority.Low)]
    public static void Postfix()
    {
        /*var requiredVersion = new Version(2026, 6, 5);
        var version = Version.Parse(Application.version);*/
        // NeedsDeepDestroy = version >= requiredVersion;
        ModStampPatch.StampPlacement = LocalSettingsTabSingleton<TouLocalTabButtons>.Instance.ModStampPlacement.Value;

        var roles = MiscUtils.AllRoles.Where(x =>
                x is not IWikiDiscoverable or ICustomRole { Configuration.HideSettings: false })
            .ToArray();

        if (roles.Length != 0)
        {
            foreach (var role in roles)
            {
                SoftWikiEntries.RegisterRoleEntry(role);
            }
        }

        foreach (var type in new[] { RoleTypes.Scientist, RoleTypes.Noisemaker, RoleTypes.Tracker,
                     RoleTypes.GuardianAngel, RoleTypes.Detective, RoleTypes.Shapeshifter,
                     RoleTypes.Phantom, RoleTypes.Viper, RoleTypes.SpiritGuide })
        {
            var role = RoleManager.Instance.GetRole(type);
            if (role) SoftWikiEntries.RegisterVanillaRoleEntry(role, type);
        }

        try { ApplyMenuArt(); }
        catch (Exception ex) { Warning($"[MTOU startup] Menu art failed: {ex}"); }
        Info("[MTOU startup] Menu setup complete.");

        if (TownOfUsPlugin.IsMobile)
        {
            return;
        }

        try
        {
            var charCount = BepInVersionPrefix.Length;
            var basicBep = Paths.BepInExVersion.ToString()[charCount..];
            var newBep = basicBep.Split('+')[0];
            var parsedVersion = int.Parse(newBep, TownOfUsPlugin.Culture);
            Error($"Running BepInEx {Paths.BepInExVersion.ToString()}, version is {newBep}");
            if (parsedVersion < BepInVersionMinimum)
            {
                Error($"BepInEx version is too low, minimum required is {BepInVersionMinimum}!");
                Coroutines.Start(CoOpenWarning());
            }
        }
        catch (Exception e)
        {
            System.Console.WriteLine(e);
        }
    }

    private static void ApplyMenuArt()
    {
        static SpriteRenderer? Renderer(string path, params int[] indices)
        {
            var obj = GameObject.Find(path);
            if (!obj) return null;
            var node = obj.transform;
            foreach (var index in indices)
            {
                if (index >= node.childCount) return null;
                node = node.GetChild(index);
            }
            return node.GetComponent<SpriteRenderer>();
        }

        GameLogo = Renderer("LOGO-AU")!;
        if (GameLogo) GameLogo.sprite = TouAssets.Banner.LoadAsset();
        var sizer = GameObject.Find("Sizer");
        if (sizer && sizer.TryGetComponent<AspectSize>(out var aspect)) aspect.PercentWidth = 0.3f;
        var bg = Renderer("BackgroundTexture");
        if (bg != null && bg)
        {
            bg.flipY = true;
            bg.color = new Color(1f, 1f, 1f, 0.65f);
        }
        var tint = Renderer("MainUI", 0);
        if (tint != null && tint)
        {
            tint.color = new Color(1f, 1f, 1f, 0.1f);
            tint.transform.localScale = new Vector3(7.5f, 7.5f, 1f);
        }
        var pet = Renderer("AccountManager/BackgroundFill", 0);
        if (pet != null && pet && GameLogo)
        {
            pet.sprite = TouAssets.MayorPet.LoadAsset();
            pet.flipX = false;
            pet.SetMaterial(GameLogo.GetMaterial());
            pet.color = Color.white;
        }
        var logo = Renderer("AccountManager/Loading", 1, 0);
        if (logo != null && logo)
        {
            logo.sprite = TouAssets.BannerDark.LoadAsset();
            logo.transform.localScale = new Vector3(0.15f, 0.15f, 1);
            logo.transform.localPosition = new Vector3(1.21f, 0.7556f, 1);
        }
    }

    [HideFromIl2Cpp]
    public static IEnumerator CoOpenWarning()
    {
        var task = Task.Run(() => MessageBox(GetForegroundWindow(),
            $"Your BepInEx version is out of date! Please update to version {BepInVersionPrefix}{BepInVersionMinimum} or higher. Would you like to download an up-to-date BepInEx?",
            "Town of Us: Mira (ERR-001)", 4));
        while (!task.IsCompleted)
            yield return null;
        Error(task.Result);
        if (task.Result == 6)
        {
            Application.OpenURL(BepInExDownloadUrl);
        }
        Application.Quit();
    }

#pragma warning disable CA2101 // Specify marshaling for P/Invoke string arguments
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    private static extern int MessageBox(IntPtr hWnd, String text, String caption, int options);
#pragma warning restore CA2101
}