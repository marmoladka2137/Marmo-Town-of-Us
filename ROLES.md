# Roles

[Polski](ROLES.pl.md) · [Modifiers](MODIFIERS.md)

Short descriptions for the normal role set. Categories follow RoleAlignment in the source. Other game modes may use separate role variants. Host settings can change limits and behavior.

The local beta incorporates selected role intro sounds and refreshed ability and role icons from Town of Us: Mira 1.8.0. See [asset credits](ASSET_CREDITS.md).

## Crewmate Afterlife

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Haunter](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateAfterlife/HaunterRole.cs) | Finish ghost tasks to reveal Impostors. Configurable arrows can show you and Impostors to each other. Impostors can catch you first. | Crew victory. | TOU Mira |

## Crewmate Hider

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Chameleon](IntegratedTownOfUs/Roles/HideAndSeek/Hider/HnsChameleonRole.cs) | Turn invisible briefly to hide from the seeker. | Crew victory. | TOU Mira |

## Crewmate Investigative

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Analyst](Roles/AnalystRole.cs) | Receive private counts of living players after meetings. The host can set the frequency, enable an opening report and hide the Neutral count. | Crew victory. | MTOU |
| [Aurial](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/AurialRole.cs) | Sense nearby ability use at its location: green for Crew, red for Impostors and Neutrals. | Crew victory. | TOU Mira |
| [Exorcist](Roles/ExorcistRole.cs) | Gather the configured number of bodies to use Prayer. Prayer reveals two living suspects (one real killer and one decoy) and the killer's role at the next meeting. | Crew victory. | MTOU |
| [Forensic](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/ForensicRole.cs) | Inspect crime scenes and check players for evidence they were there. | Crew victory. | TOU Mira |
| [Investigator](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/InvestigatorRole.cs) | Follow player footprints. Invisible players leave no visible trail. | Crew victory. | TOU Mira |
| [Lookout](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/LookoutRole.cs) | Watch players, then learn who or which roles interacted with them at the meeting. | Crew victory. | TOU Mira |
| [Medium](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/MediumRole.cs) | Leave your body to move through walls and see ghosts. Your unattended body can be killed. | Crew victory. | TOU Mira |
| [Mystic](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/MysticRole.cs) | Receive death alerts and arrows toward bodies. | Crew victory. | TOU Mira |
| [Seer](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/SeerRole.cs) | Check a player to reveal their alliance. | Crew victory. | TOU Mira |
| [Snitch](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/SnitchRole.cs) | Finish tasks to reveal Impostors; approaching completion exposes you to them. Optional protection until revealed. | Crew victory. | TOU Mira |
| [Sonar](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/SonarRole.cs) | Track players with directional arrows. | Crew victory. | TOU Mira |
| [Spy](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/SpyRole.cs) | See player colors on Admin instead of only room counts. | Crew victory. | TOU Mira |
| [Trapper](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/TrapperRole.cs) | Place traps to learn the roles of players who passed through at the next meeting. | Crew victory. | TOU Mira |
| [Enigma](Roles/EnigmaRole.cs) | Complete selected investigation missions, inspect suspects, and keep progress across meetings to reveal a hidden killer. | Crew victory. | MTOU |

## Crewmate Killing

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Composter](Roles/ComposterRole.cs) | Place invisible, single-use traps. The first other player to enter dies; you are immune. | Crew victory. | MTOU |
| [Deputy](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/DeputyRole.cs) | Camp a player. If they die, try to shoot their killer at the next meeting; a wrong attempt kills nobody. | Crew victory. | ToU, reworked |
| [Furas](Roles/FurasRole.cs) | Set spawn points and control your pet to attack. Your body stays vulnerable; killing Crew may cost your abilities. | Crew victory. | MTOU |
| [Hunter](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/HunterRole.cs) | Stalk a player. If they use an ability, you may kill them. Killing a caught Crewmate that round makes you leave after the meeting. | Crew victory. | ToU, reworked |
| [Officer](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/OfficerRole.cs) | Load limited ammunition and shoot suspects. Misfires carry a penalty. | Crew victory. | ToU, reworked |
| [Sheriff](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/SheriffRole.cs) | Shoot suspected evils. Shooting a Crewmate can kill you or cost your gun, depending on settings. | Crew victory. | ToU, reworked |
| [Veteran](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/VeteranRole.cs) | Go on alert to kill anyone who interacts with you. | Crew victory. | TOU Mira |
| [Vigilante](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/VigilanteRole.cs) | Guess roles during meetings. Correct guesses kill targets; wrong guesses may cost your life unless protected by Safe Shots. | Crew victory. | TOU Mira |

