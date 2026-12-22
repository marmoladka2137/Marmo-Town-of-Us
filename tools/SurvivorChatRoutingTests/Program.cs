using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using TouMarmo.Modules;
using TownOfUs.Roles.Neutral;

int checks = 0;
void Check(bool valid, string message) { checks++; if (!valid) throw new Exception(message); }
PlayerControl Add(byte id, RoleBehaviour role)
{
    var p = new PlayerControl { PlayerId = id, Data = new() { Role = role, PlayerName = "Player " + id } };
    PlayerControl.AllPlayerControls.Add(p); return p;
}
var host = Add(0, new()); host.Host = true;
var survivor = Add(1, new SurvivorRole());
var impA = Add(2, new() { TeamType = RoleTeamTypes.Impostor });
var impB = Add(3, new() { TeamType = RoleTeamTypes.Impostor });
var vampA = Add(4, new VampireRole()); var vampB = Add(5, new VampireRole());
var unjoined = Add(6, new SurvivorRole()); var crew = Add(7, new());
var allySurvivor = Add(10, new SurvivorRole());
var shark = Add(11, new TouMarmo.Roles.LoanSharkRole());
Check(SurvivorTeamRuntime.Candidate(shark), "Independent Loan Shark can be selected by Survivor");
TeamChatPatches.TeamChatManager.RegisterBuiltInChats();

