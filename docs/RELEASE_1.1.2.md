# MTOU 1.1.2 — release verification

Prepared on 2026-12-05 from the latest local source after removal of the cancelled Note modifier and replacement of Doctor's reveal sound.

- Plugin/display version: **1.1.2**; assembly/file revision: **1.1.2.0**.
- Release build: **0 errors, 424 warnings**. Warnings remain and are not represented as a clean warning-free build.
- Build SDK: 10.0.403; target: net6.0; references: the pinned Among Us/BepInEx installation documented in BUILDING.md.
- The distribution uses the previous mod/dependency package, replacing only MTOU and public notices, plus a minimal console-disabled BepInEx configuration. Companion plugins were byte-compared against the reference installation.
- No launcher, base-game executable/data, game-generated interop/cache, personal profile, chat log, credentials or source code is included in the playable mod ZIP. Corresponding source is a separate download.
- Source-to-DLL reproducibility is checked locally with the same independently supplied build references; this does not certify third-party dependency provenance or fresh public-only prerequisite builds.

## Automated checks

The 32 suites below passed. They exercise production rule/runtime code with managed API doubles or static/compiled assembly checks; they do not simulate real Unity networking.

| Suite | Result | Output summary |
|---|---|---|
| Check-Rules | PASS | PASS: 998 algorithm assertions in memory. No output assembly.; PASS: XML, unique locale keys, short intro blurbs and six feature names.; PASS: 63 numeric RPC IDs unique and disjoint from existing enum IDs. |
| Check-LobbyInput | PASS | PASS: 13 production input/focus/debounce assertions |
| Check-AbilityArtwork | PASS | PASS 24 production alpha-fitting and role-nameplate assertions; not a Unity render. |
| Check-BodyArrowLifecycle | PASS | PASS 82 production delayed corpse-arrow lifecycle checks with game API doubles. No game launched.; PASS 20 production corpse-arrow cleanup checks with game API doubles. |
| Check-FreeplayModifierSync | PASS | PASS 7 production freeplay host-handler synchronization checks with three client API doubles. No live network transport. |
| Check-PapetirDraft | PASS | PASS 68 production PaperLedger, draft assignment and 16/24-player meeting-layout checks with API doubles.; PASS draft RPC authority/turn/concurrent-picker guards. Not a live multiplayer or Unity test. |
| Check-BuildCompatibility | PASS | PASS 12 production compatibility gate checks with API doubles; not multiplayer. |
| Check-Gravedigger | PASS | PASS 214 production Gravedigger ledger assertions; no game or multiplayer simulated. |
| Check-GravediggerArrows | PASS | PASS 18 production Gravedigger Tick/arrow lifecycle checks with game API doubles. No game launched.; PASS shared option object/default, English label and role descriptions. |
| Check-GravediggerBury | PASS | PASS 21 production CanBury checks with API doubles; not multiplayer. |
| Check-GravediggerInheritance | PASS | PASS: 19 assertions against production CaptureLocal/ActivateLocal; RPC order and inline role-card/own icon wiring verified. Unity visuals and multiplayer not executed. |
| Check-Manipulator | PASS | PASS 437 Manipulator clock assertions; not a Unity/network test. |
| Check-DynamicRequirements | PASS | PASS 3664 production dynamic requirement checks. No Unity or network transport. |
| Check-LobbyMimic | PASS | PASS 52 production session/command assertions with API doubles; not a multiplayer test. |
| Check-AmnesiacModifiers | PASS | PASS 12 production modifier-selection checks with API doubles.; PASS real Remember/dummy call sites use the policy; role assignment and host inheritance setting preserved. Not an in-game test. |
| Check-PracticeIcons | PASS | PASS 12 production button-selection assertions; no game launched.; PASS: original sprite references and gameplay timers are not assigned by the visual patch. |
| Check-PlumberRange | PASS | PASS 5 production Plumber range checks with API doubles; not native map geometry. |
| Check-SharedNativePatches | PASS | PASS: 352 explicit compiled Harmony targets checked against 3363 shared native boolean aliases |
| HudNecromancerTests | PASS | PASS 113 checks against production Necromancer buttons and label/numeric typography with game/TMP API doubles. No game launched. |
| MotionClockTests | PASS | PASS: 1060 playback-clock assertions; pure production class, no Unity runtime.; PASS: 32 return-to-lobby state assertions; new deadline implementation. |
| NativePetModelTests | PASS | PASS 48 checks against production native player model with Unity/animation/cosmetic API doubles. No game launched. |
| PapetirRuntimeTests | PASS | PASS 144 production Papetir report/meeting/curse/death/credit checks with game API doubles. RPC weaving, Unity and live multiplayer not executed. |
| PelicanUpdateTests | PASS | PASS 31877 checks against production Pelican ledger/runtime, delayed activation, meeting cooldown handler and native hat pagination with API doubles. No game or live multiplayer was launched. |
| PetVisibilityTests | PASS | PASS 372 checks against production pet registration, prefab creation, provider lifecycle and renderer rebinding with Unity/IL2CPP/Addressables API doubles. No Among Us or live multiplayer launched. |
| PlacementButtonTests | PASS | PASS 44 checks against production Sentry/Miner buttons and placement lifecycle with game API doubles. No game launched. |
| PlumberRuntimeTests | PASS | PASS 54 checks against production nail button/runtime, host vent observation and delayed passive with Unity/network API doubles. No game launched. |
| PrefabLoadingTests | PASS | PASS 30 checks against production map-prefab loading with native Addressables API doubles. |
| ProfileStoreTests | PASS | PASS seed only nonempty cosmetic ids; PASS per-slot change preserves other slots; PASS restart loads choices; PASS startup reset cannot replace choices; PASS explicit unequip persists across restart and seed; PASS explicit null means unequip; PASS reject noncosmetic keys; PASS re |
| RoleOptionOverviewTests | PASS | PASS 27 production combined option overview and Pestilence option/guessing checks with API doubles. No Unity UI or live network test. |
| StartupTests | PASS | PASS 16 startup reflection/timing checks; no game process launched by this test. |
| SwapTests | PASS | PASS 54 checks against production Swap modifier, state and Swapper vote handlers; game API doubles, no live multiplayer test. |
| VentSpikeTests | PASS | PASS Two nails fit the configured limit; PASS The same owner cannot exceed the limit; PASS Another Plumber has its own limit; PASS First entry records the trap owner and a nonlethal hit; PASS Polling and an RPC for one entry cannot double count; PASS A different vent triggers wit |

## Actual gameplay limits

Among Us was not launched for this release. Real host/client transport, full role interactions, repeated online games, expanded lobbies, animation rendering and Epic authentication/gameplay were not rerun. Automated passes are not a guarantee of crash-free play.

## Changes to release inputs

The release changes plugin/project version metadata and documentation. Gameplay code is the latest local no-Note/Doctor-sound tree. README, role/modifier lists, compatibility metadata and report are updated. The separate source includes all required MTOU compilation inputs, tests and original attribution/license files. Build references must be supplied separately.

The separately extracted source ZIP was rebuilt with SDK 10.0.403 and the same reference installation. The rebuilt DLL SHA-256 exactly matched the Release DLL: B5742C1C1998CA5070261AE5592A005B0D7434094BD69C653D868C21B090D0A0. Metadata fields and the embedded Doctor WAV were checked directly in the compiled assembly; the cancelled Note types are absent.

Release DLL SHA-256: `B5742C1C1998CA5070261AE5592A005B0D7434094BD69C653D868C21B090D0A0`. Code-input commit: `4def5e1648ff9ed335c416e0dd7a6396896f702a`. The final tag also records publication metadata.
