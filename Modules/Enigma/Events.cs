using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.Voting;
using TownOfUs.Events.TouEvents;
using UnityEngine;

namespace TouMarmo.Modules.Enigma;

[HarmonyPatch]
public static partial class EnigmaRuntime
{
    private static float NextTick, NextRoster;
    [RegisterEvent] public static void End(GameEndEvent e) => Clear();

    [RegisterEvent(2000)]
    public static void Round(RoundStartEvent e)
    {
        if (!MarmoSession.IsHost) return;
        if (e.TriggeredByIntro)
        {
            Meeting = 0; Cases.Clear(); Warm = null;
        }
        EnsurePlayers();
        foreach (var (id,c) in Cases)
        {
            var owner = MarmoSession.Player(id);
            if (!IsOwner(owner)) continue;
            c.Book.CloseOffers();
            c.Ready = Time.time + Options.Cooldown.Value;
            c.Systems = 0;
            c.NeedsSync = true;
            RefreshTarget(c); Sync(owner!,c);
        }
    }

    [RegisterEvent(1500)]
    public static void Start(StartMeetingEvent e)
    {
        Meeting++; LastChat = "";
        if (!MarmoSession.IsHost) return;
        EnsurePlayers();
        foreach (var (id,c) in Cases)
        {
            var p = MarmoSession.Player(id);
            if (!IsOwner(p)) continue;
            RefreshTarget(c);
            var room = MeetingRoomManager.Instance;
            if (room != null && room.target && room.target.IsDead && room.reporter && room.reporter.PlayerId == id && e.MeetingHud.reporterId == id)
                Record(c,Goal.Discovery);
            c.Meeting = Meeting; c.Ballot = 255; c.VotingEligible = true;
            c.Book.Offer(g=>Possible(p!,c,g),Rng);
            c.NeedsSync = true;
            Sync(p!,c);
        }
    }

    // Snapshot the actual ballot before prosecution, vote theft and swapping.
    [RegisterEvent(-500)]
    public static void Votes(CheckForEndVotingEvent e)
    {
        if (!MarmoSession.IsHost || !MeetingHud.Instance) return;
        foreach (var (id,c) in Cases)
        {
            var p = MarmoSession.Player(id);
            if (!IsOwner(p)) continue;
            var data = p!.GetVoteData();
            if (!data) continue;
            if (!c.VotingEligible || c.Book.Active is not (Goal.Participation or Goal.Sacrifice)) continue;
            c.Ballot = 255;
            foreach (var vote in data.Votes)
                if (vote.Voter == id && vote.Suspect < 252 && MarmoSession.Player(vote.Suspect))
                {
                    c.Ballot = vote.Suspect;
                    // Settle only the final selection after voting closes.
                    break;
                }
        }
    }

    [HarmonyPrefix,HarmonyPatch(typeof(MeetingHud),nameof(MeetingHud.VotingComplete))]
    public static void Exile(NetworkedPlayerInfo exiled,bool tie)
    {
        if (!MarmoSession.IsHost) return;
        foreach (var (id,c) in Cases)
        {
            c.Book.CloseOffers();
            var p=MarmoSession.Player(id);
            if (!IsOwner(p)) continue;
            if (c.VotingEligible && c.Ballot != 255)
            {
                Record(c,Goal.Participation);
                if (!tie && exiled && exiled.Object && exiled.Object.IsCrewmate() && c.Ballot == exiled.PlayerId)
                    Record(c,Goal.Sacrifice);
            }
            c.NeedsSync = true;
            Sync(p!,c);
        }
    }

