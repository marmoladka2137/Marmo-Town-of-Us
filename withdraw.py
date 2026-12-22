import os,json,urllib.request,subprocess
repo=os.environ['GITHUB_REPOSITORY']
assert repo=='marmoladka2137/Marmo-Town-of-Us'
token=os.environ['GH_TOKEN']
def api(path,data=None,method=None):
    req=urllib.request.Request('https://api.github.com/repos/'+repo+path,data=None if data is None else json.dumps(data).encode(),method=method,headers={'Authorization':'Bearer '+token,'Accept':'application/vnd.github+json','User-Agent':'MTOU-beta-withdrawal'})
    with urllib.request.urlopen(req,timeout=60) as response:
        return json.load(response)
def git(*args):
    return subprocess.check_output(['git',*args],text=True).strip()
assert api('/branches/main')['commit']['sha']=='57392b517425f3abcd0c9d442a9348afeff1c2c3', 'Main changed; stop without overwriting newer work'
assert api('/releases/latest')['tag_name']=='v1.1.3'
release=api('/releases/tags/v1.1.4-beta-1')
assert release['tag_name']=='v1.1.4-beta-1' and release['prerelease'] and not release['draft']
assert {a['name'] for a in release['assets']}=={'MTOU-Steam-1.1.4-BETA-1.zip','MTOU-Source-1.1.4-BETA-1.zip','SHA256SUMS.txt'}
git('config','user.name','Marmo release')
git('config','user.email','249504836+marmoladka2137@users.noreply.github.com')
git('revert','--no-commit','57392b517425f3abcd0c9d442a9348afeff1c2c3','1e88745591c6d1c98976033380bb854a80c6944b')
assert git('write-tree')==git('rev-parse','c37da37839b5928dadf5a1174093933ae5eb8f22^{tree}'), 'Revert does not match former stable source tree'
git('commit','-m','Withdraw 1.1.4 BETA-1 and restore stable 1.1.3 source view')
assert api('/branches/main')['commit']['sha']=='57392b517425f3abcd0c9d442a9348afeff1c2c3'
draft=api('/releases/'+str(release['id']),{'draft':True,'prerelease':True,'make_latest':'false'},'PATCH')
assert draft['draft'] and draft['prerelease']
assert {a['name'] for a in draft['assets']}=={a['name'] for a in release['assets']}
subprocess.run(['git','push','origin','HEAD:main'],check=True)
assert api('/releases/latest')['tag_name']=='v1.1.3'
assert api('/branches/main')['commit']['sha']==git('rev-parse','HEAD')
assert api('/releases/'+str(release['id']))['draft']
print('WITHDRAWN: beta release saved as draft; stable 1.1.3 remains latest; prior source tree restored without rewriting history.',flush=True)
