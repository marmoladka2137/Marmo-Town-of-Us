using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Voting;
using TouMarmo.Modules;

int checks = 0;
void Check(bool condition, string message) { if (!condition) throw new Exception(message); checks++; }
PlayerControl Add(byte id) { var p = new PlayerControl { PlayerId = id }; PlayerControl.AllPlayerControls.Add(p); return p; }
var owner = Add(1); owner.AmOwner = owner.Kemada = true;
var low = Add(2); var high = Add(3); var third = Add(4);
var dead = Add(5); dead.Dead = true;
var left = Add(6); left.Data.Disconnected = true;
MeetingHud.Instance = new();
BeforeVoteEvent Cast()
{
    owner.VoteData.VotesRemaining = 1; owner.VoteData.Targets.Clear();
    var vote = new BeforeVoteEvent(owner); KemadaVoting.Handle(vote); return vote;
}
// Store a very uneven tally on the other players. The production selector must
// never access their vote data, and all three legal targets remain equally likely.
low.VoteData.Targets.Clear(); high.VoteData.Targets.AddRange(Enumerable.Repeat((byte)3, 100));
var counts = new int[7];
for (int i = 0; i < 30000; i++)
{
    var previous = VotingUtils.Sent.Count; var vote = Cast();
    Check(vote.IsCancelled && VotingUtils.Sent.Count == previous + 1, "Exactly one replacement vote per input");
    var id = VotingUtils.Sent[^1]; counts[id]++;
    Check(id is 2 or 3 or 4, "Only living connected other players are selected");
    Check(VotingUtils.Peers.All(p => p[^1] == id), "One chosen ID delivered unchanged to every simulated peer");
}
foreach (byte id in new byte[] { 2, 3, 4 }) Check(counts[id] > 8500 && counts[id] < 11500, "Equal-chance distribution sanity check: " + id);
Check(low.Reads == 0 && high.Reads == 0 && third.Reads == 0, "Other players' votes never inspected");
owner.VoteData.Targets.Clear(); owner.VoteData.Targets.AddRange(new byte[] { 2, 3 }); owner.VoteData.VotesRemaining = 1;
KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent[^1] == 4, "Extra votes exclude targets already voted for as required by Mira");
owner.VoteData.Targets.Add(2); owner.VoteData.Targets.Add(3); owner.VoteData.VotesRemaining = 1;
KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent[^1] == 253, "No remaining eligible player uses the existing skip fallback");
int before = VotingUtils.Sent.Count;
owner.VoteData.VotesRemaining = 1; KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent.Count == before, "Already-used skip cannot emit an invalid extra vote");
owner.VoteData.Targets.Clear(); owner.VoteData.VotesRemaining = 0;
KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent.Count == before, "No vote left cannot emit an RPC");
owner.VoteData.VotesRemaining = 1;
var cancelled = new BeforeVoteEvent(owner); cancelled.Cancel(); KemadaVoting.Handle(cancelled);
Check(VotingUtils.Sent.Count == before, "Cancelled mechanics retain precedence");
owner.AmOwner = false; KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent.Count == before, "Remote replicas do not reroll or resend"); owner.AmOwner = true;
owner.Kemada = false; var ordinary = new BeforeVoteEvent(owner); KemadaVoting.Handle(ordinary); Check(!ordinary.IsCancelled && VotingUtils.Sent.Count == before, "Ordinary voters unchanged"); owner.Kemada = true;
owner.Dead = true; KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent.Count == before, "Dead voter sends nothing"); owner.Dead = false;
owner.Data.Disconnected = true; KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent.Count == before, "Disconnected voter sends nothing"); owner.Data.Disconnected = false;
foreach (var state in new[] { MeetingHud.MeetingStates.Discussion, MeetingHud.MeetingStates.Results, MeetingHud.MeetingStates.Proceeding })
{ MeetingHud.Instance.state = state; KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent.Count == before, "Only the voting phase accepts Kemada: " + state); }
MeetingHud.Instance = null; KemadaVoting.Handle(new(owner)); Check(VotingUtils.Sent.Count == before, "No meeting sends nothing");
System.Console.WriteLine($"PASS {checks} production Kemada voting assertions (API doubles); random counts: {counts[2]}/{counts[3]}/{counts[4]}");

public class GameObject { public static implicit operator bool(GameObject? value) => value != null; }
public class PlayerInfo { public bool Disconnected; }
public class PlayerControl : GameObject
{
    public static List<PlayerControl> AllPlayerControls = new();
    public byte PlayerId; public bool AmOwner, Kemada, Dead; public PlayerInfo Data = new();
    public VoteData VoteData = new(); public int Reads;
    public bool HasDied() => Dead;
    public VoteData GetVoteData() { Reads++; return VoteData; }
}
public class VoteData : GameObject { public int VotesRemaining = 1; public List<byte> Targets = new(); public bool VotedFor(byte id) => Targets.Contains(id); }
public class MeetingHud : GameObject
{
    public static MeetingHud? Instance;
    public enum MeetingStates { Discussion, NotVoted, Voted, Results, Proceeding }
    public MeetingStates state = MeetingStates.NotVoted;
}
namespace TouMarmo.Modifiers { public class KemadaModifier { } }
namespace MiraAPI.Modifiers { public static class Extensions { public static bool HasModifier<T>(this PlayerControl player) => player.Kemada; } }
namespace MiraAPI.Events.Vanilla.Meeting.Voting
{
    public class BeforeVoteEvent(PlayerControl player) { public PlayerControl Player = player; public bool IsCancelled; public void Cancel() => IsCancelled = true; }
}
namespace MiraAPI.Voting
{
    public static class VotingUtils
    {
        public static List<byte> Sent = new(); public static List<byte>[] Peers = { new(), new(), new() };
        public static void RpcCastVote(PlayerControl source, byte voter, byte target)
        {
            Sent.Add(target); foreach (var peer in Peers) peer.Add(target);
            source.VoteData.Targets.Add(target); source.VoteData.VotesRemaining--;
        }
    }
}
