#!/usr/bin/env python3
"""Check that English and Polish catalogs include the same source entries."""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ROW = re.compile(r"^\| \[([^\]]+)\]\(([^)]+)\) \|", re.MULTILINE)


def entries(filename):
    content = (ROOT / filename).read_text(encoding="utf-8")
    rows = ROW.findall(content)
    assert rows, f"{filename}: no entries"
    paths = [path for _, path in rows]
    assert len(set(paths)) == len(paths), f"{filename}: duplicate source paths"
    for path in paths:
        assert (ROOT / path).is_file(), f"{filename}: missing source {path}"
    return rows


for english, polish, folder, marker in [
    ("ROLES.md", "ROLES.pl.md", "Roles", r"RoleAlignment\s*=>"),
    ("MODIFIERS.md", "MODIFIERS.pl.md", "Modifiers", r"\bFactionType\s*=>|:\s*DoubleShotModifier\b"),
]:
    en, pl = entries(english), entries(polish)
    assert en == pl, f"{english} and {polish}: role names or paths differ"
    documented = {path for _, path in en}
    for path in (ROOT / folder).rglob("*.cs"):
        if re.search(marker, path.read_text(encoding="utf-8-sig")):
            relative = path.relative_to(ROOT).as_posix()
            assert relative in documented, f"Document {relative} in both languages"
    print(f"{english} / {polish}: {len(en)} matching entries")
