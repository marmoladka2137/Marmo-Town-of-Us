namespace TouMarmo.Modules.Western;
public static class BomberRangeGeometry
{
    // Native Bomber multiplies this by MaxLightRadius when drawing the sphere.
    // Self-Destruct's existing setting is a world radius, so compensate once.
    public static float WorldToBomberMultiplier(float radius,float maxLightRadius)=>radius/Math.Max(.001f,maxLightRadius);
}
