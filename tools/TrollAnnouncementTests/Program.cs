using TouMarmo.Modules.TrollLobby;
using InnerNet;
int checks=0;
void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
var host=new PlayerControl{Host=true,NetId=1};
var peer=new PlayerControl{NetId=2};PlayerControl.LocalPlayer=peer;
LobbyBehaviour.Instance=true;
TrollAnnouncements.RpcAnnouncement(peer,true,"");TrollAnnouncements.Tick();
Check(MiscUtils.Messages.Count==0,"Non-host cannot announce mode");
TrollAnnouncements.RpcAnnouncement(host,true,"");TrollAnnouncements.RpcAnnouncement(host,true,"");
Check(MiscUtils.Messages.Count==0,"Queued until HUD ready");
HudManager.Instance=new();TrollAnnouncements.Tick();
Check(MiscUtils.Messages.Count==1&&MiscUtils.Messages[0].Contains("/trolloff")&&TrollAnnouncements.IsActive,"One visible notice and persistent lobby label");
TrollAnnouncements.RpcAnnouncement(host,true,"/setrole");TrollAnnouncements.Tick();
Check(MiscUtils.Messages.Count==2&&MiscUtils.Messages.Last().Contains("/setrole")&&MiscUtils.Messages.Last().Contains("/trolloff"),"Every action announces command and disable instruction");
TrollAnnouncements.RpcAnnouncement(host,true,"/setrole target Sheriff");TrollAnnouncements.Tick();
Check(MiscUtils.Messages.Count==2,"Private command parameters never displayed");
TrollAnnouncements.RpcAnnouncement(host,false,"/trolloff");TrollAnnouncements.Tick();
Check(MiscUtils.Messages.Last().Contains("cannot be enabled again")&&!TrollAnnouncements.IsActive&&TrollRuntime.DisabledForRoom,"All clients notified and disabled state mirrored");
int before=MiscUtils.Messages.Count;
TrollAnnouncements.RpcAnnouncement(host,true,"/setrole");TrollAnnouncements.Tick();
Check(MiscUtils.Messages.Count==before,"Late active packet cannot re-enable public state");
TrollAnnouncements.Reset();TrollAnnouncements.RpcAnnouncement(host,true,"");TrollAnnouncements.Tick();
Check(MiscUtils.Messages.Count==before+1,"New lobby can enable mode");
// A late joiner starts without status; a direct host response is accepted
// even if no earlier announcement was received.
TrollAnnouncements.Reset();MiscUtils.Messages.Clear();
TrollAnnouncements.RpcAnnouncement(host,true,"");TrollAnnouncements.Tick();
Check(TrollAnnouncements.IsActive&&MiscUtils.Messages.Count==1,"Late joining client immediately displays active state");
LobbyBehaviour.Instance=false;TrollAnnouncements.Tick();LobbyBehaviour.Instance=true;
TrollAnnouncements.RpcAnnouncement(host,true,"");TrollAnnouncements.Tick();
Check(MiscUtils.Messages.Count==2,"Returning to lobby shows status again after chat reset");
TrollAnnouncements.Reset();MiscUtils.Messages.Clear();
TrollAnnouncements.RpcAnnouncement(host,false,"");TrollAnnouncements.Tick();
Check(!TrollAnnouncements.IsActive&&TrollRuntime.DisabledForRoom&&MiscUtils.Messages.Count==1,"Late join after disable receives permanent OFF");
TrollAnnouncements.RpcAnnouncement(host,true,"");TrollAnnouncements.Tick();
Check(!TrollAnnouncements.IsActive,"Late join cannot accept stale ON after OFF");
TrollAnnouncements.Reset();MiscUtils.Messages.Clear();
AmongUsClient.Instance.AmHost=true;PlayerControl.LocalPlayer=host;TrollRuntime.Host=true;TrollRuntime.DisabledForRoom=false;
TrollAnnouncements.RpcRequestStatus(peer);TrollAnnouncements.Tick();
Check(TrollAnnouncements.IsActive,"Late request executes the host response");
TrollAnnouncements.Publish(false,"/trolloff");TrollAnnouncements.Tick();
Check(TrollRuntime.DisabledForRoom&&!TrollAnnouncements.IsActive,"Host records one-way disable");
TrollAnnouncements.Reset();MiscUtils.Messages.Clear();
TrollAnnouncements.RpcRequestStatus(peer);TrollAnnouncements.Tick();
Check(!TrollAnnouncements.IsActive&&MiscUtils.Messages.Count==1,"Host answers later requests with OFF after disable");
// A stale lobby scene may still tick after a kick. Do not spend or send a status request.
TrollAnnouncements.Reset();
AmongUsClient.Instance.AmHost=false;PlayerControl.LocalPlayer=peer;
var requestCount=typeof(TrollAnnouncements).GetField("requests",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!;
AmongUsClient.Instance.GameState=InnerNetClient.GameStates.NotJoined;
TrollAnnouncements.Tick();
Check((int)requestCount.GetValue(null)! == 0,"A pending lobby cannot send a status request");
AmongUsClient.Instance.GameState=InnerNetClient.GameStates.Joined;
AmongUsClient.Instance.AmConnected=false;
TrollAnnouncements.Tick();
Check((int)requestCount.GetValue(null)! == 0,"A disconnected lobby cannot send a status request");
AmongUsClient.Instance.AmConnected=true;
TrollAnnouncements.Tick();
Check((int)requestCount.GetValue(null)! == 1,"Status requests still run after joining");
Console.WriteLine($"PASS {checks} production Troll Lobby announcement and one-way disable checks with API doubles.");
public class Obj {public static implicit operator bool(Obj? o)=>o!=null;}
public class Info:Obj{public bool Disconnected;}
public class PlayerControl:Obj{public static PlayerControl LocalPlayer=null!;public Info Data=new();public bool Host;public uint NetId;public bool IsHost()=>Host;}
public class AmongUsClient:Obj{public static AmongUsClient Instance=new();public bool AmHost,AmConnected=true;public InnerNetClient.GameStates GameState=InnerNetClient.GameStates.Joined;}
namespace InnerNet{public class InnerNetClient{public enum GameStates{NotJoined,Joined}}}
public static class LobbyBehaviour{public static bool Instance;}
public class HudManager:Obj{public static HudManager? Instance;public Chat Chat=new();}
public class Chat:Obj{public Scroller scroller=new();}
public class Scroller:Obj{public Obj Inner=new();}
public static class MiscUtils{public static List<string> Messages=new();public static void AddSimpleSystemChat(string title,string text,bool showHeadsup=false)=>Messages.Add(text);}
namespace TownOfUs.Patches.Options{public static class TeamChatPatches{public static Obj PublicChatItems=new(),MergedChatItems=new();}}
namespace UnityEngine{public static class Time{public static float unscaledTime;}}
namespace Reactor.Networking.Attributes{public class MethodRpcAttribute(int id):Attribute{public Reactor.Networking.Rpc.RpcLocalHandling LocalHandling{get;set;}}}
namespace Reactor.Networking.Rpc{public enum RpcLocalHandling{Before}}
namespace TouMarmo.Modules.TrollLobby{
 public static class TrollRuntime{public static bool Host;public static bool DisabledForRoom;public static void ObserveDisabled(){DisabledForRoom=true;Host=false;}public static IEnumerable<PlayerControl> Players=>Array.Empty<PlayerControl>();}
 public static class TrollCommands{public static string[] Commands={"/setrole","/trolloff"};}
}

namespace TouMarmo.Modules {public static class ClientBuildGate{public static bool Trusted=>true;}}
