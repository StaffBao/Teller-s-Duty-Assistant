# 柜员助手 0.1.7

**[下载玩家版 · TellerAssistant-0.1.7-win-x64.zip](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/download/v0.1.7/TellerAssistant-0.1.7-win-x64.zip)**  ·  **[安装步骤](#安装教程)**  ·  [实机展示](#实机展示)  ·  [English](README.md)

**下载位置**　[发布页](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/tag/v0.1.7) → **Assets** → **TellerAssistant-0.1.7-win-x64.zip**。你也可以直接在首页文件列表中找到这个 ZIP。

**适用游戏**　[《囚徒的柜台》Teller's Duty · 在 Steam 查看](https://store.steampowered.com/app/3428570/Tellers_Duty/)

[![《囚徒的柜台》中文封面，点击进入 Steam 商店核对游戏](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@6611b63dbd8d3d65bea794860e61fb0d025043cd/docs/images/tellers-duty-cover.webp)](https://store.steampowered.com/app/3428570/Tellers_Duty/)

《囚徒的柜台》Steam Windows x64 版非官方 MOD。助手核对单据、证件和桌面现金，也可以按你的指令配钞。是否接受交易、盖哪种章，由你决定。

**只想核对就按 F5。准备好付款再按 F3。** 缺少证件时助手会提醒，仍允许你配钞。

## 安装教程

退出游戏并备份存档。已有 MelonLoader 0.7.3 的玩家可跳过加载器的下载和安装。若游戏目录有 `TellerAssistant.install.tsv`，请继续使用配套更新器，或先用原安装器卸载再切换为手动安装。直接覆盖 DLL 会造成安装记录不匹配，影响后续回退。若 0.1.7 已加载，无需重装。

### 1. 下载两个压缩包

| 点击文件名下载 | 用途 |
| --- | --- |
| [TellerAssistant-0.1.7-win-x64.zip](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/download/v0.1.7/TellerAssistant-0.1.7-win-x64.zip) | 柜员助手本体，包含中文和英文。 |
| [MelonLoader.x64.zip](https://github.com/LavaGang/MelonLoader/releases/download/v0.7.3/MelonLoader.x64.zip) | 官方 64 位加载器。这款游戏只需装一次。 |

如果从[发布页](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/tag/v0.1.7)进入，展开 **Assets**，选择以 **win-x64.zip** 结尾的文件。跳过 **Source code** 和绿色 **Code** 菜单，那里是给开发者用的源码。



![GitHub 发布页截图，点击橙框内的玩家 ZIP。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-01.png)

### 2. 分别解压

在“下载”文件夹里分别右键两个压缩包，选择“全部解压缩”或“解压到同名文件夹”。解压完成后，打开带黄色文件夹图标的那一份。Windows 有时会隐藏扩展名。

![解压后的文件夹示意。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-02.svg)

### 3. 找到游戏目录

在 Steam 点 **库**，右键 **《囚徒的柜台》→ 管理 → 浏览本地文件**。也可点游戏页面的齿轮进入“管理”。找到 **Teller's Duty.exe**，如果没有显示后缀，就找类型为“应用程序”的 **Teller's Duty**。保持这个窗口打开。

![Windows 文件管理器截图，找到类型为“应用程序”的 Teller’s Duty。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-03.png)

### 4. 首次安装加载器

打开解压后的 **MelonLoader.x64** 文件夹，按 **Ctrl + A** 全选里面的内容，再按 **Ctrl + C**。切回刚才的游戏目录，按 **Ctrl + V**。

核对位置，**MelonLoader** 文件夹、**version.dll** 和 **Teller's Duty.exe** 应在同一层。不要把外面那层 **MelonLoader.x64** 整个放进去。压缩包如果还附带其他加载器文件，一起复制。若已有其他加载器或提示覆盖不认识的文件，请先停下检查。

从 Steam 启动一次游戏。首次启动需要一些时间，等游戏到主菜单后再退出。回到游戏目录，找到 **Mods** 文件夹。若已确认加载器正常启动，但还没有这个文件夹，可自行新建并命名为 **Mods**。

![目录示意。加载器文件和游戏主程序在同一层。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-04.svg)

### 5. 放入柜员助手

打开解压后的 **TellerAssistant-0.1.7-win-x64** 文件夹，再打开里面的 **Mods**，选中 **TellerAssistant.dll**，按 **Ctrl + C**。回到游戏目录，打开游戏自己的 **Mods** 文件夹，按 **Ctrl + V**。同一时间只保留一份助手。

**最终路径**　`Teller's Duty\Mods\TellerAssistant.dll`

如果出现 `Mods\Mods` 两层，或看到的是压缩包，把里面的 DLL 移到第一层 Mods 文件夹即可。

![目录示意。DLL 放在游戏自己的 Mods 文件夹内。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-05.svg)

### 6. 启动并验收

从 Steam 启动游戏，按 **F8**，看到下面的设置面板就说明插件加载了。底部可以选“跟随游戏”“简体中文”或“English”。再按 F8 返回。进柜台后等顾客递交单据，按 **F5** 预览检查结果。部分笔记本需要同时按住 **Fn**。第一次试用请用 F5，**F3 会实际加钞**。

![柜员助手设置，中英文界面示意](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/language-preview.png)

## 实机展示

两位顾客都来典当。看左上角的「柜员助手」，就能知道哪些项目已经核对、哪里需要留意。是否收当仍由你决定。

### 金额相符，已配齐 1,870

当票金额是 **1,870**，柜台上也正好有 **1,870**。助手显示「已配齐」，已检查的项目中没有发现差异。

![穿绿毛衣的顾客正在典当，左上角显示点钞 1,870，金额相符，已配齐](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@6611b63dbd8d3d65bea794860e61fb0d025043cd/docs/images/pawn-match.webp)

### 已出示身份证，但今天不收这类物品

这位顾客带来了一头猪。虽然已经出示身份证，今天的规定却不允许收当这类物品。左上角的红字提示「物品类型」不符合规定。当票金额为 **181**，柜台上还没有放钱。

![顾客带着一头猪来典当，左上角提示物品类型不符合今日规定，身份证已出示](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@6611b63dbd8d3d65bea794860e61fb0d025043cd/docs/images/pawn-warning.webp)

### 中英文面板示例

![柜员助手中英文界面示意，典当单据金额 375，桌上已有 275，同时缺少身份证](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/pawn-preview.png)

图中当票金额为 375，桌上已有 275。按 **F5** 可以看到还差两张 50，也能发现顾客还没给身份证。只有你决定付款时才按 **F3**。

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

助手不直接读写存档，游戏仍会记录实际操作的结果。首次使用 MOD 前建议备份存档。


## 选择语言

默认跟随游戏里实际生效的语言，每半秒检查一次。简体中文和繁体中文游戏都显示简体中文助手。英文及其他语种显示英文助手。

按 **F8**，在面板底部点 **跟随游戏（Follow game）**、**简体中文** 或 **English**，再按 F8 返回。选择只影响助手，下次启动仍会保留。标有“游戏”或“Game”的原生审核提示保留游戏原文。切换语言会取消等待中的配钞。

启动时若还没有读到游戏语言，会先按系统界面语言显示中文或英文，切换过程中保留上一次有效的语言。自动识别失败时可以手动选择。退出游戏后，也可以在 `UserData/TellerAssistant.language.ini` 中只写 `auto`、`zh` 或 `en`。删除这个文件即可恢复跟随游戏。
## 兼容范围

- 已在 Windows 11 x64、Steam 游戏 v1.3.0 build 180、Unity 6000.0.75f1 IL2CPP 和 [MelonLoader 0.7.3 x64](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.3) 环境下验证加载。
- 同一个插件提供英文和简体中文。中文显示需要支持中文的字体，例如微软雅黑或 Noto Sans CJK SC。笔记本可能需要按住 Fn。
- 尚未验证 Windows 10、ARM64、Linux、Steam Deck / Proton、macOS、纯手柄操作或其他游戏和加载器版本。
- MelonLoader 的 [IL2CPP 环境说明](https://github.com/LavaGang/MelonLoader#requirements)列出 .NET 6 桌面运行时。微软已于 2024 年 11 月[结束对 .NET 6 的支持](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)。安装前请评估该依赖。此包只提供助手，不附带运行时、加载器或游戏文件。

## 版权与声明

柜员助手是玩家为[《囚徒的柜台》（Teller's Duty）](https://store.steampowered.com/app/3428570/Tellers_Duty/)制作的免费非官方 MOD。游戏由 Hiscory 开发，Hiscory 与 Gamersky Games 共同发行。本项目与两家公司均无隶属关系，也未获得官方背书。

游戏商标、标志、封面美术、角色及截图中的游戏画面归各自权利人所有。封面仅用于帮助玩家确认适用游戏，实机截图仅用于演示 MOD 功能。本仓库的 [MIT 许可证](LICENSE) 仅适用于本项目的原创内容，不涵盖第三方游戏素材。
