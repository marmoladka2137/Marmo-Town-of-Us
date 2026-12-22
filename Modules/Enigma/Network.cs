using System.Text.Json;
using Hazel;
using MiraAPI.Voting;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using UnityEngine;

namespace TouMarmo.Modules.Enigma;

internal readonly record struct Command(int Meeting, byte Action, byte Argument);

[RegisterCustomRpc(4950)]
internal sealed class EnigmaRequest(TouMarmoPlugin plugin,uint id) : PlayerCustomRpc<TouMarmoPlugin,Command>(plugin,id)
{
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.None;
    public override void Write(MessageWriter w,Command data) { w.Write(data.Meeting); w.Write(data.Action); w.Write(data.Argument); }
    public override Command Read(MessageReader r) => new(r.ReadInt32(), r.ReadByte(), r.ReadByte());
    public override void Handle(PlayerControl p,Command data) => EnigmaRuntime.Accept(p,data);
}

[RegisterCustomRpc(4951)]
internal sealed class EnigmaPrivate(TouMarmoPlugin plugin,uint id) : PlayerCustomRpc<TouMarmoPlugin,string>(plugin,id)
{
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.None;
    public override void Write(MessageWriter w,string? data) => w.Write(data ?? "");
    public override string Read(MessageReader r) => r.ReadString();
    public override void Handle(PlayerControl host,string? data)
    {
        if (!host || !host.IsHost() || string.IsNullOrEmpty(data)) return;
        try { if (JsonSerializer.Deserialize<Snapshot>(data) is {} view) EnigmaRuntime.Receive(view); }
        catch(JsonException ex) { Warning($"Invalid Enigma snapshot: {ex.Message}"); }
    }
}

public static partial class EnigmaRuntime
{
    internal static void Send(byte action,byte argument=0)
    {
        if (!Local || !AmongUsClient.Instance) return;
        var cmd = new Command(View!.Meeting,action,argument);
        if (MarmoSession.IsHost) Accept(PlayerControl.LocalPlayer,cmd);
        else Rpc<EnigmaRequest>.Instance.SendTo(PlayerControl.LocalPlayer,AmongUsClient.Instance.HostId,cmd);
    }
    private static void ReportComparison(PlayerControl actor) =>
        Rpc<EnigmaRequest>.Instance.SendTo(actor,AmongUsClient.Instance.HostId,new Command(Meeting,3,0));

    internal static void Accept(PlayerControl p,Command cmd)
    {
        if (!MarmoSession.IsHost) return;
        if (cmd.Action == 3)
        {
            if (MarmoSession.InRound && MarmoSession.Alive(p) && p.Data.Role is TownOfUs.Roles.Crewmate.SeerRole) Witness(p);
            return;
        }
        if (!IsOwner(p) ||
            !Cases.TryGetValue(p.PlayerId,out var c) || cmd.Meeting != c.Meeting || c.Meeting != Meeting) return;
        RefreshTarget(c);
        // Objectives remain available in Practice even without a killer to reveal.
        if (cmd.Action == 0) Inspect(p,c,cmd.Argument);
        else if (Open && cmd.Action == 1)
        {
            var g = (Goal)cmd.Argument;
            // Keep the offer indices stable for the entire meeting. A player can
            // change or clear the selected objective until voting finishes.
            if (g != Goal.None && (!c.Book.Offers.Contains(g) || !Possible(p,c,g))) return;
            if (!c.Book.Select(g)) return;
            c.Systems = 0;
            c.Ballot = 255;
            c.VotingEligible = p.GetVoteData() && p.GetVoteData().Votes.Count == 0;
            Log.LogInfo($"Enigma objective selected: player={p.PlayerId}, meeting={c.Meeting}, objective={g}.");
            c.NeedsSync = true;
        }
        else if (Open && cmd.Action == 2 && c.Target != 255 && c.Clues.Length == 4 && c.Book.Publish())
        {
            c.NeedsSync = true;
            var f = Facts(MarmoSession.Player(c.Target)!);
            RpcPublish(PlayerControl.LocalPlayer,++RevealSerial,Meeting,f[3],f[0],f[1],f[2]);
        }
        Sync(p,c);
    }

    // Keep revisions increasing across intro/Practice case recreation. Clients
    // must not discard a new case merely because its old case had a higher revision.
    private static int RevisionSerial;

    internal static void Sync(PlayerControl p,Case c)
    {
        if (!c.NeedsSync || !IsOwner(p) || Warm == null) return;
        var snapshot = new Snapshot(p.PlayerId,++RevisionSerial,c.Meeting,Warm.ToArray(),
            c.Book.Offers,c.Book.Active,c.Book.Seen.Count,c.Book.Stage,
            c.Book.Published,c.Clues,c.History.ToArray(),Math.Max(0,c.Ready-Time.time));
        if (PlayerControl.LocalPlayer && p.PlayerId == PlayerControl.LocalPlayer.PlayerId) Receive(snapshot);
        else if (p.OwnerId >= 0) Rpc<EnigmaPrivate>.Instance.SendTo(PlayerControl.LocalPlayer,p.OwnerId,JsonSerializer.Serialize(snapshot));
        else return;
        c.NeedsSync = false;
    }

    internal static void Receive(Snapshot s)
    {
        if (!PlayerControl.LocalPlayer || s.Owner != PlayerControl.LocalPlayer.PlayerId ||
            View != null && View.Owner == s.Owner && s.Revision <= View.Revision) return;
        if (View == null || !s.Offers.SequenceEqual(View.Offers)) LastOptions = -1;
        bool progressChanged = View == null || View.Active != s.Active || View.Count != s.Count ||
            View.Stage != s.Stage || View.Published != s.Published || View.Clues.Length != s.Clues.Length;
        View = s;
        Ready = Time.time + s.Wait;
        OfferText = s.Offers.Length == 0 ? "" : string.Join("\n",s.Offers.Select((g,i) =>
            $"<b>{i+1}. {Label(g)}</b> — {Description(g)}" + (g==s.Active ? (Polish?" (kontynuuj)":" (continue)"):"")));
        if (progressChanged) EnigmaPanel.Refresh();
    }

    private static RevealInbox Inbox = new();
    private static int RevealSerial;
    [MethodRpc(4952,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcPublish(PlayerControl host,int serial,int meeting,string player,string group,string faction,string role)
    {
        if (!host || !host.IsHost()) return;
        Inbox.Add(serial,meeting,
            $"The Enigma has uncovered a player's identity!\n<b>Player:</b> {Clean(player)}\n<b>Group:</b> {Clean(group)}\n<b>Faction:</b> {Clean(faction)}\n<b>Role:</b> {Clean(role)}");
        FlushReveals();
    }
}
