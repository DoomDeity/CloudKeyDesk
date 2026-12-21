"""Build both macOS apps from the official Electron v45.8.2 ZIPs, preserving Unix metadata."""
import hashlib,sys,stat,struct,zipfile,plistlib,json,posixpath,os,copy
from pathlib import Path
base=Path(__file__).resolve().parents[1]
app=base/'app'
manifest=json.loads((app/'package.json').read_text('utf-8'))
version=manifest['version']
hashes={'arm64':'4b70082b29acbb746d1a0d4f20290ca7f988f2c07a29a2082b2b3b88bac79b1e','x64':'5f24b6b10fdc4c40ca1ff4927cc4f7f29a3743f63230a4970d10c282f5b8ab2f'}
archLabel={'arm64':'Apple-Silicon','x64':'Intel'}
sources='catalog.json core.js local.js main.js index.html package.json style.css ui.js preload.js WeChat.jpg'.split()
dest=Path(sys.argv[2]);cache=Path(sys.argv[1])
prefix='CloudKeyDesk.app/Contents/'
def icon():
 data=(base/'build'/'key.ico').read_bytes()
 chunks=[]
 for i in range(struct.unpack_from('<H',data,4)[0]):
  width,_,_,_,_,_,size,offset=struct.unpack_from('<BBBBHHII',data,6+i*16)
  tag={16:b'icp4',32:b'icp5',64:b'icp6',128:b'ic07',0:b'ic08'}.get(width)
  if tag:
   assert data[offset:offset+4]==b'\x89PNG'
   chunks.append(tag+struct.pack('>I',size+8)+data[offset:offset+size])
 return b'icns'+struct.pack('>I',8+sum(map(len,chunks)))+b''.join(chunks)
def add(z,name,data,mode=0o100644):
 info=zipfile.ZipInfo(name,(2026,12,21,12,0,0));info.create_system=3;info.external_attr=mode<<16
 if stat.S_ISDIR(mode):info.external_attr|=0x10
 z.writestr(info,data,compress_type=zipfile.ZIP_DEFLATED,compresslevel=5)
def mapped(name):
 return name.replace('Electron.app/','CloudKeyDesk.app/',1).replace('/MacOS/Electron','/MacOS/CloudKeyDesk').replace('/Frameworks/Electron Helper','/Frameworks/CloudKeyDesk Helper')
def build(arch):
 assert 'async function action(' in (app/'ui.js').read_text('utf-8')
 assert (app/'ui.js').read_text('utf-8').strip().endswith('init()')
 file=cache/('electron-v45.8.2-darwin-'+arch+'.zip')
 if not file.exists():file=cache/('darwin-'+arch+'.mirror')
 assert hashlib.sha256(file.read_bytes()).hexdigest()==hashes[arch]
 target=dest/('CloudKeyDesk-'+version+'-macOS-'+archLabel[arch]+'.zip')
 with zipfile.ZipFile(file) as old,zipfile.ZipFile(target,'w') as out:
  for info in old.infolist():
   name=mapped(info.filename);mode=info.external_attr>>16
   if name.endswith('/default_app.asar') or name.endswith('/electron.icns'):continue
   if not name.startswith('CloudKeyDesk.app/'):
    if name in ['LICENSE','LICENSES.chromium.html']:add(out,prefix+'Resources/'+name,old.read(info))
    continue
   content=old.read(info)
   if name.endswith('.app/Contents/Info.plist'):
    p=plistlib.loads(content)
    if name==prefix+'Info.plist':
     p['CFBundleDisplayName']='本机 API 密钥助手';p['CFBundleName']='CloudKeyDesk';p['CFBundleExecutable']='CloudKeyDesk'
     p['CFBundleIdentifier']='top.flywolf.cloudkeydesk';p['CFBundleVersion']=version;p['CFBundleShortVersionString']=version
     p['CFBundleIconFile']='CloudKeyDesk.icns'
     p['NSHumanReadableCopyright']='飞云零狼 · FlWolf'
     p.pop('ElectronAsarIntegrity',None)
     for k in list(p):
      if k.endswith('UsageDescription'):del p[k]
    else:
     helper=p.get('CFBundleExecutable',p['CFBundleName']).replace('Electron Helper','CloudKeyDesk Helper')
     p['CFBundleExecutable']=p['CFBundleDisplayName']=p['CFBundleName']=helper
     p['CFBundleIdentifier']='top.flywolf.cloudkeydesk.helper'+next(('.'+x for x in ('renderer','gpu','plugin') if x in helper.lower()),'')
    content=plistlib.dumps(p,sort_keys=False)
   if not mode:mode=0o40755 if info.is_dir() else 0o100644
   add(out,name,content,mode)
  add(out,prefix+'Resources/CloudKeyDesk.icns',icon())
  add(out,prefix+'Resources/app/',b'',0o40755)
  for f in sources:add(out,prefix+'Resources/app/'+f,(app/f).read_bytes())
  if (base/'使用说明.md').exists():add(out,'使用说明.md',(base/'使用说明.md').read_bytes())
 verify(file,target,arch)
def verify(file,target,arch):
 with zipfile.ZipFile(file) as upstream,zipfile.ZipFile(target) as z:
  assert z.testzip() is None
  files=set(z.namelist());assert len(files)==len(z.infolist())
  assert not any(n.endswith('default_app.asar') for n in files)
  links=0;executables=0;mach=0
  for info in z.infolist():
   n=info.filename
   assert info.create_system==3 and '..' not in n.split('/') and not n.startswith('/')
   mode=info.external_attr>>16
   if stat.S_ISLNK(mode):
    links+=1
    link=z.read(n).decode();assert not link.startswith('/')
    resolved=posixpath.normpath(posixpath.join(posixpath.dirname(n),link))
    assert resolved.startswith(prefix)
    resolved=resolved.replace('/Versions/Current/','/Versions/A/')
    assert resolved in files or resolved+'/' in files
   if n.endswith('.app/Contents/Info.plist'):
    p=plistlib.loads(z.read(n));exe=posixpath.dirname(n)+'/MacOS/'+p['CFBundleExecutable']
    assert exe in files and ((z.getinfo(exe).external_attr>>16)&0o111)==0o111
    executables+=1
   if n.endswith('Info.plist'):plistlib.loads(z.read(n))
  for u in upstream.infolist():
   if not stat.S_ISREG(u.external_attr>>16) or u.file_size<32:continue
   with upstream.open(u) as h:header=h.read(32)
   if header[:4]==b'\xcf\xfa\xed\xfe':
    mach+=1;assert struct.unpack_from('<I',header,4)[0]==(0x100000c if arch=='arm64' else 0x1000007)
    assert u.CRC==z.getinfo(mapped(u.filename)).CRC
    assert z.getinfo(mapped(u.filename)).external_attr>>16==u.external_attr>>16
  assert links==14 and executables==5 and mach>=9
  for f in sources:assert z.read(prefix+'Resources/app/'+f)==(app/f).read_bytes()
  print(arch,'Mach-O',mach,'symlinks',links,'app bundles',executables,'verified',target.stat().st_size,flush=True)
if __name__=='__main__':
 dest.mkdir(exist_ok=True,parents=True)
 for arch in sys.argv[3:] or hashes:build(arch)

