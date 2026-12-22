import hashlib
import io
import json
import os
from pathlib import Path
import shutil
import subprocess
import urllib.parse
import urllib.request
import zipfile

repo = 'marmoladka2137/Marmo-Town-of-Us'
assert os.environ['GITHUB_REPOSITORY'] == repo
token = os.environ['GH_TOKEN']
tag = 'v1.1.4-beta-1'
slug = '1.1.4-BETA-1'
main = 'c37da37839b5928dadf5a1174093933ae5eb8f22'
expected_dll = 'b07eae498e4edb69fc67c244213e65aa2c0af4f5d202d922429fbd2bfe6028b0'
expected_delta = 'a499150ce18abd488a982a7dcc5be5c0079c8e463818d5d04dcc8b7e1cfd2093'
root = Path.cwd()
stage = Path(__file__).resolve().parent
payload = Path(os.environ['RUNNER_TEMP']) / 'mtou-beta114'
payload.mkdir()

def sha(b):
    return hashlib.sha256(b).hexdigest()

def api(path, data=None, method=None):
    req = urllib.request.Request('https://api.github.com/repos/'+repo+path,
        data=None if data is None else json.dumps(data).encode(), method=method,
        headers={'Authorization':'Bearer '+token,'Accept':'application/vnd.github+json','User-Agent':'MTOU-1.1.4-publication'})
    with urllib.request.urlopen(req,timeout=180) as response:
        return json.load(response)

def git(*args):
    return subprocess.check_output(['git',*args],text=True).strip()

def tracked_names():
    return set(subprocess.check_output(['git','ls-files','-z']).decode().split('\0')[:-1])

assert api('/branches/main')['commit']['sha'] == main
assert not any(r['tag_name']==tag for r in api('/releases?per_page=100'))
assert not api('/git/matching-refs/tags/'+tag)
pins = {
    'MTOU-Source-1.1.3.zip':'375559d35516110ed438a456431096c6a8338a286f48ae86b37a97ee7b2e120e',
    'MTOU-Steam-1.1.3.zip':'e2932d0148425b5657ea6e2f1a6710086cf922b657f9a4451cb815d71557b2cc',
}
for name,digest in pins.items():
    subprocess.run(['curl','-fsSL','--retry','3','-o',str(payload/name),'https://github.com/'+repo+'/releases/download/v1.1.3/'+name],check=True)
    assert sha((payload/name).read_bytes())==digest,name

chunks=sorted((stage/'transport').glob('*.part'))
assert len(chunks)==59
delta_bytes=b''.join(p.read_bytes() for p in chunks)
assert sha(delta_bytes)==expected_delta
source_dir=payload/'source'
source_dir.mkdir()
with zipfile.ZipFile(io.BytesIO(delta_bytes)) as delta:
    hashes=json.loads(delta.read('hashes'))
    with zipfile.ZipFile(payload/'MTOU-Source-1.1.3.zip') as old:
        for n,d in hashes.items():
            assert not n.startswith(('/','.git/')) and '..' not in Path(n).parts and '\\' not in n
            b=delta.read('src/'+n) if 'src/'+n in delta.NameToInfo else old.read(n)
            assert sha(b)==d,n
            dest=source_dir/n
            dest.parent.mkdir(parents=True,exist_ok=True)
            dest.write_bytes(b)
    parts=io.BytesIO(delta.read('dll'))
    dll=b''.join((source_dir/n).read_bytes() if n else parts.read(size) for n,size in json.loads(delta.read('layout')))
    assert sha(dll)==expected_dll
    with zipfile.ZipFile(payload/'MTOU-Steam-1.1.3.zip') as old, zipfile.ZipFile(payload/f'MTOU-Steam-{slug}.zip','w',zipfile.ZIP_DEFLATED) as out:
        for n,d in json.loads(delta.read('modhashes')).items():
            b=dll if n=='BepInEx/plugins/TOU-Marmo.dll' else delta.read(n) if n in delta.NameToInfo else old.read(n)
            assert sha(b)==d,n
            out.writestr(n,b)
    removed=json.loads(delta.read('removed'))
    assert removed==['Patches/GamblerSharedVictoryPatch.cs']

with zipfile.ZipFile(payload/f'MTOU-Steam-{slug}.zip') as z:
    assert z.testzip() is None
    names=set(z.namelist())
    assert 'BepInEx/config/at.duikbo.regioninstall.cfg' in names
    assert not {'Among Us.exe','GameAssembly.dll','UnityPlayer.dll'} & names
    assert not any(n.startswith(('Among Us_Data/','BepInEx/interop/','BepInEx/cache/')) or n.endswith(('.cs','.csproj','.pdb','.log')) for n in names)
    assert sha(z.read('BepInEx/plugins/TOU-Marmo.dll'))==expected_dll

