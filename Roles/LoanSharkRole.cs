using AmongUs.GameOptions;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Modifiers;
using TownOfUs.Roles;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TouMarmo.Roles;
public sealed class LoanSharkRole(IntPtr ptr) : NeutralRole(ptr), ITownOfUsRole, TownOfUs.Interfaces.IProgressTally
{
    public string IdPart => "LoanShark";
    public string RoleNameLocale => "TouMarmo.Role.LoanShark";
    public string RoleDescriptionLocale => RoleNameLocale + ".IntroBlurb";
    public string RoleMedDescriptionLocale => RoleNameLocale + ".MedDescription";
    public string RoleLongDescriptionLocale => RoleNameLocale + ".TabDescription";
    public string RoleWikiDescriptionLocale => RoleNameLocale + ".WikiDescription";
    public static Color Color => new Color32(225, 148, 42, 255);
    public Color RoleColor => Color;
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;
    public RoleAlignment RoleAlignment => RoleAlignment.NeutralOutlier;
    public RoleOptionsGroup RoleOptionsGroup => TouRoleGroups.NeutralOutlier;
    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = SupportRoleAssets.LoanShark,
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(SupportRoleAssets.LoanShark.LoadAsset(), RoleNameLocale, 1.45f),
        OptionsScreenshot = TouBanners.NeutralRoleBanner,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        UseVanillaKillButton = false,
        TasksCountForProgress = false,
        CanUseVent = false,
        MaxRoleCount = 3,
    };
    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        SupportRoleRuntime.ResetOwner(player.PlayerId);
    }
    public override void Deinitialize(PlayerControl player)
    {
        SupportRoleRuntime.ResetOwner(player.PlayerId);
        base.Deinitialize(player);
    }
    public bool ProgressOnName(bool localDead, bool inMeeting, bool amOwner, out string progress)
    {
        progress = (amOwner || localDead) && Player ? $"({SupportRoleRuntime.Points(Player.PlayerId)}/{SupportRoleRuntime.LoanRequired})" : string.Empty;
        return progress.Length > 0;
    }
    public string ProgressOnSummaryNormal => string.Empty;
    public string ProgressOnSummaryDetailed => string.Empty;
    public bool WinConditionMet() => LoanCompletion.EndsGame(SupportRoleRuntime.Loan.AfterRequiredLoans) &&
        MarmoSession.Alive(Player) && (Player.HasModifier<LoanSharkVictoryModifier>() || SupportRoleRuntime.Points(Player.PlayerId) >= SupportRoleRuntime.LoanRequired);
    public bool MetWinCon => LoanCompletion.GrantsWin(SupportRoleRuntime.Loan.AfterRequiredLoans) &&
        Player && Player.Data && !Player.Data.Disconnected && (Player.HasModifier<LoanSharkVictoryModifier>() || SupportRoleRuntime.Points(Player.PlayerId) >= SupportRoleRuntime.LoanRequired);
    public override bool DidWin(GameOverReason reason) => Player && Player.Data && !Player.Data.Disconnected &&
        LoanCompletion.GrantsWin(SupportRoleRuntime.Loan.AfterRequiredLoans) && (Player.HasModifier<LoanSharkVictoryModifier>() || SupportRoleRuntime.Points(Player.PlayerId) >= SupportRoleRuntime.LoanRequired);
}
