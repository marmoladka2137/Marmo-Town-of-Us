using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using TownOfUs.Events.TouEvents;
using UnityEngine;
namespace TouMarmo.Events;
public static class MarmoMeetingCooldowns
{
 // MiraAPI 0.6 executes handlers in ascending priority order. Run last.
 // Do not call Reset/SetUses:
 // those can replenish a spent ability or clear the role's progress.
 [RegisterEvent(1000000)] public static void Round(RoundStartEvent e)
 {
  if(e.TriggeredByIntro)return;
  foreach(var p in PlayerControl.AllPlayerControls)
  {
   if(!p||!p.Data||!p.Data.Role)continue;
   var now=Time.time;
   switch(p.Data.Role)
   {
    case BanditRole:BanditRuntime.For(p).ReadyAt=now+BanditRuntime.Options.Cooldown.Value;break;
    case DoctorRole:DoctorRuntime.For(p).ReadyAt=now+DoctorRuntime.Options.Cooldown.Value;break;
    case ExorcistRole:
     ExorcistRuntime.For(p).ReadyAt=now+ExorcistRuntime.Options.PrayerCooldown.Value;
     ExorcistRuntime.For(p).DragReadyAt=now+CustomButtonSingleton<ExorcistDragDropButton>.Instance.Cooldown;break;
    case FurasRole:
     var fox=FurasRuntime.For(p);fox.ReadyAt=now+FurasRuntime.Options.ControlCooldown.Value;
     fox.PlaceReadyAt=now+FurasRuntime.Options.PlaceCooldown.Value;fox.KillReadyAt=now+FurasRuntime.Options.KillCooldown.Value;break;
    case NecromancerRole:
     var corpse=NecromancerRuntime.For(p);corpse.ReadyAt=now+NecromancerRuntime.Options.Cooldown.Value;
     corpse.KillAt=now+NecromancerRuntime.Options.KillCooldown.Value;break;
    case SweetsRole:SweetsRuntime.For(p).ReadyAt=now+SweetsRuntime.Options.FlowerCooldown.Value;break;
    case GravediggerRole:TouMarmo.Modules.Gravedigger.GravediggerRuntime.For(p).ReadyAt=now+TouMarmo.Modules.Gravedigger.GravediggerRuntime.Options.BuryCooldown.Value;break;
    case PapetirRole:TouMarmo.Modules.Papetir.PapetirRuntime.ResetCooldown(p);break;
    case PelicanRole:TouMarmo.Modules.Pelican.PelicanRuntime.ResetCooldown(p);break;
    case ManipulatorRole:TouMarmo.Modules.Manipulator.ManipulatorRuntime.ResetCooldown(p);break;
    case TownOfUs.Roles.Crewmate.PlumberRole:TownOfUs.Modules.Plumber.PlumberNailRuntime.ResetCooldown(p);break;
   }
  }
  var local=PlayerControl.LocalPlayer;
  if(!local||!local.Data||!local.Data.Role)return;
  if(local.Data.Role.GetType().Namespace=="TouMarmo.Roles"&&local.Data.Role.CanUseKillButton)local.SetKillTimer(local.GetKillCooldown());
  foreach(var button in CustomButtonManager.Buttons)
   if(button.Enabled(local.Data.Role)&&(button.GetType().Namespace=="TouMarmo.Buttons"||button is TownOfUs.Buttons.Crewmate.PlumberNailButton))
   {button.EffectActive=false;button.SetTimer(button.Cooldown);}
 }
}
