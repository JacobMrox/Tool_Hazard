# Project Description

Tool Hazard is a modern, all-in-one modding and research utility written in C# (.NET 8, WinForms), designed for classic survival horror titles such as Biohazard / Resident Evil 1-3, White Day (2001), and selected legacy console formats.

Originally started as White Day Mod Tool, which itself was a restart of a prior too, that soon evolved into a full-featured toolkit focused on reverse-engineering, modding, file editing, and preservation of classic game assets.

# Features

* Biohazard/Resident Evil 1-2-3:
  * Unpack/Repack RDT files (BIO1 not tested).
  * Support for EMD/PLD viewing & editing for RE1,2,3
  * Support for Message (.MSG) file editing for RE1,2,3
  * Support for viewing PIX files and converting them to PNG and BMP and vice versa; supports both singular pix (like TITLE.PIX) and small icons pix sheets (like ITEM_ALL.PIX)
  * SCD OpCode Editor (Only Biohazard 3 tested); with drag-drop updatable opcode database in the form of .json files
  * Support for RE2 (1998) PC Sound Files, complete with playback, export, repack, with OGG support as well.
  * Classic Rebirth
    * Ability to Install Classic Rebirth patch from the tool's interface.
    * File Editor
    * BGM XML Editor
* White Day (2001):
  * NOP file extraction (the repack functionality is a work in progress).
  * Supports extraction of files with Korean character file names without the need of Locale Emulator.
  * Font Editor.
* Nintendo DS
  * Content Scanner + Lz77Wii Decompressor
* Resident Evil Zero (GameCube / Wii)
  * ARC archive extraction and repacking.
  * ALZ / LZ decompression and compression.
* Sony PS1
  * TIM Viewer complete with multipack and multiclut support.
  * TIM to PNG/BMP/PIX (BIO) and vice versa.
* Resident Evil 4 (RE4 / BIO4) Model Viewer
  * Unified Model Viewer now opens RE4 `.BIN` meshes: UHD (PC), X360/PS3 (BE), PS4/Switch (wide), GC/Wii, and PS2 VIF (read-only).
  * BIO4 `.TPL` reference tables link BIN materials to `.PACK` textures (PackID/TextureID) across all four families; GC/Wii embedded TPL headers are parsed as well.
  * `.PACK` textures decoded natively (DDS uncompressed + DXT1/3/5 subset, TGA uncompressed/RLE truecolor/colormapped); GNF entries pass through raw.
  * 2007 `.PMD` meshes and binary scenario `.SMD` containers (embedded BIN/TPL extraction + placed OBJ export), text `.SMD`, generic `.OBJ`, and `.SMX` metadata inspection.
  * Mesh export to OBJ (+MTL)/SMD; OBJ/SMD import patches UHD BINs in place when vertex/triangle counts match, otherwise opens as a generic view.
  * Texture export to PNG/BMP and PNG/BMP replacement re-encoded to DDS (A8R8G8B8) or TGA in place; BIN/TPL saved as patched clones (all untouched sections byte-preserved), PACKs rebuilt with fresh offsets.
* PC Game Boost (Windows 11 performance + gaming optimizer)
  * `Extras > Game Boost > Open Game Boost Panel`: per-tweak checklist (power plan, HAGS, Game Mode, Game DVR, windowed-game optimisations, power throttling, multimedia network throttling, mouse acceleration, visual effects, background apps, telemetry service, CPU quantum) with Apply Selected / Revert Selected / Apply Recommended.
  * Every change snapshots the previous registry value first, so **Revert** restores the machine's original state rather than hardcoded defaults. Backups live in `%LOCALAPPDATA%\Tool Hazard\GameBoost\`.
  * User-level (no admin): Game Mode ON, Game DVR background capture OFF, windowed-game swap-chain upgrade, visual effects -> Best performance, mouse acceleration OFF, background UWP apps OFF.
  * Elevated (admin): hardware-accelerated GPU scheduling ON (`HwSchMode=2`; 1 means OFF), High performance power plan, power throttling OFF (`HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerThrottling`), multimedia network throttling OFF, `DiagTrack` disabled.
  * Extras: create a restore point, TRIM the system drive, disable Wi-Fi adapter power saving, per-game high-performance GPU preference, opt-in Defender folder exclusions, startup-app manager, and a saved system report with hardware findings (single-channel RAM, refresh rate, free space).
  * Launch games with Boost: sets the high-performance GPU preference, drops Edge/Discord-class processes to BelowNormal, and starts the game at High priority.
  * Security: Defender real-time protection, tamper protection, VBS/HVCI, SmartScreen, exploit mitigations and Windows Update are never modified. Defender exclusions are opt-in only.
  * Exportable PowerShell equivalents in `pc-hardening/` for applying the same tweaks without the app.

# Planned features
* Support PCK (RE1) and ADT (RE2 PC) in the Background/BSS viewer (formats from the same era).
* Add support for Biohazard REmake/RE0 File Formats.
* Live HUD feature for RE1-2-3
* Support RE4, 5,6, etc...

# Releases and updates

Ready-to-use builds are published on the [Releases page](https://github.com/mehrqarox/Tool_Hazard/releases).

Tool Hazard checks GitHub for a newer release on startup and from **Settings > Check for Updates**.
When an update is found it can download, install and restart itself in one click.
The startup check can be turned off with **Settings > Check for Updates on Startup**.

# Compile/Build Instructions

This is to be compiled in Visual Studio 2026 (.NET 8 SDK). For a compiled ready-to-use release, download the latest build from the Releases page.

To publish a release (maintainers):

1. Bump `<Version>` in `Tool Hazard.csproj` and update `RELEASE_NOTES.md`.
2. Commit, then tag: `git tag v1.0.1`.
3. Publish it either by pushing the tag (`git push origin v1.0.1`, the `Release` GitHub Actions workflow builds it) or locally with `.\scripts\Publish-Release.ps1 -Tag v1.0.1`.
4. The in-app updater picks the new release up automatically.

# Acknowledgments

Tool Hazard is inspired by IntelOrca's open-source Biohazard modding work. It is not based on that project: a large part of the code in this repository has been completely new or rewritten.
