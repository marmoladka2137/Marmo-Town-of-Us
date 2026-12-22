using System;
using System.Collections.Generic;
using System.Linq;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using TownOfUs.Achievements;
using TownOfUs.Assets;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Modules.Components;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles.Neutral;
using TownOfUs.Utilities;
using UnityEngine;

namespace TownOfUs.Buttons.Neutral;

public sealed class SoulCollectorReapButton : TownOfUsRoleButton<SoulCollectorRole, PlayerControl>, ILegacyCapable
{
	public GameObject RadiusObject;

	public SpriteRenderer FadedRadius;

	public SpriteRenderer InnerRadius;

	public SpriteRenderer OuterRadius;

    internal void ClearRadius()
    {
        if (RadiusObject) UnityEngine.Object.Destroy(RadiusObject);
        RadiusObject = null!;
        FadedRadius = InnerRadius = OuterRadius = null!;
    }

	public override string Name => MiraLocaleManager.Get("TownOfUsMira.Role.SoulCollectorReap", "Reap");

	public override BaseKeybind Keybind => Keybinds.PrimaryAction;

	public override Color TextOutlineColor => TownOfUsColors.SoulCollector;

	public override float Cooldown => Math.Clamp(OptionGroupSingleton<SoulCollectorOptions>.Instance.ReapCooldown + TownOfUsTargetButton<PlayerControl>.MapCooldown, 5f, 120f);

	public override float EffectDuration => 0.5f;

	public override bool ZeroIsInfinite { get; set; } = true;

	public override int MaxUses => (int)OptionGroupSingleton<SoulCollectorOptions>.Instance.ReapUses.Value;

	public override ButtonUsesMode UsesMode => ButtonUsesMode.PerRound;

	public override LoadableAsset<Sprite> Sprite => LegacyAssets.IsLegacy ? LegacyNeutAssets.ReapSprite : SoulImportAssets.ReapSprite;

	public override bool UsableInDeath => true;

	public override bool CanUse()
	{
		if (GetTarget() != null && !PlayerControl.LocalPlayer.HasDied() && base.Timer <= 0f)
		{
			Vector3 position = PlayerControl.LocalPlayer.transform.position;
			position.z += 0.001f;
			if (!RadiusObject)
			{
				float value = OptionGroupSingleton<SoulCollectorOptions>.Instance.ReapRadius.Value;
				RadiusObject = UnityEngine.Object.Instantiate(SoulImportAssets.ScReapRadius.LoadAsset());
				RadiusObject.transform.GetChild(0).transform.localScale = new Vector3(value * ShipStatus.Instance.MaxLightRadius / 4f, value * ShipStatus.Instance.MaxLightRadius / 4f, value * ShipStatus.Instance.MaxLightRadius / 4f);
				FadedRadius = RadiusObject.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>();
				InnerRadius = RadiusObject.transform.GetChild(0).GetChild(1).GetComponent<SpriteRenderer>();
				OuterRadius = RadiusObject.transform.GetChild(0).GetChild(2).GetComponent<SpriteRenderer>();
			}
			RadiusObject.transform.position = position;
			RadiusObject.SetActive(value: true);
			float t = Mathf.PingPong(Time.time, 1f);
			float a = Mathf.Lerp(0.05f, 1f, t);
			Color color = FadedRadius.color;
			color.a = a;
			FadedRadius.color = color;
			float a2 = Mathf.Lerp(0f, 0.25f, t);
			Color color2 = InnerRadius.color;
			color2.a = a2;
			InnerRadius.color = color2;
			float a3 = Mathf.Lerp(0.1f, 0.375f, t);
			Color color3 = OuterRadius.color;
			color3.a = a3;
			OuterRadius.color = color3;
		}
		else if ((bool)RadiusObject)
		{
			RadiusObject.SetActive(value: false);
		}
		return base.CanUse();
	}

	public override PlayerControl? GetTarget()
	{
		return PlayerControl.LocalPlayer.GetClosestLivingPlayer(includeImpostors: true, OptionGroupSingleton<SoulCollectorOptions>.Instance.ReapRadius.Value * ShipStatus.Instance.MaxLightRadius, ignoreColliders: false, (PlayerControl x) => !x.HasModifier<ReapedModifier>());
	}

	protected override void OnClick()
	{
		if (!(base.Target == null))
		{
			Dictionary<byte, string> dictionary = (from x in Helpers.GetClosestPlayers(PlayerControl.LocalPlayer, OptionGroupSingleton<SoulCollectorOptions>.Instance.ReapRadius.Value * ShipStatus.Instance.MaxLightRadius)
				where !x.HasDied()
				select new KeyValuePair<byte, string>(x.PlayerId, x.Data.PlayerName)).ToDictionary((KeyValuePair<byte, string> x) => x.Key, (KeyValuePair<byte, string> x) => x.Value);
			if (dictionary.Count > 2 && HudManagerHelper.Instance.CurrentRound == 1)
			{
				
			}
			if (dictionary.Count == PlayerControl.AllPlayerControls.ToArray().Where((PlayerControl x) => !x.HasDied() && !x.AmOwner).Count() && HudManagerHelper.Instance.CurrentRound < 4)
			{
				
			}
			SoulCollectorRole.RpcReapPlayers(PlayerControl.LocalPlayer, dictionary);
		}
	}

	public override void OnEffectEnd()
	{
	}
}
