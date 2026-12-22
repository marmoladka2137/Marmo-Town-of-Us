using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using UnityEngine;

namespace TouMarmo.Roles;
public sealed class MechanicRole(IntPtr ptr) : CrewmateRole(ptr), ITownOfUsRole
{
    public string IdPart => "Mechanic";
    public string RoleNameLocale => "TouMarmo.Role.Mechanic";
    public string RoleDescriptionLocale => RoleNameLocale + ".IntroBlurb";
    public string RoleMedDescriptionLocale => RoleNameLocale + ".MedDescription";
    public string RoleLongDescriptionLocale => RoleNameLocale + ".TabDescription";
    public string RoleWikiDescriptionLocale => RoleNameLocale + ".WikiDescription";
    public static Color Color => new Color32(17, 177, 174, 255);
    public Color RoleColor => Color;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateSupport;
    public RoleOptionsGroup RoleOptionsGroup => TouRoleGroups.CrewSup;
    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = SupportRoleAssets.Mechanic,
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(SupportRoleAssets.Mechanic.LoadAsset(), RoleNameLocale, 1.45f),
        OptionsScreenshot = TouBanners.CrewmateRoleBanner,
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
}
