# Resource packaging

MTOU targets Windows x64. The default `MarmoResourcePlatform=Windows` build embeds
the Windows bundles and excludes the two upstream Android bundles. Android source
bundles remain unchanged. Set `-p:MarmoResourcePlatform=All` to embed both platforms.

PNG compression changes neither dimensions nor decoded color/alpha samples.
All non-IDAT chunks, including color profiles, are retained verbatim. The optional
build-time utility `tools/optimize_png_resources.py` verifies this before writing.
It requires Python; Pillow enables additional lossless scanline-filter optimization.
The game does not require Python or Pillow.

## Verified resource-only checkpoint

These measurements describe the resource-only optimization, before subsequent gameplay fixes.

- Previous DLL: 120,114,688 bytes.
- Optimized Windows DLL: 101,813,248 bytes.
- Saved: 18,301,440 bytes (15.24%).
- 21,538 compiled IL method bodies are byte-identical.
- 208 embedded resources are byte-identical, including all audio and Windows bundles.
- 30 changed PNGs retain exact decoded pixels and non-IDAT metadata.
- Only the two Android bundle manifest entries are omitted.
- No new runtime loaders, decompression hooks, DLL packers or dependency changes.

This verifies compiled code/resource parity. The optimized DLL was not launched in-game.
