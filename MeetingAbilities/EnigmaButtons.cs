using MiraAPI.MeetingAbilities;
using UnityEngine;
namespace TouMarmo.MeetingAbilities;

[MiraAPI.PluginLoading.MiraIgnore]
public abstract class EnigmaMeetingButton : MeetingActionButton
{
    protected abstract int Index { get; }
    public override string Name => Index < 0 ? "Reveal" : $"#{Index+1}";
    public override float Cooldown => .01f;
    public override bool DisableUponUse => false;
    public override bool DisableUponVoting => false;
    public override bool HideUponWrapUp => true;
    public override LoadableAsset<Sprite> Sprite => Index < 0 ? TouAssets.RevealButtonSprite : MarmoAssets.Enigma;
    public override Color TextOutlineColor => new Color32(182,125,255,255);
    public override bool Enabled(RoleBehaviour? role) => role is EnigmaRole && EnigmaRuntime.Local &&
        EnigmaRuntime.View is {Published:false} s && s.Meeting==EnigmaRuntime.Meeting &&
        (Index<0 ? s.Clues.Length==4 : Index<s.Offers.Length);
    public override bool CanUse() => EnigmaRuntime.Open && Enabled(PlayerControl.LocalPlayer.Data.Role);
    protected override void FixedUpdate(MeetingHud hud)
    {
        if (Index < 0 || !Button || EnigmaRuntime.View is not {} s || Index >= s.Offers.Length) return;
        bool selected = s.Offers[Index] == s.Active;
        var label = Button!.buttonLabelText;
        var text = selected ? $"[#{Index+1}]" : $"#{Index+1}";
        if (label.text != text) label.text = text;
        label.color = selected ? new Color32(75,255,158,255) : Color.white;
    }
    protected override void OnClick()
    {
        if (!CanUse()) return;
        if(Index<0) EnigmaRuntime.Send(2);
        else
        {
            var view = EnigmaRuntime.View!;
            var choice = view.Offers[Index];
            EnigmaRuntime.Send(1,(byte)(choice == view.Active ? Goal.None : choice));
        }
    }
}
public sealed class EnigmaFirst : EnigmaMeetingButton { protected override int Index => 0; }
public sealed class EnigmaSecond : EnigmaMeetingButton { protected override int Index => 1; }
public sealed class EnigmaThird : EnigmaMeetingButton { protected override int Index => 2; }
public sealed class EnigmaReveal : EnigmaMeetingButton { protected override int Index => -1; }
