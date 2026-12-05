using MiraAPI.GameOptions;
using TownOfUs;
using MiraAPI.Modifiers;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TouMarmo.Modules.Swap;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modules;
using UnityEngine;

namespace TouMarmo.Modifiers;

public sealed class SwapModifier : TouGameModifier
{
    public SwapState State { get; } = new();
    private MeetingMenu? menu;
    private static readonly float[] MeetingSlots = { -.40f, -.95f, .15f, .70f };
    public int MeetingNumber { get; private set; }
    public override string IdPrefix => "TouMarmo.Modifier";
    public override string IdPart => "Swap";
    public override string ModifierName => "Swap";
    public override string ModifierNameLocale => "TouMarmo.Modifier.Swap";
    public override string ModifierMedDescriptionLocale => "TouMarmo.Modifier.Swap.MedDescription";
    public override string ModifierWikiDescriptionLocale => "TouMarmo.Modifier.Swap.WikiDescription";
    public override ModifierFaction FactionType => ModifierFaction.Universal;
    public override bool PreventsOtherModifiers => false;
    public override bool HideFromGuessing => false;
    public override LoadableAsset<Sprite>? ModifierIcon => TouAssets.SwapActive;
    public override ModifierUiConfiguration Configuration => new(TownOfUsColors.Swapper,
        TmpSpriteUtils.CreateSpriteAsset(TouAssets.SwapActive.LoadAsset(), "TouMarmo.Modifier.Swap", 1.45f));
    public override Color FreeplayFileColor => TownOfUsColors.Swapper;
    public override int GetAssignmentChance() => (int)OptionGroupSingleton<UniversalModifiersOptions>.Instance.SwapChance.Value;
    public override int GetAmountPerGame() => (int)OptionGroupSingleton<UniversalModifiersOptions>.Instance.SwapAmount.Value;
    public override string GetDescription() => State.Used ? "Your vote swap has been used." : "Swap two players' votes once per game.";

    public override void OnMeetingStart()
    {
        base.OnMeetingStart();
        ++MeetingNumber;
        State.ClearMeeting();
        CloseMenu();
        if (!Player.AmOwner || State.Used || Player.HasDied() || Player.HasModifier<JailedModifier>()) return;
        menu = new MeetingMenu(Player.Data.Role, Select, MeetingAbilityType.Toggle,
            LegacyAssets.IsLegacy ? LegacyAssets.SwapActive : TouAssets.SwapActive,
            LegacyAssets.IsLegacy ? LegacyAssets.SwapInactive : TouAssets.SwapInactive, IsExempt)
        {
            // Separate from the role's own meeting action, including Swapper.
            Position = new Vector3(-.40f, 0f, -3f)
        };
        menu.GenButtons(MeetingHud.Instance, true);
    }

    public override void Update()
    {
        base.Update();
        if (menu == null || !MeetingHud.Instance || State.Used) return;
        if (Player.AmOwner && CanSelect(Player))
        {
            var areas = MeetingHud.Instance.playerStates;
            var firstArea = areas.FirstOrDefault(x => x.PlayerId == State.First);
            var secondArea = areas.FirstOrDefault(x => x.PlayerId == State.Second);
            var first = firstArea && !IsExempt(firstArea!) ? State.First : (byte)255;
            var second = secondArea && !IsExempt(secondArea!) ? State.Second : (byte)255;
            if (first == 255) { first = second; second = 255; }
            if (first != State.First || second != State.Second) RpcSelect(Player, MeetingNumber, first, second);
        }
        // Role and modifier meeting hooks can run in either order. Place only
        // our buttons after both have been created; never move another role's UI.
        foreach (var slot in MeetingSlots)
        {
            if (MeetingMenu.Instances.Any(other => other != menu && other.Owner && other.Owner.Player == Player &&
                other.Buttons.Count > 0 && Mathf.Abs(other.Position.x - slot) < .5f)) continue;
            if (Mathf.Abs(menu.Position.x - slot) < .001f) return;
            menu.Position = new Vector3(slot, 0f, -3f);
            foreach (var button in menu.Buttons.Values)
                if (button) button.transform.localPosition = menu.Position;
            return;
        }
    }

    private static bool IsExempt(PlayerVoteArea area)
    {
        var target = GameData.Instance.GetPlayerById(area.PlayerId)?.Object;
        return !target || !target!.Data || target.Data.Disconnected || target.HasDied() || target.HasModifier<JailedModifier>();
    }

    private void Select(PlayerVoteArea area, MeetingHud meeting)
    {
        if (State.Used || !CanSelect(Player) || IsExempt(area)) return;
        var first = State.First;
        var second = State.Second;
        if (first == area.PlayerId) { first = second; second = 255; }
        else if (second == area.PlayerId) second = 255;
        else if (first == 255) first = area.PlayerId;
        else if (second == 255) second = area.PlayerId;
        else { first = second; second = area.PlayerId; }
        RpcSelect(Player, MeetingNumber, first, second);
    }

    internal static bool CanSelect(PlayerControl owner) => owner && owner.Data && !owner.Data.Disconnected &&
        !owner.HasDied() && !owner.HasModifier<JailedModifier>() && MeetingHud.Instance &&
        MeetingHud.Instance.state is MeetingHud.MeetingStates.NotVoted or MeetingHud.MeetingStates.Voted;

    [MethodRpc(1148, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcSelect(PlayerControl owner, int meetingNumber, byte first, byte second)
    {
        if (!CanSelect(owner) || owner.GetModifier<SwapModifier>() is not { } swap || swap.MeetingNumber != meetingNumber) return;
        var areas = MeetingHud.Instance.playerStates;
        var a = areas.FirstOrDefault(x => x.PlayerId == first);
        var b = areas.FirstOrDefault(x => x.PlayerId == second);
        if ((first != 255 && (!a || IsExempt(a!))) || (second != 255 && (!b || IsExempt(b!)))) return;
        if (!swap.State.Select(first, second)) return;
        if (owner.AmOwner && swap.menu != null)
        {
            foreach (var id in swap.menu.Actives.Keys.ToArray()) swap.menu.Actives[id] = id == first || id == second;
        }
    }

    [MethodRpc(1149, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcApplied(PlayerControl host, PlayerControl owner, int meetingNumber, byte first, byte second)
    {
        // Only the host's accepted vote calculation can spend the game use.
        // Carry the final pair too: other clients may receive this before the
        // selection RPC from its owner, on another reliable message stream.
        if (!host || !host.IsHost() || !owner || owner.GetModifier<SwapModifier>() is not { } swap ||
            swap.MeetingNumber != meetingNumber || !swap.State.Apply(first, second)) return;
        swap.CloseMenu();
    }

    internal void CloseMenu()
    {
        if (menu == null) return;
        menu.Dispose();
        MeetingMenu.Instances.Remove(menu);
        menu = null;
    }
    public override void OnDeath(DeathReason reason) { CloseMenu(); State.ClearMeeting(); base.OnDeath(reason); }
    public override void OnDeactivate() { CloseMenu(); State.ClearMeeting(); base.OnDeactivate(); }
}
