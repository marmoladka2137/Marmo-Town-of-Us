# Local Cowboy / Self-Destruct update — 2026-12-13 (unpublished)

This snapshot adds Cowboy and Self-Destruct to the native Draft restoration
below. New artwork is generated with imagegen; countdown audio is the
user-supplied 1213.mp3 converted to PCM WAV. See ../REPORT.md for changes
and test limitations. This is a local build, not a published release.

# Local native Mira Draft restoration — 2026-12-13 (unpublished)

This snapshot restores Draft from AU-Avengers/TOU-Mira commit
`b56f24a0e5fed86ce7decddf227e292672ebd857`. The entire Draft renderer,
engine, buttons, lifecycle and the Windows/Android main asset bundles come
from that commit. The only change within those Draft files is four plugin
type references in DraftRPCS.cs: the two custom RPCs register under the
active TouMarmoPlugin instead of the standalone upstream TownOfUsPlugin.
No Draft design, color gradient, manual modifier stage, extra camera binding
or custom startup gate is added. Native role-assignment integration is also
restored; unrelated MTOU features remain in place.

See ../UPSTREAM_RESTORE_SHA256.json and ../REPORT.md for verification and
testing limits. This local build is not a new GitHub release. The following
release notes describe the preceding public source history.

# MTOU 1.1.2 source provenance

The 1.1.2 source archive corresponds to the tagged release tree and the DLL described in `docs/RELEASE_1.1.2.md`. Compilation inputs and resources are recorded in `BUILD_INPUT_SHA256SUMS.txt`; generated binaries and local game references are excluded. The code remains GPLv3 and third-party assets retain their notices.

The following inherited provenance notes are historical evidence. Their earlier version headlines do not identify the current release.

# Source provenance

Current MTOU publication: **1.1.0 Beta**, file revision **1.1.0.19**. Plugin ID: pl.marmo.toumarmo. The launcher and mod payload each record their corresponding source commit in installer-manifest.json; packaging-only commits do not change the gameplay DLL.

## Upstream base

[AU-Avengers/TOU-Mira](https://github.com/AU-Avengers/TOU-Mira), exact local checkout HEAD [b56f24a0e5fed86ce7decddf227e292672ebd857](https://github.com/AU-Avengers/TOU-Mira/commit/b56f24a0e5fed86ce7decddf227e292672ebd857), dated 2026-10-18, ToU Mira 1.7.9 Beta 1. This identifies the available upstream checkout, not proof that every integrated file originated at exactly that commit.

`IntegratedTownOfUs/` is compared by relative path and SHA-256 against `TownOfUs/` at that exact commit. See [source-provenance.csv](docs/audit/source-provenance.csv) for unchanged, modified and added files. New MTOU classes live in Roles, Modifiers, Buttons, Modules, Options, Events, Patches and Resources. Original namespaces and resource logical names are retained for compatibility. Modified integrated C# files carry a dated publication notice; original notices are retained.

The upstream working checkout had uncommitted changes, including Discord patches, locales, Jester and plugin/RPC code, plus untracked Composter additions. It was preserved, not reset. This preparation compares against Git HEAD rather than treating the dirty checkout as a pristine release.

## Why external is omitted

The main project already excludes `external/**/*.cs`; it compiles the integrated tree. A second full TOU source checkout and its binaries are unnecessary for this build. The exact upstream commit, original README, GPL text and per-file diff inventory preserve its provenance without compiling duplicate roles. Seven older integrated Composter files remain explicitly excluded by the project; the active Composter is `TouMarmo.Roles.ComposterRole`.

Submodule history: MiraAPI `7a4e8913677815c3a6fbd632fad3a05bb361ae3b` had a local plugin-credit change; AchievementsAPI checkout was `89448b6019338c524e7b2227f2204da485a49fe6`. The installed Achievements binary instead identifies `e62c9c9032d293187d170f2e4ac37d05c1c11a63`. The installed MiraAPI binary has no proven matching commit. These dependencies are **not** bundled in the plugin-only archive; do not substitute the submodule revisions as certified corresponding sources for unrelated binaries.

## Publication changes and limitations

Build configuration, version/metadata, documented all-client registration helper, stamp activation, portable test entry point and publication documents were changed in this copy. No gameplay mechanism was removed to hide a defect. Existing source-reference links are inventoried in docs/audit/source-references.csv; original author/license verification for all historic copied snippets remains incomplete. Filesystem dates are not asserted as development history.

## Native Draft UI update — 2026-12-12

The installed Syzyfowy Town Of Us 7.2.7 plugin was inspected as a local behavior reference at the user's request. Its published LICENSE reserves rights to new code supplied after 6.2.5: https://github.com/LimeShep/Town-Of-Us/blob/master/LICENSE . No code or artwork from that binary was incorporated into MTOU. Inspection output remains outside the source/build tree and is not embedded in the DLL.

This update is an independent MTOU implementation using Among Us's initialized native text components. It replaces unsafe construction of fresh TextMeshPro components and direct font assignment in the draft and recap, and delegates post-draft start setup to the native GameStartManager.BeginGame path. Existing TOU Mira credits and license notices are retained.

## Draft flow audit — 2026-12-12

Further independent changes distinguish successful role-ID resolution from a missing lookup, including valid ID zero, and use real time consistently for host selection deadlines, readiness and disconnect detection. Native role availability rules are unchanged. The reference plugin's code and artwork remain outside this source and were not incorporated. Confirmation, timer and serialized startup tests use API doubles; real multiplayer rendering and connectivity were not tested in this revision.

## Original Mira Draft presentation restored — 2026-12-13

DraftMiraScreen restores the renderer from the existing local TOU-Mira/TownOfUs/Modules/DraftMode/UI/DraftSelectionMinigame.cs reference, and DraftStatusOverlay restores its corresponding waiting/selected-role overlay. Existing Mira credits and licenses apply; this is Mira source, not code from the Syzyfowy binary. The original prefab hierarchy, card layout, typography geometry, animations, hover and registered HUD buttons replace the custom grid and cloned controls. Adapters keep MTOU's authoritative role/modifier coordinator and initialized-native-font safety. Only the original selection backdrop's soft wash changes from green to red with the active host deadline. Synthetic tests compare original card/animation methods after normalizing the native-font and unscaled-clock adapters.

## Mira render-space and configured-stock correction — 2026-12-13

Restored views now explicitly share a rendering camera/layer, with safe clip depth and preserved x/y geometry. Lobby hiding targets explicit native panel references instead of enumerating all renderers under GameStartManager. Timer/tooltip label positions and renderer ownership account for initialized-native-text cloning. Host modifier stock depletion refreshes other live offers immediately, and role fallback no longer exceeds configured counts; role seats remain until their configured amount is reached. This does not impose global uniqueness: two configured copies may still be assigned twice. API-double tests cover camera-mask mismatch and configured one/two modifier copies; no live game was launched.
