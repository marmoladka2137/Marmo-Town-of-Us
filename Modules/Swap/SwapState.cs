namespace TouMarmo.Modules.Swap;

// Per modifier instance. Meeting cleanup never replenishes the single game use.
public sealed class SwapState
{
    public bool Used { get; private set; }
    public byte First { get; private set; } = 255;
    public byte Second { get; private set; } = 255;
    public bool Committed => First != 255 && Second != 255;
    public bool Select(byte first, byte second)
    {
        if (Used || (first == 255 && second != 255) || (first != 255 && first == second)) return false;
        First = first; Second = second;
        return true;
    }
    public bool Apply(byte first, byte second)
    {
        if (Used || first == 255 || second == 255 || first == second) return false;
        First = first; Second = second; Used = true;
        return true;
    }
    public void ClearMeeting() { First = Second = 255; }
}
