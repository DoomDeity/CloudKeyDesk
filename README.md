# CloudKeyDesk · 本机 API 密钥助手

为同时使用多个 AI 工具的人整理 API Key、Token 和成对凭据。密钥保存在自己的电脑上。可以只把选中的组交给一个指定程序，或用加密备份在 Windows 与 Mac 之间迁移。

## 2.6.3 更新

新增「数字人」分类，依次显示 HeyGen、飞影数字人、闪剪 AI 和蝉镜 AI。HeyGen 和飞影沿用原有密钥。闪剪填写 API Key，蝉镜填写 App ID 与 Secret Key。升级前建议导出加密备份，保存新平台后请使用 2.6.3 或兼容版本读取。

## 下载 2.6.3

| 系统 | 发布附件 | 使用说明 |
| --- | --- | --- |
| Windows 10 / 11 | [CloudKeyDesk.exe](https://github.com/DoomDeity/CloudKeyDesk/releases/download/v2.6.3/CloudKeyDesk-2.6.3-Windows.exe) | [Windows 操作指南](docs/Windows.md) |
| macOS 13+ · Apple 芯片 | [Apple Silicon 测试版](https://github.com/DoomDeity/CloudKeyDesk/releases/download/v2.6.3-macOS-beta/CloudKeyDesk-2.6.3-macOS-Apple-Silicon.zip) | [Mac 操作指南](macos/使用说明.md) |
| macOS 13+ · Intel | [Intel 测试版](https://github.com/DoomDeity/CloudKeyDesk/releases/download/v2.6.3-macOS-beta/CloudKeyDesk-2.6.3-macOS-Intel.zip) | [Mac 操作指南](macos/使用说明.md) |

请从 [Releases](https://github.com/DoomDeity/CloudKeyDesk/releases) 选择对应的 EXE 或应用 ZIP。GitHub 自动生成的 Source code 压缩包用于构建。发布附件附有 SHA-256 校验值。Windows 版未作商业签名，macOS 版未使用 Apple Developer ID 签名或公证，系统可能阻止运行。请先用模拟凭据试用，遵守设备安全策略。

## 常见用法

- **已有密钥**　打开「从本机收录」，核对来源和平台后逐项选择，点「一键加密保存」。只检查指定的变量及应用配置，不清除原始来源。同一平台的不同密钥可以另存为命名组。
- **新平台**　从 17 个分类查找 117 个独立预设、12 个共用凭据入口和自定义项。[完整分类表](docs/API与MCP完整分类表.md) 也列出了 MCP、插件和账号登录方式。连接指南只提供说明与跳转。
- **换电脑**　在原设备加密导出 `.ckbackup`，在新设备核对导入范围。默认跳过已有同名组。密码无法找回，请与备份分开保管。
- **临时使用**　仅向可信且支持相应环境变量的程序提供密钥。启动的程序及其子进程可以读取这些值。已启动实例可能不会接收新设置。

## 信任边界

本地保存不需要向作者的服务器提交任何密钥。点击外部链接、运行接收程序或调用示例脚本时，请核对目标地址。系统账户被控制、程序被替换或接收程序泄漏密钥时，工具无法保证数据安全。详见 [SECURITY.md](SECURITY.md)。

| 想检查的行为 | Windows | macOS |
| --- | --- | --- |
| 本机扫描 | [Sources.cs](windows/Sources.cs) · [Local.cs](windows/Local.cs) | [local.js](macos/app/local.js) |
| 本地加密和程序启动 | [Shared.cs](windows/Shared.cs) | [local.js](macos/app/local.js) · [main.js](macos/app/main.js) |
| 跨平台备份 | [Transfer.cs](windows/Transfer.cs) | [core.js](macos/app/core.js) |

## 2.6.3 发布验证

[三个公开下载包均通过验证](https://github.com/DoomDeity/CloudKeyDesk/actions/runs/51758458943)。Windows 检查了 EXE 校验值、130 个入口及数字人的排列顺序。Apple 芯片和 Intel 两种 macOS 15 运行器分别下载了发布包，核对 SHA-256 后验证命令行启动，并用模拟凭据测试界面、加密保存、导出、删除和恢复。

跨平台备份往返测试核对了 120 组模拟凭据的 137 个字段。[两个 Mac 压缩包的重建校验](https://github.com/DoomDeity/CloudKeyDesk/actions/runs/51758188860)也已通过。

自动测试使用模拟数据及测试用文件选择与确认对话框，未覆盖从浏览器下载后的 Gatekeeper 提示、个人钥匙串首次授权或任意第三方客户端的使用行为。Mac 版暂时保留测试版标记。

## 构建和验证

Windows 使用 .NET Framework 4.8 和 WPF。在 Windows PowerShell 中从仓库根目录运行 `.\windows\build.ps1`，生成 `windows\CloudKeyDesk.exe` 和 `windows\ckrun.exe`。安装 Node.js 24 后运行 `.\tests\interop.ps1` 可用模拟数据验证 Windows 导出、Mac 读写、Windows 回读的完整流程。测试不读取现有密钥库。

Mac 版使用 Electron 45.8.2。把 [官方 Electron 发布包](https://github.com/electron/electron/releases/tag/v45.8.2) 中两个 Darwin ZIP 按原名放进 `runtime/`，使用 Python 3.11 或更高版本运行以下命令。打包脚本会核对上游文件摘要，运行时请保留 Python 断言。

```sh
python3 macos/build/pack.py runtime dist
python3 macos/build/verify.py dist checked
```

## 作者与许可

飞云零狼 · FlWolf　[导航](https://nav.lumos.asia/) · [Lumos AI](https://lumos.asia/) · [FlyWolf World](https://flywolf.top/)

代码按 [MIT 许可证](LICENSE) 开源。作者微信二维码、个人标识及应用图标不在代码许可范围内。发布自己的变体时请替换这些资源和作者联系方式，避免让使用者误认来源。第三方名称、商标和 Electron 运行时各自保留原有权利和许可。
