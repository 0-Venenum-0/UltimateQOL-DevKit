# Ultimate QOL — Modder DevKit & Issue Tracker

[![RimWorld 1.7](https://img.shields.io/badge/RimWorld-1.7%20(Waylith)-blue.svg)](https://rimworldgame.com/)
[![API](https://img.shields.io/badge/API-1.3.0-green.svg)](DevKit/API_GUIDE.md)

Public documentation, integration examples, and issue tracker for **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Note:** This repository intentionally contains only modder documentation, integration examples, and issue templates — not the mod's private runtime source code.

- **Steam Workshop:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **Target:** RimWorld 1.7 (.NET 10 / Harmony 3)
- **Modder Guides:**
  - [English API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)
  - [Русская документация по API и DevKit (API 1.3.0)](DevKit/API_GUIDE_RU.md)
- **Integration Examples:** [`Examples/`](Examples/)

---

## Frozen Compatibility Guarantees (`1.x`)

Modders integrating with `Venenum.UltimateQOL` can rely on these contracts remaining stable across all `1.x` updates and refactors:

- **`PackageId`:** `Venenum.UltimateQOL` (`MayRequire="Venenum.UltimateQOL"`, `IfModActive="Venenum.UltimateQOL"`)
- **Harmony Owners:** `Venenum.UltimateQOL.<ModuleId>` and `Venenum.UltimateQOL.Diagnostics`
- **XML Extension:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`)
- **Public C# API:** `UltimateQOL.API.UltimateQOLAPI`, `UltimateQOLAPI.ModuleIds`, and `ChairAccessMode` (`0..7` frozen)
- **Saved DefNames:** `JobDef`, `WorkGiverDef`, and `DesignationDef` identifiers listed in [`DevKit/API_GUIDE.md`](DevKit/API_GUIDE.md)

---

## Feedback & Issues / Обратная связь

Choose the relevant form below / Выберите нужную форму:

| Action / Действие | Description / Описание | Form Link / Ссылка |
|---|---|:---:|
| 🐛 **Bug Report / Багрепорт** | Game errors, crashes, broken jobs or visual glitches / Ошибки в игре, сломанные задачи или баги | [**Open Bug Report**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Compatibility / Совместимость** | Request integration, exemptions, or report conflicts with other mods / Запрос поддержки мода или правка конфликта | [**Request Compat**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |

### How to attach the 1-click diagnostic report / Как прикрепить отчёт:
1. Open **Options → Mod Settings → Ultimate QOL → Compatibility** *(Настройки модов → Ultimate QOL → Совместимость)*.
2. Click **Copy Full Diagnostic Report** *(Скопировать полный отчёт)* — this copies module states, errors, recent action trace, scene snapshot, Harmony overlaps, portable `UQOL_CFG_V1:...` config, and active mod list.
3. Paste the clipboard contents directly into the issue description!
