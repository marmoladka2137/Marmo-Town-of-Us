using Hazel;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Roles.Other;
using UnityEngine;
namespace TouMarmo.Modules;

internal readonly record struct AnalystReport(byte Owner, int Crew, int Impostors, int Neutral);

[RegisterCustomRpc(4985)]
internal sealed class AnalystReportRpc(TouMarmoPlugin plugin, uint id) : PlayerCustomRpc<TouMarmoPlugin, AnalystReport>(plugin, id)
{
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.None;
    public override void Write(MessageWriter w, AnalystReport report)
    {
        w.Write(report.Owner); w.Write(report.Crew); w.Write(report.Impostors); w.Write(report.Neutral);
    }
    public override AnalystReport Read(MessageReader r) => new(r.ReadByte(), r.ReadInt32(), r.ReadInt32(), r.ReadInt32());
    public override void Handle(PlayerControl host, AnalystReport report)
    {
        if (host && host.IsHost()) AnalystRuntime.Receive(report);
    }
}

public static class AnalystRuntime
{
    private static AnalystReport? pending;
    [RegisterEvent(-100000)]
    public static void Round(RoundStartEvent e)
    {
        if (e.TriggeredByIntro || !MarmoSession.IsHost) return;
        int crew = 0, impostors = 0, neutral = 0;
        var analysts = new List<PlayerControl>();
        foreach (var p in PlayerControl.AllPlayerControls)
        {
            if (!MarmoSession.Alive(p) || !p.Data.Role || p.Data.Role is SpectatorRole) continue;
            if (p.IsImpostorAligned() || SurvivorTeamRuntime.JoinedImpostors(p)) impostors++;
            else if (p.IsNeutral()) neutral++;
            else if (p.IsCrewmate()) crew++;
            if (p.Data.Role is AnalystRole) analysts.Add(p);
        }
        foreach (var owner in analysts)
        {
            var report = new AnalystReport(owner.PlayerId, crew, impostors, neutral);
            if (owner.AmOwner) Receive(report);
            else if (owner.OwnerId >= 0)
                Rpc<AnalystReportRpc>.Instance.SendTo(PlayerControl.LocalPlayer, owner.OwnerId, report);
        }
    }

    internal static void Receive(AnalystReport report)
    {
        var player = PlayerControl.LocalPlayer;
        if (MarmoSession.GameActive && MarmoSession.Alive(player) && player.PlayerId == report.Owner && player.Data.Role is AnalystRole)
            pending = report;
    }

    internal static void Tick()
    {
        if (pending is not { } report) return;
        var p = PlayerControl.LocalPlayer;
        if (!MarmoSession.GameActive || !MarmoSession.Alive(p) || p.Data.Role is not AnalystRole || p.PlayerId != report.Owner)
        {
            Clear();
            return;
        }
        if (MeetingHud.Instance || ExileController.Instance || !HudManager.Instance) return;
        Clear();
        Helpers.CreateAndShowNotification($"Alive: <color=#8CE9FF>Crewmates {report.Crew}</color>  <color=#FF6666>Impostors {report.Impostors}</color>  Neutrals {report.Neutral}",
            Color.white, new Vector3(0, 1, -20), spr: AnalystHeavyHandAssets.Analyst.LoadAsset());
    }

    internal static void Clear() => pending = null;
    [RegisterEvent] public static void End(GameEndEvent e) => Clear();
}

