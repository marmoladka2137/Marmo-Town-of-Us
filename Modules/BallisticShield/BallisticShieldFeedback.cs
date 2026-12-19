using System.Collections;
using Reactor.Utilities;
using UnityEngine;

namespace TouMarmo.Modules.BallisticShield;

public static class BallisticShieldFeedback
{
    private static SpriteRenderer? overlay;
    private static int generation;
    public const string BlockedMessage = "Your shot was blocked by a Ballistic Shield!";
    public static void Blocked(PlayerControl shooter, PlayerControl target)
    {
        if (shooter.AmOwner) MarmoSession.Notify(BlockedMessage);
        if (target.AmOwner && MarmoSession.Alive(target)) Coroutines.Start(Flash(++generation));
    }
    private static IEnumerator Flash(int token)
    {
        if (token != generation || !HudManager.Instance || !HudManager.Instance.FullScreen) yield break;
        if (!overlay)
        {
            overlay = UnityEngine.Object.Instantiate(HudManager.Instance.FullScreen, HudManager.Instance.FullScreen.transform.parent);
            overlay.name = "BallisticShieldPrivateFlash";
            overlay.transform.localScale *= 10f;
        }
        overlay!.gameObject.SetActive(true); overlay.enabled = true;
        for (float elapsed = 0; elapsed < .65f; elapsed += Time.unscaledDeltaTime)
        {
            if (token != generation || !overlay) yield break;
            var color = BallisticShieldModifier.ShieldColor;
            color.a = .3f * Mathf.Sin(Mathf.PI * elapsed / .65f);
            overlay.color = color;
            yield return null;
        }
        if (token == generation && overlay) overlay!.enabled = false;
    }
    public static void Clear()
    {
        generation++;
        if (overlay) UnityEngine.Object.Destroy(overlay!.gameObject);
        overlay = null;
    }
}
