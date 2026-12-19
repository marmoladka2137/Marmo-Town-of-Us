using MiraAPI.GameOptions;
using TouMarmo.Modules;
using TownOfUs.Roles.Neutral;
public static partial class TeamChatPatches {
 public static partial class TeamChatManager {public static void RegisterBuiltInChats()
        {
            if (_builtInChatsRegistered)
            {
                return;
            }

            // Jailor chat - Priority 10, Forced
            var jailorHandler = new ExtensionTeamChatHandler
            {
                Priority = 10,
                IsForced = true,
                IsChatAvailable = () => MeetingHud.Instance && PlayerControl.LocalPlayer.Data.Role is JailorRole,
                SendMessage = (sender, msg) => RpcSendJailorChat(sender, msg),
                GetDisplayText = () => MiraLocaleManager.Get("TouJailChatDisplayName"),
                DisplayTextColor = TownOfUsColors.Jailor
            };
            ExtensionTeamChatRegistry.RegisterHandler(jailorHandler);

            // Jailee chat - Priority 20, Forced
            var jaileeHandler = new ExtensionTeamChatHandler
            {
                Priority = 20,
                IsForced = true,
                IsChatAvailable = () => MeetingHud.Instance && PlayerControl.LocalPlayer.IsJailed(),
                SendMessage = (sender, msg) => RpcSendJaileeChat(sender, msg),
                GetDisplayText = () => MiraLocaleManager.Get("TouJailChatDisplayName"),
                DisplayTextColor = TownOfUsColors.Jailor
            };
            ExtensionTeamChatRegistry.RegisterHandler(jaileeHandler);

            // Impostor chat - Priority 30
            var impostorHandler = new ExtensionTeamChatHandler
            {
                Priority = 30,
                IsForced = false,
                IsChatAvailable = () =>
                {
                    var genOpt = OptionGroupSingleton<GeneralOptions>.Instance;
                    return MeetingHud.Instance &&
                           SurvivorChatAccess.IsMember(PlayerControl.LocalPlayer, SurvivorChatAccess.Impostors) &&
                           genOpt is { FFAImpostorMode: false, ImpostorChat.Value: true };
                },
                SendMessage = (sender, msg) => RpcSendImpTeamChat(sender, msg),
                GetDisplayText = () => MiraLocaleManager.Get("TouImpostorChatDisplayName"),
                DisplayTextColor = TownOfUsColors.ImpSoft
            };
            ExtensionTeamChatRegistry.RegisterHandler(impostorHandler);

            // Vampire chat - Priority 40
            var vampireHandler = new ExtensionTeamChatHandler
            {
                Priority = 40,
                IsForced = false,
                IsChatAvailable = () =>
                {
                    var genOpt = OptionGroupSingleton<GeneralOptions>.Instance;
                    return MeetingHud.Instance &&
                           SurvivorChatAccess.IsMember(PlayerControl.LocalPlayer, SurvivorChatAccess.Vampires) &&
                           genOpt.VampireChat;
                },
                SendMessage = (sender, msg) => RpcSendVampTeamChat(sender, msg),
                GetDisplayText = () => MiraLocaleManager.Get("TouVampireChatDisplayName"),
                DisplayTextColor = TownOfUsColors.Vampire
            };
            ExtensionTeamChatRegistry.RegisterHandler(vampireHandler);

