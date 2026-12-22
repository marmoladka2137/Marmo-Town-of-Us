using MiraAPI.Modifiers.Types;
namespace TouMarmo.Modules.Gravedigger;

// Persistent victory state, awarded only by the host-confirmed burial result.
// It remains attached when the player inherits another role.
public sealed class GravediggerVictoryModifier : GameModifier
{
    public override string ModifierName => "Gravedigger Victory";
    public override bool HideOnUi => true;
    public override bool ShowInFreeplay => false;
    public override bool? ForceShowModifierOnWiki => false;
    public override int GetAssignmentChance() => 0;
    public override int GetAmountPerGame() => 0;
    public override bool CanSpawnOnCurrentMode() => false;
    public override int Priority() => 10000;
    public override bool? DidWin(GameOverReason reason) =>
        Player && Player.Data && !Player.Data.Disconnected ? true : null;
}
