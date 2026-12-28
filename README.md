# Ultimate QOL — Modder DevKit & Issue Tracker

[![RimWorld 1.7](https://img.shields.io/badge/RimWorld-1.7%20(Waylith)-blue.svg)](https://rimworldgame.com/)
[![Beta](https://img.shields.io/badge/Version-0.88.6%20Beta-blueviolet.svg)](CHANGELOG.md)
[![API](https://img.shields.io/badge/API-1.3.0-green.svg)](DevKit/API_GUIDE.md)
[![Workshop](https://img.shields.io/badge/Steam-Workshop%203865049272-orange.svg)](https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272)
[![Discord](https://img.shields.io/badge/Discord-Join%20Community-5865F2?logo=discord&logoColor=white)](https://discord.gg/33n8GmnjsR)

[🇷🇺 Читать на русском](#русский) | [🇺🇸 Read in English](#english)

---

## Русский

Официальный репозиторий документации для мододелов, примеров интеграции и трекера обратной связи мода **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Обратите внимание:** данный репозиторий намеренно содержит только документацию по API, шаблоны интеграции для других авторов, историю обновлений и формы для багрепортов. Приватный исходный код рантайма мода здесь не публикуется.

⚠️ **ВАЖНО: СТАТУС БЕТЫ И ТЕСТИРОВАНИЕ**
Мод находится в **активной публичной бете**, и статус беты здесь — не формальность. Полное сквозное тестирование всех 32 модулей в комбинации с сотнями сторонних модов **не проводилось** силами одного автора. Стабильность полируется исключительно на основе ваших отчётов! Возможны непредвиденные баги, конфликты и вылеты. Обязательно делайте бэкапы сохранений.

- **Страница в Steam Workshop:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **Discord-сервер:** https://discord.gg/33n8GmnjsR (канал `#feedback` для живого общения и предложений)
- **Текущая версия:** `0.88.6 Beta` — 32 модуля (88 базовых модов / 100 с учётом отдельных RU-переводов)
- **Целевая платформа:** RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith)
- **История изменений и известные ограничения:** [`CHANGELOG.md`](CHANGELOG.md)
- **Руководства для разработчиков:**
  - [🇷🇺 Полная русская документация по API и DevKit (API 1.3.0)](DevKit/API_GUIDE_RU.md)
  - [🇺🇸 English API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)

---

### Готовые примеры интеграции (`Examples/`)

- [`XML_ModExtension_Example.xml`](Examples/XML_ModExtension_Example.xml) — интеграция без C# через `UQOLModExtension` и `MayRequire`.
- [`SoftBridge_Reflection.cs`](Examples/SoftBridge_Reflection.cs) — мягкая привязка через рефлексию (без жёсткой зависимости от `UltimateQOL.dll`).
- [`ChairOwnership_Integration.cs`](Examples/ChairOwnership_Integration.cs) — прямой C# API для режимов стульев, правил доступа и меню.
- [`LoadFolders_CompatExample.xml`](Examples/LoadFolders_CompatExample.xml) — условная загрузка под-сборки совместимости через `IfModActive`.

---

### Замороженные контракты совместимости (`1.x`)

Разработчики сторонних модов могут опираться на неизменность следующих контрактов на протяжении всей ветки `1.x`:

- **Идентификатор мода:** `Venenum.UltimateQOL` (для использования в `MayRequire="Venenum.UltimateQOL"` и `IfModActive="Venenum.UltimateQOL"`).
- **Идентификаторы патчей Harmony:** `Venenum.UltimateQOL.<ModuleId>` и `Venenum.UltimateQOL.Diagnostics`.
- **XML-расширение:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`).
- **Публичный C# API:** `UltimateQOL.API.UltimateQOLAPI`, константы `UltimateQOLAPI.ModuleIds` и перечисление режимов стульев `ChairAccessMode` (числовые значения `0..7` зафиксированы в сохранениях).
- **Имена Def в сохранениях:** `JobDef`, `WorkGiverDef` и `DesignationDef`, перечисленные в [руководстве по API](DevKit/API_GUIDE_RU.md).

---

### Статус беты и известные ограничения

- Мод находится в **публичной бете** — активно собираются багрепорты и полируются модули.
- **Этап 15** (тяжёлые модули по энергосистемам/верстакам) вынесен отдельно и **не входит** в текущую сборку `0.88.6`.
- Перед открытием новой темы загляните в [`CHANGELOG.md`](CHANGELOG.md) — возможно, ошибка уже исправлена в свежем патче.

---

### Обратная связь, багрепорты и идеи

> 🛑 **Пожалуйста, не открывайте пустые Issues без логов и подробного описания!** Пустые тикеты и запросы без контекста будут закрываться автоматически. 
> Для предложений и идей используйте предназначенные для этого площадки.

| Способ связи | Для чего использовать | Ссылка |
|---|---|:---:|
| 💬 **Discord (`#feedback`)** | Обсуждение мода, вопросы по настройке, быстрый контакт и идеи | [**Присоединиться к Discord**](https://discord.gg/33n8GmnjsR) |
| 💡 **Обсуждения / Идеи (GitHub)** | Предложения новых функций, улучшения, обсуждение фич | [**Перейти в Discussions**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/discussions) |
| 🐛 **Багрепорт (GitHub)** | Ошибки, вылеты, сломанные задачи или визуальные баги (строго по форме!) | [**Открыть багрепорт**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Совместимость (GitHub)** | Запрос интеграции, добавление исключений или конфликт со сторонним модом | [**Запросить совместимость**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |

#### Как прикрепить диагностический отчёт в 1 клик:
1. В игре перейдите в: **Настройки → Настройки модов → Ultimate QOL → Совместимость**.
2. Нажмите кнопку **«Скопировать полный отчёт»** — в буфер обмена скопируются состояния всех 32 модулей, журнал ошибок, трассировка последних 30 действий, снимок текущей сцены, радар пересечений Harmony, портативная строка настроек `UQOL_CFG_V1:...` и активный список модов.
3. Вставьте содержимое буфера в тему на GitHub или отправьте в канал `#feedback` в Discord!

> **Приватность:** отчёт **не** содержит имени пользователя ОС, путей на диске, токенов или личных файлов — его безопасно публиковать в открытых темах.

---

## English

Official repository for modder documentation, integration examples, and issue tracking for **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Note:** This repository intentionally contains only modder documentation, integration examples, changelog notes, and issue templates — not the mod's private runtime source code.

⚠️ **IMPORTANT: BETA STATUS & TESTING DISCLAIMER**
This mod is in an **active public beta**, and beta means beta. Comprehensive QA or integration testing across the hundreds of potential RimWorld mods has **NOT** been performed beforehand. Stability relies on ongoing community field tests and user feedback. Expect bugs, conflicts, or edge-case crashes. Always back up your saves!

- **Steam Workshop Page:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **Discord Community:** https://discord.gg/33n8GmnjsR (`#feedback` channel for discussions and ideas)
- **Current Version:** `0.88.6 Beta` — 32 modules (88 standalone mods / 100 counting separate RU translations)
- **Target Platform:** RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith)
- **Changelog & Known Limitations:** [`CHANGELOG.md`](CHANGELOG.md)
- **Modder Guides:**
  - [🇺🇸 English API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)
  - [🇷🇺 Russian API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE_RU.md)

---

### Ready-to-Use Integration Examples (`Examples/`)

- [`XML_ModExtension_Example.xml`](Examples/XML_ModExtension_Example.xml) — zero-C# XML integration via `UQOLModExtension` and `MayRequire`.
- [`SoftBridge_Reflection.cs`](Examples/SoftBridge_Reflection.cs) — soft reflection bridge (no hard reference to `UltimateQOL.dll`).
- [`ChairOwnership_Integration.cs`](Examples/ChairOwnership_Integration.cs) — direct C# API example for seating modes, custom rules, and gizmo menus.
- [`LoadFolders_CompatExample.xml`](Examples/LoadFolders_CompatExample.xml) — conditional compatibility sub-assembly loading via `IfModActive`.

---

### Frozen Compatibility Guarantees (`1.x`)

Mod authors integrating with `Venenum.UltimateQOL` can rely on these contracts remaining strictly stable across all `1.x` updates:

- **Package Identifier:** `Venenum.UltimateQOL` (safe for `MayRequire="Venenum.UltimateQOL"` and `IfModActive="Venenum.UltimateQOL"`).
- **Harmony Owner Identifiers:** `Venenum.UltimateQOL.<ModuleId>` and `Venenum.UltimateQOL.Diagnostics`.
- **XML ModExtension:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`).
- **Public C# API:** `UltimateQOL.API.UltimateQOLAPI`, `UltimateQOLAPI.ModuleIds` constants, and `ChairAccessMode` enum (underlying integer values `0..7` are frozen for save stability).
- **Saved DefNames:** All `JobDef`, `WorkGiverDef`, and `DesignationDef` identifiers documented in the [API Guide](DevKit/API_GUIDE.md).

---

### Beta Status & Known Notes

- The mod is currently in **public beta** — bug reports and compatibility feedback are actively triaged.
- **Stage 15** (heavy workbench/power modules) is kept separate and is **not included** in `0.88.6`.
- Before filing a new issue, check [`CHANGELOG.md`](CHANGELOG.md) to see if it was already addressed in a recent patch.

---

### Feedback, Discussions & Issues

> 🛑 **Please do NOT open empty issues without logs or clear context!** Blank issues and vague complaints will be closed immediately.
> Use GitHub Discussions or Discord for suggestions, feature requests, and brainstorming.

| Platform | Best For | Link |
|---|---|:---:|
| 💬 **Discord (`#feedback`)** | General discussion, setup questions, quick help, and ideas | [**Join Discord**](https://discord.gg/33n8GmnjsR) |
| 💡 **Discussions / Ideas (GitHub)** | Feature requests, QoL enhancement ideas, and proposals | [**Go to Discussions**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/discussions) |
| 🐛 **Bug Report (GitHub)** | In-game errors, crashes, broken jobs, or UI anomalies (template required) | [**Open Bug Report**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Compatibility (GitHub)** | Integration requests, exemption registrations, or patch conflicts | [**Request Compat**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |

#### How to attach the 1-click diagnostic report:
1. In-game, navigate to: **Options → Mod Settings → Ultimate QOL → Compatibility**.
2. Click **Copy Full Diagnostic Report** — this copies the statuses of all 32 modules, captured runtime errors, the last 30 action traces, a scene snapshot, Harmony patch overlaps, the portable `UQOL_CFG_V1:...` config string, and the active mod load order.
3. Paste your clipboard directly into a GitHub issue or drop it into the `#feedback` channel on Discord!

> **Privacy:** The report contains **no** OS usernames, local file paths, tokens, or personal files — it is safe to share publicly.
