using TouMarmo.Modules.Sentry;
using TouMarmo.Modules;
using TownOfUs.Roles.Crewmate;
using UnityEngine;
static class Test
{
 static int checks;
 static void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
 static PlayerControl Add(byte id,object role,float x=0)
 {
  var p=new PlayerControl{PlayerId=id,Data=new(){Role=role},position=new(x,0)};
  MarmoSession.Players[id]=p;return p;
 }
 static void Main()
 {
  var host=Add(0,new object());
  var owner=Add(1,new SentryRole());
  var a=Add(2,new object(),1);
  var b=Add(3,new object(),1);
  host.Host=true;
  PlayerControl.LocalPlayer=host;
  Time.time=10;
  PlayerCameraRuntime.Clear();
  Check(PlayerCameraRuntime.CanMount(owner,a),"Nearby live target can be mounted");
  PlayerCameraRuntime.RpcRequest(owner,2,0);
  Check(PlayerCameraRuntime.For(1).Used==1&&PlayerCameraRuntime.For(1).Cameras[0].Target==2,"Host accepts non-host Sentry mount");
  PlayerCameraRuntime.RpcRequest(owner,3,0);
  Check(PlayerCameraRuntime.For(1).Used==1,"Host enforces cooldown");
  PlayerCameraRuntime.RpcMounted(host,1,2,0);
  Check(PlayerCameraRuntime.For(1).Used==1,"Duplicate acceptance consumes one mount");
  Time.time=35;
  Check(PlayerCameraRuntime.CanMount(owner,b),"Second camera becomes ready");
  PlayerCameraRuntime.RpcRequest(owner,3,0);
  var l=PlayerCameraRuntime.For(1);
  Check(l.Used==2&&l.Cameras.Count==2,"Per round limit counts multiple targets");
  Check(!PlayerCameraRuntime.CanMount(owner,a),"Cannot mount same player twice");
  Check(!PlayerCameraRuntime.CanMount(owner,Add(4,new object(),1)),"Round budget enforced");
  foreach(float t in new[]{10f,14.999f,18f,26f,80010f})
   Check(!PlayerCameraLedger.Lost(10,t,5,3),"Signal returns at cycle boundary");
  Check(PlayerCameraLedger.Lost(10,15,5,3)&&PlayerCameraLedger.Lost(10,17.999f,5,3),"Exactly three seconds of native static");
  Check(!PlayerCameraLedger.Lost(35,40,9,2)&&PlayerCameraLedger.Lost(35,44,9,2),"Custom signal periods apply");
  Check(PlayerCameraLedger.Lost(10,39,5,3)&&!PlayerCameraLedger.Lost(35,39,5,3),"Staggered installations have independent signal phases");
  for(int i=0;i<100;i++)
   Check(PlayerCameraLedger.Lost(10,39,5,3),"Switch/reopen never changes the installation epoch");
  a.Data.IsDead=true;
  Time.time+=.21f;PlayerCameraRuntime.Tick();
  Check(l.Used==2&&l.Cameras.Count==1,"Target death removes feed without refund");
  b.Data.Disconnected=true;
  Time.time+=.21f;PlayerCameraRuntime.Tick();
  Check(l.Used==2&&l.Cameras.Count==0,"Target disconnect removes feed without refund");
  owner.Data.IsDead=true;
  Time.time+=.21f;PlayerCameraRuntime.Tick();
  owner.Data.IsDead=false;
  Check(PlayerCameraRuntime.For(1).Used==2,"Resurrection does not replenish round uses");
  PlayerCameraRuntime.Meeting(new());
  Check(l.Used==0&&l.Cameras.Count==0,"Meeting removes all feeds and closes viewer");
  PlayerCameraRuntime.Round(new(){TriggeredByIntro=false});
  Check(PlayerCameraRuntime.Remaining(owner)==25,"Meeting end sets a full cooldown");
  b.Data.Disconnected=false;
  Time.time+=25;
  PlayerCameraRuntime.RpcRequest(owner,3,0);
  Check(l.Used==0,"Stale round request cannot install camera");
  PlayerCameraRuntime.RpcRequest(owner,3,1);
  Check(l.Used==1,"Next round grants a new mounting budget");
  owner.Data.Role=new object();
  Time.time+=.21f;PlayerCameraRuntime.Tick();
  Check(PlayerCameraRuntime.For(1).Used==0,"Role loss clears previous ownership");
  PlayerCameraRuntime.Clear();
  owner.Data.Role=new SentryRole();
  // On a receiving client the host acceptance is authoritative. Its arrival
  // can be earlier than this client's last locally measured cooldown.
  MarmoSession.Host=false;
  PlayerControl.LocalPlayer=owner;
  PlayerCameraRuntime.RpcRequest(owner,2,0);
  Check(PlayerCameraRuntime.For(1).Used==0,"Non-host cannot resolve requests");
  a.Data.IsDead=false;
  PlayerCameraRuntime.RpcMounted(host,1,2,0);
  Time.time+=24.99f;
  PlayerCameraRuntime.RpcMounted(host,1,3,0);
  Check(PlayerCameraRuntime.For(1).Used==2,"Host acceptance survives network timing differences");
  PlayerCameraRuntime.Clear();
  PlayerCameraRuntime.RpcMounted(owner,1,3,0);
  Check(PlayerCameraRuntime.For(1).Used==0,"Forged acceptance from non-host rejected");
  owner.position=new(10,10);
  Check(!PlayerCameraRuntime.CanMount(owner,b),"Out of range target rejected");
  owner.position=new(0,0);FurasRuntime.Path=false;
  Check(!PlayerCameraRuntime.CanMount(owner,b),"Walls block attachment");
  FurasRuntime.Path=true;
  MeetingHud.Instance=true;
  Check(!PlayerCameraRuntime.CanMount(owner,b),"Meeting blocks attachment");
  MeetingHud.Instance=false;
  owner.inVent=true;
  Check(!PlayerCameraRuntime.CanMount(owner,b),"Vent blocks attachment");
  owner.inVent=false;
  PlayerCameraRuntime.End(new());
  Check(PlayerCameraRuntime.For(1).Cameras.Count==0,"Game end clears all camera state");
  // Render the actual viewer code against native camera/material API doubles.
  PlayerCameraRuntime.Clear();MarmoSession.Host=false;Time.time=100;
  PlayerCameraRuntime.RpcMounted(host,1,2,0);
  Time.time=125;PlayerCameraRuntime.RpcMounted(host,1,3,0);
  var shipCameras=new[]{new SurvCamera()};
  ShipStatus.Instance.AllCameras=shipCameras;
  PlayerCameraViewer.Open();
  var game=(PlanetSurveillanceMinigame)Minigame.Instance!;
  Check(game!=null&&ReferenceEquals(ShipStatus.Instance.AllCameras,shipCameras),"Native Begin restores ship security list");
  Check(game!.survCameras.Length==2,"Private viewer contains only installed player cameras");
  game.currentCamera=0;Time.time=129;
  PlayerCameraViewer.Update(game);
  Check(game.ViewPort.sharedMaterial==game.StaticMaterial&&!game.Camera.enabled&&!game.SabText.gameObject.activeSelf,"Signal loss uses native static material and stops rendering");
  game.currentCamera=1;PlayerCameraViewer.Update(game);
  Check(game.ViewPort.sharedMaterial!=game.StaticMaterial&&game.Camera.enabled,"Switching to a clear independent camera works");
  var live=game.ViewPort.sharedMaterial;
  game.currentCamera=0;PlayerCameraViewer.Update(game);
  Check(game.ViewPort.sharedMaterial==game.StaticMaterial,"Switching back cannot bypass lost signal");
  Time.time=132;PlayerCameraViewer.Update(game);
  Check(game.ViewPort.sharedMaterial==live&&game.Camera.enabled,"Feed returns automatically using the existing live material");
  a.position=new(12,21);PlayerCameraViewer.Update(game);
  Check(game.Camera.transform.position==new Vector3(12,21,8),"Feed follows the target's real current position");
  PlayerTask.Comms=true;PlayerCameraViewer.Update(game);
  Check(game.ViewPort.sharedMaterial==game.StaticMaterial,"Real Communications sabotage keeps native static");
  PlayerTask.Comms=false;Time.time=136;
  PlayerCameraViewer.Update(game);
  Check(game.Camera.enabled,"Signal recovers after Communications is repaired");
  PlayerCameraViewer.Close();
  Check(live.Destroyed&&Minigame.Instance==null,"Closing releases the owned material and native minigame");
  Time.time=137;PlayerCameraViewer.Open();
  game=(PlanetSurveillanceMinigame)Minigame.Instance!;
  PlayerCameraViewer.Update(game);
  Check(game.ViewPort.sharedMaterial==game.StaticMaterial,"Reopening viewer cannot reset a lost signal");
  PlayerCameraRuntime.Meeting(new());
  Check(Minigame.Instance==null,"Meeting closes the actual viewer");
  PlayerCameraRuntime.Round(new(){TriggeredByIntro=false});
  Time.time+=25;PlayerCameraRuntime.RpcMounted(host,1,2,1);
  PlayerCameraViewer.Open();
  a.Data.Disconnected=true;
  PlayerCameraViewer.Update((PlanetSurveillanceMinigame)Minigame.Instance!);
  Check(Minigame.Instance==null,"Target disconnect safely closes the viewer");
  Console.WriteLine($"PASS {checks} production ledger and host/client runtime checks");
 }
}
