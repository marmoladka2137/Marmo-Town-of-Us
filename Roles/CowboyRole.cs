using MiraAPI.GameOptions;
using MiraAPI.Roles;
using TownOfUs.Roles;
using TownOfUs.Roles.Impostor;
using UnityEngine;
namespace TouMarmo.Roles;
public sealed class CowboyRole(IntPtr ptr):ImpostorRole(ptr),ITownOfUsRole
{
    public string IdPart=>"Cowboy";
    public Color RoleColor=>TownOfUs.TownOfUsColors.Impostor;
    public ModdedRoleTeams Team=>ModdedRoleTeams.Impostor;
    public RoleAlignment RoleAlignment=>RoleAlignment.ImpostorKilling;
    public bool HasImpostorVision=>false;
    public CustomRoleConfiguration Configuration=>new(this){Icon=WesternAssets.Cowboy,
        IconTmp=TmpSpriteUtils.CreateSpriteAsset(WesternAssets.Cowboy.LoadAsset(),"TouMarmo.Role.Cowboy",1.45f),
        OptionsScreenshot=TouBanners.ImpostorRoleBanner,UseVanillaKillButton=false,CanUseVent=true,MaxRoleCount=1};
}
