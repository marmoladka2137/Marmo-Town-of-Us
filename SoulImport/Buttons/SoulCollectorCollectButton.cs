using System;
using System.Collections.Generic;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using TownOfUs.Achievements;
using TownOfUs.Assets;
using TownOfUs.Modules.Components;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TownOfUs.Buttons.Neutral;

public sealed class SoulCollectorCollectButton : TownOfUsRoleButton<SoulCollectorRole, SoulCollectibleObject>, ILegacyCapable
{
	public override string Name => MiraLocaleManager.Get("TownOfUsMira.Role.SoulCollectorCollect", "Collect");

	public override BaseKeybind Keybind => Keybinds.SecondaryAction;

	public override Color TextOutlineColor => TownOfUsColors.SoulCollector;

	public override float Cooldown => Math.Clamp(OptionGroupSingleton<SoulCollectorOptions>.Instance.CollectCooldown + TownOfUsTargetButton<SoulCollectibleObject>.MapCooldown, 5f, 120f);

	public override bool ZeroIsInfinite { get; set; } = true;

	public override int MaxUses => (int)OptionGroupSingleton<SoulCollectorOptions>.Instance.CollectUses.Value;

	public override ButtonUsesMode UsesMode => ButtonUsesMode.PerRound;

	public override LoadableAsset<Sprite> Sprite => LegacyAssets.IsLegacy ? LegacyNeutAssets.ReapSprite : SoulImportAssets.CollectSprite;

	public override bool UsableInDeath => true;

	public override void CreateButton(Transform parent)
	{
		base.CreateButton(parent);
		if (base.Button is null || !base.Button || !base.Button.usesRemainingSprite) return;
		base.Button.usesRemainingSprite.sprite = (LegacyAssets.IsLegacy ? TouAssets.BlankSprite : TouAssets.AbilityCounterBodySprite);
	}

	public override SoulCollectibleObject? GetTarget()
	{
		return GetNearestSoul(PlayerControl.LocalPlayer, PlayerControl.LocalPlayer.MaxReportDistance / 4f);
	}

	protected override void OnClick()
	{
		if (!(base.Target == null))
		{
			SoulCollectibleObject.RpcCollectSoul(PlayerControl.LocalPlayer, base.Target.Player.PlayerId);
			
		}
	}

	public static SoulCollectibleObject? GetNearestSoul(PlayerControl playerControl, float radius)
	{
		return GetNearestSouls(playerControl.GetTruePosition(), radius, Helpers.CreateFilter(Constants.NotShipMask)).Find((SoulCollectibleObject component) => (bool)component && !component.WasCollected);
	}

	public static System.Collections.Generic.List<SoulCollectibleObject> GetNearestSouls(Vector2 source, float radius, ContactFilter2D filter)
	{
		Il2CppSystem.Collections.Generic.List<Collider2D> list = new Il2CppSystem.Collections.Generic.List<Collider2D>();
		System.Collections.Generic.List<SoulCollectibleObject> list2 = new System.Collections.Generic.List<SoulCollectibleObject>();
		Physics2D.OverlapCircle(source, radius, filter, list);
		Il2CppSystem.Collections.Generic.List<Collider2D>.Enumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Collider2D current = enumerator.Current;
			if (current.gameObject.TryGetComponent<SoulCollectibleObject>(out var component))
			{
				list2.Add(component);
			}
		}
		return list2;
	}
}
