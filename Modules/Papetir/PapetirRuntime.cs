using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Networking;
using TownOfUs.Networking;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Events.TouEvents;
using TownOfUs.Utilities;
using UnityEngine;
using Object=UnityEngine.Object;
namespace TouMarmo.Modules.Papetir;

public static class PapetirRuntime
{
    private static readonly BepInEx.Logging.ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("MTOU.Papetir");
    public sealed record Paper(int Id,byte Owner,byte Appearance,DeadBody Body);
    public static PaperLedger Ledger {get;private set;}=new();
    private static readonly Dictionary<int,Paper> papers=new();
    private static readonly Dictionary<byte,int> created=new();
    private static readonly Dictionary<byte,float> ready=new();
    public static void ReduceCooldown(byte player, float seconds)
    {
        if (ready.TryGetValue(player, out var end) && end > Time.time)
            ready[player] = Math.Max(Time.time, end - Math.Max(0, seconds));
    }
    private static readonly Dictionary<byte,byte> executing=new();
    private static int serial,meeting;
    private static (int id,byte owner,byte reporter)? pendingReport;
    private static float pendingAt;
    public static PapetirOptions Options=>OptionGroupSingleton<PapetirOptions>.Instance;
    public static bool IsPaper(DeadBody? b)=>b && papers.Values.Any(p=>p.Body==b);
    public static float Remaining(PlayerControl p)=>Mathf.Max(0,ready.GetValueOrDefault(p.PlayerId)-Time.time);
    public static int Created(PlayerControl p)=>created.GetValueOrDefault(p.PlayerId);
    public static bool CanFinishCreate(PlayerControl p)=>MarmoSession.InRound && !MeetingHud.Instance && MarmoSession.Alive(p) && p.Data.Role is PapetirRole &&
        Remaining(p)<=0 && created.GetValueOrDefault(p.PlayerId)<AbilityLimits.Count(Options.BodyLimit.Value);
    public static bool CanCreate(PlayerControl p)=>CanFinishCreate(p) && p.moveable && !p.inVent;

