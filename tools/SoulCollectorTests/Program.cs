using TownOfUs.Modules.Components;
using TownOfUs.Roles.Neutral;
using TownOfUs.Modifiers.Neutral;
using UnityEngine;
using TownOfUs.Modules;
using TouMarmo.Modules;
int checks=0;
void Check(bool valid,string label){checks++;if(!valid)throw new Exception(label);}
var collector=new PlayerControl {PlayerId=1,Data=new(){Role=new SoulCollectorRole()}};
var host=new PlayerControl{PlayerId=0,Host=true};
PlayerControl.LocalPlayer=host;PlayerControl.All.Add(host);PlayerControl.All.Add(collector);
((SoulCollectorRole)collector.Data.Role).Player=collector;
MarmoSession.IsHost=true;
var victim=new PlayerControl {PlayerId=2,Reaped=new ReapedModifier(1)};
PlayerControl.All.Add(victim);
var soul=new Soul();soul.SetUpSoul(victim);soul.Awake();
SoulCollectibleObject.RpcCollectSoul(collector,2);
var role=(SoulCollectorRole)collector.Data.Role;
Check(role.NumberOfSouls==1&&soul.WasCollected&&victim.Reaped.WasCollected,"Successful collection increments and marks all state");
SoulCollectibleObject.RpcCollectSoul(collector,2);
Check(role.NumberOfSouls==1&&role.CollectAnimations==1,"Duplicate RPC cannot count the same soul twice");
SoulCollectibleObject.RpcCollectSoul(collector,99);
Check(role.NumberOfSouls==1,"Missing soul does not award progress");
var other=new PlayerControl {PlayerId=3};
PlayerControl.All.Add(other);
var next=new Soul();next.SetUpSoul(other);next.Awake();
SoulCollectibleObject.RpcCollectSoul(new PlayerControl(),3);
Check(!next.WasCollected,"Wrong role cannot collect");
collector.Dead=true;SoulCollectibleObject.RpcCollectSoul(collector,3);
Check(!next.WasCollected&&role.NumberOfSouls==1,"Dead owner cannot collect");
collector.Dead=false;SoulCollectibleObject.RpcCollectSoul(collector,3);
Check(next.WasCollected&&role.NumberOfSouls==2,"A second unique soul is credited");
SoulCollectibleObject.ClearAll();
Check(soul.Clears==1&&next.Clears==1,"Meeting cleanup reaches every soul");
SoulCollectibleObject.ClearAll(true);
Check(SoulCollectibleObject._collectableSouls.Count==0&&SoulCollectibleObject._soulsToRemove.Count==0,"New-game cleanup empties registries");
Check(SoulCollectibleObject.GetSoulPrefab(2)==TownOfUs.Assets.SoulImportAssets.LooseSoul1&&SoulCollectibleObject.GetSoulPrefab(3)==TownOfUs.Assets.SoulImportAssets.LooseSoul2,"Both original visual variants are selected");
// A remote receiver has no body object yet. It still applies the host total
// and records collection for a later-created visual.
SoulCollectorSync.Clear();SoulCollectibleObject._collectableSouls.Clear();
MarmoSession.IsHost=false;
var peerRole=new SoulCollectorRole { Player=collector };
collector.Data.Role=peerRole;
SoulCollectorSync.RpcProgress(host,collector.PlayerId,2,2);
Check(peerRole.NumberOfSouls==2,"Non-host applies host progress without local corpse");
var lateSoul=new Soul();lateSoul.SetUpSoul(victim);lateSoul.Awake();
Check(lateSoul.WasCollected,"Late corpse inherits already confirmed collection");
SoulCollectorSync.RpcProgress(host,collector.PlayerId,1,3);
Check(peerRole.NumberOfSouls==2,"Old progress cannot reduce count");
SoulCollectorSync.RpcProgress(collector,collector.PlayerId,99,3);
Check(peerRole.NumberOfSouls==2,"Non-host cannot confirm fabricated progress");
SoulCollectorSync.RpcTransformed(host,collector.PlayerId,0);
Check(collector.Data.Role==peerRole,"Zero souls cannot transform");
SoulCollectorSync.RpcTransformed(host,collector.PlayerId,3);
Check(collector.Data.Role is DeathRole,"Host transformation applies on remote client");
SoulCollectorSync.RpcTransformed(host,collector.PlayerId,3);
Check(collector.Data.Role is DeathRole,"Duplicate transformation remains stable");
collector.Data.Role=peerRole;
SoulCollectorSync.RpcTransformed(collector,collector.PlayerId,3);
Check(collector.Data.Role==peerRole,"Remote player cannot confirm own transformation");
MarmoSession.GameActive=false;
SoulCollectorSync.RpcTransformed(host,collector.PlayerId,3);
Check(collector.Data.Role==peerRole,"Delayed game-over transformation rejected");
MarmoSession.GameActive=true;
Check(SoulCollectorSync.AwardPassive(collector.PlayerId,100),"First passive soul award accepted");
Check(!SoulCollectorSync.AwardPassive(collector.PlayerId,100),"Duplicate meeting cannot award another passive soul");
Check(SoulCollectorSync.AwardPassive(collector.PlayerId,101),"Next meeting can award a soul");
SoulCollectorSync.Clear();
Check(SoulCollectorSync.AwardPassive(collector.PlayerId,100),"New game resets meeting deduplication");
Console.WriteLine($"PASS {checks} production Soul Collector collection and cleanup checks with API doubles.");
class Soul():SoulCollectibleObject(0)
{
 public int Clears;
 public override void Clear(bool fullClear){Clears++;base.Clear(fullClear);}
}
