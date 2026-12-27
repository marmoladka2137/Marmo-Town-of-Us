namespace TouMarmo.Modules.Settings;

// Keep each faction's native and MTOU option groups together without moving
// option ownership: config keys and the synchronized option registry stay intact.
internal static class ModifierMenuOrder
{
    internal const uint Alliance = 0;
    internal const uint Universal = 100;
    internal const uint UniversalMarmo = 101;
    internal const uint Crewmate = 200;
    internal const uint Impostor = 300;
    internal const uint ImpostorMarmo = 301;
    internal const uint SelfDestruct = 302;
    internal const uint Quickdraw = 303;
    internal const uint Assailant = 400;
    internal const uint ExtraShots = 401;
    internal const uint Silence = 402;
    internal const uint HeavyHand = 403;
    internal const uint Hiders = 500;
    internal const uint Seekers = 501;
}
