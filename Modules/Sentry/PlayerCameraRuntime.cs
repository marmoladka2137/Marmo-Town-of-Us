using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Networking;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using UnityEngine;

namespace TouMarmo.Modules.Sentry;

public static class PlayerCameraRuntime
{
    private static readonly Dictionary<byte,PlayerCameraLedger> ledgers=new();
    public static void ReduceCooldown(byte player, float seconds)
    {
        if (ledgers.TryGetValue(player, out var ledger)) ledger.ReduceCooldown(Time.time, seconds);
    }
    private static int round;
    private static float nextSweep;
    public static SentryOptions Options=>OptionGroupSingleton<SentryOptions>.Instance;
    public const float MountRange=2.25f;
    public static PlayerCameraLedger For(byte owner)
    {
        if(!ledgers.TryGetValue(owner,out var ledger))ledgers[owner]=ledger=new();
        return ledger;
    }
    public static bool ValidOwner(PlayerControl? p)=>MarmoSession.InRound&&MarmoSession.Alive(p)&&p!.Data.Role is SentryRole;
    public static float Remaining(PlayerControl p)=>Mathf.Max(0,For(p.PlayerId).ReadyAt-Time.time);
    public static bool CanMount(PlayerControl p,PlayerControl? target)=>ValidOwner(p)&&!MeetingHud.Instance&&
        p.moveable&&!p.inVent&&MarmoSession.Alive(target)&&target!=p&&!target!.inVent&&
        For(p.PlayerId).Used<(int)Options.PlayerCamerasPerRound&&!For(p.PlayerId).Contains(target.PlayerId)&&Remaining(p)<=0&&
        Vector2.Distance(p.GetTruePosition(),target.GetTruePosition())<=MountRange&&
        FurasRuntime.ClearPath(p.GetTruePosition(),target.GetTruePosition());

    [MethodRpc(4800,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcRequest(PlayerControl owner,byte target,int epoch)
    {
        if(!MarmoSession.IsHost||epoch!=round||!CanMount(owner,MarmoSession.Player(target)))return;
        RpcMounted(PlayerControl.LocalPlayer,owner.PlayerId,target,round);
    }
    [MethodRpc(4801,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcMounted(PlayerControl host,byte owner,byte target,int epoch)
    {
        var p=MarmoSession.Player(owner);
        if(!host||!host.IsHost()||epoch!=round||MeetingHud.Instance||owner==target||!ValidOwner(p)||!MarmoSession.Alive(MarmoSession.Player(target)))return;
        if (For(owner).Mount(target,Time.time,(int)Options.PlayerCamerasPerRound,Options.PlayerCameraCooldown))
            EchoRuntime.Record(p,MarmoSession.Player(target));
    }
    public static void Mount(PlayerControl owner,PlayerControl target)=>RpcRequest(owner,target.PlayerId,round);
    public static void Remove(byte owner)
    {
        ledgers.Remove(owner);
        if(PlayerControl.LocalPlayer&&PlayerControl.LocalPlayer.PlayerId==owner)PlayerCameraViewer.Close();
    }
    public static void Clear(){ledgers.Clear();round=0;nextSweep=0;PlayerCameraViewer.Close();}
    public static void Tick()
    {
        if(Time.time<nextSweep)return;
        nextSweep=Time.time+.2f;
        foreach(var pair in ledgers.ToArray())
        {
            var owner=MarmoSession.Player(pair.Key);
            if(!owner||!owner!.Data||owner.Data.Disconnected||owner.Data.Role is not SentryRole){Remove(pair.Key);continue;}
            if(!MarmoSession.Alive(owner))
            {
                pair.Value.DropCameras();
                if(owner.AmOwner)PlayerCameraViewer.Close();
                continue;
            }
            for(int i=pair.Value.Cameras.Count-1;i>=0;i--)
                if(!MarmoSession.Alive(MarmoSession.Player(pair.Value.Cameras[i].Target)))
                    pair.Value.Remove(pair.Value.Cameras[i].Target);
        }
    }
    [RegisterEvent] public static void Meeting(StartMeetingEvent e)
    {
        round++;
        foreach(var ledger in ledgers.Values)ledger.Reset(Time.time,Options.PlayerCameraCooldown);
        PlayerCameraViewer.Close();
    }
    [RegisterEvent(1000001)] public static void Round(RoundStartEvent e)
    {
        if(e.TriggeredByIntro){Clear();return;}
        foreach(var ledger in ledgers.Values)ledger.Reset(Time.time,Options.PlayerCameraCooldown);
    }
    [RegisterEvent] public static void End(GameEndEvent e)=>Clear();
}
