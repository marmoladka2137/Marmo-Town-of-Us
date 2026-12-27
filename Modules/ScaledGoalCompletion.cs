using MiraAPI.GameOptions;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles.Neutral;

namespace TouMarmo.Modules;

internal static class ScaledGoalCompletion
{
    private const byte Gambler=1, Papetir=2, Chef=3, Doom=4;

    internal static void Check()
    {
        if (!MarmoSession.IsHost || !MarmoSession.GameActive) return;
        DynamicRequirements.Invalidate();
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (!MarmoSession.Alive(player)) continue;
            switch (player.Data.Role)
            {
                case GamblerRole gambler when !gambler.EarnedGoal && gambler.HasWon:
                    RpcEarned(PlayerControl.LocalPlayer,player.PlayerId,Gambler);
                    break;
                case PapetirRole paper:
                    CheckPapetir(player, paper);
                    break;
                case ChefRole chef when !chef.EarnedServingWin && chef.TargetsServed:
                    RpcEarned(PlayerControl.LocalPlayer,player.PlayerId,Chef);
                    break;
                case DoomsayerRole doom when !doom.EarnedGuessWin && doom.AllGuessesCorrect &&
                    !OptionGroupSingleton<DoomsayerOptions>.Instance.DoomsayerGuessAllAtOnce:
                    RpcEarned(PlayerControl.LocalPlayer,player.PlayerId,Doom);
                    break;
                case LoanSharkRole:
                    SupportRoleRuntime.CheckCompletion(player);
                    break;
                case GravediggerRole:
                    Gravedigger.GravediggerRuntime.CheckCompletion(player);
                    break;
                case SoulCollectorRole collector:
                    collector.CheckTransformation();
                    break;
            }
        }
    }

    internal static void CheckPapetir(PlayerControl player, PapetirRole role)
    {
        if (MarmoSession.IsHost && MarmoSession.GameActive && MarmoSession.Alive(player) &&
            !role.EarnedGoal && role.MetWinCon)
            RpcEarned(PlayerControl.LocalPlayer, player.PlayerId, Papetir);
    }

    [MethodRpc(4967,LocalHandling=RpcLocalHandling.Before)]
    internal static void RpcEarned(PlayerControl host,byte id,byte kind)
    {
        if (!host || !host.IsHost() || !MarmoSession.GameActive) return;
        var player=MarmoSession.Player(id);
        if (!player || !player!.Data || player.Data.Disconnected) return;
        switch (player.Data.Role)
        {
            case GamblerRole gambler when kind==Gambler: gambler.EarnedGoal=true; break;
            case PapetirRole paper when kind==Papetir: paper.EarnedGoal=true; break;
            case ChefRole chef when kind==Chef: chef.TargetsServed=true; break;
            case DoomsayerRole doom when kind==Doom: doom.AllGuessesCorrect=true; break;
        }
    }
}
