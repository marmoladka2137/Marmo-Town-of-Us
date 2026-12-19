using TouMarmo.Modules;

public static class LobbyBehaviour { public static bool Instance; }
public class JailorRole : RoleBehaviour { }
public static class JailStatus { public static bool IsJailed(this PlayerControl p) => false; }
public class Toggle { public bool Value = true; }
public class GeneralOptions { public bool TheDeadKnow, FFAImpostorMode, VampireChat = true; public Toggle ImpostorChat = new(); }
public static class GameHistory { public static bool IsFullyDead(PlayerControl p) => p.Data.Dead; }
public static class MiraLocaleManager { public static string Get(string key) => "From <player>"; }
public class Tint { public string ToHtmlStringRGBA() => "FFFFFF"; }
public static class TownOfUsColors { public static Tint Jailor = new(), ImpSoft = new(), Vampire = new(); }
public enum BubbleType { None, Impostor, Vampire }
public static class MiscUtils
{
    public static string GetParsedRoleAlignment(TownOfUs.Roles.RoleAlignment alignment, bool color = false) => TownOfUs.Utilities.MiscUtils.GetParsedRoleAlignment(alignment, color);
    public sealed record Bubble(byte Reader, Info Sender, string Title, string Text, BubbleType Channel, bool OnLeft);
    public static readonly List<Bubble> Bubbles = new();
    public static void RunAnticheatWarning(PlayerControl p) { }
    public static void AddTeamChat(Info sender, string title, string message, bool showHeadsup = false,
        bool onLeft = true, bool blackoutText = true, BubbleType bubbleType = BubbleType.None) =>
        Bubbles.Add(new(PlayerControl.LocalPlayer.PlayerId, sender, title, message, bubbleType, onLeft));
}
public static partial class TeamChatPatches
{
    public static int CurrentChatIndex = -1;
    public static bool TeamChatActive;
    public sealed record ExtensionTeamChatHandler
    {
        public int Priority; public bool IsForced; public Func<bool>? IsChatAvailable;
        public Action<PlayerControl, string>? SendMessage; public Func<string>? GetDisplayText;
        public Tint? DisplayTextColor; public object? BackgroundColor;
    }
    public sealed record AvailableTeamChat
    {
        public int Priority; public bool IsForced; public Action<PlayerControl, string> SendAction = null!;
        public string DisplayName = ""; public Tint DisplayColor = new(); public object? BackgroundColor;
    }
    public static class ExtensionTeamChatRegistry
    {
        public static readonly List<ExtensionTeamChatHandler> Handlers = new();
        public static void RegisterHandler(ExtensionTeamChatHandler handler) => Handlers.Add(handler);
        public static List<ExtensionTeamChatHandler> GetAllAvailableHandlers() => Handlers.Where(h => h.IsChatAvailable?.Invoke() == true).OrderBy(h => h.Priority).ToList();
    }
    public static partial class TeamChatManager
    {
        private static bool _builtInChatsRegistered;
        private static readonly HashSet<int> UnreadChatPriorities = new();
        public static void MarkChatAsRead(int id) => UnreadChatPriorities.Remove(id);
        public static void MarkChatAsUnread(int id) => UnreadChatPriorities.Add(id);
    }
    public static int Transmissions;
    public static void RpcSendJailorChat(PlayerControl p, string text) => throw new Exception("Unexpected Jailor route");
    public static void RpcSendJaileeChat(PlayerControl p, string text) => throw new Exception("Unexpected prisoner route");
    // Transport double: run the unchanged production RPC receiver on each peer.
    public static void RpcSendImpTeamChat(PlayerControl sender, string text) => Broadcast(sender, text, DeliverImpTeamChat);
    public static void RpcSendVampTeamChat(PlayerControl sender, string text) => Broadcast(sender, text, DeliverVampTeamChat);
    private static void Broadcast(PlayerControl sender, string text, Action<PlayerControl, string> deliver)
    {
        Transmissions++;
        var local = PlayerControl.LocalPlayer; var active = TeamChatActive; var index = CurrentChatIndex;
        try
        {
            foreach (var reader in PlayerControl.AllPlayerControls)
            {
                PlayerControl.LocalPlayer = reader;
                TeamChatActive = reader == sender && active; CurrentChatIndex = reader == sender ? index : -1;
                deliver(sender, text);
            }
        }
        finally { PlayerControl.LocalPlayer = local; TeamChatActive = active; CurrentChatIndex = index; }
    }
}
