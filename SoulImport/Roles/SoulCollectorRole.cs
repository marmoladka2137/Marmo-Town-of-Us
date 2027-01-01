using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AmongUs.GameOptions;
using CorsacCosmetics.Tools;
using HarmonyLib;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using Reactor.Utilities;
using TownOfUs.Assets;
using TownOfUs.Interfaces;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Modules;
using TownOfUs.Modules.Anims;
using TownOfUs.Modules.Wiki;
using TownOfUs.Options;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;
using UnityEngine;

namespace TownOfUs.Roles.Neutral;

public sealed class SoulCollectorRole : NeutralRole, ITownOfUsRole, ICustomRole, IOptionable, IWikiDiscoverable, IDoomable, ICrewVariant, IProgressTally, IContinuesGame
{
	public string ProgressOnSummaryNormal => string.Empty;

	public string ProgressOnSummaryDetailed => string.Empty;

	public int NumberOfSouls { get; set; }

	public RoleBehaviour CrewVariant => DestroyableSingleton<RoleManager>.Instance.GetRole((RoleTypes)RoleId.Get<DeputyRole>());

	public DoomableType DoomHintType => DoomableType.Fearmonger;

	public string IdPart => "SoulCollector";

	[HideFromIl2Cpp]
	public List<AdvancedWikiAbilityDescription> WikiAbilities => new List<AdvancedWikiAbilityDescription>(2)
	{
		new AdvancedWikiAbilityDescription(MiraLocaleManager.Get("TownOfUsMira.Role." + IdPart + "Reap", "Reap"), MiraLocaleManager.Get("MiraApi.AbilityType.Interaction"), MiraLocaleManager.Get("TownOfUsMira.Role." + IdPart + "Reap.WikiDescription"), TouNeutAssets.ReapSprite),
		new AdvancedWikiAbilityDescription(MiraLocaleManager.Get("TownOfUsMira.Role." + IdPart + "Collect", "Collect"), MiraLocaleManager.Get("MiraApi.AbilityType.Interaction"), MiraLocaleManager.Get("TownOfUsMira.Role." + IdPart + "Collect.WikiDescription"), SoulImportAssets.CollectSprite)
	};

	public Color RoleColor => TownOfUsColors.SoulCollector;

	public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

	public RoleAlignment RoleAlignment => RoleAlignment.NeutralEvil;

	public bool HasImpostorVision => OptionGroupSingleton<SoulCollectorOptions>.Instance.ImpostorVision;

	public CustomRoleConfiguration Configuration
	{
		get
		{
			CustomRoleConfiguration result = new CustomRoleConfiguration(this);
			result.IconTmp = TmpSpriteUtils.CreateSpriteAsset(SoulImportAssets.RoleIcon, "TouMira.Role.Neutral.SoulCollector", 1.45f);
			result.IntroSound = TouAudio.PhantomIntroSound;
			result.Icon = SoulImportAssets.RoleIcon;
			result.OptionsScreenshot = TouBanners.NeutralRoleBanner;
			result.MaxRoleCount = 1;
			result.CanUseVent = OptionGroupSingleton<SoulCollectorOptions>.Instance.CanVent;
			result.GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>();
			return result;
		}
	}

	public bool ContinuesGame => NumberOfSouls + 1 >= TouMarmo.Modules.DynamicRequirements.Effective(OptionGroupSingleton<SoulCollectorOptions>.Instance.SoulsNeededToWin.Value);

	public GameObject PlayerScythe { get; set; }

	public Animator? PlayerScytheAnimator { get; set; }

	public GameObject PlayerLantern { get; set; }

	public Animator? PlayerLanternAnimator { get; set; }

	public bool ShowOutfit { get; set; }

	public SoulCollectorRole(IntPtr cppPtr)
		: base(cppPtr)
	{
	}

	[HideFromIl2Cpp]
	public string GetSoulTally(SoulCollectorOptions opts)
	{
		int numberOfSouls = NumberOfSouls;
		int num = TouMarmo.Modules.DynamicRequirements.Effective(opts.SoulsNeededToWin.Value);
		Color yellow = Color.yellow;
		Color c = Color.yellow;
		if (numberOfSouls <= 0)
		{
			c = TownOfUsColors.ImpSoft;
		}
		else if (numberOfSouls >= num)
		{
			c = TownOfUsColors.Doomsayer;
		}
		else if (numberOfSouls > num / 2)
		{
			float num2 = (float)numberOfSouls * 0.4f / (float)num;
			Color doomsayer = TownOfUsColors.Doomsayer;
			c = new Color(doomsayer.r * num2 + yellow.r * (1f - num2), doomsayer.g * num2 + yellow.g * (1f - num2), doomsayer.b * num2 + yellow.b * (1f - num2));
		}
		else if (numberOfSouls < num / 2)
		{
			float num3 = (float)numberOfSouls * 0.9f / (float)num;
			Color impSoft = TownOfUsColors.ImpSoft;
			c = new Color(yellow.r * num3 + impSoft.r * (1f - num3), yellow.g * num3 + impSoft.g * (1f - num3), yellow.b * num3 + impSoft.b * (1f - num3));
		}
		return $"{c.ToTextColor()}({numberOfSouls}/{num})</color>";
	}