    [RegisterEvent(1500)]
    public static void Ability(TouAbilityEvent e)
    {
        if (e.Result?.Contains("fail", StringComparison.OrdinalIgnoreCase)==true ||
            e.Result?.Contains("block", StringComparison.OrdinalIgnoreCase)==true ||
            e.Result?.Contains("cancel", StringComparison.OrdinalIgnoreCase)==true) return;

        // SeerCompare raises the result only on the Seer's own client.
        // Forward the completed action, never either of the compared players.
        if (e.AbilityType == AbilityType.SeerComparisonResult && !MarmoSession.IsHost)
        {
            if (e.Player && e.Player.AmOwner && MarmoSession.InRound && !MeetingHud.Instance)
                ReportComparison(e.Player);
            return;
        }
        if (e.AbilityType is AbilityType.MonarchKnight or AbilityType.SonarTrack or AbilityType.MedicShield or
            AbilityType.SeerComparisonResult or AbilityType.ClericBarrier or AbilityType.WardenFortify or AbilityType.SentryPlaceCam or
            AbilityType.TrapperPlaceTrap or AbilityType.BlackmailerBlackmail or AbilityType.MorphlingMorph or
            AbilityType.TransporterTransport or AbilityType.BomberPlant or AbilityType.JanitorClean or
            AbilityType.PuppeteerControl or AbilityType.MinerPlaceVent or AbilityType.EngineerFix or
            AbilityType.BenefactorAegisSuccess or AbilityType.AltruistRevive or AbilityType.SwooperSwoop or
            AbilityType.HunterStalk or AbilityType.LookoutWatch or AbilityType.VeteranAlert or
            AbilityType.FairyProtect or AbilityType.MercenaryGuard or AbilityType.ArsonistDouse or
            AbilityType.GlitchInitialHack or AbilityType.GlitchMimic or AbilityType.PlaguebearerInfect or
            AbilityType.VampireBite or AbilityType.UndertakerDrag or AbilityType.EclipsalBlind or
            AbilityType.SpellslingerHex or AbilityType.OracleBless or AbilityType.PlumberFlush or
            AbilityType.DeputyCamp or AbilityType.ClericCleanse or
            AbilityType.PoliticianCampaign or AbilityType.TimeLordRewind)
        {
            if (e.AbilityType == AbilityType.ClericCleanse && e.Result == "0") return;
            Witness(e.Player);
        }
    }
    [RegisterEvent] public static void Murder(AfterMurderEvent e)
    {
        if (e.Source && e.Target && e.Source != e.Target && e.Target.Data && e.Target.Data.IsDead) Witness(e.Source);
    }
    internal static bool HasNearbyOwner(PlayerControl actor)
    {
        foreach (var owner in PlayerControl.AllPlayerControls)
            if (IsOwner(owner) && Near(owner,actor)) return true;
        return false;
    }

    internal static void Witness(PlayerControl actor)
    {
        if (!MarmoSession.IsHost || !MarmoSession.Alive(actor) || MeetingHud.Instance || !MarmoSession.InRound) return;
        foreach (var (id,c) in Cases)
        {
            if (c.Book.Active != Goal.Witness) continue;
            var p = MarmoSession.Player(id);
            if (IsOwner(p) && Near(p!,actor)) Record(c,Goal.Witness);
        }
    }

    public static void Tick()
    {
        if (Time.unscaledTime < NextTick || !MarmoSession.GameActive) return;
        NextTick = Time.unscaledTime + .15f;
        UpdateLabels();
        if (MarmoSession.IsHost && !MeetingHud.Instance && MarmoSession.InRound && Time.unscaledTime >= NextRoster)
        {
            NextRoster = Time.unscaledTime + .75f;
            EnsurePlayers();
        }
        if (MarmoSession.IsHost && Warm != null)
        {
            foreach (var (id,c) in Cases)
            {
                var p = MarmoSession.Player(id);
                if (!IsOwner(p)) continue;
                RefreshTarget(c);
                if (!MeetingHud.Instance && MarmoSession.InRound && !ExileController.Instance)
                {
                    if (c.Book.Active == Goal.Exploration)
                        foreach (var room in ShipStatus.Instance.AllRooms)
                            if (room && room.roomArea && room.roomArea.OverlapPoint(p!.GetTruePosition()))
                            { Record(c,Goal.Exploration,(int)room.RoomId); break; }
                    if (c.Book.Active == Goal.Emergency) CheckRepair(p!,c);
                }
                Sync(p!,c);
            }
        }
        if (MeetingHud.Instance) FlushReveals();
        if (MeetingHud.Instance && View != null)
        {
            if (Open && Local) ShowPrivate();
            foreach (var b in MiraAPI.MeetingAbilities.MeetingButtonManager.UntargetedButtons)
                if (b is EnigmaMeetingButton && b.Button)
                {
                    bool show = Open && Local && b.Enabled(PlayerControl.LocalPlayer.Data.Role);
                    if (b.Button!.gameObject.activeSelf != show) b.Button.gameObject.SetActive(show);
                }
        }
    }

