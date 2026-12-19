// This suite checks the ordinary alliance rules; explosion routing is checked
// separately against the compiled DLL by Tests/WiringTests.csproj.
namespace TouMarmo.Modules.Western;
public static class WesternRuntime
{
    public static bool ExplosionPair(PlayerControl source,PlayerControl target)=>false;
}
