using TouMarmo.Modules;
using System.Reflection;
int checks=0;
void Check(bool v,string label){checks++;if(!v)throw new Exception(label);}
foreach(bool increase in new[]{true,false})
foreach(bool precise in new[]{true,false})
for(int start=5;start<=55;start+=5)
 Check(TimeOptionSteps.Next(start,0,60,increase,precise)==start+(increase?1:-1)*(precise?1:5),"Time step");
Check(TimeOptionSteps.Next(12.5f,0,60,true,false)==17.5f,"Fractional normal increase");
Check(TimeOptionSteps.Next(12.5f,0,60,false,false)==7.5f,"Fractional normal decrease");
Check(TimeOptionSteps.Next(12.5f,0,60,true,true)==13.5f,"Fractional precise increase");
Check(TimeOptionSteps.Next(12.5f,0,60,false,true)==11.5f,"Fractional precise decrease");
foreach(float start in new[]{1f,6f,11f,12.5f,19f,27.5f,41f})
{
 Check(TimeOptionSteps.Next(start,0,60,true,false)==start+5,"Always add five to current value");
 if(start>=5)Check(TimeOptionSteps.Next(start,0,60,false,false)==start-5,"Always subtract five from current value");
}
Check(TimeOptionSteps.Next(60,0,60,true,false)==60,"Max clamp");
Check(TimeOptionSteps.Next(1,1,60,false,false)==1,"Min clamp");
var viewer=new PlayerControl{PlayerId=1};var owner=new PlayerControl{PlayerId=2};var target=new PlayerControl{PlayerId=3};
PlayerControl.LocalPlayer=viewer;PlayerControl.AllPlayerControls.Add(owner);
foreach(var (role, symbol) in new (Role, string)[]{
 (new PapetirRole(),"<color=#D6C7A0> †</color>"),
 (new DictatorRole(),"<color=#F1A134> ♠</color>"),
 (new DoctorRole(),"<color=#46CADC> +</color>"),
 (new SweetsRole(),"<color=#FF83BD> ★</color>"),
 (new PelicanRole(),"<color=#F5BE55> &</color>"),
 (new LoanSharkRole(),"<color=#E1942A> $</color>"),
 (new ManipulatorRole(),"<color=#27C8D1> @</color>"),
 (new TownOfUs.Roles.Neutral.SoulCollectorRole(),"<color=#99FFCC> 乂</color>")})
{
 owner.Data.Role=role;State.Active=true;Manipulator.ManipulatorRuntime.Owner=owner;
 Check(SpecialTargetSymbols.Append("target",target,false)=="target","Unrelated living player cannot see status");
 Check(SpecialTargetSymbols.Append("target",target,true)=="target"+symbol,"Authorized observer sees colored text symbol");
 PlayerControl.LocalPlayer=owner;
 Check(SpecialTargetSymbols.Append("target",target,false)=="target"+symbol,"Owner sees synchronized status");
 Check(SpecialTargetSymbols.Append("target"+symbol,target,true)=="target"+symbol,"Repeated formatting cannot duplicate a symbol");
 Check(SpecialTargetSymbols.Append("target<color=#FF4D00> Δ</color>",target,true)=="target<color=#FF4D00> Δ</color>"+symbol,"Existing Mira marks are preserved");
 LobbyBehaviour.Instance=new LobbyBehaviour();
 Check(SpecialTargetSymbols.Append("target",target,false)=="target","Lobby never displays game status");
 LobbyBehaviour.Instance=null;
 State.Active=false;
 Check(SpecialTargetSymbols.Append("target",target,true)=="target","Cleared status disappears");
 State.Active=true;owner.Alive=false;
 Check(SpecialTargetSymbols.Append("target",target,true)=="target","Dead owner status removed");
 owner.Alive=true;PlayerControl.LocalPlayer=viewer;
}
var ledger=new TouMarmo.Modules.Papetir.PaperLedger();
ledger.Report(1,2,3,1,2);
Check(!ledger.Cursed(2,3),"No curse marker before threshold");
ledger.Report(2,2,3,2,2);
Check(ledger.Cursed(2,3)&&!ledger.Cursed(2,4),"Curse marker belongs to correct target");
ledger.Resolve(2,3);
Check(!ledger.Cursed(2,3),"Resolution removes curse marker");
ledger.Report(3,2,4,3,1);ledger.Cancel(2);
Check(!ledger.Cursed(2,4),"Owner death cancels curse marker");
Console.WriteLine($"PASS {checks} production time editing and status permission checks.");
public class PlayerControl {
 public byte PlayerId; public Info Data=new();public bool Alive=true;
 public static PlayerControl LocalPlayer=null!;public static List<PlayerControl> AllPlayerControls=new();
 public static implicit operator bool(PlayerControl? p)=>p!=null;
 public bool TryGetModifier<T>(out T mark) where T:new(){mark=new();return State.Active;}
}
public class Info {public Role Role=null!;public static implicit operator bool(Info? d)=>d!=null;}
public class LobbyBehaviour {public static LobbyBehaviour? Instance;public static implicit operator bool(LobbyBehaviour? l)=>l!=null;}
public static class State{public static bool Active;}
public class Role{public static implicit operator bool(Role? r)=>r!=null;} public class PapetirRole:Role{} public class DictatorRole:Role{} public class DoctorRole:Role{}public class SweetsRole:Role{}public class PelicanRole:Role{}public class LoanSharkRole:Role{}public class ManipulatorRole:Role{}
public enum NumberSuffixes{Seconds,Other,Multiplier,Distance}
public class NumberOption {
 public string FormatString = "0";
 public float Value,Increment=1;public NumberSuffixes SuffixType;public Range ValidRange=new();public int Changes;
 public Action<NumberOption> OnValueChanged=o=>o.Changes++;
 public bool TryGetComponent<T>(out T component){component=default!;return false;}
 public void AdjustButtonsActiveState(){}public void Increase(){}public void Decrease(){}
}
public class Range{public float min=0,max=60;}
namespace UnityEngine{public enum KeyCode{None,LeftShift,RightShift,LeftControl,RightControl}public static class Input{public static KeyCode Pressed;public static bool GetKey(KeyCode k)=>Pressed==k;}}
namespace HarmonyLib {
 public class HarmonyPatch:Attribute{public HarmonyPatch(){}public HarmonyPatch(Type t,string n){}}
 public class HarmonyFinalizer:Attribute{}public class HarmonyPrefix:Attribute{}public class HarmonyPriority:Attribute{public HarmonyPriority(int p){}}
 public static class Priority{public const int First=800,Last=0;}
}
namespace MiraAPI.Modifiers {}
namespace TownOfUs.Modifiers.Neutral{public class ReapedModifier{public byte OwnerId=2;}}
namespace TownOfUs.Roles.Neutral{public class SoulCollectorRole:Role{}}
namespace TouMarmo.Modules {
 public static class MarmoSession{public static bool Alive(PlayerControl p)=>p.Alive;}
 public static class DictatorRuntime{public static bool Taken(byte o,byte t)=>State.Active;}
 public static class SupportRoleRuntime{public static bool HasLoan(byte o,byte t)=>State.Active;}
}
namespace Doctor{public class Marks{public bool Contains(byte id)=>State.Active;}public class Data{public Marks Marks=new(),Shields=new();}public class Store{public bool TryGetValue(byte id,out Data d){d=new();return true;}}public static class DoctorRuntime{public static Store States=new();}}
namespace Sweets{public static class SweetsRuntime{public static bool HasFlower(byte o,byte t)=>State.Active;}}
namespace Pelican{public static class PelicanRuntime{public static bool Marked(byte o,byte t)=>State.Active;}}
namespace Manipulator{public class Session{public PlayerControl Owner=null!;}public static class ManipulatorRuntime{public static PlayerControl Owner=null!;public static Session? VictimSession(PlayerControl target)=>State.Active?new Session{Owner=Owner}:null;}}

namespace TouMarmo.Modules.Papetir{public class Ledger{public bool Cursed(byte owner,byte target)=>State.Active;}public static class PapetirRuntime{public static Ledger Ledger=new();}}

namespace MiraAPI.GameOptions{public class MiraNumberOptionComponent{public bool ShiftIncrementToggle;public NumberOptionMetadata? NumberOption;}public class NumberOptionMetadata{public string Title="";}}
namespace TouMarmo.Options{public static class MechanicOptions{public const string ReductionDurationTitle="Reduction Duration";}}
