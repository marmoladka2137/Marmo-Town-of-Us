using TouMarmo.Modifiers;
using TouMarmo.Modules.Swap;
using TownOfUs.Events.Crewmate;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Voting;
using MiraAPI.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Events.Modifiers;

static class Tests
{
 static int checks;
 static void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
 static PlayerControl Player(byte id){var p=new PlayerControl{PlayerId=id,AmOwner=true};p.Data=new(){Object=p,Role=new(){Player=p}};PlayerControl.AllPlayerControls.Add(p);return p;}
 static SwapModifier Add(PlayerControl p){var s=new SwapModifier{Player=p};p.Mods[typeof(SwapModifier)]=s;s.OnMeetingStart();return s;}
 static void Setup(){PlayerControl.AllPlayerControls.Clear();CustomRoleUtils.Roles.Clear();MeetingMenu.Instances.Clear();TiebreakerEvents.TiebreakingVote=null;MeetingHud.Instance=new();for(byte i=0;i<8;i++){Player(i);MeetingHud.Instance.playerStates.Add(new(){PlayerId=i});}PlayerControl.LocalPlayer=PlayerControl.AllPlayerControls[0];PlayerControl.LocalPlayer.Host=true;}
 static void Choose(PlayerControl p,SwapModifier s,byte a,byte b)=>SwapModifier.RpcSelect(p,s.MeetingNumber,a,b);
 static ProcessVotesEvent Votes()=>new(){Votes=new(){new(0,2),new(1,2),new(2,3),new(3,255)},ExiledPlayer=GameData.Instance.GetPlayerById(2)};
 static void Main()
 {
  var state=new SwapState();Check(!state.Used&&!state.Committed,"New game starts unused");Check(!state.Select(255,2)&&!state.Select(2,2),"Malformed pairs rejected");
  Check(state.Select(2,255)&&!state.Used,"First selection costs nothing");Check(state.Select(255,255)&&!state.Used,"First selection may be deselected");Check(state.Select(2,3)&&state.Committed&&!state.Used,"Second selection only previews a pair");Check(state.Select(3,4)&&!state.Used,"Pair remains editable");Check(!state.Apply(255,2)&&!state.Apply(2,2),"Malformed host result cannot spend use");Check(state.Apply(2,3)&&state.Used,"Host result consumes use");
  Check(!state.Select(3,4),"Committed selection cannot change");state.ClearMeeting();Check(state.Used&&!state.Committed&&!state.Select(1,2),"Meeting cannot replenish single game use");
  Setup();var p=PlayerControl.AllPlayerControls[0];var swap=Add(p);Check(swap.GetAssignmentChance()==100&&swap.GetAmountPerGame()==1&&!swap.HideFromGuessing,"Standard assignment and guess visibility");
  var menu=MeetingMenu.Instances.Single();
  var roleMenu=new MeetingMenu(p.Data.Role,(_,_)=>{},MeetingAbilityType.Toggle,TouAssets.SwapActive,TouAssets.SwapInactive,_=>false){Position=new(-.4f,0,-3)};roleMenu.GenButtons(MeetingHud.Instance,true);
  var guessMenu=new MeetingMenu(p.Data.Role,(_,_)=>{},MeetingAbilityType.Toggle,TouAssets.SwapActive,TouAssets.SwapInactive,_=>false){Position=new(-.95f,0,-3)};guessMenu.GenButtons(MeetingHud.Instance,true);
  swap.Update();Check(Math.Abs(menu.Position.x-.15f)<.001f&&Math.Abs(roleMenu.Position.x+.4f)<.001f,"Swap moves to a free meeting slot without moving role/Guess buttons");roleMenu.Dispose();guessMenu.Dispose();MeetingMenu.Instances.Remove(roleMenu);MeetingMenu.Instances.Remove(guessMenu);
menu.Click(MeetingHud.Instance!.playerStates[2],MeetingHud.Instance);Check(swap.State.First==2&&!swap.State.Used,"Native Swapper menu selects first target");
  menu.Click(MeetingHud.Instance.playerStates[2],MeetingHud.Instance);Check(swap.State.First==255,"Native toggle deselects first target");
  menu.Click(MeetingHud.Instance.playerStates[2],MeetingHud.Instance);menu.Click(MeetingHud.Instance.playerStates[3],MeetingHud.Instance);Check(swap.State.Committed&&!swap.State.Used&&!menu.Hidden,"Selecting a pair keeps the menu available");
  menu.Click(MeetingHud.Instance.playerStates[3],MeetingHud.Instance);Check(swap.State.First==2&&swap.State.Second==255&&!menu.Actives[3],"Second target can be deselected");
  menu.Click(MeetingHud.Instance.playerStates[3],MeetingHud.Instance);menu.Click(MeetingHud.Instance.playerStates[2],MeetingHud.Instance);Check(swap.State.First==3&&swap.State.Second==255&&!menu.Actives[2],"Deselecting first keeps the other selection");
  menu.Click(MeetingHud.Instance.playerStates[2],MeetingHud.Instance);menu.Click(MeetingHud.Instance.playerStates[4],MeetingHud.Instance);Check(swap.State.First==2&&swap.State.Second==4&&!menu.Actives[3],"Third player replaces the oldest selection");Choose(p,swap,2,3);
  var votes=Votes();SwapperEvents.ProcessVotesEventHandler(votes);Check(votes.Votes.Select(x=>x.Suspect).SequenceEqual(new byte[]{3,3,2,255}),"Modifier swaps votes without changing abstain");Check(votes.ExiledPlayer?.Object.PlayerId==3,"Exile follows modified votes");Check(swap.State.Used&&menu.Hidden,"Use consumed and menu closed only after actual vote calculation");
  var results=new PopulateResultsEvent{Votes=votes.Votes.ToList()};SwapperEvents.PopulateResultsEventHandler(results);Check(results.Votes.Select(x=>x.Suspect).SequenceEqual(new byte[]{2,2,3,255}),"Result animation reverses vote mapping");
  SwapperEvents.VotingCompleteEventHandler(new());Check(!MeetingMenu.Instances.Any(),"Voting cleanup removes modifier menus");var previousMeeting=swap.MeetingNumber;swap.OnMeetingStart();Choose(p,swap,2,3);Check(swap.State.Used&&!swap.State.Committed&&!MeetingMenu.Instances.Any(),"Next meeting retains used limit without old targets/UI");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);MeetingHud.Instance!.state=MeetingHud.MeetingStates.Discussion;Choose(p,swap,2,3);Check(!swap.State.Used,"No swap during discussion");
  MeetingHud.Instance.state=MeetingHud.MeetingStates.NotVoted;p.Mods[typeof(JailedModifier)]=new JailedModifier();Choose(p,swap,2,3);Check(!swap.State.Used,"Jailed owner rejected");p.Mods.Remove(typeof(JailedModifier));
  PlayerControl.AllPlayerControls[2].Mods[typeof(JailedModifier)]=new JailedModifier();Choose(p,swap,2,3);Check(!swap.State.Used,"Jailed target rejected");PlayerControl.AllPlayerControls[2].Mods.Clear();
  PlayerControl.AllPlayerControls[2].Data.IsDead=true;Choose(p,swap,2,3);Check(!swap.State.Used,"Dead target rejected");PlayerControl.AllPlayerControls[2].Data.IsDead=false;
  PlayerControl.AllPlayerControls[2].Data.Disconnected=true;Choose(p,swap,2,3);Check(!swap.State.Used,"Disconnected target rejected");PlayerControl.AllPlayerControls[2].Data.Disconnected=false;
  Choose(p,swap,2,2);Choose(p,swap,255,2);Choose(p,swap,99,2);Check(!swap.State.Used,"RPC rejects duplicate/malformed/missing players");
  previousMeeting=swap.MeetingNumber;swap.OnMeetingStart();SwapModifier.RpcSelect(p,previousMeeting,2,3);Check(!swap.State.Used,"Delayed RPC from earlier meeting rejected");
  p.Data.IsDead=true;Choose(p,swap,2,3);Check(!swap.State.Used,"Dead owner rejected");p.Data.IsDead=false;MeetingHud.Instance.state=MeetingHud.MeetingStates.Results;Choose(p,swap,2,3);Check(!swap.State.Used,"Results cannot change votes");
  MeetingHud.Instance.state=MeetingHud.MeetingStates.Voted;Choose(p,swap,2,3);Check(swap.State.Committed,"Alive owner may use swap after their own vote");
  swap.OnDeath(DeathReason.Kill);Check(!swap.State.Committed&&!swap.State.Used&&!MeetingMenu.Instances.Any(),"Death before resolution cancels pair without spending use");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);CustomRoleUtils.Roles.Add(new SwapperRole{Player=PlayerControl.AllPlayerControls[1],Swap1=MeetingHud.Instance!.playerStates[3],Swap2=MeetingHud.Instance.playerStates[4]});
  var other=Add(PlayerControl.AllPlayerControls[5]);Choose(other.Player,other,3,4);
  // Composition: Swapper (3,4), first modifier (2,3), second modifier (3,4).
  votes=Votes();SwapperEvents.ProcessVotesEventHandler(votes);Check(votes.Votes.Select(x=>x.Suspect).SequenceEqual(new byte[]{4,4,3,255}),"Swapper and multiple Swap modifiers compose deterministically");
  results=new(){Votes=votes.Votes.ToList()};SwapperEvents.PopulateResultsEventHandler(results);Check(results.Votes.Select(x=>x.Suspect).SequenceEqual(new byte[]{2,2,3,255}),"Animation uses inverse order for overlapping pairs");
  CustomRoleUtils.Roles.Add(new ProsecutorRole{Player=PlayerControl.AllPlayerControls[6],HasProsecuted=true,ProsecuteVictim=2});votes=Votes();votes.Votes=Enumerable.Repeat(new MiraAPI.Voting.CustomVote(6,2),5).ToList();SwapperEvents.ProcessVotesEventHandler(votes);Check(votes.Votes.Count==5 && votes.Votes.All(v=>v.Suspect==4 && v.Voter==6),"Swap preserves five prosecution votes");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);TiebreakerEvents.TiebreakingVote=new(1,2);votes=Votes();SwapperEvents.ProcessVotesEventHandler(votes);Check(TiebreakerEvents.TiebreakingVote==null&&votes.Votes.Count==5&&votes.Votes.Last().Suspect==3,"Tiebreaker extra vote transformed once");
  swap.OnDeactivate();Check(!swap.State.Committed&&swap.State.Used&&!MeetingMenu.Instances.Any(),"Removal after resolution cleans state without refunding used ability");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);PlayerControl.AllPlayerControls[2].Data.Disconnected=true;votes=Votes();SwapperEvents.ProcessVotesEventHandler(votes);Check(votes.Votes[0].Suspect==2&&!swap.State.Used,"Disconnect invalidates pending pair without spending use");
  var stolen=new TouMarmo.Modules.DictatorVotes();
  Check(!stolen.Take(1,1,3),"Cannot self-steal");
  Check(stolen.Take(1,0,3)&&!stolen.Take(1,0,3)&&stolen.Take(1,4,3)&&stolen.Take(1,5,3)&&!stolen.Take(1,6,3),"Unique steals and cap");
  Check(stolen.SharesWin(true,id=>id==4)&&!stolen.SharesWin(false,id=>true)&&!stolen.SharesWin(true,id=>id==6),"Shared victory requires living owner and stolen winner");
  for(byte dest=0;dest<32;dest++)
  {
      var ballots=new List<MiraAPI.Voting.CustomVote>{new(0,0),new(0,2),new(4,253),new(5,255),new(6,3)};
      byte pick=dest==31?(byte)253:dest;
      stolen.Redirect(1,new(){new(1,pick)},id=>id==5?null:ballots);
      Check(ballots.Select(v=>v.Suspect).SequenceEqual(new byte[]{pick,pick,pick,255,3})&&ballots.Select(v=>v.Voter).SequenceEqual(new byte[]{0,0,4,5,6}),"Repeated meetings, Knight votes, skips and missing players");
  }
  var original=new List<MiraAPI.Voting.CustomVote>{new(0,2)};
  stolen.Redirect(1,new(){new(1,254)},id=>original);
  stolen.Redirect(1,new(),id=>original);
  Check(original[0].Suspect==2,"Timeout or prosecution without owner vote keeps original target");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);
  votes=Votes();votes.Votes[0]=new(0,4);
  stolen.Redirect(1,votes.Votes,id=>votes.Votes);
  SwapperEvents.ProcessVotesEventHandler(votes);
  Check(votes.Votes[0].Suspect==3&&votes.Votes[1].Suspect==3&&votes.ExiledPlayer?.Object.PlayerId==3,"Redirect precedes Swap and changes exile");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);
  votes=Votes();votes.Votes=new(){new(0,4),new(1,2),new(6,3),new(7,3)};
  stolen.Redirect(1,votes.Votes,id=>votes.Votes);
  TownOfUs.Events.Misc.KnightedEvents.ExtraKnightVotes.Add(votes.Votes[0]);
  SwapperEvents.ProcessVotesEventHandler(votes);
  Check(votes.Votes.Count==4 && votes.ExiledPlayer?.Object.PlayerId==3,"Hidden knight follows theft then swap without revealing bonus");
  TownOfUs.Events.Misc.KnightedEvents.ExtraKnightVotes.Clear();
  // Two independent replicas receive the same reliable RPC payload.
  Setup();p=PlayerControl.AllPlayerControls[0];var host=Add(p);Choose(p,host,2,3);var client=new SwapModifier{Player=p};p.Mods[typeof(SwapModifier)]=client;client.OnMeetingStart();Choose(p,client,2,3);Check(host.State.Used==client.State.Used&&host.State.First==client.State.First&&host.State.Second==client.State.Second,"Host and client RPC replicas agree on pair and consumed use");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,255);SwapperEvents.ProcessVotesEventHandler(Votes());SwapperEvents.VotingCompleteEventHandler(new());Check(!swap.State.Used,"Incomplete pair costs nothing");swap.OnMeetingStart();Check(!swap.State.Used&&MeetingMenu.Instances.Any(),"Unused modifier remains available next meeting");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);CustomRoleUtils.Roles.Add(new ProsecutorRole{Player=PlayerControl.AllPlayerControls[6],HasProsecuted=true,ProsecuteVictim=2});SwapperEvents.ProcessVotesEventHandler(Votes());Check(swap.State.Used,"Applied prosecution swap spends one use");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);PlayerControl.AllPlayerControls[2].Data.IsDead=true;SwapperEvents.ProcessVotesEventHandler(Votes());Check(!swap.State.Used,"Target killed during meeting costs no use");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);SwapModifier.RpcApplied(PlayerControl.AllPlayerControls[1],p,swap.MeetingNumber,2,3);Check(!swap.State.Used,"Non-host cannot confirm consumption");SwapModifier.RpcApplied(p,p,swap.MeetingNumber-1,2,3);Check(!swap.State.Used,"Stale host completion ignored");
  SwapModifier.RpcApplied(p,p,swap.MeetingNumber,2,3);Check(swap.State.Used&&swap.State.First==2&&swap.State.Second==3,"Host canonical pair can arrive before selection broadcast");Choose(p,swap,4,5);Check(swap.State.First==2&&swap.State.Second==3,"Late selection cannot overwrite applied pair");SwapModifier.RpcApplied(p,p,swap.MeetingNumber,4,5);Check(swap.State.First==2&&swap.State.Second==3,"Duplicate completion cannot change consumed pair");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);p.Data.IsDead=true;CustomRoleUtils.Roles.Add(new SwapperRole{Player=PlayerControl.AllPlayerControls[1],Swap1=MeetingHud.Instance!.playerStates[2],Swap2=MeetingHud.Instance.playerStates[3]});SwapperEvents.ProcessVotesEventHandler(Votes());Check(!swap.State.Used,"Identical role pair cannot consume dead owner's modifier");
  Setup();p=PlayerControl.AllPlayerControls[0];swap=Add(p);Choose(p,swap,2,3);PlayerControl.AllPlayerControls[2].Data.IsDead=true;swap.Update();Check(swap.State.First==3&&swap.State.Second==255&&!swap.State.Used,"Death removes invalid selection while retaining the other target and game use");Choose(p,swap,3,4);Check(swap.State.Committed&&!swap.State.Used,"Player can reselect after the first target dies");
  Console.WriteLine($"PASS {checks} checks against production Swap modifier, state and Swapper vote handlers; game API doubles, no live multiplayer test.");
 }
}


