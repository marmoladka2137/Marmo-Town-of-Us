namespace TouMarmo.Modules;

// Pure state for one Loan Shark. A target can pay at most once in a game,
// even if they die and are subsequently revived.
public sealed class LoanLedger
{
    private readonly HashSet<byte> used = new();
    private readonly HashSet<byte> pending = new();
    public int Points { get; private set; }
    public int PendingCount => pending.Count;
    public bool Used(byte target) => used.Contains(target);
    public bool Pending(byte target) => pending.Contains(target);
    public bool Issue(byte owner, byte target)
    {
        if (owner == target || !used.Add(target)) return false;
        pending.Add(target);
        return true;
    }
    public int Collect(Func<byte, bool> survived)
    {
        foreach (var target in pending)
            if (survived(target)) Points++;
        pending.Clear();
        return Points;
    }
    public void Resolve(int total, bool clearPending = true)
    {
        Points = Math.Max(Points, total);
        if (clearPending) pending.Clear();
    }
}

public static class OvertimeRules
{
    public static float Reduction(int meetings, float perMeetingPercent, float limitPercent) =>
        Math.Clamp(Math.Max(0, meetings) * Math.Max(0, perMeetingPercent), 0, Math.Clamp(limitPercent, 0, 95)) / 100f;
    // A 30% reduction means 70% of the original time. Accelerate recovery
    // using the same delta-time model as Overclocker, preserving effects.
    public static float ExtraElapsed(float elapsed, float reduction) =>
        Math.Max(0, elapsed) * Math.Clamp(reduction, 0, .95f) / (1 - Math.Clamp(reduction, 0, .95f));
    public static float ReduceDeadline(float deadline, float now, float amount) =>
        deadline > now ? Math.Max(now, deadline - Math.Max(0, amount)) : deadline;
}
