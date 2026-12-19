using MiraAPI.MeetingAbilities;
using TownOfUs;
using TownOfUs.Roles.Neutral;
using UnityEngine;

namespace TouMarmo.MeetingAbilities;

public sealed class SurvivorJoinButton : TargetedMeetingButton
{
    private readonly List<MeetingAbilityBehaviour> buttons = new();
    private MeetingHud? meeting;
    public override string Name => "Join";
    public override int MaxUses => 1;
    public override float Cooldown => .0001f;
    public override float InitialCooldown => .0001f;
    public override LoadableAsset<Sprite> Sprite => MarmoAssets.SurvivorAssess;
    public override Color OutlineColor => TownOfUsColors.Survivor;
    public override bool Enabled(RoleBehaviour role) => role is SurvivorRole && SurvivorTeamRuntime.CanChoose(PlayerControl.LocalPlayer);
    public override bool IsTargetValid(PlayerVoteArea area) => base.IsTargetValid(area) &&
        SurvivorAssessmentRuntime.CanJoin(PlayerControl.LocalPlayer, MarmoSession.Player(area.PlayerId.Value));
    public override MeetingAbilityBehaviour CreateButton(PlayerVoteArea area)
    {
        if (meeting != MeetingHud.Instance) { meeting = MeetingHud.Instance; buttons.Clear(); }
        var button = base.CreateButton(area);
        buttons.Add(button);
        return button;
    }
    public override void ClickHandler(MeetingAbilityBehaviour button, PlayerVoteArea area)
    {
        if (Timer > 0 || !Enabled(PlayerControl.LocalPlayer.Data.Role) || !IsTargetValid(area)) return;
        // Never spend a local use on a rejected request. The accepted pledge
        // disables every Join button through the existing meeting lifecycle.
        area.Cancel();
        OnClick(area);
        FixedUpdate();
    }
    protected override void OnClick(PlayerVoteArea area) => SurvivorTeamRuntime.RpcRequest(PlayerControl.LocalPlayer, area.PlayerId.Value);
    public override void FixedUpdate()
    {
        foreach (var button in buttons)
        {
            if (!button || !button.VoteArea) continue;
            var area = button.VoteArea;
            var hammer = area.JudgeOverruleButton;
            if (hammer)
            {
                // Same native slot as Hug; avoid the sliding vote controls.
                button.transform.SetParent(area.transform, true);
                button.transform.position = hammer.transform.position;
                var scale = hammer.transform.lossyScale;
                var parent = area.transform.lossyScale;
                if (Mathf.Abs(parent.x) > .0001f && Mathf.Abs(parent.y) > .0001f)
                    button.transform.localScale = new Vector3(scale.x / parent.x, scale.y / parent.y, 1);
            }
            var active = area.Buttons.activeSelf && Enabled(PlayerControl.LocalPlayer.Data.Role) && IsTargetValid(area);
            if (button.gameObject.activeSelf != active) button.gameObject.SetActive(active);
        }
    }
}
