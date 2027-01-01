using AmongUs.GameOptions;

namespace TownOfUs.Modules.DraftMode;

public static class DraftApplier
{
    internal static List<DraftSlotState> PendingDraftStates = [];

    public static void Clear()
    {
        PendingDraftStates.Clear();
    }

    public static void StorePendingDraftStates(IReadOnlyList<DraftSlotState> slotStates)
    {
        // The UI can mutate its slots while the recap is showing.
        PendingDraftStates = slotStates.Where(s => s != null && s.HasPicked && MiscUtils.PlayerById(s.PlayerId) != null)
            .Select(s => new DraftSlotState
            {
                PlayerId = s.PlayerId, SlotNumber = s.SlotNumber,
                HasPicked = true, ChosenRoleId = s.ChosenRoleId
            }).ToList();
    }

    public static void ApplyDraftResults(IReadOnlyList<DraftSlotState> slotStates)
    {
        if (!AmongUsClient.Instance.AmHost) return;

        foreach (var state in slotStates)
        {
            var player = MiscUtils.PlayerById(state.PlayerId);
            if (player == null) continue;

            if (TouMarmo.Modules.TrollLobby.TrollRuntime.Host)
                TouMarmo.Modules.TrollLobby.TrollRuntime.Assign(player, (RoleTypes)state.ChosenRoleId);
            else
                player.RpcSetRole((RoleTypes)state.ChosenRoleId, true);
        }
    }

    public static void VerifyAppliedDraftResults()
    {
        if (!AmongUsClient.Instance.AmHost) return;

        foreach (var state in PendingDraftStates)
        {
            var player = MiscUtils.PlayerById(state.PlayerId);
            // The final Troll plan can differ because of a reservation or block.
            if (player && TouMarmo.Modules.TrollLobby.TrollRuntime.HasCommittedRole(player.OwnerId)) continue;
            if (player?.Data?.Role == null || player.Data.Disconnected ||
                (ushort)player.Data.Role.Role == state.ChosenRoleId)
            {
                continue;
            }

            MiscUtils.LogInfo(Events.TownOfUsEventHandlers.LogLevel.Warning,
                $"[DraftApplier] Player {state.PlayerId} drafted role {state.ChosenRoleId} but ended with {(ushort)player.Data.Role.Role}; reapplying draft role");
            player.RpcSetRole((RoleTypes)state.ChosenRoleId, true);
        }

        PendingDraftStates.Clear();
    }
}