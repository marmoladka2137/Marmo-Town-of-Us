namespace TouMarmo.Modules.Cosmetics;

public enum MiniMarmoladaReaction { None, Death, Sad, Petting, PettingEnd }

// Native pet events already arrive on every peer through Among Us' pet/player
// RPCs. Local animation time is presentation only, never gameplay/network state.
public sealed class MiniMarmoladaReactionClock
{
    public const float DeathDuration=1.15f, SadDuration=3.8f, PetEndDuration=.32f;
    private bool dead, petting, scared;
    private float started;
    public MiniMarmoladaReaction State { get; private set; }
    public float Elapsed(float now)=>Math.Max(0,now-started);
    public void Scared(float now){scared=true;Set(MiniMarmoladaReaction.Death,now);}
    public void Petting(bool value,float now)
    {
        var ended=petting&&!value;
        petting=value;
        if(!dead&&!scared)
        {
            if(value)Set(MiniMarmoladaReaction.Petting,now);
            else if(ended)Set(MiniMarmoladaReaction.PettingEnd,now);
        }
    }
    public MiniMarmoladaReaction Observe(bool ownerDead,float now,bool moving=false)
    {
        if(ownerDead&&!dead){dead=true;if(State!=MiniMarmoladaReaction.Death)Set(MiniMarmoladaReaction.Death,now);}
        else if(!ownerDead&&dead){dead=false;scared=false;Set(petting?MiniMarmoladaReaction.Petting:MiniMarmoladaReaction.None,now);}
        if(State==MiniMarmoladaReaction.Death&&Elapsed(now)>=DeathDuration)
        {
            scared=false;Set(dead?MiniMarmoladaReaction.Sad:(petting?MiniMarmoladaReaction.Petting:MiniMarmoladaReaction.None),now);
        }
        if(State==MiniMarmoladaReaction.PettingEnd&&(moving||Elapsed(now)>=PetEndDuration))
            Set(MiniMarmoladaReaction.None,now);
        return State;
    }
    private void Set(MiniMarmoladaReaction next,float now){if(State==next)return;State=next;started=now;}
}
