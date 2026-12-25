const c=require(process.argv[2]+'/core.js'),fs=require('fs'),assert=require('node:assert/strict')
const l=require(process.argv[2]+'/local.js')
async function run(){
 const pass='Sample-中文-2026-雪',buf=fs.readFileSync('win.ckbackup'),all=await c.unseal(buf,pass)
 assert.equal(c.rows(all).length,120)
 assert.equal(all.get('DEEPSEEK_API_KEY@备用').length,250)
 assert.equal(c.rows(all).find(t=>t.id==='token').variable,'EXAMPLE_API_KEY')
 assert.equal(c.merge(all,all).counts.skip,120)
 const avatarIds=['heygen','shanjian','chanjing','hifly']
 assert.deepEqual(c.base.filter(x=>x.group===16).map(x=>x.id).sort(),avatarIds.sort())
 const avatarEnv=l.plan(all,avatarIds,'native').env
 for(const name of ['HEYGEN_API_KEY','SHANJIAN_API_KEY','CHANJING_APP_SECRET','HIFLY_API_TOKEN'])assert.equal(avatarEnv[name],'TestKey_'+name)
 assert.equal(avatarEnv.CHANJING_APP_ID,'12345')
 assert.throws(()=>c.update(new Map(),[{id:'chanjing',values:['12345','']}]))
 assert.throws(()=>c.update(new Map(),[{id:'shanjian',values:['Bearer InvalidExample']}]))
 const demo={HEYGEN_API_KEY:'TestOnly_HeyGen',SHANJIAN_API_KEY:'TestOnly_ShanJian',CHANJING_APP_ID:'9876',CHANJING_APP_SECRET:'TestOnly_ChanJing'}
 const candidates=l.scan(require('path').resolve('dummy'),demo,new Map()).found
 assert.equal(candidates.filter(x=>!x.reason).length,3)
 assert.equal(l.scan(require('path').resolve('dummy'),{APP_ID:'12345',APP_SECRET:'TestOnly_Secret'},new Map()).found.length,0)
 assert.equal(c.rows(c.update(all,[{id:'chanjing',profile:'备用',values:['12345','TestOnly_SecondSecret']}])).length,121)
 const backup=await c.seal(all,pass)
 fs.writeFileSync('mac.ckbackup',backup)
 await assert.rejects(()=>c.unseal(buf,'wrongPassword123'))
 buf[71]^=1;await assert.rejects(()=>c.unseal(buf,pass))
 assert.throws(()=>l.plan(all,['deepseek','deepseek@备用'],'native'))
 assert.equal(l.plan(all,['openai'],'native').env.OPENAI_API_KEY,'TestKey_OPENAI_API_KEY')
 assert.equal(l.plan(all,['deepseek'],'openai').env.OPENAI_BASE_URL,'https://api.deepseek.com')
 assert.equal(l.plan(all,['claude'],'anthropic').env.ANTHROPIC_API_KEY,'TestKey_ANTHROPIC_API_KEY')
 const input={IMA_OPENAPI_APIKEY:'SampleDifferent',IMA_OPENAPI_CLIENTID:all.get('IMA_OPENAPI_CLIENTID'),MT_AK:'SampleOld',ARK_API_KEY:all.get('ARK_API_KEY')}
 const result=l.scan(require('path').resolve('dummy'),input,all).found
 assert.equal(result.filter(x=>!x.reason).length,1)
 assert.equal(result.find(x=>!x.reason).profile,'本机1')
 assert.equal(result.find(x=>x.id==='kaipai').reason,'缺少配套字段')
 const upd=c.update(all,[result.find(x=>!x.reason)])
 assert.equal(c.rows(upd).length,121)
 assert.equal(c.select(upd,['ima@本机1']).values.size,2)
 console.log('mac JS verified Windows backup, 120 groups, duplicates, partials, import, modes, wrong password and damage checks OK')
}
run().catch(e=>{console.error(e.name,e.stack.split('\n')[1]);process.exitCode=1})
