# 本机 API 密钥助手 2.6.3 · 完整分类表

17 个分类包含 117 个独立预设、12 个共用密钥入口和 1 个自定义入口。另有 74 个 MCP 条目，其中 69 个提供 API 配置入口。插件和网站另列。

主界面只有一排可换行的分类按钮。按用途找平台，在卡片内查看实际需要的凭据。第 13 项魔搭只出现在「模型平台」，用 [魔搭访问令牌](https://modelscope.cn/my/myaccesstoken) 作为推理 API 的凭据。

## API 与凭据速查

| 分类 | 入口 | 平台与服务 |
|---|---:|---|
| 模型与 MaaS | 16 | 阿里云百炼 · 通义、字节 · 火山方舟、腾讯云 TokenHub · 混元、Kimi 月之暗面、DeepSeek、智谱 GLM、MiniMax、小米 MiMo、阶跃星辰 StepFun、百度千帆 · 文心、讯飞星火 · HTTP、xAI · Grok、OpenAI · GPT、Anthropic · Claude、Google · Gemini、Mistral AI |
| 模型平台 | 8 | 硅基流动 SiliconFlow、魔搭 ModelScope、Hugging Face、Replicate、fal.ai、OpenRouter、GroqCloud、Vercel AI Gateway |
| Coding Plan | 15 | 阿里百炼 Coding Plan、阿里百炼 Token Plan · 个人、阿里百炼 Token Plan · 团队、字节方舟 Coding · 个人、字节方舟 Agent Plan、腾讯 Token Plan、腾讯 Coding Plan、Kimi Code、GLM Coding · 个人、GLM Coding · 团队、MiniMax M Plan、MiMo Token Plan · 个人、MiMo Token Plan · 团队、阶跃星辰 Step Plan、千帆 Token Plan · 个人 |
| 图片 | 7 | 美图 MeituHub、美图 AI · 云修等旧接口、Black Forest Labs · FLUX、Stability AI、Ideogram、OpenAI · GPT Image、Gemini 图片 · Nano Banana |
| 视频 | 18 | Wan · 通义万相、Seedance · 豆包视频生成、小云雀 · 火山视觉、Vidu · 生数科技、可灵 Kling · 国内直连、LibTV、Flova、Updream、腾讯 WorkRally、OiiOii、Seko · 商汤、Higgsfield、Runway、LTX · 视频生成 API、Luma · Dream Machine、即梦 AI · 火山视觉、海螺 AI · MiniMax、Google · Veo |
| 数字人 | 4 | HeyGen、飞影数字人、闪剪 AI、蝉镜 AI |
| 语音 | 10 | 豆包语音、讯飞语音 · 签名方式、ElevenLabs、pyannoteAI、Fish Audio、Cartesia、Deepgram、OpenAI · 音频、Gemini · 语音合成、AssemblyAI |
| 剪辑 | 5 | 开拍 · 视频精修、BibiGPT、Shotstack、Creatomate、火山引擎 · 视频点播云剪辑 |
| 设计 | 3 | 美图设计室 · DesignKit、Figma、remove.bg |
| 云平台凭据 | 4 | 火山引擎 IAM · API Key、火山引擎 IAM · Access Key、阿里云 · RAM、腾讯云 · CAM |
| 笔记与知识库 | 8 | TicNote、得到大脑 · Get笔记、Looki · 开发者 API、思源笔记、腾讯 ima、腾讯乐享、Notion、飞书 · 开放平台 |
| 搜索与网页 | 10 | AnySearch、Jina AI、SerpApi、Serper、ScrapeGraphAI、Tavily、Exa、Firecrawl、Brave Search、Perplexity |
| 社媒数据 | 7 | 红狐 · RedFox、Rnote · 小红书、ScrapeCreators、红鸦 · Redya、灵造 AI、Apify、YouTube Data API |
| 金融与企业 | 7 | 金十数据、国信证券、同花顺、第一财经｜新1线·知城、企查查、Tushare Pro、Alpha Vantage |
| WorkBuddy | 2 | WorkBuddy 销售宝典、WorkBuddy 实操手册 |
| 邮件与天气 | 5 | Resend、邮件服务 · 通用、和风天气、Twilio SendGrid、OpenWeather |
| 自定义 | 1 | 自定义 API Key / Token |

## 共用凭据

| 入口 | 在哪里配置 | 使用条件 |
|---|---|---|
| 字节方舟 Coding · 个人 | 字节 · 火山方舟 | 复用「模型与 MaaS」的方舟 Key。仅限已订阅用户在支持的工具中使用。 |
| Wan · 通义万相 | 阿里云百炼 · 通义 | 共用阿里云百炼普通 Key。选择同地域、同业务空间的密钥，调用万相原生接口。 |
| Seedance · 豆包视频生成 | 字节 · 火山方舟 | 共用火山方舟普通 Key。先确认已开通目标视频模型，调用时选择相应模型或接入点。 |
| 小云雀 · 火山视觉 | 火山引擎 IAM · Access Key | 使用火山视觉签名接口时，共用云平台凭据中的 AK 和 SK。需单独开通小云雀服务。 |
| 即梦 AI · 火山视觉 | 火山引擎 IAM · Access Key | 调用火山视觉签名接口时，复用云平台凭据的 AK 和 SK。具体服务需单独开通。 |
| 海螺 AI · MiniMax | MiniMax | 按量接口复用 MiniMax 开放平台密钥。网页订阅及编程套餐须另行核对。 |
| OpenAI · GPT Image | OpenAI · GPT | 通过 OpenAI API 调用图像模型，共用已有项目密钥。 |
| Gemini 图片 · Nano Banana | Google · Gemini | 通过 Gemini API 使用图像模型。请核对项目权限和地区。 |
| Google · Veo | Google · Gemini | 通过 Gemini API 使用 Veo 时共用 AI Studio 密钥，按项目核对模型权限。 |
| OpenAI · 音频 | OpenAI · GPT | 语音转文字和文字转语音共用 OpenAI 项目密钥。 |
| Gemini · 语音合成 | Google · Gemini | 使用支持语音输出的 Gemini 模型，共用 AI Studio 密钥。 |
| 火山引擎 · 视频点播云剪辑 | 火山引擎 IAM · Access Key | 复用有点播权限的火山引擎 AK 和 SK。空间、剪辑权限及费用单独核对。 |

## 各平台凭据与调用代号

代号供 ckrun 在本机选组。金融证券和自有服务等平台的变量名由助手约定，接收程序需要支持相应变量。不要把密钥放进命令行。

### 模型与 MaaS

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [阿里云百炼 · 通义](https://help.aliyun.com/zh/model-studio/base-url) | `bailian` | `DASHSCOPE_API_KEY` | [MCP · 百炼 API Key](https://help.aliyun.com/zh/model-studio/mcp-introduction) | 北京业务空间的 DashScope Key。万相等原生接口另选路径。 |
| [字节 · 火山方舟](https://docs.volcengine.com/docs/ark/iam-api-key-best-practices?lang=zh) | `ark` | `ARK_API_KEY` | — | 北京普通 Key，Seedance 可共用。个人 Coding Plan 另选地址。 |
| [腾讯云 TokenHub · 混元](https://cloud.tencent.com/document/product/1823/130090) | `tokenhub` | `TOKENHUB_API_KEY` | — | 普通 API Key，勿填 Key ID 或云账号 SecretId。注意地域。 |
| [Kimi 月之暗面](https://www.kimi.com/help/kimi-api/api-troubleshooting) | `kimi` | `MOONSHOT_API_KEY` | — | 普通开放平台，按量付费。Kimi Code 另填在「Coding Plan」。 |
| [DeepSeek](https://api-docs.deepseek.com/zh-cn/) | `deepseek` | `DEEPSEEK_API_KEY` | — | 普通调用和编程工具共用此项。协议不同，密钥相同。 |
| [智谱 GLM](https://docs.bigmodel.cn/cn/coding-plan/notice/api-key-management) | `glm` | `ZHIPUAI_API_KEY` | — | 国内 BigModel 标准 API。个人、团队编程套餐另填。 |
| [MiniMax](https://platform.minimaxi.com/docs/guides/quickstart-preparation) | `minimax` | `MINIMAX_API_KEY` | [MCP · API Key](https://github.com/MiniMax-AI/MiniMax-MCP) | 国内按量付费接口密钥，勿填订阅 Key 或 Admin Key。 |
| [小米 MiMo](https://mimo.mi.com/platform/docs/zh-CN/quick-start/first-api-call) | `mimo` | `MIMO_API_KEY` | — | 按量付费用 sk- 开头的 Key。tp- 和 ttp- 属于套餐。 |
| [阶跃星辰 StepFun](https://platform.stepfun.com/) | `step` | `STEP_API_KEY` | — | 语言、图像和 StepAudio 可用同一把普通 Key，按模型授权。 |
| [百度千帆 · 文心](https://cloud.baidu.com/doc/qianfan-api/s/Vmwbk715n) | `qianfan` | `QIANFAN_API_KEY` | [MCP · 千帆 API Key](https://cloud.baidu.com/doc/qianfan/s/nmweljpt3) | 使用支持千帆 V2 的 API Key，保留完整前缀及斜杠。 |
| [讯飞星火 · HTTP](https://www.xfyun.cn/doc/spark/HTTP调用文档.html) | `spark` | `SPARK_API_PASSWORD` | — | 填对应版本的 APIPassword。X1 专用域名请按文档单独设置。 |
| [xAI · Grok](https://console.x.ai/) | `xai` | `XAI_API_KEY` | — | 使用 xAI 开发者 API Key。请勿填写 X 账号的访问令牌。 |
| [OpenAI · GPT](https://developers.openai.com/api/docs/quickstart) | `openai` | `OPENAI_API_KEY` | [MCP · 文档查询](https://developers.openai.com/learn/docs-mcp) | 填写 OpenAI API 项目密钥。ChatGPT 订阅和 API 用量独立，请勿填登录凭证。 |
| [Anthropic · Claude](https://platform.claude.com/docs/en/api/getting-started) | `claude` | `ANTHROPIC_API_KEY` | [连接器 · 账号登录或 API Key](https://code.claude.com/docs/en/authentication) | 填写 Claude Console 的 API Key。Claude Code 订阅登录请看 Coding Plan。 |
| [Google · Gemini](https://ai.google.dev/gemini-api/docs/api-key) | `gemini` | `GEMINI_API_KEY` | [MCP · 文档查询](https://ai.google.dev/gemini-api/docs/api-key) | 使用 Google AI Studio 签发的 Gemini API Key。留意同名项目与 GOOGLE_API_KEY 配置优先级。 |
| [Mistral AI](https://docs.mistral.ai/getting-started/quickstarts/studio/activate-and-generate-api-key) | `mistral` | `MISTRAL_API_KEY` | [MCP · API Key](https://docs.mistral.ai/resources/mcp) | 使用 Mistral Studio 中对应工作区的 API Key。 |

### 模型平台

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [硅基流动 SiliconFlow](https://docs.siliconflow.cn/docs/userguide/quickstart) | `siliconflow` | `SILICONFLOW_API_KEY` | — | 使用中国站 API 密钥。按模型确认可用范围和计费。 |
| [魔搭 ModelScope](https://www.modelscope.cn/headlines/article/436665) | `modelscope` | `MODELSCOPE_API_TOKEN` | [MCP · Access Token](https://modelscope.cn/mcp/servers/%40modelscope/modelscope-mcp-server) | 使用个人中心的访问令牌（Access Token）。调用支持的模型时，用这枚令牌作 API Key。 |
| [Hugging Face](https://huggingface.co/docs/hub/security-tokens) | `hf` | `HF_TOKEN` | [MCP · 账号授权](https://huggingface.co/mcp) | 按所需模型仓库或推理范围创建细粒度访问令牌。 |
| [Replicate](https://replicate.com/docs/topics/security/api-tokens) | `replicate` | `REPLICATE_API_TOKEN` | [MCP · 按连接方式授权](https://replicate.com/docs/reference/mcp/) | 填 API Token 原值，不加 Bearer 或 Token 前缀。 |
| [fal.ai](https://fal.ai/dashboard/keys) | `fal` | `FAL_KEY` | [MCP · OAuth 登录](https://fal.ai/docs/documentation/setting-up/mcp) | 保留 FAL_KEY 完整原值，包括其中的冒号。可用于图像与视频生成或处理。 |
| [OpenRouter](https://openrouter.ai/docs/api/reference/authentication) | `openrouter` | `OPENROUTER_API_KEY` | [MCP · 按工具授权](https://openrouter.ai/blog/announcements/openrouter-mcp-server/) | 按应用创建路由密钥。核对上游模型、数据策略与用量限制。 |
| [GroqCloud](https://console.groq.com/docs/quickstart) | `groq` | `GROQ_API_KEY` | [MCP · API Key](https://github.com/groq/groq-mcp-server) | GroqCloud 的开发者密钥，与 xAI 的 Grok 分开。 |
| [Vercel AI Gateway](https://vercel.com/docs/ai-gateway/getting-started) | `vercel-ai` | `AI_GATEWAY_API_KEY` | [MCP · 账号授权](https://vercel.com/changelog/vercel-mcp-can-now-run-ai-gateway-models) | 使用 AI Gateway 的密钥，团队授权与部署令牌另行处理。 |

### Coding Plan

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [阿里百炼 Coding Plan](https://help.aliyun.com/zh/model-studio/base-url) | `bailian-code` | `BAILIAN_CODING_API_KEY` | — | 已有 Coding Plan 使用专属 Key。Token Plan 请另选下方入口。 |
| [阿里百炼 Token Plan · 个人](https://help.aliyun.com/zh/model-studio/token-plan-faq) | `bailian-plan` | `BAILIAN_PLAN_API_KEY` | — | 使用个人订阅的专属 Key。与 Coding Plan 前缀相似，请核对。 |
| [阿里百炼 Token Plan · 团队](https://help.aliyun.com/zh/model-studio/base-url) | `bailian-team` | `BAILIAN_TEAM_API_KEY` | — | 使用团队分配的 Key。请在「我的订阅」核对团队地址。 |
| [字节方舟 Coding · 个人](https://docs.volcengine.com/docs/ark/iam-api-key-best-practices?lang=zh) | `ark-code` | `ARK_API_KEY` | — | 复用「模型与 MaaS」的方舟 Key。仅限已订阅用户在支持的工具中使用。 |
| [字节方舟 Agent Plan](https://docs.volcengine.com/docs/ark/agent-plan-personal-other-tools?lang=zh) | `ark-agent` | `ARK_AGENT_API_KEY` | [MCP · 套餐专属 Key](https://docs.volcengine.com/docs/agent-toolkit/cli-and-mcp?lang=zh) | 使用 Agent Plan 专属 Key，勿填方舟普通 Key。 |
| [腾讯 Token Plan](https://cloud.tencent.com/document/product/1823/130119) | `tokenhub-plan` | `TOKENHUB_PLAN_API_KEY` | — | 通用与 Hy 个人套餐共用一把 sk-tp- 开头的 Key。 |
| [腾讯 Coding Plan](https://cloud.tencent.com/document/product/1823/130092) | `tokenhub-code` | `TOKENHUB_CODING_API_KEY` | — | 已有 Coding Plan 用 sk-sp- 开头的专属 Key。 |
| [Kimi Code](https://www.kimi.com/code/docs/) | `kimi-code` | `KIMI_CODE_API_KEY` | — | 仅填 Kimi Code 控制台的 Key，勿填普通开放平台 Key。 |
| [GLM Coding · 个人](https://docs.bigmodel.cn/cn/coding-plan/notice/api-key-management) | `glm-code` | `GLM_CODING_API_KEY` | [MCP · 套餐授权](https://docs.bigmodel.cn/cn/coding-plan/mcp/search-mcp-server) | 个人订阅或体验卡。历史兼容 Key 可在标准与个人两项复用。 |
| [GLM Coding · 团队](https://docs.bigmodel.cn/cn/coding-plan/quick-start) | `glm-team` | `GLM_TEAM_API_KEY` | — | 团队成员在「我的套餐」获取，注意团队超额付费设置。 |
| [MiniMax M Plan](https://platform.minimaxi.com/docs/m-plan/quickstart) | `minimax-plan` | `MINIMAX_PLAN_API_KEY` | [MCP · 套餐授权](https://github.com/MiniMax-AI/MiniMax-Coding-Plan-MCP) | 订阅管理中的订阅 Key。虽与普通 API 地址相同，权益分开。 |
| [MiMo Token Plan · 个人](https://mimo.mi.com/platform/docs/zh-CN/quick-start/first-api-call) | `mimo-plan` | `MIMO_PLAN_API_KEY` | — | 个人版专属 tp- 开头密钥，使用中国区套餐地址。 |
| [MiMo Token Plan · 团队](https://mimo.mi.com/platform/docs/zh-CN/quick-start/first-api-call) | `mimo-team` | `MIMO_TEAM_API_KEY` | — | 团队版专属 ttp- 开头密钥，勿与个人版混用。 |
| [阶跃星辰 Step Plan](https://platform.stepfun.com/cookbook/claude-key-setup) | `step-plan` | `STEP_PLAN_API_KEY` | — | 订阅专用。提供 Anthropic 地址，其他协议请核对订阅页。 |
| [千帆 Token Plan · 个人](https://cloud.baidu.com/doc/qianfan/s/jmrad57oj?tab=guide) | `qianfan-plan` | `QIANFAN_TOKEN_PLAN_PERSONAL_API_KEY` | — | 在「我的订阅」中获取个人版专用 API Key。 |

### 图片

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [美图 MeituHub](https://www.meituhub.com/zh-cn/docs?id=48) | `meituhub` | `MEITU_OPENAPI_ACCESS_KEY`、`MEITU_OPENAPI_SECRET_KEY` | — | 美图开放平台新版密钥。请填写同一应用的两项，调用时由 CLI 或程序签名。 |
| [美图 AI · 云修等旧接口](https://ai.meitu.com/doc/) | `meitu` | `MEITU_API_KEY`、`MEITU_API_SECRET` | — | 仅限接口文档要求 api_key 和 api_secret 的已开通应用。新版 AK/SK 请填 MeituHub。 |
| [Black Forest Labs · FLUX](https://docs.bfl.ai/flux_2/flux2_image_editing) | `bfl` | `BFL_API_KEY` | [MCP · 账号授权](https://help.bfl.ai/articles/2286461195-what-is-the-flux-mcp) | 使用 BFL 开发者应用的密钥。 |
| [Stability AI](https://platform.stability.ai/docs/getting-started) | `stability` | `STABILITY_API_KEY` | — | 使用 Stability AI 开发者平台 API Key。 |
| [Ideogram](https://developer.ideogram.ai/ideogram-api/authentication) | `ideogram` | `IDEOGRAM_API_KEY` | [MCP · 账号授权](https://developer.ideogram.ai/ideogram-api/mcp-server) | 填开发者 API Key。MCP 可使用工作区账号授权。 |
| [OpenAI · GPT Image](https://developers.openai.com/api/docs/guides/image-generation) | `gpt-image` | `OPENAI_API_KEY` | — | 通过 OpenAI API 调用图像模型，共用已有项目密钥。 |
| [Gemini 图片 · Nano Banana](https://ai.google.dev/gemini-api/docs/image-generation) | `gemini-image` | `GEMINI_API_KEY` | — | 通过 Gemini API 使用图像模型。请核对项目权限和地区。 |

### 视频

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [Wan · 通义万相](https://help.aliyun.com/zh/model-studio/text-to-video-guide) | `wan` | `DASHSCOPE_API_KEY` | — | 共用阿里云百炼普通 Key。选择同地域、同业务空间的密钥，调用万相原生接口。 |
| [Seedance · 豆包视频生成](https://docs.volcengine.com/docs/ark/video-generation-tutorial?lang=zh) | `seedance` | `ARK_API_KEY` | — | 共用火山方舟普通 Key。先确认已开通目标视频模型，调用时选择相应模型或接入点。 |
| [小云雀 · 火山视觉](https://docs.volcengine.com/docs/jimeng-ai/xiaoyunque-short-drama-agent-video-generation-seedance20720p?lang=zh) | `xiaoyunque` | `VOLCENGINE_ACCESS_KEY`、`VOLCENGINE_SECRET_KEY` | — | 使用火山视觉签名接口时，共用云平台凭据中的 AK 和 SK。需单独开通小云雀服务。 |
| [Vidu · 生数科技](https://platform.vidu.cn/docs/text-to-video) | `vidu` | `VIDU_API_KEY` | [MCP · API Key](https://platform.vidu.com/docs/api-reference/other-documentation/mcp/mcp-guide) | 只填原始 Key，调用时由程序按接口设置 Authorization。 |
| [可灵 Kling · 国内直连](https://app.klingai.com/cn/dev) | `kling` | `KLING_ACCESS_KEY`、`KLING_SECRET_KEY` | [MCP · 账号授权](https://kling.ai/app/mcp/guide) | 同一应用的两项凭据。需程序签发 JWT，走腾讯渠道无需再填。 |
| [LibTV](https://github.com/libtv-labs/libtv-skills) | `libtv` | `LIBTV_ACCESS_KEY` | [MCP · OAuth 登录](https://github.com/liblib-ai/marketplace) | 用 LibTV 的 Access Key。只需一个值，勿填其他平台的 AK/SK。 |
| [Flova](https://www.flova.ai/en/docs/account-billing/account-settings/) | `flova` | `FLOVA_API_KEY` | [MCP · 浏览器授权](https://www.flova.ai/en/docs/features/integrations/creative-space/) | 设置 → Agent 密钥。变量供适配程序读取，已登录官方 CLI 可跳过。 |
| [Updream](https://www.bilibili.com/aka/cli/) | `updream` | `UPDREAM_API_KEY` | — | 设置 → updream cli，需账号已开放。仅填官方 CLI 的 API Key。 |
| [腾讯 WorkRally](https://github.com/Tencent/workrally/blob/main/SKILL.md) | `workrally` | `WORKRALLY_API_KEY` | [MCP · CLI 连接 MCP](https://github.com/Tencent/workrally/) | 在「龙虾配置」申请 WorkRally API Key，供官方 CLI 读取。 |
| [OiiOii](https://www.npmjs.com/package/@oiioii/cli) | `oiioii` | `OIIOII_API_KEY` | — | 仅填 OiiOii CLI 的 API Key。使用浏览器授权的用户可跳过。 |
| [Seko · 商汤](https://seko.sensetime.com/learn) | `seko` | `SEKO_API_KEY` | — | 仅限已有 Seko 专用 API Key 的账号。未获开通时留空，不填日日新密钥。 |
| [Higgsfield](https://docs.higgsfield.ai/docs/authentication) | `higgsfield` | `HF_API_KEY_ID`、`HF_API_KEY_SECRET` | [MCP · OAuth 登录](https://higgsfield.ai/creator-hub/help-center/integrations/what-is-higgsfield-mcp) | 取同一份 API 凭据的 ID 和 Secret。若格式为 ID:Secret，按冒号分开填写。 |
| [Runway](https://docs.dev.runwayml.com/guides/setup/) | `runway` | `RUNWAYML_API_SECRET` | [MCP · 账号授权](https://docs.dev.runwayml.com/guides/mcp/) | 在开发者平台选择项目，进入 API Keys 创建项目密钥。 |
| [LTX · 视频生成 API](https://docs.ltx.io/authentication/) | `ltx` | `LTX_API_KEY` | [MCP · 浏览器授权](https://github.com/Lightricks/ltx-cursor-plugin) | 在 LTX Console 创建 API Key。LTX Studio 订阅与 API 单独计费。 |
| [Luma · Dream Machine](https://docs.lumalabs.ai/docs/python-video-generation) | `luma` | `LUMAAI_API_KEY` | [MCP · OAuth 或 API Key](https://lumalabs.ai/mcp) | 使用开发者平台的密钥，网页订阅与 API 权限分开核对。 |
| [即梦 AI · 火山视觉](https://docs.volcengine.com/docs/JimengAI/QuickStart?lang=zh) | `jimeng` | `VOLCENGINE_ACCESS_KEY`、`VOLCENGINE_SECRET_KEY` | — | 调用火山视觉签名接口时，复用云平台凭据的 AK 和 SK。具体服务需单独开通。 |
| [海螺 AI · MiniMax](https://platform.minimaxi.com/) | `hailuo` | `MINIMAX_API_KEY` | — | 按量接口复用 MiniMax 开放平台密钥。网页订阅及编程套餐须另行核对。 |
| [Google · Veo](https://ai.google.dev/gemini-api/docs/video) | `veo` | `GEMINI_API_KEY` | — | 通过 Gemini API 使用 Veo 时共用 AI Studio 密钥，按项目核对模型权限。 |

### 数字人

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [HeyGen](https://developers.heygen.com/docs/quick-start) | `heygen` | `HEYGEN_API_KEY` | [MCP · OAuth 登录](https://developers.heygen.com/docs/mcp) | 填写 HeyGen 开发者平台的 API Key。使用远程 MCP 时可直接登录授权。 |
| [飞影数字人](https://api.hifly.cc/hifly.html) | `hifly` | `HIFLY_API_TOKEN` | [MCP · OAuth 或 Token](https://hifly.cc/study/vocation/all/codex-hifly-mcp.html) | 从个人中心的「API 明细」获取 Token，仅填原值，不加 Bearer。 |
| [闪剪 AI](https://openapi-doc.shanjian.tv/7289369m0) | `shanjian` | `SHANJIAN_API_KEY` | [MCP · WorkBuddy 连接器](https://news.mydrivers.com/1/1172/1172704.htm) | 在闪剪 AI 开放平台的「API 密钥」中创建。只填写密钥原值，不含 Bearer 前缀。 |
| [蝉镜 AI](https://doc.chanjing.cc/api/get-access-token.html) | `chanjing` | `CHANJING_APP_ID`、`CHANJING_APP_SECRET` | [MCP · App ID 和 Secret](https://doc.chanjing.cc/mcp/mcp-server.html) | 填写同一应用的开放接口 ID 和密钥（secret_key）。不要填写临时 AccessToken。 |

### 语音

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [豆包语音](https://docs.volcengine.com/docs/doubao-voice/console-guidance?lang=zh) | `speech` | `DOUBAO_SPEECH_API_KEY` | — | 新版 default 项目用 X-Api-Key，另按接口指定资源 ID。 |
| [讯飞语音 · 签名方式](https://www.xfyun.cn/doc/tts/online_tts/API.html) | `xfvoice` | `XFYUN_APP_ID`、`XFYUN_API_KEY`、`XFYUN_API_SECRET` | — | 同一应用的三项凭据。听写与合成分别开通，按接口签名。 |
| [ElevenLabs](https://elevenlabs.io/) | `elevenlabs` | `ELEVENLABS_API_KEY` | [MCP · API Key](https://github.com/elevenlabs/elevenlabs-mcp) | 用于语音合成、配音及音效。请填开发者 API Key。 |
| [pyannoteAI](https://www.pyannote.ai/) | `pyannote` | `PYANNOTE_API_KEY` | — | 填写云端 pyannoteAI API Key。本地模型下载使用的 Hugging Face Token 请另存。 |
| [Fish Audio](https://docs.fish.audio/cli/authentication) | `fish` | `FISH_API_KEY` | [MCP · OAuth 登录](https://docs.fish.audio/overview/mcp) | 使用 Fish Audio 的 API Key。CLI 也可登录授权。 |
| [Cartesia](https://docs.cartesia.ai/integrations/pipecat) | `cartesia` | `CARTESIA_API_KEY` | [MCP · 登录或 API Key](https://www.cartesia.ai/mcp) | 用于实时语音及旁白合成。 |
| [Deepgram](https://developers.deepgram.com/guides/fundamentals/make-your-first-api-request) | `deepgram` | `DEEPGRAM_API_KEY` | [MCP · 仅查开发文档](https://developers.deepgram.com/developer-tools/agentic-tools) | 用于视频字幕、语音识别和语音合成。 |
| [OpenAI · 音频](https://developers.openai.com/api/docs/guides/audio) | `openai-audio` | `OPENAI_API_KEY` | — | 语音转文字和文字转语音共用 OpenAI 项目密钥。 |
| [Gemini · 语音合成](https://ai.google.dev/gemini-api/docs/speech-generation) | `gemini-tts` | `GEMINI_API_KEY` | — | 使用支持语音输出的 Gemini 模型，共用 AI Studio 密钥。 |
| [AssemblyAI](https://www.assemblyai.com/docs/pre-recorded-audio/getting-started/transcribe-an-audio-file) | `assembly` | `ASSEMBLYAI_API_KEY` | [MCP · OAuth 或 API Key](https://www.assemblyai.com/changelog) | 使用对应项目的 API Key。先核对录音处理和数据区域设置。 |

### 剪辑

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [开拍 · 视频精修](https://github.com/meitu/kaipai-skill) | `kaipai` | `MT_AK`、`MT_SK` | — | 使用开拍开发者平台给同一应用签发的 AK 和 SK，供开拍工具读取。 |
| [BibiGPT](https://bibigpt.co/) | `bibigpt` | `BIBI_API_TOKEN` | [MCP · OAuth 或 Token](https://bibigpt.co/en/agent) | 填写开放 API Token 原值，勿加 Bearer 前缀。 |
| [Shotstack](https://shotstack.io/docs/guide/getting-started/request-api-keys/) | `shotstack` | `SHOTSTACK_API_KEY` | [MCP · OAuth 或 API Key](https://shotstack.io/docs/guide/agents/mcp-server/) | 沙盒和正式环境分组保存。请勿混用两种环境。 |
| [Creatomate](https://creatomate.com/docs/api/reference/introduction) | `creatomate` | `CREATOMATE_API_KEY` | [MCP · 浏览器授权](https://creatomate.com/docs/fundamentals/getting-started/mcp-integration) | 按项目保存密钥，用于模板化视频生成与批量渲染。 |
| [火山引擎 · 视频点播云剪辑](https://docs.volcengine.com/docs/video-on-demand/vod-mcp-integration-guide?lang=en) | `volc-vod` | `VOLCENGINE_ACCESS_KEY`、`VOLCENGINE_SECRET_KEY` | [MCP · AK / SK](https://docs.volcengine.com/docs/video-on-demand/vod-mcp-integration-guide?lang=en) | 复用有点播权限的火山引擎 AK 和 SK。空间、剪辑权限及费用单独核对。 |

### 设计

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [美图设计室 · DesignKit](https://github.com/meitu/designkit-skills) | `designkit` | `DESIGNKIT_OPENCLAW_AK` | — | 在设计室的 OpenClaw 页面申请 AK。此工具只需一项，填完整原值。 |
| [Figma](https://developers.figma.com/docs/rest-api/authentication/) | `figma` | `FIGMA_ACCESS_TOKEN` | [MCP · 账号授权](https://developers.figma.com/docs/figma-mcp-server/remote-server-installation/) | REST API 使用个人访问令牌。只授予所需范围，按到期时间更新。 |
| [remove.bg](https://www.remove.bg/api) | `removebg` | `REMOVE_BG_API_KEY` | — | 用于商品图和设计素材去背景。使用 remove.bg 签发的 API Key。 |

### 云平台凭据

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [火山引擎 IAM · API Key](https://docs.volcengine.com/docs/iam/api-access-key-management?lang=zh) | `iam-key` | `VOLCENGINE_API_KEY` | — | 在控制台「API Key」下创建时只填这一格。下方两格留空。 |
| [火山引擎 IAM · Access Key](https://docs.volcengine.com/docs/iam/api-access-key-management?lang=zh) | `iam` | `VOLCENGINE_ACCESS_KEY`、`VOLCENGINE_SECRET_KEY` | [MCP · OAuth 或本机配置](https://docs.volcengine.com/docs/agent-toolkit/cli-and-mcp?lang=zh) | 仅在控制台选择「Access Key」时填写同一对 AK 和 SK。SK 不能单用。 |
| [阿里云 · RAM](https://help.aliyun.com/zh/ram/use-cases/best-practices-for-using-access-credentials-to-access-alibaba-cloud-openapi) | `aliyun` | `ALIBABA_CLOUD_ACCESS_KEY_ID`、`ALIBABA_CLOUD_ACCESS_KEY_SECRET` | [MCP · 按部署方式授权](https://github.com/aliyun/alibabacloud-api-mcp-server/blob/main/README-EN.md) | 只使用授权范围明确的 RAM 用户凭据。请勿填写主账号密钥、STS 或百炼 API Key。 |
| [腾讯云 · CAM](https://cloud.tencent.com/document/sdk/python) | `tencentcloud` | `TENCENTCLOUD_SECRET_ID`、`TENCENTCLOUD_SECRET_KEY` | — | 使用同一子账号的 SecretId 和 SecretKey。与 TokenHub API Key 分开。 |

### 笔记与知识库

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [TicNote](https://www.ticnote.cn/zh/skill) | `ticnote` | `TICNOTE_API_KEY` | [连接器 · 连接器或 Skill](https://www.ticnote.cn/zh/skill) | 个人中心 → TicNote Key。按账号权限开通，变量供适配程序读取。 |
| [得到大脑 · Get笔记](https://doc.biji.com/docs/WLUjwn3noiPMBWkFOPkcTqcnn6e/) | `getnote` | `GETNOTE_API_KEY`、`GETNOTE_CLIENT_ID` | [MCP · 应用凭据](https://doc.biji.com/docs/FmYfw0yXsiXdTtkVzhLcuX8lnxd) | 在开放平台创建应用。请填写同一个应用的 API Key 和 Client ID。 |
| [Looki · 开发者 API](https://de.looki.ai/blogs/news/looki-for-codex) | `looki` | `LOOKI_API_KEY` | [连接器 · 插件登录](https://www.looki.ai/blogs/news/looki-for-codex) | 仅限已获 API 权限的账号。按所属地区核对服务地址。插件登录见上方连接指南。 |
| 思源笔记 | `siyuan` | `SIYUAN_API_TOKEN` | [MCP · 实例授权](https://github.com/siyuan-note/siyuan/issues/19867) | 在思源设置的鉴权页获取 API Token。按工作空间分组，实例地址由客户端配置。 |
| 腾讯 ima | `ima` | `IMA_OPENAPI_APIKEY`、`IMA_OPENAPI_CLIENTID` | [MCP · 按客户端授权](https://ima.qq.com/agent-interface) | 填写同一应用的 API Key 和 Client ID。 |
| 腾讯乐享 | `lexiang` | `LEXIANG_TOKEN` | [MCP · OAuth 或访问令牌](https://developer.cloud.tencent.com/mcp/server/11802) | 仅保存长期接口令牌。短期登录凭证不要填入。 |
| [Notion](https://developers.notion.com/guides/notion-api/quick-start) | `notion` | `NOTION_API_KEY` | [MCP · OAuth 登录](https://developers.notion.com/docs/mcp) | 使用开发者集成的长期访问令牌，按需授权页面。MCP 可通过网页登录。 |
| [飞书 · 开放平台](https://open.feishu.cn/document/server-docs/api-call-guide/calling-process/get-access-token?lang=zh-CN) | `feishu` | `FEISHU_APP_ID`、`FEISHU_APP_SECRET` | [MCP · 应用或用户授权](https://github.com/larksuite/lark-openapi-mcp) | 填写同一自建应用的 App ID 与 App Secret，不保存需要刷新的访问令牌。 |

### 搜索与网页

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [AnySearch](https://anysearch.com/console/api-keys) | `anysearch` | `ANYSEARCH_API_KEY` | [MCP · API Key](https://github.com/anysearch-ai/anysearch-mcp-server) | 填写 AnySearch 控制台签发的密钥。 |
| [Jina AI](https://jina.ai/) | `jina` | `JINA_API_KEY` | [MCP · 按接口授权](https://docs.jina.ai/) | Reader、Search 和向量检索按服务权限使用。 |
| [SerpApi](https://serpapi.com/manage-api-key) | `serpapi` | `SERPAPI_API_KEY` | [MCP · API Key](https://serpapi.com/integrations/mcp) | 请使用 SerpApi 账户的密钥，与 Serper 分开保存。 |
| [Serper](https://serper.dev/) | `serper` | `SERPER_API_KEY` | — | 使用 serper.dev 签发的密钥。 |
| [ScrapeGraphAI](https://scrapegraphai.com/) | `sgai` | `SGAI_API_KEY` | [MCP · API Key](https://scrapegraphai.com/blog/scrapegraphai-mcp-server) | 按网站和目标字段提取网页数据。 |
| [Tavily](https://docs.tavily.com/documentation/quickstart) | `tavily` | `TAVILY_API_KEY` | [MCP · 按客户端授权](https://docs.tavily.com/documentation/mcp) | 使用 Tavily 开发者密钥进行网页搜索、提取和研究。 |
| [Exa](https://docs.exa.ai/reference/getting-started) | `exa` | `EXA_API_KEY` | [MCP · 按服务授权](https://docs.exa.ai/reference/exa-mcp) | 填 Exa API 密钥，供语义搜索和网页内容提取使用。 |
| [Firecrawl](https://docs.firecrawl.dev/introduction) | `firecrawl` | `FIRECRAWL_API_KEY` | [MCP · 账号或 API Key](https://docs.firecrawl.dev/mcp-server) | 使用 Firecrawl 的 API Key，批量采集前核对可用额度。 |
| [Brave Search](https://api-dashboard.search.brave.com/app/documentation/web-search/get-started) | `brave` | `BRAVE_API_KEY` | [MCP · API Key](https://github.com/brave/brave-search-mcp-server) | 使用 Brave Search API 订阅的密钥。 |
| [Perplexity](https://docs.perplexity.ai/docs/agent-api/quickstart) | `perplexity` | `PERPLEXITY_API_KEY` | [MCP · API Key](https://github.com/perplexityai/modelcontextprotocol) | 使用开发者 API 密钥，网页会员账号单独登录。 |

### 社媒数据

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [红狐 · RedFox](https://redfox.hk/) | `redfox` | `REDFOX_API_KEY` | [MCP · API Key](https://github.com/redfox-data/redfox-mcp) | 填写红狐 Hub 签发的 API Key。 |
| [Rnote · 小红书](https://rnote.dev/) | `rnote` | `RNOTE_API_KEY` | — | 用于小红书笔记、博主和投放数据。 |
| [ScrapeCreators](https://scrapecreators.com/) | `scrapecreators` | `SCRAPECREATORS_API_KEY` | [MCP · API Key](https://docs.scrapecreators.com/integrations/mcp/) | 填写 ScrapeCreators 开发者密钥。 |
| [红鸦 · Redya](https://hy.ithinkai.cn/) | `redya` | `REDYA_API_KEY` | — | 使用红鸦 Skills 的密钥。原有 REDYA_BASE_URL 配置保持不变。 |
| [灵造 AI](https://ai-mix.chuhaibang.com/open-api/skill) | `lingzao` | `LINGZAO_API_KEY` | [MCP · API Key](https://ai-mix.chuhaibang.com/open-api/mcp) | 使用灵造开放平台密钥，用于创作者公开内容研究。 |
| [Apify](https://docs.apify.com/platform/integrations/api) | `apify` | `APIFY_TOKEN` | [MCP · OAuth 或 Token](https://docs.apify.com/platform/integrations/mcp) | 使用个人或限定权限的 API Token。按任务核对所选 Actor 的数据权限。 |
| [YouTube Data API](https://developers.google.com/youtube/registering_an_application) | `youtube` | `YOUTUBE_API_KEY` | — | 填写启用了 YouTube Data API 的项目密钥。私有数据和写入需另行 OAuth 授权。 |

### 金融与企业

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| 金十数据 | `jin10` | `JIN10_API_KEY` | [MCP · MCP Token](https://mcp.jin10.com/app/doc.html) | 仅填写服务签发的单项 API Key。不同产品可分别新增一组。 |
| 国信证券 | `guosen` | `GUOSEN_API_KEY` | — | 仅填国信 API Key，勿填交易密码、资金账号或整段安装指令。 |
| 同花顺 | `ths` | `THS_API_KEY` | [MCP · 按产品授权](https://mcp.51ifind.com/) | 仅填对应产品的 API Key。可按产品分组，勿填交易密码或登录令牌。 |
| [第一财经｜新1线·知城](https://www.datayicai.com/reports/mcp) | `yicai` | `YICAI_ZHICHENG_API_KEY` | [MCP · API Key](https://www.datayicai.com/reports/mcp) | 使用新一线知城的 MCP API Key，勿粘贴整段连接配置。 |
| 企查查 | `qcc` | `QCC_AGENT_API_KEY` | [MCP · API Key](https://agent.qcc.com/guide?platform=qianwen) | 填写企查查 Agent API Key。 |
| [Tushare Pro](https://tushare.pro/document/1?doc_id=39) | `tushare` | `TUSHARE_TOKEN` | [MCP · 按账号配置](https://tushare.pro/document/1?doc_id=553) | 使用 Tushare Pro 账号的接口令牌，按积分和权限调用。 |
| [Alpha Vantage](https://www.alphavantage.co/documentation/) | `alphavantage` | `ALPHAVANTAGE_API_KEY` | [MCP · 按服务授权](https://mcp.alphavantage.co/) | 使用 Alpha Vantage 开发者密钥。不同数据源可能需要单独权限。 |

### WorkBuddy

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| WorkBuddy 销售宝典 | `wb-sales` | `WORKBUDDY_SALES_API_KEY` | — | 只填销售宝典服务的长期密钥原值，不含 Bearer。变量由本助手定义。 |
| WorkBuddy 实操手册 | `wb-guide` | `WORKBUDDY_GUIDE_API_KEY` | — | 只填实操手册服务的长期密钥原值。与销售宝典分别保存。变量由本助手定义。 |

### 邮件与天气

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| [Resend](https://resend.com/api-keys) | `resend` | `RESEND_API_KEY` | [MCP · OAuth 登录](https://resend.com/docs/mcp-server) | 使用 Resend 的 API Key。请勿填邮箱密码，通用 MAIL_API_KEY 单独管理。 |
| 邮件服务 · 通用 | `mail` | `MAIL_API_KEY` | — | 沿用已有 MAIL_API_KEY。若已将同一密钥存入 Resend，此处留空。 |
| [和风天气](https://console.qweather.com/) | `qweather` | `QWEATHER_API_KEY`、`QWEATHER_API_HOST` | — | 填写同一账号的密钥和 API Host。仅填主机名，如 abc.xyz.qweatherapi.com，不含协议和路径。 |
| [Twilio SendGrid](https://www.twilio.com/docs/sendgrid/ui/account-and-settings/api-keys) | `sendgrid` | `SENDGRID_API_KEY` | — | 仅授予必需的邮件接口权限。保存不会发送测试邮件。 |
| [OpenWeather](https://openweathermap.org/appid) | `openweather` | `OPENWEATHER_API_KEY` | — | 使用 OpenWeather 的 API Key。与和风天气的专属地址分开。 |

### 自定义

| 平台或说明 | 调用代号 | 变量名 | 其他连接 | 配置提示 |
|---|---|---|---|---|
| 自定义 API Key / Token | `token` | `CLOUDKEY_TOKEN` | — | 填写名称和密钥，保存后下方会出现新的空白行。若程序指定了变量名，例如 VIDEO_API_KEY，请在右侧填写。 |

## MCP 连接方式

在连接指南中勾选「仅双入口」，可在 API 配置与 MCP 说明之间切换。两条途径可能需要不同授权，费用和权限以平台为准。OpenAI、Gemini 和 Deepgram 的 MCP 入口仅供查询开发文档，WorkRally 通过 CLI 连接。

### 模型与 MaaS

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [MiniMax](https://github.com/MiniMax-AI/MiniMax-MCP) | API Key | `minimax` | 按官方 MCP 文档配置 API Key 与地域，支持配音、图像及视频生成。 |
| [阿里云百炼](https://help.aliyun.com/zh/model-studio/mcp-introduction) | 百炼 API Key | `bailian` | One Key 服务可用百炼普通密钥，其他服务按需开通。请勿填入编程或订阅专属 Key。 |
| [百度千帆 · 百度搜索](https://cloud.baidu.com/doc/qianfan/s/nmweljpt3) | 千帆 API Key | `qianfan` | 在客户端配置百度搜索远程 MCP，使用有相应权限的千帆 API Key。 |
| [Mistral Studio](https://docs.mistral.ai/resources/mcp) | API Key | `mistral` | 按工作区授权，核对智能体可访问的 Studio 资源。 |

### 模型平台

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [fal.ai](https://fal.ai/docs/documentation/setting-up/mcp) | OAuth 登录 | `fal` | 生成素材选模型生成服务 mcp.fal.ai/mcp-relay。确认价格和上传范围。SDK 使用 FAL_KEY。 |
| [Replicate](https://replicate.com/docs/reference/mcp/) | 按连接方式授权 | `replicate` | 用官方托管服务或自托管。REST API Token 入口在「模型平台」。 |
| [Hugging Face](https://huggingface.co/mcp) | 账号授权 | `hf` | 在 MCP 设置页选择模型、数据集和论文等工具，按客户端指引连接。 |
| [魔搭 ModelScope](https://modelscope.cn/mcp/servers/%40modelscope/modelscope-mcp-server) | Access Token | `modelscope` | 选用魔搭社区官方 MCP，按说明提供访问令牌。第三方托管服务可能另有要求。 |
| [OpenRouter](https://openrouter.ai/blog/announcements/openrouter-mcp-server/) | 按工具授权 | `openrouter` | 可查询模型、价格、评测和文档，并按服务权限进行推理测试。 |
| [GroqCloud](https://github.com/groq/groq-mcp-server) | API Key | `groq` | 按 Groq 官方 MCP 仓库说明配置 GROQ_API_KEY。 |
| [Vercel AI Gateway](https://vercel.com/changelog/vercel-mcp-can-now-run-ai-gateway-models) | 账号授权 | `vercel-ai` | 通过 Vercel MCP 调用 AI Gateway 模型时，请核对计费团队。 |

### Coding Plan

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [火山方舟 · Agent Plan](https://docs.volcengine.com/docs/agent-toolkit/cli-and-mcp?lang=zh) | 套餐专属 Key | `ark-agent` | 适用于方舟图像、视频生成 MCP。请使用 Agent Plan 专属 Key，勿用方舟普通 Key。 |
| [智谱 GLM · Coding Plan](https://docs.bigmodel.cn/cn/coding-plan/mcp/search-mcp-server) | 套餐授权 | `glm-code` | 联网搜索 MCP 使用有对应权益的编程套餐密钥。团队账号先核对权限。 |
| [MiniMax · 编程套餐](https://github.com/MiniMax-AI/MiniMax-Coding-Plan-MCP) | 套餐授权 | `minimax-plan` | 编程套餐的搜索、视觉工具按地区和套餐权益配置。影音生成请看普通 MiniMax 接口。 |

### 图片

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [醒图专业版](https://www.npmjs.com/package/@hypic/retouchpro-mcp) | 本机连接器 | — | 在支持 STDIO 的客户端配置 retouchpro-mcp，先用照片副本验证。 |
| [FLUX · Black Forest Labs](https://help.bfl.ai/articles/2286461195-what-is-the-flux-mcp) | 账号授权 | `bfl` | 连接官方图像工具后选择计费组织。开发者 API 的密钥另行配置。 |
| [Ideogram](https://developer.ideogram.ai/ideogram-api/mcp-server) | 账号授权 | `ideogram` | 用工作区账号连接官方 MCP，消耗对应工作区额度。 |

### 视频

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [TapNow](https://www.tapnow.ai/zh/mcp) | 浏览器登录 | — | 添加 TapNow MCP 后登录并授权画布访问，无需另填 API Key。 |
| [Flova](https://www.flova.ai/en/docs/features/integrations/creative-space/) | 浏览器授权 | `flova` | 按 Flova 的 MCP 或 CLI 流程授权创意空间。Agent Key 另有独立入口。 |
| [Higgsfield](https://higgsfield.ai/creator-hub/help-center/integrations/what-is-higgsfield-mcp) | OAuth 登录 | `higgsfield` | 用账号授权 MCP。开发者 API 的 ID 与 Secret 只供直连。 |
| [Runway](https://docs.dev.runwayml.com/guides/mcp/) | 账号授权 | `runway` | 生成媒体选择 mcp.runwayml.com。Runway Dev MCP 用于查询任务、路由和文档，二者分开。 |
| [LibTV](https://github.com/liblib-ai/marketplace) | OAuth 登录 | `libtv` | 按官方插件说明添加远程 MCP，通过浏览器授权。直接使用 Skill 时可选 Access Key。 |
| [可灵 Kling](https://kling.ai/app/mcp/guide) | 账号授权 | `kling` | 按账号所在地区选择可用的可灵 MCP。国内开发者接口另用同一应用的 AK / SK。 |
| [Vidu](https://platform.vidu.com/docs/api-reference/other-documentation/mcp/mcp-guide) | API Key | `vidu` | 按 Vidu 教程配置本地 MCP 服务，核对密钥所属站点、接口权限和额度。 |
| [腾讯 WorkRally](https://github.com/Tencent/workrally/) | CLI 连接 MCP | `workrally` | 官方 CLI 可调用 WorkRally MCP 工具。按 CLI 说明配置密钥，未确认可直接粘贴的通用远程地址。 |
| [LTX](https://github.com/Lightricks/ltx-cursor-plugin) | 浏览器授权 | `ltx` | 通过官方托管 MCP 登录并选择计费组织。继续使用开发者接口时单独配置 LTX Key。 |
| [Luma](https://lumalabs.ai/mcp) | OAuth 或 API Key | `luma` | 按客户端能力选择登录授权或密钥方式，确认工作区及生成费用。 |

### 数字人

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [HeyGen](https://developers.heygen.com/docs/mcp) | OAuth 登录 | `heygen` | 添加远程连接器并登录 HeyGen，MCP 无需另填平台 Key。 |
| [飞影数字人](https://hifly.cc/study/vocation/all/codex-hifly-mcp.html) | OAuth 或 Token | `hifly` | 在助手里连接飞影，选账号授权或按官方要求使用接口令牌。 |
| [闪剪 AI](https://news.mydrivers.com/1/1172/1172704.htm) | WorkBuddy 连接器 | `shanjian` | 在 WorkBuddy 连接器中搜索「闪剪」，按提示登录闪剪授权。若账号未显示该入口，可在助手中单独配置开放平台 API Key。 |
| [蝉镜 AI](https://doc.chanjing.cc/mcp/mcp-server.html) | App ID 和 Secret | `chanjing` | 远程 MCP 按官方说明配置 X-Chanjing-App-Id 和 X-Chanjing-App-Secret。使用本地 Stdio 时将两项分别映射为 APP_ID 和 APP_SECRET，勿分享带密钥的 URL。 |

### 语音

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [ElevenLabs](https://github.com/elevenlabs/elevenlabs-mcp) | API Key | `elevenlabs` | 在「语音」保存密钥，按官方 MCP 说明向连接器提供 ELEVENLABS_API_KEY。 |
| [Fish Audio](https://docs.fish.audio/overview/mcp) | OAuth 登录 | `fish` | 用 Fish Audio 账号授权 MCP。API 直连另用 FISH_API_KEY。 |
| [Cartesia](https://www.cartesia.ai/mcp) | 登录或 API Key | `cartesia` | 托管服务使用账号登录。本地运行时按官方包说明配置密钥。 |
| [AssemblyAI](https://www.assemblyai.com/changelog) | OAuth 或 API Key | `assembly` | 语音转写与分析使用 mcp.assemblyai.com/mcp，文档查询服务另列在官方说明中。 |

### 剪辑

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [剪映](https://www.jianying.com/?page=mcp&tab=other) | 本机客户端 | — | 按官网配置剪映 MCP，在本机登录剪映，先核对草稿读取范围。 |
| [BibiGPT](https://bibigpt.co/en/agent) | OAuth 或 Token | `bibigpt` | 用于音视频摘要。支持网页登录的客户端可授权，其他客户端可按文档设置 API Token。 |
| [Shotstack](https://shotstack.io/docs/guide/agents/mcp-server/) | OAuth 或 API Key | `shotstack` | 连接远程剪辑工具。请核对沙盒和正式环境，正式渲染可能收费。 |
| [Creatomate](https://creatomate.com/docs/fundamentals/getting-started/mcp-integration) | 浏览器授权 | `creatomate` | 托管 MCP 登录后按提示选择项目。REST 接口单独使用项目 API Key。 |
| [火山点播 · 云剪辑](https://docs.volcengine.com/docs/video-on-demand/vod-mcp-integration-guide?lang=en) | AK / SK | `volc-vod` | 通过 VOD MCP 配置火山引擎凭据，可按需启用剪辑工具。 |

### 设计

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [Figma](https://developers.figma.com/docs/figma-mcp-server/remote-server-installation/) | 账号授权 | `figma` | 连接设计文件时按客户端提示授权。独立 REST API 令牌仅用于自有接口调用。 |
| [Canva](https://www.canva.com/resources/connect-canva-to-ai-agent/) | 账号授权 | — | 在支持的客户端中登录 Canva，核对团队及设计访问范围，勿复制网页登录凭证。 |

### 云平台凭据

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [火山引擎 · 通用云服务](https://docs.volcengine.com/docs/agent-toolkit/cli-and-mcp?lang=zh) | OAuth 或本机配置 | `iam` | 远程服务使用账号授权。本机 ve mcp 使用自身配置，是否需要 AK/SK 取决于本地配置。 |
| [阿里云 OpenAPI](https://github.com/aliyun/alibabacloud-api-mcp-server/blob/main/README-EN.md) | 按部署方式授权 | `aliyun` | 按阿里云官方说明选择配置文件等凭据来源。不要向客户端提供主账号密钥。 |

### 笔记与知识库

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [Plaud](https://support.plaud.ai/hc/en-us/articles/57751078986265-Plaud-MCP) | 账号授权 | — | 按区域选择连接器，使用录音所属账号登录，只授权必要的笔记范围。 |
| [得到大脑](https://doc.biji.com/docs/FmYfw0yXsiXdTtkVzhLcuX8lnxd) | 应用凭据 | `getnote` | 按服务端指引配置 MCP。开发者 OpenAPI 使用同一应用的 API Key 和 Client ID。 |
| [思源笔记](https://github.com/siyuan-note/siyuan/issues/19867) | 实例授权 | `siyuan` | 支持内置 MCP 的版本使用实例的 /mcp 路径，按版本配置 API Token 等授权。请核对工作空间。 |
| [腾讯 ima](https://ima.qq.com/agent-interface) | 按客户端授权 | `ima` | 使用 ima MCP 时，按客户端指引核对账号和授权。OpenAPI 使用 API Key 和 Client ID，请勿复制登录令牌。 |
| [腾讯乐享](https://developer.cloud.tencent.com/mcp/server/11802) | OAuth 或访问令牌 | `lexiang` | 优先使用账号授权。选用访问令牌时核对企业、知识库和有效期。 |
| [Notion](https://developers.notion.com/docs/mcp) | OAuth 登录 | `notion` | 官方托管 MCP 通过授权连接工作区。独立 API 令牌供自己的应用使用。 |
| [飞书 / Lark](https://github.com/larksuite/lark-openapi-mcp) | 应用或用户授权 | `feishu` | 使用官方 OpenAPI MCP，按所需操作授权应用或用户，仅开通必要工具。 |

### 搜索与网页

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [AnySearch](https://github.com/anysearch-ai/anysearch-mcp-server) | API Key | `anysearch` | 使用官方 MCP 服务，按指引配置 ANYSEARCH_API_KEY。 |
| [Jina AI](https://docs.jina.ai/) | 按接口授权 | `jina` | 添加 mcp.jina.ai 服务，需鉴权时按官方说明提供 Jina Key。 |
| [SerpApi](https://serpapi.com/integrations/mcp) | API Key | `serpapi` | 按官方指南连接 SerpApi，勿把带凭据的完整配置地址发到聊天。 |
| [ScrapeGraphAI](https://scrapegraphai.com/blog/scrapegraphai-mcp-server) | API Key | `sgai` | 使用官方托管 MCP，按说明在客户端的安全配置中提供开发者密钥。 |
| [Tavily](https://docs.tavily.com/documentation/mcp) | 按客户端授权 | `tavily` | 按官方接入步骤选择远程或本地方式，避免分享含密钥的 URL。 |
| [Exa](https://docs.exa.ai/reference/exa-mcp) | 按服务授权 | `exa` | 通过官方 MCP 搜索网页与代码。需要个人额度时按服务提示配置 API Key。 |
| [Firecrawl](https://docs.firecrawl.dev/mcp-server) | 账号或 API Key | `firecrawl` | 连接官方服务以读取、提取和抓取网页。请先核对目标范围。 |
| [Brave Search](https://github.com/brave/brave-search-mcp-server) | API Key | `brave` | 配置官方搜索服务，使用 Brave Search API 的订阅密钥。 |
| [Perplexity](https://github.com/perplexityai/modelcontextprotocol) | API Key | `perplexity` | 按官方 MCP 配置 Perplexity 的 API Key，网页订阅登录单独管理。 |

### 社媒数据

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [ScrapeCreators](https://docs.scrapecreators.com/integrations/mcp/) | API Key | `scrapecreators` | 按 MCP 集成文档配置账号的开发者密钥。仅启用需要的数据服务。 |
| [红狐 RedFox](https://github.com/redfox-data/redfox-mcp) | API Key | `redfox` | 选择对应社媒平台的 MCP。官方支持本机标准输入输出或远程 HTTP 接入。 |
| [灵造 AI](https://ai-mix.chuhaibang.com/open-api/mcp) | API Key | `lingzao` | 按官方说明优先用请求头配置。不要转发带密钥的地址。 |
| [Apify](https://docs.apify.com/platform/integrations/mcp) | OAuth 或 Token | `apify` | 官方远程服务可登录授权。本地方式使用限定权限的 API Token。 |

### 金融与企业

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [第一财经｜新1线·知城](https://www.datayicai.com/reports/mcp) | API Key | `yicai` | 按知城指南获取 MCP 配置。使用金融证券分组的知城密钥，不复制整段配置到密钥框。 |
| [金十数据](https://mcp.jin10.com/app/doc.html) | MCP Token | `jin10` | 在智能开放平台申请 MCP Token。仅当已确认凭据类型时才使用，不能默认复用其他产品的 Key。 |
| [同花顺 iFinD](https://mcp.51ifind.com/) | 按产品授权 | `ths` | 进入 iFinD MCP 服务核对金融数据权限和专用凭据。其他同花顺产品的密钥不保证通用。 |
| [企查查](https://agent.qcc.com/guide?platform=qianwen) | API Key | `qcc` | 按目标客户端选择官方接入指南，确认智能体平台的 API Key 和使用权限。 |
| [Tushare Pro](https://tushare.pro/document/1?doc_id=553) | 按账号配置 | `tushare` | 在个人中心查看 MCP 配置，切勿转发含 Token 的配置地址。 |
| [Alpha Vantage](https://mcp.alphavantage.co/) | 按服务授权 | `alphavantage` | 按官网配置金融数据访问权限。核对实时与历史数据的授权。 |

### 邮件与天气

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [Resend](https://resend.com/docs/mcp-server) | OAuth 登录 | `resend` | 用账号授权远程 MCP，确认允许的邮件操作。API 调用另用 Resend 密钥。 |

### 开发文档

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [Deepgram · 文档查询](https://developers.deepgram.com/developer-tools/agentic-tools) | 仅查开发文档 | `deepgram` | 此 MCP 用于检索开发文档。语音转写和合成仍需使用 API 或 CLI。 |
| [OpenAI · 开发文档](https://developers.openai.com/learn/docs-mcp) | 文档查询 | `openai` | 官方 Docs MCP 用于查询开发文档。生成内容需另外使用 API。 |
| [Gemini · 开发文档](https://ai.google.dev/gemini-api/docs/api-key) | 文档查询 | `gemini` | Gemini Docs MCP 提供文档检索，地址为 gemini-api-docs-mcp.dev。调用模型请使用项目密钥。 |

## 其他连接入口

### 编程工具登录

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [Codex](https://developers.openai.com/codex/auth) | 账号登录或 API Key | `openai` | 在 Codex 中按需登录 ChatGPT 或使用 API。若选 API，可在「模型与 MaaS」保存 OpenAI 项目密钥。 |
| [Claude Code](https://code.claude.com/docs/en/authentication) | 账号登录或 API Key | `claude` | 订阅由 Claude Code 登录。使用独立 API 时保管 Anthropic Console 密钥。 |
| [GitHub Copilot](https://docs.github.com/en/copilot/how-tos/copilot-in-your-ide/set-up-copilot/install-copilot-extension) | 账号登录 | — | 在编辑器中登录已开通 Copilot 的 GitHub 账号，不要把个人令牌当作订阅密钥。 |

### 插件与本机工具

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [Looki](https://www.looki.ai/blogs/news/looki-for-codex) | 插件登录 | `looki` | 选择账号所在地区的插件并在手机授权。开发者 API Key 另存于笔记与记忆。 |
| [TicNote](https://www.ticnote.cn/zh/skill) | 连接器或 Skill | `ticnote` | 在客户端选 TicNote 连接器授权。直连 API 或 Skill 时按官方说明配置。 |
| [美图秀秀与 Wink](https://github.com/meitu/meitu-cli) | 客户端或 CLI | — | 请按已安装工具的登录提示授权。美图开放平台和开拍密钥分别配置。 |

### 创作平台官网

| 名称 | 方式 | API 代号 | 使用范围 |
|---|---|---|---|
| [花生 AI](https://www.huasheng.cn/home) | 网页 | — | 文案转视频。未核实独立密钥或官方 MCP，请从官网登录。 |
| [Nova AI](https://nova.shanhaix.com/) | 网页 | — | 山海星辰的短剧、漫剧和视频平台。独立 API 与 MCP 待确认。 |
| [TrackBox](https://trackboxai.com/) | 网页 | — | 影视团队的 AI 工作台。独立 API 与 MCP 待确认。 |
