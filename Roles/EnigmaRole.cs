using MiraAPI.Patches.Stubs;
using TownOfUs.Interfaces;
using MiraAPI.Roles;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using UnityEngine;
namespace TouMarmo.Roles;
public sealed class EnigmaRole(IntPtr cppPtr) : CrewmateRole(cppPtr), ITownOfUsRole
{
    public string IdPart => "Enigma";
    public string RoleNameLocale => "TouMarmo.Role.Enigma";
    public string RoleDescriptionLocale => "TouMarmo.Role.Enigma.IntroBlurb";
    public string RoleMedDescriptionLocale => "TouMarmo.Role.Enigma.MedDescription";
    public string RoleLongDescriptionLocale => "TouMarmo.Role.Enigma.TabDescription";
    public string RoleWikiDescriptionLocale => "TouMarmo.Role.Enigma.WikiDescription";
    public Color RoleColor => new Color32(182, 125, 255, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateInvestigative;
    public RoleOptionsGroup RoleOptionsGroup => TouRoleGroups.CrewInvest;
    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = TouMarmo.Assets.MarmoAssets.Enigma,
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(TouMarmo.Assets.MarmoAssets.Enigma.LoadAsset(), "TouMarmo.Role.Enigma", 1.45f),
        OptionsScreenshot = TouBanners.CrewmateRoleBanner,
        MaxRoleCount = 1,
    };
    public override void Initialize(PlayerControl player) => RoleBehaviourStubs.Initialize(this, player);
}