    private static readonly (SystemTypes system,TaskTypes task)[] Repairs =
    [
        (SystemTypes.Reactor,TaskTypes.ResetReactor),(SystemTypes.Laboratory,TaskTypes.ResetSeismic),
        (SystemTypes.LifeSupp,TaskTypes.RestoreOxy),(SystemTypes.Comms,TaskTypes.FixComms),
        (SystemTypes.Electrical,TaskTypes.FixLights),(SystemTypes.HeliSabotage,TaskTypes.StopCharles)
    ];
    private static bool HasPanels() => ShipStatus.Instance.AllConsoles.ToArray().Any(panel =>
        panel && panel.TaskTypes != null && Repairs.Any(x=>panel.TaskTypes.Contains(x.task) && ShipStatus.Instance.Systems.ContainsKey(x.system)));
    private static void CheckRepair(PlayerControl player,Case c)
    {
        for (int i=0;i<Repairs.Length;i++)
        {
            var (system,task)=Repairs[i];
            if (!ShipStatus.Instance.Systems.TryGetValue(system,out var value) || value?.TryCast<IActivatable>() is not {} active) continue;
            int bit=1<<i;
            if (active.IsActive) { c.Systems |= bit; continue; }
            if ((c.Systems & bit)==0) continue;
            c.Systems &= ~bit;
            foreach (var panel in ShipStatus.Instance.AllConsoles)
                if (panel && panel.TaskTypes != null && panel.TaskTypes.Contains(task) &&
                    Vector2.Distance(player.GetTruePosition(),panel.transform.position) <= panel.UsableDistance+.2f)
                { Record(c,Goal.Emergency); return; }
        }
    }

    // A sabotage can be repaired between two HUD ticks. Sample both sides of
    // the actual system update on the host as well as the periodic fallback.
    private static void SampleRepairs(SystemTypes system)
    {
        if (Cases.Count == 0 || !MarmoSession.IsHost || !MarmoSession.InRound) return;
        if (!Repairs.Any(repair=>repair.system==system)) return;
        foreach (var (id,c) in Cases)
        {
            if (c.Book.Active != Goal.Emergency) continue;
            var player=MarmoSession.Player(id);
            if (IsOwner(player)) CheckRepair(player!,c);
        }
    }

    [HarmonyPrefix,HarmonyPatch(typeof(ShipStatus),nameof(ShipStatus.UpdateSystem),typeof(SystemTypes),typeof(PlayerControl),typeof(byte))]
    public static void BeforeSystemUpdate(SystemTypes __0) => SampleRepairs(__0);

    [HarmonyPostfix,HarmonyPatch(typeof(ShipStatus),nameof(ShipStatus.UpdateSystem),typeof(SystemTypes),typeof(PlayerControl),typeof(byte))]
    public static void AfterSystemUpdate(SystemTypes __0) => SampleRepairs(__0);

    [HarmonyPrefix,HarmonyPatch(typeof(ShipStatus),nameof(ShipStatus.UpdateSystem),typeof(SystemTypes),typeof(PlayerControl),typeof(Hazel.MessageReader))]
    public static void BeforeSystemMessage(SystemTypes __0) => SampleRepairs(__0);

    [HarmonyPostfix,HarmonyPatch(typeof(ShipStatus),nameof(ShipStatus.UpdateSystem),typeof(SystemTypes),typeof(PlayerControl),typeof(Hazel.MessageReader))]
    public static void AfterSystemMessage(SystemTypes __0) => SampleRepairs(__0);

    [HarmonyPrefix,HarmonyPatch(typeof(NetworkedPlayerInfo),nameof(NetworkedPlayerInfo.RpcSetTasks))]
    public static void Tasks(NetworkedPlayerInfo __instance,ref Il2CppStructArray<byte> __0)
    {
        if (!MarmoSession.IsHost || __instance.Role is not EnigmaRole || !ShipStatus.Instance) return;
        var ship=ShipStatus.Instance;
        var original=__0?.ToArray().ToHashSet() ?? new HashSet<byte>();
        var output=new List<byte>();
        var used=new HashSet<TaskTypes>();
        void Add(IEnumerable<NormalPlayerTask> pool,int amount)
        {
            if (amount<=0) return;
            foreach (var task in pool.Where(t=>t).OrderByDescending(t=>original.Contains((byte)t.Index)).ThenBy(_=>Rng.Next()))
            {
                if (!used.Add(task.TaskType)) continue;
                output.Add((byte)task.Index);
                if (--amount==0) break;
            }
        }
        Add(ship.CommonTasks.ToArray(),(int)Options.Common.Value);
        Add(ship.ShortTasks.ToArray(),(int)Options.Short.Value);
        Add(ship.LongTasks.ToArray(),(int)Options.Long.Value);
        __0 = new Il2CppStructArray<byte>(output.ToArray());
    }
}