void Reset()
{
    SurvivorTeamRuntime.Clear(); SurvivorAssessmentRuntime.Clear();
    survivor.Data.Role = new SurvivorRole();
    allySurvivor.Data.Role = new SurvivorRole();
    MeetingHud.Instance = null; PlayerControl.LocalPlayer = host; MarmoSession.GameActive = true;
    OptionGroupSingleton<GeneralOptions>.Instance = new();
    TeamChatPatches.CurrentChatIndex = -1; TeamChatPatches.TeamChatActive = false;
    MiscUtils.Bubbles.Clear(); TeamChatPatches.Transmissions = 0;
}
bool Send(PlayerControl sender, int channel, string message)
{
    PlayerControl.LocalPlayer = sender;
    var chats = TeamChatPatches.TeamChatManager.GetAllAvailableChats();
    TeamChatPatches.CurrentChatIndex = chats.FindIndex(c => c.Priority == channel);
    if (TeamChatPatches.CurrentChatIndex < 0) return false;
    TeamChatPatches.TeamChatActive = true;
    return TeamChatPatches.TeamChatManager.SendMessage(message);
}
void Join(PlayerControl target)
{
    PlayerControl.LocalPlayer = host;
    SurvivorAssessmentRuntime.Check(survivor, target);
    MeetingHud.Instance = new(); SurvivorAssessmentRuntime.Meeting(new());
    SurvivorTeamRuntime.RpcRequest(survivor, target.PlayerId);
    Check(SurvivorTeamRuntime.Joined(survivor), "Production Check/meeting/Join must succeed");
}
void ExpectReaders(params byte[] ids)
{
    Check(MiscUtils.Bubbles.Select(b => b.Reader).Order().SequenceEqual(ids.Order()), "Unexpected receiver set: " + string.Join(",", MiscUtils.Bubbles.Select(b => b.Reader)));
}
foreach (var channel in new[] { 30, 40 })
{
    Reset(); MeetingHud.Instance = new();
    Check(!Send(survivor, channel, "before join"), "No outgoing faction route before Join");
    Check(TeamChatPatches.Transmissions == 0, "No transmission before Join");
    PlayerControl.LocalPlayer = survivor;
    if (channel == 30) TeamChatPatches.DeliverImpTeamChat(impA, "before join");
    else TeamChatPatches.DeliverVampTeamChat(vampA, "before join");
    Check(MiscUtils.Bubbles.Count == 0, "No incoming team message before Join");

    Reset(); var first = channel == 30 ? impA : vampA; var second = channel == 30 ? impB : vampB;
    Join(first);
    Check(!MarmoSession.InRound && MarmoSession.GameActive, "Meeting phase must not disable team chat");
    Check(Send(survivor, channel, "Survivor says hello"), "Native selected-chat send succeeds for remote Survivor");
    Check(TeamChatPatches.Transmissions == 1, "Exactly one outgoing faction RPC");
    ExpectReaders(survivor.PlayerId, first.PlayerId, second.PlayerId);
    Check(MiscUtils.Bubbles.All(b => b.Text == "Survivor says hello" && b.Sender == survivor.Data), "Native receivers retain Survivor sender and message");
    Check(MiscUtils.Bubbles.All(b => b.Channel == (channel == 30 ? BubbleType.Impostor : BubbleType.Vampire)), "Correct native bubble category");
    Check(MiscUtils.Bubbles.Single(b => b.Reader == survivor.PlayerId).OnLeft == false, "Survivor sees own outgoing message");
    Check(MiscUtils.Bubbles.Where(b => b.Reader != survivor.PlayerId).All(b => b.OnLeft), "Other team members see incoming Survivor message");
    foreach (var sender in new[] { first, second })
    {
        MiscUtils.Bubbles.Clear();
        Check(Send(sender, channel, "Team reply"), "Native team member can reply");
        ExpectReaders(survivor.PlayerId, first.PlayerId, second.PlayerId);
        Check(MiscUtils.Bubbles.Any(b => b.Reader == survivor.PlayerId && b.Sender == sender.Data && b.Text == "Team reply"), "Survivor reads reply from each native team member");
    }
    // Apply the host's accepted pledge for a second Survivor, just as each
    // client applies the replicated decision through the real commit handler.
    SurvivorTeamRuntime.RpcJoin(host, allySurvivor.PlayerId, first.PlayerId, channel == 30, (byte)channel);
    MiscUtils.Bubbles.Clear();
    Check(Send(survivor, channel, "Hello allied Survivor"), "Original Survivor can send with another Survivor in team");
    ExpectReaders(survivor.PlayerId, first.PlayerId, second.PlayerId, allySurvivor.PlayerId);
    Check(MiscUtils.Bubbles.Any(b => b.Reader == allySurvivor.PlayerId && b.Text == "Hello allied Survivor"), "Another joined Survivor reads the original Survivor's message");
    MiscUtils.Bubbles.Clear();
    Check(Send(allySurvivor, channel, "Second Survivor reply"), "Second Survivor can use native outgoing team-chat route");
    ExpectReaders(survivor.PlayerId, first.PlayerId, second.PlayerId, allySurvivor.PlayerId);
    Check(MiscUtils.Bubbles.Any(b => b.Reader == survivor.PlayerId && b.Text == "Second Survivor reply"), "Survivors can read each other's replies");
    MiscUtils.Bubbles.Clear(); PlayerControl.LocalPlayer = survivor;
    var wrong = channel == 30 ? 40 : 30;
    Check(!Send(survivor, wrong, "wrong faction"), "No outgoing route to other faction");
    if (wrong == 30) TeamChatPatches.DeliverImpTeamChat(impA, "wrong faction");
    else TeamChatPatches.DeliverVampTeamChat(vampA, "wrong faction");
    Check(MiscUtils.Bubbles.Count == 0, "Survivor does not receive wrong faction");
    foreach (var outsider in new[] { unjoined, crew })
    {
        MiscUtils.Bubbles.Clear();
        if (channel == 30) TeamChatPatches.RpcSendImpTeamChat(outsider, "forged");
        else TeamChatPatches.RpcSendVampTeamChat(outsider, "forged");
        Check(MiscUtils.Bubbles.Count == 0, "Unauthorized sender creates no team bubbles");
    }
    PlayerControl.LocalPlayer = survivor;
    Check(TeamChatPatches.TeamChatManager.GetAllAvailableChats().All(c => c.Priority is not (10 or 20)), "Join grants no Jailor or jailee chat");
    if (channel == 30) OptionGroupSingleton<GeneralOptions>.Instance.ImpostorChat.Value = false;
    else OptionGroupSingleton<GeneralOptions>.Instance.VampireChat = false;
    Check(!Send(survivor, channel, "disabled"), "Native faction chat setting controls availability");
    Check(!Send(first, channel, "disabled"), "Native members respect the same chat setting");
}
Console.WriteLine($"PASS {checks} production chat registry/send/RPC receiver checks with simulated peer delivery (not live multiplayer)");
