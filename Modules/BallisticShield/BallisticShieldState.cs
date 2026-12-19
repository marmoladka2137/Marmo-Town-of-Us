namespace TouMarmo.Modules.BallisticShield;

public sealed class BallisticShieldState
{
    public bool Used { get; private set; }
    public bool Armed { get; private set; }
    public bool Active { get; private set; }
    public bool Arm()
    {
        if (Used) return false;
        Used = true; Armed = true; return true;
    }
    public void BeginMeeting() { Active = Armed; Armed = false; }
    public bool ArmForMeeting() { if (!Arm()) return false; BeginMeeting(); return true; }
    public void EndMeeting() { Active = Armed = false; }
    public void Expire() { Active = Armed = false; }
}
