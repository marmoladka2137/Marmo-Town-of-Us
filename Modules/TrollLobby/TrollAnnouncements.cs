using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using InnerNet;
using TownOfUs.Patches.Options;
using UnityEngine;

namespace TouMarmo.Modules.TrollLobby;

// Host policy remains private. Only the active flag and public command name
// are broadcast; no player names, nominated roles, modifiers or blocks.
internal static class TrollAnnouncements
{
    private static readonly HashSet<uint> announcedPlayers=new();
    private static readonly Queue<string> messages=new();
    private static bool? active;
    private static float nextCheck,nextRequest;
    private static int requests;
    private static bool shownInLobby,disabledForRoom;
    internal static bool IsActive=>active==true && !disabledForRoom;

    internal static void Reset()
    {
        announcedPlayers.Clear();messages.Clear();active=null;nextCheck=nextRequest=0;requests=0;shownInLobby=false;disabledForRoom=false;
    }

    internal static void Publish(bool enabled,string command="")
    {
        var client = AmongUsClient.Instance;
        var player = PlayerControl.LocalPlayer;
        if (!client || !client.AmHost || !client.AmConnected ||
            client.GameState != InnerNetClient.GameStates.Joined ||
            !LobbyBehaviour.Instance || !player || !player.Data || player.Data.Disconnected) return;
        RpcAnnouncement(player,enabled,command);
    }

    [MethodRpc(4880,LocalHandling=RpcLocalHandling.Before)]
    internal static void RpcAnnouncement(PlayerControl host,bool enabled,string command)
    {
        if (!host || !host.IsHost() || !LobbyBehaviour.Instance) return;
        if(!string.IsNullOrEmpty(command) && !TrollCommands.Commands.Contains(command,StringComparer.Ordinal)) return;
        if(enabled && disabledForRoom) return;
        if(!enabled && !disabledForRoom)
        {
            disabledForRoom=true;
            TrollRuntime.ObserveDisabled();
        }
        if(active!=enabled || !shownInLobby)
        {
            active=enabled;shownInLobby=true;
            if(enabled) Enqueue("This is a TROLL LOBBY. The host can control role and modifier assignments. The host can disable the mode permanently with /trolloff.");
            else Enqueue("TROLL LOBBY has been disabled for this room. All manual assignments and blocks are cleared.");
        }
        if(!string.IsNullOrEmpty(command) && enabled)
            Enqueue($"Host used {command}. Use /trolloff to disable Troll Lobby (host only).");
        if(command=="/trolloff" && !enabled)
            Enqueue("Host used /trolloff. Troll Lobby cannot be enabled again in this room.");
    }

    [MethodRpc(4881,LocalHandling=RpcLocalHandling.Before)]
    internal static void RpcRequestStatus(PlayerControl requester)
    {
        if (!requester || !requester.Data || requester.Data.Disconnected ||
            !AmongUsClient.Instance || !AmongUsClient.Instance.AmHost ||
            !LobbyBehaviour.Instance) return;
        if(TrollRuntime.Host) Publish(true);
        else if(TrollRuntime.DisabledForRoom) Publish(false);
    }

    private static void Enqueue(string message)
    {
        if(messages.Count<32) messages.Enqueue(message);
    }

    internal static void Tick()
    {
        if(!LobbyBehaviour.Instance)
        {
            announcedPlayers.Clear();
            requests=0;nextRequest=0;shownInLobby=false;messages.Clear();
            return;
        }
        var client = AmongUsClient.Instance;
        if (!client || !client.AmConnected || client.GameState != InnerNetClient.GameStates.Joined)
            return;

        if(client.AmHost && Time.unscaledTime>=nextCheck)
        {
            nextCheck=Time.unscaledTime+.5f;
            if(TrollRuntime.Host || TrollRuntime.DisabledForRoom)
            {
                bool newPlayer=false;
                foreach(var player in TrollRuntime.Players) newPlayer|=announcedPlayers.Add(player.NetId);
                if(newPlayer) Publish(TrollRuntime.Host);
            }
            else if(active==true)
            {
                // A migrated host never inherits secret policy. Disable visibly.
                Publish(false);
            }
        }
        if(!client.AmHost && !shownInLobby &&
            requests<2 && ClientBuildGate.Trusted && Time.unscaledTime>=nextRequest &&
            PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.Data && !PlayerControl.LocalPlayer.Data.Disconnected)
        {
            requests++;
            nextRequest=Time.unscaledTime+3f;
            RpcRequestStatus(PlayerControl.LocalPlayer);
        }
        if(messages.Count==0 || !PlayerControl.LocalPlayer || !PlayerControl.LocalPlayer.Data ||
            !HudManager.Instance || !HudManager.Instance.Chat ||
            !HudManager.Instance.Chat.scroller || !HudManager.Instance.Chat.scroller.Inner ||
            !TeamChatPatches.PublicChatItems || !TeamChatPatches.MergedChatItems) return;
        while(messages.Count>0)
            MiscUtils.AddSimpleSystemChat("<color=#FF6666>TROLL LOBBY</color>",messages.Dequeue(),showHeadsup:true);
    }
}
