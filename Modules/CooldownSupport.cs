using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using TownOfUs.Options;
using TownOfUs.Buttons.Impostor;
using TownOfUs.Roles.Impostor;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TouMarmo.Modules;

// One adjustment path for Tune Up and Overtime. Keep authoritative role
// readiness deadlines in sync with ordinary client-side HUD timers.
public static class CooldownSupport
{
    private static float Shorten(float deadline, float seconds) =>
        OvertimeRules.ReduceDeadline(deadline, Time.time, seconds);

    private static float EffectiveScale(PlayerControl? player)
    {
        if (!player || SupportRoleRuntime.OvertimeMeetings(player!.PlayerId) == 0 || !player.Data) return 1f;
        return 1f - (player.GetModifier<OvertimeModifier>()?.Reduction ?? 0f);
    }

    private static bool BomberFuseLock(PlayerControl player) =>
        player.Data.Role is BomberRole && CustomButtonSingleton<BomberPlantButton>.Instance.EffectActive;

    // The logical timer is accelerated as work remaining at the normal rate.
    // Present the actual seconds remaining without changing readiness.
    public static float DisplayScale(PlayerControl? player, CustomActionButton? button = null)
    {
        float scale = EffectiveScale(player);
        if (scale >= 1f || !player || !player!.Data) return 1f;
        if (button == null) return BomberFuseLock(player) ? 1f : scale;
        if (button.EffectActive || button is SelfDestructButton ||
            button is CowboyShootButton && Western.WesternRuntime.Aiming(player) ||
            button is PapetirCreateButton or PelicanSwallowButton && DelayedRoleActions.Active(player))
            return 1f;
        return scale;
    }

    public static void Reduce(PlayerControl player, float seconds, bool overtime)
    {
        if (seconds <= 0 || !MarmoSession.Alive(player) || !player.Data.Role) return;
        // A Tune Up of 5 seconds means 5 real seconds, including when
        // the recipient's cooldown is already recovering faster.
        if (!overtime) seconds /= EffectiveScale(player);
        // These MTOU abilities check readiness on the host as well as in the
        // HUD. Adjust their stored deadline; never adjust activation duration,
        // battery, ability-use counts or a delayed action's execution time.
        switch (player.Data.Role)
        {
            case MechanicRole or LoanSharkRole:
                SupportRoleRuntime.ReduceCooldown(player, seconds);
                break;
            case BanditRole:
                var bandit = BanditRuntime.For(player);
                bandit.ReadyAt = Shorten(bandit.ReadyAt, seconds);
                break;
            case DoctorRole:
                var doctor = DoctorRuntime.For(player);
                doctor.ReadyAt = Shorten(doctor.ReadyAt, seconds);
                break;
            case ExorcistRole:
                var exorcist = ExorcistRuntime.For(player);
                exorcist.ReadyAt = Shorten(exorcist.ReadyAt, seconds);
                exorcist.DragReadyAt = Shorten(exorcist.DragReadyAt, seconds);
                break;
            case FurasRole:
                var fox = FurasRuntime.For(player);
                fox.ReadyAt = Shorten(fox.ReadyAt, seconds);
                fox.PlaceReadyAt = Shorten(fox.PlaceReadyAt, seconds);
                fox.KillReadyAt = Shorten(fox.KillReadyAt, seconds);
                break;
            case NecromancerRole:
                var corpse = NecromancerRuntime.For(player);
                corpse.ReadyAt = Shorten(corpse.ReadyAt, seconds);
                corpse.KillAt = Shorten(corpse.KillAt, seconds);
                break;
            case SweetsRole:
                var sweets = SweetsRuntime.For(player);
                sweets.ReadyAt = Shorten(sweets.ReadyAt, seconds);
                break;
            case GravediggerRole:
                var gravedigger = Gravedigger.GravediggerRuntime.For(player);
                gravedigger.ReadyAt = Shorten(gravedigger.ReadyAt, seconds);
                break;
            case PapetirRole: Papetir.PapetirRuntime.ReduceCooldown(player.PlayerId, seconds); break;
            case PelicanRole: Pelican.PelicanRuntime.ReduceCooldown(player.PlayerId, seconds); break;
            case ManipulatorRole: Manipulator.ManipulatorRuntime.ReduceCooldown(player.PlayerId, seconds); break;
            case PlumberRole: TownOfUs.Modules.Plumber.PlumberNailRuntime.ReduceCooldown(player.PlayerId, seconds); break;
            case SentryRole: Sentry.PlayerCameraRuntime.ReduceCooldown(player.PlayerId, seconds); break;
            case DictatorRole: DictatorRuntime.ReduceCooldown(player.PlayerId, seconds); break;
            case SurvivorRole: SurvivorAssessmentRuntime.ReduceCooldown(player.PlayerId, seconds); break;
            case CowboyRole: Western.WesternRuntime.ReduceCooldown(player.PlayerId, seconds); break;
            case EnigmaRole: EnigmaRuntime.ReduceCooldown(player, seconds); break;
        }

        if (!PlayerControl.LocalPlayer || PlayerControl.LocalPlayer.PlayerId != player.PlayerId) return;
        // Same local countdown mechanics as Overclocker. Leave paused timers
        // and timed effects untouched during the passive Overtime tick.
        bool pause = overtime && OptionGroupSingleton<VanillaTweakOptions>.Instance.CanPauseCooldown;
        // Bomber temporarily uses the native kill timer as an attack lock
        // during the fuse. It must retain the full lock until detonation.
        bool bombFuseLock = BomberFuseLock(player);
        if (!pause && !bombFuseLock && player.Data.Role.CanUseKillButton && player.killTimer > 0 && (!overtime || !player.inVent))
        {
            float remaining = Math.Max(0, player.killTimer - seconds);
            if (overtime) player.killTimer = remaining;
            else player.SetKillTimer(remaining);
        }
        if (pause) return;
        foreach (var button in CustomButtonManager.Buttons)
        {
            if (!button.Enabled(player.Data.Role) || button.EffectActive || button.Timer <= 0 ||
                (overtime && button.TimerPaused)) continue;
            // These buttons display a runtime deadline or a fixed countdown.
            // Their deadline was adjusted above, so touching the display
            // timer again would artificially advance it for one frame.
            if (UsesRuntimeTimer(button, player)) continue;
            if (overtime && player.inVent) continue;
            button.SetTimer(Math.Max(0, button.Timer - seconds));
        }
    }
    private static bool UsesRuntimeTimer(CustomActionButton button, PlayerControl player) =>
        button is MechanicTuneUpButton or LoanSharkLoanButton or PapetirCreateButton or PelicanSwallowButton
            or GravediggerBuryButton or ExorcistPrayerButton or FurasAttackButton
            or NecromancerControlButton or NecromancerCorpseKillButton or ManipulateButton
            or SweetsAbilityButton or SentryPlayerCameraButton or SurvivorCheckButton
            or CowboyShootButton or SelfDestructButton
        || button is DictatorStealButton && DictatorRuntime.Used(player.PlayerId) > 0
        || button is EnigmaInspectButton && EnigmaRuntime.Local && EnigmaRuntime.Ready > Time.time;
}
