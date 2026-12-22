namespace TouMarmo.Modules;
public static class DynamicRequirements
{
    private static int frame=-1, cachedAlive;
    public static int AliveNow()
    {
        int alive=0;
        foreach(var player in PlayerControl.AllPlayerControls) if(MarmoSession.Alive(player))alive++;
        return alive;
    }
    public static void Invalidate() => frame=-1;
    public static int Effective(float configured)
    {
        if(frame==UnityEngine.Time.frameCount) return RequirementRules.Effective((int)configured,cachedAlive);
        frame=UnityEngine.Time.frameCount;
        int alive=AliveNow();
        cachedAlive=alive;
        return RequirementRules.Effective((int)configured,alive);
    }
}
