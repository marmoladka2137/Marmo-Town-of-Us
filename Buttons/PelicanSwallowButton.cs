using TouMarmo.Modules.Pelican;
using TownOfUs.Buttons;
using UnityEngine;
namespace TouMarmo.Buttons;
public sealed class PelicanSwallowButton : TownOfUsRoleButton<PelicanRole,PlayerControl>
{
 private float lastRequest=-10;
 public override string Name=>MiraLocaleManager.Get("TouMarmo.Ability.Swallow","Swallow");
 public override BaseKeybind Keybind=>Keybinds.PrimaryAction;
 public override LoadableAsset<Sprite> Sprite=>PelicanAssets.Swallow;
 public override Color TextOutlineColor=>PelicanRole.Color;
 public override float Cooldown=>PelicanRuntime.Options.SwallowCooldown.Value;
 public override float InitialCooldown=>0;
 public override float Distance=>PelicanRuntime.TargetRange;
 public override PlayerControl? GetTarget()=>PlayerControl.AllPlayerControls.ToArray().Where(p=>PelicanRuntime.CanSwallow(PlayerControl.LocalPlayer,p))
  .OrderBy(p=>Vector2.Distance(p.GetTruePosition(),PlayerControl.LocalPlayer.GetTruePosition())).FirstOrDefault();
 public override bool CanUse()=>base.CanUse()&&!DelayedRoleActions.Active(PlayerControl.LocalPlayer)&&PelicanRuntime.CanSwallow(PlayerControl.LocalPlayer,Target);
 public override void ClickHandler(){if(CanClick()&&Target&&Time.unscaledTime-lastRequest>.25f){lastRequest=Time.unscaledTime;PelicanRuntime.RpcRequest(PlayerControl.LocalPlayer,Target!.PlayerId);}}
 protected override void OnClick(){}
 public override void FixedUpdateHandler(PlayerControl p){SetTimer(PelicanRuntime.Remaining(p));base.FixedUpdateHandler(p);DelayedRoleActions.Draw(this,p);}
}
