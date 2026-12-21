'use strict'
const {app,BrowserWindow,dialog,safeStorage,Menu,ipcMain,shell,session}=require('electron')
const {pathToFileURL}=require('node:url'),path=require('node:path'),fs=require('node:fs'),cp=require('node:child_process')
const {check,Friendly,select,rows,update,merge,seal,unseal,writeAtomic,byId}=require('./core')
const {store,scan,plan}=require('./local')
const catalog=require('./catalog.json')
const allowed=new Set([...catalog.sites.flatMap(x=>[x.url,x.docs]),...catalog.guides.map(g=>g[5]),'https://nav.lumos.asia/','https://lumos.asia/','https://flywolf.top/'].filter(x=>x.startsWith('https://')))
app.setName('CloudKeyDesk')
const home=app.getPath('home'),root=path.join(app.getPath('appData'),'CloudKeyDesk')
app.setPath('userData',root)
const vault=store(path.join(root,'Data'),safeStorage)
let win,db,dirty=false,busy=false,candidates=[],incoming
const start=pathToFileURL(path.join(__dirname,'index.html')).href
function protect(m){return m instanceof Friendly?m.message:'操作失败。请检查文件、钥匙串权限和可用空间，原始来源未改动。'}
function status(){return {groups:rows(db),platform:process.arch,version:app.getVersion()}}
async function save(next){
 await vault.save(next);db=next;incoming=null;candidates=[];return status()
}
async function confirm(title,detail,action){
 const result=await dialog.showMessageBox(win,{type:'warning',title,message:title,detail,buttons:['取消',action],defaultId:0,cancelId:0,noLink:true})
 return result.response===1
}
function executable(file){
 if(!file.endsWith('.app'))return file
 const bin=cp.execFileSync('/usr/bin/plutil',['-extract','CFBundleExecutable','raw','-o','-',path.join(file,'Contents/Info.plist')],{encoding:'utf8',timeout:5000,env:{PATH:'/usr/bin:/bin'}}).trim()
 check(bin&&path.basename(bin)===bin&&!['.','..'].includes(bin),'无法识别该应用的主程序。')
 const exe=fs.realpathSync(path.join(file,'Contents/MacOS',bin))
 check(exe.startsWith(fs.realpathSync(file)+path.sep),'应用路径无效。')
 return exe
}
async function command(cmd,p){
 if(cmd==='catalog')return catalog
 if(cmd==='open'){check(allowed.has(p.url),'链接不在目录内。');await shell.openExternal(p.url);return true}
 if(cmd==='qr'){
  const dest=await dialog.showSaveDialog(win,{defaultPath:'飞云零狼-微信二维码.jpg',filters:[{name:'JPEG',extensions:['jpg']}]})
  if(!dest.canceled)writeAtomic(dest.filePath,fs.readFileSync(path.join(__dirname,'WeChat.jpg')),true)
  return !dest.canceled
 }
 if(cmd==='init'){if(!db)db=await vault.load();return status()}
 check(db,'请先解锁密钥库。')
 if(cmd==='save'){
  const changes=p.changes.map(x=>{
   if(x.sourceIndex===undefined)return x
   const original=candidates[x.sourceIndex]
   check(original&&!original.reason,'候选项已失效，请重新扫描。')
   return {...original,label:original.variable,replace:false}
  })
  const next=update(db,changes)
  const replaced=changes.filter(c=>c.replace)
  if(replaced.length&&!await confirm('确认替换 '+replaced.length+' 组已有配置？',replaced.map(x=>byId.get(x.id).title+' · '+(x.profile||'默认')).join('\n'),'替换并保存'))return null
  return save(next)
 }
 if(cmd==='delete'){
  const {list,values}=select(db,p.ids)
  if(!await confirm('从助手中删除 '+list.length+' 组密钥？','无法撤销。环境变量、来源文件和云端密钥不会删除。\n\n'+list.map(x=>x.title+' · '+(x.profile||'默认')).join('\n'),'确认删除'))return null
  const next=new Map(db);for(const k of values.keys())next.delete(k)
  return save(next)
 }
 if(cmd==='scan'){
  const found=scan(home,process.env,db);candidates=found.found
  return {failed:found.failed,items:candidates.map(({values,...info},sourceIndex)=>({...info,sourceIndex}))}
 }
 if(cmd==='discard'){candidates=[];incoming=null;return true}
 if(cmd==='export'){
  const {values}=select(db,p.ids)
  const dest=await dialog.showSaveDialog(win,{title:'加密导出 · 请使用新文件名',defaultPath:'密钥备份-'+new Date().toISOString().slice(0,10)+'.ckbackup',filters:[{name:'密钥备份',extensions:['ckbackup']}]})
  if(dest.canceled)return false
  check(dest.filePath.endsWith('.ckbackup')&&!fs.existsSync(dest.filePath),'请使用尚不存在的 .ckbackup 文件名。')
  const out=await seal(values,p.pass)
  const verify=await unseal(out,p.pass)
  check(verify.size===values.size&&[...values].every(([k,v])=>verify.get(k)===v),'备份自检失败。')
  writeAtomic(dest.filePath,out,true);return true
 }
 if(cmd==='import'){
  incoming=null
  const source=await dialog.showOpenDialog(win,{title:'选择 Windows 或 Mac 的加密备份',properties:['openFile'],filters:[{name:'密钥备份',extensions:['ckbackup']}]})
  if(source.canceled)return null
  const file=source.filePaths[0],stat=fs.statSync(file)
  check(stat.isFile()&&stat.size<=8388608,'备份文件无效。')
  const data=await unseal(fs.readFileSync(file),p.pass)
  const {result,details,counts}=merge(db,data,p.overwrite)
  if(counts.add+counts.replace)incoming=result
  return {details,counts}
 }
 if(cmd==='restore'){check(incoming,'没有可导入的记录。');return save(incoming)}
 if(cmd==='launch'){
  const selected=plan(db,p.ids,p.mode,p.arkCode)
  const result=await dialog.showOpenDialog(win,{title:'选择明确支持这些环境变量的可信应用或可执行文件',defaultPath:'/Applications',properties:['openFile']})
  if(result.canceled)return false
  const exe=executable(result.filePaths[0])
  check(path.isAbsolute(exe)&&fs.statSync(exe).isFile(),'请选择可执行文件。')
  fs.accessSync(exe,fs.constants.X_OK)
  if(!await confirm('允许该程序及其子进程读取所选密钥？',exe+'\n\n'+selected.vars.join('\n')+'\n\n确认它会连接到正确地址。不要选择不信任的程序。','启动程序'))return false
  const proc=cp.spawn(exe,[],{env:selected.env,detached:true,stdio:'ignore',cwd:home})
  await new Promise((ok,no)=>{proc.once('spawn',ok);proc.once('error',no)});proc.unref();return true
 }
 check(false,'不支持此操作。')
}
async function show(){
 if(win&&!win.isDestroyed()){win.show();win.focus();return}
 win=new BrowserWindow({title:'本机 API 密钥助手',width:1180,height:820,minWidth:870,minHeight:600,backgroundColor:'#f6f8fb',show:false,
  webPreferences:{preload:path.join(__dirname,'preload.js'),sandbox:true,contextIsolation:true,nodeIntegration:false,webSecurity:true,devTools:false,spellcheck:false,webviewTag:false}})
 win.webContents.setWindowOpenHandler(()=>({action:'deny'}))
 win.webContents.on('will-navigate',e=>e.preventDefault())
 win.on('close',e=>{
  if(busy){e.preventDefault();return}
  if(dirty&&dialog.showMessageBoxSync(win,{type:'warning',message:'放弃未保存的输入并退出？',buttons:['继续填写','放弃并退出'],defaultId:0,cancelId:0})!==1)e.preventDefault()
 })
 win.once('ready-to-show',()=>win.show())
 await win.loadURL(start)
}
function trusted(e){return win&&!win.isDestroyed()&&e.sender===win.webContents&&e.senderFrame===win.webContents.mainFrame&&e.senderFrame.url===start}
async function setup(){
 session.defaultSession.setPermissionRequestHandler((_,__,cb)=>cb(false))
 session.defaultSession.setPermissionCheckHandler(()=>false)
 session.defaultSession.webRequest.onBeforeRequest({urls:['http://*/*','https://*/*']},(_,cb)=>cb({cancel:true}))
 ipcMain.on('dirty',(e,state)=>{if(trusted(e))dirty=!!state})
 ipcMain.handle('desk',async(e,cmd,p={})=>{
  if(!trusted(e)||busy)return {error:'请等待当前操作完成。'}
  busy=true
  try{return {data:await command(cmd,p)}}catch(err){return {error:protect(err)}}finally{busy=false}
 })
 Menu.setApplicationMenu(Menu.buildFromTemplate([{label:'本机 API 密钥助手',submenu:[{role:'hide'},{role:'quit',label:'退出'}]},
  {label:'编辑',submenu:['undo','redo','cut','copy','paste','selectAll'].map(role=>({role}))},
  {label:'窗口',submenu:[{role:'minimize'},{role:'zoom'},{role:'close'}]}]))
 app.on('second-instance',()=>{if(win&&!win.isDestroyed()){if(win.isMinimized())win.restore();win.show();win.focus()}})
 app.on('window-all-closed',()=>app.quit())
 await show()
}
async function cli(args){
 if(args[0]==='--list'){for(const s of catalog.sites)console.log(s.id,s.title,s.names.join(', '));return 0}
 const data=await vault.load()
 if(args[0]==='--check'){
  const saved=rows(data)
  for(const r of saved)console.log(r.selector,'已保存')
  return 0
 }
 let mode='native'
 if(['--openai','--anthropic'].includes(args[0]))mode=args.shift().slice(2)
 check(args.length>=2,'用法：--ckrun [--openai 或 --anthropic] 平台代号 程序绝对路径 [参数]')
 let arkCode=false
 const ids=args.shift().split(',').map(id=>{
  const [base,...rest]=id.split('@'),site=byId.get(base)
  check(site,'未识别的平台代号。')
  if(base==='ark-code')arkCode=true
  return [site.alias||base,...rest].join('@')
 })
 const program=args.shift()
 check(path.isAbsolute(program),'请使用可信程序的绝对路径。')
 const file=executable(program),{env}=plan(data,ids,mode,arkCode)
 return new Promise((ok,no)=>{
  const child=cp.spawn(file,args,{env,stdio:'inherit'})
  child.once('error',no);child.once('exit',code=>ok(code??1))
 })
}
const argv=process.argv.slice(process.defaultApp?2:1)
if(argv[0]==='--ckrun'){
 if(process.platform==='darwin')app.dock.hide()
 app.whenReady().then(()=>cli(argv.slice(1))).then(code=>app.exit(code)).catch(err=>{console.error(protect(err));app.exit(2)})
}else if(!app.requestSingleInstanceLock())app.quit()
else app.whenReady().then(setup).catch(()=>{dialog.showErrorBox('启动失败','请检查程序包是否完整。');app.exit(1)})

