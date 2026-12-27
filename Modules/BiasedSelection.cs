namespace TouMarmo.Modules;

internal static class BiasedSelection
{
    // Same relative probabilities as rejection sampling, with one draw per seat.
    internal static List<T> Pick<T>(List<T> players, int count, Func<T, bool> previous,
        double bias, System.Random random)
    {
        var pool = new List<T>(players);
        var chosen = new List<T>();
        var repeatWeight = 1d - Math.Clamp(bias, 0d, 1d);
        while (chosen.Count < count && pool.Count > 0)
        {
            double total = 0;
            foreach (var item in pool) total += previous(item) ? repeatWeight : 1d;
            // At 100% avoidance the remaining seats may require repeat players.
            var index = 0;
            if (total == 0) index = random.Next(pool.Count);
            else
            {
                var draw = random.NextDouble() * total;
                for (; index < pool.Count - 1; index++)
                {
                    draw -= previous(pool[index]) ? repeatWeight : 1d;
                    if (draw < 0) break;
                }
            }
            chosen.Add(pool[index]);
            pool.RemoveAt(index);
        }
        return chosen;
    }
}
