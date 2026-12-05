namespace TouMarmo.Modules.Cosmetics;

// Copy an advancing player's run phase. A stationary/culled body animator must
// not pin a moving pet to one frame; continue the real clip's cycle in that case.
public sealed class MiniMarmoladaGait
{
    private bool initialized, wasWalking, hadSource;
    private float lastTime, lastSource, phase;
    public float Sample(float now, bool walking, float duration, bool sourceRunning, float sourcePhase)
    {
        var elapsed = initialized && float.IsFinite(now) ? Math.Clamp(now - lastTime, 0f, .25f) : 0f;
        var validSource = sourceRunning && float.IsFinite(sourcePhase);
        var source = validSource ? Wrap(sourcePhase) : 0f;
        if (!walking) phase = 0f;
        else
        {
            if (!wasWalking) phase = validSource ? source : 0f;
            else phase = Wrap(phase + elapsed / (float.IsFinite(duration) && duration > .001f ? duration : 1f));
            if (validSource && (!hadSource || MathF.Abs(source - lastSource) > .00001f)) phase = source;
        }
        initialized = true; wasWalking = walking; hadSource = validSource;
        lastTime = now; lastSource = source;
        return phase;
    }
    private static float Wrap(float value) => value - MathF.Floor(value);
}
