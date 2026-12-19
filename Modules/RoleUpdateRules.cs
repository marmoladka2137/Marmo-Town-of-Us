using TownOfUs.Events;
using MiraAPI.Events;
using MiraAPI.Events.Mira;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using TownOfUs;
using TownOfUs.Buttons;
using TownOfUs.Modifiers.Game.Assailant;
using TownOfUs.Modifiers.Game.Impostor;
using TownOfUs.Options.Modifiers.Assailant;
using TownOfUs.Options.Modifiers.Impostor;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using TouMarmo.Modifiers;
using TouMarmo.Options;
using UnityEngine;
namespace TouMarmo.Modules;

public static class RoleUpdateRules
{
    public static bool ModifierGuessable(BaseModifier modifier)=>modifier switch
    {
        TripleShotModifier=>OptionGroupSingleton<AssailantModifiersOptions>.Instance.TripleShotGuessable,
        DoubleShotModifier=>OptionGroupSingleton<AssailantModifiersOptions>.Instance.DoubleShotGuessable,
        OverclockerModifier=>OptionGroupSingleton<OverclockerOptions>.Instance.CanBeGuessed,
        _=>true
    };
    public static bool ProtectedSnitch(PlayerControl? source,PlayerControl? target)=>source&&target&&
        source!=target&&source!.IsImpostorAligned()&&target!.Data?.Role is SnitchRole snitch&&
        !snitch.OnLastTask&&OptionGroupSingleton<SnitchOptions>.Instance.ProtectedUntilRevealed;
    [RegisterEvent(-9800)] public static void SnitchMurder(BeforeMurderEvent e)
    {
        if(!e.IgnoreDefense&&ProtectedSnitch(e.Source,e.Target))
            ProtectionRuntime.Block(e,e.Source,e.Target,ProtectionKind.Snitch);
    }
    [RegisterEvent(-9800)] public static void SnitchClick(MiraButtonClickEvent e)
    {
        if(e.Button is not CustomActionButton<PlayerControl> button || e.Button is not IKillButton ||
            !button.CanClick() || !button.Target || e is ExtendedMiraButtonClickEvent {IgnoreDefense:true})return;
        if(ProtectedSnitch(PlayerControl.LocalPlayer,button.Target))
            ProtectionRuntime.Block(e,PlayerControl.LocalPlayer,button.Target!,ProtectionKind.Snitch);
    }
    [RegisterEvent] public static void TelepathKill(AfterMurderEvent e)
    {
        var local=PlayerControl.LocalPlayer;
        if(!local||!MarmoSession.Alive(local)||MeetingHud.Instance||ExileController.Instance||
            !e.Source||e.Source==e.Target||!e.Source.IsImpostorAligned()||e.Source==local||!local.IsImpostorAligned())return;
        var notified=PlayerControl.AllPlayerControls.ToArray().Any(p=>MarmoSession.Alive(p)&&p!=e.Source&&p!=e.Target&&p.HasModifier<TelepathModifier>());
        if(!notified)return;
        var reduction=OptionGroupSingleton<TelepathOptions>.Instance.KillCooldownReduction;
        local.SetKillTimer(Mathf.Max(0,local.killTimer-reduction));
        foreach(var button in CustomButtonManager.Buttons)
            if(button is IKillButton&&button.Enabled(local.Data.Role))
                button.SetTimer(Mathf.Max(0,button.Timer-reduction));
    }
}
