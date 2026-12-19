using Hazel;
using MiraAPI.GameOptions;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Patches;

namespace TouMarmo.Modules;

public static class DirtekChat
{
    private const string Title = "<color=#65E6B3>Dirtek</color> (Private)";

    private static bool Linked(PlayerControl sender, PlayerControl? target) =>
        sender && sender.Data && sender.Data.Role is SoulguardRole { BondBreaking: false } guard &&
        MarmoSession.Alive(sender) && MarmoSession.Alive(target) && sender != target &&
        guard.Player == sender && guard.ProtectedPlayerId != byte.MaxValue &&
        guard.ProtectedPlayerId == target!.PlayerId;

    public static bool ShowMarker(PlayerControl player) =>
        !LobbyBehaviour.Instance && Linked(PlayerControl.LocalPlayer, player) &&
        (MeetingHud.Instance || !HudManagerPatches.CommsSaboActive());

    private static bool Enabled => MeetingHud.Instance && OptionGroupSingleton<SoulguardOptions>.Instance.PrivateChat.Value;
    private static bool Valid(string? text) => !string.IsNullOrWhiteSpace(text) && text.Length <= 300;

    private static PlayerControl? Recipient(PlayerControl sender)
    {
        if (!Enabled || !MarmoSession.Alive(sender) ||
            sender.Data.Role is not SoulguardRole { ProtectedPlayerId: not byte.MaxValue } guard) return null;
        var target = MarmoSession.Player(guard.ProtectedPlayerId);
        return Linked(sender, target) ? target : null;
    }

    public static bool LocalCanChat() => Recipient(PlayerControl.LocalPlayer) != null;

    public static void Send(PlayerControl sender, string text)
    {
        if (sender != PlayerControl.LocalPlayer || !Valid(text) || Recipient(sender) is not { } target ||
            target.OwnerId < 0 || target.OwnerId == sender.OwnerId) return;
        Rpc<DirtekMessageRpc>.Instance.SendTo(sender, target.OwnerId, text);
        MiscUtils.AddTeamChat(sender.Data, Title, text, onLeft: false, blackoutText: true, bubbleType: BubbleType.Other);
    }

    public static void Receive(PlayerControl sender, string? text)
    {
        // The target has no private channel selector. Put the incoming bubble
        // in that client's meeting history without sending a public chat RPC.
        if (!Enabled || !Valid(text) || !Linked(sender, PlayerControl.LocalPlayer)) return;
        MiscUtils.AddTeamChat(sender.Data, Title, text!, showHeadsup: true, onLeft: true,
            blackoutText: false, bubbleType: BubbleType.None);
    }
}

[RegisterCustomRpc((uint)MarmoRpc.BondChat)]
internal sealed class DirtekMessageRpc(TouMarmoPlugin plugin, uint id)
    : PlayerCustomRpc<TouMarmoPlugin, string>(plugin, id)
{
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.None;
    public override void Write(MessageWriter writer, string? data) => writer.Write(data ?? string.Empty);
    public override string Read(MessageReader reader) => reader.ReadString();
    public override void Handle(PlayerControl innerNetObject, string? data) => DirtekChat.Receive(innerNetObject, data);
}

