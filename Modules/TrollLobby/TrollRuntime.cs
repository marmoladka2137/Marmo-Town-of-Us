using AmongUs.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Modifiers.Types;
using MiraAPI.Roles;
using TownOfUs.Modules.DraftMode;
using TownOfUs.Modifiers.Game.Assailant;

namespace TouMarmo.Modules.TrollLobby;

public static class TrollRuntime
{
    public static bool Enabled { get; private set; }
    public static bool DisabledForRoom { get; private set; }
    public static bool CreationEnabled;
    public static readonly TrollPolicy Policy = new();
    private static readonly Dictionary<int, ushort> Proposals = new();
    private static bool collecting;
    private static bool modifiersAssigned;
    private static readonly Dictionary<int, ushort> committedRoles = new();
    public static bool Host => Enabled && AmongUsClient.Instance && AmongUsClient.Instance.AmHost;
    public static IEnumerable<PlayerControl> Players => PlayerControl.AllPlayerControls.ToArray().Where(p => p && p.Data && !p.Data.Disconnected);
    public static IEnumerable<RoleBehaviour> Roles => RoleManager.Instance.AllRoles.ToArray().Where(r => r && !RoleManager.IsGhostRole(r.Role));
    public static IEnumerable<GameModifier> Modifiers => ModifierManager.Modifiers.OfType<GameModifier>();
    public static string RoleName(RoleBehaviour r) => r.GetRoleName().WithoutRichText();
    public static string ModName(GameModifier m) => m.ModifierName.WithoutRichText();
    public static string Faction(RoleBehaviour r) => r.IsImpostor ? "Impostor" : r.IsNeutral() ? "Neutral" : "Crewmate";
    public static void NewLobby(bool enabled)
    {
        // A new HostGame call while the existing lobby is still present
        // must never clear its one-way disable lock.
        if (DisabledForRoom && (LobbyBehaviour.Instance || MarmoSession.GameActive)) return;
        DisabledForRoom=false;
        Enabled=enabled;
        ResetPolicy();
        TrollAnnouncements.Reset();
    }
    private static void ResetPolicy()
    {
        Policy.Reset(); Proposals.Clear(); committedRoles.Clear(); collecting=false; modifiersAssigned=false;
    }
    public static void Disable()
    {
        if (!Host) return;
        DisabledForRoom=true;
        Enabled=false;
        CreationEnabled=false;
        ResetPolicy();
        TrollAnnouncements.Publish(false,"/trolloff");
    }
    internal static void ObserveDisabled()
    {
        DisabledForRoom=true;
        Enabled=false;
        CreationEnabled=false;
        ResetPolicy();
    }
    public static void Clear()
    {
        DisabledForRoom=false;
        Enabled=false;
        CreationEnabled=false;
        ResetPolicy();
        TrollAnnouncements.Reset();
    }
    public static void EndGame() { Policy.EndGame(); Proposals.Clear(); committedRoles.Clear(); collecting = false; modifiersAssigned = false; }
    public static bool Allowed(PlayerControl p, ushort role) =>
        !Host || Allowed(p, role, Roles.FirstOrDefault(r => (ushort)r.Role == role));

