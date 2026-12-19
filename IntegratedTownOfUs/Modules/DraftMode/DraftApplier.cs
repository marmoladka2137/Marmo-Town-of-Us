using AmongUs.GameOptions;


namespace TownOfUs.Modules.DraftMode
{
    public static class DraftApplier
    {
        public static Action<byte, string, ushort> OnAssignRoleRequested = DefaultAssignmentHandler;

        internal static List<DraftSlotState> PendingDraftStates = new();

        public static void StorePendingDraftStates(IReadOnlyList<DraftSlotState> slotStates)
        {
            if (slotStates == null) return;
            PendingDraftStates = slotStates.Select(s => new DraftSlotState
            {
                PlayerId = s.PlayerId, SlotNumber = s.SlotNumber, ChosenRoleId = s.ChosenRoleId,
                ForcedRoleName = s.ForcedRoleName, HasPicked = s.HasPicked
            }).ToList();
        }

        public static void ApplyDraftResults(IReadOnlyList<DraftSlotState> slotStates)
        {
            if (slotStates == null) return;

            foreach (var s in slotStates)
            {
                var roleName = s.ForcedRoleName;
                if (string.IsNullOrEmpty(roleName))
                    roleName = DraftRolePool.GetRoleNameFromId(s.ChosenRoleId);

                try
                {
                    OnAssignRoleRequested?.Invoke(s.PlayerId, roleName, s.ChosenRoleId);
                }
                catch (Exception e)
                {
                    MiscUtils.LogInfo(Events.TownOfUsEventHandlers.LogLevel.Warning, $"DraftApplier: assignment handler threw: {e}");
                }
            }
        }

        private static void DefaultAssignmentHandler(byte playerId, string roleName, ushort roleId)
        {
            if (!AmongUsClient.Instance.AmHost)
                return;

            var player = MiscUtils.PlayerById(playerId);

            if (player == null)
            {
                MiscUtils.LogInfo(Events.TownOfUsEventHandlers.LogLevel.Warning,
                    $"DraftApplier: no PlayerControl found for player {playerId}, cannot assign role {roleName}");
                return;
            }


            if (TouMarmo.Modules.TrollLobby.TrollRuntime.Host)
                TouMarmo.Modules.TrollLobby.TrollRuntime.Assign(player, (RoleTypes)roleId);
            else
                player.RpcSetRole((RoleTypes)roleId, true);
        }
    }
}
