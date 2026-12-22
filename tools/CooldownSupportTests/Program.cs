using MiraAPI.GameOptions;
using MiraAPI.Hud;
using TownOfUs.Options;
using TouMarmo.Modules;
using TouMarmo.Roles;
using TouMarmo.Buttons;
using UnityEngine;
int checks = 0;
void Check(bool ok,string description){checks++;if(!ok)throw new Exception(description);}
var player=new PlayerControl{PlayerId=1,AmOwner=true,killTimer=8};
PlayerControl.LocalPlayer=player;
CustomButtonManager.Buttons.Clear();
var active=new CustomActionButton{Timer=10};
var shortCd=new CustomActionButton{Timer=3};
var effect=new CustomActionButton{Timer=7,EffectActive=true};
var paused=new CustomActionButton{Timer=8,TimerPaused=true};
var disabled=new CustomActionButton{Timer=9,Active=false};
var fuse=new SelfDestructButton{Timer=7};
var aiming=new CowboyShootButton{Timer=5};
CustomButtonManager.Buttons.AddRange([active,shortCd,effect,paused,disabled,fuse,aiming]);
CooldownSupport.Reduce(player,5,false);
Check(active.Timer==5&&shortCd.Timer==0,"Tune Up reduces standard ability cooldowns and clamps to zero");
Check(player.killTimer==3&&player.NativeSets==1,"Tune Up updates native kill timer exactly once");
Check(effect.Timer==7&&disabled.Timer==9,"Effect and disabled buttons preserved");
Check(fuse.Timer==7&&aiming.Timer==5,"Self-Destruct and Cowboy runtime countdowns untouched locally");
Check(paused.Timer==3,"Tune Up applies to a paused cooldown, not the effect duration");

Time.time=50;PlayerControl.LocalPlayer=new PlayerControl{PlayerId=2};player.AmOwner=true;player.Data.Role=new LoanSharkRole();
var remote=TestDeadlines.For("Support",player.PlayerId);
remote.ReadyAt=70;active.Timer=10;
CooldownSupport.Reduce(player,5,false);
Check(remote.ReadyAt==65&&active.Timer==10,"Host-backed remote cooldown reduced without modifying unrelated local HUD");
PlayerControl.LocalPlayer=player;player.AmOwner=false;
var projected=new LoanSharkLoanButton{Timer=15};CustomButtonManager.Buttons.Add(projected);
CooldownSupport.Reduce(player,4,false);
Check(remote.ReadyAt==61&&projected.Timer==15,"Deadline-backed UI remains a projection, no second subtraction");

player.Data.Role=new FurasRole();
var fox=TestDeadlines.For("Furas",player.PlayerId);
fox.ReadyAt=60;fox.PlaceReadyAt=53;fox.KillReadyAt=52;fox.KillAt=88;
CooldownSupport.Reduce(player,5,false);
Check(fox.ReadyAt==55&&fox.PlaceReadyAt==50&&fox.KillReadyAt==50&&fox.KillAt==88,"Multiple Furas cooldowns reduced independently and bounded");

