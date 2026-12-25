using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Reflection;
[assembly:AssemblyVersion("2.6.3.0")]
[assembly:AssemblyProduct("本机 API 密钥助手")]
internal class Site {
    public string Id, Title, Hint, Url, Endpoint, Tags, Docs, Anth;
    public int Group;
    public string[] Vars;
    public string Profile="";
    public string DisplayName="",Variable="";
    public string MetaKey {get{return "#"+Vars[0];}}
    public string Fallback {get{return CustomName(Profile)?Profile:"CLOUDKEY_TOKEN";}}
    public static bool ValidLabel(string label){
        return label.Length<=32 && label==label.Trim() && label.All(c=>Char.IsLetterOrDigit(c)||" _-.（）()·".Contains(c));
    }
    // 2.4 custom entries may already use a name added in 2.5. Allow reading those entries.
    static readonly string[] LegacyReserved = {"ARK_AGENT_API_KEY","ARK_API_KEY","BAILIAN_CODING_API_KEY","BAILIAN_PLAN_API_KEY","BAILIAN_TEAM_API_KEY","DASHSCOPE_API_KEY","DEEPSEEK_API_KEY","DOUBAO_SPEECH_API_KEY","FLOVA_API_KEY","GETNOTE_API_KEY","GLM_CODING_API_KEY","GLM_TEAM_API_KEY","HEYGEN_API_KEY","KIMI_CODE_API_KEY","LOOKI_API_KEY","LTX_API_KEY","MEITU_API_KEY","MIMO_API_KEY","MIMO_PLAN_API_KEY","MIMO_TEAM_API_KEY","MINIMAX_API_KEY","MINIMAX_PLAN_API_KEY","MOONSHOT_API_KEY","OIIOII_API_KEY","QIANFAN_API_KEY","QIANFAN_TOKEN_PLAN_PERSONAL_API_KEY","SEKO_API_KEY","SILICONFLOW_API_KEY","STEP_API_KEY","STEP_PLAN_API_KEY","TICNOTE_API_KEY","TOKENHUB_API_KEY","TOKENHUB_CODING_API_KEY","TOKENHUB_PLAN_API_KEY","UPDREAM_API_KEY","VIDU_API_KEY","VOLCENGINE_API_KEY","WORKRALLY_API_KEY","XFYUN_API_KEY","ZHIPUAI_API_KEY"};
    public static bool ValidVariable(string variable){
        if(variable==""||variable=="CLOUDKEY_TOKEN"||CustomName(variable))return true;
        return System.Text.RegularExpressions.Regex.IsMatch(variable,@"\A[A-Z][A-Z0-9_]{0,37}_API_KEY\z")&&
            !LegacyReserved.Contains(variable)&&variable!="OPENAI_API_KEY"&&variable!="ANTHROPIC_API_KEY";
    }
    public void Bind(IDictionary<string,string> data){
        if(Id!="token")return;
        string raw;
        var pair=(data.TryGetValue(MetaKey,out raw)?raw:"|").Split('|');
        if(pair.Length!=2||!ValidLabel(pair[0])||!ValidVariable(pair[1]))throw new InvalidDataException();
        DisplayName=pair[0];Variable=pair[1];
    }
    public Site Bound(IDictionary<string,string> data){
        var row=(Site)MemberwiseClone();row.Bind(data);return row;
    }
    public string Selector {get{return Id+(Profile==""?"":"@"+Profile);}}
    public string Caption {get{return (DisplayName==""?Title:Title+" · "+DisplayName)+"〔"+(Profile==""?"默认":Profile)+"〕";}}
    public string[] EnvNames {get{
        if(Id=="token")return new[]{Variable==""?Fallback:Variable};
        return Vars.Select(k=>k.Split('@')[0]).ToArray();
    }}
    public static bool CustomName(string label){
        return System.Text.RegularExpressions.Regex.IsMatch(label,@"\A[A-Z][A-Z0-9_]{0,39}_TOKEN\z")&&
            !new[]{"HF_TOKEN","REPLICATE_API_TOKEN","MODELSCOPE_API_TOKEN","CLOUDKEY_TOKEN"}.Contains(label);
    }
    public static bool ValidName(string label){
        return label.Length>0&&label.Length<=14&&label!="默认"&&label!="默认组"&&
            label.All(c=>(c>='a'&&c<='z')||(c>='A'&&c<='Z')||(c>='0'&&c<='9')||(c>='\u4e00'&&c<='\u9fff')||c=='_'||c=='-');
    }
    public Site Named(string label){
        if(label=="")return this;
        if(!ValidName(label)&&!(Id=="token"&&CustomName(label)))throw new InvalidDataException();
        var row=(Site)MemberwiseClone();row.Profile=label;row.DisplayName=row.Variable="";
        row.Vars=Vars.Select(k=>k.Split('@')[0]+"@"+label).ToArray();
        return row;
    }
    public static Site Resolve(string selector){
        var parts=selector.Split('@');var item=List.FirstOrDefault(s=>s.Id==parts[0].ToLowerInvariant());
        if(item==null||parts.Length>2)return null;
        return parts.Length==1?item:(ValidName(parts[1])||item.Id=="token"&&CustomName(parts[1]))?item.Named(parts[1]):null;
    }
    public static Site[] Stored(IEnumerable<string> keys){
        var result=new List<Site>();var set=new HashSet<string>(keys);
        foreach(var s in List.Where(x=>!x.Alias)){
            if(set.Contains(s.Vars[0]))result.Add(s);
            string prefix=s.Vars[0]+"@";
            var namedKeys=keys.Where(k=>k.StartsWith(prefix,StringComparison.Ordinal));
            foreach(var k in s.Id=="token"?namedKeys:namedKeys.OrderBy(k=>k,StringComparer.Ordinal))
                result.Add(s.Named(k.Substring(prefix.Length)));
        }
        return result.ToArray();
    }
    public static bool Conflict(Site[] sites){
        return sites.SelectMany(s=>s.EnvNames).Distinct().Count()!=sites.Sum(s=>s.Vars.Length);
    }
    public string Source,SourceTitle;
    public bool Alias {get{return Source!="";}}
    public bool NewToken;
    public static Site Blank(){
        var t=(Site)Resolve("token").MemberwiseClone();
        t.NewToken=true;t.Vars=new[]{"~NEW_TOKEN"};t.DisplayName=t.Variable="";return t;
    }
    public bool OpenAI {get{return ((Group<=2 && Id!="replicate" && Id!="fal" && Id!="hf") || Id=="iam-key") && Endpoint.StartsWith("https://");}}
    public string BaseVar {get{return Id.ToUpperInvariant().Replace('-','_')+"_BASE_URL";}}
    public static readonly string[] Groups={"模型与 MaaS","模型平台","Coding Plan","视频","云平台凭据","自定义","笔记与知识库","搜索与网页","社媒数据","金融与企业","WorkBuddy","邮件与天气","语音","图片","剪辑","设计","数字人"};
    Site(int group,string id,string title,string hint,string url,string endpoint,string vars,string tags,string docs,string anth="",string source="",string sourceTitle=""){
        Source=source;SourceTitle=sourceTitle;
        Group=group;Id=id;Title=title;Hint=hint;Url=url;Endpoint=endpoint;Vars=vars.Split(' ');Tags=tags;Docs=docs;Anth=anth;
    }
    public static readonly Site[] List = {
        new Site(0,"bailian","阿里云百炼 · 通义","北京业务空间的 DashScope Key。万相等原生接口另选路径。","https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key","https://dashscope.aliyuncs.com/compatible-mode/v1","DASHSCOPE_API_KEY","对话 生图 视频 转写 合成","https://help.aliyun.com/zh/model-studio/base-url","https://dashscope.aliyuncs.com/apps/anthropic"),
        new Site(0,"ark","字节 · 火山方舟","北京普通 Key，Seedance 可共用。个人 Coding Plan 另选地址。","https://console.volcengine.com/ark/region:cn-beijing/apiKey?apikey=%7B%7D","https://ark.cn-beijing.volces.com/api/v3","ARK_API_KEY","对话 生图 视频","https://docs.volcengine.com/docs/ark/iam-api-key-best-practices?lang=zh"),
        new Site(0,"tokenhub","腾讯云 TokenHub · 混元","普通 API Key，勿填 Key ID 或云账号 SecretId。注意地域。","https://console.cloud.tencent.com/tokenhub/apikey","https://tokenhub.tencentmaas.com/v1","TOKENHUB_API_KEY","对话 生图 视频 音乐 转写 合成","https://cloud.tencent.com/document/product/1823/130090"),
        new Site(0,"kimi","Kimi 月之暗面","普通开放平台，按量付费。Kimi Code 另填在「Coding Plan」。","https://platform.moonshot.cn/console/api-keys","https://api.moonshot.cn/v1","MOONSHOT_API_KEY","对话","https://www.kimi.com/help/kimi-api/api-troubleshooting"),
        new Site(0,"deepseek","DeepSeek","普通调用和编程工具共用此项。协议不同，密钥相同。","https://platform.deepseek.com/api_keys","https://api.deepseek.com","DEEPSEEK_API_KEY","对话","https://api-docs.deepseek.com/zh-cn/","https://api.deepseek.com/anthropic"),
        new Site(0,"glm","智谱 GLM","国内 BigModel 标准 API。个人、团队编程套餐另填。","https://bigmodel.cn/usercenter/proj-mgmt/apikeys","https://open.bigmodel.cn/api/paas/v4","ZHIPUAI_API_KEY","对话 生图 视频 转写 合成","https://docs.bigmodel.cn/cn/coding-plan/notice/api-key-management"),
        new Site(0,"minimax","MiniMax","国内按量付费接口密钥，勿填订阅 Key 或 Admin Key。","https://platform.minimax.cn/user-center/basic-information/interface-key","https://api.minimax.cn/v1","MINIMAX_API_KEY","对话 生图 视频 转写 合成","https://platform.minimaxi.com/docs/guides/quickstart-preparation","https://api.minimax.cn/anthropic"),
        new Site(0,"mimo","小米 MiMo","按量付费用 sk- 开头的 Key。tp- 和 ttp- 属于套餐。","https://mimo.mi.com/platform/console/api-keys","https://api.xiaomimimo.com/v1","MIMO_API_KEY","对话 转写 合成","https://mimo.mi.com/platform/docs/zh-CN/quick-start/first-api-call","https://api.xiaomimimo.com/anthropic"),
        new Site(0,"step","阶跃星辰 StepFun","语言、图像和 StepAudio 可用同一把普通 Key，按模型授权。","https://platform.stepfun.com/interface-key","https://api.stepfun.com/v1","STEP_API_KEY","对话 生图 音乐 音效 转写 合成","https://platform.stepfun.com/","https://api.stepfun.com"),
        new Site(0,"qianfan","百度千帆 · 文心","使用支持千帆 V2 的 API Key，保留完整前缀及斜杠。","https://console.bce.baidu.com/iam/#/iam/apikey/list","https://qianfan.baidubce.com/v2","QIANFAN_API_KEY","对话","https://cloud.baidu.com/doc/qianfan-api/s/Vmwbk715n"),
        new Site(0,"spark","讯飞星火 · HTTP","填对应版本的 APIPassword。X1 专用域名请按文档单独设置。","https://console.xfyun.cn/","https://spark-api-open.xf-yun.com/v1","SPARK_API_PASSWORD","对话","https://www.xfyun.cn/doc/spark/HTTP调用文档.html"),
        new Site(1,"siliconflow","硅基流动 SiliconFlow","使用中国站 API 密钥。按模型确认可用范围和计费。","https://cloud.siliconflow.cn/account/ak","https://api.siliconflow.cn/v1","SILICONFLOW_API_KEY","对话 生图 视频 转写 合成","https://docs.siliconflow.cn/docs/userguide/quickstart"),
        new Site(1,"modelscope","魔搭 ModelScope","使用个人中心的访问令牌（Access Token）。调用支持的模型时，用这枚令牌作 API Key。","https://modelscope.cn/my/myaccesstoken","https://api-inference.modelscope.cn/v1","MODELSCOPE_API_TOKEN","对话","https://www.modelscope.cn/headlines/article/436665"),
        new Site(2,"bailian-code","阿里百炼 Coding Plan","已有 Coding Plan 使用专属 Key。Token Plan 请另选下方入口。","https://bailian.console.aliyun.com/cn-beijing/subscription/coding-plan","https://coding.dashscope.aliyuncs.com/v1","BAILIAN_CODING_API_KEY","订阅","https://help.aliyun.com/zh/model-studio/base-url","https://coding.dashscope.aliyuncs.com/apps/anthropic"),
        new Site(2,"bailian-plan","阿里百炼 Token Plan · 个人","使用个人订阅的专属 Key。与 Coding Plan 前缀相似，请核对。","https://bailian.console.aliyun.com/cn-beijing/subscription/token-plan/personal","https://token-plan.cn-beijing.maas.aliyuncs.com/compatible-mode/v1","BAILIAN_PLAN_API_KEY","订阅","https://help.aliyun.com/zh/model-studio/token-plan-faq","https://token-plan.cn-beijing.maas.aliyuncs.com/apps/anthropic"),
        new Site(2,"bailian-team","阿里百炼 Token Plan · 团队","使用团队分配的 Key。请在「我的订阅」核对团队地址。","https://bailian.console.aliyun.com/cn-beijing/subscription/uac-admin/organization/members/list","https://token-plan.cn-beijing.maas.aliyuncs.com/compatible-mode/v1","BAILIAN_TEAM_API_KEY","订阅","https://help.aliyun.com/zh/model-studio/base-url","https://token-plan.cn-beijing.maas.aliyuncs.com/apps/anthropic"),
        new Site(2,"ark-code","字节方舟 Coding · 个人","复用「模型与 MaaS」的方舟 Key。仅限已订阅用户在支持的工具中使用。","https://ark.volcengine.com/region:cn-beijing/openManagement?advancedActiveKey=subscribe","https://ark.cn-beijing.volces.com/api/coding/v3","ARK_API_KEY","订阅","https://docs.volcengine.com/docs/ark/iam-api-key-best-practices?lang=zh","https://ark.cn-beijing.volces.com/api/coding","ark","火山方舟"),
        new Site(2,"ark-agent","字节方舟 Agent Plan","使用 Agent Plan 专属 Key，勿填方舟普通 Key。","https://ark.volcengine.com/region:cn-beijing/subscription/agent-plan","https://ark.cn-beijing.volces.com/api/plan/v3","ARK_AGENT_API_KEY","订阅","https://docs.volcengine.com/docs/ark/agent-plan-personal-other-tools?lang=zh","https://ark.cn-beijing.volces.com/api/plan"),
        new Site(2,"tokenhub-plan","腾讯 Token Plan","通用与 Hy 个人套餐共用一把 sk-tp- 开头的 Key。","https://console.cloud.tencent.com/tokenhub/tokenplan","https://tokenhub.tencentmaas.com/plan/v3","TOKENHUB_PLAN_API_KEY","订阅","https://cloud.tencent.com/document/product/1823/130119","https://tokenhub.tencentmaas.com/plan/anthropic"),
        new Site(2,"tokenhub-code","腾讯 Coding Plan","已有 Coding Plan 用 sk-sp- 开头的专属 Key。","https://console.cloud.tencent.com/tokenhub/codingplan","https://api.lkeap.cloud.tencent.com/coding/v3","TOKENHUB_CODING_API_KEY","订阅","https://cloud.tencent.com/document/product/1823/130092","https://api.lkeap.cloud.tencent.com/coding/anthropic"),
        new Site(2,"kimi-code","Kimi Code","仅填 Kimi Code 控制台的 Key，勿填普通开放平台 Key。","https://www.kimi.com/code/console","https://api.kimi.com/coding/v1","KIMI_CODE_API_KEY","订阅","https://www.kimi.com/code/docs/","https://api.kimi.com/coding"),
        new Site(2,"glm-code","GLM Coding · 个人","个人订阅或体验卡。历史兼容 Key 可在标准与个人两项复用。","https://bigmodel.cn/apikey/coding-plan-per","https://open.bigmodel.cn/api/coding/paas/v4","GLM_CODING_API_KEY","订阅","https://docs.bigmodel.cn/cn/coding-plan/notice/api-key-management","https://open.bigmodel.cn/api/anthropic"),
        new Site(2,"glm-team","GLM Coding · 团队","团队成员在「我的套餐」获取，注意团队超额付费设置。","https://bigmodel.cn/apikey/coding-plan-team","https://open.bigmodel.cn/api/coding/paas/v4","GLM_TEAM_API_KEY","订阅","https://docs.bigmodel.cn/cn/coding-plan/quick-start","https://open.bigmodel.cn/api/anthropic"),
        new Site(2,"minimax-plan","MiniMax M Plan","订阅管理中的订阅 Key。虽与普通 API 地址相同，权益分开。","https://platform.minimax.cn/user-center/payment/token-plan","https://api.minimax.cn/v1","MINIMAX_PLAN_API_KEY","订阅","https://platform.minimaxi.com/docs/m-plan/quickstart","https://api.minimax.cn/anthropic"),
        new Site(2,"mimo-plan","MiMo Token Plan · 个人","个人版专属 tp- 开头密钥，使用中国区套餐地址。","https://mimo.mi.com/platform/token-plan","https://token-plan-cn.xiaomimimo.com/v1","MIMO_PLAN_API_KEY","订阅","https://mimo.mi.com/platform/docs/zh-CN/quick-start/first-api-call","https://token-plan-cn.xiaomimimo.com/anthropic"),
        new Site(2,"mimo-team","MiMo Token Plan · 团队","团队版专属 ttp- 开头密钥，勿与个人版混用。","https://mimo.mi.com/platform/token-plan?edition=TEAM","https://token-plan-cn.xiaomimimo.com/v1","MIMO_TEAM_API_KEY","订阅","https://mimo.mi.com/platform/docs/zh-CN/quick-start/first-api-call","https://token-plan-cn.xiaomimimo.com/anthropic"),
        new Site(2,"step-plan","阶跃星辰 Step Plan","订阅专用。提供 Anthropic 地址，其他协议请核对订阅页。","https://platform.stepfun.com/plan-usage","按 Step Plan 控制台核对协议与地址","STEP_PLAN_API_KEY","订阅","https://platform.stepfun.com/cookbook/claude-key-setup","https://api.stepfun.com/step_plan"),
        new Site(2,"qianfan-plan","千帆 Token Plan · 个人","在「我的订阅」中获取个人版专用 API Key。","https://console.bce.baidu.com/qianfan/","https://qianfan.baidubce.com/v2/tokenplan/personal","QIANFAN_TOKEN_PLAN_PERSONAL_API_KEY","订阅","https://cloud.baidu.com/doc/qianfan/s/jmrad57oj?tab=guide"),
        new Site(3,"wan","Wan · 通义万相","共用阿里云百炼普通 Key。选择同地域、同业务空间的密钥，调用万相原生接口。","https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key","按地域和业务空间选择万相原生接口","DASHSCOPE_API_KEY","生图 视频","https://help.aliyun.com/zh/model-studio/text-to-video-guide","","bailian","阿里云百炼"),
        new Site(3,"seedance","Seedance · 豆包视频生成","共用火山方舟普通 Key。先确认已开通目标视频模型，调用时选择相应模型或接入点。","https://console.volcengine.com/ark/region:cn-beijing/apiKey?apikey=%7B%7D","https://ark.cn-beijing.volces.com/api/v3/contents/generations/tasks","ARK_API_KEY","视频","https://docs.volcengine.com/docs/ark/video-generation-tutorial?lang=zh","","ark","火山方舟"),
        new Site(3,"xiaoyunque","小云雀 · 火山视觉","使用火山视觉签名接口时，共用云平台凭据中的 AK 和 SK。需单独开通小云雀服务。","https://console.volcengine.com/iam/keymanage","https://visual.volcengineapi.com","VOLCENGINE_ACCESS_KEY VOLCENGINE_SECRET_KEY","视频","https://docs.volcengine.com/docs/jimeng-ai/xiaoyunque-short-drama-agent-video-generation-seedance20720p?lang=zh","","iam","火山 AK/SK"),
        new Site(12,"speech","豆包语音","新版 default 项目用 X-Api-Key，另按接口指定资源 ID。","https://console.volcengine.com/speech/new/setting/apikeys?projectName=default","https://openspeech.bytedance.com","DOUBAO_SPEECH_API_KEY","转写 合成 音效","https://docs.volcengine.com/docs/doubao-voice/console-guidance?lang=zh"),
        new Site(3,"vidu","Vidu · 生数科技","只填原始 Key，调用时由程序按接口设置 Authorization。","https://platform.vidu.cn/","https://api.vidu.cn/ent/v2","VIDU_API_KEY","生图 视频","https://platform.vidu.cn/docs/text-to-video"),
        new Site(3,"kling","可灵 Kling · 国内直连","同一应用的两项凭据。需程序签发 JWT，走腾讯渠道无需再填。","https://app.klingai.com/cn/dev","按国内开发者控制台选择服务地址并签名","KLING_ACCESS_KEY KLING_SECRET_KEY","生图 视频","https://app.klingai.com/cn/dev"),
        new Site(12,"xfvoice","讯飞语音 · 签名方式","同一应用的三项凭据。听写与合成分别开通，按接口签名。","https://console.xfyun.cn/","按听写或在线语音合成的接口文档配置","XFYUN_APP_ID XFYUN_API_KEY XFYUN_API_SECRET","转写 合成","https://www.xfyun.cn/doc/tts/online_tts/API.html"),
        new Site(3,"libtv","LibTV","用 LibTV 的 Access Key。只需一个值，勿填其他平台的 AK/SK。","https://www.libtv.com/","https://im.liblib.tv","LIBTV_ACCESS_KEY","生图 视频","https://github.com/libtv-labs/libtv-skills"),
        new Site(3,"flova","Flova","设置 → Agent 密钥。变量供适配程序读取，已登录官方 CLI 可跳过。","https://www.flova.ai/zh-CN/","Flova Agent Key · CLI 不保证自动读取此变量","FLOVA_API_KEY","生图 视频","https://www.flova.ai/en/docs/account-billing/account-settings/"),
        new Site(3,"updream","Updream","设置 → updream cli，需账号已开放。仅填官方 CLI 的 API Key。","https://www.updream.cn/","Updream CLI · 使用官方默认服务地址","UPDREAM_API_KEY","生图 视频 音乐","https://www.bilibili.com/aka/cli/"),
        new Site(3,"workrally","腾讯 WorkRally","在「龙虾配置」申请 WorkRally API Key，供官方 CLI 读取。","https://workrally.qq.com/open-api","WorkRally CLI · 使用官方默认地址","WORKRALLY_API_KEY","生图 视频 音效 音乐","https://github.com/Tencent/workrally/blob/main/SKILL.md"),
        new Site(3,"oiioii","OiiOii","仅填 OiiOii CLI 的 API Key。使用浏览器授权的用户可跳过。","https://www.oiioii.ai/zh/","https://api.oiioii.ai","OIIOII_API_KEY","生图 视频","https://www.npmjs.com/package/@oiioii/cli"),
        new Site(3,"seko","Seko · 商汤","仅限已有 Seko 专用 API Key 的账号。未获开通时留空，不填日日新密钥。","https://seko.sensetime.com/explore","按已获授权的 Seko 创作工具配置","SEKO_API_KEY","视频","https://seko.sensetime.com/learn"),
        new Site(16,"heygen","HeyGen","填写 HeyGen 开发者平台的 API Key。使用远程 MCP 时可直接登录授权。","https://platform.heygen.com/api-keys","https://api.heygen.com/v3","HEYGEN_API_KEY","数字人 视频 合成","https://developers.heygen.com/docs/quick-start"),
        new Site(13,"meituhub","美图 MeituHub","美图开放平台新版密钥。请填写同一应用的两项，调用时由 CLI 或程序签名。","https://www.meituhub.com/zh-cn","https://openapi.meitu.com","MEITU_OPENAPI_ACCESS_KEY MEITU_OPENAPI_SECRET_KEY","生图 视频 音效","https://www.meituhub.com/zh-cn/docs?id=48"),
        new Site(13,"meitu","美图 AI · 云修等旧接口","仅限接口文档要求 api_key 和 api_secret 的已开通应用。新版 AK/SK 请填 MeituHub。","https://ai.meitu.com/","https://openapi.mtlab.meitu.com","MEITU_API_KEY MEITU_API_SECRET","修图","https://ai.meitu.com/doc/"),
        new Site(15,"designkit","美图设计室 · DesignKit","在设计室的 OpenClaw 页面申请 AK。此工具只需一项，填完整原值。","https://www.designkit.cn/openclaw","DesignKit Skills · 官方默认服务","DESIGNKIT_OPENCLAW_AK","生图 修图","https://github.com/meitu/designkit-skills"),
        new Site(14,"kaipai","开拍 · 视频精修","使用开拍开发者平台给同一应用签发的 AK 和 SK，供开拍工具读取。","https://www.kaipai.com/developers","开拍商业 API · 按官方工具配置","MT_AK MT_SK","视频剪辑 修图","https://github.com/meitu/kaipai-skill"),
        new Site(3,"higgsfield","Higgsfield","取同一份 API 凭据的 ID 和 Secret。若格式为 ID:Secret，按冒号分开填写。","https://console.higgsfield.ai/","https://api.higgsfield.ai","HF_API_KEY_ID HF_API_KEY_SECRET","生图 视频","https://docs.higgsfield.ai/docs/authentication"),
        new Site(3,"runway","Runway","在开发者平台选择项目，进入 API Keys 创建项目密钥。","https://dev.runwayml.com/","https://api.dev.runwayml.com/v1","RUNWAYML_API_SECRET","生图 视频","https://docs.dev.runwayml.com/guides/setup/"),
        new Site(16,"hifly","飞影数字人","从个人中心的「API 明细」获取 Token，仅填原值，不加 Bearer。","https://hifly.cc/intro/api.html","https://api.hifly.cc","HIFLY_API_TOKEN","数字人 视频 合成","https://api.hifly.cc/hifly.html"),
        new Site(3,"ltx","LTX · 视频生成 API","在 LTX Console 创建 API Key。LTX Studio 订阅与 API 单独计费。","https://console.ltx.io/","https://api.ltx.io/v2","LTX_API_KEY","视频","https://docs.ltx.io/authentication/"),
        new Site(4,"iam-key","火山引擎 IAM · API Key","在控制台「API Key」下创建时只填这一格。下方两格留空。","https://console.volcengine.com/iam/keymanage","https://ark.cn-beijing.volces.com/api/v3","VOLCENGINE_API_KEY","单独使用   ·   按授权调用方舟等服务","https://docs.volcengine.com/docs/iam/api-access-key-management?lang=zh"),
        new Site(4,"iam","火山引擎 IAM · Access Key","仅在控制台选择「Access Key」时填写同一对 AK 和 SK。SK 不能单用。","https://console.volcengine.com/iam/keymanage","按云产品和地域选择 SDK 服务地址","VOLCENGINE_ACCESS_KEY VOLCENGINE_SECRET_KEY","签名密钥对   ·   两项必填或全部留空","https://docs.volcengine.com/docs/iam/api-access-key-management?lang=zh"),
        new Site(6,"ticnote","TicNote","个人中心 → TicNote Key。按账号权限开通，变量供适配程序读取。","https://www.ticnote.cn/","TicNote API · 按官方工具配置","TICNOTE_API_KEY","录音 转写 笔记","https://www.ticnote.cn/zh/skill"),
        new Site(6,"getnote","得到大脑 · Get笔记","在开放平台创建应用。请填写同一个应用的 API Key 和 Client ID。","https://www.biji.com/openapi","https://openapi.biji.com/open/api/v1","GETNOTE_API_KEY GETNOTE_CLIENT_ID","笔记 知识库","https://doc.biji.com/docs/WLUjwn3noiPMBWkFOPkcTqcnn6e/"),
        new Site(6,"looki","Looki · 开发者 API","仅限已获 API 权限的账号。按所属地区核对服务地址。插件登录见上方连接指南。","https://web.looki.ai/api-keys","使用账号所属地区的官方 API 地址","LOOKI_API_KEY","记忆 记录","https://de.looki.ai/blogs/news/looki-for-codex"),
        new Site(1,"hf","Hugging Face","按所需模型仓库或推理范围创建细粒度访问令牌。","https://huggingface.co/settings/tokens","Hugging Face Hub / Inference","HF_TOKEN","访问令牌","https://huggingface.co/docs/hub/security-tokens"),
        new Site(1,"replicate","Replicate","填 API Token 原值，不加 Bearer 或 Token 前缀。","https://replicate.com/account/api-tokens","https://api.replicate.com/v1","REPLICATE_API_TOKEN","模型推理","https://replicate.com/docs/topics/security/api-tokens"),
        new Site(0,"xai","xAI · Grok","使用 xAI 开发者 API Key。请勿填写 X 账号的访问令牌。","https://console.x.ai/","原始变量 · 由调用程序配置接口","XAI_API_KEY","对话","https://console.x.ai/"),
        new Site(7,"anysearch","AnySearch","填写 AnySearch 控制台签发的密钥。","https://anysearch.com/console/api-keys","原始变量 · 由调用程序配置接口","ANYSEARCH_API_KEY","搜索","https://anysearch.com/console/api-keys"),
        new Site(7,"jina","Jina AI","Reader、Search 和向量检索按服务权限使用。","https://jina.ai/","原始变量 · 由调用程序配置接口","JINA_API_KEY","搜索 网页读取 向量检索","https://jina.ai/"),
        new Site(7,"serpapi","SerpApi","请使用 SerpApi 账户的密钥，与 Serper 分开保存。","https://serpapi.com/manage-api-key","原始变量 · 由调用程序配置接口","SERPAPI_API_KEY","搜索","https://serpapi.com/manage-api-key"),
        new Site(7,"serper","Serper","使用 serper.dev 签发的密钥。","https://serper.dev/","原始变量 · 由调用程序配置接口","SERPER_API_KEY","搜索","https://serper.dev/"),
        new Site(7,"sgai","ScrapeGraphAI","按网站和目标字段提取网页数据。","https://scrapegraphai.com/","原始变量 · 由调用程序配置接口","SGAI_API_KEY","网页读取 数据提取","https://scrapegraphai.com/"),
        new Site(8,"redfox","红狐 · RedFox","填写红狐 Hub 签发的 API Key。","https://redfox.hk/","原始变量 · 由调用程序配置接口","REDFOX_API_KEY","社媒数据 选题","https://redfox.hk/"),
        new Site(8,"rnote","Rnote · 小红书","用于小红书笔记、博主和投放数据。","https://rnote.dev/","原始变量 · 由调用程序配置接口","RNOTE_API_KEY","社媒数据 达人分析","https://rnote.dev/"),
        new Site(8,"scrapecreators","ScrapeCreators","填写 ScrapeCreators 开发者密钥。","https://scrapecreators.com/","原始变量 · 由调用程序配置接口","SCRAPECREATORS_API_KEY","社媒数据 跨平台","https://scrapecreators.com/"),
        new Site(8,"redya","红鸦 · Redya","使用红鸦 Skills 的密钥。原有 REDYA_BASE_URL 配置保持不变。","https://hy.ithinkai.cn/","原始变量 · 由调用程序配置接口","REDYA_API_KEY","社媒数据 小红书","https://hy.ithinkai.cn/"),
        new Site(6,"siyuan","思源笔记","在思源设置的鉴权页获取 API Token。按工作空间分组，实例地址由客户端配置。","","原始变量 · 由调用程序配置接口","SIYUAN_API_TOKEN","笔记 知识库",""),
        new Site(6,"ima","腾讯 ima","填写同一应用的 API Key 和 Client ID。","","原始变量 · 由调用程序配置接口","IMA_OPENAPI_APIKEY IMA_OPENAPI_CLIENTID","笔记 知识库",""),
        new Site(6,"lexiang","腾讯乐享","仅保存长期接口令牌。短期登录凭证不要填入。","","原始变量 · 由调用程序配置接口","LEXIANG_TOKEN","知识库",""),
        new Site(9,"jin10","金十数据","仅填写服务签发的单项 API Key。不同产品可分别新增一组。","","原始变量 · 由调用程序配置接口","JIN10_API_KEY","财经资讯 行情",""),
        new Site(9,"guosen","国信证券","仅填国信 API Key，勿填交易密码、资金账号或整段安装指令。","","原始变量 · 由调用程序配置接口","GUOSEN_API_KEY","证券 投研",""),
        new Site(9,"ths","同花顺","仅填对应产品的 API Key。可按产品分组，勿填交易密码或登录令牌。","","原始变量 · 由调用程序配置接口","THS_API_KEY","证券 投研",""),
        new Site(9,"yicai","第一财经｜新1线·知城","使用新一线知城的 MCP API Key，勿粘贴整段连接配置。","https://www.datayicai.com/reports/mcp","原始变量 · 由调用程序配置接口","YICAI_ZHICHENG_API_KEY","城市数据 研究报告","https://www.datayicai.com/reports/mcp"),
        new Site(9,"qcc","企查查","填写企查查 Agent API Key。","","原始变量 · 由调用程序配置接口","QCC_AGENT_API_KEY","企业数据 尽调",""),
        new Site(10,"wb-sales","WorkBuddy 销售宝典","只填销售宝典服务的长期密钥原值，不含 Bearer。变量由本助手定义。","","原始变量 · 由调用程序配置接口","WORKBUDDY_SALES_API_KEY","自有服务 销售",""),
        new Site(10,"wb-guide","WorkBuddy 实操手册","只填实操手册服务的长期密钥原值。与销售宝典分别保存。变量由本助手定义。","","原始变量 · 由调用程序配置接口","WORKBUDDY_GUIDE_API_KEY","自有服务 操作指南",""),
        new Site(11,"resend","Resend","使用 Resend 的 API Key。请勿填邮箱密码，通用 MAIL_API_KEY 单独管理。","https://resend.com/api-keys","原始变量 · 由调用程序配置接口","RESEND_API_KEY","邮件 发送","https://resend.com/api-keys"),
        new Site(11,"mail","邮件服务 · 通用","沿用已有 MAIL_API_KEY。若已将同一密钥存入 Resend，此处留空。","","原始变量 · 由调用程序配置接口","MAIL_API_KEY","邮件",""),
        new Site(11,"qweather","和风天气","填写同一账号的密钥和 API Host。仅填主机名，如 abc.xyz.qweatherapi.com，不含协议和路径。","https://console.qweather.com/","原始变量 · 由调用程序配置接口","QWEATHER_API_KEY QWEATHER_API_HOST","天气数据","https://console.qweather.com/"),
        new Site(12,"elevenlabs","ElevenLabs","用于语音合成、配音及音效。请填开发者 API Key。","https://elevenlabs.io/","原始变量 · 由调用程序配置接口","ELEVENLABS_API_KEY","视频剪辑 配音 合成 音效","https://elevenlabs.io/"),
        new Site(1,"fal","fal.ai","保留 FAL_KEY 完整原值，包括其中的冒号。可用于图像与视频生成或处理。","https://fal.ai/dashboard/keys","原始变量 · 由调用程序配置接口","FAL_KEY","视频剪辑 生图 视频","https://fal.ai/dashboard/keys"),
        new Site(14,"bibigpt","BibiGPT","填写开放 API Token 原值，勿加 Bearer 前缀。","https://bibigpt.co/","原始变量 · 由调用程序配置接口","BIBI_API_TOKEN","音视频理解 转写 摘要","https://bibigpt.co/"),
        new Site(12,"pyannote","pyannoteAI","填写云端 pyannoteAI API Key。本地模型下载使用的 Hugging Face Token 请另存。","https://www.pyannote.ai/","原始变量 · 由调用程序配置接口","PYANNOTE_API_KEY","说话人分离 语音分析","https://www.pyannote.ai/"),
        new Site(12,"fish","Fish Audio","使用 Fish Audio 的 API Key。CLI 也可登录授权。","https://docs.fish.audio/cli/authentication","原始变量 · 由调用程序配置接口","FISH_API_KEY","视频剪辑 合成 配音","https://docs.fish.audio/cli/authentication"),
        new Site(12,"cartesia","Cartesia","用于实时语音及旁白合成。","https://docs.cartesia.ai/integrations/pipecat","原始变量 · 由调用程序配置接口","CARTESIA_API_KEY","视频剪辑 合成 实时语音","https://docs.cartesia.ai/integrations/pipecat"),
        new Site(12,"deepgram","Deepgram","用于视频字幕、语音识别和语音合成。","https://developers.deepgram.com/guides/fundamentals/make-your-first-api-request","原始变量 · 由调用程序配置接口","DEEPGRAM_API_KEY","视频剪辑 转写 合成","https://developers.deepgram.com/guides/fundamentals/make-your-first-api-request"),
        new Site(3,"luma","Luma · Dream Machine","使用开发者平台的密钥，网页订阅与 API 权限分开核对。","https://docs.lumalabs.ai/docs/python-video-generation","原始变量 · 由调用程序配置接口","LUMAAI_API_KEY","视频 生图","https://docs.lumalabs.ai/docs/python-video-generation"),
        new Site(13,"bfl","Black Forest Labs · FLUX","使用 BFL 开发者应用的密钥。","https://docs.bfl.ai/flux_2/flux2_image_editing","原始变量 · 由调用程序配置接口","BFL_API_KEY","生图 修图","https://docs.bfl.ai/flux_2/flux2_image_editing"),
        new Site(14,"shotstack","Shotstack","沙盒和正式环境分组保存。请勿混用两种环境。","https://shotstack.io/docs/guide/getting-started/request-api-keys/","原始变量 · 由调用程序配置接口","SHOTSTACK_API_KEY","视频剪辑 时间线 渲染","https://shotstack.io/docs/guide/getting-started/request-api-keys/"),
        new Site(14,"creatomate","Creatomate","按项目保存密钥，用于模板化视频生成与批量渲染。","https://creatomate.com/docs/api/reference/introduction","原始变量 · 由调用程序配置接口","CREATOMATE_API_KEY","视频剪辑 模板 批量渲染","https://creatomate.com/docs/api/reference/introduction"),
        new Site(3,"jimeng","即梦 AI · 火山视觉","调用火山视觉签名接口时，复用云平台凭据的 AK 和 SK。具体服务需单独开通。","https://docs.volcengine.com/docs/JimengAI/QuickStart?lang=zh","原始变量 · 由调用程序配置接口","VOLCENGINE_ACCESS_KEY VOLCENGINE_SECRET_KEY","生图 视频","https://docs.volcengine.com/docs/JimengAI/QuickStart?lang=zh","","iam","火山 AK/SK"),
        new Site(3,"hailuo","海螺 AI · MiniMax","按量接口复用 MiniMax 开放平台密钥。网页订阅及编程套餐须另行核对。","https://platform.minimaxi.com/","原始变量 · 由调用程序配置接口","MINIMAX_API_KEY","视频","https://platform.minimaxi.com/","","minimax","MiniMax"),
        new Site(8,"lingzao","灵造 AI","使用灵造开放平台密钥，用于创作者公开内容研究。","https://ai-mix.chuhaibang.com/open-api/skill","原始变量 · 由调用程序配置接口","LINGZAO_API_KEY","社媒数据 选题","https://ai-mix.chuhaibang.com/open-api/skill"),
        new Site(0,"openai","OpenAI · GPT","填写 OpenAI API 项目密钥。ChatGPT 订阅和 API 用量独立，请勿填登录凭证。","https://platform.openai.com/api-keys","https://api.openai.com/v1","OPENAI_API_KEY","对话 生图 语音","https://developers.openai.com/api/docs/quickstart"),
        new Site(0,"claude","Anthropic · Claude","填写 Claude Console 的 API Key。Claude Code 订阅登录请看 Coding Plan。","https://platform.claude.com/settings/keys","原始变量 · 由调用程序配置接口","ANTHROPIC_API_KEY","对话 编程","https://platform.claude.com/docs/en/api/getting-started","https://api.anthropic.com"),
        new Site(0,"gemini","Google · Gemini","使用 Google AI Studio 签发的 Gemini API Key。留意同名项目与 GOOGLE_API_KEY 配置优先级。","https://aistudio.google.com/apikey","https://generativelanguage.googleapis.com/v1beta/openai/","GEMINI_API_KEY","对话 生图 视频 语音","https://ai.google.dev/gemini-api/docs/api-key"),
        new Site(0,"mistral","Mistral AI","使用 Mistral Studio 中对应工作区的 API Key。","https://console.mistral.ai/","https://api.mistral.ai/v1","MISTRAL_API_KEY","对话 编程","https://docs.mistral.ai/getting-started/quickstarts/studio/activate-and-generate-api-key"),
        new Site(1,"openrouter","OpenRouter","按应用创建路由密钥。核对上游模型、数据策略与用量限制。","https://openrouter.ai/settings/keys","https://openrouter.ai/api/v1","OPENROUTER_API_KEY","模型路由 对话","https://openrouter.ai/docs/api/reference/authentication"),
        new Site(1,"groq","GroqCloud","GroqCloud 的开发者密钥，与 xAI 的 Grok 分开。","https://console.groq.com/keys","https://api.groq.com/openai/v1","GROQ_API_KEY","推理 对话","https://console.groq.com/docs/quickstart"),
        new Site(1,"vercel-ai","Vercel AI Gateway","使用 AI Gateway 的密钥，团队授权与部署令牌另行处理。","https://vercel.com/ai-gateway","原始变量 · 由调用程序配置接口","AI_GATEWAY_API_KEY","模型路由 推理","https://vercel.com/docs/ai-gateway/getting-started"),
        new Site(13,"stability","Stability AI","使用 Stability AI 开发者平台 API Key。","https://platform.stability.ai/account/keys","原始变量 · 由调用程序配置接口","STABILITY_API_KEY","生图 修图","https://platform.stability.ai/docs/getting-started"),
        new Site(13,"ideogram","Ideogram","填开发者 API Key。MCP 可使用工作区账号授权。","https://ideogram.ai/","原始变量 · 由调用程序配置接口","IDEOGRAM_API_KEY","生图 排版","https://developer.ideogram.ai/ideogram-api/authentication"),
        new Site(13,"gpt-image","OpenAI · GPT Image","通过 OpenAI API 调用图像模型，共用已有项目密钥。","https://platform.openai.com/api-keys","原始变量 · 由调用程序配置接口","OPENAI_API_KEY","生图 修图","https://developers.openai.com/api/docs/guides/image-generation","","openai","OpenAI"),
        new Site(13,"gemini-image","Gemini 图片 · Nano Banana","通过 Gemini API 使用图像模型。请核对项目权限和地区。","https://aistudio.google.com/apikey","原始变量 · 由调用程序配置接口","GEMINI_API_KEY","生图 修图","https://ai.google.dev/gemini-api/docs/image-generation","","gemini","Gemini"),
        new Site(3,"veo","Google · Veo","通过 Gemini API 使用 Veo 时共用 AI Studio 密钥，按项目核对模型权限。","https://aistudio.google.com/apikey","原始变量 · 由调用程序配置接口","GEMINI_API_KEY","视频","https://ai.google.dev/gemini-api/docs/video","","gemini","Gemini"),
        new Site(12,"openai-audio","OpenAI · 音频","语音转文字和文字转语音共用 OpenAI 项目密钥。","https://platform.openai.com/api-keys","原始变量 · 由调用程序配置接口","OPENAI_API_KEY","转写 合成","https://developers.openai.com/api/docs/guides/audio","","openai","OpenAI"),
        new Site(12,"gemini-tts","Gemini · 语音合成","使用支持语音输出的 Gemini 模型，共用 AI Studio 密钥。","https://aistudio.google.com/apikey","原始变量 · 由调用程序配置接口","GEMINI_API_KEY","合成 配音","https://ai.google.dev/gemini-api/docs/speech-generation","","gemini","Gemini"),
        new Site(12,"assembly","AssemblyAI","使用对应项目的 API Key。先核对录音处理和数据区域设置。","https://www.assemblyai.com/dashboard/","原始变量 · 由调用程序配置接口","ASSEMBLYAI_API_KEY","转写 语音分析","https://www.assemblyai.com/docs/pre-recorded-audio/getting-started/transcribe-an-audio-file"),
        new Site(14,"volc-vod","火山引擎 · 视频点播云剪辑","复用有点播权限的火山引擎 AK 和 SK。空间、剪辑权限及费用单独核对。","https://console.volcengine.com/iam/keymanage","原始变量 · 由调用程序配置接口","VOLCENGINE_ACCESS_KEY VOLCENGINE_SECRET_KEY","剪辑 渲染","https://docs.volcengine.com/docs/video-on-demand/vod-mcp-integration-guide?lang=en","","iam","火山 AK/SK"),
        new Site(15,"figma","Figma","REST API 使用个人访问令牌。只授予所需范围，按到期时间更新。","https://www.figma.com/","原始变量 · 由调用程序配置接口","FIGMA_ACCESS_TOKEN","界面设计 设计稿","https://developers.figma.com/docs/rest-api/authentication/"),
        new Site(15,"removebg","remove.bg","用于商品图和设计素材去背景。使用 remove.bg 签发的 API Key。","https://www.remove.bg/dashboard#api-key","原始变量 · 由调用程序配置接口","REMOVE_BG_API_KEY","抠图 去背景","https://www.remove.bg/api"),
        new Site(4,"aliyun","阿里云 · RAM","只使用授权范围明确的 RAM 用户凭据。请勿填写主账号密钥、STS 或百炼 API Key。","https://ram.console.aliyun.com/","原始变量 · 由调用程序配置接口","ALIBABA_CLOUD_ACCESS_KEY_ID ALIBABA_CLOUD_ACCESS_KEY_SECRET","云资源管理","https://help.aliyun.com/zh/ram/use-cases/best-practices-for-using-access-credentials-to-access-alibaba-cloud-openapi"),
        new Site(4,"tencentcloud","腾讯云 · CAM","使用同一子账号的 SecretId 和 SecretKey。与 TokenHub API Key 分开。","https://console.cloud.tencent.com/cam/capi","原始变量 · 由调用程序配置接口","TENCENTCLOUD_SECRET_ID TENCENTCLOUD_SECRET_KEY","云资源管理","https://cloud.tencent.com/document/sdk/python"),
        new Site(6,"notion","Notion","使用开发者集成的长期访问令牌，按需授权页面。MCP 可通过网页登录。","https://www.notion.so/my-integrations","原始变量 · 由调用程序配置接口","NOTION_API_KEY","文档 知识库","https://developers.notion.com/guides/notion-api/quick-start"),
        new Site(6,"feishu","飞书 · 开放平台","填写同一自建应用的 App ID 与 App Secret，不保存需要刷新的访问令牌。","https://open.feishu.cn/app","原始变量 · 由调用程序配置接口","FEISHU_APP_ID FEISHU_APP_SECRET","文档 多维表格 协作","https://open.feishu.cn/document/server-docs/api-call-guide/calling-process/get-access-token?lang=zh-CN"),
        new Site(7,"tavily","Tavily","使用 Tavily 开发者密钥进行网页搜索、提取和研究。","https://app.tavily.com/","原始变量 · 由调用程序配置接口","TAVILY_API_KEY","搜索 网页读取","https://docs.tavily.com/documentation/quickstart"),
        new Site(7,"exa","Exa","填 Exa API 密钥，供语义搜索和网页内容提取使用。","https://dashboard.exa.ai/","原始变量 · 由调用程序配置接口","EXA_API_KEY","搜索 语义检索","https://docs.exa.ai/reference/getting-started"),
        new Site(7,"firecrawl","Firecrawl","使用 Firecrawl 的 API Key，批量采集前核对可用额度。","https://www.firecrawl.dev/app/api-keys","原始变量 · 由调用程序配置接口","FIRECRAWL_API_KEY","网页读取 数据提取","https://docs.firecrawl.dev/introduction"),
        new Site(7,"brave","Brave Search","使用 Brave Search API 订阅的密钥。","https://api-dashboard.search.brave.com/","原始变量 · 由调用程序配置接口","BRAVE_API_KEY","搜索","https://api-dashboard.search.brave.com/app/documentation/web-search/get-started"),
        new Site(7,"perplexity","Perplexity","使用开发者 API 密钥，网页会员账号单独登录。","https://www.perplexity.ai/account/api/keys","原始变量 · 由调用程序配置接口","PERPLEXITY_API_KEY","搜索 联网问答","https://docs.perplexity.ai/docs/agent-api/quickstart"),
        new Site(8,"apify","Apify","使用个人或限定权限的 API Token。按任务核对所选 Actor 的数据权限。","https://console.apify.com/settings/integrations","原始变量 · 由调用程序配置接口","APIFY_TOKEN","社媒数据 网页采集","https://docs.apify.com/platform/integrations/api"),
        new Site(8,"youtube","YouTube Data API","填写启用了 YouTube Data API 的项目密钥。私有数据和写入需另行 OAuth 授权。","https://console.cloud.google.com/apis/credentials","原始变量 · 由调用程序配置接口","YOUTUBE_API_KEY","公开视频 频道数据","https://developers.google.com/youtube/registering_an_application"),
        new Site(9,"tushare","Tushare Pro","使用 Tushare Pro 账号的接口令牌，按积分和权限调用。","https://tushare.pro/user/token","原始变量 · 由调用程序配置接口","TUSHARE_TOKEN","证券 行情","https://tushare.pro/document/1?doc_id=39"),
        new Site(9,"alphavantage","Alpha Vantage","使用 Alpha Vantage 开发者密钥。不同数据源可能需要单独权限。","https://www.alphavantage.co/support/#api-key","原始变量 · 由调用程序配置接口","ALPHAVANTAGE_API_KEY","证券 行情","https://www.alphavantage.co/documentation/"),
        new Site(11,"sendgrid","Twilio SendGrid","仅授予必需的邮件接口权限。保存不会发送测试邮件。","https://app.sendgrid.com/settings/api_keys","原始变量 · 由调用程序配置接口","SENDGRID_API_KEY","邮件 发送","https://www.twilio.com/docs/sendgrid/ui/account-and-settings/api-keys"),
        new Site(11,"openweather","OpenWeather","使用 OpenWeather 的 API Key。与和风天气的专属地址分开。","https://home.openweathermap.org/api_keys","原始变量 · 由调用程序配置接口","OPENWEATHER_API_KEY","天气数据","https://openweathermap.org/appid"),
        new Site(16,"shanjian","闪剪 AI","在闪剪 AI 开放平台的「API 密钥」中创建。只填写密钥原值，不含 Bearer 前缀。","https://dev.shanjian.tv/","原始变量 · 闪剪 AI 开放平台","SHANJIAN_API_KEY","数字人 口播 剪辑","https://openapi-doc.shanjian.tv/7289369m0"),
        new Site(16,"chanjing","蝉镜 AI","填写同一应用的开放接口 ID 和密钥（secret_key）。不要填写临时 AccessToken。","https://www.chanjing.cc/platform/api_keys","https://open-api.chanjing.cc","CHANJING_APP_ID CHANJING_APP_SECRET","数字人 口播 合成","https://doc.chanjing.cc/api/get-access-token.html"),
        new Site(5,"token","自定义 API Key / Token","填写名称和密钥，保存后下方会出现新的空白行。若程序指定了变量名，例如 VIDEO_API_KEY，请在右侧填写。","","由调用程序指定可信地址","CLOUDKEY_TOKEN","长期凭据","")
    };
    public string Label(int i) {
        switch(Id){
            case "aliyun":return i==0?"AccessKey ID":"AccessKey Secret";
            case "tencentcloud":return i==0?"SecretId":"SecretKey";
            case "chanjing":return i==0?"App ID":"Secret Key";
            case "feishu":return i==0?"App ID":"App Secret";
            case "figma":return "个人访问令牌（PAT）";
            case "tushare":case "apify":case "notion":return "API Token";
            case "iam-key":return "IAM API Key · 单独填写，无需 AK / SK";
            case "libtv":return "LibTV Access Key";
            case "flova":return "Agent API Key";
            case "ima":return i==0?"API Key":"Client ID";
            case "qweather":return i==0?"API Key":"API Host";
            case "lexiang":case "siyuan":case "bibigpt":return "API Token";
            case "token":return "API Key / Token（隐藏输入）";
            case "hf":case "replicate":return "API Token";
            case "iam":return i==0?"AK · Access Key ID":"SK · Secret Access Key";
            case "getnote":return i==0?"API Key":"Client ID";
            case "higgsfield":return i==0?"Key ID":"Key Secret";
            case "meitu":return i==0?"api_key":"api_secret";
            case "hifly":return "API Token";
            case "designkit":return "API Key（AK）";
            case "kaipai":return i==0?"AK · MT_AK":"SK · MT_SK";
            case "meituhub":case "kling":return i==0?"Access Key":"Secret Key";
            case "xfvoice":return new[]{"APPID","APIKey","APISecret"}[i];
            case "spark":return "HTTP  ·  APIPassword";
            case "modelscope":return "访问令牌（Access Token）";
        }
        return Group==2?"订阅专用 Key":"API Key";
    }
    public static bool Reserved(string name){
        return name!=""&&name!="CLOUDKEY_TOKEN"&&List.Any(s=>s.Vars.Contains(name));
    }
    internal static bool ValidHost(string host){
        return host.Length<=253 && host.EndsWith(".qweatherapi.com",StringComparison.OrdinalIgnoreCase)
           && Uri.CheckHostName(host)==UriHostNameType.Dns
           && System.Text.RegularExpressions.Regex.IsMatch(host,@"\A[a-zA-Z0-9.-]+\z");
    }
    public bool Mismatch(string v) {
        if(Id=="mimo")return v.StartsWith("tp-")||v.StartsWith("ttp-");
        if(Id=="mimo-plan")return v.StartsWith("ttp-")||v.StartsWith("sk-");
        if(Id=="mimo-team")return v.StartsWith("tp-")||v.StartsWith("sk-");
        if(Id=="bailian"||Id=="tokenhub")return v.StartsWith("sk-sp-")||v.StartsWith("sk-tp-");
        if(Id=="tokenhub-plan")return v.StartsWith("sk-sp-");
        if(Id=="tokenhub-code")return v.StartsWith("sk-tp-");
        return false;
    }
}
internal static class Vault {
#if OFFLINE_TEST
    internal static readonly string ParentRoot=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"sample-store");
