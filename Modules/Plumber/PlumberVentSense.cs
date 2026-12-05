using MiraAPI.GameOptions;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TownOfUs.Modules.Plumber;

public static class PlumberVentSense
{
    private sealed record Marker(ArrowBehaviour Arrow, float Expires);
    private static readonly VentSenseQueue queue = new();
    private static readonly Dictionary<int, Marker> arrows = new();
    private static readonly List<int> expired = new();
    private static RoleBehaviour? recipientRole;
    private static int sequence;
    private static float nextRefresh;

    public static void Publish(PlayerControl actor, int ventId)
    {
        if (!OptionGroupSingleton<PlumberOptions>.Instance.VentSenseArrows ||
            !MarmoSession.IsHost || !MarmoSession.InRound || MeetingHud.Instance || !MarmoSession.Alive(actor)) return;
        var needed = false;
        foreach (var player in PlayerControl.AllPlayerControls)
            if (player != actor && MarmoSession.Alive(player) && player.Data.Role is PlumberRole) { needed = true; break; }
        if (!needed) return;
        var vent = Helpers.GetVentById(ventId);
        if (!vent) return;
        RpcVentUsed(PlayerControl.LocalPlayer, ++sequence, actor.PlayerId, ventId, vent!.transform.position);
    }

    [MethodRpc(1147, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcVentUsed(PlayerControl host, int token, byte actor, int ventId, Vector2 position)
    {
        var local = PlayerControl.LocalPlayer;
        if (!OptionGroupSingleton<PlumberOptions>.Instance.VentSenseArrows ||
            !host || !host.IsHost() || !MarmoSession.InRound || MeetingHud.Instance || !MarmoSession.Alive(local) ||
            local.Data.Role is not PlumberRole || local.PlayerId == actor) return;
        if (recipientRole && recipientRole != local.Data.Role) Clear();
        recipientRole = local.Data.Role;
        queue.Add(token, ventId, position.x, position.y, Time.time, OptionGroupSingleton<PlumberOptions>.Instance.VentSenseDelay);
    }

    public static void Clear()
    {
        queue.Clear();
        foreach (var marker in arrows.Values) if (marker.Arrow) Object.Destroy(marker.Arrow.gameObject);
        arrows.Clear(); expired.Clear(); recipientRole = null; nextRefresh = 0;
    }

    public static void Tick()
    {
        var local = PlayerControl.LocalPlayer;
        if (!OptionGroupSingleton<PlumberOptions>.Instance.VentSenseArrows ||
            !MarmoSession.InRound || MeetingHud.Instance || !MarmoSession.Alive(local) || local.Data.Role is not PlumberRole ||
            recipientRole && recipientRole != local.Data.Role)
        { if (queue.Count > 0 || arrows.Count > 0 || recipientRole) Clear(); return; }
        if (Time.time < nextRefresh) return;
        nextRefresh = Time.time + .1f;
        while (queue.TryTake(Time.time, out var signal))
        {
            if (!arrows.TryGetValue(signal.Vent, out var marker) || !marker.Arrow)
                marker = new(MiscUtils.CreateArrow(local.transform, TownOfUsColors.Plumber), 0);
            marker.Arrow.target = new Vector3(signal.X, signal.Y, 0);
            arrows[signal.Vent] = marker with { Expires = Time.time + 3f };
        }
        expired.Clear();
        foreach (var (id, marker) in arrows)
        {
            if (!marker.Arrow || Time.time >= marker.Expires) { expired.Add(id); continue; }
            marker.Arrow.Update();
        }
        foreach (var id in expired)
        { if (arrows[id].Arrow) Object.Destroy(arrows[id].Arrow.gameObject); arrows.Remove(id); }
    }
}
