namespace TouMarmo.Modules.TrollLobby;

// Host-only policy. No names or hidden assignments are broadcast to clients.
public sealed class TrollPolicy
{
    public static List<string> Tokens(string text) => System.Text.RegularExpressions.Regex.Matches(text,
        "\"([^\"]*)\"|([^\\s]+)").Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value).ToList();
    public readonly Dictionary<int, ushort> Roles = new();
    public readonly Dictionary<int, uint> Modifiers = new();
    public readonly Dictionary<string, HashSet<string>> Blocks = new(StringComparer.OrdinalIgnoreCase);
    public static string Key(string value) => new(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
    public bool Blocked(string name, string kind, string value) => Blocks.Any(rule =>
        name.Contains(rule.Key, StringComparison.OrdinalIgnoreCase) && rule.Value.Contains(kind + ":" + value));
    public void Block(string fragment, string kind, string value, bool add)
    {
        if (string.IsNullOrWhiteSpace(fragment)) return;
        if (!Blocks.TryGetValue(fragment, out var set)) Blocks[fragment] = set = new(StringComparer.OrdinalIgnoreCase);
        if (add) set.Add(kind + ":" + value); else set.Remove(kind + ":" + value);
        if (set.Count == 0) Blocks.Remove(fragment);
    }
    public void EndGame() { Roles.Clear(); Modifiers.Clear(); }
    public void Reset() { EndGame(); Blocks.Clear(); }
    public enum RoleDispatch { Initial, AlreadyApplied, Replace }
    public static RoleDispatch Dispatch(bool proposed, ushort? current, ushort selected) =>
        proposed || current == null ? RoleDispatch.Initial :
        current == selected ? RoleDispatch.AlreadyApplied : RoleDispatch.Replace;

    public static List<ushort> ReserveSeats(IEnumerable<ushort> proposals, IEnumerable<(ushort Proposed, ushort Forced)> reservations)
    {
        var seats = proposals.ToList();
        var requests = reservations.ToArray();
        // Consume existing copies first. Only the remaining deficit replaces
        // seats originally assigned to players with an override.
        int missing = 0;
        foreach (var request in requests)
            if (!seats.Remove(request.Forced)) missing++;
        foreach (var request in requests.OrderBy(r => r.Proposed))
            if (missing > 0 && seats.Remove(request.Proposed)) missing--;
        if (missing != 0) throw new ArgumentException("Reservation has no matching proposed seat.", nameof(reservations));
        seats.AddRange(requests.Select(r => r.Forced));
        return seats;
    }

    // Rectangular Hungarian assignment. Each configured copy is a separate
    // column. A changed pick costs one, a forbidden edge is never traversed.
    public static Dictionary<int, ushort>? Match(IReadOnlyList<int> players, IReadOnlyList<ushort> seats,
        Func<int, ushort, bool> allowed, Func<int, ushort?>? preferred = null)
    {
        int n = players.Count, m = seats.Count;
        if (n > m) return null;
        var cost = new int[n + 1, m + 1];
        for (int i = 1; i <= n; i++)
        {
            int player = players[i - 1];
            var pick = preferred?.Invoke(player);
            var legal = new Dictionary<ushort, bool>();
            for (int j = 1; j <= m; j++)
            {
                var role = seats[j - 1];
                if (!legal.TryGetValue(role, out bool ok)) legal[role] = ok = allowed(player, role);
                cost[i,j] = !ok ? -1 : pick == null || pick == role ? 0 : 1;
            }
        }
        var rowPotential = new int[n + 1];
        var columnPotential = new int[m + 1];
        var owner = new int[m + 1];
        var previous = new int[m + 1];
        for (int row = 1; row <= n; row++)
        {
            owner[0] = row;
            int column = 0;
            var used = new bool[m + 1];
            var slack = Enumerable.Repeat(int.MaxValue, m + 1).ToArray();
            do
            {
                used[column] = true;
                int i = owner[column], delta = int.MaxValue, next = 0;
                for (int j = 1; j <= m; j++)
                {
                    if (used[j]) continue;
                    if (cost[i,j] >= 0)
                    {
                        int distance = cost[i,j] - rowPotential[i] - columnPotential[j];
                        if (distance < slack[j]) { slack[j] = distance; previous[j] = column; }
                    }
                    if (slack[j] < delta) { delta = slack[j]; next = j; }
                }
                if (next == 0) return null;
                for (int j = 0; j <= m; j++)
                {
                    if (used[j]) { rowPotential[owner[j]] += delta; columnPotential[j] -= delta; }
                    else if (slack[j] != int.MaxValue) slack[j] -= delta;
                }
                column = next;
            } while (owner[column] != 0);
            do
            {
                int parent = previous[column];
                owner[column] = owner[parent];
                column = parent;
            } while (column != 0);
        }
        var plan = new Dictionary<int, ushort>();
        for (int j = 1; j <= m; j++)
            if (owner[j] != 0) plan.Add(players[owner[j] - 1], seats[j - 1]);
        return plan;
    }
}
