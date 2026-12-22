namespace TouMarmo.Modules.Enigma;

internal enum Goal { None, Investigation, Suspicion, Trust, Exploration, Emergency, Discovery, Sacrifice, Witness, Participation }

internal sealed class Investigation
{
    public Goal Active { get; private set; }
    public Goal[] Offers { get; private set; } = [];
    public readonly HashSet<Goal> Done = new();
    public readonly HashSet<int> Seen = new();
    private Goal previous;
    private int[] previousEvidence = [];
    public bool Published { get; private set; }
    public int Stage => Done.Count;
    public static int Need(Goal g) => g switch { Goal.Investigation => 3, Goal.Trust => 2, Goal.Exploration => 5, _ => 1 };
    public static HashSet<byte> Groups(IEnumerable<byte> players, Random rng)
    {
        var ids = players.Distinct().OrderBy(_ => rng.Next()).ToArray();
        return ids.Take((ids.Length + rng.Next(2))/2).ToHashSet();
    }
    public IReadOnlyCollection<int> EvidenceFor(Goal goal)
    {
        if (goal == Goal.None) return Array.Empty<int>();
        if (goal == Active) return Seen;
        return goal == previous ? previousEvidence : Array.Empty<int>();
    }

    public void Offer(Func<Goal,bool> possible, Random rng)
    {
        previous = Active;
        previousEvidence = Seen.ToArray();
        Offers = Stage == 4 ? [] : Enum.GetValues<Goal>()
            .Where(g => g != Goal.None && !Done.Contains(g) && possible(g))
            .OrderBy(g => g == Active ? 0 : 1).ThenBy(_ => rng.Next()).Take(3).ToArray();
    }
    public void CloseOffers()
    {
        Offers = [];
        previous = Goal.None;
        previousEvidence = [];
    }
    public bool Select(Goal g)
    {
        if (Offers.Length == 0 || Stage >= 4 || Done.Contains(g) || g == Active ||
            (g != Goal.None && !Offers.Contains(g))) return false;
        Seen.Clear();
        if (g != Goal.None && g == previous) Seen.UnionWith(previousEvidence);
        Active = g;
        return true;
    }
    public bool RefreshOffers(Func<Goal,bool> possible, Random rng)
    {
        if (Stage >= 4 || Offers.All(possible)) return false;
        var retained = Offers.Where(possible).ToArray();
        Offers = retained.Concat(Enum.GetValues<Goal>().Where(g =>
            g != Goal.None && !Done.Contains(g) && !retained.Contains(g) && possible(g))
            .OrderBy(_ => rng.Next())).Take(3).ToArray();
        return true;
    }

    public bool Inspect(byte id, bool crew, bool enemy) => Active switch
    {
        Goal.Investigation => Record(Active,id),
        Goal.Trust when crew => Record(Active,id),
        Goal.Suspicion when enemy => Record(Active,id),
        _ => false
    };
    public bool Record(Goal g, int key)
    {
        if (Active != g || g == Goal.None || Stage >= 4 || !Seen.Add(key)) return false;
        if (Seen.Count >= Need(g))
        {
            Done.Add(g);
            Active = Goal.None;
            Seen.Clear();
            CloseOffers();
        }
        return true;
    }
    public bool Publish()
    {
        if (Published || Stage != 4) return false;
        return Published = true;
    }
}

internal sealed class RevealInbox
{
    private readonly HashSet<int> seen = [];
    private readonly Queue<(int Meeting,string Text)> pending = new();
    public void Add(int serial,int meeting,string text)
    {
        if (serial > 0 && meeting > 0 && seen.Add(serial)) pending.Enqueue((meeting,text));
    }
    public void Deliver(int meeting, bool ready, Action<string> show)
    {
        while (pending.TryPeek(out var item) && item.Meeting <= meeting)
        {
            if (item.Meeting == meeting)
            {
                if (!ready) return;
                show(item.Text);
            }
            pending.Dequeue();
        }
    }
}
