using TownOfUs.Roles.Neutral;

namespace TouMarmo.Modules;

public static class SurvivorChatAccess
{
    // Existing native team-chat priorities; no new channel or RPC is needed.
    public const int Impostors = 30;
    public const int Vampires = 40;

    public static bool IsMember(PlayerControl? player, int channel)
    {
        if (!player || !player!.Data || player.Data.Disconnected) return false;
        if (player.Data.Role is SurvivorRole) return SurvivorTeamRuntime.HasFactionChat(player, channel);
        return channel switch
        {
            Impostors => player.IsImpostorAligned(),
            Vampires => player.Data.Role is VampireRole,
            _ => false
        };
    }

    public static bool MaySend(PlayerControl? player, int channel) =>
        MarmoSession.GameActive && MarmoSession.Alive(player) && IsMember(player, channel);
}
