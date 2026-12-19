using TouMarmo.Modules;
using TouMarmo.Modules.BallisticShield;
using TouMarmo.Modifiers;
using TownOfUs.Modifiers.Game.Assailant;
using TownOfUs.Roles.Neutral;

int checks=0;
void Check(bool v,string text){checks++;if(!v)throw new Exception(text);}
var assignment=new AssignmentHarness();
Check(assignment.IsModifierValidOn(new RoleBehaviour{Crew=true}),"Crewmates can receive Ballistic Shield");
Check(!assignment.IsModifierValidOn(new RoleBehaviour{Crew=false,Impostor=true}),"Impostors excluded from assignment");
Check(!assignment.IsModifierValidOn(new RoleBehaviour{Crew=false}),"Neutrals excluded from assignment");
assignment.BaseAllowed=false;Check(!assignment.IsModifierValidOn(new RoleBehaviour{Crew=true}),"Native modifier assignment restrictions remain in force");
PlayerControl Add(byte id,RoleBehaviour? role=null)
{
 var player=new PlayerControl{PlayerId=id,Data=new(){Role=role??new()}};
 player.Data.Role.Player=player;PlayerControl.AllPlayerControls.Add(player);return player;
}
(PlayerControl Shooter,PlayerControl Target,BallisticShieldModifier Shield) Setup(RoleBehaviour? role=null)
{
 PlayerControl.AllPlayerControls.Clear();MeetingHud.Instance=null;MarmoSession.GameActive=true;
 var source=Add(0,role);source.Host=true;PlayerControl.LocalPlayer=source;
 BallisticShieldRuntime.Clear();MarmoSession.Notifications.Clear();
 var target=Add(1);var shield=new BallisticShieldModifier();target.Modifiers.Add(shield);
 return(source,target,shield);
}
foreach(bool vigilante in new[]{false,true})foreach(bool wrong in new[]{false,true})
{
 var vigi=new VigilanteHarness();var assassin=new AssassinHarness();
 var state=Setup(vigilante?vigi:null);var source=state.Shooter;var target=state.Target;
 if(!vigilante){assassin.Player=source;source.Modifiers.Add(assassin);source.Data.Role.Impostor=true;}
 vigi.Player=source;vigi.player=target;assassin.player=target;
 var doubleShot=new DoubleShotModifier();source.Modifiers.Add(doubleShot);
 Check(!BallisticShieldRuntime.CanArm(target),"Movement activation forbidden");
 BallisticShieldRuntime.RpcArmRequest(target);
 Check(!state.Shield.State.Used && !BallisticShieldRuntime.IsProtected(target),"Invalid activation spends nothing");
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());
 Check(BallisticShieldRuntime.CanArm(target),"Meeting activation available");
 BallisticShieldRuntime.RpcArmRequest(target);
 Check(state.Shield.State.Active && state.Shield.State.Used,"Current meeting protected");
 Check(!BallisticShieldRuntime.CanArm(target),"Cannot activate during meeting");
 for(int i=1;i<=3;i++)
 {
  var victim=wrong?source:target;
  var result=vigilante?vigi.ClickHandler(victim):assassin.ClickHandler(victim);
  Check(!result&&source.Murders==0&&!source.HasDied()&&!target.HasDied(),"Blocked correct/wrong guess never sends murder or self-kill");
  Check((vigilante?vigi.MaxKills:assassin.maxKills)==3-i,"Exactly one ordinary shot is spent");
  Check(!doubleShot.Used&&vigi.SafeShotsLeft==2,"No Double Shot or Safe Shot is spent on a blocked attempt");
  Check(state.Shield.State.Active,"Shield remains active after multiple blocks");
  Check(MarmoSession.Notifications.Count==i&&MarmoSession.Notifications.Last()==(source.PlayerId,BallisticShieldFeedback.BlockedMessage),"Each blocked shot gives exact private shooter notification");
  BallisticShieldRuntime.RpcDecision(source,source.PlayerId,target.PlayerId,1,i,(byte)(vigilante?GuessShotKind.Vigilante:GuessShotKind.Assassin),true);
  Check((vigilante?vigi.MaxKills:assassin.maxKills)==3-i&&MarmoSession.Notifications.Count==i,"Replayed result cannot spend another shot or repeat feedback");
 }
 var exhausted=vigilante?vigi.ClickHandler(target):assassin.ClickHandler(target);
 Check(!exhausted&&source.Murders==0,"Exhausted shooter cannot bypass the active shield");
 BallisticShieldRuntime.VotingEnded(new());Check(!state.Shield.State.Active&&state.Shield.State.Used,"Voting completion expires protection permanently");
 MeetingHud.Instance=null;BallisticShieldRuntime.Round(new());
 Check(!BallisticShieldRuntime.CanArm(target),"Meeting/cooldown resets never replenish the shield");
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());
 Check(!BallisticShieldRuntime.IsProtected(target),"Protection cannot carry to a second meeting");
}
{
 var s=Setup();var a=new AssassinHarness{Player=s.Shooter,player=s.Target};s.Shooter.Modifiers.Add(a);
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());
 Check(a.ClickHandler(s.Target)&&s.Shooter.Murders==1&&s.Target.HasDied(),"Unactivated shield preserves normal successful guess behavior");
}
{
 var s=Setup();var a=new AssassinHarness{Player=s.Shooter,player=s.Target};s.Shooter.Modifiers.Add(a);
 s.Shooter.Modifiers.Add(new DoubleShotModifier());
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());BallisticShieldRuntime.RpcArmRequest(s.Target);
 var other=Add(2);
 foreach(var observer in new[]{s.Shooter,s.Target,other})
 {
  PlayerControl.LocalPlayer=observer;MarmoSession.Notifications.Clear();BallisticShieldFeedback.Flashes.Clear();
  BallisticShieldFeedback.Blocked(s.Shooter,s.Target);
  Check(MarmoSession.Notifications.Count==(observer==s.Shooter?1:0),"Notification visible only to shooter");
  Check(BallisticShieldFeedback.Flashes.Count==(observer==s.Target?1:0),"Blue flash visible only to protected owner");
 }
}
{
 var doom=new DoomsayerRole();var s=Setup(doom);MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());BallisticShieldRuntime.RpcArmRequest(s.Target);
 Check(BallisticShieldRuntime.TryBlockGuess(s.Shooter,s.Target,GuessShotKind.Doomsayer),"Doomsayer guess is intercepted");
 Check(doom.BlockedUi==1&&doom.Guesses==0&&s.Shooter.Murders==0,"Doomsayer spends target opportunity without progress or queued kill");
 BallisticShieldRuntime.TryBlockGuess(s.Shooter,s.Target,GuessShotKind.Doomsayer);
 Check(doom.BlockedUi==1,"Doomsayer cannot repeat the spent per-target attempt");
}
{
 var s=Setup();var a=new AssassinHarness{Player=s.Shooter,player=s.Target};s.Shooter.Modifiers.Add(a);
 var host=Add(2);host.Host=true;s.Shooter.Host=false;PlayerControl.LocalPlayer=host;
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());BallisticShieldRuntime.RpcArmRequest(s.Target);
 PlayerControl.LocalPlayer=s.Shooter;
 Check(BallisticShieldRuntime.TryBlockGuess(s.Shooter,s.Target,GuessShotKind.Assassin)&&a.maxKills==3,"Nonhost submits blocked shot without optimistic spending");
  var unshielded=Add(3);a.player=unshielded;
  Check(!a.ClickHandler(unshielded)&&s.Shooter.Murders==0&&a.maxKills==3,"Pending host decision prevents double spending on another target");
 PlayerControl.LocalPlayer=host;BallisticShieldRuntime.RpcBlockRequest(s.Shooter,s.Target.PlayerId,1,1,0);
 Check(a.maxKills==2&&MarmoSession.Notifications.Count==0,"Host accepts remote shooter request and spends once without telling third party");
 BallisticShieldRuntime.RpcBlockRequest(s.Shooter,s.Target.PlayerId,1,1,0);Check(a.maxKills==2,"Duplicate remote request spends no second shot");
 BallisticShieldRuntime.RpcDecision(s.Shooter,s.Shooter.PlayerId,s.Target.PlayerId,1,99,0,true);Check(a.maxKills==2,"Nonhost cannot forge accepted result");
 BallisticShieldRuntime.RpcBlockRequest(s.Shooter,s.Target.PlayerId,0,2,0);Check(a.maxKills==2,"Old-meeting request rejected");
}
{
 var s=Setup();MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());
 BallisticShieldRuntime.RpcArmed(s.Shooter,s.Target.PlayerId,0);
 Check(!s.Shield.State.Active,"Stale activation ignored");
 BallisticShieldRuntime.RpcArmed(s.Shooter,s.Target.PlayerId,1);
 Check(s.Shield.State.Active&&s.Shield.State.Used,"Late arm confirmation belongs to current meeting, not following meeting");
 BallisticShieldRuntime.VotingEnded(new());MeetingHud.Instance=null;BallisticShieldRuntime.Round(new());
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());Check(!s.Shield.State.Active,"Late confirmation never gives second meeting protection");
}
{
 var s=Setup();MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());BallisticShieldRuntime.RpcArmRequest(s.Target);BallisticShieldRuntime.VotingEnded(new());
 Check(s.Shield.State.Used&&!s.Shield.State.Active,"Shield expires even when no shots were blocked");
 BallisticShieldRuntime.Clear();Check(!s.Shield.State.Active,"Game/session cleanup removes active effects");
}
{
 var s=Setup();var a=new AssassinHarness{Player=s.Shooter,player=s.Target};s.Shooter.Modifiers.Add(a);
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());BallisticShieldRuntime.RpcArmRequest(s.Target);
 BallisticShieldRuntime.MeetingEnded(new());MeetingHud.Instance=null;BallisticShieldRuntime.Round(new());
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());
 Check(a.ClickHandler(s.Target)&&s.Target.HasDied(),"Spent modifier remains guessable and no longer blocks a later meeting's shot");
}
{
 var s=Setup();MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());BallisticShieldRuntime.MeetingEnded(new());
 MeetingHud.Instance=null;BallisticShieldRuntime.RpcArmRequest(s.Target);BallisticShieldRuntime.Round(new());
 Check(!s.Shield.State.Used,"Round activation rejected"); BallisticShieldRuntime.RpcArmed(s.Shooter,s.Target.PlayerId,2); Check(s.Shield.State.Armed,"Early confirmation queued until peer starts meeting");
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());Check(s.Shield.State.Active,"Newly armed shield protects exactly its next meeting");
}
foreach(bool vigilante in new[]{false,true})
{
 var vigi=new VigilanteHarness();var s=Setup(vigilante?vigi:null);
 var assassin=new AssassinHarness{Player=s.Shooter,player=s.Target,maxKills=100};
 if(!vigilante)s.Shooter.Modifiers.Add(assassin);
 vigi.Player=s.Shooter;vigi.player=s.Target;vigi.MaxKills=100;
 MeetingHud.Instance=new();BallisticShieldRuntime.Start(new());BallisticShieldRuntime.RpcArmRequest(s.Target);
 for(int i=1;i<=100;i++)
 {
  var victim=i%2==0?s.Shooter:s.Target;
  var result=vigilante?vigi.ClickHandler(victim):assassin.ClickHandler(victim);
  Check(!result&&s.Shooter.Murders==0&&!s.Shooter.HasDied()&&!s.Target.HasDied(),"Stress: every correct/wrong guess blocked without either player's death");
  Check((vigilante?vigi.MaxKills:assassin.maxKills)==100-i,"Stress: every blocked attempt costs exactly one ordinary shot");
  Check(s.Shield.State.Active,"Stress: protection has no per-meeting block limit");
 }
 BallisticShieldRuntime.MeetingEnded(new());MeetingHud.Instance=null;BallisticShieldRuntime.Round(new());
 Check(s.Shield.State.Used&&!s.Shield.State.Active&&!s.Shield.State.Armed&&!BallisticShieldRuntime.CanArm(s.Target),"Stress: meeting/round cleanup leaves shield spent and unavailable");
}
{
 var state=new BallisticShieldState();Check(state.Arm(),"Lifecycle: first activation succeeds");
 for(int i=0;i<20;i++)
 {
  state.BeginMeeting();state.EndMeeting();state.Expire();
  Check(state.Used&&!state.Active&&!state.Armed&&!state.Arm(),"Lifecycle: repeated meeting/death/removal cleanup cannot restore the spent use");
 }
}
Console.WriteLine($"PASS {checks} production shield state, guess callback, host/client decision and private feedback checks (API doubles)");
