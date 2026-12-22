using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using UnityEngine;
namespace TouMarmo.Roles;

public sealed class AnalystRole(IntPtr ptr) : CrewmateRole(ptr), ITownOfUsRole
{
    public string IdPart => "Analyst";
    public string RoleNameLocale => "TouMarmo.Role.Analyst";
    public string RoleDescriptionLocale => RoleNameLocale + ".IntroBlurb";
    public string RoleMedDescriptionLocale => RoleNameLocale + ".MedDescription";
    public string RoleLongDescriptionLocale => RoleNameLocale + ".TabDescription";
    public string RoleWikiDescriptionLocale => RoleNameLocale + ".WikiDescription";
    public Color RoleColor => new Color32(80, 190, 217, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateInvestigative;
    public RoleOptionsGroup RoleOptionsGroup => TouRoleGroups.CrewInvest;
    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = AnalystHeavyHandAssets.Analyst,
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(AnalystHeavyHandAssets.Analyst.LoadAsset(), RoleNameLocale, 1.45f),
        OptionsScreenshot = TouBanners.CrewmateRoleBanner,
        MaxRoleCount = 3,
    };
    public override void Initialize(PlayerControl player) => RoleBehaviourStubs.Initialize(this, player);
}

