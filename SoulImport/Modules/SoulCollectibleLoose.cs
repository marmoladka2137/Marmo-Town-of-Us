using Object = UnityEngine.Object;
using Reactor.Utilities;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace TownOfUs.Modules.Components;

[RegisterInIl2Cpp]
public sealed class SoulCollectibleLoose : SoulCollectibleObject
{
	public SoulCollectibleLoose(nint cppPtr)
		: base(cppPtr)
	{
	}

	public static void CreateLooseSoul(Vector3 position, PlayerControl victim)
	{
		GameObject gameObject = Object.Instantiate(SoulCollectibleObject.GetSoulPrefab(victim.PlayerId));
		SoulCollectibleLoose soulCollectibleLoose = gameObject.AddComponent<SoulCollectibleLoose>();
		soulCollectibleLoose.SoulObject = gameObject;
		soulCollectibleLoose.SetUpSoul(victim);
		gameObject.transform.position = position;
	}

	public new void Awake()
	{
		base.Awake();
		MainObject = base.gameObject;
		SoulSprite = base.transform.GetChild(0).GetComponent<SpriteRenderer>();
	}
}
