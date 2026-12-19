using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using TouMarmo.Modules.Pelican;
using TownOfUs.Roles;
using TownOfUs.Roles.Neutral;
using UnityEngine;
namespace TouMarmo.Roles;
public sealed class PelicanRole(IntPtr ptr) : NeutralRole(ptr), ITownOfUsRole, TownOfUs.Interfaces.IProgressTally
{
 public string IdPart=>"Pelican";
 public string RoleNameLocale=>"TouMarmo.Role.Pelican";
 public string RoleDescriptionLocale=>"TouMarmo.Role.Pelican.IntroBlurb";
 public string RoleMedDescriptionLocale=>"TouMarmo.Role.Pelican.MedDescription";
 public string RoleLongDescriptionLocale=>"TouMarmo.Role.Pelican.TabDescription";
 public string RoleWikiDescriptionLocale=>"TouMarmo.Role.Pelican.WikiDescription";
 public static Color Color=>new Color32(245,190,85,255);
 public Color RoleColor=>Color;
 public ModdedRoleTeams Team=>ModdedRoleTeams.Custom;
 public RoleAlignment RoleAlignment=>RoleAlignment.NeutralKilling;
 public RoleOptionsGroup RoleOptionsGroup=>TouRoleGroups.NeutralKiller;
 public bool HasImpostorVision=>true;
 public bool ProgressOnName(bool localDead,bool inMeeting,bool amOwner,out string progress)
 {progress=(amOwner||localDead)&&Player?$"({PelicanRuntime.Count(Player.PlayerId)}/{PelicanRuntime.Required})":string.Empty;return progress.Length>0;}
 public string ProgressOnSummaryNormal=>string.Empty;
 public string ProgressOnSummaryDetailed=>string.Empty;
 public CustomRoleConfiguration Configuration=>new(this){Icon=PelicanAssets.Swallow,
  IconTmp=TmpSpriteUtils.CreateSpriteAsset(PelicanAssets.Swallow.LoadAsset(),"TouMarmo.Role.Pelican",1.45f),
  OptionsScreenshot=TouBanners.NeutralRoleBanner,GhostRole=(RoleTypes)RoleId.Get<NeutralGhostRole>(),
  TasksCountForProgress=false,
  UseVanillaKillButton=false,CanUseVent=OptionGroupSingleton<PelicanOptions>.Instance.CanVent.Value,MaxRoleCount=1};
 public override void SpawnTaskHeader(PlayerControl p)
 {
  if(!p.AmOwner)return;
  var task=PlayerTask.GetOrCreateTask<ImportantTextTask>(p,0);
  task.Text=$"{TownOfUs.TownOfUsColors.Neutral.ToTextColor()}{MiraLocaleManager.Get("NeutralKillingTaskHeader")}</color>";
  task.name="NeutralRoleText";
 }
 public override void Initialize(PlayerControl p)=>RoleBehaviourStubs.Initialize(this,p);
 public override void Deinitialize(PlayerControl p){PelicanRuntime.Remove(p.PlayerId);base.Deinitialize(p);}
 public bool WinConditionMet()
 {
  if(!MarmoSession.Alive(Player))return false;
  var count=CustomRoleUtils.GetActiveRolesOfType<PelicanRole>().Count(r=>MarmoSession.Alive(r.Player));
  return MiscUtils.KillersAliveCount>0 && MiscUtils.KillersAliveCount<=count && count>=MiscUtils.GetImpactfulLivingPlayers().Count-count;
 }
 public bool MetWinCon=>WinConditionMet();
 public override bool DidWin(GameOverReason reason)=>WinConditionMet();
}
