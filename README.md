# Teller-s-Duty-Assistant
If you don’t want to spend all day at work only to pay for a second shift on this game, this mod is for you. Teller's Duty Assistant is a mod for Teller's Duty （囚徒的牢笼） that automates cash counting, checks IDs, passbooks, and pawn documents against daily rules, detects potential counterfeit bills, and prepares exact payouts with a single keypress. Spend less time counting money and more time enjoying the story! 

---

**[Download · TellerAssistant-0.1.7-win-x64.zip](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/download/v0.1.7/TellerAssistant-0.1.7-win-x64.zip)**  ·  **[First-time setup](docs/INSTALL.md)**  ·  **[中文安装教程](docs/INSTALL.zh-CN.md)**  ·  [中文说明](README.zh-CN.md)

**Where is the ZIP?** [Releases](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/tag/v0.1.7) → **Assets** → **TellerAssistant-0.1.7-win-x64.zip**. The same ZIP is also listed above this README.

Steam · Windows x64 · MelonLoader 0.7.3 · English / 简体中文

New to mods? Start with the **[installation guide](docs/INSTALL.md)**. The download above contains the mod. You also need MelonLoader. Skip **Code → Download ZIP** and both **Source code** links unless you want to build it yourself.

《囚徒的柜台》柜员助手支持自动点钞、配钞、验钞与证件核对。第一次装 MOD 请先看[中文安装教程](docs/INSTALL.zh-CN.md)，中英文共用同一个下载包。

![Bilingual panel preview showing a pawn ticket for 375, 275 in cash and a missing ID](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/pawn-preview.png)

In this example the customer wants 375. You have 275 on the counter. **F5** suggests two 50s and flags a missing ID. **F3** adds those notes if you decide to pay. You still decide whether to stamp, approve or reject the transaction.

## Choose your language

The default is **Follow game**. You can change the game language in the game’s own settings. Once the game applies the change, the assistant checks for it every half second.

| Game language | Assistant in Follow game mode |
| --- | --- |
| Simplified or Traditional Chinese | Simplified Chinese |
| English or any other language | English |

Press **F8**, click **Follow game**, **简体中文** or **English** at the bottom of the panel, then press **F8** again to return. This choice only changes the assistant and is remembered locally. No extra downloads are needed. Messages marked **Game** come directly from the game and keep its original wording. Switching languages cancels any pending payout.

If the game’s language is unavailable at startup, the panel initially uses the system UI language (Chinese for Chinese locales, otherwise English). During a change, it keeps the last available language. If detection fails, choose a language manually. After closing the game you can also put just `auto`, `zh` or `en` in `UserData/TellerAssistant.language.ini`. Delete that file to restore automatic selection.

![F8 language selector and settings preview](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/language-preview.png)

**F8** → **Follow game** · **简体中文** · **English** → **F8** to close.

## Compatibility

| Component | Version or limitation |
| --- | --- |
| Tested system | Windows 11 x64, Steam game v1.3.0 build 180, Unity 6000.0.75f1 IL2CPP |
| Mod loader | [MelonLoader 0.7.3](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.3) x64 |
| Language | One DLL for both languages. F8 opens the language selector. Chinese text needs a Chinese-capable font such as Microsoft YaHei or Noto Sans CJK SC. |
| Controls | Keyboard with function keys. Some laptops require Fn. Controller-only operation has not been tested. |
| Untested | Windows 10, ARM64, Linux, Steam Deck / Proton, macOS and other game or loader builds |

MelonLoader lists the [.NET 6 Desktop Runtime](https://github.com/LavaGang/MelonLoader#requirements) for IL2CPP games. Microsoft [ended support for .NET 6](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) in November 2024. Review that dependency before installing. This download contains no runtime, loader or game files.

## Install

[Follow the illustrated steps](docs/INSTALL.md) · [Build from source](BUILD.md)

1. Close the game. In Steam, open the game's **Manage → Browse local files**. The folder containing `Teller's Duty.exe` is the game folder.
2. If MelonLoader is missing, follow its [official instructions](https://github.com/LavaGang/MelonLoader#how-to-use-the-installer). Use the x64 version. Avoid installing a second loader on top of an existing one. Run the game once and let MelonLoader finish generating its assemblies, then exit.
3. Download **TellerAssistant-0.1.7-win-x64.zip** from the repository's **Releases**. Extract it outside the game directory. GitHub's automatic source archives do not contain a playable DLL.
4. Copy only `Mods/TellerAssistant.dll` into the game's `Mods` directory. Create the directory if needed. The result should be `<game>/Mods/TellerAssistant.dll`. Keep a single copy.
5. Start the game from Steam. Look for `Teller's Duty Assistant v0.1.7` in `MelonLoader/Latest.log`. At the counter, press **F5** to check the panel.

**Legacy installation** · If the game folder contains `TellerAssistant.install.tsv`, the original installer tracks file hashes. Use its matching updater, or uninstall that installation before switching to a manual setup. A manual overwrite can break rollback. If 0.1.7 already loads, you do not need to reinstall.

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

Visit [Teller's Duty on Steam](https://store.steampowered.com/app/3428570/Tellers_Duty/).

Unofficial fan project. No affiliation with the game's developer or publisher. This mod does not read or write save files directly. Game actions can still affect progress. Back up your saves before trying mods.
