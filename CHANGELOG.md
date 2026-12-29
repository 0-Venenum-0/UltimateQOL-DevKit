# Ultimate QOL — Changelog

Format is based on [Keep a Changelog](https://keepachangelog.com/).  
Version scheme: `0.{Milestone}.{MajorPatches}.{MinorFixes}`.

---

## [0.88.6 Beta] — 2026-12-28

Initial public beta release for RimWorld 1.7 (Waylith Engine, .NET 10, Harmony 3).

### Release Summary
- **32 Modular Features** across 4 categories:
  - 26 QoL & AI modules (clean quality-of-life enhancements).
  - 5 Balance & Rules modules (taste tweaks & gameplay adjustments, opt-in).
  - 1 Performance module (safe world-pawn & combat log cleaner).
- **88 Standalone Mods Replaced** (equivalent to 100 mods when counting separate Russian translation packs).
- **Public Modder API 1.3.0** (`UltimateQOLAPI`, `UQOLModExtension` XML integration, frozen string `ModuleIds`, full seating access API `ChairAccessMode`).
- **Full Bilingual Localization** (English & Russian built-in without requiring third-party language packs).
- **6 Custom UI Icons** in `Textures/UI/UltimateQOL/` (`AllowAll`, `CleaningPriority`, `CopyBills`, `LinkBills`, `PasteBills`, `UpgradePower`).

### Architecture & Core Engine
- **Auto-Yield 2.0 & Partial Yield:** Automatically detects active overlapping mods. Yields cleanly per-module or per sub-feature, keeping non-overlapping features active.
- **Targeted Force Override:** Allows overriding external mod patches in 1 click, removing conflicting external hooks strictly on the exact methods patched by Ultimate QOL.
- **Origins & Extensions Catalog:** In-game window detailing original authors, vanilla 1.5–1.7 scope, and exclusive author extensions.
- **Live Diagnostics & Harmony Overlap Radar:** Real-time scanning of shared Harmony methods with external mods, error capture, scene snapshot, and 1-click diagnostic report export (`UQOL_CFG_V1:...`).
- **Update-Safe Settings Schema:** Versioned Scribe serialization (`SettingsVersion = 2`) with migration pipeline and automatic cleanup of legacy keys.
- **Stage 15 Modules Excluded:** `SmartWorkbenches`, `AlignedTurbines`, `PowerUpgrades`, `PowerCheats`, `PowerScalingUtility` maintained in a separate branch.
