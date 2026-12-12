# 柜员助手 0.1.7

**[下载玩家版 · TellerAssistant-0.1.7-win-x64.zip](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/download/v0.1.7/TellerAssistant-0.1.7-win-x64.zip)**  ·  **[第一次安装请点这里](docs/INSTALL.zh-CN.md)**  ·  [English](README.md)

**下载位置**　[发布页](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/tag/v0.1.7) → **Assets** → **TellerAssistant-0.1.7-win-x64.zip**。你也可以直接在首页文件列表中找到这个 ZIP。

![柜员助手中英文界面示意，典当单据金额 375，桌上已有 275，同时缺少身份证](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/pawn-preview.png)

图中当票金额为 375，桌上已有 275。按 **F5** 可以看到还差两张 50，也能发现顾客还没给身份证。只有你决定付款时才按 **F3**。

《囚徒的柜台》Steam Windows x64 版非官方 MOD。助手核对单据、证件和桌面现金，也可以按你的指令配钞。是否接受交易、盖哪种章，由你决定。

**只想核对就按 F5。准备好付款再按 F3。** 缺少证件时助手会提醒，仍允许你配钞。

## 选择语言

默认跟随游戏里实际生效的语言，每半秒检查一次。简体中文和繁体中文游戏都显示简体中文助手。英文及其他语种显示英文助手。

按 **F8**，在面板底部点 **跟随游戏（Follow game）**、**简体中文** 或 **English**，再按 F8 返回。选择只影响助手，下次启动仍会保留。标有“游戏”或“Game”的原生审核提示保留游戏原文。切换语言会取消等待中的配钞。

启动时若还没有读到游戏语言，会先按系统界面语言显示中文或英文，切换过程中保留上一次有效的语言。自动识别失败时可以手动选择。退出游戏后，也可以在 `UserData/TellerAssistant.language.ini` 中只写 `auto`、`zh` 或 `en`。删除这个文件即可恢复跟随游戏。

![F8 语言和设置面板示意](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/language-preview.png)

**F8** → 在底部点 **跟随游戏**、**简体中文** 或 **English** → 再按 **F8** 返回。

## 兼容范围

- 已在 Windows 11 x64、Steam 游戏 v1.3.0 build 180、Unity 6000.0.75f1 IL2CPP 和 [MelonLoader 0.7.3 x64](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.3) 环境下验证加载。
- 同一个插件提供英文和简体中文。中文显示需要支持中文的字体，例如微软雅黑或 Noto Sans CJK SC。笔记本可能需要按住 Fn。
- 尚未验证 Windows 10、ARM64、Linux、Steam Deck / Proton、macOS、纯手柄操作或其他游戏和加载器版本。
- MelonLoader 的 [IL2CPP 环境说明](https://github.com/LavaGang/MelonLoader#requirements)列出 .NET 6 桌面运行时。微软已于 2024 年 11 月[结束对 .NET 6 的支持](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)。安装前请评估该依赖。此包只提供助手，不附带运行时、加载器或游戏文件。

## 首次安装

1. 退出游戏。在 Steam 库中右键《囚徒的柜台》，选择“管理 → 浏览本地文件”，找到含有 `Teller's Duty.exe` 的目录。
2. 如果尚未安装 MelonLoader，请按[官方指南](https://github.com/LavaGang/MelonLoader#how-to-use-the-installer)安装 x64 版。已装其他加载器时先确认兼容性。启动一次游戏，等加载器生成接口文件后退出。
3. 在 GitHub 的 Releases 中下载 **TellerAssistant-0.1.7-win-x64.zip**。自动生成的 Source code 压缩包只含源码。先把玩家包解压到游戏目录以外。
4. 仅把包内的 `Mods/TellerAssistant.dll` 放进游戏安装目录的 `Mods` 文件夹。没有该文件夹可自行新建。最终路径应为 `游戏目录/Mods/TellerAssistant.dll`。同一时间只保留一个版本。
5. 从 Steam 启动游戏。看到顾客单据后按 F5。也可查看 `MelonLoader/Latest.log` 是否包含 `Teller's Duty Assistant v0.1.7`。

**旧安装器用户**　若游戏目录有 `TellerAssistant.install.tsv`，请继续使用配套更新器，或先用原安装器卸载再切换为手动安装。直接覆盖 DLL 会造成安装记录不匹配，影响后续回退。若 0.1.7 已加载，无需重装。

## 柜台操作

| 按键 | 功能 |
| --- | --- |
| F1 | 检查证件、单据信息和缺件情况 |
| F2 | 显示单据金额、桌面现金和差额 |
| F3 | 取款、典当或支持的剧情付款时，补足差额 |
| F4 | 在手动点钞画面检查可见纸币的假钞标记 |
| F5 | 综合核对及配钞预览，不加钞 |
| F8 | 选择语言、自动提示和面板位置 |
| F9 | 显示或隐藏助手 |

- 存款跳过身份证和存折检查，即使有上一笔残留的存折也不提示。F3 不改动存款现金。
- 取款核对身份证，当日规则要求时再核对存折。剧情明确豁免的要求可跳过。
- 典当核对身份证和当票。物权证明单独检查，不能替代身份证。典当不要求取款存折，配钞以当票金额为准，请自行复核估价。
- 当票 375、桌面已有 275 时，F3 只补 100。如果已有 400，只提示手动收回 25。需要超过 100 张时请手动处理。

在打开的取款单或当票上按 F3，看到“收起本单后配钞”后，请在 10 秒内收起单据。等待中再按 F3 可取消。切换交易、更换单据或桌面金额变化会取消待执行的配钞。若配钞中断，已加的钱会留在桌面。部分剧情会在金额凑齐后由游戏自动推进。

“已检查项未发现差异”只覆盖已读取到的项目。请结合当日手册判断，验钞不完整时请使用游戏内紫外灯。

## 排查和卸载

- 没有面板时，在交易中试试 F5 或 Fn + F5。若游戏无法启动，先单独移除本助手 DLL，判断问题是否发生在加载器阶段。
- 一次 Windows 11 测试中，含中文的游戏路径出现 `plthook_open` 报错，移除助手后依然出现。同一份游戏文件改用带空格的英文路径后加载成功。若遇到相同报错，可通过 Steam 的存储管理功能改用纯英文路径。正常运行时无需移动。
- 游戏更新后若有异常，请移除助手，确认版本兼容后再装。手动安装用户退出游戏后删除 `Mods/TellerAssistant.dll` 即可。需要重置五项开关时再删除 `UserData/TellerAssistant.ini`。其他 MOD 可能仍在使用加载器。

## 隐私和校验

助手在本地保存五项开关和语言偏好，并向 MelonLoader 写入诊断信息。检查助手源码时未发现网络请求或遥测调用。游戏和加载器各自独立运行。报错可能含本机路径，反馈问题时请只贴必要的几行，先隐去用户名、完整路径和 Steam ID。请勿公开整份日志、存档、游戏文件或备份。

这个 DLL 未数字签名，运行在游戏进程内。手动版无需运行安装脚本。请只使用可信来源，在解压后的目录中运行以下 PowerShell 命令即可核对文件。校验值一致只证明文件相同。

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\Mods\TellerAssistant.dll
```

```text
bd4e1553d368f3f3f37c4461ee1e1dbca0bc5d74c9c07728aa924dbe5cebaf5e
```

本项目与游戏开发商和发行商无隶属关系。助手不直接读写存档，游戏仍会记录实际操作的结果。首次使用 MOD 前建议备份存档。