	public bool ProgressOnName(bool localDead, bool inMeeting, bool amOwner, out string progress)
	{
		SoulCollectorOptions instance = OptionGroupSingleton<SoulCollectorOptions>.Instance;
		if (amOwner || localDead)
		{
			progress = GetSoulTally(instance);
			return true;
		}
		progress = string.Empty;
		return false;
	}

	public void AddSoul()
	{
        if (!TouMarmo.Modules.MarmoSession.IsHost || Player.HasDied()) return;
		NumberOfSouls++;
        SoulCollectorSync.Publish(this);
        CheckTransformation();
	}

    private bool transformationPending;
    public void CheckTransformation()
    {
        if (transformationPending || !TouMarmo.Modules.MarmoSession.IsHost ||
            !TouMarmo.Modules.MarmoSession.Alive(Player) ||
            NumberOfSouls < TouMarmo.Modules.DynamicRequirements.Effective(OptionGroupSingleton<SoulCollectorOptions>.Instance.SoulsNeededToWin.Value)) return;
        transformationPending = true;
        Coroutines.Start(CoTransform());
	}

	[Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
	public IEnumerator CoTransform()
	{
		if (!MeetingHud.Instance)
		{
			yield return new WaitForSeconds(2.4f);
		}
        transformationPending = false;
		if (TouMarmo.Modules.MarmoSession.IsHost && Player.Data.Role == this)
		{
			RpcTriggerDeath(base.Player);
		}
	}

    public static void RpcTriggerDeath(PlayerControl player)
    {
        if (!TouMarmo.Modules.MarmoSession.IsHost || !TouMarmo.Modules.MarmoSession.GameActive ||
            !player || player.HasDied() || player.Data.Role is not SoulCollectorRole role ||
            role.NumberOfSouls < TouMarmo.Modules.DynamicRequirements.Effective(OptionGroupSingleton<SoulCollectorOptions>.Instance.SoulsNeededToWin.Value)) return;
        SoulCollectorSync.RpcTransformed(PlayerControl.LocalPlayer, player.PlayerId, role.NumberOfSouls);
    }

	public override void SpawnTaskHeader(PlayerControl playerControl)
	{
		if (playerControl.AmOwner)
		{
			ImportantTextTask orCreateTask = PlayerTask.GetOrCreateTask<ImportantTextTask>(playerControl);
			orCreateTask.Text = TownOfUsColors.Neutral.ToTextColor() + MiraLocaleManager.Get("NeutralEvilTaskHeader") + "</color>";
			orCreateTask.name = "NeutralRoleText";
		}
	}

	public string GetAdvancedDescription()
	{
		return MiraLocaleManager.Get("TownOfUsMira.Role." + IdPart + ".WikiDescription") + MiscUtils.AppendOptionsText(GetType());
	}

	public bool WinConditionMet()
	{
		return false;
	}

	public override bool CanUse(IUsable usable)
	{
		if (!GameManager.Instance.LogicUsables.CanUse(usable, base.Player))
		{
			return false;
		}
		var console = usable.TryCast<Console>();
		return console == null || console.AllowImpostor;
	}

	public override bool DidWin(GameOverReason gameOverReason)
	{
		SoulCollectorOptions instance = OptionGroupSingleton<SoulCollectorOptions>.Instance;
		bool flag = ModifierUtils.GetActiveModifiers((ReapedModifier x) => !x.Player.HasDied()).ToList().Count >= (int)instance.LivingReapsToGainPassiveSoul.Value;
		return NumberOfSouls + (flag ? 1 : 0) >= TouMarmo.Modules.DynamicRequirements.Effective(instance.SoulsNeededToWin.Value);
	}

    [MethodRpc(4970u, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcReapPlayers(PlayerControl player, Dictionary<byte, string> targets)
    {
        if (!TouMarmo.Modules.MarmoSession.IsHost || !TouMarmo.Modules.MarmoSession.InRound ||
            !player || player.HasDied() || player.inVent || player.Data.Role is not SoulCollectorRole) return;
        float range=OptionGroupSingleton<SoulCollectorOptions>.Instance.ReapRadius.Value*ShipStatus.Instance.MaxLightRadius;
        var accepted=MiraAPI.Utilities.Helpers.GetClosestPlayers(player,range)
            .Where(x=>x && !x.HasDied() && !x.HasModifier<ReapedModifier>() && targets.ContainsKey(x.PlayerId)).Select(x=>x.PlayerId).ToArray();
        if (accepted.Length>0) SoulCollectorSync.RpcReaped(PlayerControl.LocalPlayer,player.PlayerId,accepted);
    }

	public void PlayReapAnimation()
	{
		if (PlayerScythe && PlayerScytheAnimator != null)
		{
			PlayerScytheAnimator.SetTrigger("PlayAnimation");
		}
	}

	public void PlayCollectAnimation()
	{
		if (PlayerLantern && PlayerLanternAnimator != null)
		{
			PlayerLanternAnimator.SetTrigger("PlayAnimation");
		}
	}

	public void FixedUpdate()
	{
		if ((bool)base.Player && base.Player.Data.Role is SoulCollectorRole && !MeetingHud.Instance)
		{
			bool active = (!base.Player.IsConcealed() && ShowOutfit) || base.Player.AmOwner;
			if ((bool)PlayerScythe)
			{
				PlayerScythe.SetActive(active);
			}
			if ((bool)PlayerLantern)
			{
				PlayerLantern.SetActive(active);
			}
		}
	}

	public override void Initialize(PlayerControl player)
	{
		RoleBehaviourStubs.Initialize(this, player);
		if (base.Player.AmOwner && !LegacyAssets.IsLegacy)
		{
			DestroyableSingleton<HudManager>.Instance.ImpostorVentButton.graphic.sprite = SoulImportAssets.VentSprite.LoadAsset();
			DestroyableSingleton<HudManager>.Instance.ImpostorVentButton.buttonLabelText.SetOutlineColor(TownOfUsColors.SoulCollector);
		}
		GeneralOptions instance = OptionGroupSingleton<GeneralOptions>.Instance;
		var deadBody = UnityEngine.Object.FindObjectsOfType<DeadBody>().FirstOrDefault((DeadBody x) => x.ParentId == PlayerControl.LocalPlayer.PlayerId && !DestroyableSingleton<TutorialManager>.InstanceExists);
		var fakePlayer = FakePlayer.FakePlayers.FirstOrDefault((FakePlayer x) => x.PlayerId == PlayerControl.LocalPlayer.PlayerId && !DestroyableSingleton<TutorialManager>.InstanceExists);
		ShowOutfit = base.Player.AmOwner || (PlayerControl.LocalPlayer.HasDied() && instance.TheDeadKnow && !deadBody && !(fakePlayer?.body));
		PlayerScythe = AnimStore.SpawnAnimBody(base.Player, SoulImportAssets.SoulCollectorReap.LoadAsset(), shouldOffset: false, 0f, -0.3f, 0.1f);
		PlayerScytheAnimator = PlayerScythe.GetComponent<Animator>();
		PlayerLantern = AnimStore.SpawnAnimBody(base.Player, SoulImportAssets.SoulCollectorCollect.LoadAsset(), shouldOffset: false, 0f, -0.3f, -1.5f);
		PlayerLanternAnimator = PlayerLantern.GetComponent<Animator>();
	}

	public override void Deinitialize(PlayerControl targetPlayer)
	{
        if (targetPlayer.AmOwner)
            MiraAPI.Hud.CustomButtonSingleton<TownOfUs.Buttons.Neutral.SoulCollectorReapButton>.Instance.ClearRadius();
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
		TouRoleUtils.ClearTaskHeader(base.Player);
		if (base.Player.AmOwner && !LegacyAssets.IsLegacy)
		{
			DestroyableSingleton<HudManager>.Instance.ImpostorVentButton.graphic.sprite = TouAssets.VentSprite.LoadAsset();
			DestroyableSingleton<HudManager>.Instance.ImpostorVentButton.buttonLabelText.SetOutlineColor(TownOfUsColors.Impostor);
		}
		if ((bool)PlayerScythe)
		{
			PlayerScythe.Destroy();
			PlayerScytheAnimator = null;
		}
		if ((bool)PlayerLantern)
		{
			PlayerLantern.Destroy();
			PlayerLanternAnimator = null;
		}
	}
}