## Crewmate Power

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Bandit](Roles/BanditRole.cs) | Choose a target. Borrow their role after the next meeting, then return it after the following meeting. You stay Crew. | Crew victory. | MTOU |
| [Jailor](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/JailorRole.cs) | Jail a player, question them privately and choose whether to execute them at the meeting. | Crew victory. | ToU, reworked |
| [Mayor](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/MayorRole.cs) | Reveal yourself to gain extra votes and show your role to everyone. | Crew victory. | TOU Mira |
| [Monarch](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/MonarchRole.cs) | Knight players to give them extra meeting votes. Gain an extra vote after using all Knights if at least one recipient is Crew. | Crew victory. | TOU Mira |
| [Necromancer](Roles/NecromancerRole.cs) | Control a corpse for an attack or send it toward its killer. Meetings end corpse abilities. Killing Crew can permanently disable your Kill ability. | Crew victory. | MTOU |
| [Politician](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/PoliticianRole.cs) | Campaign to half the Crewmates, then reveal as Mayor. | Crew victory. | TOU Mira |
| [Prosecutor](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/ProsecutorRole.cs) | Force an ejection with extra votes and see who voted for whom. | Crew victory. | TOU Mira |
| [Swapper](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/SwapperRole.cs) | Swap the votes received by two players at a meeting. | Crew victory. | TOU Mira |
| [Time Lord](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/TimeLordRole.cs) | Rewind recent movement. The configured rewind risk can cause a random death. | Crew victory. | TOU Mira |

## Crewmate Protective

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Altruist](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/AltruistRole.cs) | Revive dead Crewmates. You and revived players cannot call emergency meetings. | Crew victory. | TOU Mira |
| [Cleric](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/ClericRole.cs) | Cleanse harmful effects or place barriers that block interactions. | Crew victory. | ToU, reworked |
| [Doctor](Roles/DoctorRole.cs) | Shield players and mark living Crewmates to unlock Reveal. Revealing too early disables marking for one round. The Doctor can always be voted out. | Crew victory. | MTOU |
| [Medic](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/MedicRole.cs) | Give a player a protective shield. | Crew victory. | ToU, reworked |
| [Mirrorcaster](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/MirrorcasterRole.cs) | Protect a player with a mirror. A blocked direct attack lets you unleash against another player. | Crew victory. | ToU, reworked |
| [Oracle](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/OracleRole.cs) | Ask players to confess or protect them from meeting abilities. Your death can reveal a confession. | Crew victory. | TOU Mira |
| [Warden](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/WardenRole.cs) | Fortify players to block interactions outside meetings. | Crew victory. | ToU, reworked |

## Crewmate Support

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Barkeeper](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/BarkeeperRole.cs) | Share drinks to roleblock players; spilled drinks can change movement speed. | Crew victory. | TOU Mira |
| [Engineer](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/EngineerTouRole.cs) | Fix sabotages remotely and use vents. | Crew victory. | TOU Mira |
| [Imitator](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/ImitatorRole.cs) | Copy a dead Crewmate role. Some roles are restricted when several Imitators are alive. | Crew victory. | TOU Mira |
| [Plumber](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/PlumberRole.cs) | Trap nearby vents with nails and flush players out of vents. | Crew victory. | ToU, reworked |
| [Sentry](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/SentryRole.cs) | Place stationary cameras or attach cameras to players. Watch both from the portable monitor; attached cameras periodically lose signal. | Crew victory. | TOU Mira |
| [Transporter](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/TransporterRole.cs) | Swap the positions of two players, alive or dead. | Crew victory. | TOU Mira |
| [Wladca](Roles/WladcaRole.cs) | Empower temporarily improves vision and resistance to Lights and Comms, as enabled in lobby settings. | Crew victory. | MTOU |
| [Mechanic](Roles/MechanicRole.cs) | Use Tune Up within normal interaction range to gradually reduce a player's ability cooldowns. | Crew victory. Activation delay and reduction duration are configurable separately. | MTOU |

## Game Outlier

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Spectator](IntegratedTownOfUs/Roles/Other/SpectatorRole.cs) | Watch the match without taking part. | Spectate. | TOU Mira |

## Impostor Concealing

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Eclipsal](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/EclipsalRole.cs) | Reduce other players' vision. | Impostor victory. | TOU Mira |
| [Escapist](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/EscapistRole.cs) | Mark a location, then teleport back to it. | Impostor victory. | TOU Mira |
| [Grenadier](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/GrenadierRole.cs) | Throw a flashbang to blind nearby players. | Impostor victory. | TOU Mira |
| [Morphling](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/MorphlingRole.cs) | Sample a player, then copy their appearance. | Impostor victory. | TOU Mira |
| [Swooper](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/SwooperRole.cs) | Turn invisible briefly to approach or escape players. | Impostor victory. | TOU Mira |
| [Venerer](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/VenererRole.cs) | Kills upgrade your power: camouflage, sprint, then freeze nearby players. | Impostor victory. | TOU Mira |

