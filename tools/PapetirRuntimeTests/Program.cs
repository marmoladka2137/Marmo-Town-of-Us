using System.Reflection;
using MiraAPI.GameOptions;
using TouMarmo.Modules.Papetir;
using TownOfUs.Networking;
using Object=UnityEngine.Object;

static class Program {
 static int checks,serial;
 static PlayerControl host=null!,pap=null!,reporter=null!,appearance=null!;
 static void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
 static PlayerControl Add(byte id,object role,bool isHost=false,bool local=false){var p=new PlayerControl{PlayerId=id,Host=isHost,AmOwner=local,Data=new(){PlayerId=id,Role=role}};PlayerControl.AllPlayerControls.Add(p);return p;}
 static void Reset(int threshold=2){
  TouMarmo.Modules.ScaledGoalCompletion.Checked=null;PapetirRuntime.Reset();Object.Bodies.Clear();PlayerControl.AllPlayerControls.Clear();MarmoSession.Notices.Clear();MarmoSession.InRound=MarmoSession.IsHost=true;MeetingHud.Instance=null;FurasRuntime.Path=true;Time.time=1;serial=0;Murder.Calls=0;
  host=Add(0,new(),true);pap=Add(1,new PapetirRole());reporter=Add(2,new(),local:true);appearance=Add(3,new());PlayerControl.LocalPlayer=host;OptionGroupSingleton<PapetirOptions>.Instance=new();PapetirRuntime.Options.ReportsRequired.Value=threshold;
 }
 static DeadBody Spawn(){PapetirRuntime.RpcSpawn(host,++serial,pap.PlayerId,appearance.PlayerId,new(0,0));return Object.Bodies.Last();}
 static void Meeting(byte? reporterId=null){
  // TOU removes corpses in its priority-0 handler, before Papetir's priority-1000 handler.
  foreach(var b in Object.Bodies.ToArray())Object.Destroy(b.gameObject);
  MeetingHud.Instance=new(){reporterId=reporterId??reporter.PlayerId};
  PapetirRuntime.Meeting(new(MeetingHud.Instance));
 }
 static void LeaveMeeting(){MeetingHud.Instance=null;Time.time+=30;}
 static void Report(int id){PapetirRuntime.RpcReport(reporter,id);Check(reporter.LastReported==appearance.Data,"Host starts paper meeting with appearance, without killing model");Check(!appearance.HasDied(),"Paper appearance player stays alive");Meeting();LeaveMeeting();}
 static void Arm(int threshold=2){for(var i=1;i<=threshold;i++){Spawn();Report(i);}}
 public static void Main(){
  Reset();Object.Scans=0;
  for(int n=0;n<100;n++)Check(PapetirRuntime.InterceptReport(reporter,appearance.Data),"Ordinary report");
  Check(Object.Scans==0,"No scene scans without paper bodies");
  Spawn();Object.Scans=0;
  Check(PapetirRuntime.InterceptReport(reporter,host.Data)&&Object.Scans==0,"Unrelated paper body avoids scene scan");
  PlayerControl.LocalPlayer=reporter;
  var real=new DeadBody{ParentId=appearance.PlayerId};Object.Bodies.Add(real);real.OnClick();
  Check(reporter.NativeReports==1 && reporter.MeetingsStarted==0,"Real click cannot trigger paper with matching ID");
  Check(!PapetirRuntime.InterceptReport(reporter,appearance.Data),"Click scope cleared for next report");
  Reset();Spawn();var clicked=Object.Bodies.Single();
  clicked.Reported=true;
  Check(PapetirRuntime.InterceptReport(reporter,appearance.Data),"Reproduce old bug: native OnClick flag makes CmdReport nearest-body filter miss paper");
  clicked.Reported=false;PlayerControl.LocalPlayer=reporter;clicked.OnClick();
  Check(reporter.MeetingsStarted==1,"Native body click now reaches host before Reported flag is set");PlayerControl.LocalPlayer=host;Meeting();
  Check(PapetirRuntime.Ledger.Reports(1,2)==1,"Real OnClick entry path increments individual report count");
  LeaveMeeting();Spawn();PlayerControl.LocalPlayer=reporter;Object.Bodies.Single(b=>!b.Reported&&b).OnClick();PlayerControl.LocalPlayer=host;Meeting();
  Check(PapetirRuntime.Ledger.Due(int.MaxValue).Length==1,"Second native click arms curse from configured threshold");
  LeaveMeeting();PlayerControl.LocalPlayer=host;Meeting(0);
  Check(reporter.HasDied()&&Murder.Calls==1,"Native-click regression reaches actual meeting murder, not just counter");

  var hook=typeof(PaperReportPatch).GetCustomAttribute<HarmonyLib.HarmonyPatch>()!;
  Check(hook.Type==typeof(PlayerControl)&&hook.Name==nameof(PlayerControl.CmdReportDeadBody),"Paper intercept is installed on reporting client's command, not receive method");
  Reset();var body=Spawn();Check(!PaperReportPatch.Prefix(reporter,appearance.Data),"Client command intercepts paper body");Check(reporter.MeetingsStarted==1,"Paper command routes into host-validated report");Meeting();Check(PapetirRuntime.Ledger.Reports(1,2)==1,"Accepted paper report counted even after body cleanup");
  Reset();Spawn();reporter.AmOwner=false;PapetirRuntime.RpcReport(reporter,1);Check(reporter.MeetingsStarted==1,"Host accepts remote reporter; it need not own that player");Meeting();Check(PapetirRuntime.Ledger.Reports(1,2)==1,"Remote report counted");
  foreach(var threshold in new[]{1,2,3,30}){
   Reset(threshold);Arm(threshold);Check(PapetirRuntime.Ledger.Reports(1,2)==threshold,"All reports retained across meetings");Check(PapetirRuntime.Ledger.Due(int.MaxValue).Single()==((byte)1,(byte)2),"Threshold arms correct victim");Check(!reporter.HasDied()&&Murder.Calls==0,"Never dies in meeting that triggers curse");
   PlayerControl.LocalPlayer=reporter;PapetirRuntime.RpcReported(host,threshold,1,2,threshold);Check(MarmoSession.Notices.Count==0,"Duplicate confirmation never notifies twice");
   PlayerControl.LocalPlayer=host;LeaveMeeting();Meeting(0);Check(reporter.HasDied()&&Murder.Calls==1&&Murder.LastCause=="PaperCurse","Next meeting executes curse exactly once");Check(PapetirRuntime.Ledger.Victims(1)==1,"Confirmed death credits Papetir");
   Check(TouMarmo.Modules.ScaledGoalCompletion.Checked == ((byte)1, 1),
       "Host evaluates the remote Papetir goal after the victim is credited");PapetirRuntime.Meeting(new(MeetingHud.Instance!));Check(Murder.Calls==1,"Repeated event cannot repeat death");
  }
  Reset();PlayerControl.LocalPlayer=reporter;MarmoSession.IsHost=false;
  PapetirRuntime.RpcReported(host,1,1,2,1);Check(MarmoSession.Notices.Count==0,"First replicated report has no warning");
  PapetirRuntime.RpcReported(host,2,1,2,2);Check(MarmoSession.Notices.Single().StartsWith("You are cursed!"),"Reporter gets warning at threshold from host confirmation");
  PapetirRuntime.RpcReported(host,2,1,2,2);Check(MarmoSession.Notices.Count==1,"Duplicate host confirmation never repeats warning");
  foreach(var cancel in new[]{"death","leave","role"}){
   Reset();Arm();if(cancel=="death"){pap.Data.IsDead=true;PapetirRuntime.Death(new(pap));}else if(cancel=="leave"){pap.Data.Disconnected=true;PapetirRuntime.Leave(new());}else pap.Data.Role=new object();
   Meeting(0);Check(!reporter.HasDied()&&Murder.Calls==0,"Owner "+cancel+" prevents curse death");
  }
  Reset();PlayerControl.LocalPlayer=reporter;MarmoSession.IsHost=false;PapetirRuntime.RpcReported(host,1,1,2,1);PapetirRuntime.RpcReported(host,2,1,2,2);pap.Data.IsDead=true;PapetirRuntime.Death(new(pap));Check(MarmoSession.Notices.Last().Contains("lifted"),"Reporter sees curse cancellation");
  Reset();Spawn();PapetirRuntime.RpcReport(reporter,1);PapetirRuntime.RpcReport(reporter,1);Check(reporter.MeetingsStarted==1,"Duplicate report starts one meeting");Meeting();Check(PapetirRuntime.Ledger.Reports(1,2)==1,"Duplicate report counted once");
  foreach(var invalid in new[]{"far","vent","dead","wall","nonhost","ownerdead","meeting","unknown"}){
   Reset();Spawn();switch(invalid){case "far":reporter.Position=new(10,0);break;case "vent":reporter.inVent=true;break;case "dead":reporter.Data.IsDead=true;break;case "wall":FurasRuntime.Path=false;break;case "nonhost":MarmoSession.IsHost=false;break;case "ownerdead":pap.Data.IsDead=true;break;case "meeting":MeetingHud.Instance=new();break;}
   PapetirRuntime.RpcReport(reporter,invalid=="unknown"?900:1);Check(reporter.MeetingsStarted==0,"Reject invalid report: "+invalid);
  }
  Reset();var first=Spawn();Spawn();MeetingRoomManager.Instance=null!;
  PapetirRuntime.RpcReport(reporter,1);Check(!first.Reported && reporter.MeetingsStarted==0,"No room leaves paper untouched");
  MeetingRoomManager.Instance=new();PapetirRuntime.RpcReport(reporter,1);PapetirRuntime.RpcReport(reporter,2);
  Check(reporter.MeetingsStarted==1,"Two different reports in flight start one meeting");
  reporter.Data.Disconnected=true;Meeting();Check(PapetirRuntime.Ledger.Reports(1,2)==0,"Disconnect before meeting cannot earn progress");
  Reset();Check(PaperReportPatch.Prefix(reporter,null),"Emergency passes through");Check(PaperReportPatch.Prefix(reporter,appearance.Data),"Ordinary report passes through");
  Reset();Spawn();PapetirRuntime.RpcReport(reporter,1);Meeting(0);Check(PapetirRuntime.Ledger.Reports(1,2)==0,"Unrelated meeting cannot confirm a report");
  Reset();Spawn();PapetirRuntime.RpcReport(reporter,1);Meeting();LeaveMeeting();Spawn();var other=Add(4,new(),local:true);PapetirRuntime.RpcReport(other,2);Meeting(4);Check(PapetirRuntime.Ledger.Reports(1,2)==1&&PapetirRuntime.Ledger.Reports(1,4)==1&&PapetirRuntime.Ledger.Due(100).Length==0,"Different reporters cannot pool their reports");
  Reset();Arm();PapetirRuntime.Reset();Meeting(0);Check(Murder.Calls==0&&!reporter.HasDied(),"Round reset cancels outstanding curse");
  Console.WriteLine($"PASS {checks} production Papetir report/meeting/curse/death/credit checks with game API doubles. RPC weaving, Unity and live multiplayer not executed.");
 }
}
