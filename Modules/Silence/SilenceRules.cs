namespace TouMarmo.Modules.Silence;

public static class SilenceRules
{
    public static bool SuppressLunge(bool hasSilence, bool selfKill) => hasSilence && !selfKill;
}