## Impostor Killing

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Ambusher](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/AmbusherRole.cs) | Track a player and ambush someone near them. Successful Ambush kills have a separate configurable cooldown. | Impostor victory. | TOU Mira |
| [Bomber](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/BomberRole.cs) | Place bombs that kill players in range after a delay. | Impostor victory. | TOU Mira |
| [Parasite](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/ParasiteRole.cs) | Control an infected player, then leave them to die away from you. | Impostor victory. | TOU Mira |
| [Scavenger](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/ScavengerRole.cs) | Kill assigned targets for a shorter cooldown. Killing others increases it. | Impostor victory. | TOU Mira |
| [Warlock](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/WarlockRole.cs) | Curse a player, then use them to kill someone nearby. | Impostor victory. | TOU Mira |
| [Cowboy](Roles/CowboyRole.cs) | Aim and shoot a visible player before the timer expires. Walls and shields block shots. | Impostor victory. | MTOU |

## Impostor Power

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Ambassador](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/AmbassadorRole.cs) | Retrain Impostors into other allowed roles. | Impostor victory. | TOU Mira |
| [Herbalist](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/HerbalistRole.cs) | Use plants to expose roles, confuse players or protect a target. | Impostor victory. | ToU, reworked |
| [Hugger](Roles/HuggerRole.cs) | Hug to kill instantly. At meetings, once each per game: kill a non-Impostor or give an Impostor Double Shot. | Impostor victory. | MTOU |
| [Puppeteer](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/PuppeteerRole.cs) | Control another player and make them attack. | Impostor victory. | TOU Mira |
| [Spellslinger](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/SpellslingerRole.cs) | Hex players, then trigger a Hex Bomb when the remaining targets are marked. | Impostor victory. | TOU Mira |
| [Sweets](Roles/SweetsRole.cs) | Give flowers to non-Impostors, then Pollinate for a chance to kill each recipient. Flowers reset so you can repeat. | Impostor victory. | MTOU |
| [Traitor](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/TraitorRole.cs) | Join the Impostors when the original Impostors are gone. | Impostor victory. | TOU Mira |

## Impostor Seeker

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Camouflager](IntegratedTownOfUs/Roles/HideAndSeek/Seeker/HnsCamouflagerRole.cs) | Disguise as a hider to blend in while hunting. | Impostor victory. | TOU Mira |

## Impostor Support

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Blackmailer](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/BlackmailerRole.cs) | Silence a player during the next meeting. | Impostor victory. | TOU Mira |
| [Bootlegger](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/BootleggerRole.cs) | Share a drink to roleblock a player. | Impostor victory. | TOU Mira |
| [Hypnotist](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/HypnotistRole.cs) | Hypnotize players, then trigger Mass Hysteria to distort what they see. | Impostor victory. | TOU Mira |
| [Janitor](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/JanitorRole.cs) | Clean bodies so they cannot be reported. | Impostor victory. | TOU Mira |
| [Manipulator](Roles/ManipulatorRole.cs) | Use a tablet to force a player to kill or die. Observe them while immobile; their kill counts as yours. No ordinary Kill. | Impostor victory. | MTOU |
| [Miner](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/MinerRole.cs) | Place connected vents around the map. | Impostor victory. | TOU Mira |
| [Undertaker](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/UndertakerRole.cs) | Drag and drop bodies to hide them. | Impostor victory. | TOU Mira |

## Neutral Afterlife

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Spectre](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralAfterlife/SpectreRole.cs) | Complete your tasks as a ghost to earn your own victory. | Complete your ghost tasks. | ToU, reworked |

## Neutral Benign

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Amnesiac](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralBenign/AmnesiacRole.cs) | Remember a dead player to take their role. Optionally win with Crew if you never remember. | Follow your new role, or the configured Crew victory. | TOU Mira |
| [Dirtek](Roles/SoulguardRole.cs) | Protect an assigned player while alive. Your death kills them. See your target's marker and send private messages to them. | You and your target survive. | MTOU |
| [Fairy](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralBenign/FairyRole.cs) | Protect your assigned target and share their victory. | Your target wins. | ToU, reworked |
| [Mercenary](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralBenign/MercenaryRole.cs) | Bribe players to gain access to their win conditions. | Win through a bribed player. | TOU Mira |
| [Survivor](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralBenign/SurvivorRole.cs) | Inspect players to learn their role category at meetings. Join an eligible Impostor or independent Neutral team. | Survive, or follow your joined team's win condition. | TOU Mira |
| [Dictator](Roles/DictatorRole.cs) | Steal votes and redirect them to your own meeting choice until you die.  The theft activates after a configurable delay. | A player whose vote you stole wins. | MTOU |

