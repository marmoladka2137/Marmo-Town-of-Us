using BepInEx.Logging;
using UnityEngine;
namespace TouMarmo.Modules;
public static class StabilityDiagnostics
{
    private static readonly ManualLogSource Log=BepInEx.Logging.Logger.CreateLogSource("MTOU.Stability");
    private static float next;
    private static int suppressed;
    public static void Exception(Exception exception, string system)
    {
        if(Time.realtimeSinceStartup<next) { suppressed++; return; }
        next=Time.realtimeSinceStartup+10f;
        Log.LogError($"{system}: {exception}; suppressed={suppressed}; meeting={!!MeetingHud.Instance}; ship={!!ShipStatus.Instance}");
        suppressed=0;
    }
}
