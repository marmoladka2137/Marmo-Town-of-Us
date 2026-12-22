using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Events.Vanilla.Player;
using TownOfUs.Events.TouEvents;
using TownOfUs.Roles;

int checks=0;
void Check(bool valid,string label)
{
    checks++;
    if (!valid) throw new Exception(label);
}
PlayerControl Add(byte id,Role role,bool host=false)
{
    var p=new PlayerControl { PlayerId=id,OwnerId=100+id,Host=host,Position=new(0,0) };
    p.Data=new NetworkedPlayerInfo { PlayerId=id,PlayerName="P"+id,Role=role,Object=p };
    PlayerControl.AllPlayerControls.Add(p);
    return p;
}
var host=Add(0,new Role(),true);
var remote=Add(1,new EnigmaRole());
var crew1=Add(2,new Role());
var crew2=Add(3,new Role());
var enemy=Add(4,new Role { IsImpostor=true });
var seer=Add(5,new TownOfUs.Roles.Crewmate.SeerRole());
var observer=Add(6,new Role());
var rng=new Random(371);
var room=MeetingRoomManager.Instance;
var ship=ShipStatus.Instance;
for(int i=0;i<5;i++) ship.AllRooms.Add(new Room((SystemTypes)((int)SystemTypes.Room1+i),new(i*4,0)));
var panel=new Panel { TaskTypes=[TaskTypes.FixComms] };ship.AllConsoles.Add(panel);
var comms=new SystemData();ship.Systems.Add(SystemTypes.Comms,comms);
void AsHost()=>PlayerControl.LocalPlayer=host;
void AsRemote()=>PlayerControl.LocalPlayer=remote;
void Tick()
{
    AsHost();Time.time+=.25f;Time.unscaledTime+=.25f;EnigmaRuntime.Tick();TestNetwork.Flush();
}
void StartMeeting(byte reporter=255,NetworkedPlayerInfo? target=null)
{
    AsHost();room.reporter=MarmoSession.Player(reporter);room.target=target;
    foreach(var p in PlayerControl.AllPlayerControls){p.VoteData.Votes.Clear();p.VoteData.VotesRemaining=1;}
    MeetingHud.Instance=new MeetingHud { reporterId=reporter,state=MeetingHud.MeetingStates.Discussion };
    EnigmaRuntime.Start(new StartMeetingEvent(MeetingHud.Instance));
    TestNetwork.Flush();
}
void Choose(Goal goal)
{
    AsHost();
    var c=EnigmaRuntime.Cases[remote.PlayerId];
    // Deterministic offer for each scenario; real Start, Send, Accept and Sync are used.
    c.Book.Offer(g=>g==goal,rng);c.NeedsSync=true;EnigmaRuntime.Sync(remote,c);TestNetwork.Flush();
    AsRemote();
    int meeting=EnigmaRuntime.Meeting;
    EnigmaRuntime.Meeting=meeting-1; // local counter can lag behind the authoritative snapshot
    EnigmaRuntime.Send(1,(byte)goal);
    EnigmaRuntime.Meeting=meeting;
    TestNetwork.Flush();
    Check(c.Book.Active==goal&&EnigmaRuntime.View?.Active==goal,"Remote selection "+goal);
}
void FinishMeeting(PlayerControl? vote=null,PlayerControl? exiled=null)
{
    AsHost();
    if(vote!=null){remote.VoteData.Votes.Add(new(remote.PlayerId,vote.PlayerId));remote.VoteData.VotesRemaining=0;}
    EnigmaRuntime.Votes(new CheckForEndVotingEvent());
    EnigmaRuntime.Exile(exiled?.Data!,exiled==null);
    if(exiled!=null) exiled.Data.IsDead=true;
    MeetingHud.Instance=null;
    EnigmaRuntime.Round(new RoundStartEvent(false));
    TestNetwork.Flush();
}
void Inspect(PlayerControl target)
{
    Time.time+=6;Time.unscaledTime+=6;
    AsRemote();EnigmaRuntime.Send(0,target.PlayerId);TestNetwork.Flush();
}
void Reset()
{
    AsHost();EnigmaRuntime.Clear();MeetingHud.Instance=null;
    foreach(var p in PlayerControl.AllPlayerControls){p.Data.IsDead=false;p.Data.Disconnected=false;p.Position=new(0,0);}
    comms.IsActive=false;
    TestNetwork.Recipients.Clear();
    EnigmaRuntime.Round(new RoundStartEvent(true));TestNetwork.Flush();
    Check(EnigmaRuntime.View?.Stage==0,"New game resets progress");
}
void Done(Goal goal)
{
    Tick();
    var c=EnigmaRuntime.Cases[remote.PlayerId];
    Check(c.Book.Done.Contains(goal)&&c.Book.Stage==1,"Host credited "+goal);
    Check(EnigmaRuntime.View is {Stage:1,Active:Goal.None,Count:0,Clues.Length:1},"Private progress + clue for "+goal);
    Check(TestNetwork.Recipients.All(id=>id==host.OwnerId||id==remote.OwnerId),"No unrelated recipient");
    StartMeeting();FinishMeeting();
    Check(c.Book.Stage==1&&c.Book.Done.Contains(goal)&&EnigmaRuntime.View?.Stage==1,"Completed "+goal+" survives another meeting");
}
foreach(var goal in Enum.GetValues<Goal>().Where(g=>g!=Goal.None))
{
    Reset();StartMeeting();Choose(goal);
    if(goal==Goal.Participation||goal==Goal.Sacrifice)
        FinishMeeting(crew1,goal==Goal.Sacrifice?crew1:null);
    else
    {
        FinishMeeting();
        switch(goal)
        {
            case Goal.Investigation:
                Inspect(crew1);Inspect(crew1);
                Check(EnigmaRuntime.View?.Count==1,"Duplicate inspect");
                StartMeeting();FinishMeeting();
                Check(EnigmaRuntime.View?.Count==1&&EnigmaRuntime.View.Active==goal,"Partial investigation preserved");
                Inspect(crew2);Inspect(enemy);break;
            case Goal.Trust:
                Inspect(enemy);Check(EnigmaRuntime.View?.Count==0,"Wrong faction");
                Inspect(crew1);StartMeeting();FinishMeeting();
                Check(EnigmaRuntime.View?.Count==1,"Partial Trust preserved");
                Inspect(crew2);break;
            case Goal.Suspicion:
                Inspect(crew1);Check(EnigmaRuntime.View?.Stage==0,"Crew is not suspicious");
                Inspect(enemy);break;
            case Goal.Exploration:
                for(int i=0;i<2;i++){remote.Position=new(i*4,0);Tick();}
                StartMeeting();FinishMeeting();
                Check(EnigmaRuntime.View?.Count==2,"Room progress preserved");
                for(int i=2;i<5;i++){remote.Position=new(i*4,0);Tick();}
                break;
            case Goal.Emergency:
                AsHost();EnigmaRuntime.BeforeSystemUpdate(SystemTypes.Comms);
                comms.IsActive=true;EnigmaRuntime.AfterSystemUpdate(SystemTypes.Comms);
                EnigmaRuntime.BeforeSystemMessage(SystemTypes.Comms);
                comms.IsActive=false;EnigmaRuntime.AfterSystemMessage(SystemTypes.Comms);
                break;
            case Goal.Discovery:
                crew1.Data.IsDead=true;StartMeeting(remote.PlayerId,crew1.Data);FinishMeeting();break;
            case Goal.Witness:
                AsHost();EnigmaRuntime.Ability(new TouAbilityEvent(AbilityType.MedicShield,"cancelled",crew1));
                Check(EnigmaRuntime.Cases[remote.PlayerId].Book.Stage==0,"Canceled action excluded");
                AsRemote(); // Seer performs their local action, with Enigma as a separate remote client.
                PlayerControl.LocalPlayer=seer;
                EnigmaRuntime.Ability(new TouAbilityEvent(AbilityType.SeerComparisonResult,seer));
                TestNetwork.Flush();
                break;
        }
    }
    Done(goal);
}
Reset();StartMeeting();Choose(Goal.Investigation);FinishMeeting();
Inspect(crew1);Inspect(crew2);
StartMeeting();
var current=EnigmaRuntime.Cases[remote.PlayerId];AsHost();
current.Book.Offer(g=>g is Goal.Investigation or Goal.Trust,rng);
current.NeedsSync=true;EnigmaRuntime.Sync(remote,current);TestNetwork.Flush();
AsRemote();EnigmaRuntime.Send(1,(byte)Goal.None);TestNetwork.Flush();
crew1.Data.IsDead=true;crew2.Data.IsDead=true;seer.Data.IsDead=true;observer.Data.IsDead=true;
AsRemote();EnigmaRuntime.Send(1,(byte)Goal.Investigation);TestNetwork.Flush();
Check(current.Book.Active==Goal.Investigation&&current.Book.Seen.Count==2,"Reselect partial objective with fewer living targets");
FinishMeeting();Inspect(enemy);Done(Goal.Investigation);
// The state continues across several meetings, with each clue and the next
// objective sent to the same remote Enigma via the real RPC serialization.
Reset(); StartMeeting(); Choose(Goal.Investigation); FinishMeeting();
Inspect(crew1); Inspect(crew2); Inspect(seer);
Check(EnigmaRuntime.View is { Stage:1,Clues.Length:1 },"First clue");
StartMeeting(); Choose(Goal.Trust); FinishMeeting();
Inspect(crew1); Inspect(crew2);
Check(EnigmaRuntime.View is { Stage:2,Clues.Length:2 },"Second clue");
StartMeeting(); Choose(Goal.Suspicion); FinishMeeting(); Inspect(enemy);
Check(EnigmaRuntime.View is { Stage:3,Clues.Length:3 },"Third clue");
StartMeeting(); Choose(Goal.Participation); FinishMeeting(crew2);
Check(EnigmaRuntime.View is { Stage:4,Clues.Length:4 },"Fourth clue");
StartMeeting(); FinishMeeting();
Check(EnigmaRuntime.View is { Stage:4,Clues.Length:4,Offers.Length:0 },"Completed investigation survives meetings");

