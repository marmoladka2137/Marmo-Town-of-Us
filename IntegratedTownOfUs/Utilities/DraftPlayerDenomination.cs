namespace TownOfUs.Utilities;

internal static class DraftPlayerDenomination
{
    // Mira 1.8.0 identifies draft spectators by player name.
    internal static string GetBestPlayerDenomination(this PlayerControl player) =>
        player.Data.PlayerName;
}
