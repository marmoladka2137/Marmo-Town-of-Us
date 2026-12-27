# Asset credits

## Pelican icon update — 2026-12-04

`Resources/Pelican/Swallow.png` was redrawn as an isolated beak and throat pouch with a black outline for the role and Swallow button. The upstream Poison button was a style reference only; its artwork was not copied into the new icon. This replaces the earlier MTOU Pelican graphic, retains the project artwork terms recorded in `MTOU_ARTWORK_MANIFEST.csv`, and does not change upstream asset attribution.

## Original MTOU artwork

**Original MTOU artwork â€” created by Marmo. CC BY 4.0.** Preserve attribution, the license reference and modification notices. MTOU_ARTWORK_MANIFEST.csv identifies the original role, modifier, ability, pet, trap and branding PNGs; the two new derivative assets are listed separately in the same manifest. The launcher banner is also supplied by Marmo under these terms. These statements do not attribute upstream or Among Us assets to Marmo.

## Manipulator icons
Manipulator effect audio: user-supplied `1121.mp3`, converted to PCM WAV as `Resources/Manipulator/Manipulated.wav`. Its recording rights are separate from the artwork license; redistribution permission has not been independently verified.

`Resources/Manipulator/Role.png` and `Tablet.png` are new MTOU artwork prepared for the Manipulator addition on 2026-11-21. They do not reuse upstream Puppeteer icons. Existing MTOU artwork terms apply; the generation prompts and original output filenames are retained with the local implementation report.

## Launcher icon


The app uses the existing MTOU Discord application artwork `mtou_logo`, selected by Marmo for the launcher. PNG SHA-256: `ECF5A2A9811591013DE650A55235C255752C3B2B76216B01A275F12131293AC1`. Source: https://cdn.discordapp.com/app-assets/1571528434805510255/1571542621472423986.png . Preferred source: tools/Launcher/DiscordLogo.png; tools/Launcher/Build-Icon.ps1 converts it to a multi-resolution Windows ICO. This is separate from the red Marmo wordmark. Existing original MTOU artwork attribution/CC BY 4.0 terms and Innersloth IP notices remain applicable.


## Upstream assets

Native TOU Mira animations, audio, sprites, bundles and presentation resources retain their original authors and independent rights. AU-Avengers, AtonyGit and the artists credited in docs/UPSTREAM_README.md remain credited. Animation/audio permissions are not fully verified; see LICENSE_AUDIT.md and the retained official Unity asset README in docs/audit/.

Liberation Sans Regular 2.00.1 retains OFL-1.1: digitized data Â© 2010 Google Corporation; Â© 2012 Red Hat, Inc.; designer Steve Matteson. See LICENSES/LiberationSans-2.00.1-OFL-1.1.txt.

Game bodies, clothing, Unity shaders, optional remote cosmetics and service artwork retain their rightsholders' rights. They are not automatically covered by Marmo's artwork license.

## User-supplied head cutouts — 2026-11-22

`Resources/HeadHats/Head01.png` through `Head05.png` are five distinct PNGs supplied by the user for a hats collection. Original pixels and transparency are preserved; two repeated attachments were deduplicated. Original photographers/authors and redistribution terms have not been established. These photographs are not classified as original Marmo artwork and are not covered by the CC BY 4.0 declaration for that artwork. `manifest.json` records source attachment filenames and SHA-256 checksums. No remote publication was performed for this addition.

### Additional user-supplied head cutouts

`Resources/HeadHats/Head06.png`–`Head09.png` are four more original PNG attachments supplied on 2026-11-22. Display names for all nine cosmetics were provided by the user and are cosmetic labels, not an independent identification or biographical claim. Author/photographer and redistribution terms remain unverified; no change to the original MTOU artwork license is implied. Checksums and attachment filenames are in `Resources/HeadHats/manifest.json`.

### Four additional MTOU masks

`Resources/HeadHats/Head10.png`–`Head13.png` contain four additional PNG cutouts supplied by the user. Their display names are user-provided cosmetic labels. Source attachment names and SHA-256 checksums are recorded in `Resources/HeadHats/manifest.json`. Authorship and redistribution terms have not been independently established.

The embedded runtime PNGs for all 13 head cosmetics are resized to a 512-pixel longest edge, with transparency and the original framing retained. Head09's existing edge-connected black background removal is baked into the PNG alpha channel. The manifest identifies source attachments rather than the derived runtime files.

## Role/UI artwork update, 2026-11-22

`Resources/Gravedigger/Role.png` and `Bury.png` are new MTOU role and shovel sprites with black outlines, independent of the previous Janitor assets. `Resources/Icons/SweetsFlower.png` and `SweetsPollinate.png` are revised MTOU ability artwork with transparent padding. Existing MTOU artwork terms apply; local original output files are retained with the implementation work.

## Gravedigger ability artwork, build 48

`Resources/Gravedigger/Role.png` and `Bury.png` now use a new standalone shovel sprite with a black outline. `Resources/Gravedigger/Inherit.png` is a separate role-transfer badge icon prepared specifically for MTOU, independent of the ToU Remember button. Existing MTOU artwork terms apply. Original outputs and prompts are retained with the local implementation report.

## Hunger, 2026-11-23

