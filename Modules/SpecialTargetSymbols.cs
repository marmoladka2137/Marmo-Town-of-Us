using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Neutral;

namespace TouMarmo.Modules;

// Called by the common meeting/world name formatter. Use synchronized role
// state and the formatter's existing observer permission.
internal static class SpecialTargetSymbols
{
    internal static string Append(string name,PlayerControl target,bool observer)
    {
        var viewer=PlayerControl.LocalPlayer;
        if (!viewer || !target || !target.Data || LobbyBehaviour.Instance) return name;
        if (!observer) return AppendFromOwner(name, viewer, target);

        foreach(var owner in PlayerControl.AllPlayerControls)
        {
            name = AppendFromOwner(name, owner, target);
        }
        return name;
    }

    private static string AppendFromOwner(string name, PlayerControl owner, PlayerControl target)
    {
        if (!MarmoSession.Alive(owner) || !owner.Data.Role) return name;
        // Use the same colored text glyphs as Mira's original name formatter.
        // Each effect has its own symbol/color, independent of the role icon.
        var symbol = owner.Data.Role switch
        {
            DictatorRole when DictatorRuntime.Taken(owner.PlayerId,target.PlayerId) =>
                "<color=#F1A134> ♠</color>",
            DoctorRole when Doctor.DoctorRuntime.States.TryGetValue(owner.PlayerId,out var doctor) &&
                (doctor.Marks.Contains(target.PlayerId)||doctor.Shields.Contains(target.PlayerId)) =>
                "<color=#46CADC> +</color>",
            SweetsRole when Sweets.SweetsRuntime.HasFlower(owner.PlayerId,target.PlayerId) =>
                "<color=#FF83BD> ★</color>",
            PapetirRole when Papetir.PapetirRuntime.Ledger.Cursed(owner.PlayerId,target.PlayerId) =>
                "<color=#D6C7A0> †</color>",
            PelicanRole when Pelican.PelicanRuntime.Marked(owner.PlayerId,target.PlayerId) =>
                "<color=#F5BE55> &</color>",
            LoanSharkRole when SupportRoleRuntime.HasLoan(owner.PlayerId,target.PlayerId) =>
                "<color=#E1942A> $</color>",
            ManipulatorRole when Manipulator.ManipulatorRuntime.VictimSession(target)?.Owner==owner =>
                "<color=#27C8D1> @</color>",
            TownOfUs.Roles.Neutral.SoulCollectorRole when target.TryGetModifier(out ReapedModifier? mark)&&mark.OwnerId==owner.PlayerId =>
                "<color=#99FFCC> 乂</color>",
            _ => null
        };
        return symbol != null && !name.Contains(symbol,StringComparison.Ordinal) ? name + symbol : name;
    }
}
