'use strict'
const $=s=>document.querySelector(s),modal=$('#modal')
const e=x=>String(x??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]))
const btn=(a,t,c='',id='',disabled=false)=>'<button data-action="'+a+'" data-id="'+e(id)+'" class="'+c+'" '+(disabled?'disabled':'')+'>'+e(t)+'</button>'
const field=(label,id,secret=true,placeholder='')=>'<label>'+e(label)+'<input autocomplete="off" autocorrect="off" spellcheck="false" id="'+id+'" placeholder="'+e(placeholder)+'" type="'+(secret?'password':'text')+'"></label>'
const icons=['M4 5h16v14H4zM8 9h8M8 13h5','M12 3l10 5-10 5L2 8zM2 12l10 5 10-5M2 16l10 5 10-5','M7 6l-5 6 5 6m10-12 5 6-5 6M14 4l-4 16','M3 5h14v14H3zM17 10l5-3v10l-5-3','M6 18a4 4 0 0 1-1-8 7 7 0 0 1 14 0 4 4 0 0 1-1 8H6','M12 4v16M4 12h16','M4 4h16v16H4zM8 4v16m3-11h6m-6 4h5','M16 10a6 6 0 1 1-12 0 6 6 0 1 1 12 0zm-1 5 6 6','M3 5h18v12H9l-5 4v-4H3zM8 10h8','M3 19h18M6 16v-4m6 4V7m6 9V4','M3 7h18v13H3zM8 7V4h8v3M3 12h18','M3 5h18v14H3zM3 6l9 7 9-7','M4 10v4m4-9v14m4-17v20m4-15v10m4-7v4','M3 4h18v16H3zM4 18l7-8 4 4 2-2 4 4M16 8h1','M9 8a3 3 0 1 1-6 0 3 3 0 1 1 6 0M9 17a3 3 0 1 1-6 0 3 3 0 1 1 6 0M9 9l12 10M9 16 21 5','M3 21l3-8L17 2l5 5-11 11zM6 13l5 5','M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z','M4 12l5 5 11-11','M4 4h16v16H4zM8 12h8']
function icon(i){if(i===16)return '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-linecap="round"><circle cx="12" cy="8" r="4"/><path d="M4 21v-2a8 5 0 0 1 16 0v2M2 6v4M22 6v4"/></svg>';return '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="'+icons[i===19?16:i]+'"/></svg>'}
let C,byId,groups=[],filter=0,manage=false,shown=[],locked=true,timer,scanned=[],busy=false
const selected=new Set(),draft=new Map(),editing=new Set(),added=new Map()
async function call(cmd,p){const res=await window.desk.call(cmd,p);if(res.error)throw Error(res.error);return res.data}
function message(s){
 if(modal.open){$('#msg').textContent=s;return}
 $('#toast').hidden=false;$('#toast').textContent=s
 clearTimeout(timer);timer=setTimeout(()=>$('#toast').hidden=true,5100)
}
function sheet(title,html,foot=''){
 modal.innerHTML='<div class="split sheetHead"><h2 id="title">'+e(title)+'</h2>'+btn('close','关闭')+'</div><div class="sheet">'+html+'</div><div class="sheetFoot"><div id="msg" class="problem" role="alert"></div>'+foot+'</div>'
 if(!modal.open)modal.showModal()
 modal.querySelector('.sheet').scrollTop=0
}
function close(){modal.close();modal.replaceChildren()}
function status(s){
 groups=s.groups;locked=false
 $('#version').textContent='v'+s.version+' · '+(s.platform==='arm64'?'Apple 芯片':'Intel')
 $('#count').textContent='已保存 '+groups.length+' 组  ·  设备加密'
}
function all(){
 const list=[]
 for(const site of C.sites){
  const existing=groups.filter(r=>r.id===site.id)
  const pending=[...added.values()].filter(r=>r.id===site.id)
  const defaults=existing.find(r=>!r.profile)
  if(site.id!=='token'&&!defaults)list.push({id:site.id,selector:site.id,profile:'',title:site.title})
  list.push(...existing.map(x=>({...x,saved:true})),...pending)
  if(site.id==='token')list.push({id:'token',title:site.title,selector:'~new',profile:''})
 }
 return list
}
function match(r,f){
 const s=byId[r.id]
 return (!manage||r.saved)&&(f===-1||f===-2&&r.saved||f===-3&&draft.has(r.selector)||s.group===f)
}
function nav(list){
 const group=(id,title,i)=>{
  const n=list.filter(r=>match(r,id)).length
  if(!n&&id!==-1&&id!==filter)return ''
  return '<button data-action="filter" data-id="'+id+'" class="'+(filter===id?'active':'')+'">'+icon(i)+e(title)+'<b>'+n+'</b></button>'
 }
 $('#nav').innerHTML=group(-1,'全部',19)+(manage?'':group(-2,'已保存',17)+group(-3,'待保存',18))+'<hr>'+C.order.map(id=>group(id,C.groups[id],id)).join('')
}
const title=r=>r.title+' · '+(r.profile||'默认')
function card(r){
 const s=byId[r.id],key=r.selector,change=editing.has(key),d=draft.get(key)
 if(manage)return '<label class="card check '+(selected.has(key)?'selected':'')+'"><input type="checkbox" data-pick="'+e(key)+'" '+(selected.has(key)?'checked':'')+'><div class="info"><h3>'+e(title(r))+'</h3><code>'+e(r.vars.join(' + '))+'</code><p>'+e(key)+'</p></div>'+btn('remove','删除','danger mini',key)+'</label>'
 const link=C.guides.find(x=>x[1]===s.id)
 const alias=s.alias&&groups.some(x=>x.id===s.alias)
 const status=d?'待保存':r.saved?'已保存':s.alias?(alias?'已关联':'共用'):r.profile?'新增组':'未保存'
 let right=''
 if(s.alias)right=btn('jump','前往「'+s.ref+'」 →','soft',s.alias)
 else{
  const custom=s.id==='token'
  right='<div class="split"><span class="label">'+e(key==='~new'?'新建自定义项':(r.profile||'默认组'))+'</span><div class="line">'+(change||added.has(key)?btn('cancelEdit','取消','mini',key):'')+(!custom&&!change?btn('add','＋ 新增一组','mini soft',s.id):'')+'</div></div>'
  if(r.saved&&!change)right+='<code>'+e(r.vars.join(' + '))+'</code><div class="line">'+btn('change','修改','soft',key)+btn('remove','删除','danger',key)+'</div>'
  else if(d?.sourceIndex!==undefined)right+='<p>来自 '+e(d.source)+' · 已隐藏</p>'
  else {
   const input=(l,kind,type,v='',ph='')=>'<label>'+e(l)+'<input type="'+type+'" spellcheck="false" autocomplete="off" data-key="'+e(key)+'" data-kind="'+kind+'" '+(type==='text'?'value="'+e(v)+'"':'')+' placeholder="'+e(ph)+'"></label>'
   if(custom)right+='<div class="fields">'+input('显示名称','label','text',d?.label??r.label)+input('变量名（可选）','variable','text',d?.variable??r.variable,'CLOUDKEY_TOKEN')+'</div>'
   right+='<div class="fields">'+s.fields.map((l,i)=>input(l,i,'password','',custom&&change?'留空保留原值':'')).join('')+'</div>'
  }
 }
 return '<article class="card '+(d?'pending':r.saved?'stored':'')+'" data-row="'+e(key)+'"><div><div class="brandrow"><span class="num">'+String(s.no).padStart(2,'0')+'</span><h3>'+e(r.title)+'</h3><span class="badge">'+status+'</span></div><div class="tags">'+e(s.tags.split(/ +/).join('  /  '))+'</div><p>'+e(s.hint)+'</p><div class="links">'+(s.url?btn('url','平台入口 ↗','',s.url):'')+(s.docs&&s.docs!==s.url?btn('url','使用说明 ↗','',s.docs):'')+(link?btn('guide',link[0]==='开发文档'?'文档 MCP':C.cats.indexOf(link[0])<C.cats.indexOf('编程工具登录')?'MCP 方式':'连接方式','guide',s.id):'')+'</div></div><div class="data">'+right+'</div></article>'
}
function controls(){
 window.desk.dirty(!!draft.size)
 const ids=[...selected],n=ids.length,full=shown.length>0&&shown.every(r=>selected.has(r.selector))
 const hidden=n-shown.filter(r=>selected.has(r.selector)).length
 const vars=groups.filter(r=>selected.has(r.selector)).flatMap(r=>r.vars)
 const clash=vars.length!==new Set(vars).size
 if(manage)$('#bar').innerHTML=btn('all',full?'取消全选':'全选','',null,!shown.length)+(n&&(!full||hidden)?btn('none','清空选择'):'')+'<span class="muted">已选 '+n+' 组'+(hidden?' · 列表外 '+hidden+' 组':'')+'</span>'+btn('launch','临时提供给程序…','soft','',!n||clash||!!draft.size)+btn('remove','删除所选','danger','',!n||!!draft.size)
 $('#foot').innerHTML=manage?'<div><div class="caption">'+(clash?'同名变量不能同时提供给一个程序。':draft.size?'请先保存或清空未保存的输入。':'勾选后可导出或删除所选组。')+'</div><small>切换分类保留勾选，批量操作包含列表外的选择。</small></div>'+btn('export','加密导出'+(n?' '+n+' 组':'所选'),'primary','',!n||!!draft.size):'<div><div class="caption">'+(draft.size?'待保存 '+draft.size+' 组，包含其他分类':'仅保存在当前账户的加密库')+'</div><small>不自动联网验证，不修改来源文件。</small></div><div class="footAction">'+btn('reset','清空本次输入','','',!draft.size)+btn('save','一键加密保存','primary','',!draft.size)+'</div>'
}
function render(top=false){
 if(locked)return
 const list=all(),term=$('#query').value.trim().replaceAll('禅镜','蝉镜').toLowerCase()
 if(!list.some(r=>match(r,filter)))filter=-1
 shown=list.filter(r=>match(r,filter)&&[r.title,r.profile,r.id,byId[r.id].title,byId[r.id].tags,...(r.vars||byId[r.id].names)].join(' ').toLowerCase().includes(term))
 nav(list)
 $('#edit').classList.toggle('active',!manage);$('#manage').classList.toggle('active',manage)
 const heading=term?'搜索全部平台':filter===-1?'全部':filter===-2?'已保存':filter===-3?'待保存':C.groups[filter]
 $('#head').innerHTML='<div class="split"><h1>'+e(heading)+'<span>'+shown.length+' 项</span></h1><div class="line">'+btn('guide',filter===2?'编程工具登录与 MCP':'MCP 与连接指南','soft',filter===2?'#coding':filter===16?'#avatar':'')+(manage?'':btn('scan','从本机收录…','green'))+'</div></div>'+(manage?'<div class="toolbar" id="bar"></div>':'<p>'+(filter===2?'按套餐填写专属密钥。账号登录请查看右侧指南。':filter===1?'魔搭和 Hugging Face 使用访问令牌。请选择对应平台的凭据。':'输入自动隐藏。留空整组会保留原值，可跨分类一起保存。')+'</p>')
 $('#rows').innerHTML=shown.map(card).join('')||'<div class="empty">'+(manage&&!groups.length?'还没有已保存的密钥。':'当前没有匹配的项目。')+'</div>'
 for(const inp of document.querySelectorAll('input[data-key][type=password]'))inp.value=draft.get(inp.dataset.key)?.values[inp.dataset.kind]||''
 if(top)$('#rows').scrollTop=0
 controls()
}
function record(inp){
 const key=inp.dataset.key,r=shown.find(x=>x.selector===key)
 const s=byId[r.id],d=draft.get(key)||{id:r.id,profile:r.profile,replace:!!r.saved,label:r.label||'',variable:r.variable||'',values:s.names.map(()=>'')}
 const k=inp.dataset.kind
 if(k==='label'||k==='variable')d[k]=inp.value;else d.values[k]=inp.value
 if(d.values.some(x=>x)||d.label!==(r.label||'')||d.variable!==(r.variable||''))draft.set(key,d);else draft.delete(key)
 const el=inp.closest('.card');el.classList.toggle('pending',draft.has(key));el.querySelector('.badge').textContent=draft.has(key)?'待保存':r.saved?'已保存':'未保存'
 nav(all());controls()
}
function go(id){
 const t=byId[id],s=t.alias?byId[t.alias]:t
 manage=false;filter=s.group;$('#query').value='';render(true)
 const row=Array.from(document.querySelectorAll('[data-row]')).find(el=>el.dataset.row===s.id)
 row?.scrollIntoView({block:'center'});row?.querySelector('input')?.focus()
}


