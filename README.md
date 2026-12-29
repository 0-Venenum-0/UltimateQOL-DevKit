# Ultimate QOL — Modder DevKit & Issue Tracker

[![RimWorld 1.7](https://img.shields.io/badge/RimWorld-1.7%20(Waylith)-blue.svg)](https://rimworldgame.com/)
[![Beta](https://img.shields.io/badge/Version-0.89.3.46%20Beta-blueviolet.svg)](CHANGELOG.md)
[![API](https://img.shields.io/badge/API-1.3.0-green.svg)](DevKit/API_GUIDE.md)
[![Discussions](https://img.shields.io/badge/GitHub-Discussions-0969da?logo=github&logoColor=white)](https://github.com/0-Venenum-0/UltimateQOL-DevKit/discussions)
[![Workshop](https://img.shields.io/badge/Steam-Workshop%203865049272-orange.svg)](https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272)
[![Discord](https://img.shields.io/badge/Discord-Join%20Community-5865F2?logo=discord&logoColor=white)](https://discord.gg/33n8GmnjsR)

[🇷🇺 RU](#русский) | [🇺🇸 EN](#english)

---

## Русский

Официальный репозиторий документации для мододелов, примеров интеграции и трекера обратной связи мода **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Статус публичной беты:** Мод находится на этапе открытого бета-тестирования и активного расширения. Архитектура построена на 100% чистом коде под RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith) с версионированными настройками, защитой сохранений и нулевым фоновым оверхедом на горячих путях.

> **Обратите внимание:** данный репозиторий намеренно содержит документацию по API, шаблоны интеграции для других авторов, историю обновлений, форум обсуждений и формы для багрепортов. Приватный исходный код рантайма мода здесь не публикуется.

- **Страница в Steam Workshop:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **GitHub Discussions:** https://github.com/0-Venenum-0/UltimateQOL-DevKit/discussions (свободные обсуждения, идеи и голосования)
- **Discord-сервер:** https://discord.gg/33n8GmnjsR (канал `#feedback` для живого общения и предложений)
- **Текущая версия:** `0.89.3.46 Beta` — 31 модуль (заменяет 88 базовых модов / 100 с учётом отдельных RU-переводов)
- **Целевая платформа:** RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith Engine)
- **История изменений:** [`CHANGELOG_RU.md`](CHANGELOG_RU.md) (или [`CHANGELOG.md`](CHANGELOG.md) на английском)
- **Руководства для разработчиков:**
  - [🇷🇺 RU — Полная документация по API и DevKit (API 1.3.0)](DevKit/API_GUIDE_RU.md)
  - [🇺🇸 EN — API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)

### Готовые примеры интеграции (`Examples/`)

- [`XML_ModExtension_Example.xml`](Examples/XML_ModExtension_Example.xml) — интеграция без C# через `UQOLModExtension` и `MayRequire`.
- [`SoftBridge_Reflection.cs`](Examples/SoftBridge_Reflection.cs) — мягкая привязка через рефлексию (без жёсткой зависимости от `UltimateQOL.dll`).
- [`ChairOwnership_Integration.cs`](Examples/ChairOwnership_Integration.cs) — прямой C# API для режимов стульев, правил доступа и меню.
- [`LoadFolders_CompatExample.xml`](Examples/LoadFolders_CompatExample.xml) — условная загрузка под-сборки совместимости через `IfModActive`.

### Замороженные контракты совместимости (`1.x`)

Разработчики сторонних модов могут гарантированно опираться на неизменность следующих контрактов:

- **Идентификатор мода:** `Venenum.UltimateQOL` (для использования в `MayRequire="Venenum.UltimateQOL"` и `IfModActive="Venenum.UltimateQOL"`).
- **Идентификаторы патчей Harmony:** `Venenum.UltimateQOL.<ModuleId>` и `Venenum.UltimateQOL.Diagnostics`.
- **XML-расширение:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`).
- **Публичный C# API:** `UltimateQOL.API.UltimateQOLAPI`, константы `UltimateQOLAPI.ModuleIds` и перечисление режимов стульев `ChairAccessMode` (числовые значения `0..7` зафиксированы в сохранениях).
- **Имена Def в сохранениях:** `JobDef`, `WorkGiverDef` и `DesignationDef`, перечисленные в [руководстве по API](DevKit/API_GUIDE_RU.md).

### Статус разработки и этапность

- **Срез 0.89.x:** Активная стабилизация базового набора модулей (31 модуль, объединение инструментов Allow Tool и массовых приказов, расширенная диагностика).
- **Этап 15 (в разработке):** Модули тяжёлого энерго- и верстачного комплекса (`SmartWorkbenches`, `AlignedTurbines`, `PowerUpgrades`, `PowerCheats`) вынесены в отдельную ветку и **не входят** в сборку `0.89.3.46 Beta`.

### Обратная связь, обсуждение и багрепорты

| Канал связи | Для чего использовать | Ссылка |
|---|---|:---:|
| 💬 **GitHub Discussions** | Открытые обсуждения, свободные идеи, вопросы комьюнити и голосования | [**Открыть Discussions**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/discussions) |
| 🎮 **Discord (`#feedback`)** | Живое общение, голосовые каналы, быстрый контакт и скриншоты | [**Присоединиться к Discord**](https://discord.gg/33n8GmnjsR) |
| 🐛 **Багрепорт (GitHub Issues)** | Ошибки в игре, вылеты, сломанные задачи или визуальные баги | [**Открыть багрепорт**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Совместимость (GitHub Issues)** | Запрос интеграции, добавление исключений или конфликт со сторонним модом | [**Запросить совместимость**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |
| 💡 **Предложение (GitHub Issues)** | Структурированное ТЗ на улучшение модуля или новую механику | [**Предложить фичу**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=feature_request.yml) |

#### Как прикрепить диагностический отчёт в 1 клик:
1. В игре перейдите в: **Настройки → Настройки модов → Ultimate QOL → Совместимость**.
2. Нажмите кнопку **«Скопировать полный отчёт»** — в буфер обмена скопируются статусы всех 31 модулей, перехваченные ошибки, трассировка действий, снимок сцены, радар пересечений Harmony, строка настроек `UQOL_CFG_V1:...` и список модов.
3. Вставьте содержимое буфера в Issue на GitHub, в GitHub Discussions или отправьте в канал `#feedback` в Discord.

> **Приватность:** отчёт **не** содержит имени пользователя ОС, путей на диске, паролей или личных данных — его безопасно публиковать в открытых темах.

---

## English

Official repository for modder documentation, integration examples, and issue tracking for **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Public Beta Status:** The mod is in active open beta. Engineered 100% from scratch for RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith Engine) with versioned settings, save stability protections, and zero background tick overhead on hot simulation paths.

> **Note:** This repository intentionally contains only modder documentation, integration examples, changelog notes, community discussions, and issue templates — not the mod's private runtime source code.

- **Steam Workshop Page:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **GitHub Discussions:** https://github.com/0-Venenum-0/UltimateQOL-DevKit/discussions (community chat, Q&A, and feature brainstorming)
- **Discord Community:** https://discord.gg/33n8GmnjsR (`#feedback` channel for live chat and discussions)
- **Current Version:** `0.89.3.46 Beta` — 31 modules (replaces 88 standalone mods / 100 counting separate RU translations)
- **Target Platform:** RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith Engine)
- **Changelog:** [`CHANGELOG.md`](CHANGELOG.md) (or [`CHANGELOG_RU.md`](CHANGELOG_RU.md) in Russian)
- **Modder Guides:**
  - [🇺🇸 EN — API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)
  - [🇷🇺 RU — Russian API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE_RU.md)

### Ready-to-Use Integration Examples (`Examples/`)

- [`XML_ModExtension_Example.xml`](Examples/XML_ModExtension_Example.xml) — zero-C# XML integration via `UQOLModExtension` and `MayRequire`.
- [`SoftBridge_Reflection.cs`](Examples/SoftBridge_Reflection.cs) — soft reflection bridge (no hard reference to `UltimateQOL.dll`).
- [`ChairOwnership_Integration.cs`](Examples/ChairOwnership_Integration.cs) — direct C# API example for seating modes, custom rules, and gizmo menus.
- [`LoadFolders_CompatExample.xml`](Examples/LoadFolders_CompatExample.xml) — conditional compatibility sub-assembly loading via `IfModActive`.

### Frozen Compatibility Guarantees (`1.x`)

Mod authors integrating with `Venenum.UltimateQOL` can rely on these contracts remaining strictly stable across all `1.x` updates:

- **Package Identifier:** `Venenum.UltimateQOL` (safe for `MayRequire="Venenum.UltimateQOL"` and `IfModActive="Venenum.UltimateQOL"`).
- **Harmony Owner Identifiers:** `Venenum.UltimateQOL.<ModuleId>` and `Venenum.UltimateQOL.Diagnostics`.
- **XML ModExtension:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`).
- **Public C# API:** `UltimateQOL.API.UltimateQOLAPI`, `UltimateQOLAPI.ModuleIds` constants, and `ChairAccessMode` enum (underlying integer values `0..7` are frozen for save stability).
- **Saved DefNames:** All `JobDef`, `WorkGiverDef`, and `DesignationDef` identifiers documented in the [API Guide](DevKit/API_GUIDE.md).

### Development Scope & Milestone Staging

- **0.89.x Milestone:** Core module audit and stabilization (31 modules, unified Mass Orders & Allow Tool pack, improved diagnostics).
- **Stage 15 (In Development):** Heavy power grid scaling and workbench upgrade suite (`SmartWorkbenches`, `AlignedTurbines`, `PowerUpgrades`, `PowerCheats`) is maintained separately and **not included** in `0.89.3.46 Beta`.

### Feedback, Discussions & Issues

| Platform | Best For | Link |
|---|---|:---:|
| 💬 **GitHub Discussions** | Open brainstorming, general questions, community polls, and ideas | [**Open Discussions**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/discussions) |
| 🎮 **Discord (`#feedback`)** | Live chat, voice channels, rapid support, and screenshot sharing | [**Join Discord**](https://discord.gg/33n8GmnjsR) |
| 🐛 **Bug Report (GitHub Issues)** | In-game errors, crashes, broken jobs, or UI anomalies | [**Open Bug Report**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Compatibility (GitHub Issues)** | Integration requests, exemption registrations, or patch conflicts | [**Request Compat**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |
| 💡 **Feature Request (GitHub Issues)** | Structured proposals for new mechanics or module enhancements | [**Suggest Feature**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=feature_request.yml) |

#### How to attach the 1-click diagnostic report:
1. In-game, navigate to: **Options → Mod Settings → Ultimate QOL → Compatibility**.
2. Click **Copy Full Diagnostic Report** — this copies statuses of all 31 modules, captured errors, action traces, scene snapshot, Harmony overlaps, the `UQOL_CFG_V1:...` config string, and active mod load order.
3. Paste directly into a GitHub issue, a GitHub Discussion post, or drop it into `#feedback` on Discord.

> **Privacy:** The report contains **no** OS usernames, local paths, credentials, or personal files — it is safe to share publicly.
