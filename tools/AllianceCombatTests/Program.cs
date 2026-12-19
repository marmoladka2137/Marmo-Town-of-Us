using TouMarmo.Modules;
using MiraAPI.Hud;
using TownOfUs.Modifiers.Game.Alliance;
int n=0;void Check(bool v,string m){n++;if(!v)throw new Exception(m);}
PlayerControl P(byte id,bool imp=false)=>new(){PlayerId=id,Data=new(){Role=new(){Impostor=imp}}};
var a=P(0);var b=P(1,true);var other=P(2);PlayerControl.LocalPlayer=a;
a.Mods.Add(new LoverModifier{OtherLover=b});b.Mods.Add(new LoverModifier{OtherLover=a});
foreach(bool ignore in new[]{false,true}){
 var e=new MiraAPI.Events.Vanilla.Gameplay.BeforeMurderEvent(a,b){IgnoreDefense=ignore};AllianceCombatRuntime.Murder(e);Check(e.Cancelled,"Host/all-peer murder event blocks paired lover, even ignoring shields");
 Check(!AllianceNativeMurderGuard.Prefix(a,b)&&!AllianceNativeRequestGuard.Prefix(a,b),"Native request and direct murder also reject partner");
}
Check(AllianceCombatRuntime.Blocked(b,a)&&!AllianceCombatRuntime.Blocked(a,other),"Pair protection is reciprocal and does not protect unrelated players");
other.Mods.Add(new LoverModifier{OtherLover=P(7)});Check(!AllianceCombatRuntime.Blocked(a,other),"A different Lovers pair is not protected from this player");
Check(!AllianceCombatRuntime.Blocked(a,a),"Heartbreak and other genuine self-deaths are preserved");
var kill=new Kill();var harmless=new SeerRevealButton();
Check(!AllianceCombatRuntime.CanTarget(kill,a,b)&&AllianceCombatRuntime.CanTarget(harmless,a,b),"Kill blocked while information/support interaction remains available");
foreach(var control in new CustomActionButton[]{new ManipulateButton(),new PuppeteerControlButton()})Check(AllianceCombatRuntime.CanTarget(control,a,b),"Manipulation and puppet selection remain usable on partner");
foreach(var type in new[]{"ArsonistDouseButton","SpellslingerHexButton","HuggerMapButton","PelicanSwallowButton"})Check(AllianceCombatRules.Harmful(type,false),"Delayed lethal mark is classified as an attack");
PlayerControl target=b;AllianceVanillaTargetGuard.Prefix(ref target);Check(target==null,"Vanilla Kill button cannot retain partner as target");
a.Mods.Clear();b.Mods.Clear();a.Mods.Add(new CrewpostorModifier());
foreach(var role in new[]{"Sheriff","Imitator/Sheriff","Officer","Hunter"}){
 a.Data.Role.Name=role;Check(AllianceCombatRuntime.Blocked(a,b)&&AllianceCombatRuntime.Blocked(b,a),"Crewpostor alliance is role-independent and symmetric: "+role);
 Check(!AllianceCombatRuntime.CanTarget(kill,a,b),"Crewpostor cannot use inherited Kill on Impostor");
}
b.Mods.Add(new EgotistModifier());Check(!AllianceCombatRuntime.Blocked(a,b),"Independent Egotist is not treated as Crewpostor's allied Impostor");b.Mods.Clear();
Check(!AllianceCombatRuntime.Blocked(other,b),"Normal Crew versus Impostor remains unchanged");
var puppet=P(3,true);puppet.Data.Role=new TownOfUs.Roles.Impostor.PuppeteerRole{Controlled=a,Impostor=true};
Check(!AllianceCombatRuntime.CanTarget(kill,puppet,b),"Controlled Crewpostor cannot be forced to kill own Impostor allies");
var forced=P(4);TouMarmo.Modules.Manipulator.ManipulatorRuntime.Session=new(){Owner=a};
Check(!AllianceCombatRuntime.CanTarget(new TouMarmo.Buttons.ManipulatedKillButton(),forced,b),"Forced kill checks Manipulator's actual alliance too");
var click=new MiraAPI.Events.Mira.MiraButtonClickEvent(new TargetKill{Target=b});AllianceCombatRuntime.Click(click);Check(click.Cancelled,"Button event rejects forbidden attack before use consumption");
a.Mods.Clear();a.Mods.Add(new LoverModifier{OtherLover=b,LoverDisconnected=true});Check(!AllianceCombatRuntime.Blocked(a,b),"Disconnected former bond does not protect arbitrary reused player reference");
Check(!AllianceCombatRuntime.Blocked(null,b)&&!AllianceCombatRuntime.Blocked(a,null),"Missing/disconnected player references are safe");
for(int bits=0;bits<64;bits++){
 bool Bit(int i)=>(bits&(1<<i))!=0;
 bool expected=!Bit(0)&&(Bit(1)||Bit(2)&&(Bit(5)||Bit(3))||Bit(3)&&Bit(4));
 Check(AllianceCombatRules.Block(Bit(0),Bit(1),Bit(2),Bit(3),Bit(4),Bit(5))==expected,"All boolean combinations follow pair/alliance rule");
 Check(AllianceCombatRules.Block(Bit(0),Bit(1),Bit(2),Bit(3),Bit(4),Bit(5))==AllianceCombatRules.Block(Bit(0),Bit(1),Bit(3),Bit(2),Bit(5),Bit(4)),"Alliance rule is symmetric");
}
Console.WriteLine($"PASS {n} actual alliance runtime, button/murder guards, control exceptions and exhaustive relationship checks (API doubles)");
class Kill:CustomActionButton,TownOfUs.Buttons.IKillButton{}
class TargetKill:CustomActionButton<PlayerControl>,TownOfUs.Buttons.IKillButton{}
class SeerRevealButton:CustomActionButton{}
class ManipulateButton:CustomActionButton{}
class PuppeteerControlButton:CustomActionButton{}
public class UnityObject{public static implicit operator bool(UnityObject? v)=>v!=null;}
public class RoleBehaviour{public bool Impostor;public string Name="";}
public class PlayerData{public RoleBehaviour Role=new();}
public class PlayerControl:UnityObject{
 public static PlayerControl LocalPlayer=null!;public byte PlayerId;public PlayerData Data=new();public List<object> Mods=new();
 public bool IsImpostor()=>Data.Role.Impostor;public bool HasModifier<T>()=>Mods.OfType<T>().Any();public bool TryGetModifier<T>(out T item){item=Mods.OfType<T>().FirstOrDefault()!;return item!=null;}
 public void MurderPlayer(PlayerControl target){}
}
public class KillButton{public void SetTarget(PlayerControl target){}}
namespace MiraAPI.Modifiers{}
namespace MiraAPI.Hud{public class CustomActionButton{}public class CustomActionButton<T>:CustomActionButton{public T? Target;}}
namespace MiraAPI.Events{public class RegisterEventAttribute(int order):Attribute{}}
namespace MiraAPI.Events.Mira{public class MiraButtonClickEvent(CustomActionButton button){public CustomActionButton Button=button;public bool Cancelled;public void Cancel()=>Cancelled=true;}}
namespace MiraAPI.Events.Vanilla.Gameplay{public class BeforeMurderEvent(PlayerControl source,PlayerControl target){public PlayerControl Source=source,Target=target;public bool Cancelled,IgnoreDefense;public void Cancel()=>Cancelled=true;}}
namespace TownOfUs.Buttons{public interface IKillButton{}}
namespace TownOfUs.Modifiers.Game.Alliance{public class LoverModifier{public bool LoverDisconnected;public PlayerControl? OtherLover;}public class CrewpostorModifier{}public class EgotistModifier{}}
namespace TownOfUs.Roles.Impostor{public class PuppeteerRole:RoleBehaviour{public PlayerControl? Controlled;}}
namespace TouMarmo.Buttons{public class ManipulatedKillButton:CustomActionButton<PlayerControl>,TownOfUs.Buttons.IKillButton{}}
namespace TouMarmo.Modules.Manipulator{public class Session{public PlayerControl Owner=null!;}public static class ManipulatorRuntime{public static Session? Session;public static Session? VictimSession(PlayerControl player)=>Session;}}
namespace HarmonyLib{[AttributeUsage(AttributeTargets.Class|AttributeTargets.Method,AllowMultiple=true)]public class HarmonyPatch:Attribute{public HarmonyPatch(Type type,string method){}}public class HarmonyPrefix:Attribute{}public class HarmonyPriority(int priority):Attribute{}public static class Priority{public const int First=800;}}
