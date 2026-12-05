using System.Collections;
namespace HarmonyLib {public class HarmonyPatch:Attribute{public HarmonyPatch(){}public HarmonyPatch(Type t,string s){}}public class HarmonyPostfix:Attribute{}public class HarmonyPriority(int p):Attribute{}public static class Priority{public const int VeryLow=100;}}
namespace Il2CppInterop.Runtime{public static class Il2CppType{public static Type From(Type t)=>t;}}
namespace Reactor.Utilities{public static class Coroutines{public static void Start(IEnumerator e){}}}
namespace TownOfUs.Modules {public static class ModCompatibility{public static bool SubLoaded,LILoaded;public static ShipStatus.MapType SubmergedMapType=(ShipStatus.MapType)6;public static Type SubmarineStatusType=typeof(ShipStatus);}public static class Cast {public static object TryOtherCast(this object o,Type t)=>o;}}
namespace UnityEngine {
 public class Object{public bool WasCollected;public static implicit operator bool(Object? o)=>o is not null&&!o.WasCollected;}
 public class MonoBehaviour:Object{public object? GetComponent(Type t)=>null;}
 public class GameObject:Object{public ShipStatus? Component;public T? GetComponent<T>()where T:class=>Component as T;}
 public class WaitForSeconds(float seconds){public float Seconds=seconds;}
 public static class Debug{public static readonly List<string> Errors=new();public static void LogError(string s)=>Errors.Add(s);public static void Log(string s){}}
}
public class ShipStatus:UnityEngine.MonoBehaviour{public enum MapType{Skeld,Polus,Airship,Fungle}public static ShipStatus? Instance;public MapType Type;}
public class PolusShipStatus:ShipStatus{}public class AirshipStatus:ShipStatus{}public class FungleShipStatus:ShipStatus{}
public enum MapNames{Skeld=0,Polus=2,Airship=4,Fungle=5}
public class AmongUsClient:UnityEngine.Object {public static AmongUsClient Instance=new();public class Prefabs {public UnityEngine.AddressableAssets.AssetReference[] _items=Enumerable.Range(0,6).Select(i=>new UnityEngine.AddressableAssets.AssetReference((MapNames)i)).ToArray();}public Prefabs ShipPrefabs=new();public void Awake(){}}
namespace UnityEngine.ResourceManagement.AsyncOperations {
 public enum AsyncOperationStatus{None,Succeeded,Failed}
 public class State{public MapNames Map;public bool Valid,Done;public AsyncOperationStatus Status;public UnityEngine.GameObject? Asset;}
 public interface IHandle{State State{get;}}
 public struct AsyncOperationHandle(State s){public bool IsValid()=>s.Valid;public AsyncOperationHandle<T> Convert<T>()where T:class=>new(s);}
 public struct AsyncOperationHandle<T>(State s):IHandle where T:class{public State State=>s;public bool IsDone=>s.Done;public AsyncOperationStatus Status=>s.Status;public T? Result=>s.Asset as T;}
}
namespace UnityEngine.AddressableAssets {
 using UnityEngine.ResourceManagement.AsyncOperations;
 public class AssetReference(MapNames map){public State State=new(){Map=map};public int Requests;public AsyncOperationHandle OperationHandle=>new(State);public AsyncOperationHandle<T> LoadAsset<T>()where T:class{Requests++;if(State.Valid)throw new Exception("Duplicate native asset load");State.Valid=true;return new(State);}}
}
