global using TouMarmo;
using TownOfUs.Modules;
namespace UnityEngine
{
 public class Object
 {
  public bool Destroyed;
  public static implicit operator bool(Object? x)=>x!=null&&!x.Destroyed;
  public static void Destroy(Object obj)=>obj.Destroyed=true;
 }
 public record struct Vector2(float x,float y){public static float Distance(Vector2 a,Vector2 b)=>MathF.Sqrt((a.x-b.x)*(a.x-b.x)+(a.y-b.y)*(a.y-b.y));}
 public class Transform {public Vector2 position;}
 public class GameObject:Object;
 public class SpriteRenderer:Object;
 public class MonoBehaviour(nint pointer):Object {public Transform transform=new();}
}
namespace MiraAPI.Modifiers
{
 public class BaseModifier { public virtual string ModifierName=>"";public virtual bool HideOnUi=>false;public void RemoveSelf(){} }
 public static class Extensions
 {
  public static bool TryGetModifier<T>(this PlayerControl player,out T modifier,System.Func<T,bool>? predicate=null) where T:BaseModifier
  {modifier=player.Reaped as T;return modifier!=null;}
  public static bool HasModifier<T>(this PlayerControl p)=>p.Reaped is T;
  public static void AddModifier<T>(this PlayerControl p,byte owner) where T:BaseModifier=>p.Reaped=new TownOfUs.Modifiers.Neutral.ReapedModifier(owner);
 }
 public static class ModifierUtils {public static IEnumerable<T> GetActiveModifiers<T>()=>PlayerControl.All.Select(x=>x.Reaped).OfType<T>();}
}
namespace Reactor.Networking.Attributes {public class MethodRpc(uint id):System.Attribute {public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling {get;set;}}}
namespace Reactor.Networking.Rpc {public enum RpcLocalHandling{Before}}
namespace HarmonyLib {public static class Extensions {public static void Do<T>(this System.Collections.Generic.IEnumerable<T> values,System.Action<T> action){foreach(var v in values)action(v);}}}
namespace TownOfUs.Assets
{
 public static class SoulImportAssets {public static UnityEngine.GameObject LooseSoul1=new(),LooseSoul2=new();}
}
namespace MiraAPI.GameOptions {public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}}
namespace MiraAPI.Roles{public static class RoleId{public static ushort Get<T>()=>99;}}
namespace TownOfUs.Options.Roles.Neutral{public class Number{public float Value=3;}public class SoulCollectorOptions{public Number SoulsNeededToWin=new();}}
namespace TownOfUs.Roles.Neutral
{
 public class SoulCollectorRole
 {
  public PlayerControl Player=null!;
  public int NumberOfSouls,CollectAnimations,ReapAnimations;public bool ShowOutfit=true;
  public void AddSoul(){NumberOfSouls++;SoulCollectorSync.Publish(this);}
  public void PlayCollectAnimation()=>CollectAnimations++;
  public void PlayReapAnimation()=>ReapAnimations++;
 }
 public class DeathRole;
}
public class Info {public object Role=new();}
public class PlayerControl:UnityEngine.Object
{
 public static PlayerControl? LocalPlayer;
 public static List<PlayerControl> All=[];
 public byte PlayerId;public bool Dead,Host;public Info Data=new();public TownOfUs.Modifiers.Neutral.ReapedModifier? Reaped;
 public bool HasDied()=>Dead;
 public bool IsHost()=>Host;
 public UnityEngine.Vector2 Position;
 public float MaxReportDistance=4;
 public UnityEngine.Vector2 GetTruePosition()=>Position;
 public void ChangeRole(ushort id)=>Data.Role=new TownOfUs.Roles.Neutral.DeathRole();
}
namespace TouMarmo
{
 public class Stub;
}
namespace TouMarmo.Modules
{
 public static class MarmoSession
 {
  public static bool IsHost,InRound=true,GameActive=true;
  public static PlayerControl? Player(byte id)=>PlayerControl.All.FirstOrDefault(x=>x.PlayerId==id);
 }
}
