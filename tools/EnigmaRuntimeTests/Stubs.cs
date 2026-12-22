global using UnityEngine;
global using TouMarmo.Modules;
global using TouMarmo.Modules.Enigma;
global using TouMarmo.Options;
global using TouMarmo.Roles;
global using TouMarmo.MeetingAbilities;
global using static TestLogs;
using MiraAPI.Voting;
using Reactor.Networking.Rpc;

namespace UnityEngine
{
    public class Obj { public static implicit operator bool(Obj? value) => value != null; }
    public class MonoBehaviour : Obj;
    public record struct Vector2(float x, float y)
    {
        public float magnitude => MathF.Sqrt(x*x+y*y);
        public Vector2 normalized => magnitude == 0 ? this : new(x/magnitude,y/magnitude);
        public static Vector2 operator -(Vector2 a,Vector2 b) => new(a.x-b.x,a.y-b.y);
        public static float Distance(Vector2 a,Vector2 b) => (a-b).magnitude;
    }
    public static class Time { public static float time,unscaledTime; }
}
namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.All,AllowMultiple=true)]
    public class HarmonyPatch : Attribute
    {
        public HarmonyPatch(){}
        public HarmonyPatch(Type type,string name,params Type[] args){}
    }
    public class HarmonyPrefix : Attribute;
    public class HarmonyPostfix : Attribute;
}
namespace BepInEx.Logging
{
    public class ManualLogSource { public void LogInfo(object value){} }
    public static class Logger { public static ManualLogSource CreateLogSource(string name)=>new(); }
}
namespace Hazel
{
    public class MessageWriter
    {
        internal readonly MemoryStream Stream=new();
        private BinaryWriter Writer=>new(Stream,System.Text.Encoding.UTF8,true);
        public void Write(int x)=>Writer.Write(x);
        public void Write(byte x)=>Writer.Write(x);
        public void Write(string x)=>Writer.Write(x);
    }
    public class MessageReader(byte[] bytes)
    {
        private readonly BinaryReader reader=new(new MemoryStream(bytes));
        public int ReadInt32()=>reader.ReadInt32();
        public byte ReadByte()=>reader.ReadByte();
        public string ReadString()=>reader.ReadString();
    }
}
namespace Reactor.Networking.Attributes
{
    public class RegisterCustomRpc(int id):Attribute;
    public class MethodRpc(int id):Attribute { public RpcLocalHandling LocalHandling {get;set;} }
}
namespace Reactor.Networking.Rpc
{
    public enum RpcLocalHandling { None, Before }
    public abstract class PlayerCustomRpc<TPlugin,TData>(TPlugin plugin,uint id)
    {
        public abstract RpcLocalHandling LocalHandling {get;}
        public abstract void Write(Hazel.MessageWriter writer,TData data);
        public abstract TData Read(Hazel.MessageReader reader);
        public abstract void Handle(PlayerControl sender,TData data);
        public void SendTo(PlayerControl sender,int recipient,TData data)
        {
            var writer=new Hazel.MessageWriter();
            Write(writer,data);
            TestNetwork.Enqueue(recipient,()=>Handle(sender,Read(new Hazel.MessageReader(writer.Stream.ToArray()))));
        }
    }
    public static class Rpc<T>
    {
        public static T Instance=(T)Activator.CreateInstance(typeof(T),new TouMarmoPlugin(),0u)!;
    }
}
namespace MiraAPI.Events { public class RegisterEvent(int priority=0):Attribute; public class MiraEvent; }
namespace MiraAPI.Events.Vanilla.Gameplay
{
    public class GameEndEvent;
    public class RoundStartEvent(bool intro) { public bool TriggeredByIntro=intro; }
}
namespace MiraAPI.Events.Vanilla.Meeting
{
    public class StartMeetingEvent(MeetingHud hud) { public MeetingHud MeetingHud=hud; }
}
namespace MiraAPI.Events.Vanilla.Meeting.Voting { public class CheckForEndVotingEvent; }
namespace MiraAPI.Events.Vanilla.Player
{
    public class AfterMurderEvent(PlayerControl source,PlayerControl target) { public PlayerControl Source=source,Target=target; }
}
namespace MiraAPI.GameOptions { public static class OptionGroupSingleton<T> where T:new() { public static T Instance=new(); } }
namespace MiraAPI.Roles { public enum RoleAlignment { Crewmate,NeutralKilling,Other } }
namespace MiraAPI.Voting
{
    public record Vote(byte Voter,byte Suspect);
    public class VoteData:Obj { public List<Vote> Votes=[]; public int VotesRemaining=1; }
    public static class VoteExtensions { public static VoteData GetVoteData(this PlayerControl p)=>p.VoteData; }
}
namespace MiraAPI.MeetingAbilities { public static class MeetingButtonManager { public static List<EnigmaMeetingButton> UntargetedButtons=[]; } }
namespace Il2CppInterop.Runtime.InteropTypes.Arrays
{
    public class Il2CppStructArray<T>(T[] data):List<T>(data);
}
namespace TownOfUs.Roles
{
    public class Role:Obj
    {
        public bool IsImpostor,Neutral;
        public float GetAbilityDistance()=>2f;
        public bool IsNeutral()=>Neutral;
        public string GetRoleName()=>GetType().Name;
        public MiraAPI.Roles.RoleAlignment GetRoleAlignment()=>Neutral?MiraAPI.Roles.RoleAlignment.NeutralKilling:MiraAPI.Roles.RoleAlignment.Crewmate;
    }
}
namespace TownOfUs.Roles.Other { public class SpectatorRole:Role; }
namespace TownOfUs.Roles.Crewmate { public class SeerRole:Role; }
namespace TownOfUs.Options
{
    public class GameMechanicOptions { public Option<int> PlayerCountWhenSabotagesDisable=new(0); public Option<bool> CanSabotageWhenDead=new(false); }
}
namespace TouMarmo.Options
{
    public class Option<T>(T value){public T Value=value;}
    public class EnigmaOptions { public Option<float> Cooldown=new(5); public Option<float> Common=new(0),Short=new(2),Long=new(0); }
}
namespace TouMarmo.Roles { public class EnigmaRole:TownOfUs.Roles.Role; }
namespace TouMarmo.MeetingAbilities
{
    public class EnigmaMeetingButton
    {
        public Button? Button;
        public bool Enabled(TownOfUs.Roles.Role r)=>true;
    }
    public class Button:Obj { public GameObject gameObject=new(); }
    public class GameObject { public bool activeSelf; public void SetActive(bool active)=>activeSelf=active; }
}
public class TouMarmoPlugin;
public static class TestLogs { public static void Warning(string msg)=>throw new Exception(msg); }
public class NetworkedPlayerInfo:Obj
{
    public TownOfUs.Roles.Role Role=new();
    public bool IsDead,Disconnected; public byte PlayerId; public string PlayerName="";
    public PlayerControl? Object;
    public void RpcSetTasks(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte> tasks){}
}
public class PlayerControl:MonoBehaviour
{
    public static PlayerControl? LocalPlayer;
    public static List<PlayerControl> AllPlayerControls=[];
    public byte PlayerId; public int OwnerId; public bool Host,inVent;
    // Allow tests to model AmOwner being unreliable on the host.
    public bool AmOwner=>LocalPlayer==this;
    public NetworkedPlayerInfo Data=new();
    public VoteData VoteData=new();
    public Vector2 Position;
    public bool IsHost()=>Host;
    public bool HasDied()=>Data.IsDead;
    public bool IsCrewmate()=>!Data.Role.IsImpostor&&!Data.Role.Neutral;
    public Vector2 GetTruePosition()=>Position;
}
public class AmongUsClient:Obj { public static AmongUsClient Instance=new(); public int HostId=100; }
public class MeetingHud:Obj
{
    public enum MeetingStates { Discussion,NotVoted,Voted,Results }
    public static MeetingHud? Instance;
    public MeetingStates state;
    public byte reporterId=255;
    public void VotingComplete(NetworkedPlayerInfo exiled,bool tie){}
}
public class MeetingRoomManager:Obj
{
    public static MeetingRoomManager Instance=new();
    public PlayerControl? reporter;
    public NetworkedPlayerInfo? target;
}
public class ExileController:Obj { public static ExileController? Instance; }
public enum SystemTypes { Reactor,Laboratory,LifeSupp,Comms,Electrical,HeliSabotage,Room1,Room2,Room3,Room4,Room5 }
public enum TaskTypes { ResetReactor,ResetSeismic,RestoreOxy,FixComms,FixLights,StopCharles }
public interface IActivatable { bool IsActive {get;} }
public class SystemData:IActivatable
{
    public bool IsActive {get;set;}
    public T? TryCast<T>() where T:class=>this as T;
}
public class Area(Vector2 center):Obj { public bool OverlapPoint(Vector2 point)=>Vector2.Distance(center,point)<.25f; }
public class Room(SystemTypes id,Vector2 center):Obj { public SystemTypes RoomId=id; public Area roomArea=new(center); }
public class Transform { public Vector2 position; }
public class Panel:Obj { public List<TaskTypes> TaskTypes=[]; public Transform transform=new(); public float UsableDistance=1; }
public class NormalPlayerTask:Obj { public TaskTypes TaskType; public int Index; }
public class ShipStatus:Obj
{
    public static ShipStatus Instance=new();
    public List<Room> AllRooms=[];
    public List<Panel> AllConsoles=[];
    public Dictionary<SystemTypes,SystemData> Systems=[];
    public List<NormalPlayerTask> CommonTasks=[],ShortTasks=[],LongTasks=[];
    public void UpdateSystem(SystemTypes s,PlayerControl p,byte b){}
    public void UpdateSystem(SystemTypes s,PlayerControl p,Hazel.MessageReader r){}
}
public static class PhysicsHelpers { public static bool Blocked; public static bool AnyNonTriggersBetween(Vector2 p,Vector2 direction,float distance,int mask)=>Blocked; }
public static class Constants { public const int ShipAndObjectsMask=0; }
public static class TextExtensions { public static string WithoutRichText(this string value)=>value; }
namespace TouMarmo.Modules
{
    public static class MarmoSession
    {
        public static bool IsHost=>PlayerControl.LocalPlayer?.Host==true;
        public static bool InRound=>MeetingHud.Instance==null&&ExileController.Instance==null;
        public static bool GameActive=true;
        public static PlayerControl? Player(byte id)=>PlayerControl.AllPlayerControls.FirstOrDefault(p=>p.PlayerId==id);
        public static bool Alive(PlayerControl? p)=>p!=null&&!p.Data.IsDead&&!p.Data.Disconnected;
    }
    public static class EchoRuntime { public static void Record(PlayerControl owner,PlayerControl? target)=>EnigmaRuntime.Witness(owner); }
}
namespace TouMarmo.Modules.Enigma
{
    public static partial class EnigmaRuntime
    {
        private static string LastChat="",OfferText="";
        private static int LastOptions;
        private static void ClearLabels(){}
        private static void UpdateLabels(){}
        private static void FlushReveals(){}
        private static void ShowPrivate(){}
        internal static string Label(Goal g)=>g.ToString();
        internal static string Description(Goal g)=>g.ToString();
    }
    public static class EnigmaPanel { public static int Refreshes; internal static void Refresh()=>Refreshes++; }
}
public static class TestNetwork
{
    private static readonly Queue<(int Recipient,Action Deliver)> messages=[];
    public static List<int> Recipients=[];
    public static void Enqueue(int recipient,Action deliver) { Recipients.Add(recipient); messages.Enqueue((recipient,deliver)); }
    public static void Flush()
    {
        var local=PlayerControl.LocalPlayer;
        while(messages.TryDequeue(out var packet))
        {
            PlayerControl.LocalPlayer=PlayerControl.AllPlayerControls.Single(p=>p.OwnerId==packet.Recipient);
            packet.Deliver();
        }
        PlayerControl.LocalPlayer=local;
    }
}
