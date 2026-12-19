namespace TouMarmo.Modules;
public static class RequirementRules
{
    public static int Effective(int configured, int alive) => Math.Max(1, Math.Min(configured, alive - 2));
    public static int BelowFive(int configured,int alive,bool enabled) =>
        enabled && alive<5 ? Effective(configured,alive) : Math.Max(1,configured);
    public static int StealLimit(int configured,int lowPlayerLimit,int alive,bool enabled) =>
        enabled && alive<5 ? Math.Min(configured<=0?int.MaxValue:configured,lowPlayerLimit<=0?int.MaxValue:lowPlayerLimit)
            : configured<=0?int.MaxValue:configured;
}
