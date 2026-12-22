namespace TouMarmo.Modules.Cosmetics;

public static class HeadHatLayout
{
    // Keep inventory previews at their standard size. World sprites can have
    // individual proportions and a downward offset via their sprite pivot.
    public const float LongestSide = 2.45f;
    public const string FullBodyProductId = "mtou.hat.head12";

    public static float LongestSideFor(int head) => head switch
    {
        11 => 3.25f,
        12 => 2.85f,
        13 => 3.00f,
        _ => LongestSide
    };

    public static float PixelsPerUnit(int width, int height, int head = 0) =>
        Math.Max(1, Math.Max(width, height)) / LongestSideFor(head);

    public static float PivotY(int width, int height, int head)
    {
        float down = head == 13 ? .22f : 0f;
        return Math.Clamp(.5f + down * PixelsPerUnit(width, height, head) / Math.Max(1, height), .05f, .95f);
    }

    public static float BodyScale(float bodyHeight, float costumeHeight) =>
        bodyHeight > .001f && costumeHeight > .001f ? bodyHeight * 1.05f / costumeHeight : 1f;

    public static float FeetOffset(float bodyBottom, float costumeBottom) =>
        bodyBottom - costumeBottom + .10f;
}