assert '<Version>1.1.4-beta.1</Version>' in (source_dir/'TOU-Marmo.csproj').read_text()
assert 'DisplayVersion = "1.1.4 BETA-1"' in (source_dir/'TouMarmoPlugin.cs').read_text()
git('config','user.name','Marmo release')
git('config','user.email','249504836+marmoladka2137@users.noreply.github.com')
git('rm','--',*removed)
shutil.copytree(source_dir,root,dirs_exist_ok=True,ignore=shutil.ignore_patterns('.github'))
git('add','-A')
assert tracked_names()==set(hashes), sorted(tracked_names()^set(hashes))
subprocess.run(['python3','tools/check_role_catalog.py'],check=True)
subprocess.run(['python3','tools/compatibility.py','--check','--release-tag',tag],check=True)
git('commit','-m','Release Marmo Town of Us 1.1.4 BETA-1')
code_commit=git('rev-parse','HEAD')
compat_path=root/'docs/compatibility.json'
compat=json.loads(compat_path.read_text())
assert compat['releases'][0]['tag']==tag
compat['releases'][0]['source_commit']=code_commit
compat_path.write_text(json.dumps(compat,indent=2)+'\n')
report=root/'docs/RELEASE_1.1.4-beta-1.md'
report.write_text(report.read_text()+f'\nCode-input commit: `{code_commit}`. Automated validation: 950 algorithm assertions, 150 compiled/API contracts, 526 pet visibility, 108 native pet, 88 support role, 22 Soul Collector, 99 Enigma, 13 region, 15 Troll Lobby, 9 scaled goal, 765 cooldown, 22 Gravedigger and 17 modifier menu checks passed locally.\n')
manifest=root/'BUILD_INPUT_SHA256SUMS.txt'
manifest.write_text(''.join(f'{sha((root/n).read_bytes()).upper()}  {n}\n' for n in sorted(tracked_names()) if n!=manifest.name))
subprocess.run(['python3','tools/check_role_catalog.py'],check=True)
subprocess.run(['python3','tools/compatibility.py','--check','--verify-published','--release-tag',tag],check=True)
git('add','docs/compatibility.json','docs/RELEASE_1.1.4-beta-1.md','BUILD_INPUT_SHA256SUMS.txt')
git('commit','-m','Record 1.1.4 beta source and verification metadata')
final_commit=git('rev-parse','HEAD')
with zipfile.ZipFile(payload/f'MTOU-Source-{slug}.zip','w',zipfile.ZIP_DEFLATED,compresslevel=6) as archive:
    for n in sorted(tracked_names()):
        archive.write(root/n,n)
with zipfile.ZipFile(payload/f'MTOU-Source-{slug}.zip') as archive:
    assert archive.testzip() is None
assets=[f'MTOU-Steam-{slug}.zip',f'MTOU-Source-{slug}.zip']
(payload/'SHA256SUMS.txt').write_text(''.join(sha((payload/name).read_bytes()).upper()+'  '+name+'\n' for name in assets))
assets.append('SHA256SUMS.txt')
body=(root/'CHANGELOG.md').read_text().split('## 1.1.4 BETA-1\n',1)[1].split('## 1.1.3',1)[0].strip()
assert 'Draft' not in body and 'launcher' not in body.lower() and 'susmodder' not in body.lower()
assert api('/branches/main')['commit']['sha']==main
subprocess.run(['git','push','origin','HEAD:main'],check=True)
release=api('/releases',dict(tag_name=tag,target_commitish=final_commit,name='Marmo Town of Us 1.1.4 BETA-1',body=body,draft=True,prerelease=True,make_latest='false'))
for name in assets:
    data=(payload/name).read_bytes()
    url=release['upload_url'].split('{')[0]+'?name='+urllib.parse.quote(name)
    req=urllib.request.Request(url,data=data,method='POST',headers={'Authorization':'Bearer '+token,'Content-Type':'application/octet-stream','User-Agent':'MTOU-1.1.4-publication'})
    with urllib.request.urlopen(req,timeout=300) as response:
        asset=json.load(response)
    assert asset['size']==len(data)
    if asset.get('digest'):
        assert asset['digest']=='sha256:'+sha(data)
    print('Uploaded',name,asset['size'],flush=True)
published=api('/releases/'+str(release['id']),dict(draft=False,prerelease=True,make_latest='false'),'PATCH')
assert published['prerelease'] and not published['draft']
assert {a['name'] for a in published['assets']}==set(assets)
assert api('/releases/latest')['tag_name']=='v1.1.3'
subprocess.run(['python3','tools/compatibility.py','--check','--verify-published','--release-tag',tag],check=True)
print('PUBLISHED',published['html_url'],'source='+final_commit,flush=True)
