'use strict';
const crypto=require('node:crypto'), fs=require('node:fs'), path=require('node:path')
const {sites,legacy}=require('./catalog.json')
const names=new Set(sites.flatMap(s=>s.names)), base=sites.filter(s=>!s.alias)
const byId=new Map(sites.map(s=>[s.id,s]))
class Friendly extends Error {}
function check(ok,message='文件或配置格式不正确。'){if(!ok)throw new Friendly(message)}
const tokenVar=s=>/^[A-Z][A-Z0-9_]{0,39}_TOKEN$/.test(s)&&!['HF_TOKEN','REPLICATE_API_TOKEN','MODELSCOPE_API_TOKEN','CLOUDKEY_TOKEN'].includes(s)
const variable=s=>!s||s==='CLOUDKEY_TOKEN'||tokenVar(s)||(/^[A-Z][A-Z0-9_]{0,37}_API_KEY$/.test(s)&&!legacy.includes(s)&&!['OPENAI_API_KEY','ANTHROPIC_API_KEY'].includes(s))
const valid=(s,k="")=>k.split("@")[0]==="CHANJING_APP_ID"&&typeof s==="string"&&s.length<8?/^[A-Za-z0-9_-]+$/.test(s):typeof s==='string'&&/^[!-~]{8,4096}$/.test(s)&&!/[*"'<>,;]/.test(s)&&!s.includes('://')&&!s.includes('...')&&!/^Bearer/i.test(s)&&!(s.includes('=')&&names.has(s.split('=')[0].toUpperCase()))
function group(id,profile=''){
 const site=byId.get(id)
 check(site&&!site.alias&&typeof profile==='string','无法识别该平台。')
 check(!profile||(!['默认','默认组'].includes(profile)&&/^[a-zA-Z0-9_\u4e00-\u9fff-]{1,14}$/.test(profile))||(id==='token'&&tokenVar(profile)),'组名限 1–14 个中英文、数字、下划线或短横线。')
 const suffix=profile?'@'+profile:'', keys=site.names.map(k=>k+suffix)
 return {id,profile,selector:id+suffix,keys,meta:'#'+keys[0],vars:site.names,title:site.title}
}
function rows(data){
 const out=[]
 for(const site of base)for(const key of data.keys()){
  const name=site.names[0]
  if(key!==name&&!key.startsWith(name+'@'))continue
  const r=group(site.id,key.slice(name.length+1))
  if(site.id==='token'){
   const pair=(data.get(r.meta)??'|').split('|')
   check(pair.length===2&&pair[0].length<=32&&pair[0].trim()===pair[0]&&/^[\p{L}\p{Nd} _.\-（）()·]*$/u.test(pair[0])&&variable(pair[1]),'自定义名称或变量名不符合要求。')
   r.label=pair[0];r.variable=pair[1];r.title=r.label||site.title
   r.vars=[r.variable||(tokenVar(r.profile)?r.profile:'CLOUDKEY_TOKEN')]
  }
  out.push(r)
 }
 return out
}
function validate(data){
 check(data.size<=1024,'凭据字段超过上限。')
 let n=0;const seen=new Map()
 for(const r of rows(data)){
  if(r.id==='token'&&data.has(r.meta))n++
  for(const k of r.keys){
   n++; const v=data.get(k),key=k.split('@')[0]
   check(valid(v,k),r.title+' 的凭据缺失或格式异常，请核对完整字段。')
   if(key==='QWEATHER_API_HOST'){
    check(v.length<=253&&/^(?:[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.)+qweatherapi\.com$/i.test(v),'和风天气请填写以 .qweatherapi.com 结尾的主机名。');continue
   }
   if(seen.has(v)){
    const old=seen.get(v)
    check((['IMA_OPENAPI_CLIENTID','CHANJING_APP_ID'].includes(key)&&old.split('@')[0]===key)||[old,k].sort().join(',')==='GLM_CODING_API_KEY,ZHIPUAI_API_KEY','有重复密钥，请检查新输入或同平台其他组。')
    if(!['IMA_OPENAPI_CLIENTID','CHANJING_APP_ID'].includes(key))seen.set(v,'used')
   }else seen.set(v,k)
  }
 }
 check(n===data.size,'存在无法识别的字段。请核对版本。')
 return data
}
function mismatch(id,v){
 const patterns={mimo:/^t?tp-/, 'mimo-plan':/^(ttp|sk)-/,'mimo-team':/^(tp|sk)-/,bailian:/^sk-(sp|tp)-/,tokenhub:/^sk-(sp|tp)-/,'tokenhub-plan':/^sk-sp-/,'tokenhub-code':/^sk-tp-/}
 return patterns[id]?.test(v)
}
function update(data,changes){
 const next=new Map(data),touched=new Set()
 check(Array.isArray(changes)&&changes.length&&changes.length<=1024,'尚未填写密钥。')
 for(const c of changes){
  const r=group(c.id,c.profile),exists=data.has(r.keys[0])
  check(exists===!!c.replace&&!touched.has(r.selector),'同名组已经存在或状态已改变，请刷新后重试。')
  touched.add(r.selector)
  if(c.id==='token'){
   const label=(c.label||'').trim(),v=(c.variable||'').trim()
   check(!names.has(v)||v==='CLOUDKEY_TOKEN'||(exists&&data.get(r.meta)?.split('|')[1]===v),'该变量属于预设，请使用平台对应入口。')
   check(variable(v),'变量名应使用大写字母、数字及下划线，以 _API_KEY 或 _TOKEN 结尾。')
   if(v||label)next.set(r.meta,label+'|'+v);else next.delete(r.meta)
  }
  check(c.values.length===r.keys.length)
  r.keys.forEach((k,i)=>{
   const value=c.values[i].trim()
   if(!value&&r.id==='token'&&exists)return
   check(!mismatch(r.id,value),'请核对按量密钥和套餐入口。')
   next.set(k,value)
  })
 }
 return validate(next)
}
function select(data,ids){
 const all=rows(data),list=all.filter(r=>ids.includes(r.selector))
 check(list.length===ids.length&&list.length,'请重新选择已保存的组。')
 const keys=new Set(list.flatMap(r=>[...r.keys,r.meta]))
 const values=new Map([...data].filter(([k])=>keys.has(k)))
 return {list,values}
}
function merge(data,incoming,overwrite=false){
 const result=new Map(data),counts={add:0,skip:0,replace:0},details=[]
 for(const r of rows(validate(incoming))){
  const has=data.has(r.keys[0]),same=[...r.keys,r.meta].every(k=>data.get(k)===incoming.get(k))
  const status=!has?'add':(!overwrite||same)?'skip':'replace'
  counts[status]++;details.push({selector:r.selector,title:r.title,status})
  if(status==='skip')continue
  for(const k of [...r.keys,r.meta])if(incoming.has(k))result.set(k,incoming.get(k));else result.delete(k)
 }
 return {result:validate(result),counts,details}
}
// BinaryWriter UTF-8 strings carry a 7-bit encoded byte length.
function encode(data){
 validate(data)
 const parts=[Buffer.from([4,67,75,68,49]),Buffer.alloc(4)];parts[1].writeInt32LE(data.size)
 for(const pair of data)for(const text of pair){
  const b=Buffer.from(text),a=[];let n=b.length
  while(n>=128){a.push((n&127)|128);n>>>=7}
  parts.push(Buffer.from([...a,n]),b)
 }
 return Buffer.concat(parts)
}
function decode(b){
 let p=0
 function str(){
  let len=0
  for(let i=0;i<4;i++){
   check(p<b.length);let x=b[p++];len+=(x&127)*2**(i*7)
   if(x<128){check(len<=16384&&p+len<=b.length);const start=p;p+=len;return new TextDecoder('utf-8',{fatal:true,ignoreBOM:true}).decode(b.subarray(start,p))}
  }
  check(false)
 }
 check(str()==='CKD1'&&p+4<=b.length)
 const n=b.readInt32LE(p);p+=4;check(n>=0&&n<=1024)
 const data=new Map()
 for(let i=0;i<n;i++){let k=str();check(!data.has(k));data.set(k,str())}
 check(p===b.length);return validate(data)
}
const derive=(password,salt)=>require('node:util').promisify(crypto.pbkdf2)(password,salt,600000,64,'sha256')
async function seal(data,pass){
 check(data.size&&pass.length>=12&&pass.length<=256&&new Set(pass).size>=5&&pass.trim()===pass,'密码应为 12–256 个字符，至少 5 种不同字符，首尾不能有空格。')
 const salt=crypto.randomBytes(16),iv=crypto.randomBytes(16),key=await derive(pass,salt)
 const plain=encode(data)
 try{
  const aes=crypto.createCipheriv('aes-256-cbc',key.subarray(0,32),iv)
  const payload=Buffer.concat([Buffer.from('CKD-BK01'),salt,iv,aes.update(plain),aes.final()])
  return Buffer.concat([payload,crypto.createHmac('sha256',key.subarray(32)).update(payload).digest()])
 }finally{key.fill(0);plain.fill(0)}
}
async function unseal(file,pass){
 check(file.length>=88&&file.length<=8388608&&file.length%16===8&&file.subarray(0,8).toString()==='CKD-BK01','无效的 .ckbackup 文件。')
 const key=await derive(pass,file.subarray(8,24));let plain
 try{
  const mac=crypto.createHmac('sha256',key.subarray(32)).update(file.subarray(0,-32)).digest()
  check(crypto.timingSafeEqual(mac,file.subarray(-32)),'密码不正确或备份已损坏。')
  const aes=crypto.createDecipheriv('aes-256-cbc',key.subarray(0,32),file.subarray(24,40))
  plain=Buffer.concat([aes.update(file.subarray(40,-32)),aes.final()])
  const data=decode(plain);check(data.size);return data
 }finally{key.fill(0);plain?.fill(0)}
}
function writeAtomic(file,buf,createOnly=false){
 const tmp=path.join(path.dirname(file),'.ck-'+crypto.randomUUID())
 try{
  const fd=fs.openSync(tmp,'wx',0o600)
  try{fs.writeFileSync(fd,buf);fs.fsyncSync(fd)}finally{fs.closeSync(fd)}
  check(fs.readFileSync(tmp).equals(buf),'临时文件回读失败。')
  if(createOnly)fs.linkSync(tmp,file);else fs.renameSync(tmp,file)
 }finally{if(fs.existsSync(tmp))fs.unlinkSync(tmp)}
}
module.exports={check,Friendly,names,byId,base,rows,validate,update,select,merge,encode,decode,seal,unseal,writeAtomic,group,valid,mismatch}

