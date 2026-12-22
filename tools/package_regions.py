"""Include the working region configuration in standalone MTOU release archives.

A fresh Mini.RegionInstall installation otherwise defaults to Regions: [].
AleLudu removes vanilla regions, leaving such installations without a server.
"""
from pathlib import Path
import json
import zipfile

REGION_CONFIG = "BepInEx/config/at.duikbo.regioninstall.cfg"
TEMPLATE = Path(__file__).resolve().parents[1] / "ReleaseConfig" / REGION_CONFIG


def validated_config() -> bytes:
    data = TEMPLATE.read_bytes()
    text = data.decode("utf-8-sig")
    value = next(line.partition(" = ")[2] for line in text.splitlines()
                 if line.startswith("Regions = "))
    parsed = json.loads(value.replace(r'\"', '"'))
    regions = parsed["Regions"]
    expected = {"Modded EU (MEU)", "Modded NA (MNA)", "Modded Asia (MAS)"}
    assert {region["Name"] for region in regions} == expected
    assert all(region["Servers"] and
               all(server["Ip"] and server["Port"] > 0 for server in region["Servers"])
               for region in regions)
    return data


def write_region_config(archive: zipfile.ZipFile) -> None:
    if REGION_CONFIG in archive.namelist():
        raise ValueError(f"{REGION_CONFIG} already written. Skip the old config when copying a base archive.")
    archive.writestr(REGION_CONFIG, validated_config())


def verify_region_config(archive: zipfile.ZipFile) -> None:
    assert archive.namelist().count(REGION_CONFIG) == 1, "Missing or duplicate region configuration"
    assert archive.read(REGION_CONFIG) == validated_config(), "Release region configuration differs from validated template"


def stage_package(base: Path, dll: Path, output: Path) -> None:
    if base.resolve() == output.resolve():
        raise ValueError("Choose a separate output archive")
    output.parent.mkdir(exist_ok=True, parents=True)
    with zipfile.ZipFile(base) as old, zipfile.ZipFile(output, "w", zipfile.ZIP_DEFLATED) as new:
        for entry in old.infolist():
            if entry.filename == REGION_CONFIG:
                continue
            data = dll.read_bytes() if entry.filename == "BepInEx/plugins/TOU-Marmo.dll" else old.read(entry)
            new.writestr(entry.filename, data)
        write_region_config(new)
    with zipfile.ZipFile(output) as new:
        assert new.testzip() is None
        verify_region_config(new)
        assert new.read("BepInEx/plugins/TOU-Marmo.dll") == dll.read_bytes()


if __name__ == "__main__":
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", required=True, type=Path)
    parser.add_argument("--dll", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    stage_package(args.base, args.dll, args.output)
    print(f"Verified package with configured modded regions: {args.output}")
