using MiraAPI.Modifiers.Types;
namespace TouMarmo.Modules;

// Same earned-victory mechanism as Gravedigger. Only confirmed repayments
// award this flag; it is not an assignable lobby modifier.
public sealed class LoanSharkVictoryModifier : GameModifier
{
    public override string ModifierName => "Loan Shark Victory";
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
