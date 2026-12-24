namespace Hazel
{
    public sealed class MessageWriter
    {
        public List<int> Values { get; } = [];
        public void Write(int value) => Values.Add(value);
    }

    public sealed class MessageReader(IEnumerable<int> values)
    {
        private readonly Queue<int> queue = new(values);
        public byte ReadByte() => (byte)queue.Dequeue();
        public int ReadInt32() => queue.Dequeue();
    }
}

namespace MiraAPI.Events
{
    public sealed class RegisterEventAttribute : Attribute;
}

namespace MiraAPI.Events.Vanilla.Gameplay
{
    public record RoundStartEvent(bool TriggeredByIntro);
    public sealed class GameEndEvent;
}

namespace MiraAPI.GameOptions
{
    public abstract class AbstractRoleOptionGroup<T>
    {
        public abstract string GroupName { get; }
        public Type OptionableType => typeof(T);
    }
    public static class OptionGroupSingleton<T> where T : new()
    {
        public static T Instance { get; } = new();
    }
}

namespace MiraAPI.GameOptions.OptionTypes
{
    public sealed class ModdedToggleOption(string title, bool value)
    {
        public string Title { get; } = title;
        public bool Value { get; set; } = value;
    }
    public enum MiraNumberSuffixes { None }
    public sealed class ModdedNumberOption
    {
        public float Value { get; set; }
        public ModdedNumberOption(string title, float value, float min, float max, float step,
            string on, string off, MiraNumberSuffixes suffix, string format, bool halfIncrements) => Value = value;
    }
}

namespace Reactor.Networking.Attributes
{
    public sealed class RegisterCustomRpcAttribute(uint id) : Attribute
    {
        public uint Id { get; } = id;
    }
}

namespace Reactor.Networking.Rpc
{
    public enum RpcLocalHandling { None }
    public abstract class PlayerCustomRpc<TPlugin, T>(TPlugin plugin, uint id)
    {
        protected TPlugin Plugin { get; } = plugin;
        protected uint Id { get; } = id;
        public abstract RpcLocalHandling LocalHandling { get; }
        public abstract void Write(Hazel.MessageWriter writer, T data);
        public abstract T Read(Hazel.MessageReader reader);
        public abstract void Handle(PlayerControl player, T data);
    }
    public sealed class Rpc<T>
    {
        public static Rpc<T> Instance { get; } = new();
        public List<(PlayerControl Sender, int Client, object Payload)> Packets { get; } = [];
        public void SendTo(PlayerControl player, int client, object payload) => Packets.Add((player, client, payload));
    }
}

namespace TownOfUs.Modules.Components
{
    public sealed class HudManagerHelper
    {
        public static HudManagerHelper Instance { get; } = new();
        public int CurrentRound { get; set; }
    }
}

namespace TownOfUs.Roles.Other
{
    public sealed class SpectatorRole : Role;
}

namespace UnityEngine
{
    public record struct Color
    {
        public static Color white => default;
    }
    public record struct Vector3(float X, float Y, float Z);
}

public sealed class TouMarmoPlugin;
public class Role
{
    public static implicit operator bool(Role? role) => role != null;
}
public sealed class AnalystRole : Role;
public enum Team { Crew, Impostor, Neutral }
public record PlayerData(Role Role);
public sealed class PlayerControl(byte id, int client, Role role, Team team)
{
    public static PlayerControl LocalPlayer { get; set; } = null!;
    public static List<PlayerControl> AllPlayerControls { get; } = [];
    public byte PlayerId { get; } = id;
    public int OwnerId { get; } = client;
    public PlayerData Data { get; } = new(role);
    public bool Host { get; init; }
    public bool Alive { get; set; } = true;
    public bool AmOwner => this == LocalPlayer;
    public bool IsHost() => Host;
    public bool IsImpostorAligned() => team == Team.Impostor;
    public bool IsNeutral() => team == Team.Neutral;
    public bool IsCrewmate() => team == Team.Crew;
    public static implicit operator bool(PlayerControl? player) => player != null;
}
public static class MarmoSession
{
    public static bool IsHost => PlayerControl.LocalPlayer.Host;
    public static bool GameActive => true;
    public static bool Alive(PlayerControl? player) => player?.Alive == true;
}
public static class SurvivorTeamRuntime
{
    public static bool JoinedImpostors(PlayerControl player) => false;
}
public sealed class ScenePresence
{
    public static implicit operator bool(ScenePresence? scene) => scene != null;
}
public static class IntroCutscene { public static ScenePresence? Instance; }
public static class MeetingHud { public static ScenePresence? Instance; }
public static class ExileController { public static ScenePresence? Instance; }
public static class HudManager { public static bool Instance => true; }
public static class AnalystHeavyHandAssets
{
    public static Icon Analyst { get; } = new();
    public sealed class Icon
    {
        public object LoadAsset() => new();
    }
}
public static class Helpers
{
    public static List<string> Notices { get; } = [];
    public static void CreateAndShowNotification(string text, UnityEngine.Color color, UnityEngine.Vector3 position, object spr) =>
        Notices.Add(text);
}