## Neutral Evil

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Doomsayer](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralEvil/DoomsayerRole.cs) | Guess enough player roles correctly to win. | Reach the correct-guess quota. | TOU Mira |
| [Executioner](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralEvil/ExecutionerRole.cs) | Get your target voted out. If enabled, change to a random Crewmate target or become Amnesiac once in the first round. | Have your target voted out. | ToU, reworked |
| [Gambler](Roles/GamblerRole.cs) | Mark players at meetings. The first active marked death next round earns a Cash Out shot. Land it to earn your victory. | After the configured number of successful Cash Out kills, choose to end the game and win, win with others, or receive no victory. Requirement scales automatically with living players. | MTOU |
| [Jester](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralEvil/JesterRole.cs) | Get voted out to win. A normal kill does not count. | Get voted out. | ToU, reworked |
| [Papetir](Roles/PapetirRole.cs) | Create paper bodies. Repeated reporters become cursed; killing Papetir removes their curse. | After the required curse victims, choose to end the game and win, win with others, or receive no victory. Requirement scales automatically with living players. An optional setting lets you win with others when you reach only the reduced goal. | MTOU |
| [Soul Collector](SoulImport/Roles/SoulCollectorRole.cs) | Reap nearby players and collect their souls after death. The host synchronizes collected souls and the passive soul from living reaped players at meetings. | Collect enough souls to become Death. Requirement scales automatically with living players. | TOU Mira 1.8.0, supplied DLL |
| [Death](SoulImport/Roles/DeathRole.cs) | Transform from Soul Collector. Survive the meeting to claim victory, with the configured aftermath. Soul Collector settings can allow Assassin to guess Death. | Survive the meeting after transforming. Ejection, including by Prosecutor, prevents the win. | TOU Mira 1.8.0, supplied DLL |

## Neutral Killing

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Pelican](Roles/PelicanRole.cs) | Select a nearby player, then move freely while Swallow activates. They stay playable but slow down. Reach the round target to eliminate them at the next meeting; dying frees them. | Standard Neutral Killing victory. Requirement scales automatically with living players. | MTOU |
| [Arsonist](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/ArsonistRole.cs) | Douse players, then ignite your marked targets. | Ignite the required survivors. | TOU Mira |
| [Barszcz](Roles/BarszczRole.cs) | After a kill, swap with the farthest living player and reveal the body with an arrow to everyone. | Be the last killer alive. | MTOU |
| [Glitch](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/GlitchRole.cs) | Hack players to block abilities, or mimic their appearance. | Be the last killer alive. | TOU Mira |
| [Juggernaut](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/JuggernautRole.cs) | Each kill reduces your kill cooldown. | Be the last killer alive. | TOU Mira |
| [Medusa](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/MedusaRole.cs) | Petrify attackers and hide their bodies as statues. | Be the last killer alive. | TOU Mira |
| [Pestilence](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/PestilenceRole.cs) | Kill as the transformed Plaguebearer. Meeting-guess protection depends on lobby settings. | Be the last killer alive. | TOU Mira |
| [Plaguebearer](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/PlaguebearerRole.cs) | Infect everyone to transform into Pestilence. | Transform, then win as Pestilence. | TOU Mira |
| [Vampire](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/VampireRole.cs) | Kill or convert eligible players to build the Vampire faction. | Vampires are the last killers. | TOU Mira |
| [Werewolf](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/WerewolfRole.cs) | Rampage to gain the ability to kill. | Be the last killer alive. | TOU Mira |

## Neutral Outlier

| Role | Ability | Goal | Origin |
|---|---|---|---|
| [Chef](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralOutlier/ChefRole.cs) | Cook bodies and serve enough portions to meet your quota. | After the serving quota, choose to end the game and win, win with others, or receive no victory. | TOU Mira |
| [Inquisitor](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralOutlier/InquisitorRole.cs) | Find the players holding your target roles and kill them. Killing a non-target removes Vanquish. | All Heretics die. | ToU, reworked |
| [Gravedigger](Roles/GravediggerRole.cs) | Bury nearby bodies. At a meeting, permanently inherit one buried role instead. | After the required burials, settings determine whether to win, end the game and win, do nothing, or inherit a buried role while keeping the Gravedigger win. Requirement scales automatically with living players. An optional setting lets you win with others when you reach only the reduced goal. | MTOU |
| [Loan Shark](Roles/LoanSharkRole.cs) | Give nearby players one speed loan each until the meeting. Every recipient who survives to the meeting repays their loan. | After the configured repayments, settings determine whether to end the game and win, win with the eventual winners without ending the game, or receive no victory. The ability activates after a configurable delay. Requirement scales automatically with living players. | MTOU |
