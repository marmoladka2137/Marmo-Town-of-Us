using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.Hud;
using TownOfUs.Buttons.Crewmate;
using TownOfUs.Buttons.Impostor;

namespace TouMarmo.Modules;

// Position is committed by the button on click. Leaving it is allowed; leaving
// the round/role is not. No new network messages are needed for these placements.
public static class DelayedPlacement
{
    public static bool CanFinish(PlayerControl? player, RoleBehaviour? role) =>
        MarmoSession.InRound && !MeetingHud.Instance && ShipStatus.Instance &&
        MarmoSession.Alive(player) && role && player!.Data.Role == role;

    public static void Clear()
    {
        foreach (var button in CustomButtonManager.Buttons)
        {
            if (button is SentryPlaceCameraButton sentry) sentry.CancelPlacement();
            else if (button is MinerPlaceVentButton miner) miner.CancelPlacement();
        }
    }

    [RegisterEvent(-200000)] public static void Meeting(StartMeetingEvent e) => Clear();
    [RegisterEvent] public static void End(GameEndEvent e) => Clear();
    [RegisterEvent] public static void Death(PlayerDeathEvent e)
    {
        if (e.Player.AmOwner) Clear();
    }
}
