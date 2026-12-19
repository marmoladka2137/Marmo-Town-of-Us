using UnityEngine;

namespace TouMarmo.Modules.Cosmetics;

// Each pair is a pose at 24 fps: hip fold (0..1), then gaze in degrees.
// Positions between drawn poses interpolate at the client's render rate.
public sealed class MiniMarmoladaReactionClips
{
    private static readonly Vector2[] Contact =
    {
        new(0,0), new(0,.3f), new(.01f,1), new(.025f,2), new(.05f,3.4f),
        new(.09f,5), new(.15f,6.6f), new(.23f,8.2f), new(.33f,9.7f),
        new(.45f,11), new(.58f,12), new(.70f,12.7f), new(.81f,13),
        new(.89f,12.9f), new(.95f,12.6f), new(.985f,12.2f), new(1,12)
    };
    private MiniMarmoladaReaction previous;
    private Vector2 pose,entry;
    private float entryToe;
    public float ToeLift {get;private set;}

    public Vector2 Sample(MiniMarmoladaReaction state,float elapsed)
    {
        if(previous!=state){entry=pose;entryToe=ToeLift;previous=state;}
        ToeLift=0;
        switch(state)
        {
            case MiniMarmoladaReaction.Petting:
                var frame=Mathf.Clamp01(elapsed*24f/(Contact.Length-1))*(Contact.Length-1);
                var index=(int)frame;
                var key=Vector2.Lerp(Contact[index],Contact[Math.Min(index+1,Contact.Length-1)],frame-index);
                // The pet leans into the palm slightly after it touches the fur.
                // Keep the seat planted for the whole stroke.
                var pressure=Stroke(Mathf.Max(0,elapsed-.065f)).y;
                ToeLift=entryToe*(1-key.x)+5.5f*key.x*Stroke(Mathf.Max(0,elapsed-.16f)).y;
                var lean=Ramp(elapsed,.38f,.76f)*(1.7f-4.1f*pressure);
                pose=new Vector2(entry.x+(1-entry.x)*key.x,key.y+entry.y*(1-key.x)+lean);
                break;
            case MiniMarmoladaReaction.PettingEnd:
                // Release from the displayed pose, including an interrupted sit.
                var rise=Ramp(elapsed,0,MiniMarmoladaReactionClock.PetEndDuration);
                ToeLift=entryToe*(1-rise);
                var leanForward=4f*rise*(1f-rise)*entry.x;
                pose=new Vector2(entry.x*(1-rise),entry.y*(1-rise)-2f*leanForward);
                break;
            case MiniMarmoladaReaction.Death:
                var fold=MiniMarmoladaAnatomy.SittingWeight(state,elapsed);
                ToeLift=entryToe*(1-fold);
                var bow=Ramp(elapsed,.13f,.87f);
                pose=new Vector2(entry.x+(1-entry.x)*fold,bow>=1f?-13f:entry.y+(-13f-entry.y)*bow);
                break;
            case MiniMarmoladaReaction.Sad:
                pose=new Vector2(1,-13);
                break;
            default:
                pose=default;
                break;
        }
        return pose;
    }

    // x follows the forehead from fringe to crown. y is palm pressure.
    // The return stroke travels above the hair and takes less time.
    public static Vector3 Stroke(float elapsed)
    {
        var phase=Mathf.Repeat(elapsed/1.26f,1f);
        var travel=Ramp(phase,.045f,.64f)-Ramp(phase,.69f,.99f);
        var pressure=Ramp(phase,0,.19f)*(1-Ramp(phase,.44f,.72f));
        var lift=Ramp(phase,.58f,.77f)*(1-Ramp(phase,.80f,1f));
        return new Vector3(travel,pressure,lift);
    }
    private static float Ramp(float elapsed,float start,float end)=>
        Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,elapsed));
}
