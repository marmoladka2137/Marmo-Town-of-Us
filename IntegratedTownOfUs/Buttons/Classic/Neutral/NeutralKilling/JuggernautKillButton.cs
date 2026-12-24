using MiraAPI.GameOptions;
using MiraAPI.Networking;
using Reactor.Utilities;
using TownOfUs.Options.Modifiers.Alliance;
using TownOfUs.Options.Roles.Neutral;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TownOfUs.Buttons.Neutral;

public sealed class JuggernautKillButton : TownOfUsKillRoleButton<JuggernautRole, PlayerControl>, IDiseaseableButton,
    IKillButton, ILegacyCapable
{
    public override string Name => TranslationController.Instance.GetStringWithDefault(StringNames.KillLabel, "Kill");
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Juggernaut;
    public override LoadableAsset<Sprite> Sprite => LegacyAssets.IsLegacy ? LegacyVanillaAssets.KillSprite : TouNeutAssets.JuggKillSprite;
    public override float Cooldown => GetCooldown();

    public override void CreateButton(Transform parent)
    {
        base.CreateButton(parent);
        RefreshKillIcon();
        Coroutines.Start(MiscUtils.CoMoveButtonIndex(this, false));
    }

    public void RefreshKillIcon()
    {
        if (LegacyAssets.IsLegacy || Button == null || PlayerControl.LocalPlayer?.Data?.Role is not JuggernautRole)
            return;

        var ratio = Cooldown / BaseCooldown;
        var icon = ratio > 0.9f ? TouNeutAssets.JuggKillSprite :
            ratio > 0.65f ? TouNeutAssets.JuggKillSprite2 :
            ratio > 0.25f ? TouNeutAssets.JuggKillSprite3 : TouNeutAssets.JuggKillSprite4;
        OverrideSprite(icon.LoadAsset());
    }

    public static float BaseCooldown => Math.Clamp(OptionGroupSingleton<JuggernautOptions>.Instance.KillCooldown + MapCooldown, 5f, 120f);

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            Error("Juggernaut Shoot: Target is null");
            return;
        }

        PlayerControl.LocalPlayer.RpcCustomMurder(Target, MeetingCheck.OutsideMeeting);
    }

    public override PlayerControl? GetTarget()
    {
        if (!OptionGroupSingleton<LoversOptions>.Instance.LoversKillEachOther && PlayerControl.LocalPlayer.IsLover())
        {
            return PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance, false, x => !x.IsLover());
        }

        return PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance);
    }

    public static float GetCooldown()
    {
        var juggernaut = PlayerControl.LocalPlayer.Data.Role as JuggernautRole;

        if (juggernaut == null)
        {
            return BaseCooldown;
        }

        var options = OptionGroupSingleton<JuggernautOptions>.Instance;

        return Math.Max(BaseCooldown - options.KillCooldownReduction.Value * juggernaut.KillCount, 0);
    }
}
