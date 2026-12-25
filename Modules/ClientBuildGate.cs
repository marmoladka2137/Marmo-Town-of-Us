using System.Reflection;
using HarmonyLib;
using MiraAPI;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using Reactor.Networking.Rpc;
using TownOfUs.Networking;
using UnityEngine;
namespace TouMarmo.Modules;

public static class ClientBuildGate
{
    private static readonly Dictionary<uint,NetData> pendingOptions=new();
    private static int hostId=int.MinValue;
    private static float deadline,nextHello;
    private static bool rejected,helloSent;
    internal static readonly MethodInfo SyncOptionsHandler = AccessTools.Method(
        typeof(ModdedOptionsManager), "HandleSyncOptions", [typeof(bool), typeof(NetData[])]);
    private static readonly Action<bool, NetData[]> ApplyOptions = SyncOptionsHandler.CreateDelegate<Action<bool, NetData[]>>();
    private static PlayerControl? cachedHost;
    public static PlayerControl? Host
    {
        get
        {
            var c=AmongUsClient.Instance;
            if(!c) return null;
            var id=c.HostId;
            if(cachedHost is { } current && current && current.OwnerId==id) return current;
            var players=PlayerControl.AllPlayerControls;
            for(var i=0;i<players.Count;i++)
            {
                var player=players[i];
                if(player && player.OwnerId==id) return cachedHost=player;
            }
            return cachedHost=null;
        }
    }
    public static bool Bypass => !AmongUsClient.Instance || AmongUsClient.Instance.AmHost || TutorialManager.InstanceExists;
    public static bool Trusted => Bypass || Host is { } p && BuildCompatibility.Verified(p);
    public static void Reset()
    {
        cachedHost=null;hostId=int.MinValue;deadline=nextHello=0;rejected=helloSent=false;pendingOptions.Clear();
    }
    private static void Hello(int target) => Rpc<SendClientModInfoRpc>.Instance.SendTo(PlayerControl.LocalPlayer,target,
        new Dictionary<byte,string>{{BuildCompatibility.ManifestKey,BuildCompatibility.Manifest}});
    public static void Receive(PlayerControl peer)
    {
        var c=AmongUsClient.Instance;
        if(!c || !c.AmConnected || c.GameState == InnerNet.InnerNetClient.GameStates.NotJoined ||
            !peer || !PlayerControl.LocalPlayer || !PlayerControl.LocalPlayer.Data) return;
        if(c.AmHost)
        {
            // MiraAPI.CreatePlayerPatch already sends the complete settings to this peer.
            // Retried handshakes must never repeat that transfer or broadcast to the lobby.
            if(!peer.AmOwner && peer.OwnerId>=0) Hello(peer.OwnerId);
            return;
        }
        if(peer.OwnerId!=c.HostId) return;
        ObserveHost(c.HostId);
        if (!BuildCompatibility.HasManifest(peer)) return;
        if(!BuildCompatibility.Verified(peer)) { Reject();return; }
        if(pendingOptions.Count==0) return;
        var data=pendingOptions.Values.ToArray();pendingOptions.Clear();
        try { ApplyOptions(false, data); }
        catch (Exception ex)
        {
            Error($"[MTOU lobby] Settings synchronization failed: {ex}");
            Reject("MTOU: lobby settings could not be synchronized. Rejoin using the same build as the host.");
        }
    }
    private static void ObserveHost(int id)
    {
        if (hostId==id && deadline!=0) return;
        if (hostId!=int.MinValue && hostId!=id) pendingOptions.Clear();
        hostId=id;
        deadline=Time.unscaledTime+30;
        nextHello=Time.unscaledTime;
        helloSent=false;
    }

