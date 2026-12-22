using System.Text.RegularExpressions;
using TownOfUs.Modules.DraftMode;

namespace TouMarmo.Modules.TrollLobby;

public static class TrollCommands
{
    public static readonly string[] Commands = { "/setrole", "/setmodifier", "/clearrole", "/clearmodifier", "/clearall", "/blockfaction", "/blockrole", "/blockmodifier", "/unblockfaction", "/unblockrole", "/unblockmodifier", "/clearblocks", "/blocklist", "/trolloff" };
    public static List<string> Tokens(string text) => TrollPolicy.Tokens(text);
    public static bool Handle(ChatController chat, string text)
    {
        var args = Tokens(text);
        if (args.Count == 0 || !Commands.Contains(args[0], StringComparer.OrdinalIgnoreCase)) return false;
        string result;
        if (!TrollRuntime.Host) result = "Only the host of a TROLL LOBBY can use these commands.";
        else if (!LobbyBehaviour.Instance || MarmoSession.GameActive || DraftManager.IsDraftActive || DraftApplier.PendingDraftStates.Count > 0 ||
            GameStartManager.Instance && GameStartManager.Instance.startState == GameStartManager.StartingStates.Countdown)
            result = "Use Troll Lobby commands before the draft or game countdown.";
        else
        {
            var command=args[0].ToLowerInvariant();
            if(command=="/trolloff")
            {
                if(args.Count!=1) result="Use /trolloff without arguments.";
                else
                {
                    TrollRuntime.Disable();
                    result="Troll Lobby is disabled for this room. All reservations and blocks were cleared.";
                }
            }
            else
            {
                result=Execute(args);
                TrollAnnouncements.Publish(true,command);
            }
            if(TrollRuntime.Host) result+="\nUse /trolloff to disable Troll Lobby for this room.";
        }
        TrollRuntime.Notice(result);
        chat.freeChatField.Clear(); chat.quickChatMenu.Clear(); chat.quickChatField.Clear(); chat.UpdateChatMode();
        return true;
    }
    private static string Execute(List<string> args)
    {
        var cmd = args[0].ToLowerInvariant();
        if (cmd == "/blocklist") return TrollRuntime.Policy.Blocks.Count == 0 ? "No blocks." : string.Join("\n", TrollRuntime.Policy.Blocks.Select(x =>
            x.Key + ": " + string.Join(", ", x.Value.Select(DescribeBlock))));
        if (cmd == "/clearall") { TrollRuntime.Policy.EndGame(); return "All manual assignments cleared. Blocks are unchanged."; }
        if (args.Count < 2 || string.IsNullOrWhiteSpace(args[1])) return "Missing player or nickname fragment. Use quotes for names containing spaces. Press Tab to complete names.";
        if (cmd == "/clearblocks") { TrollRuntime.Policy.Blocks.Remove(string.Join(" ", args.Skip(1))); return "Nickname blocks cleared."; }
        if (cmd is "/clearrole" or "/clearmodifier")
        {
            var matches = TrollRuntime.Players.Where(p => p.Data.PlayerName.Equals(string.Join(" ", args.Skip(1)), StringComparison.OrdinalIgnoreCase)).ToArray();
            if (matches.Length != 1) return "Player name must match exactly one connected player.";
            if (cmd == "/clearrole") TrollRuntime.Policy.Roles.Remove(matches[0].OwnerId); else TrollRuntime.Policy.Modifiers.Remove(matches[0].OwnerId);
            return "Manual assignment cleared.";
        }
        // Resolve the longest connected name, so unquoted multi-word player
        // and role names work too. Quoting also resolves ambiguous prefixes.
        PlayerControl? target = null; int boundary = 2;
        if (cmd.StartsWith("/set"))
        {
            var candidates = Enumerable.Range(2, Math.Max(0, args.Count - 2)).SelectMany(i => TrollRuntime.Players
                .Where(p => p.Data.PlayerName.Equals(string.Join(" ", args.Skip(1).Take(i - 1)), StringComparison.OrdinalIgnoreCase))
                .Select(p => (player: p, index: i))).OrderByDescending(x => x.index).ToArray();
            if (candidates.Length == 0 || candidates.Count(x => x.index == candidates[0].index) != 1) return "Player not found or ambiguous. Use their exact name.";
            target = candidates[0].player; boundary = candidates[0].index;
        }
        if (args.Count <= boundary) return "Missing role, modifier or faction name.";
        var name = string.Join(" ", args.Skip(boundary));
        string kind; string value;
        if (cmd.EndsWith("faction"))
        {
            kind = "faction";
            value = new[] { "Crewmate", "Impostor", "Neutral" }.FirstOrDefault(n => TrollPolicy.Key(n) == TrollPolicy.Key(name)) ?? "";
            if (value.Length == 0) return "Faction must be Crewmate, Impostor or Neutral.";
        }
        else if (cmd.EndsWith("role"))
        {
            kind = "role";
            var found = TrollRuntime.Roles.Where(r => TrollPolicy.Key(TrollRuntime.RoleName(r)) == TrollPolicy.Key(name) ||
                TrollPolicy.Key(r.GetType().Name.Replace("Role", "")) == TrollPolicy.Key(name)).ToArray();
            if (found.Length != 1) return "Role not found or ambiguous. Use its full name.";
            var id = (ushort)found[0].Role; value = id.ToString();
            if (target)
            {
                var reserved = TrollRuntime.Policy.Roles.Count(x => x.Key != target!.OwnerId && x.Value == id && TrollRuntime.Players.Any(p => p.OwnerId == x.Key));
                if (reserved >= TrollRuntime.Capacity(id)) return "All configured copies of this role are already reserved.";
                TrollRuntime.Policy.Roles[target!.OwnerId] = id;
                return "Role reserved for the next game.";
            }
        }
        else
        {
            kind = "modifier";
            var found = TrollRuntime.Modifiers.Where(m => TrollPolicy.Key(TrollRuntime.ModName(m)) == TrollPolicy.Key(name) ||
                TrollPolicy.Key(m.GetType().Name.Replace("Modifier", "")) == TrollPolicy.Key(name)).ToArray();
            if (found.Length != 1) return "Modifier not found or ambiguous. Only assignable game modifiers are supported.";
            value = found[0].TypeId.ToString();
            if (target)
            {
                var reserved = TrollRuntime.Policy.Modifiers.Count(x => x.Key != target!.OwnerId && x.Value == found[0].TypeId && TrollRuntime.Players.Any(p => p.OwnerId == x.Key));
                if (reserved >= Math.Max(1, found[0].GetAmountPerGame())) return "All configured copies of this modifier are already reserved.";
                TrollRuntime.Policy.Modifiers[target!.OwnerId] = found[0].TypeId;
                return "Modifier reserved for the next game.";
            }
        }
        TrollRuntime.Policy.Block(args[1], kind, value, !cmd.StartsWith("/unblock"));
        return "Nickname rule updated. Manual assignments take priority.";
    }
    private static string DescribeBlock(string token)
    {
        var pair = token.Split(':', 2);
        if (pair[0] == "role") return "Role " + TrollRuntime.Roles.Where(r => ((ushort)r.Role).ToString() == pair[1]).Select(TrollRuntime.RoleName).FirstOrDefault(pair[1]);
        if (pair[0] == "modifier") return "Modifier " + TrollRuntime.Modifiers.Where(m => m.TypeId.ToString() == pair[1]).Select(TrollRuntime.ModName).FirstOrDefault(pair[1]);
        return "Faction " + pair[1];
    }
    public static string? Complete(string text)
    {
        if (!TrollRuntime.Host) return null;
        var parts = Tokens(text);
        if (parts.Count == 0) return null;
        if (parts.Count == 1 && !text.EndsWith(' '))
        { var command = Commands.FirstOrDefault(c => c.StartsWith(parts[0], StringComparison.OrdinalIgnoreCase)); return command == null ? null : command + " "; }
        if (!Commands.Contains(parts[0], StringComparer.OrdinalIgnoreCase)) return null;
        // Player names are quoted by completion. Further Tab completes the
        // whole multi-word role/modifier suffix rather than just its last word.
        var cmd = parts[0].ToLowerInvariant();
        if(cmd=="/trolloff")return null;
        if (parts.Count < 2 || parts.Count == 2 && !text.EndsWith(' ') && !text.EndsWith('"'))
        {
            var prefix = parts.Count > 1 ? parts[1] : "";
            if (cmd.Contains("block"))
            {
                var nicknameMatch = TrollRuntime.Policy.Blocks.Keys.Concat(TrollRuntime.Players.Select(p => p.Data.PlayerName))
                    .FirstOrDefault(n => n.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
                return nicknameMatch == null ? null : cmd + " \"" + nicknameMatch + "\" ";
            }
            var p = TrollRuntime.Players.FirstOrDefault(p => p.Data.PlayerName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
            return p != null && p ? cmd + " \"" + p.Data.PlayerName + "\" " : null;
        }
        var fragment = string.Join(" ", parts.Skip(2));
        IEnumerable<string> names = cmd.EndsWith("faction") ? new[] { "Crewmate", "Impostor", "Neutral" } :
            cmd.EndsWith("modifier") ? TrollRuntime.Modifiers.Select(TrollRuntime.ModName) : TrollRuntime.Roles.Select(TrollRuntime.RoleName);
        var match = names.OrderBy(n => n).FirstOrDefault(n => TrollPolicy.Key(n).StartsWith(TrollPolicy.Key(fragment), StringComparison.Ordinal));
        return match == null ? null : cmd + " \"" + parts[1] + "\" " + match;
    }
}

