#!/usr/bin/env python3
"""Render/check evidence-backed compatibility; never infer support from version order."""
import argparse
import json
import os
from pathlib import Path
import re
import urllib.request

ROOT = Path(__file__).resolve().parents[1]
START = '<!-- compatibility:start -->'
END = '<!-- compatibility:end -->'
REPO = 'marmoladka2137/Marmo-Town-of-Us'
MOD_TAG = re.compile(r'^v\d+\.\d+\.\d+(?:-[A-Za-z0-9.-]+)?$')


def records():
    data = json.loads((ROOT / 'docs/compatibility.json').read_text(encoding='utf-8'))
    assert data['schema'] == 1, 'Unsupported compatibility schema'
    rows = data['releases']
    assert rows, 'No compatibility records'
    assert len({r['tag'] for r in rows}) == len(rows), 'Duplicate mod release'
    for row in rows:
        assert MOD_TAG.fullmatch(row['tag']), 'Use a mod release tag, not a launcher tag'
        for sha in [row['source_commit'], row['upstream']['commit']]:
            assert re.fullmatch(r'[a-f0-9]{40}', sha), 'Provide the exact source commit'
        assert re.fullmatch(r'[A-Fa-f0-9]{64}', row['game_assembly_sha256']), 'Missing pinned game hash'
        assert re.fullmatch(r'\d{4}\.\d{1,2}\.\d{1,2}', row['among_us']), 'Provide the exact game build'
        for text in [row['version'], row['store_version'], row['platforms'], row['verification'], row['upstream']['version']]:
            assert text and not any(c in text for c in ['|', '\n', '\r']), 'Invalid table field'
    return rows, data.get('experimental', [])


def render(rows, experimental):
    lines = [START, '## Compatibility', '',
             '| MTOU release | Among Us target | Integrated Town of Us: Mira base | Platform | Verification |',
             '|---|---|---|---|---|']
    for r in rows:
        lines.append(f"| [{r['version']}](https://github.com/{REPO}/releases/tag/{r['tag']}) | {r['among_us']} ({r['store_version']}) | [{r['upstream']['version']}](https://github.com/AU-Avengers/TOU-Mira/releases/tag/{r['upstream']['tag']}) | {r['platforms']} | {r['verification']} |")
    # Experimental builds are not published tags and must not imply support in the Steam ZIP.
    for build in experimental:
        base = next(r for r in rows if r['tag'] == build['base_tag'])
        assert isinstance(build['pr'], int) and build['pr'] > 0
        lines.append(f"| [{build['version']}](https://github.com/{REPO}/pull/{build['pr']}) | {build['target']} | {base['upstream']['version']} | {build['platforms']} | {build['verification']} |")
    lines += ['', 'Only the exact game builds above are documented targets. Other Among Us builds and platforms are unverified; a newer version is not automatically compatible.', '',
              'ToU Mira is **integrated into MTOU**, not an additional plugin or a guarantee that separate ToU Mira clients can join. Do not install `TownOfUsMira.dll` alongside MTOU. Every player needs the same MTOU build.', '',
              '[Evidence and release maintenance](docs/COMPATIBILITY.md).', END]
    return '\n'.join(lines)


def check_source(rows, experimental):
    project = (ROOT / 'TOU-Marmo.csproj').read_text(encoding='utf-8-sig')
    revision = re.search(r'<AssemblyVersion>([^<]+)</AssemblyVersion>', project).group(1)
    matches = [r for r in rows if r['assembly_revision'] == revision]
    candidates = [b for b in experimental if b.get('assembly_revision') == revision]
    assert len(matches) + len(candidates) == 1, f'Add compatibility evidence for current mod assembly {revision}'
    if candidates:
        matches = [r for r in rows if r['tag'] == candidates[0]['base_tag']]
        assert len(matches) == 1, 'Experimental build needs a documented base release'
    row = matches[0]
    plugin = (ROOT / 'IntegratedTownOfUs/TownOfUsPlugin.cs').read_text(encoding='utf-8-sig')
    assert f'const string Version = "{row["upstream"]["integrated_version"]}"' in plugin, 'Integrated Mira version changed; review compatibility'
    provenance = (ROOT / 'SOURCE_PROVENANCE.md').read_text(encoding='utf-8-sig')
    assert row['upstream']['commit'] in provenance, 'Upstream commit is missing from provenance'
    if row.get('distribution') == 'manual':
        return
    installer = (ROOT / 'tools/SteamInstaller/InstallerCore.cs').read_text(encoding='utf-8-sig')
    assert f'gameVersion == "{row["among_us"]}"' in installer, 'Installer game-version target and compatibility differ'


def check_published(rows):
    documented = {r['tag'] for r in rows}
    for page in range(1, 101):
        headers = {'Accept': 'application/vnd.github+json', 'User-Agent': 'MTOU-compatibility-check'}
        if os.getenv('GITHUB_TOKEN'):
            headers['Authorization'] = 'Bearer ' + os.environ['GITHUB_TOKEN']
        req = urllib.request.Request(f'https://api.github.com/repos/{REPO}/releases?per_page=100&page={page}', headers=headers)
        with urllib.request.urlopen(req, timeout=30) as response:
            releases = json.load(response)
        for release in releases:
            tag = release['tag_name']
            if not release['draft'] and MOD_TAG.fullmatch(tag):
                assert tag in documented, f'Published mod release {tag} has no compatibility record'
        if len(releases) < 100:
            return
    raise RuntimeError('Release pagination exceeded the safety limit')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--write', action='store_true', help='Regenerate the README table from reviewed metadata')
    parser.add_argument('--check', action='store_true', help='Check README and current source; default behavior')
    parser.add_argument('--verify-published', action='store_true')
    parser.add_argument('--release-tag', help='Require a record for this mod release before publishing')
    args = parser.parse_args()
    rows, experimental = records()
    if args.release_tag and MOD_TAG.fullmatch(args.release_tag):
        assert args.release_tag in {r['tag'] for r in rows}, 'New mod release needs compatibility evidence first'
    check_source(rows, experimental)
    path = ROOT / 'README.md'
    readme = path.read_text(encoding='utf-8')
    assert readme.count(START) == readme.count(END) == 1, 'README compatibility markers missing/duplicated'
    before, rest = readme.split(START, 1)
    _, after = rest.split(END, 1)
    expected = before + render(rows, experimental) + after
    if args.write:
        path.write_text(expected, encoding='utf-8')
    else:
        assert readme == expected, 'README table is stale: run python tools/compatibility.py --write'
    if args.verify_published:
        check_published(rows)
    print(f'PASS: {len(rows)} documented mod releases; README and current source agree')


if __name__ == '__main__':
    main()
