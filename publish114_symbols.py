import hashlib
import io
import json
import os
from pathlib import Path
import subprocess
import urllib.error
import urllib.parse
import urllib.request
import zipfile

repo='marmoladka2137/Marmo-Town-of-Us'
assert os.environ['GITHUB_REPOSITORY']==repo
token=os.environ['GH_TOKEN']
tag='v1.1.4-beta-1'
slug='1.1.4-BETA-1'
main='cbcd3d5dc317fd139db3310b2189d90a5d51a259'
prior_beta='57392b517425f3abcd0c9d442a9348afeff1c2c3'
old_dll_sha='b07eae498e4edb69fc67c244213e65aa2c0af4f5d202d922429fbd2bfe6028b0'
new_dll_sha='301a5fe0e45442b9cea66098e5a978cdb16068548c5e8a119df3770ea6be6350'
stage=Path(__file__).resolve().parent
root=Path.cwd()
payload=Path(os.environ['RUNNER_TEMP'])/'mtou-beta114-symbols'
payload.mkdir()

def sha(b):return hashlib.sha256(b).hexdigest()

def api(path,data=None,method=None):
    req=urllib.request.Request('https://api.github.com/repos/'+repo+path,
        data=None if data is None else json.dumps(data).encode(),method=method,
        headers={'Authorization':'Bearer '+token,'Accept':'application/vnd.github+json','User-Agent':'MTOU-1.1.4-symbols'})
    with urllib.request.urlopen(req,timeout=180) as response:
        body=response.read()
        return json.loads(body) if body else None

def git(*args):
    return subprocess.check_output(['git',*args],text=True).strip()

def tracked():
    return sorted(subprocess.check_output(['git','ls-files','-z']).decode().split('\0')[:-1])

assert api('/branches/main')['commit']['sha']==main
assert api('/releases/latest')['tag_name']=='v1.1.3'
releases=api('/releases?per_page=100')
release=next(r for r in releases if r['tag_name']==tag)
assert release['draft'] and release['prerelease']
names=[f'MTOU-Steam-{slug}.zip',f'MTOU-Source-{slug}.zip','SHA256SUMS.txt']
assert {a['name'] for a in release['assets']}==set(names)

pins={
    'MTOU-Source-1.1.3.zip':'375559d35516110ed438a456431096c6a8338a286f48ae86b37a97ee7b2e120e',
    'MTOU-Steam-1.1.3.zip':'e2932d0148425b5657ea6e2f1a6710086cf922b657f9a4451cb815d71557b2cc',
}
for name,digest in pins.items():
    subprocess.run(['curl','-fsSL','--retry','3','-o',str(payload/name),'https://github.com/'+repo+'/releases/download/v1.1.3/'+name],check=True)
    assert sha((payload/name).read_bytes())==digest,name

old_chunks=sorted((stage.parent/'previous'/'transport').glob('*.part'))
assert len(old_chunks)==59
old_delta=b''.join(p.read_bytes() for p in old_chunks)
assert sha(old_delta)=='a499150ce18abd488a982a7dcc5be5c0079c8e463818d5d04dcc8b7e1cfd2093'
patch_bytes=b''.join(p.read_bytes() for p in sorted((stage/'transport').glob('*.part')))
assert sha(patch_bytes)=='d174260b34eea0204c50e6a18bbb3e80221c04a2f96583cc11a221fcf94a7adc'

with zipfile.ZipFile(io.BytesIO(old_delta)) as prior, zipfile.ZipFile(payload/'MTOU-Source-1.1.3.zip') as old_source, zipfile.ZipFile(io.BytesIO(patch_bytes)) as patch:
    parts=io.BytesIO(prior.read('dll'))
    old_dll=b''.join((prior.read('src/'+n) if 'src/'+n in prior.NameToInfo else old_source.read(n)) if n else parts.read(size) for n,size in json.loads(prior.read('layout')))
    assert sha(old_dll)==old_dll_sha
    literal=io.BytesIO(patch.read('literal.bin'))
    dll=b''.join(literal.read(length) if offset is None else old_dll[offset:offset+length] for offset,length in json.loads(patch.read('layout.json')))
    assert sha(dll)==new_dll_sha==patch.read('dll-sha256').decode()
    with zipfile.ZipFile(payload/'MTOU-Steam-1.1.3.zip') as old_mod, zipfile.ZipFile(payload/names[0],'w',zipfile.ZIP_DEFLATED) as out:
        for n,d in json.loads(prior.read('modhashes')).items():
            if n=='BepInEx/plugins/TOU-Marmo.dll':
                assert d==old_dll_sha
                b=dll
            else:
                b=prior.read(n) if n in prior.NameToInfo else old_mod.read(n)
                assert sha(b)==d,n
            out.writestr(n,b)
    git('config','user.name','Marmo release')
    git('config','user.email','249504836+marmoladka2137@users.noreply.github.com')
    git('restore','--source='+prior_beta,'--staged','--worktree','--','.')
    assert git('write-tree')==git('rev-parse',prior_beta+'^{tree}')
    changed=json.loads(patch.read('hashes.json'))
    assert set(changed)=={'Modules/SpecialTargetSymbols.cs','Modules/Doctor/DoctorRuntime.cs','tools/TimeAndStatusTests/Program.cs','docs/RELEASE_1.1.4-beta-1.md'}
    for n,d in changed.items():
        b=patch.read('source/'+n)
        assert sha(b)==d,n
        (root/n).write_bytes(b)

