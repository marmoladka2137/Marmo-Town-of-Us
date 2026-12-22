import os,json,urllib.request,subprocess,hashlib
from pathlib import Path
repo=os.environ['GITHUB_REPOSITORY']
assert repo=='marmoladka2137/Marmo-Town-of-Us'
token=os.environ['GH_TOKEN']
def api(path,data=None,method=None):
    req=urllib.request.Request('https://api.github.com/repos/'+repo+path,data=None if data is None else json.dumps(data).encode(),method=method,headers={'Authorization':'Bearer '+token,'Accept':'application/vnd.github+json','User-Agent':'MTOU-changelog-trim'})
    with urllib.request.urlopen(req,timeout=60) as response:return json.load(response)
def git(*args):return subprocess.check_output(['git',*args],text=True).strip()
assert api('/branches/main')['commit']['sha']=='59cc2d045c10a75f28a658496e962a26ae11bb5e'
release=api('/releases/tags/v1.1.4-beta-1')
assert release['prerelease'] and not release['draft']
body=release['body']
assert '- Soul Collector + Death' in body or '- Soul Collector\n' in body
assert '- Nowe kolorowe znaczniki graczy w stylu Miry.' in body
new_body='\n'.join(line for line in body.split('\n') if line.strip() not in ('- Soul Collector + Death','- Soul Collector','- Nowe kolorowe znaczniki graczy w stylu Miry.'))
assert new_body!=body
p=Path('CHANGELOG.md')
data=p.read_bytes()
for line in ('- Soul Collector + Death','- Nowe oznaczenia graczy objętych umiejętnościami.'):
    assert line.encode() in data
    data=data.replace((line+'\r\n').encode(),b'').replace((line+'\n').encode(),b'')
p.write_bytes(data)
p=Path('README.md')
data=p.read_bytes()
old='**Analyst**, **Mechanic**, **Loan Shark** and **Soul Collector / Death**.'
new='**Analyst**, **Mechanic** and **Loan Shark**.'
assert old.encode() in data
p.write_bytes(data.replace(old.encode(),new.encode(),1))
manifest=Path('BUILD_INPUT_SHA256SUMS.txt')
lines=manifest.read_text().splitlines()
for name in ('README.md','CHANGELOG.md'):
    digest=hashlib.sha256(Path(name).read_bytes()).hexdigest().upper()
    matches=[i for i,line in enumerate(lines) if line.endswith('  '+name)]
    assert len(matches)==1
    lines[matches[0]]=digest+'  '+name
manifest.write_text('\n'.join(lines)+'\n')
git('config','user.name','Marmo release')
git('config','user.email','249504836+marmoladka2137@users.noreply.github.com')
git('add','README.md','CHANGELOG.md','BUILD_INPUT_SHA256SUMS.txt')
git('commit','-m','Trim public beta changelog and README')
assert api('/branches/main')['commit']['sha']=='59cc2d045c10a75f28a658496e962a26ae11bb5e'
subprocess.run(['git','push','origin','HEAD:main'],check=True)
res=api('/releases/'+str(release['id']),{'body':new_body},'PATCH')
assert res['body']==new_body and res['prerelease'] and not res['draft']
assert {a['id'] for a in res['assets']}=={a['id'] for a in release['assets']}
assert api('/releases/latest')['tag_name']=='v1.1.3'
print('UPDATED PUBLIC CHANGELOG',res['html_url'],flush=True)