            _builtInChatsRegistered = true;
        }
public static List<AvailableTeamChat> GetAllAvailableChats(bool includeForced = true)
        {
            var chats = new List<AvailableTeamChat>();

            // Get all handlers (built-in + extensions)
            var allHandlers = ExtensionTeamChatRegistry.GetAllAvailableHandlers();
            
            foreach (var handler in allHandlers)
            {
                if (handler.SendMessage != null && (includeForced || !handler.IsForced))
                {
                    chats.Add(new AvailableTeamChat
                    {
                        Priority = handler.Priority,
                        SendAction = handler.SendMessage,
                        DisplayName = handler.GetDisplayText?.Invoke() ?? MiraLocaleManager.Get("TouExtensionChatDisplayName"),
                        DisplayColor = handler.DisplayTextColor ?? TownOfUsColors.ImpSoft,
                        BackgroundColor = handler.BackgroundColor,
                        IsForced = handler.IsForced
                    });
                }
            }

            return chats.OrderBy(c => c.Priority).ToList();
        }
public static AvailableTeamChat? GetCurrentChat(bool allowSelectionWhenInactive = false)
        {
            var chats = GetAllAvailableChats();
            if (chats.Count == 0)
            {
                CurrentChatIndex = -1;
                return null;
            }

            // If team chat is not active, only return null if we're not allowing selection
            // (This allows us to select a chat when activating for the first time)
            if (!TeamChatActive && !allowSelectionWhenInactive)
            {
                return null;
            }

            // If we're already on a chat (including forced), respect that choice
            if (CurrentChatIndex >= 0 && CurrentChatIndex < chats.Count)
            {
                var currentChat = chats[CurrentChatIndex];
                // Clear unread for current chat when selected
                MarkChatAsRead(currentChat.Priority);
                return currentChat;
            }

            // If no chat is selected yet but team chat is active (or we're allowing selection), check for forced chat or unread chat
            var forcedChat = chats.FirstOrDefault(c => c.IsForced);
            if (forcedChat != null)
            {
                var forcedIndex = chats.FindIndex(c => c.Priority == forcedChat.Priority && c.DisplayName == forcedChat.DisplayName);
                if (forcedIndex >= 0)
                {
                    CurrentChatIndex = forcedIndex;
                    // Clear unread for forced chat when selected
                    MarkChatAsRead(forcedChat.Priority);
                    return chats[forcedIndex];
                }
            }

            // If no forced chat, check for unread messages
            if (UnreadChatPriorities.Count > 0)
            {
                // Find the highest priority unread chat that's available
                var unreadChat = chats.FirstOrDefault(c => UnreadChatPriorities.Contains(c.Priority));
                if (unreadChat != null)
                {
                    var unreadIndex = chats.FindIndex(c => c.Priority == unreadChat.Priority && c.DisplayName == unreadChat.DisplayName);
                    if (unreadIndex >= 0)
                    {
                        CurrentChatIndex = unreadIndex;
                        // Clear unread when auto-selected
                        MarkChatAsRead(unreadChat.Priority);
                        return chats[unreadIndex];
                    }
                }
            }

            // If no chat is selected or index is invalid, use the first available
            if (CurrentChatIndex < 0 || CurrentChatIndex >= chats.Count)
            {
                CurrentChatIndex = 0;
            }

            // Clear unread for the chat we're viewing
            if (CurrentChatIndex >= 0 && CurrentChatIndex < chats.Count)
            {
                MarkChatAsRead(chats[CurrentChatIndex].Priority);
            }

            return chats[CurrentChatIndex];
        }
public static bool SendMessage(string message)
        {
            var currentChat = GetCurrentChat();
            if (currentChat != null)
            {
                currentChat.SendAction(PlayerControl.LocalPlayer, message);
                return true;
            }
            return false;
        }
}
public static void DeliverVampTeamChat(PlayerControl player, string text)
    {
        if (LobbyBehaviour.Instance)
        {
            MiscUtils.RunAnticheatWarning(player);
            return;
        }
        if (!SurvivorChatAccess.MaySend(player, SurvivorChatAccess.Vampires)) return;
        var shouldMarkUnread = false;
        if (SurvivorChatAccess.IsMember(PlayerControl.LocalPlayer, SurvivorChatAccess.Vampires) ||
            (GameHistory.IsFullyDead(PlayerControl.LocalPlayer) && OptionGroupSingleton<GeneralOptions>.Instance.TheDeadKnow))
        {
            MiscUtils.AddTeamChat(player.Data,
                $"<sprite name=\"TouMira.Role.Neutral.Vampire.Masked\"><color=#{TownOfUsColors.Vampire.ToHtmlStringRGBA()}>{MiraLocaleManager.Get("VampireChatTitle").Replace("<player>", player.Data.PlayerName)}</color>",
                text, !player.AmOwner, bubbleType: BubbleType.Vampire, onLeft: !player.AmOwner);
            shouldMarkUnread = true;
        }

        // Mark as unread if message was received and chat is not currently active
        if (shouldMarkUnread && MeetingHud.Instance)
        {
            var chats = TeamChatManager.GetAllAvailableChats();
            var hasForcedChat = chats.Any(c => c.IsForced);
            // Only mark as unread if not currently viewing this chat and no forced chat is active
            var currentChat = CurrentChatIndex >= 0 && CurrentChatIndex < chats.Count ? chats[CurrentChatIndex] : null;
            if ((!TeamChatActive || currentChat == null || currentChat.Priority != 40) && !hasForcedChat)
            {
                TeamChatManager.MarkChatAsUnread(40); // Vampire chat priority
            }
        }
    }
public static void DeliverImpTeamChat(PlayerControl player, string text)
    {
        if (LobbyBehaviour.Instance)
        {
            MiscUtils.RunAnticheatWarning(player);
            return;
        }
        if (!SurvivorChatAccess.MaySend(player, SurvivorChatAccess.Impostors)) return;
        var shouldMarkUnread = false;
        if (SurvivorChatAccess.IsMember(PlayerControl.LocalPlayer, SurvivorChatAccess.Impostors) ||
            (GameHistory.IsFullyDead(PlayerControl.LocalPlayer) && OptionGroupSingleton<GeneralOptions>.Instance.TheDeadKnow))
        {
            MiscUtils.AddTeamChat(player.Data,
                $"<sprite name=\"AmongUs.Role.Impostor.Masked\"><color=#{TownOfUsColors.ImpSoft.ToHtmlStringRGBA()}>{MiraLocaleManager.Get("ImpostorChatTitle").Replace("<player>", player.Data.PlayerName)}</color>",
                text, !player.AmOwner, bubbleType: BubbleType.Impostor, onLeft: !player.AmOwner);
            shouldMarkUnread = true;
        }

        // Mark as unread if message was received and chat is not currently active
        if (shouldMarkUnread && MeetingHud.Instance)
        {
            var chats = TeamChatManager.GetAllAvailableChats();
            var hasForcedChat = chats.Any(c => c.IsForced);
            // Only mark as unread if not currently viewing this chat and no forced chat is active
            var currentChat = CurrentChatIndex >= 0 && CurrentChatIndex < chats.Count ? chats[CurrentChatIndex] : null;
            if ((!TeamChatActive || currentChat == null || currentChat.Priority != 30) && !hasForcedChat)
            {
                TeamChatManager.MarkChatAsUnread(30); // Impostor chat priority
            }
        }
    }
}
