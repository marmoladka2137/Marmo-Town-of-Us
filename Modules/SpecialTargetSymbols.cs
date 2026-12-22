using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Utilities;

namespace TouMarmo.Modules;

// Called by the common meeting/world name formatter. Use synchronized role
// state and the formatter's existing observer permission.
internal static class SpecialTargetSymbols
{
    internal static string Append(string name,PlayerControl target,bool observer)
    {
        var viewer=PlayerControl.LocalPlayer;
        if (!viewer || !target || !target.Data || LobbyBehaviour.Instance) return name;
        foreach(var owner in PlayerControl.AllPlayerControls)
        {
            if (!MarmoSession.Alive(owner) || !owner.Data.Role || (!observer && owner.PlayerId!=viewer.PlayerId)) continue;
            bool marked=owner.Data.Role switch
            {
                DictatorRole => DictatorRuntime.Taken(owner.PlayerId,target.PlayerId),
                DoctorRole => Doctor.DoctorRuntime.States.TryGetValue(owner.PlayerId,out var doctor) &&
                    (doctor.Marks.Contains(target.PlayerId)||doctor.Shields.Contains(target.PlayerId)),
                SweetsRole => Sweets.SweetsRuntime.HasFlower(owner.PlayerId,target.PlayerId),
                PapetirRole => Papetir.PapetirRuntime.Ledger.Cursed(owner.PlayerId,target.PlayerId),
                PelicanRole => Pelican.PelicanRuntime.Marked(owner.PlayerId,target.PlayerId),
                LoanSharkRole => SupportRoleRuntime.HasLoan(owner.PlayerId,target.PlayerId),
                ManipulatorRole => Manipulator.ManipulatorRuntime.VictimSession(target)?.Owner==owner,
                TownOfUs.Roles.Neutral.SoulCollectorRole => target.TryGetModifier(out ReapedModifier mark)&&mark.OwnerId==owner.PlayerId,
                _ => false
            };
            if (!marked) continue;
            var icon=MiscUtils.GetRoleTmpIcon(owner.Data.Role);
            if (!string.IsNullOrEmpty(icon) && !name.Contains(icon,StringComparison.Ordinal))
                name+=" <size=70%>"+icon+"</size>";
        }
        return name;
    }
}
