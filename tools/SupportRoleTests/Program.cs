using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using UnityEngine;

static class Program
{
    private static int checks;
    static void Check(bool success, string description)
    {
        checks++;
        if (!success) throw new Exception(description);
    }
    static PlayerControl Add(byte id, Role role, bool host=false)
    {
        var p=new PlayerControl{PlayerId=id,Data=new(){Role=role},Host=host,AmOwner=host};
        PlayerControl.AllPlayerControls.Add(p);
        return p;
    }
    static void Main()
    {
        var ledger=new LoanLedger();
        Check(!ledger.Issue(1,1),"No self loan");
        Check(ledger.Issue(1,2)&&!ledger.Issue(1,2),"Unique targets");
        Check(ledger.Issue(1,3)&&ledger.PendingCount==2,"Multiple pending loans");
        Check(ledger.Collect(id=>id==2)==1&&ledger.PendingCount==0,"Only survivors repay");
        Check(ledger.Collect(_=>true)==1,"No duplicate payment");
        Check(!ledger.Issue(1,3),"Dead recipient is still unique after revive");
        Check(ledger.Issue(1,4),"New target after meeting");
        ledger.Resolve(3,clearPending:false);
        Check(ledger.Points==3&&ledger.Pending(4),"Late repayment cannot erase next round pending loan");
        ledger.Resolve(2,clearPending:false);
        Check(ledger.Points==3,"Older repayment never regresses points");

        Check(OvertimeRules.Reduction(0,5,30)==0,"No first-round reduction");
        Check(Math.Abs(OvertimeRules.Reduction(1,5,30)-.05f)<.001f,"One meeting five percent");
        Check(Math.Abs(OvertimeRules.Reduction(20,5,30)-.3f)<.001f,"Configured cap");
        Check(Math.Abs(OvertimeRules.ExtraElapsed(7,.3f)-3)<.001f,"30% effective cooldown duration");
        Check(OvertimeRules.ReduceDeadline(30,20,50)==20,"Reduction stops at zero remaining");
        Check(OvertimeRules.ReduceDeadline(10,20,5)==10,"Already ready remains ready");
        Check(OvertimeRules.Reduction(8,100,200)<=.95f,"Invalid values cannot produce infinite recovery");

        PlayerControl.AllPlayerControls.Clear();SupportRoleRuntime.Clear();
        var host=Add(0,new Role(),true);PlayerControl.LocalPlayer=host;
        var shark=Add(1,new LoanSharkRole());var a=Add(2,new Role());var b=Add(3,new Role());
        var mechanic=Add(4,new MechanicRole());mechanic.HasOvertime=true;
        Time.time=100;
        SupportRoleRuntime.RpcRequest(shark,2,0);
        Check(Math.Abs(SupportRoleRuntime.Speed(a)-1.15f)<.001f,"Accepted loan boosts recipient");
        Check(SupportRoleRuntime.Remaining(shark)==25,"Accepted loan starts cooldown");
        SupportRoleRuntime.RpcRequest(shark,3,0);
        Check(SupportRoleRuntime.Speed(b)==1,"Cooldown prevents concurrent use");
        Time.time+=25;
        SupportRoleRuntime.RpcRequest(shark,3,0);
        Check(SupportRoleRuntime.Speed(b)>1,"Second unique recipient");
        b.Data.Disconnected=true;
        MeetingHud.Instance=new MeetingHud(12);
        SupportRoleRuntime.Meeting(new(MeetingHud.Instance));
        Check(SupportRoleRuntime.Points(1)==1,"Only connected survivors repay at meeting");
        Check(SupportRoleRuntime.OvertimeMeetings(4)==1,"Host awards Overtime exactly once");
        SupportRoleRuntime.RpcOvertimeProgress(a,4,50,0);
        Check(SupportRoleRuntime.OvertimeMeetings(4)==1,"Unauthenticated Overtime progress rejected");
        SupportRoleRuntime.RpcOvertimeProgress(host,4,1,0);
        Check(SupportRoleRuntime.OvertimeMeetings(4)==1,"Duplicate Overtime RPC ignored");
        SupportRoleRuntime.Meeting(new(MeetingHud.Instance));
        Check(SupportRoleRuntime.Points(1)==1,"Meeting processed once");
        Check(SupportRoleRuntime.Speed(a)==1,"Meeting clears speed bonus");
        MeetingHud.Instance=null;
        MarmoSession.IsHost=false;
        SupportRoleRuntime.Round(new RoundStartEvent(false));
        Check(SupportRoleRuntime.RoundClosed,"Non-host cannot open a new round early");
        SupportRoleRuntime.RpcRoundOpened(a,1);
        Check(SupportRoleRuntime.RoundClosed,"Non-host round RPC rejected");
        MarmoSession.IsHost=true;
        SupportRoleRuntime.Round(new RoundStartEvent(false));
        Check(!SupportRoleRuntime.RoundClosed&&SupportRoleRuntime.Remaining(mechanic)==25,"Host opens round and resets shared deadline");
        Time.time+=5;
        SupportRoleRuntime.Round(new RoundStartEvent(false));
        SupportRoleRuntime.RpcRoundOpened(host,1);
        Check(SupportRoleRuntime.Remaining(mechanic)==20,"Duplicate round activation does not reset cooldown");
        Time.time+=20;
        Check(!SupportRoleRuntime.LoanAvailable(1,2),"Previous recipient cannot be chosen again");
        SupportRoleRuntime.RpcRequest(shark,2,1);
        Check(SupportRoleRuntime.Speed(a)==1,"No duplicate loan in next round");

        PhysicsHelpers.Blocked=true;
        SupportRoleRuntime.RpcRequest(mechanic,2,1);
        Check(CooldownSupport.Calls==0,"Mechanic cannot act through walls");
        PhysicsHelpers.Blocked=false;a.Position=new Vector2(10,0);
        SupportRoleRuntime.RpcRequest(mechanic,2,1);
        Check(CooldownSupport.Calls==0,"Mechanic checks ordinary range");
        a.Position=new Vector2(1,0);
        MarmoSession.IsHost=false;
        SupportRoleRuntime.RpcRequest(mechanic,2,1);
        Check(CooldownSupport.Calls==0,"Peer request does not execute effect");
        MarmoSession.IsHost=true;
        SupportRoleRuntime.RpcAccepted(a,4,2,1,1,false);
        Check(CooldownSupport.Calls==0,"Non-host confirmation ignored");
        SupportRoleRuntime.RpcRequest(mechanic,2,1);
        Check(CooldownSupport.Calls==0,"Tune Up starts without an immediate cooldown jump");
        Check(SupportRoleRuntime.Remaining(mechanic)==25,"Mechanic cooldown starts");
        Time.time+=.75f;
        SupportRoleRuntime.Tick();
        Check(CooldownSupport.Calls==1&&CooldownSupport.Target==a&&CooldownSupport.Amount==2.5f,"Half of the reduction applies at half duration");
        SupportRoleRuntime.RpcAccepted(host,4,2,1,1,false);
        Time.time+=.75f;
        SupportRoleRuntime.Tick();
        Check(CooldownSupport.Calls==2&&CooldownSupport.Total==5,"Duplicate confirmation cannot extend or multiply the configured reduction");
        SupportRoleRuntime.ReduceCooldown(mechanic,100);
        Check(SupportRoleRuntime.Remaining(mechanic)==0,"Host-backed cooldown reduction clamps");
        var c=Add(5,new Role());
        SupportRoleRuntime.RpcRequest(shark,5,1);
        Check(SupportRoleRuntime.Speed(c)>1,"New loan after meeting");
        shark.Data.Dead=true;SupportRoleRuntime.Death(new PlayerDeathEvent(shark));
        Check(SupportRoleRuntime.Speed(c)==1,"Owner death cancels speed bonus");
        SupportRoleRuntime.Clear();
        Check(SupportRoleRuntime.Points(1)==0&&SupportRoleRuntime.Speed(c)==1&&SupportRoleRuntime.OvertimeMeetings(4)==0,"Session cleanup");

        // Exercise confirmation on the receiving client, not only the host.
        shark.Data.Dead=false;
        MarmoSession.IsHost=false;
        PlayerControl.LocalPlayer=a;
        int previousCalls=CooldownSupport.Calls;
        float previousReduction=CooldownSupport.Total;
        SupportRoleRuntime.RpcAccepted(host,4,2,12,0,false);
        Time.time+=.75f;
        SupportRoleRuntime.Tick();
        Check(CooldownSupport.Calls==previousCalls+1&&CooldownSupport.Target==a,"Remote recipient applies confirmed Tune Up");
        SupportRoleRuntime.RpcAccepted(host,4,2,12,0,false);
        Time.time+=1f;
        SupportRoleRuntime.Tick();
        Check(CooldownSupport.Total==previousReduction+5,"Remote recipient receives exactly the configured reduction");
        SupportRoleRuntime.Clear();
        PlayerControl.LocalPlayer=host;

        // A remote client has accepted a host loan, then the host leaves
        // before collecting the meeting. Simulate migration and the resulting
        // local round transition. The existing sequence must survive too.
        shark.Data.Dead=false; b.Data.Disconnected=false;
        MarmoSession.IsHost=false;
        SupportRoleRuntime.RpcAccepted(host,1,2,7,0,true);
        Check(SupportRoleRuntime.Speed(a)>1,"Remote client applies host loan confirmation");
        MeetingHud.Instance=new MeetingHud(24);
        SupportRoleRuntime.Meeting(new(MeetingHud.Instance));
        Check(SupportRoleRuntime.Points(1)==0&&SupportRoleRuntime.RoundClosed,"Peer waits for meeting settlement");
        // Recipient was alive at the meeting start, then was ejected.
        a.Data.Dead=true;
        // The client finishes spawning before it becomes the new host.
        MeetingHud.Instance=null;
        SupportRoleRuntime.Round(new RoundStartEvent(false));
        Check(SupportRoleRuntime.RoundClosed,"Peer remains locked until host announcement");
        host.Host=false;mechanic.Host=true;PlayerControl.LocalPlayer=mechanic;
        MarmoSession.IsHost=true;
        SupportRoleRuntime.Tick();
        Check(SupportRoleRuntime.Points(1)==1,"Migrated host collects from meeting-start snapshot");
        Check(SupportRoleRuntime.OvertimeMeetings(4)==1,"Migrated host awards missing Overtime progress");
        Time.time+=25;
        SupportRoleRuntime.RpcRequest(shark,3,1);
        Check(SupportRoleRuntime.Speed(b)>1,"Next confirmed action survives host sequence migration");
        SupportRoleRuntime.RpcCollected(mechanic,1,1,0);
        Check(SupportRoleRuntime.Speed(b)>1,"Old settlement cannot erase new loan");
        SupportRoleRuntime.Clear();

        // The real runtime reads the synchronized option objects; test
        // values other than the defaults and completion at a one-loan quota.
        a.Data.Dead=false;
        SupportRoleRuntime.Loan.SpeedBonus.Value=35;
        SupportRoleRuntime.Loan.Required.Value=1;
        SupportRoleRuntime.Loan.Cooldown.Value=5;
        SupportRoleRuntime.Mechanic.Reduction.Value=9;
        SupportRoleRuntime.Mechanic.Cooldown.Value=10;
        SupportRoleRuntime.Mechanic.ReductionDuration.Value=3;
        SupportRoleRuntime.RpcRequest(shark,2,0);
        Check(Math.Abs(SupportRoleRuntime.Speed(a)-1.35f)<.001f&&SupportRoleRuntime.Remaining(shark)==5,
            "Configured loan speed and cooldown applied");
        int callsBefore=CooldownSupport.Calls;
        SupportRoleRuntime.RpcRequest(mechanic,2,0);
        Check(SupportRoleRuntime.Remaining(mechanic)==10,"Configured Mechanic cooldown starts immediately");
        Time.time+=1f;
        SupportRoleRuntime.Tick();
        Check(CooldownSupport.Calls==callsBefore+1&&CooldownSupport.Amount==3,
            "Configured Mechanic reduction uses the configured three-second duration");
        MeetingHud.Instance=new MeetingHud(33);
        SupportRoleRuntime.Meeting(new(MeetingHud.Instance));
        Check(SupportRoleRuntime.Points(1)>=SupportRoleRuntime.LoanRequired,"Configured one-loan win threshold reached");
        MeetingHud.Instance=null;
        SupportRoleRuntime.Round(new RoundStartEvent(false));
        Time.time+=3;
        SupportRoleRuntime.Tick();
        Check(CooldownSupport.Calls==callsBefore+1,"A meeting cancels the outstanding Tune Up reduction");
        Time.time+=10;
        Check(!SupportRoleRuntime.CanTarget(shark,b),"Loan Shark cannot continue issuing loans after the win threshold");

        // Multiplayer Practice restarts can happen without a lobby transition.
        MarmoSession.IsHost=false;
        SupportRoleRuntime.RpcResetSession(b,222);
        Check(SupportRoleRuntime.Points(1)==1,"Untrusted reset cannot erase progress");
        SupportRoleRuntime.RpcResetSession(mechanic,222);
        Check(SupportRoleRuntime.Points(1)==0&&SupportRoleRuntime.OvertimeMeetings(4)==0,"Host reset clears old match progress on peers");
        SupportRoleRuntime.RpcAccepted(mechanic,1,3,1,0,true);
        SupportRoleRuntime.RpcResetSession(mechanic,222);
        SupportRoleRuntime.Round(new RoundStartEvent(true));
        Check(SupportRoleRuntime.Speed(b)>1,"Duplicate reset and delayed client intro preserve new match confirmations");
        SupportRoleRuntime.Clear();
        foreach(var mode in Enum.GetValues<LoanCompletionMode>())
        {
            SupportRoleRuntime.Clear();PlayerControl.AllPlayerControls.Clear();MeetingHud.Instance=null;
            host=Add(0,new Role(),true);PlayerControl.LocalPlayer=host;
            shark=Add(1,new LoanSharkRole());a=Add(2,new Role());Add(3,new Role());
            SupportRoleRuntime.Loan.AfterRequiredLoans=mode;SupportRoleRuntime.Loan.Required.Value=2;
            MarmoSession.IsHost=false;
            SupportRoleRuntime.RpcCollected(a,1,2,0);
            Check(!shark.Modifiers.ContainsKey(typeof(LoanSharkVictoryModifier)),"Non-host cannot award victory");
            SupportRoleRuntime.RpcCollected(host,1,1,0);
            Check(!shark.Modifiers.ContainsKey(typeof(LoanSharkVictoryModifier)),"Below quota grants no victory");
            SupportRoleRuntime.RpcRoundOpened(host,1);
            SupportRoleRuntime.RpcCollected(host,1,2,1);
            bool grants=mode!=LoanCompletionMode.Nothing;
            Check(shark.Modifiers.Count==0,"Peer waits for host confirmed completion");
            SupportRoleRuntime.RpcLoanVictory(a,1);
            Check(shark.Modifiers.Count==0,"Unauthorized peer cannot grant completion");
            if(grants)SupportRoleRuntime.RpcLoanVictory(host,1);
            Check(shark.Modifiers.ContainsKey(typeof(LoanSharkVictoryModifier))==grants,"Peer applies configured completion mode");
            Check(LoanCompletion.EndsGame(mode)==(mode==LoanCompletionMode.EndGameAndWin),"Only End Game mode ends game");
            SupportRoleRuntime.RpcCollected(host,1,2,1);
            Check(shark.Modifiers.Count==(grants?1:0),"Duplicate confirmations do not duplicate reward");
            if(grants)
            {
                var win=(LoanSharkVictoryModifier)shark.Modifiers[typeof(LoanSharkVictoryModifier)];
                shark.Data.Dead=true;SupportRoleRuntime.Death(new(shark));
                Check(win.DidWin(GameOverReason.End)==true,"Earned victory survives later death");
                Check(win.GetAssignmentChance()==0&&win.GetAmountPerGame()==0&&!win.CanSpawnOnCurrentMode()&&!win.ShowInFreeplay,"Victory flag cannot randomly spawn");
                shark.Data.Disconnected=true;
                Check(win.DidWin(GameOverReason.End)==null,"Disconnected winner excluded");
            }
        }
        SupportRoleRuntime.Clear();PlayerControl.AllPlayerControls.Clear();
        host=Add(0,new Role(),true);PlayerControl.LocalPlayer=host;
        shark=Add(1,new LoanSharkRole());a=Add(2,new Role());b=Add(3,new Role());
        SupportRoleRuntime.Loan.AfterRequiredLoans=LoanCompletionMode.WinWithOthers;
        SupportRoleRuntime.Loan.Required.Value=5;MarmoSession.IsHost=true;
        SupportRoleRuntime.RpcCollected(host,1,1,0);
        Check(shark.Modifiers.Count==0&&SupportRoleRuntime.LoanRequired==2,"Initial quota still requires more progress");
        b.Data.Dead=true;SupportRoleRuntime.CheckCompletion(shark);
        Check(shark.Modifiers.ContainsKey(typeof(LoanSharkVictoryModifier))&&SupportRoleRuntime.Points(1)==1,
            "Falling quota awards victory without another loan");
        Console.WriteLine($"PASS {checks} Loan Shark, Mechanic and Overtime rules/host-RPC checks with API doubles.");
    }
}
