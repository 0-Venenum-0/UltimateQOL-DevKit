# Ultimate QOL — Modder DevKit & Issue Tracker

[![RimWorld 1.7](https://img.shields.io/badge/RimWorld-1.7%20(Waylith)-blue.svg)](https://rimworldgame.com/)
[![Beta](https://img.shields.io/badge/Version-0.88.6%20Beta-blueviolet.svg)](CHANGELOG.md)
[![API](https://img.shields.io/badge/API-1.3.0-green.svg)](DevKit/API_GUIDE.md)
[![Workshop](https://img.shields.io/badge/Steam-Workshop%203865049272-orange.svg)](https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272)
[![Discord](https://img.shields.io/badge/Discord-Join%20Community-5865F2?logo=discord&logoColor=white)](https://discord.gg/33n8GmnjsR)

[🇷🇺 RU](#русский) | [🇺🇸 EN](#english)

---

## Русский

Официальный репозиторий документации для мододелов, примеров интеграции и трекера обратной связи мода **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Важно:** мод находится в **бете не просто так** — полноценное тестирование всех 32 модулей, связок и сторонних модлистов **не проводилось**. Возможны баги, конфликты, поломки логики и проблемы с сохранениями; делайте бэкапы перед установкой.

> **Обратите внимание:** данный репозиторий намеренно содержит только документацию по API, шаблоны интеграции для других авторов, историю обновлений и формы для багрепортов. Приватный исходный код рантайма мода здесь не публикуется.

- **Страница в Steam Workshop:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **Discord-сервер:** https://discord.gg/33n8GmnjsR (канал `#feedback` для живого общения и предложений)
- **Текущая версия:** `0.88.6 Beta` — 32 модуля (88 базовых модов / 100 с учётом отдельных RU-переводов)
- **Целевая платформа:** RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith)
- **История изменений и известные ограничения:** [`CHANGELOG.md`](CHANGELOG.md)
- **Руководства для разработчиков:**
  - [🇷🇺 RU — Полная документация по API и DevKit (API 1.3.0)](DevKit/API_GUIDE_RU.md)
  - [🇺🇸 EN — API & DevKit Guide (API 1.3.0)](DevKit/API_GUIDE.md)

### Готовые примеры интеграции (`Examples/`)

- [`XML_ModExtension_Example.xml`](Examples/XML_ModExtension_Example.xml) — интеграция без C# через `UQOLModExtension` и `MayRequire`.
- [`SoftBridge_Reflection.cs`](Examples/SoftBridge_Reflection.cs) — мягкая привязка через рефлексию (без жёсткой зависимости от `UltimateQOL.dll`).
- [`ChairOwnership_Integration.cs`](Examples/ChairOwnership_Integration.cs) — прямой C# API для режимов стульев, правил доступа и меню.
- [`LoadFolders_CompatExample.xml`](Examples/LoadFolders_CompatExample.xml) — условная загрузка под-сборки совместимости через `IfModActive`.

### Замороженные контракты совместимости (`1.x`)

Разработчики сторонних модов могут опираться на неизменность следующих контрактов на протяжении всей ветки `1.x`:

- **Идентификатор мода:** `Venenum.UltimateQOL` (для использования в `MayRequire="Venenum.UltimateQOL"` и `IfModActive="Venenum.UltimateQOL"`).
- **Идентификаторы патчей Harmony:** `Venenum.UltimateQOL.<ModuleId>` и `Venenum.UltimateQOL.Diagnostics`.
- **XML-расширение:** `UltimateQOL.API.UQOLModExtension` (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`).
- **Публичный C# API:** `UltimateQOL.API.UltimateQOLAPI`, константы `UltimateQOLAPI.ModuleIds` и перечисление режимов стульев `ChairAccessMode` (числовые значения `0..7` зафиксированы в сохранениях).
- **Имена Def в сохранениях:** `JobDef`, `WorkGiverDef` и `DesignationDef`, перечисленные в [руководстве по API](DevKit/API_GUIDE_RU.md).

### Статус беты и известные ограничения

- Публичная бета без полного QA-прогона: баги и странное поведение — норма для текущей стадии.
- **Этап 15** (тяжёлые модули по энергосистемам/верстакам) вынесен отдельно и **не входит** в текущую сборку `0.88.6`.
- Пустые Issues отключены — используйте готовые формы ниже (для идей есть отдельный шаблон, а не багрепорт).
- Перед открытием новой темы загляните в [`CHANGELOG.md`](CHANGELOG.md) — возможно, ошибка уже исправлена в свежем патче.

### Обратная связь, обсуждение и багрепорты

| Канал связи | Для чего использовать | Ссылка |
|---|---|:---:|
| 💬 **Discord (`#feedback`)** | Обсуждение мода, вопросы по настройке и быстрый контакт | [**Присоединиться к Discord**](https://discord.gg/33n8GmnjsR) |
| 🐛 **Багрепорт (GitHub)** | Ошибки в игре, вылеты, сломанные задачи или визуальные баги | [**Открыть багрепорт**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Совместимость (GitHub)** | Запрос интеграции, добавление исключений или конфликт со сторонним модом | [**Запросить совместимость**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |
| 💡 **Идея / Предложение (GitHub)** | Пожелания по новым функциям и улучшениям текущих модулей | [**Предложить идею**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=feature_request.yml) |

#### Как прикрепить диагностический отчёт в 1 клик:
1. В игре перейдите в: **Настройки → Настройки модов → Ultimate QOL → Совместимость**.
2. Нажмите кнопку **«Скопировать полный отчёт»** — в буфер обмена скопируются состояния всех 32 модулей, журнал ошибок, трассировка последних 30 действий, снимок текущей сцены, радар пересечений Harmony, портативная строка настроек `UQOL_CFG_V1:...` и активный список модов.
3. Вставьте содержимое буфера в тему на GitHub или отправьте в канал `#feedback` в Discord!

> **Приватность:** отчёт **не** содержит имени пользователя ОС, путей на диске, токенов или личных файлов — его безопасно публиковать в открытых темах.

---

## English

Official repository for modder documentation, integration examples, and issue tracking for **Ultimate QOL** (`PackageId: Venenum.UltimateQOL`).

> **Important:** This mod is in **beta for a reason** — full QA and broad compatibility testing across all 32 modules and third-party modlists **has not been performed**. Expect bugs, conflicts, edge-case breakage, and save risks; back up your saves.

> **Note:** This repository intentionally contains only modder documentation, integration examples, changelog notes, and issue templates — not the mod's private runtime source code.

- **Steam Workshop Page:** https://steamcommunity.com/sharedfiles/filedetails/?id=3865049272
- **Discord Community:** https://discord.gg/33n8GmnjsR (`#feedback` channel for discussions and ideas)
- **Current Version:** `0.88.6 Beta` — 32 modules (88 standalone mods / 100 counting separate RU translations)
- **Target Platform:** RimWorld 1.7 (.NET 10 / Harmony 3 / Waylith)
- **Changelog & Known Limitations:** [`CHANGELOG.md`](CHANGELOG.md)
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

### Beta Status & Known Notes

- Public beta without full QA coverage: rough edges and regressions are expected.
- **Stage 15** (heavy workbench/power modules) is kept separate and is **not included** in `0.88.6`.
- Blank issues are disabled; use the structured forms below (ideas have their own template instead of reusing bug reports).
- Before filing a new issue, check [`CHANGELOG.md`](CHANGELOG.md) to see if it was already addressed in a recent patch.

### Feedback, Discussions & Issues

| Platform | Best For | Link |
|---|---|:---:|
| 💬 **Discord (`#feedback`)** | General discussion, setup questions, and community chat | [**Join Discord**](https://discord.gg/33n8GmnjsR) |
| 🐛 **Bug Report (GitHub)** | In-game errors, crashes, broken jobs, or UI anomalies | [**Open Bug Report**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=bug_report.yml) |
| 🧩 **Compatibility (GitHub)** | Integration requests, exemption registrations, or patch conflicts | [**Request Compat**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=compat_request.yml) |
| 💡 **Feature Request (GitHub)** | Ideas and QoL enhancement proposals | [**Suggest Feature**](https://github.com/0-Venenum-0/UltimateQOL-DevKit/issues/new?template=feature_request.yml) |

#### How to attach the 1-click diagnostic report:
1. In-game, navigate to: **Options → Mod Settings → Ultimate QOL → Compatibility**.
2. Click **Copy Full Diagnostic Report** — this copies the statuses of all 32 modules, captured runtime errors, the last 30 action traces, a scene snapshot, Harmony patch overlaps, the portable `UQOL_CFG_V1:...` config string, and the active mod load order.
3. Paste your clipboard directly into a GitHub issue or drop it into the `#feedback` channel on Discord!

> **Privacy:** The report contains **no** OS usernames, local file paths, tokens, or personal files — it is safe to share publicly.
