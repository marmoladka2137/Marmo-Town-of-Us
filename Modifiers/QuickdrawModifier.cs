using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using TouMarmo.Options;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using UnityEngine;

namespace TouMarmo.Modifiers;

public sealed class QuickdrawModifier : TouGameModifier
{
    private static QuickdrawOptions Options => OptionGroupSingleton<QuickdrawOptions>.Instance;
    private static Color Tint => new Color32(232, 68, 57, 255);
    private static readonly LoadableAsset<Sprite> Icon = new LoadableResourceAsset("TouMarmo.Resources.Icons.Quickdraw.png", 256f);
    private bool armed;
    private bool applied;
    private float savedTime;
    private float lastTimer;

    public override string IdPrefix => "TouMarmo.Modifier";
    public override string IdPart => "Quickdraw";
    public override string ModifierName => "Quickdraw";
    public override string GetDescription() => "Your first Kill after a meeting is ready sooner until your team sabotages.";
    public override string IntroInfo => GetDescription();
    public override ModifierFaction FactionType => ModifierFaction.ImpostorPassive;
    public override bool PreventsOtherModifiers => false;
    public override LoadableAsset<Sprite>? ModifierIcon => Icon;
    public override Color FreeplayFileColor => Tint;
    public override ModifierUiConfiguration Configuration => new(Tint,
        TmpSpriteUtils.CreateSpriteAsset(Icon.LoadAsset(), ModifierNameLocale, 1.45f));
    public override bool IsModifierValidOn(RoleBehaviour role) =>
        base.IsModifierValidOn(role) && role.IsImpostor() && SupportsKill(role);

    private static bool SupportsKill(RoleBehaviour role) =>
        role.CanUseKillButton && (role is not ICustomRole custom || custom.Configuration.UseVanillaKillButton);
    public override int GetAssignmentChance() => (int)Options.Chance.Value;
    public override int GetAmountPerGame() => (int)Options.Amount.Value;

    internal void Arm()
    {
        Clear();
        armed = true;
    }

    internal void Clear()
    {
        armed = false;
        applied = false;
        savedTime = 0f;
        lastTimer = 0f;
    }

    internal void CancelBonus()
    {
        if (armed && savedTime > 0f && MarmoSession.Alive(Player) && Player.Data.Role.CanUseKillButton)
            Player.SetKillTimer(Player.killTimer + savedTime);
        Clear();
    }

    public override void FixedUpdate()
    {
        if (!armed || !Player || !Player.AmOwner || !MarmoSession.Alive(Player) ||
            !MarmoSession.InRound || MeetingHud.Instance || ExileController.Instance || !ShipStatus.Instance)
            return;

        // A shielded attempt and other actions that restart the native timer
        // have already used the first cooldown.
        if (applied && Player.killTimer > lastTimer + 0.01f)
        {
            Clear();
            return;
        }

        if (ShipStatus.Instance.Systems.TryGetValue(SystemTypes.Sabotage, out var system) &&
            system.TryCast<SabotageSystemType>() is { } sabotage && sabotage.AnyActive)
        {
            CancelBonus();
            return;
        }

        if (!applied && SupportsKill(Player.Data.Role))
        {
            applied = true;
            savedTime = Math.Min(Options.Reduction.Value, Player.killTimer);
            if (savedTime > 0f) Player.SetKillTimer(Player.killTimer - savedTime);
        }
        else if (Player.killTimer <= 0f && Player.moveable && !Player.inVent)
        {
            // Once the discounted timer reaches zero, the original one would
            // still be counting down. Restore only its remaining time.
            savedTime = Math.Max(0f, savedTime - Time.fixedDeltaTime);
        }
        lastTimer = Player.killTimer;
    }
}