    public static void Tick()
    {
        var c=AmongUsClient.Instance;
        if(!c || !c.AmConnected || c.GameState==InnerNet.InnerNetClient.GameStates.NotJoined)return;
        if(Bypass || rejected || !LobbyBehaviour.Instance || !PlayerControl.LocalPlayer || !PlayerControl.LocalPlayer.Data) return;
        ObserveHost(c.HostId);
        var host=Host;
        if(host is not null && host && BuildCompatibility.HasManifest(host) && !BuildCompatibility.Verified(host))
        { Reject();return; }
        // Even if the host's manifest arrived first, send our own hello once.
        // Otherwise a host who missed the initial packet can never verify us.
        if (Time.unscaledTime>=nextHello && (!helloSent || !Trusted) && c.HostId>=0)
        {
            nextHello=Time.unscaledTime+2;
            helloSent=true;
            Hello(c.HostId);
        }
        if(host is not null && host && BuildCompatibility.Verified(host))
        {
            if(pendingOptions.Count!=0) Receive(host);
            return;
        }
        if(Time.unscaledTime>=deadline) Reject();
    }

    public static void Reject(string? customReason=null)
    {
        if(rejected || Bypass) return;
        rejected=true;pendingOptions.Clear();
        string reason=customReason ?? "MTOU: incompatible or unverified host. All players need the exact same MTOU and MiraAPI build. Original TOU Mira and older MTOU builds are not compatible.";
        Warning(reason);
        AmongUsClient.Instance.LastCustomDisconnect=reason;
        AmongUsClient.Instance.ExitGame(DisconnectReasons.Custom);
        AmongUsClient.Instance.LastCustomDisconnect=reason;
    }
    public static bool Options(NetData[] data)
    {
        if(Bypass || (pendingOptions.Count==0 && Trusted)) return true;
        // Options arrive in chunks. Merge by ID until the host is authenticated;
        // never interpret another build's numeric option IDs in the local schema.
        if(!rejected && data!=null)
            foreach(var item in data)
                if(pendingOptions.Count<10000 && item.Data!=null && item.Data.Length<=65536)
                    pendingOptions[item.Id]=new NetData(item.Id,item.Data.ToArray());
        return false;
    }
}

[HarmonyPatch(typeof(HudManager),nameof(HudManager.Update))]
public static class ClientBuildGateUpdate
{
    [HarmonyPostfix] public static void Postfix()=>ClientBuildGate.Tick();
}
// Do not discard early settings chunks when LobbyBehaviour.Start runs.
[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.OnDisconnected))]
public static class ClientBuildGateDisconnect
{
    [HarmonyPrefix] public static void Prefix(){ClientBuildGate.Reset();BuildCompatibility.Clear();}
}
[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CoStartGameClient))]
public static class ClientBuildGateStart
{
    [HarmonyPrefix] public static bool Prefix(ref Il2CppSystem.Collections.IEnumerator __result)
    {
        if(ClientBuildGate.Trusted) return true;
        __result=new Il2CppSystem.Collections.ArrayList().GetEnumerator();
        ClientBuildGate.Reject();return false;
    }
}
[HarmonyPatch]
public static class ClientBuildOptionsGate
{
    public static MethodBase TargetMethod()=>ClientBuildGate.SyncOptionsHandler;
    [HarmonyPrefix] public static bool Prefix(NetData[] data)=>ClientBuildGate.Options(data);
}
[HarmonyPatch]
public static class ClientBuildModifierGate
{
    public static MethodBase TargetMethod()=>AccessTools.Method(typeof(MiraApiPlugin).Assembly.GetType("MiraAPI.Networking.Modifiers.AddModifierRpc"),"Handle");
    [HarmonyPrefix] public static bool Prefix(MiraAPI.Networking.Modifiers.ModifierData data)
    {
        if(!ClientBuildGate.Trusted) return false;
        // This arrow is created locally from the first corpse. It is not a
        // parameterless network modifier. Never turn a mis-mapped RPC into it.
        return ModifierManager.GetModifierType(data.TypeId)!=typeof(TouMarmo.Modifiers.JesterFirstBodyArrowModifier);
    }
}
