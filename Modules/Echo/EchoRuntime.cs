using Hazel;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.Modifiers;
using MiraAPI.Roles;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Events.TouEvents;
using TownOfUs.Patches.Options;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Impostor;
using TownOfUs.Roles.Neutral;
using TownOfUs.Utilities.Appearances;

namespace TouMarmo.Modules;

[RegisterCustomRpc(4953)]
internal sealed class EchoAction(TouMarmoPlugin plugin,uint id) : PlayerCustomRpc<TouMarmoPlugin,byte>(plugin,id)
{
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.None;
    public override void Write(MessageWriter w,byte target) => w.Write(target);
    public override byte Read(MessageReader r) => r.ReadByte();
    public override void Handle(PlayerControl actor,byte target)
    {
        if (MarmoSession.IsHost && MarmoSession.InRound && !MeetingHud.Instance && MarmoSession.Alive(actor) &&
            actor.Data.Role is SonarRole or ForensicRole or SeerRole or MorphlingRole or AmbusherRole or
                InquisitorRole or JesterRole or DoomsayerRole)
            EchoRuntime.Record(actor,MarmoSession.Player(target));
    }
}

public static class EchoRuntime
{
    private static readonly Dictionary<byte,EchoHistory> History = [];
    private static EchoInbox inbox = new();
    private static int meeting;
    internal static void Clear()
    {
        History.Clear();
        inbox = new();
        meeting = 0;
    }
    [RegisterEvent] public static void Round(RoundStartEvent e) { if (e.TriggeredByIntro) Clear(); }
    [RegisterEvent] public static void End(GameEndEvent e) => Clear();

    private static EchoHistory For(byte id)
    {
        if (!History.TryGetValue(id,out var book)) History[id] = book = new();
        return book;
    }

    // Only the host keeps the history. Snapshot the role now, before conversions or swaps.
    internal static void Record(PlayerControl? actor,PlayerControl? target)
    {
        if (!MarmoSession.IsHost || !actor || !actor!.Data || !actor.Data.Role ||
            !MarmoSession.Alive(target) || actor == target) return;
        EnigmaRuntime.Witness(actor);
        if (!target!.HasModifier<EchoModifier>()) return;
        var name = actor.Data.Role.GetRoleName().WithoutRichText().Replace("<","").Replace(">","").Replace("\n"," ").Replace("\r"," ");
        For(target!.PlayerId).Record(actor.PlayerId,target.PlayerId,name);
    }

    // Some successful abilities only modify local state. Send the target to the host, never to the room.
    internal static void LocalAction(PlayerControl? target)
    {
        var actor = PlayerControl.LocalPlayer;
        if (!MarmoSession.InRound || MeetingHud.Instance || !MarmoSession.Alive(actor) ||
            !MarmoSession.Alive(target) || actor == target) return;
        // These are completed local interactions. Forward them for Witness
        // even when the target does not have Echo, but only if an Enigma is nearby.
        if (!target!.HasModifier<EchoModifier>() && !EnigmaRuntime.HasNearbyOwner(actor)) return;
        if (MarmoSession.IsHost) Record(actor,target);
        else Rpc<EchoAction>.Instance.SendTo(actor,AmongUsClient.Instance.HostId,target!.PlayerId);
    }

    [RegisterEvent]
    public static void ActionCompleted(TouAbilityEvent e)
    {
        if (!MarmoSession.IsHost || !EchoHistory.Accepted(e.AbilityType,e.Result)) return;
        if (e.Target is PlayerControl first) Record(e.Player,first);
        if (e.Target2 is PlayerControl second) Record(e.Player,second);
    }

    internal static void Died(PlayerControl player)
    {
        if (MarmoSession.IsHost && player && !LobbyBehaviour.Instance) For(player.PlayerId).Death(meeting);
    }
    [RegisterEvent]
    public static void Death(PlayerDeathEvent e)
    {
        if (e.Player && e.Player.HasModifier<EchoModifier>()) Died(e.Player);
    }
    [RegisterEvent]
    public static void Revived(PlayerReviveEvent e)
    {
        if (MarmoSession.IsHost && e.Player && History.TryGetValue(e.Player.PlayerId,out var book)) book.Revive();
    }
    [RegisterEvent]
    public static void Ejected(EjectionEvent e)
    {
        var p=e.ExileController.initData.networkedPlayer?.Object;
        if (p && p!.HasModifier<EchoModifier>()) Died(p!);
    }

    [RegisterEvent(-1000000)]
    public static void Start(StartMeetingEvent e)
    {
        meeting++;
        if (!MarmoSession.IsHost) return;
        foreach (var (id,book) in History)
        {
            var owner = MarmoSession.Player(id);
            if (!owner || !owner!.Data || !owner.HasDied()) continue;
            if (book.Publish(meeting) is {} text) RpcAnnouncement(PlayerControl.LocalPlayer,id,meeting,text);
        }
    }

    [MethodRpc(4954,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcAnnouncement(PlayerControl host,byte id,int number,string text)
    {
        if (!host || !host.IsHost()) return;
        inbox.Receive(id,number,text);
        Tick();
    }

    internal static void Tick()
    {
        if (inbox.Pending && MeetingHud.Instance &&
            MeetingHud.Instance.state is (MeetingHud.MeetingStates.Discussion or MeetingHud.MeetingStates.NotVoted or MeetingHud.MeetingStates.Voted) &&
            HudManager.Instance && HudManager.Instance.Chat &&
            HudManager.Instance.Chat.scroller && HudManager.Instance.Chat.scroller.Inner)
            inbox.Flush(meeting,Show);
    }
    private static bool Show(byte id,string text)
    {
        var owner = MarmoSession.Player(id);
        if (!owner || !owner!.Data) return false;
        TeamChatPatches.CheckChatScrollers();
        var nick = owner.GetDefaultAppearance().PlayerName.WithoutRichText();
        MiscUtils.AddFakeChat(owner.Data, $"<color=#57E8D2><b>Echo has died!</b></color>  {nick}",text,false,true);
        return true;
    }
}
