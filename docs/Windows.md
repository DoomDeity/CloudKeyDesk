# 本机 API 密钥助手 2.6.3

Windows 10 / 11 · .NET Framework 4.8 · 无需管理员权限。解压便携包后双击「本机API密钥助手.exe」，也可直接运行单文件版。便携版不创建开始菜单快捷方式。

## 数字人

「数字人」集中管理 HeyGen、闪剪 AI、蝉镜 AI 和飞影数字人。HeyGen 和飞影保留原有代号和变量，已有组无需重新填写。连接指南也可按「数字人」筛选。

- [HeyGen](https://developers.heygen.com/docs/quick-start) 仍使用 HEYGEN_API_KEY，MCP 可用账号登录。
- [闪剪 AI](https://openapi-doc.shanjian.tv/7289369m0) 只填 API 密钥原值，不带 Bearer。助手使用 SHANJIAN_API_KEY。WorkBuddy 连接器另行授权。
- [蝉镜 AI](https://doc.chanjing.cc/api/get-access-token.html)（也常写作「禅镜」）的 App ID 与 Secret Key 必须成对填写。助手用 CHANJING_APP_ID 和 CHANJING_APP_SECRET，分别对应 app_id 和 secret_key，不保存短期 AccessToken。[官方 MCP 指南](https://doc.chanjing.cc/mcp/mcp-server.html) 中的 APP_ID 和 APP_SECRET 只应在对应的连接器中映射，不会从其他应用的同名变量自动收录。
- 飞影沿用 HIFLY_API_TOKEN。

升级前建议导出加密备份。新版可读取 2.6.2 的配置。保存新平台后，请使用 2.6.3 或兼容版本打开密钥库和新备份，旧版不认识新增字段。

## 作者信息

点击右上角「作者信息」即可联系作者 **飞云零狼 · FlWolf**。点击 [飞云零狼导航](https://nav.lumos.asia/)、[Lumos AI](https://lumos.asia/) 或 [FlyWolf World](https://flywolf.top/) 可在默认浏览器打开网站。微信二维码已嵌入程序，可离线显示，也可点击「保存二维码」保存原图。

## 2.6.1 起支持的平台与接入方式

- 原有 95 个入口与调用代号均保留。增加 27 个独立凭据预设和 6 个复用入口。「模型平台」保留原来的五个平台，名称已更新。
- OpenAI 图片及语音共用 OpenAI 项目密钥，Gemini 图片、语音与 Veo 共用 Gemini API Key，点播云剪辑复用火山引擎 AK/SK。实际模型权限与付费方案请在对应控制台核对。
- 选择 Coding Plan，点击「编程工具登录与 MCP」可看 Codex、Claude Code 和 GitHub Copilot 的账号接入说明。Canva 在连接指南的「设计」下。文档 MCP 只提供文档查询。
- 识别已有密钥时，请特别核对第三方中转和同名变量。旧版自定义项仍可读取；若某项已保存，无需重复粘贴同一密钥。收录仅识别列明的变量和原有应用配置，不采集登录会话。
- 新预设通过原始环境变量向支持的程序传值，不会安装 SDK、连接 MCP 或自动开通服务。Figma、YouTube、财经、天气等入口使用本工具约定的变量名时，请确认目标程序支持。基础聊天示例仍只支持原有部分平台。

## 密钥只保存在固定目录

- 当前账户的加密库位于 `%LOCALAPPDATA%\CloudKeyDesk\Data\keys.v1.dpapi`。v1 表示存储格式，与软件版本无关。命令行启动器位于 `%LOCALAPPDATA%\CloudKeyDesk\bin\ckrun.exe`。
- 仅当固定库不存在时，启动主程序会依次查找 2.5.1、2.5 和旧版根目录的密钥库。读取第一份存在的库，校验后复制密文并核对内容。若无法校验，停止迁移，避免静默换用早期数据。旧文件保留。固定库一旦建立，后续只用固定库，清空其中的密钥也不会重新导入旧记录。
- 多个旧库不会自动合并。若有其他旧版独有的组，可在旧版加密导出后用新版的备份恢复功能补充。旧版程序仍使用原路径。跨电脑请用加密备份，不要直接搬运密钥库。

## 填写与收录

1. 打开「填写密钥」，确认窗口显示的 Windows 账户。分类按钮独立切换。「全部」显示所有入口，「已保存」和「待保存」在有内容时出现。
2. 「模型与 MaaS」放基础模型及云模型服务。「模型平台」放魔搭、硅基流动、Hugging Face、Replicate、fal.ai、OpenRouter、GroqCloud 和 Vercel AI Gateway。魔搭只填一次访问令牌。编程及订阅套餐在 Coding Plan。云平台凭据覆盖火山引擎 IAM、阿里云 RAM 和腾讯云 CAM。仅填写必要的子账号凭据。图片、视频、语音、剪辑和设计分别管理。
3. 要使用已有配置，点击「从本机收录」，核对来源后勾选并加入本次填写。相同内容合并，已有组不同值另存为「本机1」等组。腾讯 ima 同一 Client ID 可对应多把不同密钥。未识别、字段不全和格式不符合要求的项目需单独核对。原变量和配置文件保持不变。
4. 也可以直接在隐藏输入框填写。点击「新增一组」可保存不同项目或账号的密钥。名称、变量名和组名是明文，切勿把密钥写进去。自定义变量名可用大写字母、数字和下划线，以字母开头，结尾为 `_API_KEY` 或 `_TOKEN`。不要占用预设变量。
5. 点击「一键加密保存」处理全部分类中的草稿。只有回读通过才算本机保存成功。没有联网核对权限、套餐、额度或可用性。「清空本次输入」只清空草稿。
6. 通过「MCP 与插件连接指南」按用途或平台名查找接入方式。「仅双入口」保留同时有 API 配置与 MCP 说明的项目。打开说明不会自动安装插件、提交凭据或授权。
 
### 本机收录范围

- Windows 当前用户与系统级环境变量中的预设名，以及少量明确的兼容变量。未读取当前进程的临时登录环境。
- 只检查当前用户目录下的指定文件。包括 Codex 模型路由和 TicNote、WorkBuddy 的 .env、方舟 CLI 的 .env、Hermes 的 .env、OpenClaw 的 env、百炼、fal、Rnote、ScrapeGraphAI、灵造、旧美图配置、ima 和思源本地工作空间的 API 字段。配置文件缺失、格式不兼容、超过 2 MiB、无法读取或字段不匹配时可能跳过。
- QWEN、DOUBAO、KIMI、XIAOMI、ZHIPU 和 HUNYUAN 的 *_API_KEY 原名可作为自定义项保存。不会把通用 MAIL_API_KEY 当成 Resend，也不会根据 MCP 的 Authorization 头判断哪个 WorkBuddy 站点拥有密钥。
- 不遍历硬盘、不读取浏览器会话、不导入登录 Cookie、短期 STS、OAuth 刷新令牌或任意 txt。若文件中手工填了临时值，工具不能从字符串本身判断有效期，请自行核对。未识别的凭据可在对应分类手动填写。

## 密钥管理

- 勾选一组或多组。「全选」作用于当前列表，全部勾选后变成「取消全选」。切换分类保留选择；有部分勾选或隐藏选择时，「清空选择」一次取消所有勾选。切回填写页会结束本次选择。
- 右下角「加密导出」按勾选范围备份。顶部「备份与恢复」也可导出全部或导入旧备份。导出文件和密码应分开保存。
- 单项「删除」与「删除所选」均会显示确认清单。请逐项核对，勾选确认后才可删除。删除仅作用于助手内对应的组，不能撤销。不会删除环境变量或来源文件，不会吊销云端密钥。由该组提供的关联入口也将不能再使用它。
- 无需启动任何外部程序就可以完成保存、导出和删除。

### 可选的临时调用

仅当你知道目标程序会读取相应环境变量，才使用「提供给程序」。例如自写工具声明需要 DEEPSEEK_API_KEY，可以勾选 DeepSeek，选择工具的 exe。先关闭目标程序的旧实例，核对程序路径、接口地址和所有所选组，再确认启动。程序及子进程能读取密钥，无法保证它们不会记录或转发。不了解该程序时请取消。

原始变量模式可选多组，但同一个变量不能来自不同组。程序会继承其他未受管理的环境变量。兼容模式只对支持对应接口的单组显示，会向新程序提供相应的 OpenAI 或 Anthropic 变量。程序本身的代理、接口和配置文件可能覆盖这些设置。不会改写系统环境变量或自动配置其他客户端。

## 换电脑，导出与恢复

1. 在原电脑先保存密钥。要导出全部，先在「密钥管理」里切到「全部」并清空当前选择。要导出部分，勾选需要的项目，再点右上角「备份与恢复 → 加密导出」。如果已有勾选，默认只导出这些项。方舟普通和个人编程使用同一组凭据，备份时只计一次。
2. 在两个隐藏框中输入同一个新的独立备份密码，12–256 个字符、至少 5 种不同字符，首尾不含空白。请勿使用 Windows 密码、云端登录密码或 API Key。密码只在本机窗口输入，不要发给任何人。**忘记备份密码无法找回。** 原电脑仍能打开时可另设密码重新导出。
3. 选择可信的本地目录或移动盘，使用新文件名，确认范围与路径后保存。助手会校验生成的 `.ckbackup` 文件，不覆盖同名文件。工具不提供明文密钥表，不会主动上传。备份不要放进共享目录，请与密码分开保管。
4. 在新电脑解压便携包，打开 2.6.3 或兼容版本，点击「备份与恢复 → 从备份导入」。在隐藏框中填写原备份密码，选择自己的备份文件，核对清单后确认。按产品和组名识别同名项，默认只补齐缺失配置。只有明确勾选允许替换并确认时才更新同名项。备份以外的配置保持不变。
5. 正常约需 1–5 秒。密码错误、损坏或不兼容时不写入。提示异常请取消并重新核对。完成后在「已保存」筛选中检查。备份是导出时的快照，云端轮换后要重新导出，旧文件不会跟随变化。

本地配置由 Windows 当前账户保护，跨机备份使用独立密码。备份采用 [Windows PBKDF2](https://learn.microsoft.com/en-us/windows/win32/api/bcrypt/nf-bcrypt-bcryptderivekeypbkdf2) 派生加密和认证密钥，使用 [PBKDF2-HMAC-SHA256 600,000 次迭代](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)，每份备份随机生成盐和 IV。采用 AES-256-CBC 及 HMAC-SHA256，[先认证再解密](https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html)。

## 开发调用示例

填写后自动配备命令行启动器。以下是 Windows 命令提示符（cmd.exe）的可选示例，无需输入任何密钥。前两条只查看本机情况。最后两条需自备可信脚本和 Python。

```bat
"%LOCALAPPDATA%\CloudKeyDesk\bin\ckrun.exe" --list
"%LOCALAPPDATA%\CloudKeyDesk\bin\ckrun.exe" --check kimi,deepseek,glm
"%LOCALAPPDATA%\CloudKeyDesk\bin\ckrun.exe" ark,speech python "D:\Projects\my_script.py"
"%LOCALAPPDATA%\CloudKeyDesk\bin\ckrun.exe" --openai deepseek python "D:\Projects\my_script.py"
```

多选代号使用英文逗号连接，不留空格。推荐使用本机程序的绝对路径。--check 指定代号时，仅在所选全部已保存时返回 0，缺项返回 1。不指定会检查全部预设和已保存的命名组。在调用模式中，参数错误返回 2，缺凭据返回 3，读取或启动失败返回 4，启动成功则传回子程序退出码。

### 可选 Python 试连

便携包里的 cloudkey_chat.py 只使用 Python 3 标准库，支持 13 个普通对话入口和 IAM API Key 经授权调用方舟，共 14 条 Chat Completions 路径。下面以在便携包解压目录运行命令为例。第一条只检查变量与目标地址，不联网。第二条为**真实调用，可能计费**，需先把 MODEL_ID 换成已开通的模型 ID。只会向所选平台发送一句请求回复 OK 的文字，不跟随重定向。其他电脑将示例文件路径换成解压后所在位置。

```bat
"%LOCALAPPDATA%\CloudKeyDesk\bin\ckrun.exe" deepseek python "cloudkey_chat.py" deepseek
"%LOCALAPPDATA%\CloudKeyDesk\bin\ckrun.exe" deepseek python "cloudkey_chat.py" deepseek MODEL_ID --send
```

可将示例放在业务脚本同目录，使用原始变量模式启动，再在代码中调用 `cloudkey_chat.chat(provider, model, text)`。示例未实现流式、媒体和各家专属参数。云端返回错误时检查模型 ID、工作空间、授权与余额，勿分享含请求头的调试日志。

## 存储与迁移

- [Windows DPAPI 当前用户范围](https://learn.microsoft.com/zh-cn/dotnet/api/system.security.cryptography.dataprotectionscope?view=netframework-4.8.1)保护本地文件 `%LOCALAPPDATA%\CloudKeyDesk\Data\keys.v1.dpapi`。同账户运行的其他程序仍可能读取。助手不写全局变量，不清理系统剪贴板和历史记录。

## 版本与文件

2.6.3 为本地未签名的 Windows 便携版。源代码在「源码」目录，使用 .NET Framework 4.8 的编译器和 WPF。完整分类、服务说明与链接见 [API 与 MCP 完整分类表](API与MCP完整分类表.md)。
