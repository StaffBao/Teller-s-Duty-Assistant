# Install Teller’s Duty Assistant on Windows

[中文安装教程](INSTALL.zh-CN.md) · [Controls and settings](../README.md#controls)

For the Steam version of **Teller’s Duty** on Windows x64. These instructions use the manual installation of MelonLoader 0.7.3. No compiler or Steam Workshop subscription is needed. Back up your saves and close the game before changing files.

**Already using MelonLoader 0.7.3?** Skip the loader download and installation. Go straight to [step 5](#5-copy-the-assistant). If your game folder contains `TellerAssistant.install.tsv`, use your original updater to keep rollback working.

## 1. Download the two ZIP files

| What to download | What it does |
| --- | --- |
| [TellerAssistant-0.1.7-win-x64.zip](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/download/v0.1.7/TellerAssistant-0.1.7-win-x64.zip) | The assistant, including both languages. |
| [MelonLoader.x64.zip](https://github.com/LavaGang/MelonLoader/releases/download/v0.7.3/MelonLoader.x64.zip) | The official 64-bit loader. Install once per game. |

If you use the [release page](https://github.com/StaffBao/Teller-s-Duty-Assistant/releases/tag/v0.1.7), open **Assets** and choose the filename ending in **win-x64.zip**. Ignore **Source code** and the green **Code** menu.

![GitHub Releases screenshot. Select the Windows ZIP at the top of Assets.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-01.png)

## 2. Extract each ZIP

Extract each ZIP into its own folder in Downloads. Windows may hide file extensions. Use **Right-click → Extract All** or your archive app’s equivalent.

![Folder diagram. Extract each ZIP to a separate folder.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-02.svg)

## 3. Find the game folder

In Steam, open **Library**. Right-click **Teller’s Duty → Manage → Browse local files**. You can also use the gear on the game page. Keep this window open. Find **Teller's Duty.exe** or **Teller's Duty** with type **Application**.

![File Explorer screenshot. The game executable has the Application file type.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-03.png)

## 4. Install the loader once

Open the extracted **MelonLoader.x64** folder. Copy **all its contents** directly into the folder containing **Teller's Duty.exe**. The **MelonLoader** folder and **version.dll** should sit beside the game executable. Do not copy the outer **MelonLoader.x64** folder. If your archive includes additional loader files, keep them together. If another loader is installed or Windows asks to replace an unfamiliar file, stop and check for conflicts.

Start the game from Steam once. Allow the first setup to finish. When you reach the main menu, close the game. Return to the game folder and look for **Mods**. If the loader has started successfully but this folder is missing, create a folder named **Mods** there.

![Location diagram. Put MelonLoader and version.dll next to the game executable.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-04.svg)

## 5. Copy the assistant

Open the extracted **TellerAssistant-0.1.7-win-x64** folder, then its **Mods** folder. Copy only **TellerAssistant.dll**. Switch to the game folder, open its **Mods** folder and paste the DLL there. Keep only one copy of the assistant.

**Final location**  `Teller's Duty\Mods\TellerAssistant.dll`

If you see `Mods\Mods` or a ZIP inside the game’s Mods folder, move the DLL up to the first Mods folder.

![Location diagram. Put TellerAssistant.dll directly in the game’s Mods folder.](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/step-05.svg)

## 6. Check that it works

Start the game through Steam. Press **F8** to open settings and choose **Follow game**, **简体中文** or **English**. Press F8 again to return. At the counter, wait for a customer to hand over a slip and press **F5**. Some laptops need **Fn + F5**. **F3 moves cash**, so use F5 for your first check.

![Example settings panel in English and Simplified Chinese](https://cdn.jsdelivr.net/gh/StaffBao/Teller-s-Duty-Assistant@1fc8d2c4baeca3c11af9646cfdb3cffd8eb9f6d7/docs/images/language-preview.png)

**No panel?** Try F9, then F8. Search `MelonLoader\Latest.log` for `Teller's Duty Assistant v0.1.7`. If there is no loader log, check step 4 and the [loader requirements](https://github.com/LavaGang/MelonLoader/tree/v0.7.3#requirements). If the log exists but the mod is absent, check step 5. Do not post full logs or private paths.

**Remove the mod** by closing the game and deleting only `Mods\TellerAssistant.dll` for this manual installation. Leave MelonLoader in place if other mods need it. [More troubleshooting](../README.md#troubleshooting-and-removal)
