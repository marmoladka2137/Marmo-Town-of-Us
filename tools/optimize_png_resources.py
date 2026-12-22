"""Lossless PNG resource compression. No resizing, quantization or color changes.

Original non-IDAT chunks are preserved verbatim. Alternative scanline filters
are accepted only for 8-bit RGB/RGBA and only after exact decoded-sample checks.
Pillow is a build-time optional dependency; zlib recompression works without it.
"""
import argparse
import hashlib
import io
import json
from pathlib import Path
import struct
import zlib

try:
    from PIL import Image
except ImportError:
    Image = None

def digest(data):
    return hashlib.sha256(data).hexdigest()

def chunks(data):
    if data[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError("Invalid PNG signature")
    result = []
    pos = 8
    while pos < len(data):
        size = struct.unpack_from(">I", data, pos)[0]
        end = pos + size + 12
        if end > len(data):
            raise ValueError("Truncated PNG chunk")
        kind, payload = data[pos+4:pos+8], data[pos+8:end-4]
        if zlib.crc32(kind + payload) != struct.unpack_from(">I", data, end-4)[0]:
            raise ValueError("Invalid PNG CRC")
        result.append((kind, payload, data[pos:end]))
        pos = end
        if kind == b"IEND":
            break
    return result, data[pos:]

def replace_idat(original, packed):
    entries, tail = chunks(original)
    output = bytearray(original[:8])
    inserted = False
    for kind, payload, raw in entries:
        if kind == b"IDAT":
            if not inserted:
                output.extend(struct.pack(">I", len(packed)) + b"IDAT" + packed +
                              struct.pack(">I", zlib.crc32(b"IDAT" + packed)))
                inserted = True
        else:
            output.extend(raw)
    output.extend(tail)
    return bytes(output)

def optimize(data):
    entries, tail = chunks(data)
    if any(kind == b"acTL" for kind, _, _ in entries):
        return data, "unchanged-animation"
    original_idat = b"".join(payload for kind, payload, _ in entries if kind == b"IDAT")
    samples = zlib.decompress(original_idat)
    candidate = replace_idat(data, zlib.compress(samples, 9))
    best, method = (candidate, "deflate") if len(candidate) < len(data) else (data, "unchanged")
    ihdr = next(payload for kind, payload, _ in entries if kind == b"IHDR")
    if Image is not None and ihdr[8] == 8 and ihdr[9] in (2, 6):
        with Image.open(io.BytesIO(data)) as original:
            original.load()
            output = io.BytesIO()
            original.save(output, format="PNG", optimize=True, compress_level=9)
            encoded = output.getvalue()
            encoded_entries, _ = chunks(encoded)
            header = next(payload for kind, payload, _ in encoded_entries if kind == b"IHDR")
            if header == ihdr:
                packed = b"".join(payload for kind, payload, _ in encoded_entries if kind == b"IDAT")
                filtered = replace_idat(data, packed)
                if len(filtered) < len(best):
                    with Image.open(io.BytesIO(filtered)) as verify:
                        verify.load()
                        if (original.mode, original.size, original.tobytes()) != (verify.mode, verify.size, verify.tobytes()):
                            raise ValueError("Decoded samples changed")
                    best, method = filtered, "scanline-filters"
            with Image.open(io.BytesIO(best)) as verify:
                verify.load()
                assert (original.mode, original.size, original.tobytes()) == (verify.mode, verify.size, verify.tobytes())
    else:
        new_entries, _ = chunks(best)
        assert samples == zlib.decompress(b"".join(p for k, p, _ in new_entries if k == b"IDAT"))
    new_entries, new_tail = chunks(best)
    assert [raw for k, _, raw in entries if k != b"IDAT"] == [raw for k, _, raw in new_entries if k != b"IDAT"]
    assert tail == new_tail
    return best, method

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1])
    parser.add_argument("--apply", action="store_true")
    parser.add_argument("--report", type=Path, required=True)
    args = parser.parse_args()
    records = []
    for directory in ("Resources", "IntegratedTownOfUs/Resources"):
        for path in sorted((args.root / directory).rglob("*.png")):
            before = path.read_bytes()
            after, method = optimize(before)
            if args.apply and after != before:
                path.write_bytes(after)
            records.append(dict(path=path.relative_to(args.root).as_posix(), before=len(before), after=len(after),
                                before_sha256=digest(before), after_sha256=digest(after), method=method))
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(dict(applied=args.apply, files=records), indent=2), encoding="utf-8")
    print(f"Verified {len(records)} PNGs; optimized {sum(r['after'] < r['before'] for r in records)}; "
          f"saved {sum(r['before'] - r['after'] for r in records):,} bytes.")

if __name__ == "__main__":
    main()
