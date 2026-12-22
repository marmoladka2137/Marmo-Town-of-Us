using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Modifiers;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using UnityEngine;
namespace TouMarmo.Modules;

public static class HeavyHandRuntime
{
    private const float Distance = .85f;
    private static readonly Dictionary<byte, Vector2> directions = new();
    private static readonly Dictionary<byte, (byte Source, Vector2 Position, float Expires)> pending = new();

    [RegisterEvent]
    public static void Before(BeforeMurderEvent e)
    {
        if (!MarmoSession.IsHost || !e.Source || !e.Target) return;
        directions.Remove(e.Target.PlayerId);
        if (e.Source == e.Target || MeetingHud.Instance || ExileController.Instance || !e.Source.HasModifier<HeavyHandModifier>()) return;
        directions[e.Target.PlayerId] = e.Target.GetTruePosition() - e.Source.GetTruePosition();
    }

    [RegisterEvent(-1000)]
    public static void After(AfterMurderEvent e)
    {
        if (!e.Source || !e.Target || MeetingHud.Instance || ExileController.Instance || !e.DeadBody) return;
        var body = e.DeadBody!;
        var id = e.Target.PlayerId;
        if (pending.Remove(id, out var saved) && saved.Source == e.Source.PlayerId && Time.time <= saved.Expires)
            Move(body, saved.Position);
        if (!MarmoSession.IsHost) return;
        directions.Remove(id, out var direction);
        if (e.Source == e.Target || !e.Source.HasModifier<HeavyHandModifier>()) return;
        if (direction.sqrMagnitude < .0001f) direction = body.TruePosition - e.Source.GetTruePosition();
        if (direction.sqrMagnitude < .0001f)
            direction = e.Source.MyPhysics && e.Source.MyPhysics.FlipX ? Vector2.left : Vector2.right;
        direction.Normalize();
        Vector2 origin = body.TruePosition;
        Vector2 perpendicular = new(-direction.y, direction.x);
        for (float distance = Distance; distance >= .1f; distance -= .1f)
        {
            if (!Safe(origin, direction, perpendicular, distance)) continue;
            Vector2 destination = (Vector2)body.transform.position + direction * distance;
            Move(body, destination);
            RpcDisplace(PlayerControl.LocalPlayer, e.Source.PlayerId, id, destination);
            break;
        }
    }

    private static bool Safe(Vector2 origin, Vector2 direction, Vector2 perpendicular, float distance)
    {
        float length = distance + .16f;
        int mask = Constants.ShipAndObjectsMask;
        return !PhysicsHelpers.AnyNonTriggersBetween(origin, direction, length, mask) &&
            !PhysicsHelpers.AnyNonTriggersBetween(origin + perpendicular * .14f, direction, length, mask) &&
            !PhysicsHelpers.AnyNonTriggersBetween(origin - perpendicular * .14f, direction, length, mask);
    }

    [MethodRpc(4986, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcDisplace(PlayerControl host, byte source, byte id, Vector2 destination)
    {
        if (!host || !host.IsHost() || !MarmoSession.GameActive || MeetingHud.Instance || ExileController.Instance ||
            float.IsNaN(destination.x) || float.IsNaN(destination.y) || float.IsInfinity(destination.x) || float.IsInfinity(destination.y)) return;
        var body = Helpers.GetBodyById(id);
        if (body && body!.gameObject.activeInHierarchy) Move(body, destination);
        else pending[id] = (source, destination, Time.time + 5f);
    }

    private static void Move(DeadBody body, Vector2 position)
    {
        if (!body || !body.gameObject.activeInHierarchy) return;
        body.transform.position = new Vector3(position.x, position.y, position.y / 1000f);
    }

    internal static void Clear() { pending.Clear(); directions.Clear(); }
    [RegisterEvent] public static void Meeting(StartMeetingEvent e) => Clear();
    [RegisterEvent] public static void Round(RoundStartEvent e) => Clear();
    [RegisterEvent] public static void End(GameEndEvent e) => Clear();
}

