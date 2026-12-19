using MiraAPI.GameOptions;using MiraAPI.Modifiers;using Reactor.Utilities;using UnityEngine;
using TownOfUs.Modifiers.Crewmate;using TownOfUs.Modifiers.Game.Assailant;using TownOfUs.Roles.Crewmate;
using TownOfUs.Modules;using TownOfUs.Options;using TownOfUs.Options.Roles.Crewmate;
using TouMarmo.Modules.BallisticShield;
public class AssassinHarness:AssassinModifier {
 public PlayerControl player=null!;public DummyMenu shapeMenu=new();public DummyMenu meetingMenu=new();public bool ClickHandler(PlayerControl victim)
        {
            if (TouMarmo.Modules.BallisticShield.BallisticShieldRuntime.TryBlockGuess(Player, player,
                TouMarmo.Modules.BallisticShield.GuessShotKind.Assassin))
            {
                shapeMenu.Close();
                return false;
            }
            if (victim.HasDied() || Player.HasDied())
            {
                return false;
            }

            if (victim != Player && victim.TryGetModifier<OracleBlessedModifier>(out var oracleMod))
            {
                OracleRole.RpcOracleBlessNotify(PlayerControl.LocalPlayer, oracleMod.Oracle, victim);

                MeetingMenu.Instances.Do(x => x.HideSingle(victim.PlayerId));

                shapeMenu.Close();
                LastGuessedItem = string.Empty;
                LastAttemptedVictim = null;

                return false;
            }

            if (victim == Player && Player.TryGetModifier<DoubleShotModifier>(out var modifier) && !modifier.Used)
            {
                modifier!.Used = true;

                Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Impostor));

                var notificationText = MiraLocaleManager.Get(
                    "TownOfUsMira.Modifier.DoubleShotPreventedDeath",
                    "Your Double Shot has prevented you from dying this meeting!");

                var notif1 = Helpers.CreateAndShowNotification(
                    $"<b>{TownOfUsColors.ImpSoft.ToTextColor()}{notificationText}</color></b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: TouModifierIcons.DoubleShot.LoadAsset());

                notif1.AdjustNotification();

                shapeMenu.Close();
                LastGuessedItem = string.Empty;
                LastAttemptedVictim = null;

                return false;
            }
            Player.RpcMeetingMurder(victim, MeetingAnimation.PlayerNameplateAnimation, CustomTouMurderRpcs.GetRandomMeetingAnim(DeathAnimType.Nameplate),
                causeOfDeath: victim != Player ? "Guess" : "Misguess");

            if (victim != Player)
            {
                LastGuessedItem = string.Empty;
                LastAttemptedVictim = null;
                MeetingMenu.Instances.Do(x => x.HideSingle(victim.PlayerId));
            }

            maxKills--;

            var opts = OptionGroupSingleton<AssassinOptions>.Instance;
            if ((!IsImpostorAssassin && !opts.NeutAssassinMultiKill.Value) || (IsImpostorAssassin && !opts.ImpAssassinMultiKill.Value) || maxKills == 0 || victim == Player)
            {
                meetingMenu?.HideButtons();
            }

            shapeMenu.Close();
            return true;
        }}public class VigilanteHarness:VigilanteRole {public PlayerControl player=null!;public DummyMenu shapeMenu=new();public DummyMenu meetingMenu=new();public bool ClickHandler(PlayerControl victim)
        {
            if (TouMarmo.Modules.BallisticShield.BallisticShieldRuntime.TryBlockGuess(Player, player,
                TouMarmo.Modules.BallisticShield.GuessShotKind.Vigilante))
            {
                shapeMenu.Close();
                return false;
            }
            if (!OptionGroupSingleton<VigilanteOptions>.Instance.VigilanteMultiKill || MaxKills == 0 ||
                victim == Player)
            {
                meetingMenu.HideButtons();
            }

            if (victim != Player && victim.TryGetModifier<OracleBlessedModifier>(out var oracleMod))
            {
                OracleRole.RpcOracleBlessNotify(PlayerControl.LocalPlayer, oracleMod.Oracle, victim);

                MeetingMenu.Instances.Do(x => x.HideSingle(victim.PlayerId));

                shapeMenu.Close();

                return false;
            }

            if (victim == Player && (SafeShotsLeft != 0 || (OptionGroupSingleton<VigilanteOptions>.Instance.InfiniteSafeShots && !Player.HasModifier<ImitatorCacheModifier>())))
            {
                if(!OptionGroupSingleton<VigilanteOptions>.Instance.InfiniteSafeShots)SafeShotsLeft--;
                Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Impostor));

                var notif1 = Helpers.CreateAndShowNotification(
                    $"<b>{TownOfUsColors.Vigilante.ToTextColor()}{MiraLocaleManager.Get("TownOfUsMira.Role.VigilanteMultiShotFeedback").Replace("<count>", ((OptionGroupSingleton<VigilanteOptions>.Instance.InfiniteSafeShots && !Player.HasModifier<ImitatorCacheModifier>()) ? "∞" : SafeShotsLeft.ToString(TownOfUsPlugin.Culture)))}</color></b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: TouRoleIcons.Vigilante.LoadAsset());

                notif1.AdjustNotification();

                shapeMenu.Close();

                return false;
            }

            Player.RpcMeetingMurder(victim, MeetingAnimation.PlayerNameplateAnimation, CustomTouMurderRpcs.GetRandomMeetingAnim(DeathAnimType.Nameplate),
                causeOfDeath: victim != Player ? "Guess" : "Misguess");

            if (victim != Player)
            {
                meetingMenu.HideSingle(victim.PlayerId);
            }

            shapeMenu.Close();
            return true;
        }}namespace TouMarmo.Modules.BallisticShield { public static class BallisticShieldFeedback {private static int generation;    public const string BlockedMessage = "Your shot was blocked by a Ballistic Shield!";public static void Blocked(PlayerControl shooter, PlayerControl target)
    {
        if (shooter.AmOwner) MarmoSession.Notify(BlockedMessage);
        if (target.AmOwner && MarmoSession.Alive(target)) Coroutines.Start(Flash(++generation));
    }public static List<byte> Flashes=new(); private static System.Collections.IEnumerator Flash(int token){Flashes.Add(PlayerControl.LocalPlayer.PlayerId);yield break;}public static void Clear(){generation++;Flashes.Clear();}}}public class AssignmentHarness:AssignmentBase{public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && role.IsCrewmate();}
