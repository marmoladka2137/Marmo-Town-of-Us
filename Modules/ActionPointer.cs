using UnityEngine;

namespace TouMarmo.Modules;

internal static class ActionPointer
{
    // A held movement joystick can occupy finger zero. Only a fresh press fires.
    internal static bool Pressed(out Vector3 position, System.Predicate<Vector3>? ignoreTouch = null)
    {
        if (TownOfUs.TownOfUsPlugin.IsAndroid)
        {
            for (int i = Input.touchCount - 1; i >= 0; --i)
            {
                var touch = Input.GetTouch(i);
                if (touch.phase != TouchPhase.Began || ignoreTouch?.Invoke(touch.position) == true) continue;
                position = touch.position;
                return true;
            }
            position = default;
            return false;
        }
        position = Input.mousePosition;
        return Input.GetMouseButtonDown(0);
    }
}
