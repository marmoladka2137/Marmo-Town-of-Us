namespace TouMarmo.Modules.Sentry;

// Gameplay ledger contains no Unity objects. Removing a dead target never
// refunds a mount or rewinds the clocks on cameras still installed.
public sealed class PlayerCameraLedger
{
    public readonly record struct Camera(byte Target,float InstalledAt);
    private readonly List<Camera> cameras=new();
    public IReadOnlyList<Camera> Cameras=>cameras;
    public int Used {get;private set;}
    public float ReadyAt {get;private set;}
    public void ReduceCooldown(float now, float seconds)
    {
        if (ReadyAt > now) ReadyAt = Math.Max(now, ReadyAt - Math.Max(0, seconds));
    }
    public bool Contains(byte target)=>cameras.Any(c=>c.Target==target);
    public bool Mount(byte target,float now,int limit,float cooldown)
    {
        if(Used>=limit || Contains(target))return false;
        cameras.Add(new Camera(target,now));Used++;ReadyAt=now+cooldown;return true;
    }
    public void DropCameras()=>cameras.Clear();
    public void Remove(byte target)=>cameras.RemoveAll(c=>c.Target==target);
    public void Reset(float now,float cooldown){cameras.Clear();Used=0;ReadyAt=now+cooldown;}
    public static bool Lost(float installedAt,float now,float signal,float loss)=>
        now>=installedAt && (now-installedAt)%(signal+loss)>=signal;
}
