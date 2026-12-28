# Ultimate QOL — История изменений / Changelog

[🇷🇺 Русский](#русский) | [🇬🇧 English](#english)

Формат основан на стандарте [Keep a Changelog](https://keepachangelog.com/).  
Формула версии мода: `{Релиз}.{Заменённые базовые моды}.{Собственные UI-текстуры}` (сейчас `0.88.6`).

---

## Русский

## [0.88.6 Beta] — 2026-12-28

Первый публичный бета-релиз для RimWorld 1.7 (движок Waylith, .NET 10, Harmony 3).

### Сводка релиза
- **32 модульные механики** в 4 категориях:
  - 26 модулей QoL и ИИ (`DefaultEnabled = true` — чистый комфорт без читов и вмешательства в баланс).
  - 5 модулей Баланса и правил (`DefaultEnabled = false` — вкусовые и балансные настройки, включаются игроком по желанию).
  - 1 модуль Производительности (безопасная очистка мёртвых пешек мира и логов без риска для сейвов).
- **88 базовых модов заменено** (эквивалентно 100 модам при подсчёте с отдельными русификаторами).
- **Публичный API 1.3.0 для мододелов** (`UltimateQOLAPI`, XML-тег `UQOLModExtension`, неизменные строковые `ModuleIds`, полный API доступа к сиденьям и столам `ChairAccessMode`).
- **Полная встроенная двуязычная локализация** (Русский и English из коробки, без необходимости во внешних русификаторах).
- **6 собственных векторных UI-иконок** (`AllowAll`, `CleaningPriority`, `ChairOwnership`, `Limits`, `EnterHere`, `UpgradePower`).

### Архитектурные особенности и ядро
- **Auto-Yield 2.0 и Partial Yield:** автоматическое распознавание активных сторонних модов. Модуль вежливо уступает стороннему моду целиком либо отключает только перекрывающиеся под-функции (частичная уступка), сохраняя остальной функционал активным.
- **Точечный Force Override (Перехват):** позволяет игроку перебить внешний мод в один клик. При этом Harmony-патчи чужого мода снимаются **строго с тех методов, которые патчит наш модуль**, не ломая остальную логику чужого мода.
- **Окно «Источники и расширения»:** наглядное внутриигровое окно с авторами оригиналов, историей изменений ванили 1.5–1.7 и эксклюзивными авторскими доработками Ultimate QOL.
- **Живая диагностика и радар пересечений:** сканирование пересечений Harmony с чужими модами в реальном времени, автоматический перехват ошибок, снимок сцены и копирование отчёта совместимости в 1 клик (`UQOL_CFG_V1:...`).
- **Схема настроек с защитой обновлений:** версионированное сохранение через Scribe (`SettingsVersion = 2`) с миграциями ключей и автоматической очисткой устаревших параметров.

### Состав модулей среза 0.88.6

#### Модули QoL и ИИ (26 шт., включены по умолчанию)
1. **Свободная скорость при угрозах** (`QoL.UnlockThreatSpeed`) — разблокировка скоростей 2x/3x во время рейдов и пожаров с сохранением стандартной автопаузы.
2. **Фильтр всплывающих значков** (`QoL.HideFloatingIcons`) — выборочное скрытие «Zzz» сна, крестов лечения, сердечек ласки и облачек общения.
3. **Свободные дверные проёмы** (`QoL.ClearDoorways`) — запрет выкладки и падения предметов на клетки дверей и калиток.
4. **Естественное очищение карты** (`QoL.NaturalFilthCleanup`) — смывание всех видов грязи осадками и регулируемый максимальный срок жизни пятен.
5. **Единая умная уборка** (`QoL.SmartCleaning`) — множитель скорости уборки (1x–5x), умный автоприоритет комнат, менеджер зон с палитрой из 12 цветов, уборка перед готовкой/крафтом/сном и запрет расчистки снега в метель.
6. **Массовые приказы и разрешение** (`QoL.MassOrders`) — кнопка «Разрешить всё» (`Shift+U`) с защитой от трупов и тумана войны, плюс авто-разрешение трупов диких и агрессивных животных.
7. **Умная кухня и скоропортящееся** (`QoL.SmartKitchenAndFood`) — точный математический учёт отравленных порций в стопках, приоритет скоропортящихся грузов, изоляция блюд с человечиной/насекомыми и доставка целых стопок к верстаку.
8. **Умная забота и автономность** (`QoL.SmartCareAndAutonomy`) — угощение больных соц-радостями, прогулки на свежем воздухе, укрытие от непогоды, мгновенное настроение в наркополитике, досуг/паёк в лишние часы сна (порог 80%) и интеграция с Dubs Bad Hygiene.
9. **Игнорирование прохожих при стройке** (`QoL.IgnorePassersBy`) — строители не прерываются из-за идущих мимо пешек, с безопасным сдвигом стоячих пешек при достройке стены.
10. **Приватность и доступ к сиденьям** (`QoL.ChairOwnership`) — 8 режимов доступа к стульям/креслам/диванам, пакетная настройка сидений на обеденных столах, фильтр по жильцам комнаты и C# API правил.
11. **Авто-расписание для «Сов»** (`QoL.AutoNightOwlSchedule`) — автоматический ночной график для черты «Сова», генов светочувствительности Biotech и мема «Тьма» Ideology.
12. **Быстрые приказы по ПКМ** (`QoL.QuickPawnCommands`) — принудительное исследование стола, отдых и сон по клику мыши (одиночные и групповые).
13. **Умное энергосбережение** (`QoL.SmartPowerSaving`) — автовыключение напольных и настенных ламп в пустых/спящих комнатах, дневное гашение уличных фонарей и деликатный режим ожидания верстаков/ТВ.
14. **Предупреждения электросети** (`QoL.PowerAlerts`) — нулевая фоновая нагрузка: алерты об отключённых генераторах, разряде батарей, риске КЗ под дождём, нехватке/перерасходе топлива и перекрытии ветряков.
15. **Умное строительство и разбор** (`QoL.SmartConstruction`) — строители не замуровывают углы и не запирают пешек в карманах, автоснятие тонких крыш перед сносом опор и удаление толстых крыш при обвале.
16. **Умная замена и стройка из инвентаря** (`QoL.SmartReplaceAndBuild`) — подтягивание материалов из инвентаря строителя и вьючных животных, удержание старых построек до приноса ресурсов, чертежи по камню/воде и сохранение настроек при замене.
17. **Умная ферма** (`QoL.SmartFarming`) — авто-вырубка фитофтороза и переключатель «Разрешить сбор» на грядках и гидропонике.
18. **Умная логистика и инвентарь** (`QoL.SmartHaulingAndInventory`) — многопредметная переноска в инвентаре, сохранение вещей при нокдауне/смерти, доставка покупок торговцами и попутные ближние задачи.
19. **Умные склады и стаки** (`QoL.SmartStorageAndStacks`) — пустой фильтр новых полок, множители стаков по категориям (честный дефолт 1x), окно лимитов/порога пополнения и сохранение содержимого при снятии полок.
20. **Умная медицина и спасение** (`QoL.SmartMedicineAndRescue`) — стабилизация кровотечений в поле, перенос раненых в кровать, спасение истекающих кровью, умный выбор уровня лекарств и повторная перевязка.
21. **Оборона, тактика и безопасность** (`QoL.TacticalCombatAndSafety`) — сохраняемые личные боевые позиции колонистов, автономный режим «Найти и уничтожить», успокоение нервных срывов через Общение и быстрое тушение огня перекатом.
22. **Жизнь колонии** (`QoL.SmartBehaviorAndColony`) — автовыбор следующего дешёвого исследования, спальные мешки вне базы, ручной запуск вечеринок, метка входа караванов и приглашение родственников.
23. **Дополнительные приказы** (`QoL.AllowToolExtra`) — «Срочно перенести», «Выбрать похожие» (Shift = вся карта), «Добыть всю жилу» (BFS-лимит 180 кл.) и «Добить» поверженных.
24. **Камера, скорость 4x и управление** (`QoL.CameraSpeedAndControls`) — разблокировка скорости 4x (клавиша 4), расширенный зум, слежение за целью (Home), дальность оружия (R) и обратные команды ПКМ.
25. **Визуальные индикаторы и цвета** (`QoL.VisualIndicatorsAndColors`) — всплывающий урон, цвета качества предметов, цвета редкости черт, бейдж переполнения потребностей (&gt;100%) и цветная полоска настроения.
26. **Полировка UI и сообщения** (`QoL.UIPolishAndAlerts`) — сдвиг верхних сообщений под портреты колонистов, всплывающее оповещение о росте навыка, мод-источник в карточке предмета и скрытие панели ресурсов.

#### Модули Баланса и правил (5 шт., выключены по умолчанию)
27. **Без штрафа за потревоженный сон** (`Balance.IgnoreDisturbedSleep`) — отмена негативной мысли «Плохо спал(а)».
28. **Огнеупорные металлы и кабели** (`Balance.FireproofMetals`) — горючесть металлов и электрокабелей снижена до 0%.
29. **Качество построек, снос толстых потолков и край карты** (`Balance.BuildingQualityAndRoofs`) — детерминированное качество по навыку, смещение рангов, ручной снос толстой горной породы в области снятия крыши (множитель труда 4x) и уменьшение запретной полосы карты.
30. **Правила мира, охраны и отношений** (`Balance.WorldAndSocialRules`) — безопасные ловушки для своих, запертые двери для беглых пленников, обнуление минусовой совместимости, запрет случайных родственников, квесты только при наличии связи, защита репутации при чужой вине, терпимость некрасивых пешек и затухание мыслей со временем.
31. **Навыки, порог смерти и предметы** (`Balance.ColonyAndItemTweaks`) — отмена деградации навыков и дневного лимита XP, отмена порога мгновенной смерти, щадящий выпас (оставляет 15% корней), вечное сено, скрытие пальцев под бионикой, бесплатные полы (богатство = 0) и исключение бытовых предметов из оружия.

#### Модули Производительности (1 шт., выключен по умолчанию)
32. **Безопасная очистка сейва и кэша** (`Performance.SaveAndCacheOptimizer`) — очистка мёртвых пешек мира с сохранением родственников, лидеров и квестов, плюс обрезка раздувшихся журналов боёв/общения.

### Статус вынесенных модулей
- **Этап 15 (Тяжёлый энерго- и крафтовый комплекс):** модули `SmartWorkbenches`, `AlignedTurbines`, `PowerUpgrades`, `PowerCheats`, `PowerScalingUtility` и дефы улучшений вынесены в отдельную ветку разработки и **не входят** в релиз `0.88.6 Beta`.

---

## English

## [0.88.6 Beta] — 2026-12-28

First public beta release for RimWorld 1.7 (Waylith Engine, .NET 10, Harmony 3).

### Release Summary
- **32 Modular Features** across 4 categories:
  - 26 QoL & AI modules (`DefaultEnabled = true` — pure convenience without balance disruption or cheats).
  - 5 Balance & Rules modules (`DefaultEnabled = false` — taste & gameplay tweaks, opt-in by player).
  - 1 Performance module (safe world-pawn & combat log cleaner without save corruption risks).
- **88 Standalone Mods Replaced** (equivalent to 100 mods when counting separate Russian translation packs).
- **Public Modder API 1.3.0** (`UltimateQOLAPI`, `UQOLModExtension` XML tag, frozen string `ModuleIds`, full seating access API `ChairAccessMode`).
- **Full Bilingual Localization** (English & Russian built-in without requiring third-party language packs).
- **6 Custom UI Icons** (`AllowAll`, `CleaningPriority`, `ChairOwnership`, `Limits`, `EnterHere`, `UpgradePower`).

### Architecture & Core Engine
- **Auto-Yield 2.0 & Partial Yield:** Automatically detects active overlapping mods. Yields cleanly per-module or per sub-feature, keeping the remainder of the module fully operational.
- **Targeted Force Override:** Allows players to override external mod patches in 1 click. Unpatches conflicting external hooks **strictly on the exact methods patched by our module**, without breaking unrelated external mod features.
- **Origins & Extensions Catalog:** Dedicated in-game window detailing original authors, vanilla 1.5–1.7 changes, and exclusive Ultimate QOL extensions.
- **Live Diagnostics & Harmony Overlap Radar:** Real-time scanning of shared Harmony methods with external mods, error interceptor, scene snapshot, and 1-click diagnostic report copying (`UQOL_CFG_V1:...`).
- **Update-Safe Settings Schema:** Versioned Scribe serialization (`SettingsVersion = 2`) with migration pipeline and automatic cleanup of legacy keys.

### Module Lineup in 0.88.6

#### QoL & AI Modules (26, DefaultEnabled = true)
1. **Unlock Speed During Threats** (`QoL.UnlockThreatSpeed`) — immediate 2x/3x speed selection during raids and hazards.
2. **Floating Icons Filter** (`QoL.HideFloatingIcons`) — selective hiding of sleep Zzz, healing crosses, hearts, and speech bubbles.
3. **Clear Doorways** (`QoL.ClearDoorways`) — blocks item drops and placement in door/gate tiles.
4. **Natural Map Cleanup** (`QoL.NaturalFilthCleanup`) — rain/snow washing for all filth types with configurable wash rate and max lifetime cap.
5. **Unified Smart Cleaning** (`QoL.SmartCleaning`) — 1x–5x cleaning speed, room importance auto-priority, 12-color zone manager, contextual pre-work/sleep/eat cleaning, and bad-weather snow clearing suppression.
6. **Mass Orders & Unforbidding** (`QoL.MassOrders`) — Allow All button (`Shift+U`) with corpse & fog filters, plus auto-allow dead wild/hostile animals.
7. **Smart Kitchen & Food Stacks** (`QoL.SmartKitchenAndFood`) — exact hypergeometric poisoned meal tracking, perishable haul priority, human/insect meal isolation, and full-stack bench delivery.
8. **Smart Care & Autonomy** (`QoL.SmartCareAndAutonomy`) — social joy gifts for sick pawns, outdoor recreation seeking, bad weather sheltering, instant mood in drug policies, sleep recreation (80% threshold + spare meal), and Dubs Bad Hygiene support.
9. **Ignore Passers-By** (`QoL.IgnorePassersBy`) — moving pawns do not interrupt construction, with safe nudge-out when impassable walls finish.
10. **Chair & Seating Access Control** (`QoL.ChairOwnership`) — 8 seating permission modes, dining table batch configuration, room occupant filters, and public C# rules API.
11. **Automatic Night Owl Schedule** (`QoL.AutoNightOwlSchedule`) — night timetable assignment for Night Owls, Biotech UV-sensitive genes, and Ideology Darkness meme.
12. **Quick Right-Click Pawn Orders** (`QoL.QuickPawnCommands`) — right-click forced research, recreation, and sleep commands (single & group).
13. **Smart Power Saving** (`QoL.SmartPowerSaving`) — auto lights off in empty/sleeping rooms, daytime outdoor dimming, and workbench low-power standby.
14. **Power Grid Alerts** (`QoL.PowerAlerts`) — zero-tick alerts for disconnected generators, low batteries, rain short-circuit hazards, low/wasted fuel, and blocked turbines/panels.
15. **Smart Construction & Mining** (`QoL.SmartConstruction`) — prevents sealing off unfinished corners or trapping pawns, auto-removes thin roofs before wall deconstruction, and clears overhead mountain roofs on collapse.
16. **Smart Replace & Build From Inventory** (`QoL.SmartReplaceAndBuild`) — fetches materials directly from builder and pack animal inventories, holds old structures until resources are staged, builds over rock & water, and transfers settings.
17. **Smart Farming** (`QoL.SmartFarming`) — auto-cut blight designations and Allow Harvest toggle for growing zones & hydroponics.
18. **Smart Hauling & Inventory** (`QoL.SmartHaulingAndInventory`) — multi-item inventory hauling, non-spilling inventory on down/death, trader delivery to stockpiles, and nearby routine work prioritization.
19. **Smart Storage & Stacks** (`QoL.SmartStorageAndStacks`) — empty new shelf filters, category stack multipliers (honest 1x default), per-storage item caps/refill thresholds, and storage memory on uninstall.
20. **Smart Medicine & Rescue** (`QoL.SmartMedicineAndRescue`) — field bleeding stabilization, carrying injured colonists to bed, urgent bleeding rescue priority, doctor inventory medicine guard, and re-tending.
21. **Tactical Combat & Safety** (`QoL.TacticalCombatAndSafety`) — saved per-colonist combat positions, autonomous Search & Destroy mode, right-click mental break calming via Social skill, and stop-drop-and-roll fire extinguishing.
22. **Colony Flow** (`QoL.SmartBehaviorAndColony`) — auto-pick cheapest next research, bedroll preference, manual party start, caravan entry marker, and inviting visiting family members.
23. **Extra Orders Pack** (`QoL.AllowToolExtra`) — Haul Urgently, Select Similar (Shift = whole map), Mine Connected vein BFS (180 cap), and Finish Off downed hostiles.
24. **Camera, Speed & Controls** (`QoL.CameraSpeedAndControls`) — native 4x speed unlock (key 4), extended zoom bounds, Follow Me (Home), weapon range overlay (R), and right-click Reverse Commands.
25. **Visual Indicators & Colors** (`QoL.VisualIndicatorsAndColors`) — floating damage numbers, quality label colors, trait rarity colors, need overflow badge (>100%), and colonist portrait mood bar.
26. **UI Polish & Alerts** (`QoL.UIPolishAndAlerts`) — vertical message offset, skill level-up popups, source mod name in Info Cards, and toggleable resource readout.

#### Balance & Rules Modules (5, DefaultEnabled = false)
27. **Ignore Disturbed Sleep** (`Balance.IgnoreDisturbedSleep`) — disables the "Disturbed sleep" mood debuff.
28. **Fireproof Metals & Conduits** (`Balance.FireproofMetals`) — flammability of metals and power conduits set to 0%.
29. **Quality Rules, Thick Roofs & Map Edge** (`Balance.BuildingQualityAndRoofs`) — deterministic skill-based quality, tier offset, manual thick mountain roof removal in roof area (4x work multiplier), and customizable map edge margin.
30. **World, Security & Social Rules** (`Balance.WorldAndSocialRules`) — safe friendly traps, locked doors for escaping prisoners, negative compatibility clamping, no random relatives, comms-dependent quests, not-my-fault goodwill protection, ugly mutual tolerance, and fading mood memories.
31. **Skills, Combat Threshold & Item Rules** (`Balance.ColonyAndItemTweaks`) — disables skill decay and 4000 XP/day cap, removes lethal cumulative damage threshold, grazing preserves 15% plant roots, non-rotting hay, hidden missing fingers under bionics, worthless floors (wealth = 0), and non-weapon classification for misc utility items.

#### Performance Modules (1, DefaultEnabled = false)
32. **Safe Savegame Cleaner & Cache Tools** (`Performance.SaveAndCacheOptimizer`) — relationship/leader/quest-safe dead world-pawn purging and combat/play log trimming on demand or before saving.

### Staging & Excluded Modules
- **Stage 15 (Heavy Power & Workbench Suite):** `SmartWorkbenches`, `AlignedTurbines`, `PowerUpgrades`, `PowerCheats`, `PowerScalingUtility`, and upgrade defs are maintained in a separate branch and **not included** in this 0.88.6 Beta build.
