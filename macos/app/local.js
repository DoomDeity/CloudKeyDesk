'use strict'
const fs=require('node:fs'),path=require('node:path')
const {base,byId,names,check,group,rows,valid,mismatch,validate,encode,decode,writeAtomic,select}=require('./core')
const crypto=require('node:crypto')
function store(dir,safe){
 const file=path.join(dir,'keys.v1.secure')
 const read=()=>{try{return fs.readFileSync(file)}catch(e){if(e.code==='ENOENT')return null;throw e}}
 let snapshot
 async function decrypt(packet){
  check(packet.length<10*1024*1024&&packet.subarray(0,4).toString()==='CKM1','密钥库格式异常。')
  const n=packet.readUInt32LE(4);check(n>0&&n+36<packet.length)
  const result=await safe.decryptStringAsync(packet.subarray(8,n+8))
  const key=Buffer.from(result.result,'base64')
  check(key.length===32,'钥匙串无法解锁，请停止写入。')
  let plain
  try{
   const cipher=crypto.createDecipheriv('aes-256-gcm',key,packet.subarray(n+8,n+20))
   cipher.setAuthTag(packet.subarray(-16))
   plain=Buffer.concat([cipher.update(packet.subarray(n+20,-16)),cipher.final()])
   return decode(plain)
  }finally{key.fill(0);plain?.fill(0)}
 }
 async function load(){const buf=read();const data=buf?await decrypt(buf):new Map();snapshot=buf;return data}
 async function save(data){
  check(snapshot!==undefined,'尚未解锁密钥库。')
  check(await safe.isAsyncEncryptionAvailable(),'钥匙串暂时不可用，未保存。')
  const plain=encode(data),key=crypto.randomBytes(32),iv=crypto.randomBytes(12)
  try{
   const wrapped=await safe.encryptStringAsync(key.toString('base64')),header=Buffer.alloc(8)
   header.write('CKM1');header.writeUInt32LE(wrapped.length,4)
   const cipher=crypto.createCipheriv('aes-256-gcm',key,iv)
   const packet=Buffer.concat([header,wrapped,iv,cipher.update(plain),cipher.final(),cipher.getAuthTag()])
   const verify=await decrypt(packet)
   check(verify.size===data.size&&[...data].every(([k,v])=>verify.get(k)===v),'加密校验失败。')
   fs.mkdirSync(dir,{recursive:true,mode:0o700})
   const now=read()
   check(snapshot?now?.equals(snapshot):now===null,'文件已经变化，请重新打开助手。')
   writeAtomic(file,packet,!snapshot)
   check(read()?.equals(packet),'无法验证写入，请重新打开助手。')
   snapshot=packet
  }finally{plain.fill(0);key.fill(0)}
 }
 return {load,save}
}
function scan(home,env,data){
 const found=[],seen=new Map(),busy=new Set(rows(data).flatMap(x=>x.vars)),taken=new Set(data.keys())
 const known=new Set([...data].filter(([k])=>!k.startsWith('#')&&!/^(IMA_OPENAPI_CLIENTID|CHANJING_APP_ID|QWEATHER_API_HOST)(@|$)/.test(k)).map(x=>x[1]))
 let failed=0
 function add(id,source,values,extra=''){
  const s=byId.get(id)
  if(!values.some(x=>typeof x==='string'&&x.trim()))return
  const signature=JSON.stringify([id,extra,values])
  if(seen.has(signature)){seen.get(signature).source+='、'+source;return}
  const item={id,profile:'',title:extra||s.title,source,values,reason:'',variable:extra}
  seen.set(signature,item);found.push(item)
  if(!values.every(x=>typeof x==='string'&&x.trim())){item.reason='缺少配套字段';return}
  if(values.some((x,i)=>!valid(x,s.names[i])||mismatch(id,x)||/^[$%]/.test(x))){item.reason='格式或套餐需核对';return}
  const secret=values.filter((x,i)=>!['IMA_OPENAPI_CLIENTID','CHANJING_APP_ID','QWEATHER_API_HOST'].includes(s.names[i]))
  if(secret.some(x=>known.has(x))){item.reason='已有相同值';return}
  let i=1
  if(extra||s.names.some(x=>busy.has(x))){
   do{item.profile='本机'+i++}while(taken.has(s.names[0]+'@'+item.profile))
  }
  const g=group(id,item.profile)
  try{const d=new Map(data);g.keys.forEach((k,i)=>d.set(k,values[i]));validate(d)}catch{item.reason='字段冲突或格式异常';return}
  for(const x of secret)known.add(x)
  for(const k of g.keys)taken.add(k)
  for(const k of g.vars)busy.add(k)
 }
 function vars(label,m){
  if(!m)return
  for(const s of base){
   if(s.id==='token'||(s.id==='aliyun'&&m.ALIBABA_CLOUD_SECURITY_TOKEN)||(s.id==='tencentcloud'&&m.TENCENTCLOUD_SESSION_TOKEN))continue
   add(s.id,label,s.names.map(k=>m[k]||(k==='XFYUN_APP_ID'?m.XFYUN_APPID:undefined)))
  }
  for(const n of ['QWEN','KIMI','DOUBAO','HUNYUAN','XIAOMI','ZHIPU']){
   const k=n+'_API_KEY';if(m[k])add('token',label,[m[k]],k)
  }
  if(m.VOLCENGINE_ARK_API_KEY)add('ark',label,[m.VOLCENGINE_ARK_API_KEY])
 }
 function text(f){
  try{
   const file=path.join(home,f),st=fs.lstatSync(file)
   if(!st.isFile()||st.size>2097152||!fs.realpathSync(file).startsWith(fs.realpathSync(home)+path.sep))return ''
   return fs.readFileSync(file,'utf8').trim()
  }catch(e){if(e.code!=='ENOENT')failed++;return ''}
 }
 vars('当前进程环境',env)
 for(const file of ['.codex/secrets/model-router.env','.workbuddy/.env','.arkcli/.env','.codex/.env','.hermes/.env']){
  const m=Object.create(null)
  for(const line of text(file).split(/\r?\n/)){
   const match=line.match(/^\s*(?:export\s+)?([A-Z][A-Z0-9_]*)\s*=\s*(.*?)\s*$/)
   if(match)m[match[1]]=match[2].replace(/^(['"])(.*)\1$/,'$2')
  }
  vars(file,m)
 }
 for(const [file,id,...fields] of [
  ['.codex/credentials/ticnote-api.json','ticnote','appkey'],['.meitu/credentials.json','meitu','api_key','api_secret'],
  ['.lingzao/config.json','lingzao','api_key'],['.fal/config.json','fal','key'],['.bailian/config.json','bailian','api_key'],['.rnote/config.json','rnote','api_key'],
  ['.scrapegraphai/config.json','sgai','api-key'],['.openclaw/openclaw.json','env']]){
  const raw=text(file);if(!raw)continue
  try{const obj=JSON.parse(raw);if(id==='env')vars(file,obj.env);else add(id,file,fields.map(k=>obj[k]))}catch{failed++}
 }
 add('ima','ima 配置',[text('.config/ima/api_key'),text('.config/ima/client_id')])
 try{
  const paths=JSON.parse(text('.config/siyuan/workspace.json')||'[]')
  for(const [i,dir] of paths.slice(0,16).entries())if(typeof dir==='string'&&dir.startsWith(home+path.sep)){
   const settings=JSON.parse(text(path.relative(home,path.join(dir,'conf/conf.json')))||'{}')
   add('siyuan','思源工作空间 '+(i+1),[settings.api?.token])
  }
 }catch{failed++}
 return {found,failed}
}
function plan(data,ids,mode,arkCode=false){
 const {list}=select(data,ids)
 check(['native','openai','anthropic'].includes(mode))
 const env={...process.env},used=new Set()
 for(const k of [...names,...rows(data).flatMap(x=>x.vars),...base.map(s=>s.id.toUpperCase().replaceAll('-','_')+'_BASE_URL'),
  'ANTHROPIC_AUTH_TOKEN','OPENAI_API_BASE','OPENAI_ORG_ID','OPENAI_PROJECT_ID','ARK_CODE_BASE_URL'])delete env[k]
 for(const r of list){
  let s=byId.get(r.id)
  if(arkCode&&s.id==='ark')s=byId.get('ark-code')
  if(mode==='native'){
   for(const [i,k] of r.vars.entries()){
    check(!used.has(k),'所选各组含同名变量，请只选其中一组。')
    used.add(k);env[k]=data.get(r.keys[i])
   }
   if(s.openai)env[s.id.toUpperCase().replaceAll('-','_')+'_BASE_URL']=s.endpoint
   if(s.id==='claude')env.ANTHROPIC_BASE_URL=s.anth
   if(r.vars.includes('GEMINI_API_KEY'))delete env.GOOGLE_API_KEY
   if(s.id==='aliyun')delete env.ALIBABA_CLOUD_SECURITY_TOKEN
   if(s.id==='tencentcloud')delete env.TENCENTCLOUD_SESSION_TOKEN
  }else{
   check(list.length===1&&(mode==='openai'?s.openai:s.anth),'此服务不支持所选模式。')
   const k=mode==='openai'?'OPENAI_API_KEY':s.id==='claude'?'ANTHROPIC_API_KEY':'ANTHROPIC_AUTH_TOKEN'
   env[k]=data.get(r.keys[0]);env[mode==='openai'?'OPENAI_BASE_URL':'ANTHROPIC_BASE_URL']=mode==='openai'?s.endpoint:s.anth
   used.add(k)
  }
 }
 return {env,vars:[...used]}
}
module.exports={store,scan,plan}

