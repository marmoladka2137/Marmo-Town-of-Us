using System;
using System.Linq;
using System.Text;
using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities.Extensions;
using TownOfUs.Assets;
using TownOfUs.Interfaces;
using TownOfUs.Modifiers;
using TownOfUs.Modules.Wiki;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Utilities;
using UnityEngine;

namespace TownOfUs.Roles.Neutral;

public sealed class DeathRole : NeutralRole, ITownOfUsRole, ICustomRole, IOptionable, IWikiDiscoverable, IDoomable, IUnguessable, IUnguessableBasic, IAnnounceableKill, IContinuesGame
{
	public bool? ForceShowRoleOnWiki => MiscUtils.GetPotentialRoles().Contains(AppearAs) ? new bool?(true) : ((bool?)null);

	public bool Announced { get; set; }

	public bool IsDraftable => false;

	public DoomableType DoomHintType => DoomableType.Fearmonger;

	public string YouAreText => MiraLocaleManager.Get("YouAre");

	public string YouWereText => MiraLocaleManager.Get("YouWere");

	public string IdPart => "Death";

	public string RoleMedDescriptionLocale => "TownOfUsMira.Role." + IdPart + ".TabDescription";

	public Color RoleColor => TownOfUsColors.Death;

	public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

	public RoleAlignment RoleAlignment => RoleAlignment.NeutralEvil;

	public bool HasImpostorVision => true;

	public bool ContinuesGame => !base.Player.HasDied();

	public CustomRoleConfiguration Configuration
	{
		get
		{
			CustomRoleConfiguration result = new CustomRoleConfiguration(this);
			result.IconTmp = TmpSpriteUtils.CreateSpriteAsset(SoulImportAssets.DeathIcon, "TouMira.Role.Neutral.Death", 1.45f);
			result.HideSettings = true;
			result.CanModifyChance = false;
			result.DefaultChance = 0;
			result.DefaultRoleCount = 0;
			result.MaxRoleCount = 0;
			result.IntroSound = TouAudio.PhantomIntroSound;
			result.Icon = SoulImportAssets.DeathIcon;
			result.GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>();
			return result;
		}
	}

	public bool TriggerEndGame { get; set; }

	public bool AboutToWin { get; set; }

	public bool MetWinCon => TriggerEndGame;

	public bool IsGuessable => false;

	private bool SurvivedMeeting => TriggerEndGame ||
		(AboutToWin && !Player.HasDied() && !MeetingHud.Instance && !ExileController.Instance);

	public RoleBehaviour AppearAs => DestroyableSingleton<RoleManager>.Instance.GetRole((RoleTypes)RoleId.Get<SoulCollectorRole>());

	public DeathRole(IntPtr cppPtr)
		: base(cppPtr)
	{
	}

	public void AnnounceKill(PlayerControl source, PlayerControl victim)
	{
		bool value = OptionGroupSingleton<SoulCollectorOptions>.Instance.DeathAnonymizeWin.Value;
		string text = (value ? MiraLocaleManager.Get("TownOfUsMira.Role.AnonymousVictoryKillNotif").Replace("<source>", source.Data.PlayerName) : MiraLocaleManager.Get("TownOfUsMira.Role.DeathDrainNotif"));
		LobbyNotificationMessage lobbyNotificationMessage = Helpers.CreateAndShowNotification("<b>" + text.Replace("<victim>", victim.Data.PlayerName) + "</b>", Color.white, new Vector3(0f, 2f, -20f), null, value ? TouRoleIcons.Neutral : SoulImportAssets.DeathIcon);
		lobbyNotificationMessage.AdjustNotification();
		lobbyNotificationMessage.alphaTimer = 5f;
	}

	public string GetAmountText(int amount, int chance, string source)
	{
		return $"Transforms from {AppearAs.GetRoleName()} ({source})";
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
		return SurvivedMeeting && OptionGroupSingleton<SoulCollectorOptions>.Instance.DeathWin == ScWinOptions.EndsGame;
	}

	public override bool DidWin(GameOverReason gameOverReason)
	{
		return SurvivedMeeting;
	}

	[HideFromIl2Cpp]
	public StringBuilder SetTabText()
	{
        var text=new StringBuilder();
        text.AppendLine($"{RoleColor.ToTextColor()}{YouAreText}<b> {this.GetRoleName()},‎ ‎ ‎ \n<size=80%>{this.GetRoleIntroBlurb()}</size></b></color>");
        text.AppendLine($"<size=60%>{MiraLocaleManager.Get("Alignment")}: <b>{MiscUtils.GetParsedRoleAlignment(RoleAlignment,coloredText:true)}</b></size>");
        text.Append("<size=70%>");
        text.AppendLine(this.GetRoleLongDescription());
        return text;
	}

	public override void Initialize(PlayerControl player)
	{
		RoleBehaviourStubs.Initialize(this, player);
		if (!base.Player.HasModifier<InvulnerabilityModifier>())
		{
			base.Player.AddModifier<InvulnerabilityModifier>(new object[3] { false, false, false });
		}
		if ((bool)MeetingHud.Instance)
		{
			SetUpNotif();
		}
	}

	public override void Deinitialize(PlayerControl targetPlayer)
	{
		RoleBehaviourStubs.Deinitialize(this, targetPlayer);
		TouRoleUtils.ClearTaskHeader(base.Player);
		base.Player.TryRemoveModifier<InvulnerabilityModifier>();
		if (!base.Player.HasModifier<BasicGhostModifier>() && TriggerEndGame)
		{
			base.Player.AddModifier<BasicGhostModifier>(Array.Empty<object>());
		}
	}

	public override void OnMeetingStart()
	{
		RoleBehaviourStubs.OnMeetingStart(this);
		SetUpNotif();
	}

	public void SetUpNotif()
	{
		if (!Announced)
		{
			Announced = true;
			string nameText = $"<color=#{TownOfUsColors.SoulCollector.ToHtmlStringRGBA()}>{MiraLocaleManager.Get("TownOfUsMira.Role.DeathMessageTitle")}</color>";
			string text = MiraLocaleManager.Get("TownOfUsMira.Role.DeathAnnounceMessage");
			LobbyNotificationMessage notification = Helpers.CreateAndShowNotification("<b>" + text.Replace("<role>", TownOfUsColors.Death.ToTextColor() + this.GetRoleName() + "</color>") + "</b>", Color.white, new Vector3(0f, 1f, -20f), null, SoulImportAssets.DeathIcon);
			notification.AdjustNotification();
			SoulCollectorOptions instance = OptionGroupSingleton<SoulCollectorOptions>.Instance;
			string text2 = "InstaWin";
			if (instance.DeathWin == ScWinOptions.Nothing)
			{
				text2 = "Nothing";
			}
			else if (instance.DeathWin == ScWinOptions.Condemns)
			{
				text2 = "DrainSoul";
			}
			text2 = MiraLocaleManager.Get("TownOfUsMira.Role.DeathAnnounceMessage." + text2);
			text = text + "\n\n" + text2;
			SoulImportAnnouncement.Show(PlayerControl.LocalPlayer.Data, nameText, text.Replace("<role>", MiscUtils.GetReliableHyperlinkText(this)));
		}
	}

	public override bool CanUse(IUsable usable)
	{
		if (!GameManager.Instance.LogicUsables.CanUse(usable, base.Player))
		{
			return false;
		}
		Console console = usable.TryCast<Console>();
		return console == null || console.AllowImpostor;
	}
}