    private static bool Allowed(PlayerControl p, ushort role, RoleBehaviour? r)
    {
        if (Policy.Modifiers.TryGetValue(p.OwnerId, out var modifierId) &&
            Modifiers.Any(m => m.TypeId == modifierId && m is (SilenceModifier or HeavyHandModifier)) && !SilenceModifier.CanReceive(r)) return false;
        if (Policy.Roles.TryGetValue(p.OwnerId, out var manual)) return role == manual;
        return r && !Policy.Blocked(p.Data.PlayerName, "role", role.ToString()) &&
            !Policy.Blocked(p.Data.PlayerName, "faction", Faction(r!));
    }
    public static int Capacity(ushort id)
    {
        var role = Roles.FirstOrDefault(r => (ushort)r.Role == id);
        if (id == (ushort)RoleTypes.Crewmate || id == (ushort)RoleTypes.Impostor) return 255;
        return role is ICustomRole custom ? Math.Max(1, custom.GetCount() ?? 1) :
            Math.Max(1, GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetNumPerGame((RoleTypes)id));
    }
    public static bool DraftAllowed(byte playerId, ushort id)
    {
        if (!Host) return true;
        var p = Players.FirstOrDefault(p => p.PlayerId == playerId);
        if (p == null || !p || !Allowed(p, id)) return false;
        if (Policy.Roles.ContainsKey(p.OwnerId)) return true;
        var reserved = Policy.Roles.Count(x => x.Value == id && Players.Any(q => q.OwnerId == x.Key));
        var picked = DraftManager.States.Count(s => s.HasPicked && s.ChosenRoleId == id &&
            !Players.Any(q => q.PlayerId == s.PlayerId && Policy.Roles.ContainsKey(q.OwnerId)));
        return reserved + picked < Capacity(id);
    }
    public static bool DraftAllowedSlot(int slot, ushort id)
    {
        var state = DraftManager.GetStateForSlot(slot);
        return !Host || state == null || DraftAllowed(state.PlayerId, id);
    }
    public static ushort DraftFallback(byte id)
    {
        var player = Players.FirstOrDefault(p => p.PlayerId == id);
        if (player != null && player && Policy.Roles.TryGetValue(player.OwnerId, out var forced)) return forced;
        // Prefer a base role over spawning a disabled custom role.
        return Roles.OrderBy(r => r.Role == RoleTypes.Crewmate ? 0 : r.Role == RoleTypes.Impostor ? 1 : 2)
            .Where(r => (r.Role is RoleTypes.Crewmate or RoleTypes.Impostor || r is ICustomRole c && c.GetCount() > 0) && DraftAllowed(id, (ushort)r.Role))
            .Select(r => (ushort)r.Role).FirstOrDefault();
    }
    public static void BeginAssignments() { if (Host) { Proposals.Clear(); committedRoles.Clear(); collecting = true; modifiersAssigned = false; } }
    public static void Assign(PlayerControl p, RoleTypes role)
    {
        if (Host && collecting) Proposals[p.OwnerId] = (ushort)role;
        else p.RpcSetRole(role);
    }
    public static void Commit()
    {
        if (!Host || !collecting) return;
        collecting = false;
        var players = Players.Where(p => !TownOfUs.Roles.Other.SpectatorRole.TrackedSpectators.Contains(p.Data.PlayerName)).ToList();
        ushort Proposal(PlayerControl p) => Proposals.GetValueOrDefault(p.OwnerId, (ushort)(p.Data.Role ? p.Data.Role.Role : RoleTypes.Crewmate));
        var seats = TrollPolicy.ReserveSeats(
            players.Select(Proposal),
            players.Where(p => Policy.Roles.ContainsKey(p.OwnerId)).Select(p =>
                (Proposal(p), Policy.Roles[p.OwnerId])));
        while (seats.Count < players.Count) seats.Add((ushort)RoleTypes.Crewmate);
        ushort? Preferred(int pid) => Policy.Roles.TryGetValue(pid, out var manual) ? manual : Proposals.TryGetValue(pid, out var proposed) ? proposed : null;
        // Snapshot the registry once. Enumerating all native roles for each
        // cell blocks the main thread during the host's start handshake.
        var registry = new Dictionary<ushort, RoleBehaviour>();
        foreach (var role in Roles) registry.TryAdd((ushort)role.Role, role);
        var ids = players.Select(p => p.OwnerId).ToArray();
        var byOwner = players.ToDictionary(p => p.OwnerId);
        bool Legal(int pid, ushort id) => Allowed(byOwner[pid], id, registry.GetValueOrDefault(id));
        var plan = TrollPolicy.Match(ids, seats, Legal, Preferred);
        if (plan == null)
        {
            // Add fallback seats only after the generated pool fails matching.
            // Keep usable generated seats; never duplicate a custom role.
            seats.AddRange(Enumerable.Repeat((ushort)RoleTypes.Crewmate, players.Count));
            seats.AddRange(Enumerable.Repeat((ushort)RoleTypes.Impostor, players.Count));
            plan = TrollPolicy.Match(ids, seats, Legal, Preferred)
                ?? throw new InvalidOperationException("Troll Lobby preflight was bypassed: no legal role assignment.");
            Notice("Blocks conflict with the generated role pool. Legal base roles were used for this game.");
        }
        foreach (var p in players)
        {
            var selected = plan[p.OwnerId];
            committedRoles[p.OwnerId] = selected;
            // A proposed role has not been sent yet. Use Mira's initial assignment
            // rather than resetting roleAssigned as for a mid-game conversion.
            var assigned = p.roleAssigned && p.Data.Role;
            var current = assigned ? (ushort)p.Data.Role.Role : (ushort?)null;
            var action = TrollPolicy.Dispatch(Proposals.ContainsKey(p.OwnerId), current, selected);
            if (action == TrollPolicy.RoleDispatch.Initial) p.RpcSetRole((RoleTypes)selected);
            else if (action == TrollPolicy.RoleDispatch.Replace) p.RpcSetRole((RoleTypes)selected, true);
        }
        Info($"[TrollLobby] Committed {committedRoles.Count} roles from {Proposals.Count} proposals.");
        Proposals.Clear();
    }
    public static bool Preflight(out string error)
    {
        error = "";
        if (!Host) return true;
        foreach (var p in Players.Where(p => Policy.Roles.ContainsKey(p.OwnerId) || Policy.Modifiers.ContainsKey(p.OwnerId)))
        {
            if (TownOfUs.Roles.Other.SpectatorRole.TrackedSpectators.Contains(p.Data.PlayerName))
            { error = "Leave spectator mode before reserving a role."; return false; }
            if (Policy.Roles.TryGetValue(p.OwnerId, out var manualRole) && !Allowed(p, manualRole))
            { error = "Silence and Heavy Hand require a killing role. Change the role or clear that modifier reservation."; return false; }
        }
        foreach (var group in Policy.Roles.Where(x => Players.Any(p => p.OwnerId == x.Key)).GroupBy(x => x.Value))
            if (group.Count() > Capacity(group.Key))
            { error = "Manual role reservations exceed the current configured count. Clear a reservation or increase the count."; return false; }
        foreach (var group in Policy.Modifiers.Where(x => Players.Any(p => p.OwnerId == x.Key)).GroupBy(x => x.Value))
        {
            var modifier = Modifiers.FirstOrDefault(m => m.TypeId == group.Key);
            if (modifier == null || group.Count() > Math.Max(1, modifier.GetAmountPerGame()))
            { error = "Manual modifier reservations exceed the current configured count. Clear a reservation or increase the count."; return false; }
        }
        var assassin = Modifiers.FirstOrDefault(m => m is AssassinModifier);
        if (assassin != null)
        {
            int needed = Policy.Modifiers.Count(x => Players.Any(p => p.OwnerId == x.Key) &&
                Modifiers.Any(m => m.TypeId == x.Value && (m is AssassinModifier || m is DoubleShotModifier)));
            if (needed > Math.Max(1, assassin.GetAmountPerGame()))
            { error = "Manual shot modifiers require more Assassin copies than configured. Increase the count or clear a reservation."; return false; }
        }
        foreach (var p in Players)
            if (!Policy.Roles.ContainsKey(p.OwnerId) && !Allowed(p, (ushort)RoleTypes.Crewmate) && !Allowed(p, (ushort)RoleTypes.Impostor))
            { error = $"{p.Data.PlayerName}: allow at least one base faction (Crewmate or Impostor), or assign a role manually."; return false; }
        return true;
    }
    public static bool AssignModifiers(List<PlayerControl> players)
    {
        if (!Host) return false;
        // Vanilla/API selection paths can request modifiers before the final
        // host role plan is committed. CoAssignTargets performs the real pass
        // afterwards, against the final roles rather than temporary ones.
        if (collecting) return true;
        if (modifiersAssigned) return true;
        modifiersAssigned = true;
        var counts = new Dictionary<uint, int>();
        foreach (var p in players)
            if (Policy.Modifiers.TryGetValue(p.OwnerId, out var id))
            {
                if (Modifiers.Any(m => m.TypeId == id && m is DoubleShotModifier))
                {
                    var assassin = Modifiers.FirstOrDefault(m => m is AssassinModifier);
                    if (assassin != null)
                    {
                        if (!p.HasModifier(assassin.TypeId)) p.RpcAddModifier(assassin.TypeId);
                        counts[assassin.TypeId] = counts.GetValueOrDefault(assassin.TypeId) + 1;
                    }
                }
                if (!p.HasModifier(id)) p.RpcAddModifier(id);
                counts[id] = counts.GetValueOrDefault(id) + 1;
            }
        // These native validators reserve faction-specific attempts. Manual
        // grants must consume the corresponding faction budget as well as the
        // aggregate amount, including the Assassin dependency of shot mods.
        int Count<T>(bool impostor) where T : BaseModifier => players.Count(p => p.HasModifier<T>() &&
            (p.Data.Role.TeamType == RoleTeamTypes.Impostor) == impostor);
        AssassinModifier.ImpostorAssassinAttempts = Count<AssassinModifier>(true);
        AssassinModifier.NeutralAssassinAttempts = Count<AssassinModifier>(false);
        DoubleShotModifier.ImpostorDoubleShotAttempts = Count<DoubleShotModifier>(true);
        DoubleShotModifier.NeutralDoubleShotAttempts = Count<DoubleShotModifier>(false);
        OverclockerModifier.ImpostorOverclockerAttempts = Count<OverclockerModifier>(true);
        OverclockerModifier.NeutralOverclockerAttempts = Count<OverclockerModifier>(false);
        var random = new System.Random();
        foreach (var mod in Modifiers.OrderBy(_ => random.Next()).OrderByDescending(m => m.Priority()))
        {
            int amount = Math.Max(0, mod.GetAmountPerGame() - counts.GetValueOrDefault(mod.TypeId));
            if (amount <= 0 || mod.GetAssignmentChance() <= 0) continue;
            TrollModifierSelection.Assign(players, amount, mod.GetAssignmentChance(), random,
                p => !p.HasModifier(mod.TypeId) && CompatibleWithReservation(p, mod) &&
                    !Policy.Blocked(p.Data.PlayerName, "modifier", mod.TypeId.ToString()) &&
                    (p.Data.Role is not ICustomRole role || role.IsModifierApplicable(mod)) &&
                    mod.CanSpawnOnCurrentMode() && mod.IsModifierValidOn(p.Data.Role),
                p => !p.HasModifier(mod.TypeId) && (p.Data.Role is not ICustomRole role || role.IsModifierApplicable(mod)) && mod.IsModifierValidOnPostCheck(p.Data.Role),
                p => p.RpcAddModifier(mod.TypeId));
        }
        VerifyAssignments();
        return true;
    }
    private static bool CompatibleWithReservation(PlayerControl player, GameModifier candidate)
    {
        if (!Policy.Modifiers.TryGetValue(player.OwnerId, out var reserved)) return true;
        var manual = Modifiers.FirstOrDefault(m => m.TypeId == reserved);
        // Shot upgrades replace one another elsewhere in the mod. Never let a
        // random upgrade displace the host's exact reserved shot modifier.
        return TrollModifierSelection.PreservesReservedShot(manual is DoubleShotModifier, candidate is DoubleShotModifier,
            manual?.GetType() == candidate.GetType());
    }
    internal static bool HasCommittedRole(int owner) => Host && committedRoles.ContainsKey(owner);
    public static void VerifyAssignments()
    {
        if (!Host) return;
        foreach (var p in Players)
        {
            if (committedRoles.TryGetValue(p.OwnerId, out var expected) && (p.Data.Role == null || !p.Data.Role || (ushort)p.Data.Role.Role != expected))
                Error($"[TrollLobby] Role assignment mismatch for client {p.OwnerId}: expected {expected}, received {p.Data.Role?.Role}");
            if (modifiersAssigned && Policy.Modifiers.TryGetValue(p.OwnerId, out var mod) && !p.HasModifier(mod))
                Error($"[TrollLobby] Reserved modifier {mod} is missing on client {p.OwnerId} after initial assignment");
        }
    }
    public static void Notice(string text)
    {
        if (PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.Data)
            MiscUtils.AddSystemChat(PlayerControl.LocalPlayer.Data, "TROLL LOBBY", text);
    }
}


