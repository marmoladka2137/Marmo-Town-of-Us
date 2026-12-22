using TownOfUs.Buttons;
using UnityEngine;

namespace TouMarmo.Buttons;

public sealed class DictatorStealButton : TownOfUsRoleButton<DictatorRole, PlayerControl>
{
    public override string Name => "Steal Vote";
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => new Color32(241, 161, 52, 255);
    public override LoadableAsset<Sprite> Sprite => MarmoAssets.Dictator;
    public override float Cooldown => DictatorRuntime.Options.Cooldown.Value;
    public override int MaxUses => DictatorRuntime.Limit;
    public override PlayerControl? GetTarget() => PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance,
        predicate: p => !DictatorRuntime.Taken(PlayerControl.LocalPlayer.PlayerId, p.PlayerId));
    public override bool CanUse() => base.CanUse() && DictatorRuntime.CanTake(PlayerControl.LocalPlayer, Target);
    public override void ClickHandler()
    {
        if (CanClick() && Target) DictatorRuntime.Request(PlayerControl.LocalPlayer, Target!);
    }
    protected override void OnClick() { }
    public override void FixedUpdateHandler(PlayerControl player)
    {
        if (player.Data?.Role is DictatorRole)
        {
            int left = Math.Max(0, MaxUses - DictatorRuntime.Used(player.PlayerId));
            if (UsesLeft != left) SetUses(left);
            if (DictatorRuntime.Used(player.PlayerId) > 0) SetTimer(DictatorRuntime.Remaining(player.PlayerId));
        }
        base.FixedUpdateHandler(player);
        DelayedRoleActions.Draw(this,player);
    }
}
