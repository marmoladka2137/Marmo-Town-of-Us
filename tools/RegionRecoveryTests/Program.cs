global using static FakeLog;
using TouMarmo.Modules;
using System.Reflection;
using System.Text.Json;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
int checks=0;
void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
Check(RegionDefaults.Empty("{\"CurrentRegionIdx\":0,\"Regions\":[]}"),"Exact empty list from failing log");
Check(!RegionDefaults.Empty("{\"Regions\":[{}]}"),"Existing configured list preserved");
Check(!RegionDefaults.Empty("invalid"),"Invalid nonempty custom configuration not overwritten");
using(var json=JsonDocument.Parse(RegionDefaults.Json))
 Check(json.RootElement.GetProperty("Regions").GetArrayLength()==3,"Three known packaged regions");
var plugin=new BasePlugin();IL2CPPChainloader.Instance.Plugins["at.duikbo.regioninstall"]=new(){Instance=plugin};
RegionRecovery.ConfigureInstaller();Check(!RegionDefaults.Empty(plugin.Config.Entry.Value),"Blank installer list recovered");
plugin.Config.Entry.Value="{\"Regions\":[{}]}";RegionRecovery.ConfigureInstaller();
Check(plugin.Config.Entry.Value=="{\"Regions\":[{}]}","Existing configured regions untouched");
var manager=new ServerManager();
Check(RegionRecovery.Ensure(manager)&&manager.AvailableRegions!.Length==3,"Empty server manager receives valid regions");
Check(manager.CurrentRegion!.Name=="Modded EU (MEU)"&&manager.CurrentUdpServer!=null,"Default server selected");
var custom=new IRegionInfo{Name="Custom",Servers=new(new[]{new ServerInfo("custom","https://example.invalid",443,false)})};
manager.AvailableRegions=new(new[]{custom});manager.CurrentRegion=custom;manager.CurrentUdpServer=custom.Servers[0];
Check(RegionRecovery.Ensure(manager)&&manager.CurrentRegion==custom&&manager.AvailableRegions.Length==1,"Healthy custom configuration unchanged");
manager.CurrentRegion=null;Check(RegionRecovery.Ensure(manager)&&manager.CurrentRegion==custom,"Select a valid existing region before using fallback");
var menuPostfix=typeof(RegionAfterAleLuduMenuPatch).GetMethod("Postfix",BindingFlags.Static|BindingFlags.NonPublic)!;
ServerManager.Instance=manager;
var removed=new IRegionInfo{Name="Removed default",Servers=custom.Servers};
manager.SetRegion(removed);
menuPostfix.Invoke(null,null);
Check(manager.CurrentRegion==removed,"Optional menu hook leaves configurations without AleLudu alone");
IL2CPPChainloader.Instance.Plugins[TownOfUs.Modules.ModCompatibility.AleLuduGuid]=new();
menuPostfix.Invoke(null,null);
Check(manager.CurrentRegion==custom,"AleLudu selection is restored to an available modded region");
var method=typeof(RegionLoadRecoveryPatch).GetMethod("Finalizer",BindingFlags.Static|BindingFlags.NonPublic)!;
manager=new ServerManager();
Check(method.Invoke(null,new object?[]{manager,new DivideByZeroException()})==null&&manager.CurrentRegion!=null,"Known empty list exception recovered");
var unrelated=new InvalidOperationException("Other error");
Check(ReferenceEquals(method.Invoke(null,new object?[]{manager,unrelated}),unrelated),"Unrelated failure propagates");
var divide=new DivideByZeroException();
Check(ReferenceEquals(method.Invoke(null,new object?[]{manager,divide}),divide),"Divide by zero with healthy list propagates");
Console.WriteLine($"PASS {checks} production region defaults, selection and failure recovery checks with API doubles.");
public static class FakeLog {public static void Warning(string s){}public static void Error(string s){}}
public enum StringNames{NoTranslation=1003}
public class ServerInfo(string name,string ip,ushort port,bool dtls){public string Ip=ip;public ushort Port=port;}
public class IRegionInfo{
 public string Name="";public Il2CppReferenceArray<ServerInfo>? Servers;
 public IRegionInfo(){}public IRegionInfo(IRegionInfo other){Name=other.Name;Servers=other.Servers;}
 public IRegionInfo Pointer=>this;
}
public class StaticHttpRegionInfo:IRegionInfo{
 public StaticHttpRegionInfo(string n,StringNames t,string p,Il2CppReferenceArray<ServerInfo> s,string? target){Name=n;Servers=s;}
}
public class ServerManager{
 public static bool InstanceExists=true;public static ServerManager Instance=new();
 public IRegionInfo? CurrentRegion;public Il2CppReferenceArray<IRegionInfo>? AvailableRegions;public ServerInfo? CurrentUdpServer;
 public void SetRegion(IRegionInfo region){CurrentRegion=region;CurrentUdpServer=region.Servers?.FirstOrDefault();}
 public void LoadServers(){}public static implicit operator bool(ServerManager? m)=>m!=null;
}
public class AmongUsClient{public void CoCreateOnlineGame(){}public void CoFindGame(){}public void CoFindGameInfoFromCode(){}public void CoFindGameInfoFromCodeAndJoin(){}}
public class MainMenuManager{public void Start(){}}
namespace TownOfUs.Modules{public static class ModCompatibility{public const string AleLuduGuid="pl.townofus.aleludu";}}
namespace BepInEx.Unity.IL2CPP{
 public class BasePlugin{public ConfigFile Config=new();}
 public class ConfigFile{public Entry Entry=new();public Entry Bind(string group,string key,string def,string desc)=>Entry;}
 public class Entry{public string Value="{\"Regions\":[]}";}
 public class PluginInfo{public object? Instance;}
 public class IL2CPPChainloader{public static IL2CPPChainloader Instance=new();public Dictionary<string,PluginInfo> Plugins=new();}
}
namespace HarmonyLib{
 [AttributeUsage(AttributeTargets.All,AllowMultiple=true)]public class HarmonyPatch:Attribute{public HarmonyPatch(){}public HarmonyPatch(Type t,string n){}}
 public class HarmonyPrefix:Attribute{}public class HarmonyPostfix:Attribute{}public class HarmonyFinalizer:Attribute{}public class HarmonyPriority(int p):Attribute{}public class HarmonyAfter(string id):Attribute{}
 public static class Priority{public const int Last=0,First=800;}
}
namespace Il2CppInterop.Runtime.InteropTypes.Arrays{
 public class Il2CppReferenceArray<T>(T[] data):List<T>(data){public int Length=>Count;}
}
