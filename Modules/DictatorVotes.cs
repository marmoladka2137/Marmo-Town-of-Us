using MiraAPI.Voting;

namespace TouMarmo.Modules;

internal sealed class DictatorVotes
{
    private readonly HashSet<byte> stolen = new();
    public int Count => stolen.Count;
    public bool Contains(byte id) => stolen.Contains(id);
    public bool Take(byte owner, byte target, int maximum) =>
        owner != target && Count < maximum && stolen.Add(target);

    public bool SharesWin(bool alive, Func<byte,bool> won) => alive && stolen.Any(won);

    // Keep every ballot's voter and weight. Never turn a timeout into a vote.
    public void Redirect(byte owner, List<CustomVote> ballots, Func<byte,List<CustomVote>?> votesFor)
    {
        foreach (var pick in ballots)
        {
            if (pick.Voter != owner || !Valid(pick.Suspect)) continue;
            foreach (var id in stolen)
            {
                var votes = votesFor(id);
                if (votes == null) continue;
                for (int i = 0; i < votes.Count; i++)
                    if (votes[i].Voter == id && Valid(votes[i].Suspect))
                        votes[i] = new CustomVote(id, pick.Suspect);
            }
            return;
        }
    }

    private static bool Valid(byte id) => id < 252 || id == 253;
}
