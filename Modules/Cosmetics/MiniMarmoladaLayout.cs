namespace TouMarmo.Modules.Cosmetics;
// Separate in-world and inventory sizing: a chip must not inherit the tiny pet scale.
public static class MiniMarmoladaLayout
{
 public const float WorldHeight=.54f;
 public const float OgWorldHeight=.62f;
 public const float PreviewHeight=2f;
 public const float TrailingOffset=.22f;
 public static float PixelsPerUnit(float opaqueHeight,bool preview)=>opaqueHeight/(preview?PreviewHeight:WorldHeight);
}