CustomButtonManager.Buttons.Clear();player.Data.Role=new RoleBehaviour();
var real=new CustomActionButton{Timer=10};var duration=new CustomActionButton{Timer=8,EffectActive=true};
var locked=new CustomActionButton{Timer=8,TimerPaused=true};CustomButtonManager.Buttons.AddRange([real,duration,locked]);
player.killTimer=10;
float rate=OvertimeRules.Reduction(6,5,30);
for(int i=0;i<70;i++){
  real.Timer=Math.Max(0,real.Timer-.1f);player.killTimer=Math.Max(0,player.killTimer-.1f);
  CooldownSupport.Reduce(player,OvertimeRules.ExtraElapsed(.1f,rate),true);
}
Check(real.Timer<.001f&&player.killTimer<.001f,"Effective 30% reduction makes a 10-second cooldown take 7 seconds");
Check(duration.Timer==8&&locked.Timer==8,"Overtime leaves effect duration and paused cooldown unchanged");
real.Timer=10;player.killTimer=10;OptionGroupSingleton<VanillaTweakOptions>.Instance.CanPauseCooldown=true;
CooldownSupport.Reduce(player,5,true);
Check(real.Timer==10&&player.killTimer==10,"Overtime honors minigame cooldown pause");
OptionGroupSingleton<VanillaTweakOptions>.Instance.CanPauseCooldown=false;player.inVent=true;
CooldownSupport.Reduce(player,5,true);
Check(real.Timer==10&&player.killTimer==10,"Overtime honors vent pause");
player.inVent=false;
player.Data.Role=new TownOfUs.Roles.Impostor.BomberRole();
var bomb=CustomButtonSingleton<TownOfUs.Buttons.Impostor.BomberPlantButton>.Instance;
bomb.EffectActive=true;player.killTimer=6;
CooldownSupport.Reduce(player,4,false);CooldownSupport.Reduce(player,1,true);
Check(player.killTimer==6,"Bomber's native kill lock during the fuse stays intact for both effects");
bomb.EffectActive=false;CooldownSupport.Reduce(player,4,false);
Check(player.killTimer==2,"Bomber's ordinary kill cooldown is reducible after detonation");
player.Data.Role=new RoleBehaviour();
player.Overtime=new TouMarmo.Modifiers.OvertimeModifier{Player=player};
SupportRoleRuntime.Progress[player.PlayerId]=6;real.Timer=10;player.killTimer=10;
Check(Math.Abs(CooldownSupport.DisplayScale(player,real)-.7f)<.001f&&Math.Abs(CooldownSupport.DisplayScale(player)-.7f)<.001f,
    "Cooldown UI presents effective seconds");
Check(CooldownSupport.DisplayScale(player,duration)==1&&CooldownSupport.DisplayScale(player,fuse)==1,
    "Effect and explosion timers display original seconds");
CooldownSupport.Reduce(player,5,false);
Check(Math.Abs(real.Timer*CooldownSupport.DisplayScale(player,real)-2)<.001f&&Math.Abs(player.killTimer*CooldownSupport.DisplayScale(player)-2)<.001f,
    "Tune Up subtracts five actual seconds for an Overtime recipient");
real.Timer=10;player.killTimer=10;
SupportRoleRuntime.Progress[player.PlayerId]=0;
player.Overtime.FixedUpdate();
Check(real.Timer==10&&player.killTimer==10,"Actual Overtime modifier idle before first meeting");
SupportRoleRuntime.Progress[player.PlayerId]=6;
Time.fixedDeltaTime=.1f;
for(int i=0;i<70;i++){
  real.Timer=Math.Max(0,real.Timer-.1f);player.killTimer=Math.Max(0,player.killTimer-.1f);
  player.Overtime.FixedUpdate();
}
Check(real.Timer<.001f&&player.killTimer<.001f,"Actual Overtime modifier shortens countdown after meeting");
real.Timer=10;player.killTimer=10;
MeetingHud.Instance=new MeetingHud();
player.Overtime.FixedUpdate();
Check(real.Timer==10&&player.killTimer==10,"Actual modifier waits during meeting");
MeetingHud.Instance=null;
SupportRoleRuntime.RoundClosed=true;
player.Overtime.FixedUpdate();
Check(real.Timer==10&&player.killTimer==10,"Actual modifier waits for authoritative round transition");
SupportRoleRuntime.RoundClosed=false;
player.Data.Role=new LoanSharkRole();
PlayerControl.LocalPlayer=new PlayerControl{PlayerId=2};player.AmOwner=true;
remote.ReadyAt=Time.time+10;
player.Overtime.FixedUpdate();
Check(remote.ReadyAt<Time.time+10&&real.Timer==10,"Actual Overtime updates remote runtime deadline without changing the host HUD");
PlayerControl.LocalPlayer=player;player.Data.Role=new RoleBehaviour();
player.Data.IsDead=true;player.inVent=false;
CooldownSupport.Reduce(player,5,false);Check(real.Timer==10,"Dead player cannot receive reductions");
Console.WriteLine($"PASS {checks} production cooldown integration checks with API doubles.");
