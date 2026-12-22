using System.Linq;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using TownOfUs.Assets;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Networking;
using TownOfUs.Utilities;
using UnityEngine;

namespace TownOfUs.Buttons.Neutral;

public sealed class DeathReapButton : TownOfUsButton, ILegacyCapable
{
	public override string Name => MiraLocaleManager.Get("TownOfUsMira.Role.Death.Condemn", "Condemn");

	public override BaseKeybind Keybind => Keybinds.PrimaryAction;

	public override Color TextOutlineColor => TownOfUsColors.SoulCollector;

	public override float Cooldown => 0.01f;

	public override LoadableAsset<Sprite> Sprite => LegacyAssets.IsLegacy ? LegacyNeutAssets.ReapSprite : SoulImportAssets.ReapSprite;

	public override ButtonLocation Location => ButtonLocation.BottomRight;

	public override bool ShouldPauseInVent => false;

	public override bool UsableInDeath => true;

	public bool Show { get; set; }

	public override bool Enabled(RoleBehaviour? role)
	{
		return Show && ModifierUtils.GetActiveModifiers<MisfortuneTargetModifier>().Any();
	}

	protected override void OnClick()
	{
		if ((bool)Minigame.Instance)
		{
			return;
		}
		CustomPlayerMenu playerMenu = CustomPlayerMenu.Create();
		playerMenu.PhoneUI.GetChild(0).GetComponent<SpriteRenderer>().material = PlayerControl.LocalPlayer.cosmetics.currentBodySprite.BodySprite.material;
		playerMenu.PhoneUI.GetChild(1).GetComponent<SpriteRenderer>().material = PlayerControl.LocalPlayer.cosmetics.currentBodySprite.BodySprite.material;
		playerMenu.Begin((PlayerControl plr) => !plr.HasDied() && plr.HasModifier<MisfortuneTargetModifier>() && !plr.HasModifier<InvulnerabilityModifier>() && !plr.AmOwner, delegate(PlayerControl? plr)
		{
			playerMenu.ForceClose();
			if (plr != null && ModifierUtils.GetActiveModifiers<MisfortuneTargetModifier>().Any())
			{
				PlayerControl.LocalPlayer.RpcGhostRoleMurder(plr);
				foreach (MisfortuneTargetModifier activeModifier in ModifierUtils.GetActiveModifiers<MisfortuneTargetModifier>())
				{
					activeModifier.RemoveSelf();
				}
				Show = false;
			}
		});
	}

	public override bool CanUse()
	{
		if (DestroyableSingleton<HudManager>.Instance.Chat.IsOpenOrOpening || (bool)MeetingHud.Instance)
		{
			return false;
		}
		return ModifierUtils.GetActiveModifiers<MisfortuneTargetModifier>().Any();
	}
}
