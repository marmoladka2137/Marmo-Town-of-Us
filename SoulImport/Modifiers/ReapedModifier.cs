using MiraAPI.Modifiers;

namespace TownOfUs.Modifiers.Neutral;

public sealed class ReapedModifier(byte ownerId) : BaseModifier()
{
	public bool WasCollected;

	public override string ModifierName => "Reaped";

	public override bool HideOnUi => true;

	public byte OwnerId { get; set; } = ownerId;
}
