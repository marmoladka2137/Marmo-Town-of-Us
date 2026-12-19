using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Modifiers;
using MiraAPI.Voting;
using Reactor.Utilities.Extensions;
using TownOfUs.Modifiers.Game.Universal;

namespace TownOfUs.Events.Modifiers;

public static class TiebreakerEvents
{
    public static CustomVote? TiebreakingVote { get; set; }

    // lower number higher priority
    [RegisterEvent]
    public static void ProcessVotesEventHandler(ProcessVotesEvent @event)
    {
        // Error($"TiebreakerEvents.ProcessVotesEventHandler");

        TiebreakingVote = null;
        if (@event.ExiledPlayer != null)
        {
            return;
        }

        var tally = @event.Votes.Concat(TownOfUs.Events.Misc.KnightedEvents.ExtraKnightVotes).ToList();
        VotingUtils.GetExiled(tally, out var isTie);
        if (!isTie)
        {
            return;
        }

        var tieBreakers = ModifierUtils.GetPlayersWithModifier<TiebreakerModifier>();
        if (!tieBreakers.HasAny())
        {
            return; // Skip everything if not a single person is tiebreaker
        }

        var votes = tally;
        var player = tieBreakers.Random();
        int index = votes.FindIndex(x => x.Voter == player!.PlayerId);

        if (index < 0)
        {
            return;
        }

        var extraVote = votes[index];

        votes.Add(extraVote);

        // Message($"ProcessVotesEventHandler - exiled: {exiled?.PlayerName}");
        @event.ExiledPlayer = VotingUtils.GetExiled(votes, out _);

        TiebreakingVote = extraVote;
    }
}

