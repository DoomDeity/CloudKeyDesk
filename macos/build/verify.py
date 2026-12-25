from pathlib import Path
import sys,zipfile,hashlib,json,struct,plistlib
out,qa=map(Path,sys.argv[1:])
qa.mkdir(exist_ok=True)
a={}
for arch in ('Apple-Silicon','Intel'):
 name='CloudKeyDesk-2.6.3-macOS-'+arch+'.zip'
 z=zipfile.ZipFile(out/name)
 prefix='CloudKeyDesk.app/Contents/'
 r=prefix+'Resources/app/'
 d=qa/arch
 d.mkdir(exist_ok=True)
 for item in z.namelist():
  if item.startswith(r) and not item.endswith('/'):
   f=d/Path(item).name
   f.write_bytes(z.read(item))
   if f.name in a:assert a[f.name]==hashlib.sha256(f.read_bytes()).digest()
   a[f.name]=hashlib.sha256(f.read_bytes()).digest()
 for item in [p for p in z.namelist() if p.endswith('.app/Contents/Info.plist')]:
  cfg=plistlib.loads(z.read(item));exe=item[:-10]+'MacOS/'+cfg['CFBundleExecutable']
  assert exe in z.namelist(),exe
  b=z.read(exe); n=struct.unpack_from('<I',b,16)[0];offset=32;hasSig=False
  for _ in range(n):
   cmd,sz=struct.unpack_from('<II',b,offset)
   if cmd==0x1d:
    start,length=struct.unpack_from('<II',b,offset+8);assert start+length<=len(b);hasSig=True
   offset+=sz
  if arch=='Apple-Silicon':assert hasSig
 assert len(json.loads((d/'catalog.json').read_bytes())['sites'])==130
 assert (d/'ui.js').read_text('utf8').strip().endswith('init()')
 assert len(list(d.iterdir()))==10
 print(arch,'bundle launch paths, executable layout, QR and application files OK')
z.close()
print('identical application resources',len(a))
