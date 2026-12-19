using TownOfUs.Buttons;
using UnityEngine;

namespace TouMarmo.Buttons;

public sealed class EnigmaInspectButton : TownOfUsRoleButton<EnigmaRole,PlayerControl>
{
    public override string Name => "Inspect";
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => new Color32(182,125,255,255);
    public override LoadableAsset<Sprite> Sprite => MarmoAssets.Enigma;
    public override float Cooldown => EnigmaRuntime.Options.Cooldown.Value;
    public override PlayerControl? GetTarget() => PlayerControl.LocalPlayer.GetClosestLivingPlayer(true,Distance);
    public override bool CanUse() => EnigmaRuntime.Local && EnigmaRuntime.View is {Published:false,Stage:<4} && Time.time>=EnigmaRuntime.Ready && base.CanUse();
    protected override void OnClick() { if (Target) EnigmaRuntime.Send(0,Target!.PlayerId); }
    public override void FixedUpdateHandler(PlayerControl player)
    {
        if (EnigmaRuntime.Local && EnigmaRuntime.Ready > Time.time) SetTimer(EnigmaRuntime.Ready-Time.time);
        base.FixedUpdateHandler(player);
    }
}
