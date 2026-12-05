using UnityEngine;

namespace TownOfUs.Modifiers.Neutral;

public sealed class AmnesiacArrowModifier(DeadBody deadBody, Color color) : ArrowDeadBodyModifier(deadBody, color, 0)
{
    public override string ModifierName => $"Amnesiac  Arrow";

    public override void FixedUpdate()
    {
        if (!Player || !Player.Data || Player.Data.Disconnected || Player.HasDied() ||
            Player.Data.Role is not TownOfUs.Roles.Neutral.AmnesiacRole ||
            !MiraAPI.GameOptions.OptionGroupSingleton<TownOfUs.Options.Roles.Neutral.AmnesiacOptions>.Instance.RememberArrows)
        {
            ModifierComponent!.RemoveModifier(this);
            return;
        }

        base.FixedUpdate();
    }

    public override void OnMeetingStart() => ModifierComponent!.RemoveModifier(this);
}
