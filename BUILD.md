# Building Teller's Duty Assistant 0.1.7

Players can use the release DLL directly. These instructions are for contributors who want to inspect or reproduce the build.

## Build environment

- Windows x64 and PowerShell 7 x64 with the bundled Microsoft.CodeAnalysis assemblies. The reference build used PowerShell 7.7.0.
- Your own [Steam game](https://store.steampowered.com/app/3428570/Tellers_Duty/) and [MelonLoader 0.7.3](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.3). Start the game with MelonLoader once and wait for it to generate the IL2CPP assemblies, then close the game.
- The compiler reads local MelonLoader, IL2CPP and .NET 6 assemblies. The reference build used .NET 6.0.36, the final release of an [out-of-support runtime](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core). Use a trusted, isolated build environment. No game or runtime binaries are included here.

## Compile

Open PowerShell 7 in this source directory. Supply your own trusted game directory, the folder containing `Teller's Duty.exe`. The script reads local references and writes to `bin` by default. It does not download dependencies or install the mod.

```powershell
$game = Read-Host "Game directory"
.\Build.ps1 -GameDir $game
Get-FileHash -Algorithm SHA256 -LiteralPath .\bin\TellerAssistant.dll
```

The builder checks the loader's portable runtime locations and the installed x64 .NET location. If necessary, pass `-RuntimeDir` with the exact directory ending in `shared\Microsoft.NETCore.App\6.0.36`. Use only trusted directories. The standalone test mode invokes the matching local .NET host.

Reference SHA-256 for the released DLL

```text
bd4e1553d368f3f3f37c4461ee1e1dbca0bc5d74c9c07728aa924dbe5cebaf5e
```

Compiler and reference versions can change the output. A different hash calls for investigation before distribution. Never commit the contents of a game directory, generated bindings, build artifacts, debug symbols or logs.

## Test the change calculator

```powershell
.\Build.ps1 -GameDir $game -Mode ChangeTests
```

The console tests exercise amount planning without launching the game. They check 35 directed cases and 9,216 comparisons against an independent solver. They do not test UI input, game rules or Steam. A separate internal test build exercised 147 checks with simulated transactions and locale inputs. The game-boot test harness is excluded from public source and the release DLL.

## Scope

The public build compiles the seven production C# files only. The original developer-only smoke hooks were removed from this source export. The resulting release DLL was byte-identical to the tested 0.1.7 DLL in the reference environment. For a local test, follow the [installation instructions](README.md#install) with a separate copy of your build.

The automatic language mode reads the current Unity Localization handle when available. Simulated language inputs covered Chinese and English switching, preference overrides and other languages. Live switching in a saved game and rendered layout on different Windows font installations still need playtesting.
