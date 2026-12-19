namespace TouMarmo.Modules.TrollLobby;

public static class TrollModifierSelection
{
    public static bool PreservesReservedShot(bool manualIsShot, bool candidateIsShot, bool exactType) =>
        !manualIsShot || !candidateIsShot || exactType;
    public static void Assign<T>(IEnumerable<T> players, int amount, int chance, Random random,
        Func<T, bool> initiallyValid, Func<T, bool> postCheck, Action<T> assign)
    {
        // Native initial validation may consume faction attempts or roll RNG.
        // Evaluate it exactly once per player, as Mira's allocator does.
        var available = players.Where(initiallyValid).ToList();
        int attempts = Math.Min(Math.Max(0, amount), available.Count);
        for (int i = 0; i < attempts; i++)
        {
            if (random.Next(100) >= Math.Clamp(chance, 0, 100)) continue;
            var candidates = available.Where(postCheck).ToArray();
            if (candidates.Length == 0) break;
            var player = candidates[random.Next(candidates.Length)];
            assign(player); available.Remove(player);
        }
    }
}
