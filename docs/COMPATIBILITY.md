# Compatibility evidence

Reviewed on 2026-12-05. The README table describes the exact **target build**, not a guarantee that every role, map, storefront or multiplayer combination has been tested.

## Public mod releases

| Release | Mod assembly | Source recorded by release installer | Among Us GameAssembly.dll SHA-256 |
|---|---|---|---|
| [1.1.1](https://github.com/marmoladka2137/Marmo-Town-of-Us/releases/tag/v1.1.1) | 1.1.1.0 | [3e40dffe](https://github.com/marmoladka2137/Marmo-Town-of-Us/tree/3e40dffe014871feb5ebd6bcbd56f33c62ffc825) | `615A95C9E09B6FFD45570883CB8459311C2B457533A38B37ED1704D6205AEDF9` |
| [1.1.0 Beta](https://github.com/marmoladka2137/Marmo-Town-of-Us/releases/tag/v1.1.0-beta) | 1.1.0.19 | [2fd1b45f](https://github.com/marmoladka2137/Marmo-Town-of-Us/tree/2fd1b45fec0afd063cd307c13f27e3ca021db620) | `615A95C9E09B6FFD45570883CB8459311C2B457533A38B37ED1704D6205AEDF9` |

Both published launcher ZIPs contain `installer-manifest.json`. The manifests pin the game hash above and the official `1.7.9-beta1` ToU Mira dependency archive; the separate ToU Mira plugin is excluded. The source commit in an installer can precede the release tag when subsequent commits only change packaging.

The corresponding [1.1.1 project](https://github.com/marmoladka2137/Marmo-Town-of-Us/blob/v1.1.1/TOU-Marmo.csproj) and [Beta project](https://github.com/marmoladka2137/Marmo-Town-of-Us/blob/v1.1.0-beta/TOU-Marmo.csproj) confirm the assembly revisions. Their [1.1.1 installer source](https://github.com/marmoladka2137/Marmo-Town-of-Us/blob/v1.1.1/tools/SteamInstaller/InstallerCore.cs) and [Beta installer source](https://github.com/marmoladka2137/Marmo-Town-of-Us/blob/v1.1.0-beta/tools/SteamInstaller/InstallerCore.cs) identify Among Us **2026.9.29**, with storefront version **19.0.0**. Steam installation validation checks the exact GameAssembly hash. Version strings alone do not prove an Epic binary or gameplay works.

Both release trees record the integrated plugin version as `1.7.9-integrated` and the upstream base as commit [b56f24a0](https://github.com/AU-Avengers/TOU-Mira/commit/b56f24a0e5fed86ce7decddf227e292672ebd857), which is the official [ToU Mira 1.7.9 Beta 1 release](https://github.com/AU-Avengers/TOU-Mira/releases/tag/1.7.9-beta1). See the versioned [1.1.1 provenance](https://github.com/marmoladka2137/Marmo-Town-of-Us/blob/v1.1.1/SOURCE_PROVENANCE.md) and [Beta provenance](https://github.com/marmoladka2137/Marmo-Town-of-Us/blob/v1.1.0-beta/SOURCE_PROVENANCE.md). The old publication-version headline in those provenance files is historical; the release manifests and project files identify the mod versions. The provenance also records local upstream modifications, so the integrated code is not represented as a pristine upstream release.

The [upstream README at that exact commit](https://github.com/AU-Avengers/TOU-Mira/blob/b56f24a0e5fed86ce7decddf227e292672ebd857/README.md) names Among Us 2026.9.29 and a broader `19.0.x` range. MTOU's own installer is pinned more narrowly; that upstream range is **not** copied as an MTOU compatibility claim. Windows x64 is the documented distribution target. Other game builds, operating systems, storefronts and mixed MTOU/ToU Mira clients are not certified by this table.

Full Epic gameplay and complete multiplayer regression remain unverified. Launcher releases have independent version numbers and do not add game compatibility. Unpublished local builds are not public compatibility rows.

## Updating for the next mod release

1. Inspect the candidate source, actual DLL revision, game-version check, pinned game hash, installer manifest and exact upstream commit. Run the available installation/gameplay tests; record their real limits.
2. Add a release record to `docs/compatibility.json`. Preserve previous releases. Do not infer a compatible game range from a newer version number or claim tests that were not run.
3. Update the source provenance and installer target when the base changes, then regenerate the README:

   ```sh
   python tools/compatibility.py --write
   python tools/compatibility.py --check --release-tag v1.1.3
   ```

   Use the tag of the release being prepared.

4. Commit the metadata, README and evidence together before the authorized publication. Run `python tools/compatibility.py --check --verify-published` after publication.

The **Compatibility documentation** workflow checks README generation, the current assembly/integrated Mira/game-version source, and coverage of public mod releases. It runs on pull requests, pushes, manual dispatch and published/edited releases. Missing or stale information fails the check. It does not invent new compatibility, modify files automatically or prevent someone from manually publishing through GitHub's release UI; maintainers must keep this check green before publishing.

## 1.1.2 evidence

The 1.1.2 Release DLL was built as assembly/file version **1.1.2.0**, with plugin/display version **1.1.2**. The unchanged integrated Mira base remains `1.7.9-integrated`, upstream commit `b56f24a0e5fed86ce7decddf227e292672ebd857` (1.7.9 Beta 1). The retained installation validation targets Among Us `2026.9.29` (19.0.0). The local reference GameAssembly SHA-256 was checked again and matches `615A95C9E09B6FFD45570883CB8459311C2B457533A38B37ED1704D6205AEDF9`.

The bundled MiraAPI, Reactor and CorsacCosmetics DLLs were byte-compared with the build references. The compatibility record's source commit identifies the code/compilation inputs; the final tag may add publication metadata only. The separate source ZIP is generated from that final tag tree. No newer game compatibility is inferred. Live multiplayer and Epic end-to-end testing were not performed for this release.

## Experimental Android support for 1.2.0

[boratsc's PR #1](https://github.com/marmoladka2137/Marmo-Town-of-Us/pull/1)
(commits d3a7d62 and 40d0f7d) reports startup to the privacy screen on an Android 15
emulator with ARM64 translation, Among Us 2026.9.29 (7492), SUSModder Fusion /
FusionCore, BepInEx IL2CPP, Reactor 2.5.1, MiraAPI 0.6.0 and CorsacCosmetics 4.0.0.
The hash in the 1.2.0 release record identifies the Windows reference only.
The public Windows ZIP predates this work. See [build and test instructions](../BUILDING.md#shared-windows-and-android-build).
