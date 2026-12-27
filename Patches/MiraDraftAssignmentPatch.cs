using HarmonyLib;
using MiraAPI.GameOptions;
using TownOfUs.Modules.DraftMode;
using TownOfUs.Options;

namespace TouMarmo.Patches;

// Port of the Mira 1.8.0 RoleManager.SelectRoles verification hook.
[HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
internal static class MiraDraftAssignmentPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void VerifyDraftRoles()
    {
        if (DraftApplier.PendingDraftStates.Count == 0) return;
        if (OptionGroupSingleton<RoleOptions>.Instance.CurrentRoleDistribution() is RoleDistribution.Draft)
            DraftApplier.VerifyAppliedDraftResults();
        else
            DraftApplier.Clear();
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnDisconnected))]
internal static class MiraDraftConnectionCleanupPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void ResetDraft()
    {
        TownOfUs.Patches.DraftMode.GameStartPatch.SkipIntercept = false;
        TownOfUs.Patches.DraftMode.GameStartPatch.PostDraftCountdownActive = false;
        TownOfUs.Patches.DraftMode.GameStartPatch.ShipStartInProgress = false;

        if (!DraftManager.IsDraftActive && DraftApplier.PendingDraftStates.Count == 0) return;

        DraftManager.Reset(cancelledBeforeCompletion: true);
        DraftScreenController.Hide();
        DraftCancelButton.Hide();
        DraftShuffleButton.HideAndReset();
        DraftSidebarManager.Deactivate();
    }
}
