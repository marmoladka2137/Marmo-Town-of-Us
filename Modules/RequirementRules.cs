namespace TouMarmo.Modules;
public static class RequirementRules
{
    public static int Effective(int configured, int alive) => Math.Max(1, Math.Min(configured, alive - 2));
}