function guide(id){
 const match=C.guides.find(r=>id&&r[1]===id)
 sheet('MCP 与连接指南','<div class="toolbar"><select id="category" aria-label="用途">'+['全部分类',...C.cats].map(g=>'<option>'+e(g)+'</option>').join('')+'</select><input id="term" type="search" placeholder="搜索平台" aria-label="搜索连接"><label class="line"><input id="both" type="checkbox">仅双入口</label>'+btn('clearGuide','重置')+'</div><div id="links"></div>')
 if(match)$('#term').value=match[2]
 if(id==='#avatar')$('#category').value='数字人'
 if(id==='#coding')$('#category').value='编程工具登录'
 for(const x of ['category','term','both'])$('#'+x).oninput=drawGuide
 drawGuide()
}
function drawGuide(){
 const q=$('#term').value.replaceAll('禅镜','蝉镜').toLowerCase().trim(),c=$('#category').value
 const entries=C.guides.filter(([g,id,t])=> (c==='全部分类'||g===c)&&(!$('#both').checked||(id&&C.cats.indexOf(g)<C.cats.indexOf('编程工具登录')))&&(t+' '+id+' '+(byId[id]?.title||'')).toLowerCase().includes(q))
 $('#links').innerHTML='<p>共 '+entries.length+' 项。打开说明不会自动授权或安装。</p>'+entries.map(([g,id,t,a,h,u])=>'<div class="tile split"><div><h3>'+e(t)+'</h3><small>'+e(g+' · '+a)+'</small><p>'+e(h)+'</p></div><div class="data">'+btn('url',C.cats.indexOf(g)<C.cats.indexOf('编程工具登录')?'MCP 说明 ↗':'使用说明 ↗','soft',u)+(id?btn('jump','配 API →','green',id):'')+'</div></div>').join('')
}
function password(exporting,ids=[]){
 checkClean()
 const action=exporting?'加密导出':'从备份导入'
 const list=groups.filter(r=>ids.includes(r.selector))
 sheet(action,'<p>'+(exporting?'将导出 '+list.length+' 组。设置独立备份密码，至少 12 个字符、5 种不同字符。忘记密码无法恢复。':'选择来自本助手的 .ckbackup 文件。输入备份密码后选择文件，预览范围后再决定是否导入。')+'</p>'+field('备份密码','pass')+(exporting?field('再次输入','again')+list.map(r=>'<div class="tile">'+e(title(r))+'</div>').join(''):'<label class="line"><input type="checkbox" id="overwrite">允许替换同名组（下一步核对）</label>'),'<div class="split">'+btn('close','取消')+btn(exporting?'writeBackup':'readBackup',exporting?'选择保存位置…':'选择备份文件…','primary')+'</div>')
 modal.ids=ids;$('#pass').focus()
}
function checkClean(){if(draft.size)throw Error('请先保存或清空正在填写的内容。')}
function picked(){return groups.filter(r=>selected.has(r.selector))}
function discard(){added.clear();draft.clear();editing.clear();selected.clear();scanned=[]}
function restoreState(s){status(s);discard();close();filter=-2;$('#query').value='';render(true)}
async function action(a,id,button){
 if(a==='author'){
  sheet('作者信息','<div class="author"><div><h1>飞云零狼 <small>FlWolf</small></h1><p>点击网站，在默认浏览器中打开。</p>'+[['飞云零狼导航','nav.lumos.asia'],['Lumos AI','lumos.asia'],['FlyWolf World','flywolf.top']].map(([t,h])=>'<button class="tile" data-action="url" data-id="https://'+h+'/"><span>'+t+'<small>'+h+'</small></span>↗</button>').join('')+'</div><div class="qr"><h3>微信扫码联系我</h3><img src="WeChat.jpg" alt="飞云零狼微信二维码">'+btn('qr','保存二维码','green')+'</div></div>');return
 }
 if(a==='url'){await call('open',{url:id});return}
 if(a==='qr'){if(await call('qr'))button.textContent='已保存';return}
 if(a==='close'){close();if(!draft.size)await call('discard');return}
 if(a==='retry'){await init();return}
 if(locked)throw Error('请先解锁密钥库。')
 switch(a){
 case 'edit':case 'manage':
  manage=a==='manage';selected.clear();filter=manage?-1:0;$('#query').value='';render(true);break
 case 'filter':filter=Number(id);$('#query').value='';render(true);break
 case 'guide':guide(id);break
 case 'clearGuide':guide('');break
 case 'jump':close();go(id);break
 case 'change':editing.add(id);render();break
 case 'cancelEdit':editing.delete(id);added.delete(id);draft.delete(id);render();break
 case 'add':sheet('新增一组 · '+byId[id].title,field('组名','profile',false,'例如 工作 或 备用')+'<p>使用 1–14 个中英文、数字、短横线或下划线。组名公开显示。</p>','<div class="split">'+btn('close','取消')+btn('create','添加','primary',id)+'</div>');$('#profile').focus();break
 case 'create':{
  const profile=$('#profile').value.trim(),selector=id+'@'+profile
  if(!/^[a-zA-Z0-9一-鿿_-]{1,14}$/.test(profile)||['默认','默认组'].includes(profile)||all().some(x=>x.selector===selector))throw Error('组名无效或已经存在。')
  added.set(selector,{id,title:byId[id].title,profile,selector})
  close();go(id)
  Array.from(document.querySelectorAll('[data-row]')).find(x=>x.dataset.row===selector)?.querySelector('input')?.focus();break}
 case 'reset':sheet('清空本次输入','<p>放弃所有分类中的草稿？已保存的配置不会改变。</p>','<div class="split">'+btn('close','取消')+btn('discard','清空草稿','danger')+'</div>');break
 case 'discard':discard();close();await call('discard');render();break
 case 'save':{
  const changes=[...draft.entries()].map(([k,d])=>{
   if(k==='~new'&&groups.some(x=>x.id==='token'&&!x.profile)){
    let n=2;while(all().some(r=>r.selector==='token@自定义'+n))n++
    return {...d,profile:'自定义'+n}
   }return d
  })
  const res=await call('save',{changes})
  if(res){status(res);discard();render();message('已加密保存并回读核对 '+changes.length+' 组。')}break}
 case 'all':{
  const on=!shown.every(r=>selected.has(r.selector));for(const r of shown)on?selected.add(r.selector):selected.delete(r.selector)
  render();break}
 case 'none':selected.clear();render();break
 case 'remove':{
  checkClean()
  const list=id?groups.filter(x=>x.selector===id):picked()
  sheet('删除 '+list.length+' 组配置','<p>仅从本助手删除，无法撤销。不会更改来源、云端权限或已有备份。共用入口也将失去所删组。</p>'+list.map(r=>'<div class="tile">'+e(title(r))+'</div>').join(''),'<div class="split"><label class="line"><input type="checkbox" id="ack">我已核对全部组名</label>'+btn('delete','继续删除','danger','',true)+'</div>')
  modal.ids=list.map(x=>x.selector);$('#ack').onchange=()=>modal.querySelector('[data-action=delete]').disabled=!$('#ack').checked;break}
 case 'delete':{
  const result=await call('delete',{ids:modal.ids});if(result){status(result);discard();close();render();message('已从助手删除所选配置。')}break}
 case 'scan':{
  checkClean()
  const res=await call('scan');scanned=res.items
  const active=scanned.filter(x=>!x.reason)
  sheet('从本机收录','<p>可选 '+active.length+' 组。只读当前进程变量与指定配置文件，重复项及不完整组已跳过。不同值另建组。Finder 启动的应用可能看不到终端变量。'+(res.failed?'有 '+res.failed+' 个来源读取失败。':'')+'</p>'+scanned.map((r,i)=>'<label class="tile line"><input type="checkbox" data-source="'+i+'" '+(r.reason?'disabled':'')+'><span>'+e(title(r))+'<small>　'+e(r.reason||'可收录')+'</small><br><small>'+e(r.source)+'</small></span></label>').join(''),'<div class="split">'+btn('allSources','全选可用项','',null,!active.length)+btn('stage','加入本次填写','primary','',!active.length)+'</div>');break}
 case 'allSources':{
  const list=[...modal.querySelectorAll('input[data-source]:enabled')],on=!list.every(i=>i.checked)
  for(const x of list)x.checked=on;button.textContent=on?'取消全选':'全选可用项';break}
 case 'stage':{
  const list=[...modal.querySelectorAll('input[data-source]:checked')];if(!list.length)throw Error('请选择至少一组。')
  for(const box of list){
   const item=scanned[Number(box.dataset.source)],key=item.id+(item.profile?'@'+item.profile:'')
   if(item.profile)added.set(key,{...item,selector:key})
   editing.delete(key);draft.set(key,item)
  }
  close();filter=-3;$('#query').value='';render(true);break}
 case 'backup':checkClean();sheet('备份与恢复','<p>使用与 Windows 版兼容的 .ckbackup 文件迁移密钥。备份密码与文件请分开保管。</p><div class="tile split"><div><h3>加密导出</h3><p>已保存 '+groups.length+' 组。需要部分导出时，请先在密钥管理中勾选。</p></div>'+btn('exportAll','导出全部','soft','',!groups.length)+'</div><div class="tile split"><div><h3>从备份导入</h3><p>默认保留同名项，导入前可核对。</p></div>'+btn('import','选择备份','soft')+'</div>');break
 case 'exportAll':password(true,groups.map(x=>x.selector));break
 case 'export':password(true,[...selected]);break
 case 'import':password(false);break
 case 'writeBackup':{
  const pass=$('#pass').value
  if(pass!==$('#again').value)throw Error('两次输入的密码不一致。')
  if(await call('export',{ids:modal.ids,pass})){close();message('备份已加密导出并校验。')}break}
 case 'readBackup':{
  const res=await call('import',{pass:$('#pass').value,overwrite:$('#overwrite').checked})
  if(res){const c=res.counts;sheet('核对导入范围','<p>新增 '+c.add+' 组，替换 '+c.replace+' 组，跳过 '+c.skip+' 组。</p>'+res.details.map(r=>'<div class="tile split"><span>'+e(r.title)+' · '+e(r.selector)+'</span><b>'+({add:'新增',replace:'替换',skip:'保留原值'})[r.status]+'</b></div>').join(''),'<div class="split">'+btn('close','取消')+btn('restore','确认导入','primary','',!c.add&&!c.replace)+'</div>')}break}
 case 'restore':restoreState(await call('restore'));message('已导入并核对加密库。');break
 case 'launch':{
  const list=picked(),s=byId[list[0].id]
  sheet('临时提供给程序','<p>仅选择明确支持下列环境变量、且可信的应用或可执行文件。先退出目标程序已有实例。启动的进程及子进程能读取这些密钥。保存和备份无需启动程序。</p>'+list.map(r=>'<div class="tile">'+e(title(r))+'<br><code>'+e(r.vars.join(' + '))+'</code></div>').join('')+'<label>提供方式<select id="mode"><option value="native">原始变量</option>'+(list.length===1&&s.openai?'<option value="openai">OpenAI 兼容</option>':'')+(list.length===1&&s.anth?'<option value="anthropic">Anthropic 兼容</option>':'')+'</select></label>'+(list.some(r=>r.id==='ark')?'<label class="line"><input id="arkCode" type="checkbox">方舟个人 Coding Plan 地址</label>':'')+'<p id="modeNote"></p>','<div class="split">'+btn('close','取消')+btn('run','选择程序…','primary')+'</div>')
  const refresh=()=>{const t=$('#arkCode')?.checked?byId['ark-code']:s;$('#modeNote').textContent=$('#mode').value==='native'?'使用各平台原有变量名，另继承未受管理的环境变量。':$('#mode').value==='openai'?t.endpoint:t.anth}
  $('#mode').onchange=refresh;if($('#arkCode'))$('#arkCode').onchange=refresh;refresh();break}
 case 'run':if(await call('launch',{ids:[...selected],mode:$('#mode').value,arkCode:!!$('#arkCode')?.checked})){close();selected.clear();render();message('已请求启动应用。')}break
 }
}
async function init(){
 try{C=await call('catalog');byId=Object.fromEntries(C.sites.map(s=>[s.id,s]));status(await call('init'));render()}
 catch{locked=true;$('#rows').innerHTML='<div class="empty">无法读取密钥库。请核对账户及钥匙串访问权限，未写入任何配置。<br><br>'+btn('retry','重试')+'</div>'}
}
document.addEventListener('click',async ev=>{
 const b=ev.target.closest('button[data-action]');if(!b)return
 ev.preventDefault();if(busy||b.disabled)return
 busy=true;document.body.inert=true
 try{await action(b.dataset.action,b.dataset.id,b)}catch(err){message(err.message)}
 finally{busy=false;document.body.inert=false}
})
document.addEventListener('input',ev=>{
 const t=ev.target
 if(t.dataset.key)record(t)
 if(t.id==='query'){filter=-1;render(true)}
 if(t.dataset.pick){
  if(t.checked)selected.add(t.dataset.pick);else selected.delete(t.dataset.pick)
  t.closest('.card').classList.toggle('selected',t.checked);controls()
 }
})
document.addEventListener('keydown',ev=>{
 if((ev.metaKey||ev.ctrlKey)&&ev.key.toLowerCase()==='f'&&!modal.open){ev.preventDefault();$('#query').focus()}
})
modal.addEventListener('cancel',ev=>{ev.preventDefault();if(!busy){close();if(!draft.size)call('discard').catch(()=>{})}})
init()

