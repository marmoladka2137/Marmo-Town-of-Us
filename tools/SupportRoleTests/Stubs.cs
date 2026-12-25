global using TouMarmo.Modules;
global using TouMarmo.Roles;
global using TouMarmo.Options;
global using TouMarmo.Modifiers;
namespace UnityEngine
{
    public class Obj { public static implicit operator bool(Obj? value) => value != null; }
    public static class Time { public static float time; }
    public record struct Vector2(float x, float y)
    {
        public float magnitude=>MathF.Sqrt(x*x+y*y);
        public Vector2 normalized=>magnitude==0?this:new(x/magnitude,y/magnitude);
        public static Vector2 operator -(Vector2 a,Vector2 b)=>new(a.x-b.x,a.y-b.y);
        public static float Distance(Vector2 a, Vector2 b) => (a-b).magnitude;
    }
}
namespace HarmonyLib
{
    public class HarmonyPatch(Type type, string name) : Attribute;
    public class HarmonyPostfix : Attribute;
}
namespace Reactor.Networking.Attributes
{
    public class MethodRpc(int id) : Attribute
    {
        public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling { get; set; }
    }
}
namespace Reactor.Networking.Rpc { public enum RpcLocalHandling { Before } }
namespace MiraAPI.Events { public class RegisterEvent(int priority = 0) : Attribute; }
namespace MiraAPI.Events.Vanilla.Meeting { public class StartMeetingEvent(MeetingHud hud) { public MeetingHud MeetingHud = hud; } }
namespace MiraAPI.Events.Vanilla.Player { public class PlayerDeathEvent(PlayerControl p) { public PlayerControl Player = p; } }
namespace MiraAPI.Events.Vanilla.Gameplay { public class RoundStartEvent(bool intro) { public bool TriggeredByIntro = intro; } public class GameEndEvent; }
namespace TouMarmo.Modifiers { public sealed class OvertimeModifier; }
namespace MiraAPI.Modifiers
{
    public static class ModifierExtensions
    {
        public static bool HasModifier<T>(this PlayerControl p) => p.Modifiers.ContainsKey(typeof(T));
        public static T AddModifier<T>(this PlayerControl p) where T:new()
        {
            var mod=new T();p.Modifiers[typeof(T)]=mod!;
            if(mod is MiraAPI.Modifiers.Types.GameModifier game)game.Player=p;
            return mod;
        }
        public static T? GetModifier<T>(this PlayerControl p) where T:class,new() =>
            p.HasOvertime && typeof(T)==typeof(TouMarmo.Modifiers.OvertimeModifier) ? new T() : null;
    }
}
namespace MiraAPI.GameOptions { public static class OptionGroupSingleton<T> where T:new() { public static T Instance = new(); } }
namespace TownOfUs.Roles { public class Stub; }
namespace TouMarmo.Roles { public class MechanicRole:Role; public class LoanSharkRole:Role; }
namespace TouMarmo.Options
{
    public class Opt(float value) { public float Value = value; }
    public class MechanicOptions { public Opt Cooldown=new(25), Reduction=new(5), Delay=new(3), ReductionDuration=new(1.5f); }
    public class LoanSharkOptions { public LoanCompletionMode AfterRequiredLoans=LoanCompletionMode.EndGameAndWin; public Opt Cooldown=new(25), SpeedBonus=new(15), Required=new(4), Delay=new(3); }
}
public class RoleBehaviour;
public class Role : RoleBehaviour { public float GetAbilityDistance()=>2; }
public class Info:UnityEngine.Obj { public Role Role=new(); public bool Dead, Disconnected; }
public class PlayerControl:UnityEngine.Obj
{
    public static PlayerControl? LocalPlayer;
    public static List<PlayerControl> AllPlayerControls=new();
    public Dictionary<Type,object> Modifiers=new();
    public byte PlayerId;
    public Info Data=new();
    public bool moveable=true, inVent, AmOwner, Host, HasOvertime;
    public UnityEngine.Vector2 Position;
    public bool IsHost()=>Host;
    public UnityEngine.Vector2 GetTruePosition()=>Position;
}
public class MeetingHud(int id):UnityEngine.Obj { public static MeetingHud? Instance; public int GetInstanceID()=>id; }
public class ExileController:UnityEngine.Obj { public static ExileController? Instance; }
public class LogicOptions { public float GetPlayerSpeedMod(PlayerControl p)=>1f; }
public static class Constants { public const int ShipAndObjectsMask=0; }
public static class PhysicsHelpers
{
    public static bool Blocked;
    public static bool AnyNonTriggersBetween(UnityEngine.Vector2 position,UnityEngine.Vector2 direction,float distance,int mask)=>Blocked;
}
namespace TouMarmo.Modules
{
    public static class MarmoSession
    {
        public static bool IsHost=true, InRound=true, GameActive=true;
        public static PlayerControl? Player(byte id)=>PlayerControl.AllPlayerControls.FirstOrDefault(p=>p.PlayerId==id);
        public static bool Alive(PlayerControl? p)=>p!=null&&!p.Data.Dead&&!p.Data.Disconnected;
        public static void Notify(string text){}
    }

    public static class CooldownSupport
    {
        public static int Calls; public static float Amount, Total; public static PlayerControl? Target;
        public static void Reduce(PlayerControl p,float amount,bool overtime) { Calls++; Amount=amount; Total+=amount; Target=p; }
    }
    public static class EchoRuntime { public static void Record(PlayerControl owner,PlayerControl? target){} }
}

public enum GameOverReason{End}
namespace MiraAPI.Modifiers.Types
{
    public abstract class GameModifier
    {
        public PlayerControl Player=null!;
        public abstract string ModifierName{get;}
        public abstract bool HideOnUi{get;}
        public abstract bool ShowInFreeplay{get;}
        public abstract bool? ForceShowModifierOnWiki{get;}
        public abstract int GetAssignmentChance();
        public abstract int GetAmountPerGame();
        public abstract bool CanSpawnOnCurrentMode();
        public abstract int Priority();
        public abstract bool? DidWin(GameOverReason reason);
    }
}

namespace TouMarmo.Modules {
 public static class DelayedRoleActions {
  public const byte Loan=4,TuneUp=3;
  public static bool Active(PlayerControl p)=>false;
  public static void Request(PlayerControl p,byte kind,byte target,float duration)=>SupportRoleRuntime.Complete(p,target,kind==Loan);
 }
}

namespace TouMarmo.Modules{public static class DynamicRequirements{public static int Effective(float n)=>Math.Max(1,Math.Min((int)n,PlayerControl.AllPlayerControls.Count(MarmoSession.Alive)-2));}}