// Remote owners must not get credit for rejected reports or unrelated repairs.
Reset(); StartMeeting(); Choose(Goal.Discovery); FinishMeeting();
StartMeeting(remote.PlayerId,null); FinishMeeting();
crew1.Data.IsDead=true; StartMeeting(crew2.PlayerId,crew1.Data); FinishMeeting();
Check(EnigmaRuntime.View is { Stage:0,Active:Goal.Discovery },"Emergency and another reporter do not count");
StartMeeting(remote.PlayerId,crew1.Data); FinishMeeting(); Done(Goal.Discovery);

Reset(); StartMeeting(); Choose(Goal.Emergency); FinishMeeting();
AsHost(); remote.Position=new(20,0);
comms.IsActive=true; EnigmaRuntime.AfterSystemUpdate(SystemTypes.Comms);
EnigmaRuntime.BeforeSystemUpdate(SystemTypes.Comms);
comms.IsActive=false; EnigmaRuntime.AfterSystemUpdate(SystemTypes.Comms);
Tick();Check(EnigmaRuntime.View is { Stage:0,Active:Goal.Emergency },"Distant repair does not count");
remote.Position=new(0,0);
AsHost();comms.IsActive=true;EnigmaRuntime.AfterSystemUpdate(SystemTypes.Comms);
EnigmaRuntime.BeforeSystemUpdate(SystemTypes.Comms);
comms.IsActive=false;EnigmaRuntime.AfterSystemUpdate(SystemTypes.Comms);Done(Goal.Emergency);

Reset(); StartMeeting(); Choose(Goal.Witness); FinishMeeting();
AsHost();crew1.Position=new(20,0);
EnigmaRuntime.Ability(new TouAbilityEvent(AbilityType.MedicShield,crew1));Tick();
Check(EnigmaRuntime.View is { Stage:0,Active:Goal.Witness },"Distant ability does not count");
crew1.Position=new(0,0); crew2.Data.IsDead=true;
AsHost();EnigmaRuntime.Murder(new AfterMurderEvent(crew1,crew2));Done(Goal.Witness);

Console.WriteLine($"PASS {checks} production Enigma host/client scenario checks (simulated network and game APIs).");