    [MethodRpc(4500,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcCreate(PlayerControl owner)
    {
        if(!MarmoSession.IsHost || !CanCreate(owner)) return;
        DelayedRoleActions.Request(owner,DelayedRoleActions.Paper,byte.MaxValue,Options.CreateDelay.Value);
    }
    public static void ResetCooldown(PlayerControl p)=>ready[p.PlayerId]=Time.time+Options.CreateCooldown.Value;
    public static void CompleteCreate(PlayerControl owner,Vector2 position)
    {
        if(!MarmoSession.IsHost || !CanFinishCreate(owner))return;
        var appearances=PlayerControl.AllPlayerControls.ToArray().Where(p=>MarmoSession.Alive(p)).ToArray();
        if(appearances.Length==0) return;
        var model=appearances[System.Random.Shared.Next(appearances.Length)];
        RpcSpawn(PlayerControl.LocalPlayer,++serial,owner.PlayerId,model.PlayerId,position);
    }
    [MethodRpc(4501,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcSpawn(PlayerControl host,int id,byte owner,byte appearance,Vector2 position)
    {
        if(!host || !host.IsHost() || papers.ContainsKey(id) || !ShipStatus.Instance || MeetingHud.Instance) return;
        var model=MarmoSession.Player(appearance);
        if(!model || !model!.Data || !GameManager.Instance) return;
        var prefabs=GameManager.Instance.deadBodyPrefab;
        if(prefabs==null || prefabs.Length==0 || !prefabs[0]) return;
        var body=Object.Instantiate(prefabs[0]);
        body.ParentId=appearance; body.Reported=false;
        body.name=$"PapetirPaper_{id}";
        body.transform.position=new Vector3(position.x,position.y,position.y/1000f);
        foreach(var renderer in body.bodyRenderers)
        {
            model.SetPlayerMaterialColors(renderer);
            renderer.color=Color.white;
        }
        PaperBodyAppearance.Apply(body);
        papers[id]=new(id,owner,appearance,body);
        created[owner]=created.GetValueOrDefault(owner)+1;
        ready[owner]=Time.time+Options.CreateCooldown.Value;
    }
    private static DeadBody? Closest(PlayerControl p)=>Object.FindObjectsOfType<DeadBody>()
        .Where(b=>b && b.gameObject.activeInHierarchy && !b.Reported &&
            Vector2.Distance(p.GetTruePosition(),b.TruePosition)<=p.MaxReportDistance &&
            FurasRuntime.ClearPath(p.GetTruePosition(),b.TruePosition))
        .OrderBy(b=>Vector2.Distance(p.GetTruePosition(),b.TruePosition)).FirstOrDefault();
    private static bool CanReach(PlayerControl p,DeadBody body)=>body && body.gameObject.activeInHierarchy &&
        Vector2.Distance(p.GetTruePosition(),body.TruePosition)<=p.MaxReportDistance &&
        FurasRuntime.ClearPath(p.GetTruePosition(),body.TruePosition);
    public static bool InterceptReport(PlayerControl reporter,NetworkedPlayerInfo? target)
    {
        if(!reporter || !reporter.AmOwner || target==null) return true;
        // Only a matching paper body can intercept this report. Keep the
        // nearest-body check for real and paper bodies sharing a player ID.
        if(papers.Count==0 || PaperBodyClickPatch.RealTarget==target.PlayerId) return true;
        var id=target.PlayerId;
        var candidate=false;
        foreach(var entry in papers.Values)
        {
            if(entry.Appearance!=id || !entry.Body || entry.Body.Reported) continue;
            candidate=true;
            break;
        }
        if(!candidate) return true;
        var closest=Closest(reporter);
        if(!closest) return true;
        var paper=papers.Values.FirstOrDefault(p=>p.Body==closest && p.Appearance==target.PlayerId);
        if(paper==null) return true;
        RpcReport(reporter,paper.Id);return false;
    }
    // DeadBody.OnClick sets Reported=true BEFORE CmdReportDeadBody. Intercept
    // the actual clicked instance before that flag, not an already filtered
    // nearest-body lookup. Different paper/real bodies can share ParentId.
    public static bool InterceptBodyClick(DeadBody body)
    {
        var paper=papers.Values.FirstOrDefault(p=>p.Body==body);
        if(paper==null) return true;
        var reporter=PlayerControl.LocalPlayer;
        if(MarmoSession.InRound && MarmoSession.Alive(reporter) && reporter.moveable && !reporter.inVent &&
            !MeetingHud.Instance && !body.Reported && CanReach(reporter,body))
            RpcReport(reporter,paper.Id);
        return false;
    }
    [MethodRpc(4502,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcReport(PlayerControl reporter,int id)
    {
        if(!MarmoSession.IsHost || !MarmoSession.InRound || !MarmoSession.Alive(reporter) || !reporter.moveable || reporter.inVent ||
            MeetingHud.Instance || (pendingReport!=null && Time.time-pendingAt<5f) || !papers.TryGetValue(id,out var paper) || !paper.Body || paper.Body.Reported || !CanReach(reporter,paper.Body)) return;
        var owner=MarmoSession.Player(paper.Owner);var target=MarmoSession.Player(paper.Appearance);
        if(!MarmoSession.Alive(owner) || owner!.Data.Role is not PapetirRole || !target || !target!.Data) return;
        // Scene teardown or a delayed remote request can precede MeetingHud creation.
        if(MeetingRoomManager.Instance == null || !HudManager.Instance || !PlayerControl.LocalPlayer) return;
        paper.Body.Reported=true;
        pendingReport=(id,paper.Owner,reporter.PlayerId);pendingAt=Time.time;
        // Native body-report meeting presentation, without killing the imitated player.
        // RpcStartMeeting alone does not run ReportDeadBody's host-side room
        // initialization. Preserve AssignSelf/OpenMeetingRoom and reporter ID.
        MeetingRoomManager.Instance.AssignSelf(reporter,target.Data);
        HudManager.Instance.OpenMeetingRoom(reporter);
        reporter.RpcStartMeeting(target.Data);
    }
    [MethodRpc(4503,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcReported(PlayerControl host,int id,byte owner,byte reporter,int reportingMeeting)
    {
        if(!host || !host.IsHost()) return;
        var cursed=Ledger.Report(id,owner,reporter,reportingMeeting,(int)Options.ReportsRequired.Value);
        Log.LogInfo($"Paper report confirmed: body={id}, owner={owner}, reporter={reporter}, meeting={reportingMeeting}, reports={Ledger.Reports(owner,reporter)}, cursed={cursed}.");
        if(cursed &&
            PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.PlayerId==reporter)
            MarmoSession.Notify("You are cursed! You will die at the next meeting unless Papetir dies first.");
    }
    public static void ClearBodies(byte? owner=null)
    {
        foreach(var p in papers.Values.Where(p=>owner==null || p.Owner==owner).ToArray())
        {if(p.Body){p.Body.Reported=true;Object.Destroy(p.Body.gameObject);}papers.Remove(p.Id);}
    }
    public static void Reset(){ClearBodies();Ledger=new();created.Clear();ready.Clear();executing.Clear();pendingReport=null;serial=meeting=0;}
    [RegisterEvent(1000)] public static void Meeting(StartMeetingEvent e)
    {
        meeting++;ClearBodies();
        if(!MarmoSession.IsHost) return;
        if(pendingReport is { } report)
        {
            pendingReport=null;
            if(report.reporter==e.MeetingHud.reporterId && MarmoSession.Alive(MarmoSession.Player(report.reporter)) &&
                MarmoSession.Alive(MarmoSession.Player(report.owner)) && MarmoSession.Player(report.owner)!.Data.Role is PapetirRole)
                RpcReported(PlayerControl.LocalPlayer,report.id,report.owner,report.reporter,meeting);
        }
        foreach(var (ownerId,victimId) in Ledger.Due(meeting))
        {
            var owner=MarmoSession.Player(ownerId);var victim=MarmoSession.Player(victimId);
            if(!MarmoSession.Alive(owner) || owner!.Data.Role is not PapetirRole || !MarmoSession.Alive(victim))
            { Ledger.Resolve(ownerId,victimId); continue; }
            if(executing.ContainsKey(victimId)) continue;
            executing[victimId]=ownerId;
            Log.LogInfo($"Executing paper curse: owner={ownerId}, victim={victimId}, meeting={meeting}.");
            owner.RpcMeetingMurder(victim!,MeetingAnimation.PlayerNameplateAnimation,causeOfDeath:"PaperCurse");
        }
    }
    [RegisterEvent] public static void Murder(AfterMurderEvent e)
    {
        if (!MarmoSession.IsHost || !e.Target || !e.Target.HasDied() ||
            !executing.Remove(e.Target.PlayerId, out var ownerId)) return;

        RpcVictim(PlayerControl.LocalPlayer, ownerId, e.Target.PlayerId);
        // Send the goal confirmation after the victim credit, before the next
        // host update or an end condition caused by the death.
        var owner = MarmoSession.Player(ownerId);
        if (!owner || owner!.Data?.Role is not PapetirRole role) return;
        DynamicRequirements.Invalidate();
        ScaledGoalCompletion.CheckPapetir(owner, role);
    }
    [MethodRpc(4504,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcVictim(PlayerControl host,byte owner,byte victim)
    {if(host && host.IsHost()){Ledger.Resolve(owner,victim);Ledger.Credit(owner,victim);}}
    private static void CancelOwner(byte id)
    {
        var saved=Ledger.Due(int.MaxValue).Any(k=>k.owner==id && PlayerControl.LocalPlayer && k.victim==PlayerControl.LocalPlayer.PlayerId);
        Ledger.Cancel(id);ClearBodies(id);
        if(saved) MarmoSession.Notify("Papetir is gone. Your paper curse is lifted.");
    }
    [RegisterEvent] public static void Death(PlayerDeathEvent e)=>CancelOwner(e.Player.PlayerId);
    [RegisterEvent] public static void Leave(PlayerLeaveEvent e)
    {
        foreach(var id in created.Keys.Where(id=>!MarmoSession.Alive(MarmoSession.Player(id))).ToArray()) CancelOwner(id);
    }
    [RegisterEvent] public static void End(GameEndEvent e)=>ClearBodies();
}

[HarmonyPatch(typeof(DeadBody),nameof(DeadBody.OnClick))]
public static class PaperBodyClickPatch
{
    // Native OnClick marks a real body reported before issuing the command.
    // Do not substitute nearby paper with the same ID during that call.
    [ThreadStatic] internal static byte? RealTarget;
    [HarmonyPrefix,HarmonyPriority(Priority.First)]
    public static bool Prefix(DeadBody __instance,out byte? __state)
    {
        __state=RealTarget;
        if(!__instance || !PapetirRuntime.InterceptBodyClick(__instance)) return false;
        RealTarget=__instance.ParentId;
        return true;
    }
    [HarmonyFinalizer] public static void Restore(byte? __state)=>RealTarget=__state;
}

// CmdReportDeadBody runs on the reporting client. ReportDeadBody is the native
// receive path; requiring AmOwner there misses reports received for remote players.
[HarmonyPatch(typeof(PlayerControl),nameof(PlayerControl.CmdReportDeadBody))]
public static class PaperReportPatch
{
    [HarmonyPrefix,HarmonyPriority(Priority.First)]
    public static bool Prefix(PlayerControl __instance,NetworkedPlayerInfo? target)=>PapetirRuntime.InterceptReport(__instance,target);
}

// Paper is report bait, not a real death to remember, eat or control.
[HarmonyPatch(typeof(MiraAPI.Utilities.Extensions),nameof(MiraAPI.Utilities.Extensions.GetNearestDeadBody))]
public static class PaperAbilityTargetPatch
{
    [HarmonyPostfix] public static void Postfix(PlayerControl playerControl,float radius,ref DeadBody? __result)
    {
        if(!PapetirRuntime.IsPaper(__result)) return;
        __result=Helpers.GetNearestDeadBodies(playerControl.GetTruePosition(),radius,Helpers.CreateFilter(Constants.NotShipMask))
            .Find(body=>body && !body.Reported && !PapetirRuntime.IsPaper(body));
    }
}
