using System.Collections;
using MiraAPI.Modifiers;
using TouMarmo.Modifiers;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using MiraAPI.Voting;
using Reactor.Utilities;
using TownOfUs.Events.Modifiers;
using TownOfUs.Roles.Crewmate;
using UnityEngine;

namespace TownOfUs.Events.Crewmate;

public static class SwapperEvents
{
    // lower number higher priority
    [RegisterEvent(10)]
    public static void ProcessVotesEventHandler(ProcessVotesEvent @event)
    {
        // Error($"SwapperEvents.ProcessVotesEventHandler");
        var swaps = ActiveSwaps().ToList();
        if (swaps.Count == 0) return;

        var prosecutor = CustomRoleUtils.GetActiveRolesOfType<ProsecutorRole>()
            .FirstOrDefault(x => !x.Player.HasDied() && x.HasProsecuted && x.ProsecuteVictim != byte.MaxValue);

        if (prosecutor != null)
        {
            return;
        }

        var originalVoteList = @event.Votes.ToList();

        if (TiebreakerEvents.TiebreakingVote.HasValue)
        {
            originalVoteList.Add(TiebreakerEvents.TiebreakingVote.Value);
        }

        @event.Votes.Clear();
        var voteList = new List<CustomVote>();

        foreach (var vote in originalVoteList)
        {
            var suspect = vote.Suspect;
            foreach (var (first, second) in swaps)
                suspect = suspect == first.PlayerId ? second.PlayerId : suspect == second.PlayerId ? first.PlayerId : suspect;
            var transformed = new CustomVote(vote.Voter, suspect);
            voteList.Add(transformed);
            @event.Votes.Add(transformed);
        }

        if (@event.ExiledPlayer != null)
        {
            @event.ExiledPlayer = VotingUtils.GetExiled(voteList, out _);
        }
        // A selected pair is only a preview until it has actually participated
        // in the accepted vote calculation. Prosecutor/invalid pairs return
        // before this point and therefore never spend a modifier's use.
        var host = PlayerControl.LocalPlayer;
        if (host && host.IsHost())
            foreach (var player in PlayerControl.AllPlayerControls)
            {
                if (!player || !player.Data || player.Data.Disconnected || player.HasDied() ||
                    player.GetModifier<SwapModifier>() is not { } modifier || modifier.State.Used) continue;
                var a = GameData.Instance.GetPlayerById(modifier.State.First)?.Object;
                var b = GameData.Instance.GetPlayerById(modifier.State.Second)?.Object;
                if (a is null || b is null || !a || !b || a.Data is null || b.Data is null ||
                    a.HasDied() || b.HasDied() || a.Data.Disconnected || b.Data.Disconnected) continue;
                if (swaps.Any(pair => pair.Swap1.PlayerId == modifier.State.First && pair.Swap2.PlayerId == modifier.State.Second))
                    SwapModifier.RpcApplied(host, player, modifier.MeetingNumber, modifier.State.First, modifier.State.Second);
            }
    }

    [RegisterEvent]
    public static void VotingCompleteEventHandler(VotingCompleteEvent _)
    {
        foreach (var player in PlayerControl.AllPlayerControls)
            if (player) player.GetModifier<SwapModifier>()?.CloseMenu();
        if (!ActiveSwaps().Any())
        {
            return;
        }

        var prosecutor = CustomRoleUtils.GetActiveRolesOfType<ProsecutorRole>()
            .FirstOrDefault(x => !x.Player.HasDied() && x.HasProsecuted && x.ProsecuteVictim != byte.MaxValue);

        if (prosecutor != null)
        {
            return;
        }
        Coroutines.Start(PerformSwaps());
    }

    // This visually "undoes" the initial swap, otherwise Swapper looks funky as hell
    [RegisterEvent]
    public static void PopulateResultsEventHandler(PopulateResultsEvent @event)
    {
        var swaps = ActiveSwaps().Reverse().ToList();
        if (swaps.Count == 0) return;

        var prosecutor = CustomRoleUtils.GetActiveRolesOfType<ProsecutorRole>()
            .FirstOrDefault(x => !x.Player.HasDied() && x.HasProsecuted && x.ProsecuteVictim != byte.MaxValue);

        if (prosecutor != null)
        {
            return;
        }
        var originalVoteList = @event.Votes.ToList();
        @event.Votes.Clear();

        foreach (var vote in originalVoteList)
        {
            var suspect = vote.Suspect;
            foreach (var (first, second) in swaps)
                suspect = suspect == first.PlayerId ? second.PlayerId : suspect == second.PlayerId ? first.PlayerId : suspect;
            @event.Votes.Add(new CustomVote(vote.Voter, suspect));
        }
    }

