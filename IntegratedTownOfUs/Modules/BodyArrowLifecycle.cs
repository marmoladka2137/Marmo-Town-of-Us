using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using TownOfUs.Events.TouEvents;

namespace TownOfUs.Modules;

// Delayed corpse notifications belong to the round in which they were queued.
// A ship can survive a meeting, so comparing ShipStatus alone is insufficient.
public static class BodyArrowLifecycle
{
    public static uint Generation { get; private set; }
    public static bool CanCreate(ShipStatus ship, uint generation) =>
        ship && ship == ShipStatus.Instance && generation == Generation &&
        TouMarmo.Modules.MarmoSession.InRound && !MeetingHud.Instance && !ExileController.Instance;

    [RegisterEvent(int.MinValue)]
    public static void Meeting(StartMeetingEvent e) => Generation++;
    [RegisterEvent(int.MinValue)]
    public static void End(GameEndEvent e) => Generation++;
    [RegisterEvent(int.MinValue)]
    public static void Round(RoundStartEvent e) { if (e.TriggeredByIntro) Generation++; }
}
