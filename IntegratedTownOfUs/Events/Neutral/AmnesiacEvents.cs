using System.Collections;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Roles;
using Reactor.Utilities;
using TownOfUs.Events.TouEvents;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Modules;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles.Neutral;
using UnityEngine;
using Object = UnityEngine.Object;
using Color = UnityEngine.Color;

namespace TownOfUs.Events.Neutral;

public static class AmnesiacEvents
{
    [RegisterEvent]
    public static void AfterMurderEventHandler(AfterMurderEvent @event)
    {
        if (!CustomRoleUtils.GetActiveRolesOfType<AmnesiacRole>().HasAny())
        {
            return;
        }

        if (!OptionGroupSingleton<AmnesiacOptions>.Instance.RememberArrows)
        {
            return;
        }

        Coroutines.Start(CoCreateArrow(@event.Target));
    }

    [RegisterEvent]
    public static void JanitorCleanEventHandler(TouAbilityEvent @event)
    {
        if (@event.AbilityType != AbilityType.JanitorClean)
        {
            return;
        }

        if (@event.Target is not DeadBody cleanedBody)
        {
            return;
        }

        // Remove all AmnesiacArrowModifiers pointing to the cleaned body
        foreach (var amne in CustomRoleUtils.GetActiveRolesOfType<AmnesiacRole>().Select(x => x.Player))
        {
            if (amne == null)
            {
                continue;
            }

            var arrowModifiers = amne.GetModifiers<AmnesiacArrowModifier>().ToArray();
            foreach (var arrowMod in arrowModifiers)
            {
                if (arrowMod.DeadBody != null && arrowMod.DeadBody.ParentId == cleanedBody.ParentId)
                {
                    amne.RemoveModifier(arrowMod);
                }
            }
        }
    }

    private static IEnumerator CoCreateArrow(PlayerControl target)
    {
        if (!target || !target.Data) yield break;
        var ship = ShipStatus.Instance;
        var generation = BodyArrowLifecycle.Generation;
        var targetId = target.PlayerId;
        yield return new WaitForSeconds(OptionGroupSingleton<AmnesiacOptions>.Instance.RememberArrowDelay.Value);

        if (!BodyArrowLifecycle.CanCreate(ship, generation) || !target || !target.Data ||
            target.Data.Disconnected || !target.HasDied() || !OptionGroupSingleton<AmnesiacOptions>.Instance.RememberArrows) yield break;
        var deadBody = Object.FindObjectsOfType<DeadBody>().FirstOrDefault(x =>
            x && x.gameObject.activeInHierarchy && !x.Reported && x.ParentId == targetId);

        if (deadBody == null)
        {
            yield break;
        }

        foreach (var amne in CustomRoleUtils.GetActiveRolesOfType<AmnesiacRole>().Select(x => x.Player))
        {
            if (amne && amne.Data && !amne.Data.Disconnected && !amne.HasDied() && amne.AmOwner)
            {
                amne.AddModifier<AmnesiacArrowModifier>(deadBody, Color.white);
            }
        }
    }
}
