using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Options.Modifiers.Impostor;
using TownOfUs.Modifiers.Game.Assailant;
using TownOfUs.Modifiers.Game.Impostor;
using TownOfUs.Roles.Neutral;
using TouMarmo.Modules;
using TouMarmo.Options;
using UnityEngine;
static class Test
{
 static int checks;
 static void Check(bool v,string s){checks++;if(!v)throw new Exception(s);}
 static PlayerControl Add(byte id,RoleBehaviour role,bool dead=false)
 {var p=new PlayerControl{PlayerId=id,Data=new(){Role=role,Dead=dead}};PlayerControl.AllPlayerControls.Add(p);return p;}
 static void Main()
 {
  foreach(bool a in new[]{true,false})foreach(bool b in new[]{true,false})foreach(bool c in new[]{true,false})
  {
   var o=OptionGroupSingleton<AssailantModifiersOptions>.Instance;
   o.DoubleShotGuessable=a;o.TripleShotGuessable=b;OptionGroupSingleton<TownOfUs.Options.Modifiers.Assailant.OverclockerOptions>.Instance.CanBeGuessed=c;
   Check(RoleUpdateRules.ModifierGuessable(new DoubleShotModifier())==a,"Double Shot switch");
   Check(RoleUpdateRules.ModifierGuessable(new TouMarmo.Modifiers.TripleShotModifier())==b,"Triple Shot must not inherit Double Shot switch");
   Check(RoleUpdateRules.ModifierGuessable(new OverclockerModifier())==c,"Overclocker switch");
  }
  var host=Add(0,new RoleBehaviour());host.Host=true;PlayerControl.LocalPlayer=host;
  var source=Add(1,new RoleBehaviour{TeamType=RoleTeamTypes.Impostor});
  var snitch=new TownOfUs.Roles.Crewmate.SnitchRole();
  var target=Add(2,snitch);
  foreach(bool enabled in new[]{true,false})foreach(bool revealed in new[]{true,false})
  {
   OptionGroupSingleton<SnitchOptions>.Instance.ProtectedUntilRevealed=enabled;snitch.OnLastTask=revealed;
   Check(RoleUpdateRules.ProtectedSnitch(source,target)==(enabled&&!revealed),"Snitch stage/option matrix");
   Check(!RoleUpdateRules.ProtectedSnitch(host,target),"Crewmate attacks retain their rules");
  }
  var telepath=Add(3,new RoleBehaviour{TeamType=RoleTeamTypes.Impostor});telepath.Modifiers.Add(new TelepathModifier());
  PlayerControl.LocalPlayer=telepath;telepath.killTimer=3;
  OptionGroupSingleton<TelepathOptions>.Instance.KillCooldownReduction=5;
  RoleUpdateRules.TelepathKill(new(){Source=source,Target=target});
  Check(telepath.killTimer==0,"Telepath reduction clamps current cooldown");
  telepath.killTimer=23;
  RoleUpdateRules.TelepathKill(new(){Source=source,Target=target});
  Check(telepath.killTimer==18,"Telepath subtracts seconds from current timer");
  PlayerControl.LocalPlayer=source;source.killTimer=23;
  RoleUpdateRules.TelepathKill(new(){Source=source,Target=target});
  Check(source.killTimer==23,"Killer retains its own cooldown");
  PlayerControl.LocalPlayer=host;
  var survivor=Add(4,new SurvivorRole());
  var neutral=Add(5,new SoloRole());
  var options=SurvivorAssessmentRuntime.Options;
  void Prepare(){
   SurvivorTeamRuntime.Clear();SurvivorAssessmentRuntime.Clear();MeetingHud.Instance=null;ExileController.Instance=false;
   PlayerControl.LocalPlayer=host;Time.time=100;survivor.Data.Role=new SurvivorRole();survivor.Data.Dead=false;survivor.Data.Disconnected=false;
   source.Data.Dead=false;source.Data.Disconnected=false;source.Position=new();source.inVent=false;
   survivor.Position=new();survivor.inVent=false;survivor.moveable=true;neutral.Data.Dead=false;neutral.Data.Disconnected=false;
   options.ChecksPerRound=1;options.CheckCooldown=25;options.CanJoinImpostors=true;options.CanJoinNeutrals=true;
   FurasRuntime.Clear=true;
  }
  void Meet(){MeetingHud.Instance=new();SurvivorAssessmentRuntime.Meeting(new());}
  Prepare();
  survivor.Data.Disconnected=true;Check(!SurvivorTeamRuntime.DidWin(survivor,GameOverReason.CrewmatesByVote),"Disconnected unpledged Survivor cannot receive a win");survivor.Data.Disconnected=false;
  Check(SurvivorTeamRuntime.Candidate(source)&&!SurvivorTeamRuntime.Candidate(host),"Only supported joining factions");
  SurvivorTeamRuntime.RpcRequest(survivor,source.PlayerId);
  Check(!SurvivorTeamRuntime.Joined(survivor),"Cannot join an unchecked player or outside a meeting");
  Check(SurvivorAssessmentRuntime.CanCheck(survivor,source),"Targeted Check is available");
  Check(!SurvivorAssessmentRuntime.CanCheck(survivor,survivor),"Self check rejected");
  source.Position=new(9,0);Check(!SurvivorAssessmentRuntime.CanCheck(survivor,source),"Normal ability range enforced");source.Position=new();
  foreach(var distance in new[]{1f,1.8f,2.5f}){
   survivor.Data.Role.AbilityDistance=distance;
   source.Position=new(distance-.01f,0);Check(SurvivorAssessmentRuntime.CanCheck(survivor,source),"Host accepts target inside owner's normal ability range");
   source.Position=new(distance+.01f,0);Check(!SurvivorAssessmentRuntime.CanCheck(survivor,source),"Host rejects target outside owner's normal ability range");
  }
  survivor.Data.Role.AbilityDistance=1.8f;source.Position=new();
  FurasRuntime.Clear=false;Check(!SurvivorAssessmentRuntime.CanCheck(survivor,source),"Cannot check through walls");FurasRuntime.Clear=true;
  source.Data.Dead=true;Check(!SurvivorAssessmentRuntime.CanCheck(survivor,source),"Dead targets rejected");source.Data.Dead=false;
  source.inVent=true;Check(!SurvivorAssessmentRuntime.CanCheck(survivor,source),"Venting target rejected");source.inVent=false;
  survivor.moveable=false;Check(!SurvivorAssessmentRuntime.CanCheck(survivor,source),"Disabled owner cannot use Check");survivor.moveable=true;
  SurvivorAssessmentRuntime.RpcCheckRequest(survivor,source.PlayerId,0);
  Check(SurvivorAssessmentRuntime.Used(survivor)==1&&SurvivorAssessmentRuntime.Remaining(survivor)==25,"Host commits one use and configured cooldown");
  Check(!SurvivorAssessmentRuntime.HasRevealed(survivor,source.PlayerId),"No reveal before meeting");
  PlayerControl.LocalPlayer=survivor;
  Check(SurvivorAssessmentRuntime.MeetingLabel(survivor,source)=="","No world-name information leak");
  PlayerControl.LocalPlayer=host;
  SurvivorAssessmentRuntime.RpcCheckRequest(survivor,source.PlayerId,0);
  SurvivorAssessmentRuntime.RpcChecked(source,survivor.PlayerId,neutral.PlayerId,(int)TownOfUs.Roles.RoleAlignment.NeutralKilling,0);
  Check(SurvivorAssessmentRuntime.Used(survivor)==1,"Replay and nonhost commit cannot add checks");
  Meet();PlayerControl.LocalPlayer=survivor;
  var label=SurvivorAssessmentRuntime.MeetingLabel(survivor,source);
  Check(label.Contains("Impostor Killing")&&!label.Contains(source.Data.Role.GetRoleName()),"Only alignment is revealed, never full role");
  Check(SurvivorAssessmentRuntime.MeetingLabel(host,source)=="","Other viewers cannot see Survivor result");
  var otherSurvivor=Add(7,new SurvivorRole());PlayerControl.LocalPlayer=otherSurvivor;
  Check(SurvivorAssessmentRuntime.MeetingLabel(otherSurvivor,source)=="","Another Survivor does not inherit someone else's results");
  Check(SurvivorAssessmentRuntime.MeetingLabel(survivor,source)=="","A remote observer cannot display the checked result locally");
  PlayerControl.LocalPlayer=survivor;
  SurvivorTeamRuntime.RpcRequest(survivor,source.PlayerId);
  Check(!SurvivorTeamRuntime.Joined(survivor),"Nonhost request must wait for host decision");
  PlayerControl.LocalPlayer=host;SurvivorTeamRuntime.RpcRequest(survivor,source.PlayerId);
  Check(SurvivorTeamRuntime.JoinedImpostors(survivor)&&survivor.Data.Role.TeamType==RoleTeamTypes.Impostor,"Host applies allegiance to checked team");
  Check(SurvivorTeamRuntime.DidWin(survivor,GameOverReason.ImpostorsByKill)&&!SurvivorTeamRuntime.DidWin(survivor,GameOverReason.CrewmatesByVote),"Joined Survivor has chosen team's win condition");
  SurvivorTeamRuntime.RpcRequest(survivor,neutral.PlayerId);
  Check(SurvivorTeamRuntime.JoinedImpostors(survivor),"Cannot change permanent pledge");
  SurvivorTeamRuntime.Round(new(){TriggeredByIntro=false});
  Check(SurvivorTeamRuntime.Joined(survivor),"Meeting preserves pledge");
  SurvivorTeamRuntime.Round(new(){TriggeredByIntro=true});Check(!SurvivorTeamRuntime.Joined(survivor),"Next game clears pledge");
  Prepare();SurvivorAssessmentRuntime.RpcCheckRequest(survivor,neutral.PlayerId,0);Meet();
  PlayerControl.LocalPlayer=survivor;
  Check(SurvivorAssessmentRuntime.MeetingLabel(survivor,neutral).Contains("Neutral Killing"),"Neutral alignment available on meeting");
  survivor.Data.Dead=true;Check(SurvivorAssessmentRuntime.MeetingLabel(survivor,neutral)=="","Dead Survivor cannot reveal new alignment");survivor.Data.Dead=false;
  PlayerControl.LocalPlayer=host;
  options.CanJoinNeutrals=false;Check(!SurvivorAssessmentRuntime.CanJoin(survivor,neutral),"Neutral joining setting enforced");options.CanJoinNeutrals=true;
  options.CanJoinImpostors=false;Check(!SurvivorTeamRuntime.Candidate(source),"Impostor joining setting enforced");options.CanJoinImpostors=true;
  neutral.Data.Disconnected=true;Check(!SurvivorAssessmentRuntime.CanJoin(survivor,neutral),"Disconnected team member cannot be joined");neutral.Data.Disconnected=false;
  MeetingHud.Instance!.state=MeetingHud.MeetingStates.Results;Check(!SurvivorAssessmentRuntime.CanJoin(survivor,neutral),"Results phase cannot accept Join");
  MeetingHud.Instance.state=MeetingHud.MeetingStates.Discussion;
  Check(SurvivorAssessmentRuntime.CanJoin(survivor,neutral),"Checked living solo Neutral can be joined");
  Check(!MarmoSession.InRound&&MarmoSession.GameActive,"Regression: meeting is an active game but not a movement round");
  SurvivorTeamRuntime.RpcRequest(survivor,neutral.PlayerId);
  Check(SurvivorTeamRuntime.Joined(survivor)&&!SurvivorTeamRuntime.JoinedImpostors(survivor),"Neutral pledge kept separate from Impostors");
  neutral.Data.Role.Wins=true;Check(SurvivorTeamRuntime.DidWin(survivor,GameOverReason.Custom),"Shares chosen solo winner");
  neutral.Data.Role.Wins=false;Check(!SurvivorTeamRuntime.DidWin(survivor,GameOverReason.Custom),"Unrelated Neutral victory is not inherited");
  Prepare();SurvivorAssessmentRuntime.RpcCheckRequest(survivor,source.PlayerId,0);
  Time.time+=50;Check(!SurvivorAssessmentRuntime.CanCheck(survivor,neutral),"Per-round limit remains after cooldown");
  Meet();MeetingHud.Instance=null;SurvivorAssessmentRuntime.Round(new(){TriggeredByIntro=false});
  Check(SurvivorAssessmentRuntime.Used(survivor)==0&&SurvivorAssessmentRuntime.Remaining(survivor)==25,"Meeting resets uses and full configured cooldown");
  Check(SurvivorAssessmentRuntime.HasRevealed(survivor,source.PlayerId),"Learned alignments persist for later meeting choice");
  SurvivorAssessmentRuntime.RpcChecked(host,survivor.PlayerId,neutral.PlayerId,(int)TownOfUs.Roles.RoleAlignment.NeutralKilling,0);
  Check(SurvivorAssessmentRuntime.Used(survivor)==0,"Stale previous-round commit rejected");
  Time.time+=25;Check(SurvivorAssessmentRuntime.CanCheck(survivor,source),"Can recheck a player next round");
  Prepare();options.ChecksPerRound=0;
  SurvivorAssessmentRuntime.RpcCheckRequest(survivor,source.PlayerId,0);Time.time+=25;
  SurvivorAssessmentRuntime.RpcCheckRequest(survivor,neutral.PlayerId,0);
  Check(SurvivorAssessmentRuntime.Used(survivor)==2,"Infinity setting permits multiple different checks");
  Check(!SurvivorAssessmentRuntime.CanCheck(survivor,source),"Infinity does not permit duplicate checks in same round");
  Prepare();PlayerControl.LocalPlayer=survivor;
  SurvivorAssessmentRuntime.RpcChecked(host,survivor.PlayerId,neutral.PlayerId,(int)TownOfUs.Roles.RoleAlignment.NeutralKilling,0);
  Check(SurvivorAssessmentRuntime.Used(survivor)==1,"Remote client applies host check decision");
  Check(!SurvivorAssessmentRuntime.HasRevealed(survivor,neutral.PlayerId),"Remote commit preserves deferred reveal");
  // Host decision must not be dropped because another client's meeting UI is one frame behind.
  SurvivorTeamRuntime.RpcJoin(host,survivor.PlayerId,neutral.PlayerId,false,0);
  Check(SurvivorTeamRuntime.Joined(survivor),"Client applies host pledge even before local meeting UI");
  Prepare();SurvivorAssessmentRuntime.RpcChecked(host,survivor.PlayerId,source.PlayerId,9999,0);
  Check(SurvivorAssessmentRuntime.Used(survivor)==0,"Invalid alignment rejected");
  SurvivorAssessmentRuntime.RpcCheckRequest(survivor,source.PlayerId,0);Meet();
  SurvivorAssessmentRuntime.Remove(survivor.PlayerId);Check(!SurvivorAssessmentRuntime.HasRevealed(survivor,source.PlayerId),"Role change clears learned information");
  MeetingHud.Instance=null;SurvivorAssessmentRuntime.Clear();
  var vampire=Add(8,new VampireRole());
  var otherVampire=Add(9,new VampireRole());
  Prepare();
  foreach(var channel in new[]{10,20,30,40,50,60,999})
   Check(!SurvivorChatAccess.IsMember(survivor,channel),"Unjoined Survivor inherits no private chat: "+channel);
  survivor.Data.Role.TeamType=RoleTeamTypes.Impostor;
  Check(!SurvivorChatAccess.IsMember(survivor,30),"Impostor TeamType alone does not grant Survivor chat access");
  survivor.Data.Role.TeamType=RoleTeamTypes.Crewmate;
  SurvivorAssessmentRuntime.RpcCheckRequest(survivor,source.PlayerId,0);Meet();
  Check(!SurvivorChatAccess.IsMember(survivor,30),"Checking and revealing alone grants no chat rights");
  SurvivorTeamRuntime.RpcRequest(survivor,source.PlayerId);
  Check(SurvivorChatAccess.IsMember(survivor,30)&&SurvivorChatAccess.MaySend(survivor,30),"Joined Impostor Survivor reads and sends on Impostor chat");
  Check(!SurvivorChatAccess.IsMember(survivor,40)&&!SurvivorChatAccess.MaySend(survivor,40),"Impostor pledge cannot read or send Vampire chat");
  foreach(var channel in new[]{10,20,50,60})Check(!SurvivorTeamRuntime.HasFactionChat(survivor,channel),"No Jailor, prisoner or other personal chat is inherited");
  Prepare();
  SurvivorTeamRuntime.RpcJoin(host,survivor.PlayerId,vampire.PlayerId,false,10);
  Check(!SurvivorTeamRuntime.Joined(survivor),"Invalid Jailor chat grant is rejected in host commit");
  SurvivorTeamRuntime.RpcJoin(host,survivor.PlayerId,source.PlayerId,true,40);
  Check(!SurvivorTeamRuntime.Joined(survivor),"Faction/chat mismatch cannot be committed");
  SurvivorAssessmentRuntime.RpcCheckRequest(survivor,vampire.PlayerId,0);Meet();
  SurvivorTeamRuntime.RpcRequest(survivor,vampire.PlayerId);
  Check(SurvivorChatAccess.IsMember(survivor,40)&&SurvivorChatAccess.MaySend(survivor,40),"Host gives joined Vampire Survivor read and send access");
  Check(!MarmoSession.InRound&&SurvivorChatAccess.MaySend(survivor,40),"Faction messages remain allowed during meetings");
  MarmoSession.GameActive=false;Check(!SurvivorChatAccess.MaySend(survivor,40),"Faction messages stop when game ends");MarmoSession.GameActive=true;
  Check(!SurvivorChatAccess.IsMember(survivor,30)&&!SurvivorChatAccess.MaySend(survivor,30),"Vampire pledge cannot access Impostor chat");
  vampire.Data.Dead=true;
  Check(SurvivorChatAccess.IsMember(survivor,40),"Chosen member's death does not erase faction membership");
  Check(SurvivorChatAccess.IsMember(otherVampire,40)&&SurvivorChatAccess.MaySend(otherVampire,40),"Other native Vampires keep their chat membership");
  survivor.Data.Dead=true;Check(!SurvivorChatAccess.IsMember(survivor,40)&&!SurvivorChatAccess.MaySend(survivor,40),"Dead Survivor cannot send as a living team member");survivor.Data.Dead=false;
  survivor.Data.Disconnected=true;Check(!SurvivorChatAccess.IsMember(survivor,40)&&!SurvivorChatAccess.MaySend(survivor,40),"Disconnected Survivor loses faction chat rights");survivor.Data.Disconnected=false;
  Check(SurvivorChatAccess.IsMember(source,30)&&!SurvivorChatAccess.IsMember(source,40),"Native Impostor permissions remain unchanged");
  Check(!SurvivorChatAccess.MaySend(host,30)&&!SurvivorChatAccess.MaySend(host,40),"Unrelated Crewmate cannot inject faction messages");
  SurvivorTeamRuntime.Remove(survivor.PlayerId);Check(!SurvivorChatAccess.IsMember(survivor,40),"Role change removes inherited chat rights");
  Prepare();PlayerControl.LocalPlayer=survivor;
  SurvivorTeamRuntime.RpcJoin(host,survivor.PlayerId,otherVampire.PlayerId,false,40);
  Check(SurvivorChatAccess.IsMember(survivor,40),"Remote client applies host-provided Vampire chat membership");
  SurvivorTeamRuntime.Round(new(){TriggeredByIntro=false});Check(SurvivorChatAccess.IsMember(survivor,40),"Meeting preserves committed faction chat");
  SurvivorTeamRuntime.Round(new(){TriggeredByIntro=true});Check(!SurvivorChatAccess.IsMember(survivor,40),"New game clears faction chat access");
  Prepare();SurvivorAssessmentRuntime.RpcCheckRequest(survivor,neutral.PlayerId,0);Meet();SurvivorTeamRuntime.RpcRequest(survivor,neutral.PlayerId);
  Check(SurvivorTeamRuntime.Joined(survivor)&&!SurvivorChatAccess.IsMember(survivor,30)&&!SurvivorChatAccess.IsMember(survivor,40),"Solo Neutral without a team chat grants no unrelated channel");
  MeetingHud.Instance=null;
  var hauntRole=new TownOfUs.Roles.Crewmate.HaunterRole();
  var haunter=Add(6,hauntRole);hauntRole.Player=haunter;
  var arrowOpts=OptionGroupSingleton<HaunterOptions>.Instance;
  foreach(bool toImps in new[]{false,true})foreach(bool toGhost in new[]{false,true})
  {
   foreach(var p in PlayerControl.AllPlayerControls)p.Modifiers.RemoveAll(m=>m is HaunterDirectedArrow);
   arrowOpts.SeesImpostorArrows=toImps;arrowOpts.ImpostorsSeeArrow=toGhost;
   haunter.Data.Tasks.Clear();haunter.Data.Tasks.AddRange(Enumerable.Range(0,2).Select(_=>new TaskInfo{Complete=true}));
   PlayerControl.LocalPlayer=haunter;UnityEngine.Time.time+=1;HaunterArrows.Update(hauntRole);
   Check(!source.GetModifiers<HaunterDirectedArrow>().Any(),"No arrows below completed-task threshold");
   haunter.Data.Tasks.Add(new(){Complete=true});UnityEngine.Time.time+=1;HaunterArrows.Update(hauntRole);
   Check(source.GetModifiers<HaunterDirectedArrow>().Count()==(toImps?1:0),"Haunter-to-Impostor switch independently applied");
   UnityEngine.Time.time+=1;HaunterArrows.Update(hauntRole);
   Check(source.GetModifiers<HaunterDirectedArrow>().Count()==(toImps?1:0),"Repeated tick does not duplicate arrows");
   foreach(var p in PlayerControl.AllPlayerControls)p.Modifiers.RemoveAll(m=>m is HaunterDirectedArrow);
   PlayerControl.LocalPlayer=source;UnityEngine.Time.time+=1;HaunterArrows.Update(hauntRole);
   Check(haunter.GetModifiers<HaunterDirectedArrow>().Count()==(toGhost?1:0),"Impostor-to-Haunter switch independently applied");
   MeetingHud.Instance=new();
   foreach(var p in PlayerControl.AllPlayerControls)foreach(var a in p.GetModifiers<HaunterDirectedArrow>().ToArray())a.FixedUpdate();
   Check(!haunter.GetModifiers<HaunterDirectedArrow>().Any(),"Meeting removes active arrows");
   MeetingHud.Instance=null;
  }
  arrowOpts.ImpostorsSeeArrow=true;PlayerControl.LocalPlayer=source;UnityEngine.Time.time+=1;HaunterArrows.Update(hauntRole);
  haunter.Data.Disconnected=true;
  foreach(var a in haunter.GetModifiers<HaunterDirectedArrow>().ToArray())a.FixedUpdate();
  Check(!haunter.GetModifiers<HaunterDirectedArrow>().Any(),"Disconnected Haunter loses its tracking arrows");
  haunter.Data.Disconnected=false;UnityEngine.Time.time+=1;HaunterArrows.Update(hauntRole);HaunterArrows.Remove(haunter);
  Check(!PlayerControl.AllPlayerControls.Any(p=>p.GetModifiers<HaunterDirectedArrow>().Any()),"Role deinitialization removes every Haunter arrow");
  Console.WriteLine($"PASS {checks} production modifier, Snitch, Telepath, Survivor and Haunter checks");
 }
}
