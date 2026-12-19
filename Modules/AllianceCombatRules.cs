namespace TouMarmo.Modules;

public static class AllianceCombatRules
{
    public static bool Block(bool samePlayer,bool pairedLovers,bool sourceCrewpostor,bool targetCrewpostor,
        bool sourceImpostor,bool targetImpostor) => !samePlayer && (pairedLovers ||
        sourceCrewpostor && (targetImpostor || targetCrewpostor) || targetCrewpostor && sourceImpostor);

    // Control and information abilities are deliberately not attacks. The
    // resulting lethal action is checked separately against its actual victim.
    public static bool Harmful(string type,bool killButton) => killButton || type is
        "ArsonistDouseButton" or "SpellslingerHexButton" or "SpellslingerHexBombButton" or
        "PelicanSwallowButton" or "HuggerMapButton" or "HunterStalkButton" or "AmbusherAmbushButton";
}
