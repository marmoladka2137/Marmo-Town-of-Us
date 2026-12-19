using TownOfUs.Events.TouEvents;

namespace TouMarmo.Modules;

internal sealed class EchoHistory
{
    private readonly SortedSet<string> roles = new(StringComparer.OrdinalIgnoreCase);
    private int due;
    private bool sent;

    // Only completed effects with a player target. No kills, attempts, reactions or removals.
    internal static bool Accepted(AbilityType action, string? result)
    {
        if (result?.Contains("fail", StringComparison.OrdinalIgnoreCase) == true ||
            result?.Contains("block", StringComparison.OrdinalIgnoreCase) == true ||
            result?.Contains("cancel", StringComparison.OrdinalIgnoreCase) == true) return false;
        return action switch
        {
            AbilityType.ClericCleanse => result != "0",
            AbilityType.MedicShield or AbilityType.MonarchKnight or
            AbilityType.ClericBarrier or AbilityType.DeputyCamp or AbilityType.LookoutWatch or
            AbilityType.HunterStalk or AbilityType.WardenFortify or AbilityType.OracleBless or
            AbilityType.OracleConfess or AbilityType.FairyProtect or AbilityType.JailorJail or
            AbilityType.PoliticianCampaign or AbilityType.TransporterTransport or AbilityType.MagicMirror or
            AbilityType.BlackmailerBlackmail or AbilityType.HypnotistHypno or AbilityType.EclipsalBlind or
            AbilityType.HerbalistConfuse or AbilityType.HerbalistExpose or AbilityType.HerbalistProtect or
            AbilityType.PuppeteerControl or AbilityType.SpellslingerHex or AbilityType.ArsonistDouse or
            AbilityType.GlitchInitialHack or AbilityType.GlitchMimic or AbilityType.MercenaryBribe or
            AbilityType.MercenaryGuard or AbilityType.PlaguebearerInfect or AbilityType.VampireBite or
            AbilityType.ShapeshifterShift or AbilityType.ProsecutorProsecutes => true,
            _ => false
        };
    }

    internal void Record(byte source, byte target, string role)
    {
        if (source != target && due == 0 && !sent && !string.IsNullOrWhiteSpace(role)) roles.Add(role.Trim());
    }
    internal void Death(int meeting)
    {
        if (!sent && due == 0) due = meeting + 1;
    }
    internal void Revive() => due = 0;
    internal string? Publish(int meeting)
    {
        if (sent || due == 0 || due > meeting) return null;
        sent = true;
        return roles.Count == 0 ? "No role interactions were detected." :
            "The following roles interacted with this player:\n• " + string.Join("\n• ",roles);
    }
}

internal sealed class EchoInbox
{
    private readonly HashSet<byte> seen = [];
    private readonly Dictionary<byte,(int Meeting,string Text)> pending = [];
    internal bool Pending => pending.Count != 0;
    internal void Receive(byte owner,int meeting,string message)
    {
        if (meeting > 0 && seen.Add(owner)) pending.Add(owner,(meeting,message));
    }
    internal void Flush(int meeting, Func<byte,string,bool> show)
    {
        if (pending.Count == 0) return;
        foreach (var (id,item) in pending.ToArray())
            if (item.Meeting < meeting || item.Meeting == meeting && show(id,item.Text)) pending.Remove(id);
    }
}
