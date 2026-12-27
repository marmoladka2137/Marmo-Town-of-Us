using TouMarmo.Modules;
using TownOfUs.Roles.Neutral;
int checks=0;
void Check(bool valid,string why){checks++;if(!valid)throw new Exception(why);}
var host=new PlayerControl{PlayerId=0,Host=true};PlayerControl.LocalPlayer=host;
PlayerControl.AllPlayerControls.Add(host);
var roles=new object[]{new GamblerRole(),new PapetirRole(),new ChefRole(),new DoomsayerRole(),new LoanSharkRole(),new GravediggerRole(),new SoulCollectorRole()};
for(byte i=1;i<=roles.Length;i++)PlayerControl.AllPlayerControls.Add(new(){PlayerId=i,Data=new(){Role=roles[i-1]}});
bool Earned()=>((GamblerRole)roles[0]).EarnedGoal&&((PapetirRole)roles[1]).EarnedGoal&&
 ((ChefRole)roles[2]).EarnedServingWin&&((DoomsayerRole)roles[3]).EarnedGuessWin;
Check(DynamicRequirements.Effective(5)==5,"Initial configured goal");
ScaledGoalCompletion.Check();Check(!Earned(),"No early victory above actual progress");
// Leave three living players by marking unrelated roles dead; verify separately
// the four role clients receive authoritative completion using the host's decision.
foreach(var role in roles.Take(4))
{
 foreach(var p in PlayerControl.AllPlayerControls)p.Data.Dead=p!=host&&p.Data.Role!=role;
 ScaledGoalCompletion.Check();
}
Check(Earned(),"All four goals latch from population drop without another action");
foreach(var p in PlayerControl.AllPlayerControls)p.Data.Dead=false;
Check(Earned()&&DynamicRequirements.AliveNow()==8,"Revive does not revoke confirmed goal");
var remote=PlayerControl.AllPlayerControls[1];PlayerControl.LocalPlayer=remote;
((GamblerRole)roles[0]).EarnedGoal=false;
ScaledGoalCompletion.RpcEarned(remote,1,1);
Check(!((GamblerRole)roles[0]).EarnedGoal,"Client cannot award own goal");
ScaledGoalCompletion.Check();Check(!((GamblerRole)roles[0]).EarnedGoal,"Client cannot run host evaluation");
ScaledGoalCompletion.RpcEarned(host,1,2);
Check(!((GamblerRole)roles[0]).EarnedGoal,"Mismatched role confirmation rejected");
ScaledGoalCompletion.RpcEarned(host,1,1);
Check(((GamblerRole)roles[0]).EarnedGoal,"Remote client accepts confirmed win independent of local threshold");
ScaledGoalCompletion.RpcEarned(host,1,1);
Check(((GamblerRole)roles[0]).EarnedGoal,"Repeated confirmation is idempotent");
Check(RequirementRules.Effective(3, 4) == 2, "Four living players reduce a goal of three to two");
Check(!RequirementRules.CanEndAfterGoal(true, 2, 3), "Sharing defers game end for a reduced win");
Check(RequirementRules.CanEndAfterGoal(false, 2, 3), "Default game end still accepts the reduced goal");
Check(RequirementRules.CanEndAfterGoal(true, 3, 3), "Full goal can still end the match");
Check(!RequirementRules.CanEndAfterGoal(true, 2, 3), "A rise in alive count does not turn a shared win into a game end");
Console.WriteLine($"PASS {checks} production automatic goal threshold and host/peer confirmation checks.");
public class PlayerControl{
 public static PlayerControl LocalPlayer=null!;public static List<PlayerControl> AllPlayerControls=new();
 public byte PlayerId;public bool Host;public Info Data=new();public bool IsHost()=>Host;
 public static implicit operator bool(PlayerControl? p)=>p!=null;
}
public class Info{public object Role=new();public bool Dead,Disconnected;public static implicit operator bool(Info? d)=>d!=null;}
public class GamblerRole{public bool EarnedGoal;public bool HasWon=>EarnedGoal||3>=DynamicRequirements.Effective(5);}
public class PapetirRole{public bool EarnedGoal;public bool MetWinCon=>EarnedGoal||3>=DynamicRequirements.Effective(5);}
public class LoanSharkRole{}public class GravediggerRole{}
namespace TownOfUs.Roles.Neutral{
 public class ChefRole{public bool EarnedServingWin;public bool TargetsServed{get=>EarnedServingWin||3>=DynamicRequirements.Effective(5);set=>EarnedServingWin=value;}}
 public class DoomsayerRole{public bool EarnedGuessWin;public bool AllGuessesCorrect{get=>EarnedGuessWin||3>=DynamicRequirements.Effective(5);set=>EarnedGuessWin=value;}}
 public class SoulCollectorRole{public void CheckTransformation(){}}
}
namespace TownOfUs.Options.Roles.Neutral{public class DoomsayerOptions{public bool DoomsayerGuessAllAtOnce;}}
namespace MiraAPI.GameOptions{public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}}
namespace Reactor.Networking.Attributes{public class MethodRpcAttribute(int id):Attribute{public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace Reactor.Networking.Rpc{public enum RpcLocalHandling{Before}}
namespace UnityEngine{public static class Time{public static int frameCount=1;}}
namespace TouMarmo.Modules{
 public static class MarmoSession{
  public static bool IsHost=>PlayerControl.LocalPlayer.IsHost();public static bool GameActive=true;
  public static bool Alive(PlayerControl? p)=>p!=null&&!p.Data.Dead&&!p.Data.Disconnected;
  public static PlayerControl? Player(byte id)=>PlayerControl.AllPlayerControls.FirstOrDefault(p=>p.PlayerId==id);
 }
 public static class SupportRoleRuntime{public static void CheckCompletion(PlayerControl p){}}
}
namespace TouMarmo.Modules.Gravedigger{public static class GravediggerRuntime{public static void CheckCompletion(PlayerControl p){}}}
