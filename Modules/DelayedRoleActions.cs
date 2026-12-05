using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TouMarmo.Modules.Papetir;
using TouMarmo.Modules.Pelican;
using UnityEngine;
namespace TouMarmo.Modules;
// Only the host completes channels. Clients merely display the synchronized countdown.
public static class DelayedRoleActions
{
 public const byte Paper=1,Swallow=2;
 private sealed record Pending(int Serial,byte Kind,byte Target,Vector2 Start,float Ends,float Duration);
 private static readonly Dictionary<byte,Pending> pending=new();
 private static int serial;
 public static bool Active(PlayerControl p)=>p&&pending.ContainsKey(p.PlayerId);
 public static float Remaining(PlayerControl p)=>p&&pending.TryGetValue(p.PlayerId,out var x)?Mathf.Max(0,x.Ends-Time.time):0;
 public static float Duration(PlayerControl p)=>p&&pending.TryGetValue(p.PlayerId,out var x)?x.Duration:1;
 public static void Request(PlayerControl p,byte kind,byte target,float duration)
 {
  if(!MarmoSession.IsHost||Active(p)||!Valid(p,kind,target))return;
  RpcBegin(PlayerControl.LocalPlayer,p.PlayerId,++serial,kind,target,p.GetTruePosition(),Mathf.Max(0,duration));
 }
 private static bool Valid(PlayerControl p,byte kind,byte target)=>MarmoSession.InRound&&!MeetingHud.Instance&&MarmoSession.Alive(p)&&
  p.moveable&&!p.inVent&&!p.GetModifiers<TownOfUs.Modifiers.DisabledModifier>().Any(m=>!m.CanUseAbilities)&&
  (kind==Paper?PapetirRuntime.CanCreate(p):kind==Swallow&&PelicanRuntime.CanSwallow(p,MarmoSession.Player(target)));
 [MethodRpc(4601,LocalHandling=RpcLocalHandling.Before)]
 public static void RpcBegin(PlayerControl host,byte owner,int token,byte kind,byte target,Vector2 start,float duration)
 {
  if(!host||!host.IsHost()||!MarmoSession.InRound||MeetingHud.Instance||kind is not (Paper or Swallow))return;
  pending[owner]=new(token,kind,target,start,Time.time+duration,duration);
 }
 [MethodRpc(4602,LocalHandling=RpcLocalHandling.Before)]
 public static void RpcEnd(PlayerControl host,byte owner,int token)
 {if(host&&host.IsHost()&&pending.TryGetValue(owner,out var p)&&p.Serial==token)pending.Remove(owner);}
 public static void Tick()
 {
  if(!MarmoSession.IsHost)
  {
   // Visual cleanup must not depend on an owner who has died/disconnected.
   foreach(var (id,x) in pending.ToArray())
   {
    var owner=MarmoSession.Player(id);
    if(!MarmoSession.InRound||!MarmoSession.Alive(owner)||
       x.Kind==Paper&&owner!.Data.Role is not PapetirRole||x.Kind==Swallow&&owner!.Data.Role is not PelicanRole||Time.time>x.Ends+5f)pending.Remove(id);
   }
   return;
  }
  foreach(var (id,x) in pending.ToArray())
  {
   var p=MarmoSession.Player(id);
   // Both actions commit at activation: Swallow to its target, Paper to its
   // saved position. Later movement/interaction restrictions cannot undo them.
   var valid=p&&(x.Kind==Swallow?PelicanRuntime.CanFinishSwallow(p!,MarmoSession.Player(x.Target)):
    PapetirRuntime.CanFinishCreate(p!));
   if(!valid||Time.time>=x.Ends)
   {
    RpcEnd(PlayerControl.LocalPlayer,id,x.Serial);
    if(valid){if(x.Kind==Paper)PapetirRuntime.CompleteCreate(p!,x.Start);else PelicanRuntime.Complete(p!,x.Target);}
   }
  }
 }
 public static void Clear()=>pending.Clear();
 [RegisterEvent(-200000)]public static void Meeting(StartMeetingEvent e)=>Clear();
 [RegisterEvent]public static void End(GameEndEvent e)=>Clear();
 public static void Draw(MiraAPI.Hud.CustomActionButton button,PlayerControl p)
 {
  if(!Active(p)||!button.Button)return;
  var remaining=Remaining(p);
  button.Button!.SetFillUp(remaining,Mathf.Max(.01f,Duration(p)));
  button.Button.cooldownTimerText.text=remaining.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);
  button.Button.cooldownTimerText.gameObject.SetActive(true);
 }
}
