using System.Collections;
using UnityEngine;
namespace TownOfUs.Modules.Components;
internal static class SoulImportEffects
{
    internal static IEnumerator FadeInToTarget(SpriteRenderer renderer,float finalAlpha) => Fade(renderer,finalAlpha,.01f);
    internal static IEnumerator FadeOutToTarget(SpriteRenderer renderer,float finalAlpha) => Fade(renderer,finalAlpha,-.01f);
    private static IEnumerator Fade(SpriteRenderer renderer,float target,float step)
    {
        while (renderer && (step>0 ? renderer.color.a<target : renderer.color.a>target))
        {
            var color=renderer.color;
            color.a=step>0 ? Math.Min(target,color.a+step) : Math.Max(target,color.a+step);
            renderer.color=color;
            yield return new WaitForSeconds(.01f);
        }
    }
}
