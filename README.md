# Ultimate QOL — Modder DevKit & Issue Tracker

[![RimWorld 1.7](https://img.shields.io/badge/RimWorld-1.7%20(Waylith)-blue.svg)](https://rimworldgame.com/)
[![API](https://img.shields.io/badge/API-1.3.0-green.svg)](DevKit/API_GUIDE.md)
[![Workshop](https://img.shields.io/badge/Steam-Workshop%203865049272-orange.svg)](https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272)
[![Discord](https://img.shields.io/badge/Discord-Join%20Community-5865F2?logo=discord&logoColor=white)](https://discord.gg/33n8GmnjsR)

[🇷🇺 Читать на русском](#русский) | [🇬🇧 Read in English](#english)

---

## Русский

Официальный репозиторий документации для мододелов, примеров интеграции и трекера обратной связи мода **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Обратите внимание:** данный репозиторий намеренно содержит только документацию по API, шаблоны интеграции для других авторов и формы для багрепортов. Приватный исходный код рантайма мода здесь не публикуется.

- **Страница в Steam Workshop:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **Discord-сервер:** https://discord.gg/33n8GmnjsR (канал `#feedback` для живого общения и предложений)
- **Целевая версия:** RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith)
- **Руководства для разработчиков:**
  - [🇷🇺 Полная русская документация по API и DevKit (API 1.3.0)](DevKit/API_GUIDE_RU.md)
  - [🇬🇧 English API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)
- **Готовые примеры кода:** папка [`Examples/`](Examples/)

### Замороженные контракты совместимости (`1.x`)

Разработчики сторонних модов могут опираться на неизменность следующих контрактов на протяжении всей ветки `1.x`:

- **Идентификатор мода:** `Venenum.UltimateQOL` (для использования в `MayRequire="Venenum.UltimateQOL"` и `IfModActive="Venenum.UltimateQOL"`).
- **Идентификаторы патчей Harmony:** `Venenum.UltimateQOL.<ModuleId>` и `Venenum.UltimateQOL.Diagnostics`.
- **XML-расширение:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`).
- **Публичный C# API:** `UltimateQOL.API.UltimateQOLAPI`, константы `UltimateQOLAPI.ModuleIds` и перечисление режимов стульев `ChairAccessMode` (числовые значения `0..7` зафиксированы в сохранениях).
- **Имена Def в сохранениях:** `JobDef`, `WorkGiverDef` и `DesignationDef`, перечисленные в [руководстве по API](DevKit/API_GUIDE_RU.md).

### Обратная связь, обсуждение и багрепорты

Выберите удобный способ связи:

| Канал связи | Для чего использовать | Ссылка |
|---|---|:---:|
| 💬 **Discord (`#feedback`)** | Обсуждение мода, предложений, вопросов по настройке и живой контакт | [**Присоединиться к Discord**](https://discord.gg/33n8GmnjsR) |
| 🐛 **Багрепорт (GitHub)** | Ошибки в игре, вылеты, сломанные задачи или визуальные баги | [**Открыть багрепорт**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Совместимость (GitHub)** | Запрос интеграции, добавление исключений или конфликт со сторонним модом | [**Запросить совместимость**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |

#### Как прикрепить диагностический отчёт в 1 клик:
1. В игре перейдите в: **Настройки → Настройки модов → Ultimate QOL → Совместимость**.
2. Нажмите кнопку **«Скопировать полный отчёт»** — в буфер обмена скопируются состояния всех 32 модулей, журнал ошибок, трассировка последних 30 действий, снимок текущей сцены, радар пересечений Harmony, портативная строка настроек `UQOL_CFG_V1:...` и активный список модов.
3. Вставьте содержимое буфера в тему на GitHub или отправьте в канал `#feedback` в Discord!

---

## English

Official repository for modder documentation, integration examples, and issue tracking for **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Note:** This repository intentionally contains only modder documentation, integration examples, and issue templates — not the mod's private runtime source code.

- **Steam Workshop Page:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **Discord Community:** https://discord.gg/33n8GmnjsR (`#feedback` channel for discussions and ideas)
- **Target Platform:** RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith)
- **Modder Guides:**
  - [🇬🇧 English API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)
  - [🇷🇺 Russian API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE_RU.md)
- **Ready-to-Use Examples:** [`Examples/`](Examples/) directory

### Frozen Compatibility Guarantees (`1.x`)

Mod authors integrating with `Venenum.UltimateQOL` can rely on these contracts remaining strictly stable across all `1.x` updates:

- **Package Identifier:** `Venenum.UltimateQOL` (safe for `MayRequire="Venenum.UltimateQOL"` and `IfModActive="Venenum.UltimateQOL"`).
- **Harmony Owner Identifiers:** `Venenum.UltimateQOL.<ModuleId>` and `Venenum.UltimateQOL.Diagnostics`.
- **XML ModExtension:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`).
- **Public C# API:** `UltimateQOL.API.UltimateQOLAPI`, `UltimateQOLAPI.ModuleIds` constants, and `ChairAccessMode` enum (underlying integer values `0..7` are frozen for save stability).
- **Saved DefNames:** All `JobDef`, `WorkGiverDef`, and `DesignationDef` identifiers documented in the [API Guide](DevKit/API_GUIDE.md).

### Feedback, Discussions & Issues

Choose your preferred platform:

| Platform | Best For | Link |
|---|---|:---:|
| 💬 **Discord (`#feedback`)** | General discussion, ideas, feature requests, and community chat | [**Join Discord**](https://discord.gg/33n8GmnjsR) |
| 🐛 **Bug Report (GitHub)** | In-game errors, crashes, broken jobs, or UI anomalies | [**Open Bug Report**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Compatibility (GitHub)** | Integration requests, exemption registrations, or patch conflicts | [**Request Compat**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |

#### How to attach the 1-click diagnostic report:
1. In-game, navigate to: **Options → Mod Settings → Ultimate QOL → Compatibility**.
2. Click **Copy Full Diagnostic Report** — this copies the statuses of all 32 modules, captured runtime errors, the last 30 action traces, a scene snapshot, Harmony patch overlaps, the portable `UQOL_CFG_V1:...` config string, and the active mod load order.
3. Paste your clipboard directly into a GitHub issue or drop it into the `#feedback` channel on Discord!
