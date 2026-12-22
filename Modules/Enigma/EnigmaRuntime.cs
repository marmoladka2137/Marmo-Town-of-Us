using MiraAPI.GameOptions;
using MiraAPI.Roles;
using MiraAPI.Voting;
using TownOfUs.Roles;
using UnityEngine;

namespace TouMarmo.Modules.Enigma;

internal sealed class Case
{
    internal readonly Investigation Book = new();
    internal byte Target = 255;
    internal string[] Clues = [];
    internal readonly List<string> History = new();
    internal int Meeting;
    internal float Ready;
    internal int Systems;
    internal byte Ballot = 255;
    internal bool VotingEligible;
    internal bool NeedsSync;
}

internal sealed record Snapshot(byte Owner, int Revision, int Meeting, byte[] Warm, Goal[] Offers,
    Goal Active, int Count, int Stage, bool Published, string[] Clues, string[] History, float Wait);

public static partial class EnigmaRuntime
{
    private static readonly BepInEx.Logging.ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("MTOU.Enigma");
    internal static readonly Dictionary<byte, Case> Cases = new();
    internal static HashSet<byte>? Warm;
    internal static Snapshot? View;
    internal static int Meeting;
    internal static float Ready;
    public static void ReduceCooldown(PlayerControl player, float seconds)
    {
        if (Cases.TryGetValue(player.PlayerId, out var active) && active.Ready > Time.time)
            active.Ready = Math.Max(Time.time, active.Ready - Math.Max(0, seconds));
        if (PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.PlayerId == player.PlayerId && Ready > Time.time)
            Ready = Math.Max(Time.time, Ready - Math.Max(0, seconds));
    }
    internal static bool Polish;
    internal static EnigmaOptions Options => OptionGroupSingleton<EnigmaOptions>.Instance;
    private static readonly System.Random Rng = new();
    internal static bool IsOwner(PlayerControl? p) => MarmoSession.Alive(p) && p!.Data.Role is EnigmaRole;
    internal static bool Local => IsOwner(PlayerControl.LocalPlayer) && View?.Owner == PlayerControl.LocalPlayer.PlayerId;
    internal static bool Open => MeetingHud.Instance && MeetingHud.Instance.state is MeetingHud.MeetingStates.Discussion or MeetingHud.MeetingStates.NotVoted or MeetingHud.MeetingStates.Voted;
    internal static IEnumerable<PlayerControl> Players() => PlayerControl.AllPlayerControls.ToArray().Where(p =>
        p && p.Data && !p.Data.Disconnected && p.Data.Role && p.Data.Role is not TownOfUs.Roles.Other.SpectatorRole);
    internal static bool Enemy(PlayerControl p) => p.Data.Role.IsImpostor || p.Data.Role.IsNeutral();
    internal static bool Killer(PlayerControl p) => p.Data.Role.IsImpostor || p.Data.Role.GetRoleAlignment() == RoleAlignment.NeutralKilling;

    internal static void Clear()
    {
        ClearLabels(); Cases.Clear(); Warm = null; View = null; Meeting = 0; Ready = 0;
        LastChat = ""; Inbox = new(); RevealSerial = 0; LastOptions = 0; NextTick = NextRoster = 0; OfferText = "";
    }

    internal static void EnsurePlayers()
    {
        Warm ??= Investigation.Groups(Players().Select(p => p.PlayerId), Rng);
        foreach (var p in PlayerControl.AllPlayerControls)
            if (IsOwner(p) && !Cases.ContainsKey(p.PlayerId))
                Cases.Add(p.PlayerId, new Case { NeedsSync = true, Meeting = Meeting });
    }

    internal static string Clean(string text) => text.WithoutRichText().Replace("<","").Replace(">","").Replace("\n"," ").Replace("\r"," ");
    internal static string Group(byte id) => Warm!.Contains(id) ? "Warm" : "Cold";
    internal static string Faction(PlayerControl p) => p.Data.Role.IsImpostor ? "Impostor" : p.Data.Role.IsNeutral() ? "Neutral" : "Crewmate";
    internal static string[] Facts(PlayerControl p) =>
        [Group(p.PlayerId), Faction(p), Clean(p.Data.Role.GetRoleName()), Clean(p.Data.PlayerName)];