`Resources/Icons/Hunger.png` is new artwork prepared specifically for the MTOU Hunger modifier (black outlined mouth/bone/speed motif). It does not reuse another role's icon. Existing MTOU artwork terms apply. Original output and the generation prompt are retained in the local Hunger implementation report.

## Papetir artwork, 2026-11-25
`Resources/Icons/Papetir.png` is a new paper-corpse icon prepared for MTOU. Existing MTOU artwork terms apply. Native corpse geometry/materials remain attributed to their original rightsholders. The native corpse shape and colours are retained. A transparent pixel overlay follows the native corpse alpha, leaving small unpainted edges. No stencil mask, folds or full-body tint are used. The original icon output and prompt are preserved in the local implementation report.

## Local update: Pelican and Mini Marmolada (2026-11-29)

- `Resources/Pelican/Swallow.png`: new MTOU Pelican/Swallow icon with a black outline.
- `Resources/MiniMarmolada/Frames.png`: new four-frame MTOU pet sheet (two idle and two walk frames), based on the Marmolada character reference supplied by Marmo. Runtime slicing preserves transparency and uses the existing Among Us pet-following system. It does not include a copied game pet texture or prefab.
- Character reference and original MTOU artwork: Marmo; CC BY 4.0 terms continue to apply. The new assets are derivative/generated artwork for MTOU, rather than a claim that Marmo hand-drew these particular output files. Existing game and upstream IP notices remain applicable.
- Native pet behavior and native wardrobe pagination are used at runtime; no game assets are redistributed by this source update. Cosmetics API references were checked against CorsacCosmetics 4.0.0 commit `9ddf4833e47104f58889fd6b275c32c838b1b7d5` (XtraCube and contributors). This update does not change or relicense CorsacCosmetics.

### Local pet/Pelican revision, 2026-11-29

`Resources/Pelican/Swallow.png` now depicts only a pelican beak with a black outline and transparent background. It is a newly generated replacement requested by Marmo; the previous whole-bird icon remains in the previous local source snapshot. Existing MTOU artwork terms and notices remain unchanged. Mini Marmolada uses the same four-frame artwork as before, with separate larger inventory preview and world sizing; it is not a newly redrawn character.

### Pelican icon: flat cartoon revision, 2026-11-29

`Resources/Pelican/Swallow.png` now shows a simplified pelican head and neck with an orange beak and black contours. There is no Among Us character in the icon. This new MTOU derivative/generated artwork replaces the beak-only version at Marmo's request; the previous local snapshot is retained. Existing artwork terms, attribution and third-party notices are unchanged.

### Pelican icon: Town of Us style revision, 2026-11-30

The current `Resources/Pelican/Swallow.png` is a new compact pelican head/short-neck emblem with bold dark contours, hard-edged shading and small white accents. No Among Us character is depicted. The original project's Arsonist and ObserveButton sprites were consulted as style references; they retain their original credits and rights and are not claimed as new Marmo artwork. Existing terms for the generated MTOU derivative and all third-party notices remain unchanged. No gameplay code was changed.

## Doctor reveal sound, 2026-12-05

`Resources/Audio/DoctorRevealChime.wav` now contains the user-supplied `521639__fupicat__winbrass.wav` unchanged: **WinBrass.wav by Fupicat**, [Freesound #521639](https://freesound.org/people/Fupicat/sounds/521639/), CC0 1.0. This audio is not original Marmo artwork and is not relicensed under the MTOU artwork terms. The existing reveal trigger and playback volume remain unchanged.
## Soul Collector from the user-supplied TownOfUsMira DLL

Soul Collector and Death code, sprites, soul prefabs and animated scythe/lantern come from the supplied TownOfUsMira 1.8.0.0 DLL. Original Town of Us Mira authors retain authorship and credit. The Windows build shares one Mira 1.8.0 asset bundle across all roles. The Deputy outfit sprite is preserved from the previous Mira asset bundle in `Resources/Deputy/Outfit.png`. The local port adapts APIs, reserves MTOU RPC IDs and uses the existing MTOU system chat with the original portrait for the Death announcement. See `SoulImport/PROVENANCE.json` for the input checksum. Existing upstream license notices remain in place.

## Analyst and Heavy Hand

New original transparent icons depict a chart with magnifier and a punching fist. Both are included under the existing MTOU artwork attribution and license.

## OG Marmolada pet

The two transparent sprites under Resources/OgMarmolada are newly generated from the reference supplied by Marmo. The head follows the native animated hat attachment, and the standing sprite supplies the inventory preview. OG reuses the established original Mini Marmolada seated shoe artwork with a navy tint and smaller proportions. The standard Police skin and its original animations are loaded from the installed game at runtime. Existing MTOU artwork attribution applies to the new contribution. Rights in the supplied reference remain with its original owner.

## Town of Us: Mira 1.8.0 role presentation

The local beta reuses the existing imported 1.8.0 bundle (recorded in `SoulImport/PROVENANCE.json`) for the updated Warlock icon, kill-button artwork, Herbalist next-choice icons, and seven role introduction audio clips. The original sprites and audio are loaded from the source bundle; they retain their original authorship, rights and attribution to the Town of Us: Mira contributors. Existing source and asset permission notes apply. No new ownership or license for those third-party assets is asserted.
