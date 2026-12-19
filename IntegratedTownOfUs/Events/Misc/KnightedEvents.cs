using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Modifiers.ModifierDisplay;
using MiraAPI.Voting;
using Reactor.Utilities.Extensions;
using TownOfUs.Achievements;
using TownOfUs.Modifiers;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;

namespace TownOfUs.Events.Misc;

public static class KnightedEvents
{
    public static List<CustomVote> ExtraKnightVotes { get; } = [];
    public static bool ShowVotes => OptionGroupSingleton<MonarchOptions>.Instance.ShowKnightedVotes;
    public static int TotalVotes => (int)OptionGroupSingleton<MonarchOptions>.Instance.VotesPerKnight + 1;

    [RegisterEvent]
    public static void StartMeetingEventHandler(StartMeetingEvent _)
    {
        if (!OptionGroupSingleton<MonarchOptions>.Instance.RevealAtMeeting || !HudManager.InstanceExists)
        {
            return;
        }

        var knights = PlayerControl.LocalPlayer.GetModifiers<KnightedModifier>().Where(x => !x.Announced).ToList();
        if (knights.Count == 0)
        {
            return;
        }

        var title = $"<color=#{TownOfUsColors.Monarch.ToHtmlStringRGBA()}>{MiraLocaleManager.Get("TownOfUsMira.Role.MonarchMessageTitle")}</color>";
        var role = $"{TownOfUsColors.Monarch.ToTextColor()}{MiraLocaleManager.Get("TownOfUsMira.Role.Monarch", "Monarch")}</color>";
        var votes = ((int)OptionGroupSingleton<MonarchOptions>.Instance.VotesPerKnight).ToString(TownOfUsPlugin.Culture);

        foreach (var knight in knights)
        {
            knight.Announced = true;
            if (knight.Player.Data.Role is MayorRole mayor && mayor.Revealed)
            {
                AchievementsAPIHelper.Unlock(TouAchievements.RiggedVotes);
            }

            var message = MiraLocaleManager.Get("TownOfUsMira.Role.MonarchKnightedFeedback").Replace("<role>", role).Replace("<votes>", votes);
            MiscUtils.AddFakeChat(PlayerControl.LocalPlayer.Data, title, message, false, true);
        }

        ModifierDisplayComponent.Instance?.RefreshModifiers();
    }

    [RegisterEvent(-10)]
    public static void ProcessVotesEventHandler(ProcessVotesEvent @event)
    {
        ExtraKnightVotes.Clear();
        if (ShowVotes)
        {
            return;
        }

        var votes = @event.Votes.ToList();
        var baseExtraVotes = (int)OptionGroupSingleton<MonarchOptions>.Instance.VotesPerKnight;

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            var knightModifiers = player.GetModifiers<KnightedModifier>()?.ToList();
            if (knightModifiers == null || knightModifiers.Count == 0)
                continue;

            int index = votes.FindIndex(v => v.Voter == player.PlayerId);
            if (index < 0)
                continue;

            var vote = votes[index];
            var totalBonusVotes = knightModifiers.Count * baseExtraVotes;

            if (player.Data.Role is MayorRole mayor && mayor.Revealed)
            {
                totalBonusVotes--;
            }
            for (var i = 0; i < totalBonusVotes; i++)
            {
                var extraVote = new CustomVote(vote.Voter, vote.Suspect);
                votes.Add(extraVote);
                ExtraKnightVotes.Add(extraVote);
            }
        }

        if (ExtraKnightVotes.Count > 0) @event.ExiledPlayer = VotingUtils.GetExiled(votes, out _);
    }

    [RegisterEvent]
    public static void HandleVoteEvent(HandleVoteEvent @event)
    {
        var monarchBonus = @event.VoteData.Owner.Data.Role is MonarchRole { BonusVote: true };
        var visibleKnightVotes = ShowVotes && @event.VoteData.Owner.HasModifier<KnightedModifier>();
        if (!visibleKnightVotes && !monarchBonus)
        {
            return;
        }

        @event.VoteData.SetRemainingVotes(0);

        // Own the entire ballot: adding the Monarch's bonus before Mira's
        // default handler makes VotedFor true and rejects the ordinary vote.
        // Combine it here with Knight votes so the base vote is counted once.
        var extraVotes = visibleKnightVotes ? TotalVotes : 1;
        if (monarchBonus)
        {
            extraVotes++;
        }
        if (visibleKnightVotes && @event.VoteData.Owner.Data.Role is MayorRole mayor && mayor.Revealed)
        {
            extraVotes--;
        }
        for (var i = 0; i < extraVotes; i++)
        {
            @event.VoteData.VoteForPlayer(@event.TargetId);
        }

        @event.Cancel();
    }

}


