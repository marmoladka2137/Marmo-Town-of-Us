using System.Collections;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace TouMarmo.Modules.TrollLobby;

// Keep the toggle attached to the General page, in the same visual space as
// the game mode and region controls. The native tab controls its visibility.
[HarmonyPatch]
internal static class TrollCreationToggle
{
    private const string ButtonName = "TrollLobbyToggle";

    [HarmonyPostfix, HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.Start))]
    private static void Start(CreateGameOptions __instance)
    {
        TrollRuntime.CreationEnabled = false;
        Ensure(__instance);
    }

    [HarmonyPrefix, HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.Show))]
    private static void BeginShow() => TrollRuntime.CreationEnabled = false;

    [HarmonyPostfix, HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.Show))]
    private static void AfterShow(CreateGameOptions __instance) => Ensure(__instance);

    // Creation UI can activate its pages only after CoShow's animation.
    [HarmonyPostfix, HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.CoShow))]
    private static void AfterShowAnimation(CreateGameOptions __instance, ref Il2CppSystem.Collections.IEnumerator __result)
        => __result = EnsureAfterShow(__instance, __result).WrapToIl2Cpp();

    private static IEnumerator EnsureAfterShow(CreateGameOptions menu, Il2CppSystem.Collections.IEnumerator original)
    {
        while (original.MoveNext()) yield return original.Current;
        if (menu) Ensure(menu);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.OpenTab))]
    private static void AfterOpenTab(CreateGameOptions __instance) => Ensure(__instance);

    internal static void Ensure(CreateGameOptions menu)
    {
        if (menu.modeButtons == null || !menu.serverButton || !menu.serverButton.activeInHierarchy) return;
        var source = menu.modeButtons.FirstOrDefault(b => b && b.gameObject.activeInHierarchy && !b.IsSelected())
            ?? menu.modeButtons.FirstOrDefault(b => b && b.gameObject.activeInHierarchy);
        if (source is null || !source) return;

        var page = menu.contentObjects?.FirstOrDefault(p => p && source.transform.IsChildOf(p.transform) &&
            menu.serverButton.transform.IsChildOf(p.transform));
        page ??= menu.contentObjects?.FirstOrDefault(p => p && p.transform != source.transform &&
            source.transform.IsChildOf(p.transform));
        var parent = page ? page!.transform : source.transform.parent;
        if (!parent || !parent.gameObject.activeInHierarchy) return;
        // Put the small control beside the region row inside its visible viewport.


        var existing = parent.Find(ButtonName);
        if (existing)
        {
            var current = existing.GetComponent<PassiveButton>();
            if (current)
            {
                PlaceBelowRegion(current!, menu.serverButton);
                Refresh(current!);
                AddNavigation(menu, current!);
            }
            return;
        }

        // Copy a visible native General button, including its collider and
        // normal/selected sprites. The region row is an unambiguous anchor.
        var button = Object.Instantiate(source!, parent, true);
        button.name = ButtonName;
        // Native mode buttons contain labels for several visual states.
        // Remove every translator before the next layout/hover update.
        foreach (var translator in button.GetComponentsInChildren<TextTranslatorTMP>(true))
        {
            translator.enabled = false;
            Object.Destroy(translator);
        }
        button.OnClick = new Button.ButtonClickedEvent();
        button.OnMouseOver = new UnityEvent();
        button.OnMouseOut = new UnityEvent();
        button.OnClick.AddListener((UnityAction)(() =>
        {
            TrollRuntime.CreationEnabled = !TrollRuntime.CreationEnabled;
            Refresh(button);
        }));
        button.transform.localScale *= .55f;
        button.gameObject.SetActive(true);
        button.SetButtonEnableState(true);
        PlaceBelowRegion(button, menu.serverButton);
        Refresh(button);
        AddNavigation(menu, button);
    }

    private static void Refresh(PassiveButton button)
    {
        button.SelectButton(TrollRuntime.CreationEnabled);
        foreach (var label in button.GetComponentsInChildren<TextMeshPro>(true))
        {
            label.text = "TROLL: " + (TrollRuntime.CreationEnabled ? "ON" : "OFF");
            label.enableAutoSizing = true;
            label.fontSizeMin = 1.0f;
            label.fontSizeMax = 1.6f;
        }

    }

    private static void PlaceBelowRegion(PassiveButton button, GameObject region)
    {
        var regionCollider = region.GetComponentInChildren<Collider2D>(true);
        var buttonCollider = button.GetComponentInChildren<Collider2D>(true);
        var anchor = regionCollider ? regionCollider.bounds.center : region.transform.position;
        var center = buttonCollider ? buttonCollider.bounds.center : button.transform.position;
        float regionHalfHeight = regionCollider && regionCollider.bounds.size.y > 0
            ? regionCollider.bounds.extents.y : .25f;
        float buttonHalfHeight = buttonCollider && buttonCollider.bounds.size.y > 0
            ? buttonCollider.bounds.extents.y : .25f;
        var target = new Vector2(anchor.x + (regionCollider ? regionCollider.bounds.extents.x : 1f) + (buttonCollider ? buttonCollider.bounds.extents.x : 1f) + .12f, anchor.y);
        button.transform.position += new Vector3(target.x - center.x, target.y - center.y, 0f);
    }

    private static void AddNavigation(CreateGameOptions menu, PassiveButton button)
    {
        var selectable = menu.ControllerSelectable;
        if (selectable != null && !selectable.Contains(button)) selectable.Add(button);
    }
}
