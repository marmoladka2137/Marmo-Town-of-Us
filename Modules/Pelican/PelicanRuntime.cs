using HarmonyLib;
using MiraAPI.Networking;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Networking;
using UnityEngine;
namespace TouMarmo.Modules.Pelican;
public static class PelicanRuntime
{
 private static readonly Dictionary<byte,SwallowLedger> ledgers=new();
 private static readonly Dictionary<byte,float> ready=new();
    public static void ReduceCooldown(byte player, float seconds)
    {
        if (ready.TryGetValue(player, out var end) && end > Time.time)
            ready[player] = Math.Max(Time.time, end - Math.Max(0, seconds));
    }
 public static PelicanOptions Options=>OptionGroupSingleton<PelicanOptions>.Instance;
 public static int Required=>DynamicRequirements.Effective(Options.RequiredSwallows.Value);
 private static SwallowLedger For(byte owner){if(!ledgers.TryGetValue(owner,out var l))ledgers[owner]=l=new();return l;}
 public static bool Marked(byte owner,byte target)=>ledgers.TryGetValue(owner,out var ledger)&&ledger.Contains(target);
 public static int Count(byte owner)=>ledgers.TryGetValue(owner,out var l)?l.Count:0;
 public static float Remaining(PlayerControl p)=>Mathf.Max(0,ready.GetValueOrDefault(p.PlayerId)-Time.time);
 // Target acquisition uses the ordinary game kill distance, not a role setting.
 public static float TargetRange=>TouMarmo.Modules.Manipulator.ManipulatorRuntime.Range;
 public static bool CanFinishSwallow(PlayerControl p,PlayerControl? target)=>MarmoSession.InRound&&!MeetingHud.Instance&&
  MarmoSession.Alive(p)&&p.Data.Role is PelicanRole&&MarmoSession.Alive(target)&&target!=p&&!AllianceCombatRuntime.Blocked(p,target)&&!For(p.PlayerId).Contains(target!.PlayerId);
 public static bool CanSwallow(PlayerControl p,PlayerControl? target)=>CanFinishSwallow(p,target)&&p.moveable&&!p.inVent&&Remaining(p)<=0&&
  !target!.inVent&&Vector2.Distance(p.GetTruePosition(),target.GetTruePosition())<=TargetRange&&FurasRuntime.ClearPath(p.GetTruePosition(),target.GetTruePosition());
 public static void ResetCooldown(PlayerControl p)=>ready[p.PlayerId]=Time.time+Options.SwallowCooldown.Value;
 public static void Remove(byte owner)=>ledgers.Remove(owner);
 public static void Clear(){ledgers.Clear();ready.Clear();}
 public static float Speed(PlayerControl p)
 {
  if(!MarmoSession.Alive(p))return 1;
  foreach(var (owner,l) in ledgers)if(l.Contains(p.PlayerId)&&MarmoSession.Alive(MarmoSession.Player(owner)))return Options.SwallowedSpeed.Value;
  return 1;
 }
 public static void Tick()
 {
  foreach(var owner in ledgers.Keys.ToArray())
   if(!MarmoSession.Alive(MarmoSession.Player(owner)) || MarmoSession.Player(owner)!.Data.Role is not PelicanRole) Remove(owner);
 }
 [MethodRpc(4600,LocalHandling=RpcLocalHandling.Before)]
 public static void RpcRequest(PlayerControl p,byte target)
 {if(MarmoSession.IsHost&&CanSwallow(p,MarmoSession.Player(target)))DelayedRoleActions.Request(p,DelayedRoleActions.Swallow,target,Options.SwallowDelay.Value);}
 public static void Complete(PlayerControl p,byte target)
 {if(CanFinishSwallow(p,MarmoSession.Player(target)))RpcSwallowed(PlayerControl.LocalPlayer,p.PlayerId,target);}
 [MethodRpc(4604,LocalHandling=RpcLocalHandling.Before)]
 public static void RpcSwallowed(PlayerControl host,byte owner,byte target)
 {
  var p=MarmoSession.Player(owner);
  if(!host||!host.IsHost()||!MarmoSession.InRound||MeetingHud.Instance||!MarmoSession.Alive(p)||p!.Data.Role is not PelicanRole)return;
  if(For(owner).Add(target)){ EchoRuntime.Record(p,MarmoSession.Player(target)); ResetCooldown(p); }
 }
 [RegisterEvent(-100000)] public static void Meeting(StartMeetingEvent e)
 {
  // Snapshot before executing any death callbacks; each owner resolves independently.
  if(!MarmoSession.IsHost){ledgers.Clear();return;}
  var batches=ledgers.Select(k=>(owner:MarmoSession.Player(k.Key),ledger:k.Value))
   .Where(b=>MarmoSession.Alive(b.owner)&&b.owner!.Data.Role is PelicanRole)
   .Select(b=>(owner:b.owner!,victims:b.ledger.Resolve(true,Required))).ToArray();
  ledgers.Clear();
  foreach(var batch in batches)
  {
   // Qualification was captured at meeting start, before another batch can kill
   // or transform this owner (e.g. an inherited second Pelican).
   var owner=batch.owner;
   if(!owner)continue;
   foreach(var id in batch.victims)
   {var victim=MarmoSession.Player(id);if(MarmoSession.Alive(victim))owner.RpcSpecialMurder(victim!,MeetingCheck.Ignore,isIndirect:true,
     ignoreShield:true,resetKillTimer:false,createDeadBody:false,teleportMurderer:false,showKillAnim:false,causeOfDeath:"Swallowed");}
  }
 }
 [RegisterEvent] public static void End(GameEndEvent e)=>Clear();
}
[HarmonyPatch(typeof(LogicOptions),nameof(LogicOptions.GetPlayerSpeedMod))]
public static class PelicanSpeedPatch
{
 [HarmonyPostfix,HarmonyPriority(Priority.Last)]public static void Postfix(PlayerControl pc,ref float __result)
 {if(pc)__result*=PelicanRuntime.Speed(pc);}
}
