# 《囚徒的柜台》柜员助手安装教程

[English guide](INSTALL.md) · [快捷键和设置](../README.zh-CN.md)

适用于 Steam 的 Windows 64 位版。这里演示手动安装 MelonLoader 0.7.3，整个过程不需要编译代码，也不用开通创意工坊。请先备份存档，退出游戏。

**已经装好 MelonLoader 0.7.3 的玩家**只需下载柜员助手，直接看第 5 步。若游戏目录有 `TellerAssistant.install.tsv`，请使用原安装器配套的更新包，以免影响回退。

## 1. 下载两个压缩包

| 点击文件名下载 | 用途 |
| --- | --- |
| [TellerAssistant-0.1.7-win-x64.zip](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/download/v0.1.7/TellerAssistant-0.1.7-win-x64.zip) | 柜员助手本体，包含中文和英文。 |
| [MelonLoader.x64.zip](https://github.com/LavaGang/MelonLoader/releases/download/v0.7.3/MelonLoader.x64.zip) | 官方 64 位加载器。这款游戏只需装一次。 |

如果从[发布页](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/tag/v0.1.7)进入，展开 **Assets**，选择以 **win-x64.zip** 结尾的文件。跳过 **Source code** 和绿色 **Code** 菜单，那里是给开发者用的源码。



![GitHub 发布页截图，点击橙框内的玩家 ZIP。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-01.png)

## 2. 分别解压

在“下载”文件夹里分别右键两个压缩包，选择“全部解压缩”或“解压到同名文件夹”。解压完成后，打开带黄色文件夹图标的那一份。Windows 有时会隐藏扩展名。

![解压后的文件夹示意。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-02.svg)

## 3. 找到游戏目录

在 Steam 点 **库**，右键 **《囚徒的柜台》→ 管理 → 浏览本地文件**。也可点游戏页面的齿轮进入“管理”。找到 **Teller's Duty.exe**，如果没有显示后缀，就找类型为“应用程序”的 **Teller's Duty**。保持这个窗口打开。

![Windows 文件管理器截图，找到类型为“应用程序”的 Teller’s Duty。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-03.png)

## 4. 首次安装加载器

打开解压后的 **MelonLoader.x64** 文件夹，按 **Ctrl + A** 全选里面的内容，再按 **Ctrl + C**。切回刚才的游戏目录，按 **Ctrl + V**。

核对位置，**MelonLoader** 文件夹、**version.dll** 和 **Teller's Duty.exe** 应在同一层。不要把外面那层 **MelonLoader.x64** 整个放进去。压缩包如果还附带其他加载器文件，一起复制。若已有其他加载器或提示覆盖不认识的文件，请先停下检查。

从 Steam 启动一次游戏。首次启动需要一些时间，等游戏到主菜单后再退出。回到游戏目录，找到 **Mods** 文件夹。若已确认加载器正常启动，但还没有这个文件夹，可自行新建并命名为 **Mods**。

![目录示意。加载器文件和游戏主程序在同一层。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-04.svg)

## 5. 放入柜员助手

打开解压后的 **TellerAssistant-0.1.7-win-x64** 文件夹，再打开里面的 **Mods**，选中 **TellerAssistant.dll**，按 **Ctrl + C**。回到游戏目录，打开游戏自己的 **Mods** 文件夹，按 **Ctrl + V**。同一时间只保留一份助手。

**最终路径**　`Teller's Duty\Mods\TellerAssistant.dll`

如果出现 `Mods\Mods` 两层，或看到的是压缩包，把里面的 DLL 移到第一层 Mods 文件夹即可。

![目录示意。DLL 放在游戏自己的 Mods 文件夹内。](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-05.svg)

## 6. 启动并验收

从 Steam 启动游戏，按 **F8**，看到下面的设置面板就说明插件加载了。底部可以选“跟随游戏”“简体中文”或“English”。再按 F8 返回。进柜台后等顾客递交单据，按 **F5** 预览检查结果。部分笔记本需要同时按住 **Fn**。第一次试用请用 F5，**F3 会实际加钞**。

![柜员助手设置，中英文界面示意](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/language-preview.png)

**看不到面板？** 先按 F9，再按 F8。在游戏目录打开 `MelonLoader\Latest.log`，搜索 `Teller's Duty Assistant v0.1.7`。如果没有日志，请回到第 4 步并核对[加载器依赖](https://github.com/LavaGang/MelonLoader/tree/v0.7.3#requirements)。有日志但没有助手名称，请检查第 5 步的文件位置。反馈时请勿公开整份日志和个人路径。

**手动版卸载**　退出游戏，删除 `Mods\TellerAssistant.dll` 即可。其他 MOD 可能还要用加载器，请保留它。[更多排查方法](../README.zh-CN.md)
