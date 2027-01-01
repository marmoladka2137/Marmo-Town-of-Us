// MTOU publication snapshot prepared 2026-11-17.
// Modified relative to TOU Mira b56f24a0; original credits retained. See SOURCE_PROVENANCE.md.
using System.Text;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Hazel;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Modules.Components;
using TownOfUs.Options;
using ModCompatibility = TownOfUs.Modules.ModCompatibility;

namespace TownOfUs.Networking;

[RegisterCustomRpc((uint)TownOfUsRpc.SendClientModInfo)]
internal sealed class SendClientModInfoRpc(TouMarmo.TouMarmoPlugin plugin, uint id)
    : PlayerCustomRpc<TouMarmo.TouMarmoPlugin, Dictionary<byte, string>>(plugin, id)
{
    // The Player Name it originates from, as well as the actual list of mods they had.
    public static readonly Dictionary<string, string> AnticheatLogs = [];
    public override RpcLocalHandling LocalHandling => RpcLocalHandling.Before;
    public static bool RequireCrowded => ModCompatibility.CrowdedLoaded && OptionGroupSingleton<HostSpecificOptions>.Instance.RequireCrowded.Value;
    public static bool RequireAleLudu => ModCompatibility.AleLuduLoaded && OptionGroupSingleton<HostSpecificOptions>.Instance.RequireAleLudu.Value;
    public static bool RequireSubmerged => ModCompatibility.SubLoaded && OptionGroupSingleton<HostSpecificOptions>.Instance.RequireSubmerged.Value;

    public override void Write(MessageWriter writer, Dictionary<byte, string>? data)
    {
        if (data == null)
        {
            writer.Write((byte)0);
            return;
        }

        var payload=new Dictionary<byte,string>(data)
        {
            [TouMarmo.Modules.BuildCompatibility.ManifestKey]=TouMarmo.Modules.BuildCompatibility.Manifest
        };
        writer.Write((byte)payload.Count);
        foreach (var kvp in payload)
        {
            writer.Write(kvp.Key);
            writer.Write(kvp.Value);
        }
    }

    public override Dictionary<byte, string> Read(MessageReader reader)
    {
        var count = reader.ReadByte();
        var data = new Dictionary<byte, string>(count);
        for (var i = 0; i < count; i++)
        {
            var key = reader.ReadByte();
            var value = reader.ReadString();
            data[key] = value;
        }

        return data;
    }

    public override void Handle(PlayerControl innerNetObject, Dictionary<byte, string>? data)
    {
        if (data == null || data.Count == 0)
        {
            return;
        }

        ReceiveClientModInfo(innerNetObject, data);
    }

    internal static void ReceiveClientModInfo(PlayerControl client, Dictionary<byte, string> list)
    {
        TouMarmo.Modules.BuildCompatibility.Record(client,list);
        var handshakeOnly = list.Count == 1 && list.ContainsKey(TouMarmo.Modules.BuildCompatibility.ManifestKey);
        TouMarmo.Modules.ClientBuildGate.Receive(client, handshakeOnly);
        if (handshakeOnly) return;
        if(!client || !client.Data || !AmongUsClient.Instance || !PlayerControl.LocalPlayer || !PlayerControl.LocalPlayer.Data) return;
        // Added the original Move Mod to blacklist due to it having (unintended) cheat functionalities (player can still move themselves and zoom out in the game)
        string[] blacklist =
        [
            "MalumMenu", "SickoMenu", "SigmaMenu", "MoveMod", "Move Mod", "Get All Lobbies", "AUSUMMARY - Game Logger: 1.0.0", "AUSUMMARY - Game Logger: 1.1.0", "Mod Menu"
        ];
        string[] whitelist =
        [
            "AuthFix", "GraphicsPlus", "Submerged", "LevelImposter", "VanillaEnhancements", "StringUtils",
            "ModExplorer", "Reactor", "Mini.RegionInstall", "TOU Mira Legacy", "GameNotifier", "Localize Us!",
            "AUSUMMARY - ", "BetterAmongUs", "CrowdedMod", "AleLuduMod"
        ];
        string[] knownModArray = [];
        string[] badModArray = [];
        string[] otherModArray = [];
        var data = AmongUsClient.Instance.GetClientFromCharacter(client);
        if(data==null || data.PlatformData==null) return;
        var platform = data.PlatformData.Platform;
        HudManagerHelper.RefreshPlatformData();
        var sbuilder = new StringBuilder();
        Error(
            $"DEBUGGING DATA for {client.Data.PlayerName}: Among Us {list.GetValueOrDefault((byte)0,"Unknown")} ({platform})");
        Error(
            $"{client.Data.PlayerName} is joining with the following plugins:");
        foreach (var mod in list)
        {
            if (mod.Key < 1 || mod.Key==TouMarmo.Modules.BuildCompatibility.ManifestKey)
            {
                continue;
            }
            if (blacklist.Any(x => mod.Value.Contains(x, StringComparison.OrdinalIgnoreCase)))
            {
                badModArray = badModArray.AddToArray(mod.Value);
                continue;
            }

            if (whitelist.Any(x => mod.Value.Contains(x, StringComparison.OrdinalIgnoreCase)))
            {
                knownModArray = knownModArray.AddToArray(mod.Value);
                continue;
            }

            otherModArray = otherModArray.AddToArray(mod.Value);
        }
        if (badModArray.HasAny())
        {
            Error(
                $"Incompatible / Cheat Plugins: {string.Join(", ", badModArray)}");
        }
        if (knownModArray.HasAny())
        {
            Info(
                $"Known Plugins: {string.Join(", ", knownModArray)}");
        }
        if (otherModArray.HasAny())
        {
            Warning(
                $"Other Plugins: {string.Join(", ", otherModArray)}");
        }

        var throwNewMsg = true;
        var newText = sbuilder.ToString();
        if (AnticheatLogs.TryGetValue(client.Data.PlayerName, out var oldData))
        {
            if (oldData == newText)
            {
                throwNewMsg = false;
            }
            AnticheatLogs.Remove(client.Data.PlayerName);
        }
        AnticheatLogs.Add(client.Data.PlayerName, newText);

        if (!client.AmOwner && PlayerControl.LocalPlayer.IsHost() && HudManager.InstanceExists)
        {
            var mods = IL2CPPChainloader.Instance.Plugins;
            var modDictionary = new Dictionary<byte, string>();
            byte modByte = 0;
            foreach (var mod in mods)
            {
                modDictionary.Add(modByte, $"{mod.Value.Metadata.Name}: {mod.Value.Metadata.Version}");
                modByte++;
            }
            var newModDictionary = new List<string>();
            foreach (var mod in list)
            {
                if (mod.Key < 1 || mod.Key==TouMarmo.Modules.BuildCompatibility.ManifestKey)
                {
                    continue;
                }
                if (modDictionary.ContainsValue(mod.Value) || whitelist.Any(x => mod.Value.Contains(x, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }
                newModDictionary.Add(mod.Value);
            }

            var kickPlayer = false;

            var cheatMods = newModDictionary.Where(mod => blacklist.Any(x => mod.Contains(x, StringComparison.OrdinalIgnoreCase))).ToList();
            var playerInfo = GameData.Instance.GetPlayerById(client.PlayerId);
            
            if (cheatMods.Count > 0 && OptionGroupSingleton<HostSpecificOptions>.Instance.KickCheatMods.Value)
            {
                var chatMessageBuilder = new StringBuilder();
                chatMessageBuilder.Append(MiraLocaleManager.Get("AnticheatKickChatMessage").Replace("<player>", client.Data.PlayerName));
                foreach (var mod in cheatMods)
                {
                    chatMessageBuilder.Append(TownOfUsPlugin.Culture, $"\n<color=#FF0000>{mod}</color>");
                }
                MiscUtils.AddFakeChat(PlayerControl.LocalPlayer.Data, $"<color=#D53F42>{MiraLocaleManager.Get("AnticheatChatTitle")}</color>", chatMessageBuilder.ToString(), true, altColors:true);
                
                if (playerInfo != null)
                {
                    AmongUsClient.Instance.KickPlayer(playerInfo.ClientId, false);
                    kickPlayer = true;
                }
            }
            else if (throwNewMsg && newModDictionary.Count > 0 && OptionGroupSingleton<HostSpecificOptions>.Instance.AntiCheatWarnings.Value)
            {
                var stringBuilder = new StringBuilder();
                stringBuilder.Append(TownOfUsPlugin.Culture, $"{MiraLocaleManager.Get("AnticheatMessage").Replace("<player>", client.Data.PlayerName)}");
                foreach (var mod in newModDictionary)
                {
                    if (blacklist.Any(x => mod.Contains(x, StringComparison.OrdinalIgnoreCase)))
                    {
                        stringBuilder.Append(TownOfUsPlugin.Culture, $"\n<color=#FF0000>{mod}</color>");
                        continue;
                    }
                    stringBuilder.Append(TownOfUsPlugin.Culture, $"\n{mod}");
                }
                MiscUtils.AddFakeChat(client.Data, $"<color=#D53F42>{MiraLocaleManager.Get("AnticheatChatTitle")}</color>", stringBuilder.ToString(), true, altColors:true);
            }
            if (playerInfo != null && !kickPlayer)
            {
                if (!RequireCrowded && !RequireAleLudu && !RequireSubmerged)
                {
                    return;
                }

                var requiredMods = new List<string>();
                if (RequireCrowded)
                {
                    requiredMods.Add("CrowdedMod");
                }
                if (RequireAleLudu)
                {
                    requiredMods.Add("AleLuduMod");
                }
                if (RequireSubmerged)
                {
                    requiredMods.Add("Submerged");
                }

                var missing = MissingRequiredMods(requiredMods, list);
                if (missing.Count == 0) return;
                var stringBuilder = new StringBuilder();
                stringBuilder.Append(TownOfUsPlugin.Culture, $"{MiraLocaleManager.Get("AnticheatKickMissingMessage").Replace("<player>", client.Data.PlayerName)}");
                foreach (var mod in requiredMods)
                {
                    if (missing.Contains(mod))
                    {
                        stringBuilder.Append(TownOfUsPlugin.Culture, $"\n<color=#FF0000>{mod}</color>");
                        continue;
                    }
                    stringBuilder.Append(TownOfUsPlugin.Culture, $"\n{mod}");
                }
                MiscUtils.AddFakeChat(client.Data, $"<color=#D53F42>{MiraLocaleManager.Get("SystemChatTitle")}</color>", stringBuilder.ToString(), true, altColors:true);
                kickPlayer = true;
                AmongUsClient.Instance.KickPlayer(playerInfo.ClientId, false);
            }

            if (kickPlayer)
            {
                Error($"Player was kicked!");
            }
        }
    }

    // PlayerJoinPatch sends "Name: version". Check each requirement once, ignoring
    // the game version and the build handshake even if a name occurs in them.
    internal static HashSet<string> MissingRequiredMods(IEnumerable<string> required, Dictionary<byte, string> list)
    {
        var missing = new HashSet<string>(required, StringComparer.OrdinalIgnoreCase);
        foreach (var entry in list)
        {
            if (entry.Key == 0 || entry.Key == TouMarmo.Modules.BuildCompatibility.ManifestKey) continue;
            var separator = entry.Value.IndexOf(':');
            missing.Remove((separator < 0 ? entry.Value : entry.Value[..separator]).Trim());
        }
        return missing;
    }
}
