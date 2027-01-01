using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MiraAPI.Modifiers;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Modules;
using TownOfUs.Assets;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TownOfUs.Modules.Components;

public abstract class SoulCollectibleObject : MonoBehaviour
{
	public static readonly List<SoulCollectibleObject> _collectableSouls = new List<SoulCollectibleObject>();

	public static readonly List<SoulCollectibleObject> _soulsToRemove = new List<SoulCollectibleObject>();

	public GameObject MainObject;

	public GameObject SoulObject;

	public SpriteRenderer SoulSprite;

	public PlayerControl Player { get; set; }

	public bool WasCollected { get; set; }

	protected SoulCollectibleObject(nint cppPtr)
		: base(cppPtr)
	{
	}

	public static GameObject GetSoulPrefab(int playerId)
	{
		int num = playerId % 2;
		int num2 = num;
		if (num2 == 1)
		{
			return SoulImportAssets.LooseSoul2;
		}
		return SoulImportAssets.LooseSoul1;
	}

	public void Awake()
	{
		_collectableSouls.Add(this);
	}

	public void OnDestroy()
	{
		_collectableSouls.Remove(this);
	}

    [MethodRpc(4971u, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcCollectSoul(PlayerControl collector, int id)
    {
        if (!TouMarmo.Modules.MarmoSession.IsHost || !TouMarmo.Modules.MarmoSession.InRound ||
            !collector || collector.HasDied() || collector.Data.Role is not SoulCollectorRole role) return;
        var soul=_collectableSouls.FirstOrDefault(x=>x && x.Player && x.Player.PlayerId==id && !x.WasCollected);
        if (!soul || SoulCollectorSync.Collected((byte)id) ||
            Vector2.Distance(collector.GetTruePosition(), soul!.transform.position) > collector.MaxReportDistance / 4f) return;
        soul.Collect();
        role.AddSoul();
        SoulCollectorSync.Publish(role, id);
    }

	public virtual void Collect()
	{
		WasCollected = true;
		if (Player.TryGetModifier(out ReapedModifier? modifier, (Func<ReapedModifier, bool>?)null))
		{
			modifier.WasCollected = true;
		}
	}

	public virtual void SetUpSoul(PlayerControl victim)
	{
		Player = victim;
        WasCollected = SoulCollectorSync.Collected(victim.PlayerId);
		if (victim.TryGetModifier(out ReapedModifier? modifier, (Func<ReapedModifier, bool>?)null))
		{
			WasCollected |= modifier.WasCollected;
		}
	}

	public virtual void Clear(bool fullClear)
	{
		if (!fullClear)
		{
			_soulsToRemove.Add(this);
		}
	}

	public virtual void PostClear(bool fullClear)
	{
		if ((bool)MainObject)
		{
			UnityEngine.Object.Destroy(MainObject);
		}
	}

	public static void ClearAll(bool fullClear = false)
	{
		_collectableSouls.ToArray().Do(delegate(SoulCollectibleObject x)
		{
			x.Clear(fullClear);
		});
		_soulsToRemove.Do(delegate(SoulCollectibleObject x)
		{
			x.PostClear(fullClear);
		});
		_soulsToRemove.Clear();
		if (fullClear)
		{
            foreach(var soul in _collectableSouls.ToArray()) if(soul) soul.PostClear(true);
			_collectableSouls.Clear();
		}
	}
}