    internal static void RefreshTarget(Case c)
    {
        if (c.Book.Published) return;
        var p = c.Target == 255 ? null : MarmoSession.Player(c.Target);
        if (!MarmoSession.Alive(p))
        {
            if (c.Target != 255)
            {
                if (c.Clues.Length > 0) c.History.Add(string.Join(" / ", c.Clues));
                c.Target = 255; c.Clues = []; c.NeedsSync = true;
            }
            var candidates = Players().Where(x => MarmoSession.Alive(x) && Killer(x)).ToArray();
            if (candidates.Length == 0) return;
            p = candidates[Rng.Next(candidates.Length)];
            c.Target = p.PlayerId;
            c.NeedsSync = true;
        }
        if (c.Clues.Length < c.Book.Stage)
        {
            c.Clues = c.Clues.Concat(Facts(p!).Skip(c.Clues.Length).Take(c.Book.Stage-c.Clues.Length)).ToArray();
            c.NeedsSync = true;
        }
    }

    private static bool CanRepair(int alive)
    {
        var settings = OptionGroupSingleton<TownOfUs.Options.GameMechanicOptions>.Instance;
        return alive > settings.PlayerCountWhenSabotagesDisable.Value && Players().Any(p =>
            p.Data.Role.IsImpostor && (!p.HasDied() || settings.CanSabotageWhenDead.Value));
    }

    internal static bool Possible(PlayerControl owner, Case c, Goal g)
    {
        var others = Players().Where(p => p != owner && MarmoSession.Alive(p)).ToArray();
        var evidence = c.Book.EvidenceFor(g);
        bool New(int key) => !evidence.Contains(key);
        int left = Investigation.Need(g) - evidence.Count;
        bool hasVotes = owner.GetVoteData() && owner.GetVoteData().VotesRemaining > 0;
        return g switch
        {
            Goal.Investigation => others.Count(p => New(p.PlayerId)) >= left,
            Goal.Trust => others.Count(p => p.IsCrewmate() && New(p.PlayerId)) >= left,
            Goal.Suspicion => others.Any(Enemy),
            Goal.Exploration => ShipStatus.Instance.AllRooms.ToArray().Where(r => r && r.roomArea)
                .Select(r => (int)r.RoomId).Distinct().Count(New) >= left,
            Goal.Emergency => CanRepair(others.Length+1) && HasPanels(),
            Goal.Discovery => others.Length >= 2 && others.Any(Killer),
            Goal.Sacrifice => others.Any(p => p.IsCrewmate()) && (hasVotes || c.Book.Active == g),
            Goal.Participation => others.Length > 0 && (hasVotes || c.Book.Active == g),
            Goal.Witness => others.Any(Killer),
            _ => false
        };
    }

    internal static void Record(Case c, Goal goal, int key = 0)
    {
        if (c.Book.Record(goal,key)) EvidenceChanged(c,goal,key);
    }

    private static void EvidenceChanged(Case c,Goal goal,int key)
    {
        c.NeedsSync = true;
        RefreshTarget(c);
        Log.LogInfo($"Enigma evidence: objective={goal}, progress={(c.Book.Done.Contains(goal) ? Investigation.Need(goal) : c.Book.Seen.Count)}/{Investigation.Need(goal)}, stage={c.Book.Stage}, key={key}.");
    }

    internal static bool Near(PlayerControl p, PlayerControl other) => p != other && MarmoSession.Alive(other) && !other.inVent &&
        Vector2.Distance(p.GetTruePosition(),other.GetTruePosition()) <= p.Data.Role.GetAbilityDistance() &&
        !PhysicsHelpers.AnyNonTriggersBetween(p.GetTruePosition(),
            (other.GetTruePosition()-p.GetTruePosition()).normalized,
            Vector2.Distance(p.GetTruePosition(),other.GetTruePosition()),Constants.ShipAndObjectsMask);

    internal static void Inspect(PlayerControl p, Case c, byte id)
    {
        var other = MarmoSession.Player(id);
        if (!MarmoSession.InRound || MeetingHud.Instance || ExileController.Instance || p.inVent ||
            c.Ready > Time.time || !other || !Near(p, other!) ||
            c.Book.Published || c.Book.Stage >= 4) return;
        c.Ready = Time.time + Options.Cooldown.Value;
        c.NeedsSync = true;
        // Use the same evidence path as every other objective.
        var goal=c.Book.Active;
        if (c.Book.Inspect(id,other!.IsCrewmate(),Enemy(other!))) EvidenceChanged(c,goal,id);
        EchoRuntime.Record(p,other);
    }
}


