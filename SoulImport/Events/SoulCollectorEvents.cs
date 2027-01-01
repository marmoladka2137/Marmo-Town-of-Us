using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using TownOfUs.Achievements;
using TownOfUs.Assets;
using TownOfUs.Buttons.Neutral;
using TownOfUs.Events.TouEvents;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Modules;
using TownOfUs.Modules.Components;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles.Neutral;
using TownOfUs.Utilities;
using UnityEngine;

namespace TownOfUs.Events.Neutral;

public static class SoulCollectorEvents
{
    [RegisterEvent(-500)]
    public static void ClearMeetingSouls(StartMeetingEvent e)
    {
        CustomButtonSingleton<SoulCollectorReapButton>.Instance.ClearRadius();
        SoulCollectibleObject.ClearAll();
    }

    [RegisterEvent]
    public static void ClearGameSouls(GameEndEvent e)
    {
        CustomButtonSingleton<SoulCollectorReapButton>.Instance.ClearRadius();
        CustomButtonSingleton<DeathReapButton>.Instance.Show = false;
        SoulCollectibleObject.ClearAll(true);
        SoulCollectorSync.Clear();
    }

	[RegisterEvent]
	public static void AfterMurderEventHandler(AfterMurderEvent @event)
	{
		PlayerControl target = @event.Target;
		if (!target || !target.HasModifier<ReapedModifier>())
		{
			return;
		}
		var soulCollectorRole = CustomRoleUtils.GetActiveRolesOfType<SoulCollectorRole>().FirstOrDefault();
		if (soulCollectorRole == null)
		{
			return;
		}
		var deadBody = @event.DeadBody;
		if (!(deadBody == null))
		{
			SoulCollectibleBody soulCollectibleBody = deadBody.gameObject.AddComponent<SoulCollectibleBody>();
			soulCollectibleBody.SetUpSoul(target);
			if (soulCollectorRole.Player.AmOwner)
			{
				Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.SoulCollector));
			}
		}
	}

	[RegisterEvent]
	public static void StartMeetingEventHandler(StartMeetingEvent @event)
	{
		List<ReapedModifier> list = ModifierUtils.GetActiveModifiers((ReapedModifier x) => x.Player && !x.Player.HasDied()).ToList();
		var soulCollectorRole = CustomRoleUtils.GetActiveRolesOfType<SoulCollectorRole>().FirstOrDefault();
		if (TouMarmo.Modules.MarmoSession.IsHost && soulCollectorRole != null)
		{
			SoulCollectorOptions instance = OptionGroupSingleton<SoulCollectorOptions>.Instance;
			if ((float)list.Count >= instance.LivingReapsToGainPassiveSoul.Value &&
                SoulCollectorSync.AwardPassive(soulCollectorRole.Player.PlayerId, @event.MeetingHud.GetInstanceID()))
			{
				soulCollectorRole.AddSoul();
			}
		}
		list.Do(delegate(ReapedModifier x)
		{
			x.RemoveSelf();
		});
	}

	[RegisterEvent]
	public static void EjectionEventHandler(EjectionEvent @event)
	{
		var deathRole = CustomRoleUtils.GetActiveRolesOfType<DeathRole>().FirstOrDefault();
		if (deathRole == null || !deathRole.Player || deathRole.TriggerEndGame)
		{
			return;
		}

		// Begin runs before the vote victim is marked dead. Use the final ejection result.
		var exiled = @event.ExileController?.initData?.networkedPlayer;
		deathRole.AboutToWin = !deathRole.Player.HasDied() && exiled?.PlayerId != deathRole.Player.PlayerId;
		if (!deathRole.AboutToWin)
		{
			return;
		}
		ScWinOptions deathWin = OptionGroupSingleton<SoulCollectorOptions>.Instance.DeathWin;
		if (!deathRole.Player.AmOwner)
		{
			return;
		}
		
		if (deathWin != ScWinOptions.Condemns)
		{
			return;
		}
		IEnumerable<PlayerControl> enumerable = PlayerControl.AllPlayerControls.ToArray().Where((PlayerControl x) => !x.HasDied() && !x.AmOwner);
		if (!enumerable.Any())
		{
			return;
		}
		foreach (PlayerControl item in enumerable)
		{
			item.AddModifier<MisfortuneTargetModifier>(Array.Empty<object>());
		}
		CustomButtonSingleton<DeathReapButton>.Instance.Show = true;
	}

	[RegisterEvent]
	public static void RoundStartEventHandler(RoundStartEvent @event)
	{
		if (@event.TriggeredByIntro)
		{
            if (TouMarmo.Modules.MarmoSession.IsHost) SoulCollectorSync.Clear();
			return;
		}
		var deathRole = CustomRoleUtils.GetActiveRolesOfType<DeathRole>().FirstOrDefault();
		SoulCollectorOptions instance = OptionGroupSingleton<SoulCollectorOptions>.Instance;
		if (deathRole == null || !deathRole.Player || !deathRole.AboutToWin)
		{
			return;
		}
		deathRole.AboutToWin = false;
		if (deathRole.Player.HasDied())
		{
			return;
		}
		deathRole.TriggerEndGame = true;
		if (deathRole.Player.AmOwner)
		{
			LobbyNotificationMessage notification = Helpers.CreateAndShowNotification("<b>" + MiraLocaleManager.Get("TownOfUsMira.Role.DeathVictoryMessageSelf").Replace("<role>", TownOfUsColors.Death.ToTextColor() + deathRole.GetRoleName() + "</color>") + "</b>", Color.white, new Vector3(0f, 1f, -20f), null, TouRoleIcons.Death);
			notification.AdjustNotification();
			PlayerControl.LocalPlayer.DelayExile();
			if (instance.DeathWin == ScWinOptions.Condemns)
			{
				CustomButtonSingleton<DeathReapButton>.Instance.SetActive(visible: true, deathRole);
				GameHistory.RpcUpdateLocalDeathHandler(PlayerControl.LocalPlayer, PlayerControl.LocalPlayer, "DiedToWinning", HudManagerHelper.Instance.CurrentRound, DeathHandlerOverride.SetTrue, "null", DeathHandlerOverride.SetTrue);
				LobbyNotificationMessage notification2 = Helpers.CreateAndShowNotification("<b>" + MiraLocaleManager.Get("TownOfUsMira.Role.DeathDrainFeedback") + "</b>", Color.white, new Vector3(0f, 0.85f, -20f));
				notification2.AdjustNotification();
			}
			else
			{
				GameHistory.RpcUpdateLocalDeathHandler(PlayerControl.LocalPlayer, PlayerControl.LocalPlayer, "DiedToWinning", HudManagerHelper.Instance.CurrentRound, DeathHandlerOverride.SetFalse, "null", DeathHandlerOverride.SetTrue);
			}
		}
		else
		{
			string text;
			LoadableAsset<Sprite> loadableAsset;
			if ((bool)instance.DeathAnonymizeWin)
			{
				text = MiraLocaleManager.Get("TouNeutAnonymousVictoryMessage");
				loadableAsset = TouRoleIcons.Neutral;
			}
			else
			{
				text = MiraLocaleManager.Get("TownOfUsMira.Role.DeathVictoryMessage").Replace("<role>", TownOfUsColors.Death.ToTextColor() + deathRole.GetRoleName() + "</color>");
				loadableAsset = TouRoleIcons.Death;
			}
			LobbyNotificationMessage notification3 = Helpers.CreateAndShowNotification(text.Replace("<player>", deathRole.Player.Data.PlayerName), Color.white, new Vector3(0f, 1f, -20f), null, loadableAsset);
			notification3.AdjustNotification();
		}
		PlayerStats playerStats = GameHistory.PlayerStats[deathRole.Player.PlayerId];
		playerStats.DeathString = MiraLocaleManager.Get("DiedToWinning");
		playerStats.RoundOfDeath = HudManagerHelper.Instance.CurrentRound;
		playerStats.DiedThisRound = false;
		playerStats.PlayerState = StoredPlayerState.Dead;
		playerStats.LockDeathInfo = true;
		new TouAbilityEvent(AbilityType.DeathWin, deathRole.Player).InvokeEvent();
		deathRole.Player.Exiled();
	}
}
