using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using TownOfUs.Roles.Crewmate;

namespace TownOfUs.Options.Roles.Crewmate;

public sealed class HaunterOptions : AbstractRoleOptionGroup<HaunterRole>
{
    public override string GroupName => MiraLocaleManager.Get("TownOfUsMira.Role.Haunter", "Haunter");

    [ModdedNumberOption("TouOptionHaunterNumTasksLeftBeforeClickable", 0f, 5)]
    public float NumTasksLeftBeforeClickable { get; set; } = 3f;

    [ModdedNumberOption("TouOptionHaunterNumTasksLeftBeforeAlerted", 0f, 15)]
    public float NumTasksLeftBeforeAlerted { get; set; } = 1f;

    [ModdedToggleOption("TouOptionHaunterRevealNeutralRoles")]
    public bool RevealNeutralRoles { get; set; } = false;

    [ModdedEnumOption<HaunterRoleClickableType>("TouOptionHaunterCanBeClickedBy", (HaunterRoleClickableType[]?)null,
        ["TouOptionHaunterClickEnumEveryone", "TouOptionHaunterClickEnumNonCrew", "TouOptionHaunterClickEnumImpsOnly"])]
    public HaunterRoleClickableType HaunterCanBeClickedBy { get; set; } = HaunterRoleClickableType.NonCrew;

    [MiraAPI.GameOptions.Attributes.ModdedToggleOption("Impostors See Arrow To Haunter")]
    public bool ImpostorsSeeArrow {get;set;}=false;


    [MiraAPI.GameOptions.Attributes.ModdedToggleOption("Haunter Sees Arrows To Impostors")]
    public bool SeesImpostorArrows {get;set;}=true;


    [ModdedNumberOption("Tasks Required For Arrows",1f,30f,1f)]
    public float TasksRequiredForArrows {get;set;}=3f;

}

public enum HaunterRoleClickableType
{
    Everyone,
    NonCrew,
    ImpsOnly
}