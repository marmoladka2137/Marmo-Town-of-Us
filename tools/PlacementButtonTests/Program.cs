using MiraAPI.GameOptions;
using MiraAPI.Hud;
using TouMarmo.Modules;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Impostor;
using TownOfUs.Buttons.Crewmate;
using TownOfUs.Buttons.Impostor;
using TownOfUs.Options.Roles.Crewmate;
using UnityEngine;
static class Program{
 static int checks;static void Check(bool value,string message){checks++;if(!value)throw new Exception(message);}
 static PlayerControl Fresh(RoleBehaviour role){var p=PlayerControl.LocalPlayer=new();p.Data.Role=role;p.transform.position=new(1,2,3);MeetingHud.Instance=null;ShipStatus.Instance=new();MarmoSession.InRound=true;CustomButtonManager.Buttons.Clear();SentryRole.Placed.Clear();SentryRole.Reveals=0;MinerRole.Placed.Clear();return p;}
 static void Main(){
  foreach(var mode in Enum.GetValues<SentryDeployedCamerasVisibility>())foreach(var legacyToggle in new[]{false,true}){
   var p=Fresh(new SentryRole());var options=OptionGroupSingleton<SentryOptions>.Instance;options.DeployedCamerasVisibility=mode;options.CanMoveWhilePlacingCameras.Value=legacyToggle;
   var b=new SentryPlaceCameraButton();b.ClickHandler();var uses=b.UsesLeft;
   p.transform.position=new(50,60,0);b.Tick(p);Check(b.PlacementInProgress,"Sentry keeps countdown after moving in every visibility/legacy-toggle mode");
   b.OnEffectEnd();Check(SentryRole.Placed.Count==1&&SentryRole.Placed[0].x==1&&SentryRole.Placed[0].y==2,"Sentry camera uses activation position");Check(SentryRole.Reveals==1&&!b.PlacementInProgress&&b.UsesLeft==uses,"One reveal, no duplicate spend or pending state");b.OnEffectEnd();Check(SentryRole.Placed.Count==1,"Sentry completion idempotent");
  }
  {
   var p=Fresh(new MinerRole());var b=new MinerPlaceVentButton();b.ClickHandler();p.transform.position=new(60,70,0);b.Tick(p);Check(b.SavedPos.HasValue,"Miner keeps placement after movement");b.OnEffectEnd();b.OnEffectEnd();Check(MinerRole.Placed.Count==1&&MinerRole.Placed[0].x==1&&MinerRole.Placed[0].y==2,"Miner still places once at activation position");
  }
  foreach(var abort in new[]{"meeting","death","disconnect","role","end","ship gone"})foreach(var isSentry in new[]{true,false}){
   var p=Fresh(isSentry?new SentryRole():new MinerRole());
   if(isSentry){var b=new SentryPlaceCameraButton();CustomButtonManager.Buttons.Add(b);b.ClickHandler();var uses=b.UsesLeft;Abort(abort,p);b.Tick(p);b.OnEffectEnd();Check(b.UsesLeft==uses,"Cancellation does not reset Sentry use limits");Check(SentryRole.Placed.Count==0&&!b.PlacementInProgress,"Sentry cancels on "+abort);}
   else{var b=new MinerPlaceVentButton();CustomButtonManager.Buttons.Add(b);b.ClickHandler();var uses=b.UsesLeft;Abort(abort,p);b.Tick(p);b.OnEffectEnd();Check(b.UsesLeft==uses,"Cancellation does not reset Miner use limits");Check(MinerRole.Placed.Count==0&&!b.SavedPos.HasValue,"Miner cancels on "+abort);}
  }
  var local=Fresh(new SentryRole());var pending=new SentryPlaceCameraButton();CustomButtonManager.Buttons.Add(pending);pending.ClickHandler();DelayedPlacement.Death(new(){Player=new(){AmOwner=false}});Check(pending.SavedPos.HasValue,"Other player's death does not cancel placement");DelayedPlacement.Death(new(){Player=local});Check(!pending.SavedPos.HasValue,"Local death clears saved position immediately");
  Console.WriteLine($"PASS {checks} checks against production Sentry/Miner buttons and placement lifecycle with game API doubles. No game launched.");
 }
 static void Abort(string cause,PlayerControl p){switch(cause){case "meeting":MeetingHud.Instance=new();DelayedPlacement.Meeting(new());break;case "death":p.Dead=true;DelayedPlacement.Death(new(){Player=p});break;case "disconnect":p.Data.Disconnected=true;break;case "role":p.Data.Role=new();break;case "end":MarmoSession.InRound=false;DelayedPlacement.End(new());break;case "ship gone":ShipStatus.Instance=null;break;}}
}
