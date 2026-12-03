# Moodles Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/kawaii/Moodles> (remote `upstream`, default branch `main`). Fork: <https://github.com/EnderWolf50/Moodles> (remote `origin`, default branch `api13`).
- Base: `c36763068610b5b4e30433fba4602dcb6b9d7ed0` ("[CI] Updating repo.json for 1.0.0.53", 2025-09-04). No tag on the base itself; `git describe` gives `1.0.0.53-1-gc367630`. At this commit `Moodles/Moodles.csproj` uses `Dalamud.NET.SDK/13.0.0`, `Version` `1.0.0.53`, and lockfile restore, and upstream's `repo.json` lists 1.0.0.53 at `DalamudApiLevel` 13.
- Evidence: the next upstream commit moving `Dalamud.NET.SDK` is `090269f` (merge of pull request #86, 2025-12-21), whose first parent is the base. It moves the SDK from `13.0.0` to `14.0.1`, `Version` to `1.0.0.54`, and both submodules to their API 14 revisions ("Updated for patch 7.4" on the merged branch).
- Submodules: `ECommons` at `f381e8d093be39eccf75d1a3c0397a023b73ce7a`, `OtterGui` at `4a9b71a93e76aa5eed818542288329e34ec0dd89`, both as pinned by the base.
- Other remotes compared: none. No Traditional Chinese fork of Moodles was found (cycleapple has none).
- Local commits on `api13`: this record and `AGENTS.md` only.

## Changes

None. The branch is the upstream base unchanged.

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

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `090269f`; the base is its first parent, so no newer upstream revision stays on API 13. The merged branch (`090269f^2`) carries API 13 commits from 2025-12-13 to 2025-12-19 (`6965de6` to `7fb6d10`, SDK `13.0.0` and `13.1.0`: GagSpeak and Sundouleia IPC changes and a restructure onto `Character*`), but upstream never released them on API 13; they reached `main` only with the API 14 merge, so the base stays at the last API 13 release, 1.0.0.53. Review and cherry-pick later upstream fixes individually, only once their API 13 compatibility is shown.