    private static IEnumerable<(PlayerVoteArea Swap1, PlayerVoteArea Swap2)> ActiveSwaps()
    {
        if (!MeetingHud.Instance) yield break;
        foreach (var role in CustomRoleUtils.GetActiveRolesOfType<SwapperRole>().OrderBy(x => x.Player.PlayerId))
            if (!role.Player.HasDied() && role.Swap1 && role.Swap2)
                yield return (role.Swap1, role.Swap2);
        foreach (var player in PlayerControl.AllPlayerControls.ToArray().Where(x => x).OrderBy(x => x.PlayerId))
        {
            if (!player.Data || player.Data.Disconnected || player.HasDied() || player.GetModifier<SwapModifier>() is not { } swap || !swap.State.Committed) continue;
            var first = MeetingHud.Instance.playerStates.FirstOrDefault(x => x.PlayerId == swap.State.First);
            var second = MeetingHud.Instance.playerStates.FirstOrDefault(x => x.PlayerId == swap.State.Second);
            if (first && second && first!.GetPlayer() is { } a && second!.GetPlayer() is { } b &&
                !a.HasDied() && !b.HasDied() && !a.Data.Disconnected && !b.Data.Disconnected)
                yield return (first!, second!);
        }
    }

    private static IEnumerator PerformSwaps()
    {
        var swapperRoles = ActiveSwaps().ToList();

        var duration = 4f / (swapperRoles.Count + 1);

        foreach (var role in swapperRoles)
        {
            if (!role.Swap1 || !role.Swap2)
            {
                continue;
            }

            var swapPlayer1 = role.Swap1.GetPlayer();
            var swapPlayer2 = role.Swap2.GetPlayer();

            if (!swapPlayer1 || !swapPlayer2 || !swapPlayer1!.Data || !swapPlayer2!.Data ||
                swapPlayer1.HasDied() || swapPlayer2.HasDied() || swapPlayer1.Data.Disconnected || swapPlayer2.Data.Disconnected)
            {
                continue;
            }

            var elements1 = GetUIElements(role.Swap1);
            var elements2 = GetUIElements(role.Swap2);

            var votes1 = GetVoteTransforms(role.Swap1);
            var votes2 = GetVoteTransforms(role.Swap2);

            votes2.ForEach(vote =>
                vote.GetComponent<SpriteRenderer>().material.SetInt(PlayerMaterial.MaskLayer, role.Swap1.MaskLayer));
            votes1.ForEach(vote =>
                vote.GetComponent<SpriteRenderer>().material.SetInt(PlayerMaterial.MaskLayer, role.Swap2.MaskLayer));

            for (var i = 0; i < elements1.Length; i++)
            {
                Coroutines.Start(Slide2D(elements1[i], elements1[i].position, elements2[i].position, duration));
                Coroutines.Start(Slide2D(elements2[i], elements2[i].position, elements1[i].position, duration));
            }

            yield return new WaitForSeconds(duration);
        }
    }

    private static Transform[] GetUIElements(PlayerVoteArea voteArea)
    {
        return
        [
            voteArea.PlayerIcon.transform,
            voteArea.NameText.transform,
            voteArea.Background.transform,
            voteArea.MaskArea.transform,
            voteArea.PlayerButton.transform,
            voteArea.LevelNumberText.transform,
            voteArea.ColorBlindName.transform,
            voteArea.Overlay.transform,
            voteArea.Megaphone.transform
        ];
    }

    private static List<Transform> GetVoteTransforms(PlayerVoteArea voteArea)
    {
        var votes = new List<Transform>();
        for (var i = 0; i < voteArea.transform.childCount; i++)
        {
            var child = voteArea.transform.GetChild(i);
            if (child.name == "playerVote(Clone)")
            {
                votes.Add(child);
            }
        }

        return votes;
    }

    private static IEnumerator Slide2D(Transform target, Vector3 source, Vector3 dest, float duration)
    {
        yield return MiscUtils.PerformTimedAction(duration, p =>
        {
            if (target) target.position = Vector3.Lerp(source, dest, p);
        });
    }
}