#else
    internal static readonly string ParentRoot=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CloudKeyDesk");
#endif
    internal static readonly string Root=Path.Combine(ParentRoot,"Data");
    internal static string LegacyFile {get{return Path.Combine(ParentRoot,"keys.v1.dpapi");}}
    internal static string FileName {get{return Path.Combine(Root,"keys.v1.dpapi");}}
    internal static string Runner {get{return Path.Combine(ParentRoot,"bin","ckrun.exe");}}
    static readonly byte[] Entropy=Encoding.UTF8.GetBytes("CloudKeyDesk.v1");
    internal static readonly string[] Names=Site.List.SelectMany(s=>s.Vars).Distinct().ToArray();
    internal static bool Valid(string v,string field="") {
        if(field.Split('@')[0]=="CHANJING_APP_ID"&&v.Length<8)
            return System.Text.RegularExpressions.Regex.IsMatch(v,@"\A[A-Za-z0-9_-]+\z");
        return v.Length>=8 && v.Length<=4096 && v.All(c=>c>32 && c<127 && "*\"'<>,;".IndexOf(c)<0)
          && !v.Contains("://") && !v.Contains("...") && !v.StartsWith("Bearer",StringComparison.OrdinalIgnoreCase)
          && !Names.Any(n=>v.StartsWith(n+"=",StringComparison.OrdinalIgnoreCase));
    }
    // A client may have several active keys. Only its identifier may repeat.
    internal static bool Identifier(string key){var name=key.Split('@')[0];return name=="IMA_OPENAPI_CLIENTID"||name=="CHANJING_APP_ID";}
    internal static string[] DuplicateFields(Dictionary<string,string> a){
        return a.Where(p=>!p.Key.StartsWith("#",StringComparison.Ordinal)).Where(p=>p.Key.Split('@')[0]!="QWEATHER_API_HOST").GroupBy(p=>p.Value).Where(g=>g.Count()>1&&!(g.All(p=>Identifier(p.Key))&&g.Select(p=>p.Key.Split('@')[0]).Distinct().Count()==1)&&!(g.Count()==2&&g.All(p=>p.Key=="ZHIPUAI_API_KEY"||p.Key=="GLM_CODING_API_KEY"))).SelectMany(g=>g.Select(p=>p.Key)).ToArray();
    }
    internal static bool Duplicates(Dictionary<string,string> a){return DuplicateFields(a).Length!=0;}
    internal static void Check(Dictionary<string,string> a) {
        if(a.Count>1024||a.Any(p=>!p.Key.StartsWith("#",StringComparison.Ordinal)&&!Valid(p.Value,p.Key))||Duplicates(a))throw new InvalidDataException();
        if(a.Any(p=>p.Key.Split('@')[0]=="QWEATHER_API_HOST"&&!Site.ValidHost(p.Value)))throw new InvalidDataException();
        var rows=Site.Stored(a.Keys);
        int meta=0;
        foreach(var row in rows.Where(s=>s.Id=="token"&&a.ContainsKey(s.MetaKey))){row.Bound(a);meta++;}
        if(rows.Any(s=>!s.Vars.All(a.ContainsKey))||rows.Sum(s=>s.Vars.Length)+meta!=a.Count)throw new InvalidDataException();
    }
    // v1 denotes the vault format, not the application version.
    internal static string ReadPath(){
        foreach(string path in new[]{FileName,Path.Combine(ParentRoot,"2.5.1","keys.v1.dpapi"),Path.Combine(ParentRoot,"2.5","keys.v1.dpapi"),LegacyFile}){
            try{File.GetAttributes(path);return path;}
            catch(FileNotFoundException){}
            catch(DirectoryNotFoundException){}
        }
        return null;
    }
    internal static Dictionary<string,string> Read(){
        var path=ReadPath();
        return path==null?new Dictionary<string,string>():Unpack(File.ReadAllBytes(path));
    }
    internal static bool AdoptLegacy(){
        string source=ReadPath();
        if(source==null||source==FileName)return false;
        // Copy only validated ciphertext. Never replace a pre-existing stable vault.
        var data=File.ReadAllBytes(source);Unpack(data).Clear();
        Directory.CreateDirectory(Root);
        string stage=Path.Combine(Root,Guid.NewGuid().ToString("N")+".tmp");
        try{
            File.WriteAllBytes(stage,data);
            if(!data.SequenceEqual(File.ReadAllBytes(stage))||!data.SequenceEqual(File.ReadAllBytes(source))||ReadPath()!=source)throw new IOException();
            File.Move(stage,FileName);
            if(!data.SequenceEqual(File.ReadAllBytes(FileName)))throw new IOException();
            return true;
        }finally{if(File.Exists(stage))File.Delete(stage);}
    }
    static Dictionary<string,string> Unpack(byte[] b) {
        byte[] data=ProtectedData.Unprotect(b,Entropy,DataProtectionScope.CurrentUser);
        try{return Decode(data);}finally{Array.Clear(data,0,data.Length);}
    }
    internal static Dictionary<string,string> Decode(byte[] data) {
        var a=new Dictionary<string,string>();
            using(var reader=new BinaryReader(new MemoryStream(data))) {
                if(reader.ReadString()!="CKD1")throw new InvalidDataException();
                int n=reader.ReadInt32();if(n<0 || n>1024)throw new InvalidDataException();
                for(int i=0;i<n;i++)a.Add(reader.ReadString(),reader.ReadString());
                if(reader.BaseStream.Position!=reader.BaseStream.Length)throw new InvalidDataException();
                Check(a);return a;
            }
    }
    internal static byte[] Encode(Dictionary<string,string> a) {
        Check(a);
        using(var stream=new MemoryStream())using(var writer=new BinaryWriter(stream)) {
            writer.Write("CKD1");writer.Write(a.Count);
            foreach(var p in a){writer.Write(p.Key);writer.Write(p.Value);}
            writer.Flush();
            try{return stream.ToArray();}
            finally {Array.Clear(stream.GetBuffer(),0,(int)stream.Length);}
        }
    }
    // Transient sharing failures must never lead to deleting the working vault.
    static void CommitStage(string stage,byte[] encoded){
        if(!File.Exists(FileName)){File.Move(stage,FileName);return;}
        var before=File.ReadAllBytes(FileName);
        for(int n=0;;n++){
            try{File.Replace(stage,FileName,null);return;}
            catch(IOException error){
                int code=error.HResult & 0xffff;
                if(n>=6||(code!=1175&&code!=32&&code!=33))throw;
                System.Threading.Thread.Sleep(12<<n);
                if(!File.Exists(stage)||!File.Exists(FileName)||
                    !before.SequenceEqual(File.ReadAllBytes(FileName))||
                    !encoded.SequenceEqual(File.ReadAllBytes(stage)))throw;
            }
        }
    }
    internal static void Write(Dictionary<string,string> a) {
        byte[] body=Encode(a),enc;
        try{enc=ProtectedData.Protect(body,Entropy,DataProtectionScope.CurrentUser);}
        finally{Array.Clear(body,0,body.Length);}
        Directory.CreateDirectory(Root);
        string stage=Path.Combine(Root,Guid.NewGuid().ToString("N")+".tmp");
        try {
            File.WriteAllBytes(stage,enc);
            var check=Unpack(File.ReadAllBytes(stage));
            if(check.Count!=a.Count || a.Any(k=>check[k.Key]!=k.Value))throw new IOException();
            CommitStage(stage,enc);
        } finally{if(File.Exists(stage))File.Delete(stage);}
    }
    internal static string Quote(string s){
        var b=new StringBuilder("\""); int slashes=0;
        foreach(char c in s) {
            if(c=='\\'){slashes++;continue;}
            if(c=='"'){b.Append('\\',slashes*2+1);}else b.Append('\\',slashes);
            b.Append(c);slashes=0;
        }
        return b.Append('\\',slashes*2).Append('"').ToString();
    }
    internal static Process Start(Site[] sites,string exe,string[] args,Dictionary<string,string> values,string mode="native") {
        sites=sites.Select(s=>s.Bound(values)).ToArray();
        if(sites.Length==0 || Site.Conflict(sites) || sites.Any(s=>!s.Vars.All(values.ContainsKey)))throw new InvalidDataException();
        if(!Path.IsPathRooted(exe)){
            if(Path.GetFileName(exe)!=exe)exe=Path.GetFullPath(exe);
            else{
                if(!Path.HasExtension(exe))exe+=".exe";
                string resolved=null;
                foreach(var part in (Environment.GetEnvironmentVariable("PATH")??"").Split(';')){
                    string dir=part.Trim().Trim('"');
                    if(dir.Length<3 || dir[1]!=':' || dir[2]!='\\')continue;
                    string f=Path.Combine(dir,exe);
                    if(File.Exists(f)){resolved=f;break;}
                }
                if(resolved==null)throw new FileNotFoundException();exe=resolved;
            }
        }
        exe=Path.GetFullPath(exe);
        if(!exe.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)||exe.StartsWith(@"\\")||!File.Exists(exe))throw new IOException();
        var info=new ProcessStartInfo(exe,String.Join(" ",args.Select(Quote))){UseShellExecute=false};
        foreach(var k in Names)info.EnvironmentVariables.Remove(k);
        foreach(var row in Site.Stored(values.Keys).Where(x=>x.Id=="token")){info.EnvironmentVariables.Remove(row.Fallback);info.EnvironmentVariables.Remove(row.Bound(values).EnvNames[0]);}
        foreach(var s in Site.List)info.EnvironmentVariables.Remove(s.BaseVar);
        if(mode=="native"){
            foreach(var s in sites){
                // Avoid redirecting newly selected first-party keys to inherited alternate providers.
                if(s.EnvNames.Contains("OPENAI_API_KEY")){
                    foreach(string k in new[]{"OPENAI_API_BASE","OPENAI_ORG_ID","OPENAI_PROJECT_ID"})info.EnvironmentVariables.Remove(k);
                    info.EnvironmentVariables["OPENAI_BASE_URL"]="https://api.openai.com/v1";
                }
                if(s.Id=="claude"){
                    info.EnvironmentVariables.Remove("ANTHROPIC_AUTH_TOKEN");
                    info.EnvironmentVariables["ANTHROPIC_BASE_URL"]="https://api.anthropic.com";
                }
                if(s.EnvNames.Contains("GEMINI_API_KEY"))info.EnvironmentVariables.Remove("GOOGLE_API_KEY");
                if(s.Id=="aliyun")info.EnvironmentVariables.Remove("ALIBABA_CLOUD_SECURITY_TOKEN");
                if(s.Id=="tencentcloud")info.EnvironmentVariables.Remove("TENCENTCLOUD_SESSION_TOKEN");
                var env=s.EnvNames;
                for(int i=0;i<s.Vars.Length;i++)info.EnvironmentVariables[env[i]]=values[s.Vars[i]];
                if(s.OpenAI)info.EnvironmentVariables[s.BaseVar]=s.Endpoint;
            }
        }else{
            if(sites.Length!=1)throw new InvalidDataException();
            var s=sites[0];var key=values[s.Vars[0]];
            foreach(string k in new[]{"OPENAI_API_KEY","OPENAI_BASE_URL","OPENAI_API_BASE","OPENAI_ORG_ID","OPENAI_PROJECT_ID","ANTHROPIC_BASE_URL","ANTHROPIC_API_KEY","ANTHROPIC_AUTH_TOKEN"})info.EnvironmentVariables.Remove(k);
            if(mode=="openai"&&s.OpenAI){
                info.EnvironmentVariables["OPENAI_API_KEY"]=key;
                info.EnvironmentVariables["OPENAI_BASE_URL"]=s.Endpoint;
            }else if(mode=="anthropic"&&s.Anth!=""){
                info.EnvironmentVariables["ANTHROPIC_BASE_URL"]=s.Anth;
                info.EnvironmentVariables[s.Id=="claude"?"ANTHROPIC_API_KEY":"ANTHROPIC_AUTH_TOKEN"]=key;
            }else throw new InvalidDataException();
        }
        return Process.Start(info);
    }
}
