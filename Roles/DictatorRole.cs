using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TouMarmo.Assets;
using TouMarmo.Modules;
using TouMarmo.Options;
using TownOfUs.Roles;
using TownOfUs.Roles.Neutral;
using TownOfUs.Patches.Options;
using UnityEngine;

namespace TouMarmo.Roles;

public sealed class DictatorRole(IntPtr cppPtr) : NeutralRole(cppPtr), ITownOfUsRole
{
    public string IdPart => "Dictator";
    public string RoleNameLocale => "TouMarmo.Role.Dictator";
    public string RoleDescriptionLocale => "TouMarmo.Role.Dictator.IntroBlurb";
    public string RoleMedDescriptionLocale => "TouMarmo.Role.Dictator.MedDescription";
    public string RoleLongDescriptionLocale => "TouMarmo.Role.Dictator.TabDescription";
    public string RoleWikiDescriptionLocale => "TouMarmo.Role.Dictator.WikiDescription";
    public Color RoleColor => new Color32(241, 161, 52, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;
    public RoleAlignment RoleAlignment => RoleAlignment.NeutralBenign;
    public RoleOptionsGroup RoleOptionsGroup => TouRoleGroups.NeutralBenign;
    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = MarmoAssets.Dictator,
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(MarmoAssets.Dictator.LoadAsset(), "TouMarmo.Role.Dictator", 1.45f),
        OptionsScreenshot = TouBanners.NeutralRoleBanner,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        MaxRoleCount = 1,
        UseVanillaKillButton = false,
        CanUseVent = false,
    };

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        DictatorRuntime.Remove(player.PlayerId);
    }

    public override void Deinitialize(PlayerControl player)
    {
        DictatorRuntime.Remove(player.PlayerId);
        base.Deinitialize(player);
    }

    public override bool DidWin(GameOverReason reason) => DictatorRuntime.Won(Player, reason);
}
