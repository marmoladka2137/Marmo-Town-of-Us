using HarmonyLib;
using MiraAPI;
using MiraAPI.Networking;
using MiraAPI.Roles;
using Reactor.Networking.Rpc;

namespace TouMarmo.Modules.Settings;

public static class NativeRoleSettingsBridge
{
    private static readonly System.Reflection.MethodInfo? Serialize=AccessTools.Method(
        typeof(MiraApiPlugin).Assembly.GetType("MiraAPI.Utilities.Extensions"),"GetNetData",new[]{typeof(ICustomRole)});
    private static PlayerCustomRpc<MiraApiPlugin,NetData[]>? native;
    public static bool TryPrepare(out Action<ICustomRole>? send)
    {
        send=null;
        try
        {
            if(Serialize==null)return false;
            if(native==null)
            {
                var type=typeof(MiraApiPlugin).Assembly.GetType("MiraAPI.Networking.SyncRoleOptionsRpc");
                if(type==null)return false;
                native=AccessTools.Property(typeof(Rpc<>).MakeGenericType(type),"Instance")?.GetValue(null)
                    as PlayerCustomRpc<MiraApiPlugin,NetData[]>;
            }
            if(native==null)return false;
            send=Send;return true;
        }
        catch(Exception exception){Error($"[RoleCommand] Native role RPC unavailable: {exception}");return false;}
    }
    private static void Send(ICustomRole role)
    {
        // Use Mira's own packet and send just the changed role, as its UI does.
        // Sending all settings here would flood clients with role-change toasts.
        var data=(NetData)Serialize!.Invoke(null,new object[]{role})!;
        native!.Send(PlayerControl.LocalPlayer,new[]{data},true);
    }
}
