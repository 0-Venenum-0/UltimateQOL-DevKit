# Ultimate QOL — Modder DevKit & Issue Tracker

[![RimWorld 1.7](https://img.shields.io/badge/RimWorld-1.7%20(Waylith)-blue.svg)](https://rimworldgame.com/)
[![API](https://img.shields.io/badge/API-1.3.0-green.svg)](DevKit/API_GUIDE.md)

Public documentation, integration examples, and bug-report tracker for **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Note:** This repository intentionally contains only modder documentation, integration examples, and issue templates — not the mod's private runtime source code.

- **Steam Workshop:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **Target:** RimWorld 1.7 (.NET 10 / Harmony 3)
- **Modder Guides:**
  - [English API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)
  - [Русская документация по API и DevKit (API 1.3.0)](DevKit/API_GUIDE_RU.md)
- **Ready-to-Use Examples:** [`Examples/`](Examples/)

---

## Frozen Compatibility Guarantees (`1.x`)

Modders integrating with `Venenum.UltimateQOL` can rely on these contracts remaining stable across all `1.x` updates and refactors:

- **`PackageId`:** `Venenum.UltimateQOL` (`MayRequire="Venenum.UltimateQOL"`, `IfModActive="Venenum.UltimateQOL"`)
- **Harmony Owners:** `Venenum.UltimateQOL.<ModuleId>` and `Venenum.UltimateQOL.Diagnostics`
- **XML Extension:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`)
- **Public C# API:** `UltimateQOL.API.UltimateQOLAPI`, `UltimateQOLAPI.ModuleIds`, and `ChairAccessMode` (`0..7` frozen)
- **Saved DefNames:** `JobDef`, `WorkGiverDef`, and `DesignationDef` identifiers listed in [`DevKit/API_GUIDE.md`](DevKit/API_GUIDE.md)

## Reporting Bugs (Players)

1. Open **Options → Mod Settings → Ultimate QOL → Compatibility**.
2. Click **Copy Full Diagnostic Report** (1 click — includes module states, errors, recent action trace, scene snapshot, Harmony overlaps, portable `UQOL_CFG_V1:...` config, and load order).
3. Open a new [**Bug Report**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) and paste the report!

---

## Как отправить багрепорт (Игрокам)

1. Откройте **Настройки → Настройки модов → Ultimate QOL → Совместимость**.
2. Нажмите **«Скопировать полный отчёт»** (в буфер попадут статусы модулей, ошибки, последние 30 действий, снимок сцены, пересечения Harmony, конфиг `UQOL_CFG_V1:...` и список модов).
3. Создайте [**Bug Report**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) и вставьте отчёт.