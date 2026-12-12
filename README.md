# Teller-s-Duty-Assistant
If you don’t want to spend all day at work only to pay for a second shift on this game, this mod is for you. Teller's Duty Assistant is a mod for Teller's Duty （囚徒的牢笼） that automates cash counting, checks IDs, passbooks, and pawn documents against daily rules, detects potential counterfeit bills, and prepares exact payouts with a single keypress. Spend less time counting money and more time enjoying the story! 


**[Download · 下载玩家版 ZIP](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/download/v0.1.7/TellerAssistant-0.1.7-win-x64.zip)**  ·  **[Install · 安装步骤](#install)**  ·  [Screenshots · 实机展示](#screenshots)  ·  [中文说明](README.zh-CN.md)  ·  [Controls](#controls)

**TellerAssistant-0.1.7-win-x64.zip** · Windows x64 · Steam · MelonLoader 0.7.3

《囚徒的柜台》柜员助手提供中英文界面。按 **F5** 核对单据、证件和现金，按 **F3** 补齐差额。是否盖章由你决定。

**Supported game · 适用游戏**　[Teller's Duty（囚徒的柜台）on Steam](https://store.steampowered.com/app/3428570/Tellers_Duty/)

[![Chinese cover of Teller's Duty (囚徒的柜台). Open the game on Steam.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@6611b63dbd8d3d65bea794860e61fb0d025043cd/docs/images/tellers-duty-cover.webp)](https://store.steampowered.com/app/3428570/Tellers_Duty/)

## Install

**安装教程 · Windows x64 · Steam · English / 简体中文**

Close the game and back up your saves. If MelonLoader 0.7.3 is already installed, download the player ZIP and skip to step 5.

先备份存档并退出游戏。已装好 MelonLoader 0.7.3 的玩家，下载柜员助手并解压后，直接看第 5 步。若游戏目录有 `TellerAssistant.install.tsv`，请用原安装器的配套更新包。

### 1. Download · 下载

| File · 点击文件名下载 | When you need it · 用途 |
| --- | --- |
| **[TellerAssistant-0.1.7-win-x64.zip](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/download/v0.1.7/TellerAssistant-0.1.7-win-x64.zip)** | The mod itself · 柜员助手，中英文共用 |
| [MelonLoader.x64.zip](https://github.com/LavaGang/MelonLoader/releases/download/v0.7.3/MelonLoader.x64.zip) | First installation only · 第一次装加载器时需要 |

On the [release page](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/tag/v0.1.7), choose **win-x64.zip** under **Assets**. Skip both **Source code** links.

从发布页下载时，点下图橙框里的文件。下方两项是源码，普通玩家不用下载。

![GitHub Releases screenshot. Select the Windows ZIP at the top of Assets.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-01.png)

### 2. Extract both archives · 分别解压

Right-click each ZIP → **Extract All**. Open the two folders created in Downloads.

右键两个压缩包，分别选“全部解压缩”或“解压到同名文件夹”。接下来打开解压后的文件夹。

![Folder diagram. Extract each ZIP to a separate folder.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-02.svg)

### 3. Open the game folder · 找到游戏目录

In **Steam → Library**, right-click **Teller’s Duty → Manage → Browse local files**. Leave that window open.

在 Steam 库里右键 **《囚徒的柜台》→ 管理 → 浏览本地文件**。如果看不到 `.exe` 后缀，就找下图中类型为“应用程序”的 **Teller's Duty**。

![File Explorer screenshot. The game executable has the Application file type.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-03.png)

### 4. Install MelonLoader · 首次安装加载器

Copy everything **inside** the extracted **MelonLoader.x64** folder into the game folder. Check that **MelonLoader** and **version.dll** are next to the game executable. Start the game once from Steam, wait for the main menu, then exit.

把解压后 **MelonLoader.x64 里面的全部内容** 复制到游戏目录，位置如下图。启动一次游戏，到主菜单后退出，回到这个目录找 **Mods**。

![Location diagram. Put MelonLoader and version.dll next to the game executable.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-04.svg)

### 5. Copy the DLL · 放入柜员助手

Open **Mods** in the extracted player ZIP. Copy just **TellerAssistant.dll** into the game’s **Mods** folder.

打开解压后的玩家包，进入 **Mods**，只把里面的 **TellerAssistant.dll** 复制到游戏自己的 **Mods**。检查最终位置，避免出现两层 Mods。

**✓** `Teller's Duty\Mods\TellerAssistant.dll`

![Location diagram. Put TellerAssistant.dll directly in the game’s Mods folder.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-05.svg)

### 6. Check the panel · 验证安装

Launch the game through Steam. **F8** opens the panel below. Press F8 again to close it. At the counter, try **F5** for a review. **F3 adds cash.**

从 Steam 启动游戏，按 **F8**，出现下图设置面板就安装成功了。底部选择语言，再按 F8 返回。等顾客递交单据后按 **F5** 试一下。部分笔记本需要同时按 **Fn**。**F3 会实际加钞**，试用请先按 F5。

![Example settings panel in English and Simplified Chinese](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/language-preview.png)

[English troubleshooting](#troubleshooting-and-removal) · [中文排查](docs/INSTALL.zh-CN.md) · [Build from source](BUILD.md)

## Screenshots

Look at the top-left corner of each screenshot. Both customers are pawning an item. The assistant shows what it checked, and you decide whether to accept the transaction.

### Cash matches the pawn ticket · 金额相符

The ticket is for **1,870**. The assistant counts **1,870** on the counter and reports no discrepancies in the fields it checked.

![Teller's Duty Assistant shows 1,870 ready to pay for the customer in the green sweater.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@6611b63dbd8d3d65bea794860e61fb0d025043cd/docs/images/pawn-match.webp)

### Item not accepted today · 物品类型不符

The customer has shown ID, but the pig on the counter falls under an item category you can’t accept today. The assistant flags the category in red. The ticket is for **181** and there’s no cash on the counter.

![The assistant flags the pig as an ineligible item even though the customer has shown ID.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@6611b63dbd8d3d65bea794860e61fb0d025043cd/docs/images/pawn-warning.webp)

### Panel example in English and Simplified Chinese

![Bilingual panel preview showing a pawn ticket for 375, 275 in cash and a missing ID](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/pawn-preview.png)

In this example the customer wants 375. You have 275 on the counter. **F5** suggests two 50s and flags a missing ID. **F3** adds those notes if you decide to pay. You still decide whether to stamp, approve or reject the transaction.

## Controls

| Key | Action |
| --- | --- |
| F1 | Inspect the current documents for missing items and mismatched details. |
| F2 | Compare the cash on the desk with the amount on the slip. |
| F3 | Add the shortfall on a withdrawal, pawn ticket or supported scripted payment. |
| F4 | Check visible notes in the manual counting screen for counterfeit flags. |
| F5 | Review all available checks and preview a payout. No notes are added. |
| F8 | Choose the language, automatic hints and panel side. |
| F9 | Hide or show the panel. |

**F3 changes the desk cash.** With a matching slip open, F3 can queue a payout. Close the slip within 10 seconds to proceed or press F3 again while waiting to cancel. A change of transaction, document or cash amount cancels the pending order. The assistant never removes excess cash. If a payment is interrupted, check the notes already added. If a payout needs more than 100 notes, handle it manually. A scripted scene can advance when the game detects the required amount.

## What gets checked

| Transaction | Documents | Cash |
| --- | --- | --- |
| Deposit | Skips ID and passbook, even if an old document is still present. | Counts cash and checks visible notes. F3 never adds money. |
| Withdrawal | Checks ID and applies the active passbook rule, respecting explicit story exemptions. | F3 adds the difference up to the slip amount. |
| Pawn | Requires ID and compares it with the ticket. Checks a presented ownership letter separately. No bank passbook check. | F3 uses the ticket amount, which may still require a valuation check. |

For example, a ticket for 375 with 275 already on the desk needs 100 more. Two available 50 notes can cover it. At 400, the panel asks you to take back 25. A clean result covers only the fields the mod could inspect. Use the game's daily rules and UV lamp when a check is incomplete.

## Choose your language

The default is **Follow game**. You can change the game language in the game’s own settings. Once the game applies the change, the assistant checks for it every half second.

| Game language | Assistant in Follow game mode |
| --- | --- |
| Simplified or Traditional Chinese | Simplified Chinese |
| English or any other language | English |

Press **F8**, click **Follow game**, **简体中文** or **English** at the bottom of the panel, then press **F8** again to return. This choice only changes the assistant and is remembered locally. No extra downloads are needed. Messages marked **Game** come directly from the game and keep its original wording. Switching languages cancels any pending payout.

If the game’s language is unavailable at startup, the panel initially uses the system UI language (Chinese for Chinese locales, otherwise English). During a change, it keeps the last available language. If detection fails, choose a language manually. After closing the game you can also put just `auto`, `zh` or `en` in `UserData/TellerAssistant.language.ini`. Delete that file to restore automatic selection.
## Compatibility

| Component | Version or limitation |
| --- | --- |
| Tested system | Windows 11 x64, Steam game v1.3.0 build 180, Unity 6000.0.75f1 IL2CPP |
| Mod loader | [MelonLoader 0.7.3](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.3) x64 |
| Language | One DLL for both languages. F8 opens the language selector. Chinese text needs a Chinese-capable font such as Microsoft YaHei or Noto Sans CJK SC. |
| Controls | Keyboard with function keys. Some laptops require Fn. Controller-only operation has not been tested. |
| Untested | Windows 10, ARM64, Linux, Steam Deck / Proton, macOS and other game or loader builds |

MelonLoader lists the [.NET 6 Desktop Runtime](https://github.com/LavaGang/MelonLoader#requirements) for IL2CPP games. Microsoft [ended support for .NET 6](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) in November 2024. Review that dependency before installing. This download contains no runtime, loader or game files.
**Legacy installation** · If the game folder contains `TellerAssistant.install.tsv`, the original installer tracks file hashes. Use its matching updater, or uninstall that installation before switching to a manual setup. A manual overwrite can break rollback. If 0.1.7 already loads, you do not need to reinstall.

## Troubleshooting and removal

- If the panel is missing, wait for a transaction and try F5 or Fn + F5. If the game fails before the mod loads, remove just this DLL and test the loader alone.
- In one Windows 11 test, a game path containing Chinese characters produced `plthook_open` even with the mod removed. The same files loaded under an English path with spaces. If you see this error, try Steam's storage manager to move the game to an ASCII-only library path. This is a troubleshooting option, not a universal path requirement.
- If a game update causes problems, remove the mod first and check compatibility. Do not post full logs or game files. Share only the relevant redacted lines.
- For a manual installation, close the game and remove `Mods/TellerAssistant.dll`. To reset the five panel switches, remove `UserData/TellerAssistant.ini`. Other mods may still use MelonLoader.

## Privacy and trust

The mod stores five panel switches and one language preference locally and writes diagnostics to MelonLoader. No network or telemetry calls were found in the mod code. The game and loader are separate programs. Error messages can contain local paths. Remove usernames, local paths and Steam IDs before sharing any excerpt.

The DLL runs inside the game and is unsigned. The manual release has no installer, update service or administrator script. Check the hash below against the extracted DLL. A matching hash identifies the file and does not by itself guarantee safety.

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\Mods\TellerAssistant.dll
```

```text
bd4e1553d368f3f3f37c4461ee1e1dbca0bc5d74c9c07728aa924dbe5cebaf5e
```

This mod does not read or write save files directly. Game actions can still affect progress. Back up your saves before trying mods.

## Copyright and credits

Teller's Duty Assistant is a free, unofficial fan mod for [Teller's Duty](https://store.steampowered.com/app/3428570/Tellers_Duty/). Hiscory developed the game and publishes it with Gamersky Games. This project is independent of both companies and has no official endorsement.

The game’s trademarks, logo, cover art, characters and game visuals in the screenshots belong to their respective rights holders. The cover identifies the supported game, and the screenshots show the mod in use. The [MIT License](LICENSE) covers the original contributions to this project and excludes third-party game materials.
