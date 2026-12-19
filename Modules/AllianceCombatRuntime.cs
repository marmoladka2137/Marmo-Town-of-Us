using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Mira;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using TownOfUs.Buttons;
using TownOfUs.Modifiers.Game.Alliance;
using TownOfUs.Roles.Impostor;

namespace TouMarmo.Modules;

public static class AllianceCombatRuntime
{
    public static bool Blocked(PlayerControl? source,PlayerControl? target)
    {
        if(!source||!target||source!.Data?.Role==null||target!.Data?.Role==null)return false;
        if(TouMarmo.Modules.Western.WesternRuntime.ExplosionPair(source!,target!))return false;
        bool lovers=source.TryGetModifier<LoverModifier>(out var a)&&!a.LoverDisconnected&&a.OtherLover==target ||
            target.TryGetModifier<LoverModifier>(out var b)&&!b.LoverDisconnected&&b.OtherLover==source;
        return AllianceCombatRules.Block(source.PlayerId==target.PlayerId,lovers,
            source.HasModifier<CrewpostorModifier>(),target.HasModifier<CrewpostorModifier>(),
            source.IsImpostor()&&!source.HasModifier<EgotistModifier>(),target.IsImpostor()&&!target.HasModifier<EgotistModifier>());
    }
    public static bool CanTarget(CustomActionButton button,PlayerControl? source,PlayerControl? target)
    {
        if(!AllianceCombatRules.Harmful(button.GetType().Name,button is IKillButton))return true;
        if(Blocked(source,target))return false;
        // A controlled character's own alliance cannot be bypassed by framing.
        if(button is TouMarmo.Buttons.ManipulatedKillButton && source &&
            Manipulator.ManipulatorRuntime.VictimSession(source!) is{} session && Blocked(session.Owner,target))return false;
        if(source?.Data?.Role is PuppeteerRole puppet && puppet.Controlled && Blocked(puppet.Controlled,target))return false;
        return true;
    }
    [RegisterEvent(-20000)] public static void Murder(BeforeMurderEvent e)
    {if(Blocked(e.Source,e.Target))e.Cancel();}
    [RegisterEvent(-20000)] public static void Click(MiraButtonClickEvent e)
    {if(e.Button is CustomActionButton<PlayerControl> b&&!CanTarget(e.Button,PlayerControl.LocalPlayer,b.Target))e.Cancel();}
}

[HarmonyPatch(typeof(PlayerControl),nameof(PlayerControl.MurderPlayer))]
public static class AllianceNativeMurderGuard
{
    [HarmonyPrefix,HarmonyPriority(Priority.First)]
    public static bool Prefix(PlayerControl __instance,PlayerControl target)=>!AllianceCombatRuntime.Blocked(__instance,target);
}
[HarmonyPatch(typeof(PlayerControl),"CheckMurder")]
public static class AllianceNativeRequestGuard
{
    [HarmonyPrefix,HarmonyPriority(Priority.First)]
    public static bool Prefix(PlayerControl __instance,PlayerControl target)=>!AllianceCombatRuntime.Blocked(__instance,target);
}
[HarmonyPatch(typeof(KillButton),nameof(KillButton.SetTarget))]
public static class AllianceVanillaTargetGuard
{
    [HarmonyPrefix] public static void Prefix(ref PlayerControl target)
    {if(AllianceCombatRuntime.Blocked(PlayerControl.LocalPlayer,target))target=null!;}
}
