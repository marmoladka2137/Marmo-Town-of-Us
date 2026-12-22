using Object = UnityEngine.Object;
using Reactor.Utilities;
using Reactor.Utilities.Attributes;
using TownOfUs.Roles.Neutral;
using TownOfUs.Utilities;
using UnityEngine;

namespace TownOfUs.Modules.Components;

[RegisterInIl2Cpp]
public sealed class SoulCollectibleBody : SoulCollectibleObject
{
	public DeadBody Body { get; set; }

	public SoulCollectibleBody(nint cppPtr)
		: base(cppPtr)
	{
	}

	public new void Awake()
	{
		base.Awake();
		Body = base.gameObject.GetComponent<DeadBody>();
		MainObject = base.gameObject;
	}

	public override void SetUpSoul(PlayerControl victim)
	{
		base.SetUpSoul(victim);
		SoulObject = Object.Instantiate(SoulCollectibleObject.GetSoulPrefab(victim.PlayerId), base.transform);
		SoulObject.transform.localPosition = new Vector3(-0.4f, 0.5f, 0f);
		SoulObject.transform.localScale = new Vector3(0.4f / base.transform.localScale.x, 0.4f / base.transform.localScale.y, 1f);
		SoulSprite = SoulObject.transform.GetChild(0).GetComponent<SpriteRenderer>();
		SoulSprite.color = SoulSprite.color.SetAlpha(0f);
		if (PlayerControl.LocalPlayer.Data.Role is SoulCollectorRole)
		{
			Coroutines.Start(SoulImportEffects.FadeInToTarget(SoulSprite, 0.65f));
		}
	}

	public override void Collect()
	{
		base.Collect();
		if (PlayerControl.LocalPlayer.Data.Role is SoulCollectorRole)
		{
			Coroutines.Start(SoulImportEffects.FadeOutToTarget(SoulSprite, 0.35f));
		}
	}

	public override void PostClear(bool fullClear)
	{
		if (base.WasCollected && !fullClear)
		{
			SoulCollectibleLoose.CreateLooseSoul(base.transform.position + new Vector3(0f, 0.2f, 0f), base.Player);
		}
		base.PostClear(fullClear);
	}
}
