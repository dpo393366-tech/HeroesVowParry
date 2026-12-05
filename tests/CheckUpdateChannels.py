from pathlib import Path
import hashlib,json,sys
repo=Path(__file__).resolve().parents[1]
c=json.loads((repo/'update-channels.json').read_text(encoding='utf-8-sig'))
r=json.loads(Path(sys.argv[1]).read_text(encoding='utf-8-sig'));folder=Path(sys.argv[2]);expected=None
for name in [c['current']]+c['legacy']:
 matches=[a for a in r['assets']if a['name']==name]
 assert len(matches)==1, 'Missing or duplicate update channel: '+name
 b=(folder/name).read_bytes();digest='sha256:'+hashlib.sha256(b).hexdigest()
 assert matches[0]['digest']==digest, 'Public digest mismatch: '+name
 if expected is None:expected=b
 assert b==expected, 'Legacy channel has stale payload: '+name
print('PASS current and legacy update channels: '+', '.join([c['current']]+c['legacy']))
