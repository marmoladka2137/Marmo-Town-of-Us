global using TouMarmo.Options;
using Hazel;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using Reactor.Networking.Rpc;
using TouMarmo.Modules;
using TownOfUs.Modules.Components;
using TownOfUs.Roles.Other;

var settings = OptionGroupSingleton<AnalystOptions>.Instance;
var host = new PlayerControl(1, 21, new Role(), Team.Crew) { Host = true };
var analyst = new PlayerControl(2, 22, new AnalystRole(), Team.Crew);
var otherAnalyst = new PlayerControl(3, 23, new AnalystRole(), Team.Crew);
var impostor = new PlayerControl(4, 24, new Role(), Team.Impostor);
var neutral = new PlayerControl(5, 25, new Role(), Team.Neutral);
var dead = new PlayerControl(6, 26, new Role(), Team.Crew) { Alive = false };
var spectator = new PlayerControl(7, 27, new SpectatorRole(), Team.Crew);
PlayerControl.AllPlayerControls.AddRange([host, analyst, otherAnalyst, impostor, neutral, dead, spectator]);
var packets = Rpc<AnalystReportRpc>.Instance.Packets;
var rpc = new AnalystReportRpc(new TouMarmoPlugin(), 4985);
var checks = 0;
void Check(bool ok, string description)
{
    checks++;
    if (!ok) throw new Exception(description);
}
void RunRound(PlayerControl local, int round, bool intro = false)
{
    PlayerControl.LocalPlayer = local;
    HudManagerHelper.Instance.CurrentRound = round;
    packets.Clear();
    AnalystRuntime.Round(new RoundStartEvent(intro));
}
AnalystReport PacketFor(PlayerControl recipient)
{
    var packet = packets.Single(p => p.Client == recipient.OwnerId);
    Check(packet.Sender == host, "Network report originates from the host");
    var report = (AnalystReport)packet.Payload;
    var writer = new MessageWriter();
    rpc.Write(writer, report);
    var decoded = rpc.Read(new MessageReader(writer.Values));
    Check(decoded == report, "Report survives the production RPC wire format");
    return decoded;
}

Check(settings.GroupName == "Analyst" && settings.OptionableType == typeof(AnalystRole), "Role options bind to Analyst");
Check(!settings.ReportAtGameStart.Value && settings.MeetingsBetweenReports.Value == 1 && settings.ShowNeutralCount.Value, "Defaults preserve existing behavior");
RunRound(host, 1, true);
Check(packets.Count == 0, "Opening report disabled by default");
RunRound(host, 2);
Check(packets.Count == 2, "Both non-host Analysts receive individual packets");
var first = PacketFor(analyst);
Check(first == new AnalystReport(2, 3, 1, 1), "Living factions counted without dead players or spectators");
Check(PacketFor(otherAnalyst).Owner == otherAnalyst.PlayerId, "Second Analyst receives their own report");
RunRound(analyst, 2);
Check(packets.Count == 0, "Client never generates reports");
PlayerControl.LocalPlayer = otherAnalyst;
rpc.Handle(host, first);
AnalystRuntime.Tick();
Check(Helpers.Notices.Count == 0, "Another Analyst cannot display someone else's report");
PlayerControl.LocalPlayer = analyst;
rpc.Handle(impostor, first);
AnalystRuntime.Tick();
Check(Helpers.Notices.Count == 0, "Client cannot send a report as host");
rpc.Handle(host, first);
MeetingHud.Instance = new ScenePresence();
AnalystRuntime.Tick();
Check(Helpers.Notices.Count == 0, "No report shown during a meeting");
MeetingHud.Instance = null;
AnalystRuntime.Tick();
AnalystRuntime.Tick();
Check(Helpers.Notices.Count == 1 && Helpers.Notices[0].Contains("Neutrals 1"), "Remote report displays once with Neutral count");

settings.MeetingsBetweenReports.Value = 2;
settings.ShowNeutralCount.Value = false;
RunRound(host, 2);
Check(packets.Count == 0, "Every two meetings skips the first");
RunRound(host, 3);
Check(packets.Count == 2, "Every two meetings sends after the second");
var hidden = PacketFor(analyst);
Check(hidden.Neutral == -1, "Host does not send the hidden Neutral count");
PlayerControl.LocalPlayer = analyst;
rpc.Handle(host, hidden);
AnalystRuntime.Tick();
Check(Helpers.Notices.Count == 2 && !Helpers.Notices[^1].Contains("Neutrals"), "Client obeys host's hidden-count setting");
RunRound(host, 4);
Check(packets.Count == 0, "Report skips the third meeting");
RunRound(host, 5);
Check(packets.Count == 2, "Report resumes after the fourth meeting");
settings.ReportAtGameStart.Value = true;
RunRound(host, 1, true);
var opening = PacketFor(analyst);
PlayerControl.LocalPlayer = analyst;
rpc.Handle(host, opening);
IntroCutscene.Instance = new ScenePresence();
AnalystRuntime.Tick();
Check(Helpers.Notices.Count == 2, "Opening report waits until the intro ends");
IntroCutscene.Instance = null;
AnalystRuntime.Tick();
Check(Helpers.Notices.Count == 3, "Remote Analyst sees the opening report");
rpc.Handle(host, first);
analyst.Alive = false;
AnalystRuntime.Tick();
Check(Helpers.Notices.Count == 3, "Pending report is discarded when Analyst dies");
RunRound(host, 3);
Check(packets.Count == 1 && packets[0].Client == otherAnalyst.OwnerId, "Dead Analyst gets no packets");
Console.WriteLine($"PASS {checks} Analyst option, host-to-client RPC, and report checks.");
