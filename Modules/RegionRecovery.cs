using System.Text.Json;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace TouMarmo.Modules;

// These are the existing deployment's region entries, also present in the
// user's working regionInfo.json. Use them only when the region list is empty.
internal static class RegionDefaults
{
    internal static readonly (string Name,string Address)[] Entries =
    {
        ("Modded EU (MEU)", "https://au-eu.duikbo.at"),
        ("Modded NA (MNA)", "https://www.aumods.org"),
        ("Modded Asia (MAS)", "https://au-as.duikbo.at")
    };

    internal static string Json => JsonSerializer.Serialize(new
    {
        CurrentRegionIdx=0,
        Regions=Entries.Select(region=>new Dictionary<string,object>
        {
            ["$type"]="StaticHttpRegionInfo, Assembly-CSharp",
            ["Name"]=region.Name, ["PingServer"]=region.Address, ["TranslateName"]=1003,
            ["Servers"]=new[]{new {Name="Http-1",Ip=region.Address,Port=443,UseDtls=false,Players=0,ConnectionFailures=0}}
        }).ToArray()
    });

    internal static bool Empty(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return true;
        try
        {
            using var json=JsonDocument.Parse(value);
            return json.RootElement.TryGetProperty("Regions",out var regions) &&
                regions.ValueKind==JsonValueKind.Array && regions.GetArrayLength()==0;
        }
        catch(JsonException) { return false; }
    }
}

internal static class RegionRecovery
{
    internal static void ConfigureInstaller()
    {
        if (!IL2CPPChainloader.Instance.Plugins.TryGetValue("at.duikbo.regioninstall",out var plugin) ||
            plugin.Instance is not BasePlugin installer) return;
        var entry=installer.Config.Bind("General","Regions",RegionDefaults.Json,
            "Regions to install.");
        if (!RegionDefaults.Empty(entry.Value)) return;
        entry.Value=RegionDefaults.Json;
        Warning("[MTOU regions] Mini.RegionInstall had an empty region list. Restored the packaged modded regions.");
    }

    private static bool Valid(IRegionInfo? region) =>
        region!=null && region.Servers!=null && region.Servers.Any(server=>server!=null &&
            !string.IsNullOrWhiteSpace(server.Ip) && server.Port>0);

    internal static bool HasSelection(ServerManager? manager) =>
        manager && Valid(manager!.CurrentRegion) && manager.AvailableRegions!=null &&
        manager.AvailableRegions.Any(region=>Valid(region)&&region.Name==manager.CurrentRegion.Name);

    private static bool repairing;
    internal static bool Ensure(ServerManager? manager)
    {
        if (!manager || repairing) return false;
        if (HasSelection(manager)) return true;

        repairing=true;
        try
        {
            var available=manager!.AvailableRegions?.Where(Valid).ToArray() ?? Array.Empty<IRegionInfo>();
            if (available.Length==0)
            {
                available=RegionDefaults.Entries.Select(definition=>
                {
                    var servers=new Il2CppReferenceArray<ServerInfo>(new[] {new ServerInfo("Http-1",definition.Address,443,false)});
                    var region=new StaticHttpRegionInfo(definition.Name,StringNames.NoTranslation,definition.Address,servers,null);
                    return new IRegionInfo(region.Pointer);
                }).ToArray();
                manager.AvailableRegions=new Il2CppReferenceArray<IRegionInfo>(available);
            }
            var selected=available.FirstOrDefault(region=>region.Name==manager.CurrentRegion?.Name) ?? available[0];
            manager.SetRegion(selected);
            if (manager.CurrentUdpServer==null) manager.CurrentUdpServer=selected.Servers.FirstOrDefault(server=>server!=null);
            Warning($"[MTOU regions] Restored a valid server selection: {selected.Name}.");
            return Valid(manager.CurrentRegion);
        }
        finally { repairing=false; }
    }
}

[HarmonyPatch(typeof(ServerManager),nameof(ServerManager.LoadServers))]
internal static class RegionLoadRecoveryPatch
{
    [HarmonyFinalizer,HarmonyPriority(Priority.Last)]
    private static Exception? Finalizer(ServerManager __instance,Exception? __exception)
    {
        // The affected player's log shows division by zero in LoadServers
        // before any join attempt. Recover only this known empty-list case.
        if (__exception!=null && (__exception is not DivideByZeroException ||
            RegionRecovery.HasSelection(__instance))) return __exception;
        try
        {
            bool recovered=RegionRecovery.Ensure(__instance);
            return recovered ? null : __exception;
        }
        catch(Exception recoveryError)
        {
            Error($"[MTOU regions] Recovery failed: {recoveryError}");
            return __exception ?? recoveryError;
        }
    }
}

[HarmonyPatch]
internal static class RegionBeforeOnlinePatch
{
    [HarmonyPrefix,HarmonyPriority(Priority.First)]
    [HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CoCreateOnlineGame))]
    [HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CoFindGame))]
    [HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CoFindGameInfoFromCode))]
    [HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CoFindGameInfoFromCodeAndJoin))]
    private static void Prefix() 
    {
        if (ServerManager.InstanceExists) RegionRecovery.Ensure(ServerManager.Instance);
    }
}

[HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
internal static class RegionAfterAleLuduMenuPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    [HarmonyAfter(TownOfUs.Modules.ModCompatibility.AleLuduGuid)]
    private static void Postfix()
    {
        // AleLudu 1.2.3 can reselect a region from its old default list
        // after removing that region from the menu.
        if (IL2CPPChainloader.Instance.Plugins.ContainsKey(TownOfUs.Modules.ModCompatibility.AleLuduGuid) &&
            ServerManager.InstanceExists)
            RegionRecovery.Ensure(ServerManager.Instance);
    }
}
