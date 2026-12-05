namespace TownOfUs.Modules.Plumber;

// Small, bounded delayed notifications. Position is a snapshot, never a tracker.
public sealed class VentSenseQueue
{
    public readonly record struct Signal(int Sequence, int Vent, float X, float Y, float ReadyAt);
    private readonly List<Signal> pending = new();
    private readonly HashSet<int> seen = new();
    private readonly Queue<int> history = new();
    public int Count => pending.Count;
    public bool Add(int sequence, int vent, float x, float y, float now, float delay)
    {
        if (!seen.Add(sequence)) return false;
        history.Enqueue(sequence);
        if (history.Count > 256) seen.Remove(history.Dequeue());
        if (pending.Count >= 128) pending.RemoveAt(0);
        pending.Add(new(sequence, vent, x, y, now + (float.IsFinite(delay) ? Math.Clamp(delay, 0, 15) : 1)));
        return true;
    }
    public bool TryTake(float now, out Signal signal)
    {
        for (var i = 0; i < pending.Count; i++)
        {
            if (pending[i].ReadyAt > now) continue;
            signal = pending[i]; pending.RemoveAt(i); return true;
        }
        signal = default; return false;
    }
    public void Clear() { pending.Clear(); seen.Clear(); history.Clear(); }
}
