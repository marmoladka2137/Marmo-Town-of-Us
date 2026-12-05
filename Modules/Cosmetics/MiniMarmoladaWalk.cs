namespace TouMarmo.Modules.Cosmetics;

// Distance drives the gait, so a slow owner takes slow steps instead of skating.
// Native PetBehaviour remains responsible for following, physics and visibility.
public sealed class MiniMarmoladaWalk
{
    public const int FrameCount = 8;
    private const float CycleDistance = 1.1f;
    private float previousPetX, previousPetY, previousOwnerX, previousOwnerY;
    private float distance, movingUntil;
    private bool initialized, hadOwner;
    public bool Moving { get; private set; }
    public int Frame => (int)(distance / CycleDistance * FrameCount) % FrameCount;

    public void Reset()
    {
        initialized = hadOwner = Moving = false;
        distance = movingUntil = 0;
    }

    public void Sample(float now, float petX, float petY, bool hasOwner, float ownerX, float ownerY)
    {
        if (!initialized || hasOwner != hadOwner)
        {
            previousPetX = petX; previousPetY = petY;
            previousOwnerX = ownerX; previousOwnerY = ownerY;
            initialized = true; hadOwner = hasOwner;
            distance = movingUntil = 0; Moving = false;
            return;
        }

        var petDistance = Distance(petX - previousPetX, petY - previousPetY);
        var ownerDistance = hasOwner ? Distance(ownerX - previousOwnerX, ownerY - previousOwnerY) : 0;
        previousPetX = petX; previousPetY = petY;
        previousOwnerX = ownerX; previousOwnerY = ownerY;
        // Teleports/scene changes are not running, and must not create a burst of steps.
        if (petDistance > 2 || ownerDistance > 2)
        {
            distance = movingUntil = 0; Moving = false;
            return;
        }
        var step = ownerDistance > .002f ? ownerDistance : petDistance;
        if (step > .002f)
        {
            distance = (distance + step) % CycleDistance;
            movingUntil = now + .12f; // Bridge network interpolation frames.
        }
        Moving = now < movingUntil;
        if (!Moving) distance = 0;
    }

    private static float Distance(float x, float y) => MathF.Sqrt(x * x + y * y);
}
