using HarmonyLib;
using TouMarmo.Events;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using TouMarmo.Modifiers;
using TownOfUs.Modifiers.Game.Assailant;
using UnityEngine;
namespace TouMarmo.Modules;
public static class MarmoSession
{
    private static bool inLobby;
    public static PlayerControl? Player(byte id)
    {
        foreach(var player in PlayerControl.AllPlayerControls) if(player && player.PlayerId==id) return player;
        return null;
    }
    public static bool Alive(PlayerControl? p) => p && p!.Data!=null && !p.Data.Disconnected && !p.HasDied();
    public static bool IsHost => PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.IsHost();
    public static bool InRound => FurasRuntime.InRound && AmongUsClient.Instance && (TutorialManager.InstanceExists || !AmongUsClient.Instance.IsGameOver);
    // Unlike InRound, meetings are part of an active game. Use this for
    // meeting abilities and faction chat without loosening movement guards.
    public static bool GameActive => !LobbyBehaviour.Instance && ShipStatus.Instance && AmongUsClient.Instance &&
        (TutorialManager.InstanceExists || AmongUsClient.Instance.GameState == InnerNet.InnerNetClient.GameStates.Started && !AmongUsClient.Instance.IsGameOver);
    public static void Notify(string text) => Helpers.CreateAndShowNotification(text,Color.white,new Vector3(0,1,-20));
    public static void Clear()
    {
        TouMarmo.Modules.Western.WesternRuntime.Clear();
        TouMarmo.Modules.BallisticShield.BallisticShieldRuntime.Clear();
        SurvivorTeamRuntime.Clear(); SurvivorAssessmentRuntime.Clear(); TouMarmo.Modules.Sentry.PlayerCameraRuntime.Clear(); DelayedRoleActions.Clear(); TouMarmo.Modules.Pelican.PelicanRuntime.Clear();
        TouMarmo.Modules.Papetir.PapetirRuntime.Reset();
        FurasRuntime.Clear();
        TouMarmo.Modules.Gravedigger.GravediggerRuntime.Clear();
        DoctorWardrobe.Clear();
        EchoRuntime.Clear();
        SupportRoleRuntime.Clear();
        TownOfUs.Modules.SoulCollectorSync.Clear();
        EnigmaRuntime.Clear();
        DictatorRuntime.Clear();
        AnalystRuntime.Clear(); HeavyHandRuntime.Clear();
        ChanceMisfireRuntime.Clear(); OneMoreChanceModifier.ClearHistory(); ProtectionRuntime.Clear(); DirtekBondRuntime.Clear(); NecromancerRuntime.Clear(); BanditRuntime.Clear(); DoctorRuntime.States.Clear(); ExecutionerChoice.Reset(); SweetsRuntime.Clear(); ExorcistRuntime.Clear();
    }
    [RegisterEvent] public static void End(GameEndEvent e) { FurasRuntime.Clear(); ChanceMisfireRuntime.Clear(); ProtectionRuntime.Clear(); DirtekBondRuntime.Clear(); NecromancerRuntime.Clear(); BanditRuntime.RestoreAll(); SweetsRuntime.Clear(); ExorcistRuntime.Clear(); }
    public static void Tick()
    {
        TownOfUs.Modules.Plumber.PlumberVentSense.Tick();
        TouMarmo.Modules.LobbyMimic.MimicRuntime.Tick();
        TouMarmo.Modules.Profile.CosmeticSelectionRuntime.Tick();
        TouMarmo.Modules.TrollLobby.TrollAnnouncements.Tick();
        var lobby=LobbyBehaviour.Instance || !ShipStatus.Instance;
        if(lobby){if(!inLobby) Clear(); inLobby=true; return;}
        inLobby=false;
        SupportRoleRuntime.Tick();
        ScaledGoalCompletion.Check();
        EchoRuntime.Tick();
        EnigmaRuntime.Tick();
        AnalystRuntime.Tick();
        // Practice dummies can spawn after TOU initializes its death history.
        // Its confirmed kill and revive handlers both index PlayerStats by player ID.
        if (TutorialManager.InstanceExists || TownOfUs.Modules.MultiplayerFreeplayMode.Enabled)
        {
            foreach (var player in PlayerControl.AllPlayerControls)
                if (player && player.Data && player.Data.Role && !TownOfUs.Modules.GameHistory.PlayerStats.ContainsKey(player.PlayerId))
                    TownOfUs.Modules.GameHistory.RegisterRole(player, player.Data.Role);
        }
        TouMarmo.Modules.Sentry.PlayerCameraRuntime.Tick(); DelayedRoleActions.Tick(); TouMarmo.Modules.Pelican.PelicanRuntime.Tick();
        TouMarmo.Modules.Gravedigger.GravediggerRuntime.Tick();
        DirtekBondRuntime.Tick(); BanditRuntime.Tick(); NecromancerRuntime.Tick(); DoctorRuntime.Tick();
        var host = IsHost;
        var players = PlayerControl.AllPlayerControls.ToArray();
        if (host && InRound)
        {
            SimpEvents.AssignMissingTargets(players);
            foreach (var player in players)
                if (player && player.Data?.Role != null && player.GetModifier<OneMoreChanceModifier>() is { } chance &&
                    !chance.IsModifierValidOn(player.Data.Role)) player.RpcRemoveModifier<OneMoreChanceModifier>();
        }
        // A shot modifier always retains the guessing ability, including mid-meeting grants.
        if (host)
            foreach (var player in players)
                if (Alive(player) && player.HasModifier<DoubleShotModifier>() && !player.GetModifierComponent().HasModifier<AssassinModifier>(true))
                    player.RpcAddModifier<AssassinModifier>();
        // Also enforce exclusivity when a different addon directly grants Double Shot.
        foreach(var p in players)
            if(p && p.HasModifier<TripleShotModifier>())
                foreach(var mod in p.GetModifiers<DoubleShotModifier>().Where(m=>m.GetType()==typeof(DoubleShotModifier)).ToArray())
                    p.GetModifierComponent().RemoveModifier(mod);
    }
}
[HarmonyPatch(typeof(HudManager),nameof(HudManager.Update))]
public static class MarmoSessionUpdate
{
    [HarmonyPostfix] public static void Postfix()
    {
        // Install one native HUD hook. Session transitions must precede role updates.
        ClientBuildGate.Tick();
        MarmoSession.Tick();
        Western.WesternRuntime.Tick();
        Manipulator.ManipulatorRuntime.Tick();
        Furas.FurasRuntime.Tick();
    }
}




