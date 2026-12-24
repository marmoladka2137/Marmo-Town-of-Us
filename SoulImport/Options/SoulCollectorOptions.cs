using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using TownOfUs.Roles.Neutral;

namespace TownOfUs.Options.Roles.Neutral;

public sealed class SoulCollectorOptions : AbstractRoleOptionGroup<SoulCollectorRole>
{
	public override string GroupName => MiraLocaleManager.Get("TownOfUsMira.Role.SoulCollector", "Soul Collector");

	[ModdedNumberOption("TownOfUsMira.Role.SoulCollector.Options.ReapCooldown", 5f, 120f, 2.5f, MiraNumberSuffixes.Seconds, null, false)]
	public float ReapCooldown { get; set; } = 25f;

	public ModdedNumberOption ReapUses { get; } = new ModdedNumberOption("TownOfUsMira.Role.SoulCollector.Options.ReapUses", 5f, 0f, 30f, 1f, "∞", "#", MiraNumberSuffixes.None, "0");

	public ModdedNumberOption ReapRadius { get; set; } = new ModdedNumberOption("TownOfUsMira.Role.SoulCollector.Options.ReapRadius", 0.3f, 0.05f, 1f, 0.05f, MiraNumberSuffixes.Distance, "0.00");

	public ModdedNumberOption LivingReapsToGainPassiveSoul { get; } = new ModdedNumberOption("TownOfUsMira.Role.SoulCollector.Options.LivingReapsToGainPassiveSoul", 3f, 0f, 10f, 1f, "#", "#", MiraNumberSuffixes.None, "0");

	public ModdedNumberOption SoulsNeededToWin { get; } = new ModdedNumberOption("TownOfUsMira.Role.SoulCollector.Options.SoulsNeededToWin", 6f, 1f, 10f, 1f, "#", "#", MiraNumberSuffixes.None, "0");

	[ModdedNumberOption("TownOfUsMira.Role.SoulCollector.Options.CollectCooldown", 5f, 120f, 2.5f, MiraNumberSuffixes.Seconds, null, false)]
	public float CollectCooldown { get; set; } = 5f;

	public ModdedNumberOption CollectUses { get; } = new ModdedNumberOption("TownOfUsMira.Role.SoulCollector.Options.CollectUses", 5f, 0f, 30f, 1f, "∞", "#", MiraNumberSuffixes.None, "0");

	[ModdedEnumOption<ScWinOptions>("TownOfUsMira.Role.SoulCollector.Options.AfterWin", (ScWinOptions[]?)null, new string[] { "TownOfUsMira.Role.SoulCollector.Options.WinEnumEndsGame", "TownOfUsMira.Role.SoulCollector.Options.WinEnumCondemns", "TownOfUsMira.Role.SoulCollector.Options.WinEnumNothing" })]
	public ScWinOptions DeathWin { get; set; } = ScWinOptions.EndsGame;

	[ModdedToggleOption("Assassin Can Guess Death")]
	public bool AssassinCanGuessDeath { get; set; }

	public ModdedToggleOption DeathAnonymizeWin { get; set; } = new ModdedToggleOption("TouOptionNeutAnonymousVictoryWin", defaultValue: false)
	{
		Visible = () => OptionGroupSingleton<SoulCollectorOptions>.Instance.DeathWin != ScWinOptions.EndsGame
	};

	[ModdedToggleOption("TownOfUsMira.Role.SoulCollector.Options.CanVent")]
	public bool CanVent { get; set; }

	[ModdedToggleOption("TownOfUsMira.Role.SoulCollector.Options.ImpVision")]
	public bool ImpostorVision { get; set; } = true;
}