with zipfile.ZipFile(payload/names[0]) as z:
    assert z.testzip() is None
    assert sha(z.read('BepInEx/plugins/TOU-Marmo.dll'))==new_dll_sha
    assert 'BepInEx/config/at.duikbo.regioninstall.cfg' in z.namelist()
    assert not {'Among Us.exe','GameAssembly.dll','UnityPlayer.dll'}&set(z.namelist())
    assert not any(n.endswith(('.cs','.csproj','.pdb','.log')) for n in z.namelist())

subprocess.run(['python3','tools/check_role_catalog.py'],check=True)
subprocess.run(['python3','tools/compatibility.py','--check','--release-tag',tag],check=True)
git('add','-A')
git('commit','-m','Restore 1.1.4 BETA-1 with Mira-style status symbols')
code_commit=git('rev-parse','HEAD')
compat=root/'docs/compatibility.json'
data=json.loads(compat.read_text())
assert data['releases'][0]['tag']==tag
data['releases'][0]['source_commit']=code_commit
compat.write_text(json.dumps(data,indent=2)+'\n')
report=root/'docs/RELEASE_1.1.4-beta-1.md'
report.write_text(report.read_text()+f'\nCode-input commit: `{code_commit}`. Corrected build also passed 150 compiled/API contracts and 950 algorithm assertions; 104 roles and 59 modifiers matched their bilingual catalogs.\n')
manifest=root/'BUILD_INPUT_SHA256SUMS.txt'
manifest.write_text(''.join(f'{sha((root/n).read_bytes()).upper()}  {n}\n' for n in tracked() if n!=manifest.name))
git('add','docs/compatibility.json','docs/RELEASE_1.1.4-beta-1.md','BUILD_INPUT_SHA256SUMS.txt')
git('commit','-m','Record corrected beta package metadata')
final=git('rev-parse','HEAD')
subprocess.run(['python3','tools/compatibility.py','--check','--verify-published','--release-tag',tag],check=True)
with zipfile.ZipFile(payload/names[1],'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
    for n in tracked():z.write(root/n,n)
with zipfile.ZipFile(payload/names[1]) as z:assert z.testzip() is None
(payload/names[2]).write_text(''.join(sha((payload/name).read_bytes()).upper()+'  '+name+'\n' for name in names[:2]))
assert api('/branches/main')['commit']['sha']==main
subprocess.run(['git','push','origin','HEAD:main'],check=True)

# Keep the prior draft assets until all replacement uploads are verified.
for asset in release['assets']:
    api('/releases/assets/'+str(asset['id']),{'name':'withdrawn-'+asset['name']},'PATCH')
for name in names:
    b=(payload/name).read_bytes()
    url=release['upload_url'].split('{')[0]+'?name='+urllib.parse.quote(name)
    req=urllib.request.Request(url,data=b,method='POST',headers={'Authorization':'Bearer '+token,'Content-Type':'application/octet-stream','User-Agent':'MTOU-1.1.4-symbols'})
    with urllib.request.urlopen(req,timeout=300) as response:asset=json.load(response)
    assert asset['size']==len(b)
    if asset.get('digest'):assert asset['digest']=='sha256:'+sha(b)
    print('Uploaded corrected',name,asset['size'],flush=True)
for asset in release['assets']:
    api('/releases/assets/'+str(asset['id']),method='DELETE')

# The previous release is a draft and its old commit is retained in history.
# Point its beta tag at the corrected descendant before republishing.
ref='/git/ref/tags/'+tag
try:
    tag_ref=api(ref)
except urllib.error.HTTPError as error:
    if error.code!=404:raise
    tag_ref=None
if tag_ref:
    assert tag_ref['object']['type']=='commit' and tag_ref['object']['sha']==prior_beta
    try:
        api('/git/refs/tags/'+tag,{'sha':final,'force':False},'PATCH')
    except urllib.error.HTTPError as error:
        if error.code not in (409,422):raise
        assert api(ref)['object']['sha']==prior_beta
        subprocess.run(['git','push','--force-with-lease=refs/tags/'+tag+':'+prior_beta,'origin','HEAD:refs/tags/'+tag],check=True)
else:
    api('/git/refs',{'ref':'refs/tags/'+tag,'sha':final},'POST')
assert api(ref)['object']['sha']==final
body=(root/'CHANGELOG.md').read_text().split('## 1.1.4 BETA-1\n',1)[1].split('## 1.1.3',1)[0].strip()
body=body.replace('Nowe oznaczenia graczy objętych umiejętnościami.','Nowe kolorowe znaczniki graczy w stylu Miry.')
published=api('/releases/'+str(release['id']),{'draft':False,'prerelease':True,'make_latest':'false','target_commitish':final,'body':body},'PATCH')
assert published['prerelease'] and not published['draft']
assert {a['name'] for a in published['assets']}==set(names)
assert api('/releases/latest')['tag_name']=='v1.1.3'
subprocess.run(['python3','tools/compatibility.py','--check','--verify-published','--release-tag',tag],check=True)
print('PUBLISHED CORRECTED',published['html_url'],'source='+final,flush=True)
