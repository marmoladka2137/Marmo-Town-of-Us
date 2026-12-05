using System.Collections;
using System.Reflection;
using TownOfUs.Patches.PrefabChanging;
using TownOfUs.Modules;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
class Program
{
 static int n;static void Check(bool b,string s){n++;if(!b)throw new Exception(s);}
 static void Reset(){AmongUsClient.Instance=new();ModCompatibility.SubLoaded=ModCompatibility.LILoaded=false;Debug.Errors.Clear();foreach(var p in new[]{"Skeld","Polus","Airship","Fungle"})typeof(PrefabLoader).GetField("<"+p+">k__BackingField",BindingFlags.NonPublic|BindingFlags.Static)!.SetValue(null,null);}
 static void Complete(MapNames map,bool failed=false){var state=AmongUsClient.Instance.ShipPrefabs._items[(int)map].State;state.Done=true;state.Status=failed?AsyncOperationStatus.Failed:AsyncOperationStatus.Succeeded;state.Asset=failed?null:new GameObject{Component=map switch{MapNames.Polus=>new PolusShipStatus(),MapNames.Airship=>new AirshipStatus(),MapNames.Fungle=>new FungleShipStatus(),_=>new ShipStatus()}};}
 static void Run(IEnumerator e,Action<IHandle> awaitHandle){while(e.MoveNext()){if(e.Current is IEnumerator nested)Run(nested,awaitHandle);else if(e.Current is IHandle h)awaitHandle(h);}}
 static void Scenario(bool failPolus,bool preloaded)
 {
  Reset();var refs=AmongUsClient.Instance.ShipPrefabs._items; if(preloaded){refs[0].LoadAsset<GameObject>();Complete(MapNames.Skeld);}
  int waits=0;
  Run(PrefabLoader.LoadMaps(),h=>{
   waits++;var active=refs.Where(r=>r.State.Valid&&!r.State.Done).ToArray();Check(active.Length<=1,"Original bounded loading order retained");
   Complete(h.State.Map,failPolus&&h.State.Map==MapNames.Polus);

  });
  Check(PrefabLoader.Skeld&&PrefabLoader.Airship&&PrefabLoader.Fungle,"All required successful map components retained");Check((bool)PrefabLoader.Polus==!failPolus,"Failed map never treated as ready");Check(Debug.Errors.Count==(failPolus?1:0),"Native failure remains reported");
  Check(new[]{0,2,4,5}.All(i=>refs[i].Requests==1),"Cached/pending asset operations are reused, never loaded twice");Check(refs[1].Requests==0&&refs[3].Requests==0,"No unrelated map loads introduced");
  if(!failPolus){Run(PrefabLoader.LoadMaps(),_=>throw new Exception("Warm cache should not wait"));Check(new[]{0,2,4,5}.All(i=>refs[i].Requests==1),"Second entry reuses completed prefab cache");}
 }
 static void Main(){Scenario(false,false);Scenario(false,true);Scenario(true,false);Reset();ModCompatibility.SubLoaded=true;ModCompatibility.LILoaded=true;var iterator=PrefabLoader.LoadMaps();Check(iterator.MoveNext()&&iterator.Current is WaitForSeconds{Seconds:1.5f},"Submerged compatibility delay preserved");Check(iterator.MoveNext()&&iterator.Current is WaitForSeconds{Seconds:1.5f},"LevelImpostor compatibility delay preserved");Console.WriteLine($"PASS {n} checks against production map-prefab loading with native Addressables API doubles.");}
}
