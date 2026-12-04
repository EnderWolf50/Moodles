# Moodles Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/kawaii/Moodles> (remote `upstream`, default branch `main`). Fork: <https://github.com/EnderWolf50/Moodles> (remote `origin`, default branch `api13`).
- Base: `c36763068610b5b4e30433fba4602dcb6b9d7ed0` ("[CI] Updating repo.json for 1.0.0.53", 2025-09-04). No tag on the base itself; `git describe` gives `1.0.0.53-1-gc367630`. At this commit `Moodles/Moodles.csproj` uses `Dalamud.NET.SDK/13.0.0`, `Version` `1.0.0.53`, and lockfile restore, and upstream's `repo.json` lists 1.0.0.53 at `DalamudApiLevel` 13.
- Evidence: the next upstream commit moving `Dalamud.NET.SDK` is `090269f` (merge of pull request #86, 2025-12-21), whose first parent is the base. It moves the SDK from `13.0.0` to `14.0.1`, `Version` to `1.0.0.54`, and both submodules to their API 14 revisions ("Updated for patch 7.4" on the merged branch).
- Submodules: `ECommons` at `f381e8d093be39eccf75d1a3c0397a023b73ce7a`, `OtterGui` at `4a9b71a93e76aa5eed818542288329e34ec0dd89`, both as pinned by the base.
- Other remotes compared: none. No Traditional Chinese fork of Moodles was found (cycleapple has none).
- Local commits on `api13`: this record and `AGENTS.md` only.

## Changes

- Traditional Chinese (Taiwan) interface localization: added `Moodles/Loc.cs`, embedded `Moodles/Localization/zh-TW.json` (209 catalog entries) in `Moodles/Moodles.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped the player-facing strings of the `Gui/` tabs, `OtterGuiHandlers/`, `Commands/MoodleCommandProcessor.cs` (command help and chat feedback), `Data/MyStatus.cs`, `Utils.cs` and the two `EzCmd` help texts with `Loc.T`/`Loc.F`/`Loc.Label` (active only when Dalamud's `UiLanguage == "tw"`, English otherwise). The Presets, Automation, Whitelist, Settings and Cleanup tab names use `Loc.Label`, so their ImGui IDs stay English. The status category (`Positive`, `Negative`, `Special`) and icon sort (`Numerical`, `Alphabetical`) enums are drawn through name dictionaries in `Gui/UICommon.cs` instead of ECommons' member-name labels. Moodle titles and descriptions, preset and automation names, and stored defaults (`Unnamed`, `Unknown-Player`) stay English. The debugger tab and `IPCTester.cs` are left English. Hard-coded: `Description` and `Punchline` in `Moodles/Moodles.json`. Text drawn by OtterGui and ECommons cannot be reached; it is listed in `.local/zh_tw/kept/Moodles.tsv` of the home repository.
- Traditional Chinese review fixes (Codex `gpt-6.2-sol` review, `.local/zh_tw/review/Moodles.tsv` of the home repository): 33 of 36 suggestions applied, among them Positive/Negative as the game's 強化效果/弱化效果, Home World as 原始伺服器 (the user's World = 伺服器), and the restored Popup Text in the fly text settings. The three that rendered Duty as 副本任務 were not applied: the game writes Duty as 任務 (Addon:2500, 任務搜尋器). The Cleanup tab's `Add` and `add` buttons both translated to 新增 and so shared one ImGui ID while running different actions; they use `Loc.Label` now (`Moodles/Gui/TabFuckup.cs:125`, `:149`).
- LoporritSync compatibility: LoporritSync 1.13.0.0, the Traditional Chinese release, accepts Moodles only when `Moodles.Version` returns 1 and calls the version 1 names `Moodles.GetStatusManagerByPtr`, `Moodles.SetStatusManagerByPtr` and `Moodles.ClearStatusManagerByPtr` (its `IpcCallerMoodles`, decompiled from the installed DLL). Upstream renamed these to `...V2` in `40ede78` and moved the version to 3 in `cf84cb4` (2025-08-29/30), both before the base, so Loporrit treated Moodles as missing. `Moodles/IPCProcessor.cs` now returns version 1 and registers the three version 1 names beside the `V2` ones, each forwarding to the same method; the status manager data is the same base64 string. A plugin that requires version 3 would now see 1; none of the installed plugins calls Moodles IPC besides LoporritSync.

Survey for the Taiwan client, 2026-12-03:

- `python scripts/sigscan.py Moodles` (home repo): 26 patterns, 5 missing, all 5 in commented-out code (`Moodles/Memory/Debug.cs` is commented out in full; `Moodles/Memory/Memory.cs:8` is the `// OLD ->` line). Every live signature, including the `AtkComponentIconText` delegate and hook in `Moodles/Memory/Memory.cs`, matches the Taiwan `ffxiv_dx11.exe`.
- No `ClientLanguage` branch, English-sheet Lumina read or hard-coded game dialog text in `Moodles/`.
- No `[FieldOffset]` struct or hard-coded offset of its own outside FFXIVClientStructs.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. Pass it explicitly as `DalamudLibPath`.

Build command, run from the repository root:

```bash
dotnet restore Moodles/Moodles.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build Moodles/Moodles.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-12-03, base `c36763068` (the source is identical to the base; only this record and `AGENTS.md` sit on top):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.0.0.53 in the DLL; published as 1.0.0.5301 (`twPatch` 1, stamped by the home repo's `scripts/build_plugins.py`).
- Package: `Moodles/bin/Release/Moodles/latest.zip`.
- `latest.zip` SHA-256: `ac6c7514cf74f567263108572a0214a7bbc1a021d68c06e683a5504e4dfc5879`.

## Runtime verification

Confirmed in game: none.

Pending in the Taiwan client:

- Load and reload Moodles; `/moodles` opens the main window.
- Create a Moodle and apply it to yourself: it shows in the status bar with its icon, and hovering it shows the custom tooltip (the `AtkComponentIconText` hook).
- Right-clicking a custom Moodle removes it.
- Presets and automation apply on job or gearset change.
- The fly text and status hit VFX play when a Moodle is applied.
- With Dalamud language set to `tw`, check the tabs (Presets, Automation, Whitelist, Settings, and Cleanup after enabling it in Settings), the Moodle editor labels and tooltips, the icon selector (Favourites and status category headers, sorting combo), the status category radio buttons, `/moodle help` and a failing `/moodle` command (chat), and the duration drag-box labels; then switch Dalamud to English and check they revert to English and the saved window layout is unchanged.
- In the Cleanup tab under `tw`, the first 新增 adds the edited status and the second applies the given number of random buffs.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `090269f`; the base is its first parent, so no newer upstream revision stays on API 13. The merged branch (`090269f^2`) carries API 13 commits from 2025-12-13 to 2025-12-19 (`6965de6` to `7fb6d10`, SDK `13.0.0` and `13.1.0`: GagSpeak and Sundouleia IPC changes and a restructure onto `Character*`), but upstream never released them on API 13; they reached `main` only with the API 14 merge, so the base stays at the last API 13 release, 1.0.0.53. Review and cherry-pick later upstream fixes individually, only once their API 13 compatibility is shown.
