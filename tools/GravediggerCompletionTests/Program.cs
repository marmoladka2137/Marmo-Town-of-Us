using TouMarmo.Modules.Gravedigger;
int checks=0;
void Check(bool valid,string label){checks++;if(!valid)throw new Exception(label);}
foreach(var mode in Enum.GetValues<BurialCompletionMode>())
{
 Check(BurialCompletion.GrantsWin(mode)==(mode!=BurialCompletionMode.Nothing),"Victory modes");
 Check(BurialCompletion.EndsGame(mode)==(mode==BurialCompletionMode.EndGameAndWin),"Only configured mode ends game");
 Check(BurialCompletion.CanChoose(mode,true),"Completed player can inherit");
 Check(BurialCompletion.CanChoose(mode,false)==(mode!=BurialCompletionMode.ChooseBuriedRoleAndWin),"Reward choice requires completed quota");
}
var ledger=new BurialLedger();ledger.Bury(1,10);ledger.Bury(2,20);
Check(ledger.Won(true,2),"Quota reached");
var mod=new GravediggerVictoryModifier {Player=new PlayerControl()};
Check(mod.DidWin(GameOverReason.End)==true,"Earned victory persists independently of current role");
Check(ledger.Inherit(10,99),"Inheritance succeeds");
Check(!ledger.Won(true,2)&&mod.DidWin(GameOverReason.End)==true,"Inheritance cannot erase earned victory");
Check(mod.GetAssignmentChance()==0&&mod.GetAmountPerGame()==0&&!mod.ShowInFreeplay&&!mod.CanSpawnOnCurrentMode(),"Victory flag cannot randomly spawn");
mod.Player.Data.Disconnected=true;
Check(mod.DidWin(GameOverReason.End)==null,"Disconnected player excluded");
Console.WriteLine($"PASS {checks} production Gravedigger completion mode and retained victory checks.");
public enum GameOverReason{End}
public class PlayerControl
{
 public Info Data=new();
 public static implicit operator bool(PlayerControl? p)=>p!=null;
}
public class Info{public bool Disconnected;public static implicit operator bool(Info? d)=>d!=null;}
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
