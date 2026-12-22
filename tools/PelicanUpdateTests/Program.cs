using UnityEngine;
using TouMarmo.Modules.Pelican;
using TouMarmo.Modules.Papetir;
using TouMarmo.Modules.Cosmetics;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Hud;
using CorsacCosmetics.Components;
class Tests {
 static int checks;
 static void Check(bool b,string reason){checks++;if(!b)throw new Exception(reason);}
 static PlayerControl Add(byte id,RoleBehaviour? role=null,bool host=false){var p=new PlayerControl{PlayerId=id,Host=host};p.Data.Role=role??new();PlayerControl.AllPlayerControls.Add(p);return p;}
 static PlayerControl Fresh(RoleBehaviour role){PlayerControl.AllPlayerControls.Clear();PelicanRuntime.Clear();DelayedRoleActions.Clear();TownOfUs.Networking.Network.Kills.Clear();PapetirRuntime.Ready.Clear();PapetirRuntime.Created=0;MarmoSession.IsHost=true;MarmoSession.InRound=true;MeetingHud.Instance=null;Time.time=Time.unscaledTime=100;FurasRuntime.Path=true;var p=Add(1,role,true);PlayerControl.LocalPlayer=p;PelicanRuntime.Options.RequiredSwallows.Value=4;PelicanRuntime.Options.ReduceBelowFive.Value=false;return p;}
 static void Tick(float time){Time.time=Time.unscaledTime=time;DelayedRoleActions.Tick();PelicanRuntime.Tick();}
 static void Main(){
  for(var required=1;required<=30;required++)for(var count=0;count<=30;count++){
   var ledger=new SwallowLedger();for(byte id=1;id<=count;id++){Check(ledger.Add(id),"Unique swallow");Check(!ledger.Add(id),"Duplicate swallow never counts");}
   Check(ledger.Count==count,"Exact progress retained");Check(ledger.Resolve(true,required).Length==(count>=required?count:0),"Exact configured threshold, no alive scaling");Check(ledger.Resolve(false,required).Length==0,"Dead Pelican cannot execute batch");ledger.Clear();Check(ledger.Count==0,"New round empty");
  }
  // Both HUD and meeting resolver read the same live effective requirement.
  foreach(var enabled in new[]{false,true})foreach(var population in new[]{3,4,5,10}){
   var pelican=Fresh(new PelicanRole());for(byte i=2;i<=population;i++)Add(i);
   PelicanRuntime.Options.ReduceBelowFive.Value=enabled;
   var required=Math.Max(1,Math.Min(4,population-2));
   Check(PelicanRuntime.Required==required,"Automatic threshold follows population regardless of old toggle");
   var progress=Math.Min(required,population-1);
   for(byte i=2;i<2+progress;i++)PelicanRuntime.RpcSwallowed(pelican,1,i);
   var timer=PelicanRuntime.Remaining(pelican);
   Check(PelicanRuntime.Count(1)==progress&&timer==25,"Changing requirement never changes progress or cooldown");
   MeetingHud.Instance=new();PelicanRuntime.Meeting(new());
   Check(TownOfUs.Networking.Network.Kills.Count==(progress>=required?progress:0),"Meeting executes using the displayed effective threshold");
  }
  var dynamicOwner=Fresh(new PelicanRole());for(byte i=2;i<=5;i++)Add(i);
  PelicanRuntime.Options.ReduceBelowFive.Value=true;
  PelicanRuntime.RpcSwallowed(dynamicOwner,1,2);PelicanRuntime.RpcSwallowed(dynamicOwner,1,3);
  Check(PelicanRuntime.Required==3,"At five alive reserve one unmarked player");
  PlayerControl.AllPlayerControls.Single(p=>p.PlayerId==5).Dead=true;
  Check(PelicanRuntime.Required==2&&PelicanRuntime.Count(1)==2,"Death dynamically qualifies saved progress");
  MeetingHud.Instance=new();PelicanRuntime.Meeting(new());Check(TownOfUs.Networking.Network.Kills.Count==2,"Saved swallows really execute after requirement drops");
  // Exercise real RPC entry points, host validation, delayed channel and meeting resolver.
  var owner=Fresh(new PelicanRole());var a=Add(2);for(byte i=3;i<=6;i++)Add(i);PelicanRuntime.RpcRequest(owner,a.PlayerId);
  Check(DelayedRoleActions.Active(owner)&&PelicanRuntime.Count(1)==0,"Request starts channel without immediate credit");
  Tick(102);Check(PelicanRuntime.Count(1)==0&&Math.Abs(DelayedRoleActions.Remaining(owner)-1)<.01,"Countdown before deadline");
  PelicanRuntime.RpcRequest(owner,a.PlayerId);Tick(103);Check(PelicanRuntime.Count(1)==1&&!DelayedRoleActions.Active(owner),"Repeated request cannot restart or duplicate active channel");
  Check(Math.Abs(PelicanRuntime.Speed(a)-.85)<.001&&a.moveable&&!a.Dead,"Swallowed victim remains movable/alive, slow only");
  PelicanRuntime.RpcRequest(owner,a.PlayerId);Tick(140);Check(PelicanRuntime.Count(1)==1,"Already swallowed target cannot count again");
  PelicanRuntime.Meeting(new());Check(TownOfUs.Networking.Network.Kills.Count==0&&PelicanRuntime.Count(1)==0&&PelicanRuntime.Speed(a)==1,"1/4 meeting saves victim and clears progress/slow");
  foreach(int n in new[]{3,4,5}){
   owner=Fresh(new PelicanRole());for(byte i=2;i<2+n;i++){var victim=Add(i);PelicanRuntime.RpcSwallowed(owner,1,i);}for(byte i=(byte)(n+2);i<=6;i++)Add(i);
   MeetingHud.Instance=new();MarmoSession.InRound=false;PelicanRuntime.Meeting(new());
   Check(TownOfUs.Networking.Network.Kills.Count==(n>=4?n:0),$"Meeting {n}/4 resolves exact batch");
   PelicanRuntime.Meeting(new());Check(TownOfUs.Networking.Network.Kills.Count==(n>=4?n:0),"Duplicate meeting does not repeat kills");
   Check(PlayerControl.AllPlayerControls.All(p=>PelicanRuntime.Speed(p)==1),"No meeting slowdown remains");
  }
  owner=Fresh(new PelicanRole());a=Add(2);PelicanRuntime.RpcSwallowed(owner,1,2);owner.Dead=true;Check(PelicanRuntime.Speed(a)==1,"Death releases slow immediately");PelicanRuntime.Tick();Check(PelicanRuntime.Count(1)==0,"Death releases ledger");
  owner=Fresh(new PelicanRole());a=Add(2);PelicanRuntime.RpcSwallowed(owner,1,2);owner.Data.Disconnected=true;PelicanRuntime.Tick();Check(PelicanRuntime.Count(1)==0&&PelicanRuntime.Speed(a)==1,"Disconnect frees victims");
  foreach(var abort in new[]{"meeting","death","disconnect","role","target death"}){
   owner=Fresh(new PelicanRole());a=Add(2);PelicanRuntime.RpcRequest(owner,2);Check(DelayedRoleActions.Active(owner),"Channel starts: "+abort);
   switch(abort){case "meeting":MeetingHud.Instance=new();MarmoSession.InRound=false;DelayedRoleActions.Meeting(new());break;case "death":owner.Dead=true;break;case "disconnect":owner.Data.Disconnected=true;break;case "move":owner.Position=new(1,0);break;case "wall":FurasRuntime.Path=false;break;case "vent":owner.inVent=true;break;case "disable":owner.Disabled.Add(new(){CanUseAbilities=false});break;case "role":owner.Data.Role=new();break;case "target death":a.Dead=true;break;case "target range":a.Position=new(5,0);break;}
   Tick(110);Check(!DelayedRoleActions.Active(owner)&&PelicanRuntime.Count(1)==0,"Channel cancels with no effect: "+abort);
  }
  // The selection is committed: later distance, movement, vents or disabled
  // interactions must not cancel a swallow or a committed Paper placement.
  foreach(var travel in new[]{"owner moves","target moves","wall","owner vent","target vent","owner disabled","owner immobile"}){
   owner=Fresh(new PelicanRole());a=Add(2);PelicanRuntime.RpcRequest(owner,2);
   switch(travel){case "owner moves":owner.Position=new(100,0);break;case "target moves":a.Position=new(100,0);break;case "wall":FurasRuntime.Path=false;break;case "owner vent":owner.inVent=true;break;case "target vent":a.inVent=true;break;case "owner disabled":owner.Disabled.Add(new(){CanUseAbilities=false});break;case "owner immobile":owner.moveable=false;break;}
   Tick(102);Check(PelicanRuntime.Count(1)==0&&DelayedRoleActions.Active(owner),"Delay remains pending after "+travel);
   Tick(103);Check(PelicanRuntime.Count(1)==1&&!DelayedRoleActions.Active(owner),"Committed swallow completes after "+travel);
   Check(Math.Abs(PelicanRuntime.Speed(a)-.85)<.001,"Selected player receives the slow after "+travel);
  }
  owner=Fresh(new PelicanRole());a=Add(2);a.Position=new(100,0);PelicanRuntime.RpcRequest(owner,2);Check(!DelayedRoleActions.Active(owner),"Initial target still uses normal game interaction distance");
  foreach(var travel in new[]{"move","vent","immobile","disabled","wall"}){
   owner=Fresh(new PapetirRole());owner.Position=new(3,4);DelayedRoleActions.Request(owner,DelayedRoleActions.Paper,255,3);
   switch(travel){case "move":owner.Position=new(50,60);break;case "vent":owner.inVent=true;break;case "immobile":owner.moveable=false;break;case "disabled":owner.Disabled.Add(new(){CanUseAbilities=false});break;case "wall":FurasRuntime.Path=false;break;}
   Tick(102);Check(PapetirRuntime.Created==0&&DelayedRoleActions.Active(owner),"Paper waits for its deadline after "+travel);
   Tick(103);Tick(104);Check(PapetirRuntime.Created==1&&!DelayedRoleActions.Active(owner),"Paper completes exactly once after "+travel);
   Check(PapetirRuntime.SpawnPosition.x==3&&PapetirRuntime.SpawnPosition.y==4,"Paper uses original activation position after "+travel);
  }
  foreach(var abort in new[]{"death","disconnect","role","meeting","end"}){
   owner=Fresh(new PapetirRole());DelayedRoleActions.Request(owner,DelayedRoleActions.Paper,255,3);
   switch(abort){case "death":owner.Dead=true;break;case "disconnect":owner.Data.Disconnected=true;break;case "role":owner.Data.Role=new();break;case "meeting":MeetingHud.Instance=new();break;case "end":MarmoSession.InRound=false;break;}
   Tick(103);Check(PapetirRuntime.Created==0&&!DelayedRoleActions.Active(owner),"Paper cancels safely after "+abort);
  }
  foreach(var invalid in new[]{"vent","immobile","disabled"}){
   owner=Fresh(new PapetirRole());switch(invalid){case "vent":owner.inVent=true;break;case "immobile":owner.moveable=false;break;case "disabled":owner.Disabled.Add(new(){CanUseAbilities=false});break;}
   DelayedRoleActions.Request(owner,DelayedRoleActions.Paper,255,3);Check(!DelayedRoleActions.Active(owner),"Initial Paper interaction still rejects "+invalid);
  }
  foreach(var kind in new[]{DelayedRoleActions.TuneUp,DelayedRoleActions.Loan,DelayedRoleActions.StealVote})
  {
   foreach(var cancel in new[]{false,true})
   {
    RoleBehaviour role=kind==DelayedRoleActions.TuneUp?new MechanicRole():kind==DelayedRoleActions.Loan?new LoanSharkRole():new DictatorRole();
    owner=Fresh(role);a=Add(2);SupportRoleRuntime.Completed=0;DictatorRuntime.Completed=0;
    DelayedRoleActions.Request(owner,kind,2,3);
    Check(DelayedRoleActions.Active(owner),"Targeted channel starts");
    owner.Position=new(50,60);a.Position=new(-50,-60);
    Tick(102);Check(SupportRoleRuntime.Completed+DictatorRuntime.Completed==0,"Targeted channel waits despite movement");
    if(cancel)a.Dead=true;
    Tick(103);Tick(104);
    Check(SupportRoleRuntime.Completed+DictatorRuntime.Completed==(cancel?0:1),"Targeted action completes once or cancels on target death");
    Check(!DelayedRoleActions.Active(owner),"Targeted channel ends");
   }
  }
  owner=Fresh(new PelicanRole());a=Add(2);MarmoSession.IsHost=false;PelicanRuntime.RpcRequest(owner,2);Check(!DelayedRoleActions.Active(owner),"Client cannot complete host request");
  DelayedRoleActions.RpcBegin(a,1,50,DelayedRoleActions.Swallow,2,new(),0);Check(!DelayedRoleActions.Active(owner),"Nonhost cannot forge begin");
  PelicanRuntime.RpcSwallowed(a,1,2);Check(PelicanRuntime.Count(1)==0,"Nonhost cannot forge swallow");
  DelayedRoleActions.RpcBegin(owner,1,51,DelayedRoleActions.Swallow,2,new(),3);Check(DelayedRoleActions.Active(owner),"Client displays host begin");
  DelayedRoleActions.RpcEnd(owner,1,50);Check(DelayedRoleActions.Active(owner),"Old cancel cannot cancel newer channel");
  DelayedRoleActions.RpcEnd(a,1,51);Check(DelayedRoleActions.Active(owner),"Nonhost cancel ignored");
  Tick(200);Check(PelicanRuntime.Count(1)==0,"Client clock cannot execute effect");DelayedRoleActions.End(new());Check(!DelayedRoleActions.Active(owner),"Game end clears pending");
  owner=Fresh(new PapetirRole());DelayedRoleActions.Request(owner,DelayedRoleActions.Paper,255,3);Tick(102);Check(PapetirRuntime.Created==0,"Paper not instant");Tick(103);Tick(104);Check(PapetirRuntime.Created==1,"Paper completes exactly once");
  owner=Fresh(new PapetirRole());DelayedRoleActions.Request(owner,DelayedRoleActions.Paper,255,3);DelayedRoleActions.Meeting(new());Tick(200);Check(PapetirRuntime.Created==0,"Meeting abort does not create paper/spend use");
  owner=Fresh(new PapetirRole());DelayedRoleActions.Request(owner,DelayedRoleActions.Paper,255,0);Tick(100);Check(PapetirRuntime.Created==1,"Zero delay is supported");
  owner=Fresh(new PelicanRole());var other=Add(2,new PelicanRole());a=Add(3);PelicanRuntime.Options.RequiredSwallows.Value=1;
  PelicanRuntime.RpcSwallowed(owner,1,2);PelicanRuntime.RpcSwallowed(owner,2,3);PelicanRuntime.Meeting(new());
  Check(TownOfUs.Networking.Network.Kills.Count==2,"All owners qualified at meeting start resolve even when a batch kills another owner");
  owner=Fresh(new PelicanRole());a=Add(2);MarmoSession.IsHost=false;DelayedRoleActions.RpcBegin(owner,1,80,DelayedRoleActions.Swallow,2,new(),3);owner.Dead=true;DelayedRoleActions.Tick();Check(!DelayedRoleActions.Active(owner),"Client clears a dead owner's countdown without waiting for an RPC");
  // Full runtime deadline reset and local HUD reset without resetting uses/progress.
  var roles=new RoleBehaviour[]{new BanditRole(),new DoctorRole(),new ExorcistRole(),new FurasRole(),new NecromancerRole(),new SweetsRole(),new GravediggerRole(),new PapetirRole(),new PelicanRole(),new ManipulatorRole(),new TownOfUs.Roles.Crewmate.PlumberRole(),new ComposterRole()};
  foreach(var role in roles){
   owner=Fresh(role);var button=new TouMarmo.Buttons.TestButton{ForRole=role,UsesLeft=1,Timer=2,Cooldown=20};CustomButtonManager.Buttons.Clear();CustomButtonManager.Buttons.Add(button);
   TouMarmo.Events.MarmoMeetingCooldowns.Round(new(){TriggeredByIntro=true});Check(button.Timer==2,"Intro keeps original initial cooldown");
   TouMarmo.Events.MarmoMeetingCooldowns.Round(new());Check(button.Timer==20&&!button.EffectActive&&button.UsesLeft==1,"Meeting sets full HUD cooldown and preserves uses: "+role.GetType().Name);
   switch(role){case BanditRole:Check(BanditRuntime.For(owner).ReadyAt==121&&BanditRuntime.For(owner).Progress==7,"Bandit ready only");break;case DoctorRole:Check(DoctorRuntime.For(owner).ReadyAt==121,"Doctor ready");break;case ExorcistRole:Check(ExorcistRuntime.For(owner).ReadyAt==123&&ExorcistRuntime.For(owner).DragReadyAt==118,"Prayer/drag both reset");break;case FurasRole:Check(FurasRuntime.For(owner).ReadyAt==124&&FurasRuntime.For(owner).PlaceReadyAt==126&&FurasRuntime.For(owner).KillReadyAt==127,"Furas all three reset");break;case NecromancerRole:Check(NecromancerRuntime.For(owner).ReadyAt==121&&NecromancerRuntime.For(owner).KillAt==127,"Necro control+kill reset");break;case SweetsRole:Check(SweetsRuntime.For(owner).ReadyAt==129,"Flower and Pollinate shared timer reset");break;case GravediggerRole:Check(TouMarmo.Modules.Gravedigger.GravediggerRuntime.For(owner).ReadyAt==131,"Bury reset");break;case PapetirRole:Check(PapetirRuntime.Ready[1]==134,"Paper runtime reset");break;case PelicanRole:Check(PelicanRuntime.Remaining(owner)==25,"Swallow reset");break;case ManipulatorRole:Check(TouMarmo.Modules.Manipulator.ManipulatorRuntime.Ready[1]==132,"Manipulator reset");break;case TownOfUs.Roles.Crewmate.PlumberRole:Check(TownOfUs.Modules.Plumber.PlumberNailRuntime.Ready[1]==133,"Nail reset");break;}
  }
  // MiraAPI 0.6 inserts wrappers using Priority.CompareTo and invokes forward.
  int Priority(Type type,string method)=>(int)type.GetMethod(method)!.GetCustomAttributes(typeof(MiraAPI.Events.RegisterEventAttribute),false).Cast<MiraAPI.Events.RegisterEventAttribute>().Single().Priority;
  var cancelPriority=Priority(typeof(DelayedRoleActions),"Meeting");var swallowPriority=Priority(typeof(PelicanRuntime),"Meeting");var cooldownPriority=Priority(typeof(TouMarmo.Events.MarmoMeetingCooldowns),"Round");
  Check(cancelPriority<swallowPriority&&swallowPriority<1000&&cooldownPriority>100000,"Actual MiraAPI ascending event priority order respected");
  owner=Fresh(new PelicanRole());for(byte id=2;id<=5;id++){Add(id);PelicanRuntime.RpcSwallowed(owner,1,id);}
  var startHandlers=new (int priority,Action run)[]{(cancelPriority,()=>DelayedRoleActions.Meeting(new())),(swallowPriority,()=>PelicanRuntime.Meeting(new())),(1000,()=>owner.Dead=true)};
  foreach(var handler in startHandlers.OrderBy(h=>h.priority))handler.run();
  Check(TownOfUs.Networking.Network.Kills.Count==4,"A different role's meeting death cannot retroactively invalidate qualified swallows");
  owner=Fresh(new ComposterRole());var lateButton=new TouMarmo.Buttons.TestButton{ForRole=owner.Data.Role,Cooldown=30,Timer=1};CustomButtonManager.Buttons.Clear();CustomButtonManager.Buttons.Add(lateButton);
  var roundHandlers=new (int priority,Action run)[]{(1000,()=>lateButton.Timer=0),(cooldownPriority,()=>TouMarmo.Events.MarmoMeetingCooldowns.Round(new()))};
  foreach(var handler in roundHandlers.OrderBy(h=>h.priority))handler.run();Check(lateButton.Timer==30,"Native role reset runs before final full cooldown");
  foreach(int originalMax in new[]{0,1,5,12}){
   var pagination=new InventoryTabPaginationBehaviour();var max=originalMax;Func<string> title=()=>$"Hats ({pagination.CurrentTab+1} / {originalMax+1})";
   MtouHeadWardrobe.Setup(pagination,new HatsTab(),ref max,ref title);Check(max==originalMax+1,"Append exactly one MTOU page");
   for(int page=0;page<=max;page++){
    pagination.CurrentTab=page;Check(title().EndsWith($"({page+1} / {max+1})"),"Native page numbering correct");
    bool result=false;var runOriginal=MtouHeadWardrobe.Filter("mtou.head01",ref result);Check(!runOriginal&&result==(page==max),"Own hats only on appended page");
    result=true;runOriginal=MtouHeadWardrobe.Filter("vanilla-or-corsac",ref result);Check(page==max?!runOriginal&&!result:runOriginal,"Original page filtering preserved");
   }
   max=originalMax;Func<string> freshTitle=()=>"Hats";MtouHeadWardrobe.Setup(pagination,new HatsTab(),ref max,ref freshTitle);Check(max==originalMax+1,"Reopening does not accumulate pages");
  }
  foreach(int originalMax in new[]{0,1,4}){
   var pagination=new InventoryTabPaginationBehaviour();int max=originalMax;Func<string> title=()=>$"Pets ({pagination.CurrentTab+1} / {originalMax+1})";
   MtouPetWardrobe.Setup(pagination,new PetsTab(),ref max,ref title);Check(max==originalMax+1,"Append independent MTOU Pets page");
   for(int page=0;page<=max;page++){
    pagination.CurrentTab=page;Check(title().EndsWith($"({page+1} / {max+1})"),"Pet page numbering correct");
    bool result=false;bool original=MtouPetWardrobe.Filter(MiniMarmoladaPet.ProductId,ref result);Check(!original&&result==(page==max),"Mini Marmolada only on MTOU Pets page"); result=false;original=MtouPetWardrobe.Filter("mtou.pet.og_marmolada",ref result);Check(!original&&result==(page==max),"OG Marmolada only on MTOU Pets page");
    result=true;original=MtouPetWardrobe.Filter("native-pet",ref result);Check(page==max?!original&&!result:original,"Native pets stay on native pages");
   }
   max=originalMax;Func<string> again=()=>"Pets";MtouPetWardrobe.Setup(pagination,new PetsTab(),ref max,ref again);Check(max==originalMax+1,"Reopening Pets does not duplicate page");
   var untouched=4;Func<string> otherTitle=()=>"Other";MtouPetWardrobe.Setup(pagination,new HatsTab(),ref untouched,ref otherTitle);Check(untouched==4&&otherTitle()=="Other","Pets patch does not alter Hats pagination");
  }
  Check(MiniMarmoladaLayout.WorldHeight is >.5f and <.6f,"Pet is slightly smaller but remains legible; native root scale is compensated by its art");
  Check(Math.Abs(MiniMarmoladaLayout.PixelsPerUnit(480,false)*MiniMarmoladaLayout.WorldHeight-480)<.001,"World sprite scales from opaque frame height");
  Check(MiniMarmoladaLayout.PixelsPerUnit(480,true)<MiniMarmoladaLayout.PixelsPerUnit(480,false),"Preview is separately enlarged instead of using tiny world PPU");
  Check(MiniMarmoladaLayout.TrailingOffset>=.2f,"Pet follows clear of player's outfit");
  Console.WriteLine($"PASS {checks} checks against production Pelican ledger/runtime, delayed activation, meeting cooldown handler and native hat pagination with API doubles. No game or live multiplayer was launched.");
 }
}
