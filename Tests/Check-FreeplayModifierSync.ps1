param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$raw=Get-Content (Join-Path $Root 'IntegratedTownOfUs/Networking/MultiplayerFreeplayRequestRpc.cs') -Raw
$start=$raw.IndexOf('private static void HandleToggleModifier(')
if($start -lt 0){throw 'Missing freeplay modifier handler'}
$open=$raw.IndexOf('{',$start);$depth=1;$end=$open+1
while($depth -gt 0){if($raw[$end] -eq '{'){$depth++};if($raw[$end] -eq '}'){$depth--};$end++}
$method=$raw.Substring($start,$end-$start).Replace('private static void','public static void')
$code=@'
using System;using System.Linq;using System.Collections.Generic;
public class BaseModifier{public Guid UniqueId=Guid.NewGuid();}
public class ExampleModifier:BaseModifier{}public class OtherModifier:BaseModifier{}public class LoverModifier:BaseModifier{}
public class NeedsArguments:BaseModifier{public NeedsArguments(int n){}}
public class Component{public List<BaseModifier> Mods=new List<BaseModifier>();public void AddModifier(BaseModifier m){Mods.Add(m);}public void RemoveModifier(BaseModifier m){Mods.Remove(m);}}
public class PlayerControl{public Component[] Peers={new Component(),new Component(),new Component()};public int AddRpcs,RemoveRpcs;
public Component GetModifierComponent()=>Peers[0];public IEnumerable<T> GetModifiers<T>()=>Peers[0].Mods.OfType<T>();
public void RpcAddModifier(Type type){AddRpcs++;var id=Guid.NewGuid();foreach(var peer in Peers){var m=(BaseModifier)Activator.CreateInstance(type);m.UniqueId=id;peer.AddModifier(m);}}
public void RpcRemoveModifier(Guid id){RemoveRpcs++;foreach(var peer in Peers)peer.Mods.RemoveAll(m=>m.UniqueId==id);}}
public static class MultiplayerFreeplayRegistry{public static Dictionary<ushort,Type> Types=new Dictionary<ushort,Type>{{1,typeof(ExampleModifier)},{2,typeof(OtherModifier)},{3,typeof(LoverModifier)},{4,typeof(NeedsArguments)}};public static bool TryGetModifierType(ushort id,out Type type)=>Types.TryGetValue(id,out type);public static bool IsModifierAddableWithoutParameters(Type t)=>t.GetConstructor(Type.EmptyTypes)!=null;}
public static class HostHandler{public static PlayerControl Target=new PlayerControl();private static PlayerControl GetPlayer(byte id)=>id==7?Target:null;
'@
$code+=$method+'}'
$code+=@'
public static class Tests{
 static int count;static void Check(bool ok,string s){count++;if(!ok)throw new Exception(s);}
 public static int Run(){var p=HostHandler.Target;
 HostHandler.HandleToggleModifier(7,1);Check(p.AddRpcs==1,"Host uses existing add RPC");Check(p.Peers.All(x=>x.Mods.Count==1&&x.Mods[0] is ExampleModifier),"modifier appears on host, selected client and another observer");Check(p.Peers.Select(x=>x.Mods[0].UniqueId).Distinct().Count()==1,"All clients share modifier identity");
 HostHandler.HandleToggleModifier(7,1);Check(p.RemoveRpcs==1&&p.Peers.All(x=>x.Mods.Count==0),"Second click removes modifier from all clients");
 HostHandler.HandleToggleModifier(7,1);HostHandler.HandleToggleModifier(7,2);Check(p.Peers.All(x=>x.Mods.Count==2),"Other modifiers use the same consistent synchronization");
 HostHandler.HandleToggleModifier(7,1);Check(p.Peers.All(x=>x.Mods.Count==1&&x.Mods[0] is OtherModifier),"Removing modifier preserves unrelated modifier");
 var adds=p.AddRpcs;HostHandler.HandleToggleModifier(7,3);HostHandler.HandleToggleModifier(7,4);HostHandler.HandleToggleModifier(7,999);HostHandler.HandleToggleModifier(99,1);Check(p.AddRpcs==adds,"Special constructor, Lovers, unknown type and missing player remain rejected");
 return count;
 }
}
'@
Add-Type -TypeDefinition $code
"PASS $([Tests]::Run()) production freeplay host-handler synchronization checks with three client API doubles. No live network transport."
