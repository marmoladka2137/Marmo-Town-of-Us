using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using TownOfUs.Interfaces;
using TownOfUs.Modifiers;
using TownOfUs.Options.Roles.Neutral;
using UnityEngine;

namespace TownOfUs.Roles.Neutral;

public sealed class SurvivorRole(IntPtr cppPtr)
    : NeutralRole(cppPtr), ITownOfUsRole, IWikiDiscoverable, IDoomable, IGuessable
{
    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        if (!playerControl.AmOwner)
        {
            return;
        }
        ImportantTextTask orCreateTask = PlayerTask.GetOrCreateTask<ImportantTextTask>(playerControl, 0);
        orCreateTask.Text = $"{TownOfUsColors.Neutral.ToTextColor()}{MiraLocaleManager.Get("NeutralBenignTaskHeader")}</color>";
        orCreateTask.name = "NeutralRoleText";
    }

    public DoomableType DoomHintType => DoomableType.Insight;
    public string IdPart => "Survivor";
    public string RoleMedDescriptionLocale => $"TownOfUsMira.Role.{IdPart}.TabDescription";

    public string GetAdvancedDescription()
    {
        return
            MiraLocaleManager.Get($"TownOfUsMira.Role.{IdPart}.WikiDescription") +
            MiscUtils.AppendOptionsText(GetType());
    }

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities
    {
        get
        {
            return
            [
                new("Check", "Learn a player's alignment at the next meeting.", MarmoAssets.SurvivorAssess),
                new("Join", "Join a checked player's eligible team during a meeting. Your choice is permanent.", MarmoAssets.SurvivorAssess)
            ];
        }
    }

    [HideFromIl2Cpp]
    public List<AdvancedWikiAbilityDescription> WikiAbilities
    {
        get
        {
            return
            [
                new("Check", MiraLocaleManager.Get("MiraApi.AbilityType.Interaction"), "Learn a player's alignment at the next meeting.", MarmoAssets.SurvivorAssess),
                new("Join", MiraLocaleManager.Get("MiraApi.AbilityType.Basic"), "Join a checked player's eligible team during a meeting. Your choice is permanent.", MarmoAssets.SurvivorAssess)
            ];
        }
    }

    public Color RoleColor => TownOfUsColors.Survivor;
    public ModdedRoleTeams Team => TouMarmo.Modules.SurvivorTeamRuntime.JoinedImpostors(Player)?ModdedRoleTeams.Impostor:ModdedRoleTeams.Custom;

    public RoleAlignment RoleAlignment => TouMarmo.Modules.SurvivorTeamRuntime.JoinedImpostors(Player)?RoleAlignment.ImpostorSupport:RoleAlignment.NeutralBenign;

    public bool? ForceShowRoleOnWiki => CanBeGuessed ? true : null;
    // This is so the role can be guessed without requiring it to be enabled normally
    public bool CanBeGuessed =>
        (MiscUtils.GetPotentialRoles()
             .Contains(RoleManager.Instance.GetRole((RoleTypes)RoleId.Get<FairyRole>())) &&
         OptionGroupSingleton<FairyOptions>.Instance.OnTargetDeath is BecomeOptions.Survivor)
        || (MiscUtils.GetPotentialRoles()
                .Contains(RoleManager.Instance.GetRole((RoleTypes)RoleId.Get<ExecutionerRole>())) &&
            OptionGroupSingleton<ExecutionerOptions>.Instance.OnTargetDeath is BecomeOptions.Survivor);

    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(TouRoleIcons.Survivor.LoadAsset(), "TouMira.Role.Neutral.Survivor", 1.45f),
        UseVanillaKillButton = false,
        IntroSound = TouAudio.ToppatIntroSound,
        Icon = TouRoleIcons.Survivor,
        OptionsScreenshot = TouBanners.NeutralRoleBanner,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>()
    };



    public override void Initialize(PlayerControl player)
    {
        TouMarmo.Modules.SurvivorTeamRuntime.Remove(player.PlayerId);
        TouMarmo.Modules.SurvivorAssessmentRuntime.Remove(player.PlayerId);
        RoleBehaviourStubs.Initialize(this, player);
        TeamType = RoleTeamTypes.Crewmate;

        if (Player.AmOwner && OptionGroupSingleton<SurvivorOptions>.Instance.ScatterOn)
        {
            Player.AddModifier<ScatterModifier>(OptionGroupSingleton<SurvivorOptions>.Instance.ScatterTimer.Value);
        }
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        TouMarmo.Modules.SurvivorTeamRuntime.Remove(targetPlayer.PlayerId);
        TouMarmo.Modules.SurvivorAssessmentRuntime.Remove(targetPlayer.PlayerId);
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        TouRoleUtils.ClearTaskHeader(Player);

        if (Player.AmOwner && OptionGroupSingleton<SurvivorOptions>.Instance.ScatterOn)
        {
            Player.RemoveModifier<ScatterModifier>();
        }
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        return TouMarmo.Modules.SurvivorTeamRuntime.DidWin(Player,gameOverReason);
    }


    public bool WinConditionMet()
    {
        if(TouMarmo.Modules.SurvivorTeamRuntime.Joined(Player))return false;
        var hasLivingHalters = MiscUtils.NKillersAliveCount > 0 ||
                               MiscUtils.ImpAliveCount > 0 || MiscUtils.CrewKillersAliveCount > 0 ||
                               (MiscUtils.GameHaltersAliveCount > 0 && Helpers.GetAlivePlayers().Count > 1)
                               || Helpers.GetAlivePlayers().All(x =>
                                   (x.IsCrewmate() || x.Is(RoleAlignment.NeutralBenign)) && !x.IsImpostorAligned());
        var survCount = CustomRoleUtils.GetActiveRolesOfType<SurvivorRole>().Count(x => !x.Player.HasDied());

        if (survCount == 0 || MiscUtils.NonGameEndingNeutralCount == 0 || Helpers.GetAlivePlayers().Count > 3 ||
            hasLivingHalters)
        {
            return false;
        }

        return true;
    }
}
