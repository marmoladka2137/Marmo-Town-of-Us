using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Modifiers;
using MiraAPI.Voting;
using TouMarmo.Modifiers;

namespace TouMarmo.Modules;

public static class KemadaVoting
{
    public static void Handle(BeforeVoteEvent vote)
    {
        var voter = vote.Player;
        if (vote.IsCancelled || !voter || !voter.AmOwner || voter.Data == null ||
            !voter.HasModifier<KemadaModifier>() || voter.HasDied() || voter.Data.Disconnected) return;

        // Never allow the clicked target to bypass Kemada, even without a valid vote left.
        vote.Cancel();
        if (!MeetingHud.Instance || MeetingHud.Instance.state is not
            (MeetingHud.MeetingStates.NotVoted or MeetingHud.MeetingStates.Voted)) return;
        var data = voter.GetVoteData();
        if (!data || data.VotesRemaining <= 0) return;

        // Every legal living target has the same chance. Do not read anyone else's
        // votes or balance the result toward players with fewer votes.
        var candidates = PlayerControl.AllPlayerControls.ToArray()
            .Where(p => p && p.Data != null && !p.HasDied() && !p.Data.Disconnected &&
                p.PlayerId != voter.PlayerId && !data.VotedFor(p.PlayerId))
            .Select(p => p.PlayerId).Distinct().ToArray();
        var selected = candidates.Length > 0
            ? candidates[System.Random.Shared.Next(candidates.Length)]
            : (byte)253;
        if (data.VotedFor(selected)) return;

        // Choose once on the voting client; Mira sends the chosen ID to all peers.
        VotingUtils.RpcCastVote(voter, voter.PlayerId, selected);
    }
}
