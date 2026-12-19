// Alliance combat is covered separately by AllianceCombatTests. These scenarios
// exercise Pelican's timing/meeting lifecycle with unrelated players.
namespace TouMarmo.Modules;
public static class AllianceCombatRuntime
{
    public static bool Blocked(PlayerControl source, PlayerControl? target) => false;
}
