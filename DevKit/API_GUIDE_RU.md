[API_GUIDE_RU.md](https://github.com/user-attachments/files/36976969/API_GUIDE_RU.md)
# Ultimate QOL — Памятка для мододелов (API 1.3.0)

- **PackageId мода:** `Venenum.UltimateQOL`
- **Платформа:** RimWorld 1.7 (.NET 10 / C# / Harmony 3)
- **Сборка с API:** `UltimateQOL.dll` (`namespace UltimateQOL.API`)
- **Версия API:** `1.3.0`

---

## 1. Замороженные контракты (гарантия сохранности в ветке 1.x)

Даже при рефакторинге внутренностей или добавлении новых модулей (например, Этапа 15), сторонние разработчики получают гарантию на неизменность следующих контрактов:

1. **Идентификатор мода и Harmony-метки**
   - `PackageId`: `Venenum.UltimateQOL` (для `MayRequire="Venenum.UltimateQOL"` и `IfModActive="Venenum.UltimateQOL"`).
   - Имена патчей Harmony: `Venenum.UltimateQOL.<ModuleId>` (например, `Venenum.UltimateQOL.QoL.ChairOwnership`) и `Venenum.UltimateQOL.Diagnostics` — на них можно опираться через `[HarmonyBefore]` / `[HarmonyAfter]`.
2. **XML-тег `UQOLModExtension`**
   - Полное имя: `UltimateQOL.API.UQOLModExtension`.
   - Имена всех 6 полей (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`) никогда не переименуются и не удалятся в `1.x`.
3. **Имена Def'ов в сейвах**
   - `JobDef`: `UQOL_DeliverFromInventory`, `UQOL_HaulToInventory`, `UQOL_UnloadHauledInventory`, `UQOL_CarryInjuredPawn`, `UQOL_CalmDownPawn`, `UQOL_StopDropAndRoll`, `UQOL_FinishOffJob`.
   - `WorkGiverDef`: `UQOL_UnloadInventoryHaul`, `UQOL_HaulUrgentlyWork`, `UQOL_FinishOffWork`.
   - `DesignationDef`: `UQOL_HaulUrgently`, `UQOL_FinishOff`.
4. **Режимы стульев `ChairAccessMode`**
   - Числа `0..7` сохраняются в сейвах игроков и не поменяются (новые режимы могут добавляться только с номерами `>= 8`).
5. **Все 31 актуальный `ModuleId` (`UltimateQOLAPI.ModuleIds`)**
   - Строковые ID модулей заморожены (они же используются в настройках игроков и в публичном API).
   - **Устаревший псевдоним:** `ModuleIds.AllowToolExtra` (`"QoL.AllowToolExtra"`) помечен `[Obsolete]` после объединения в `"QoL.MassOrders"`, но продолжает работать как прозрачный прокси в `IsModuleActive`, `IsModuleYielded` и `IsModuleForceOverridden`.
6. **Безопасность порядка загрузки и чужих ошибок**
   - Методы `Register*` можно вызывать **в любой момент** (до или после старта `Ultimate QOL`) — кэши сбрасываются сами, а `Balance.FireproofMetals` и `QoL.SmartPowerSaving` тут же подхватывают новые предметы.
   - Если код стороннего мода в правиле или событии упадёт с ошибкой, ошибка попадёт в лог один раз (`Log.ErrorOnce`), но не уронит ни `Ultimate QOL`, ни другие моды.

---

## 2. Вариант А — Интеграция только через XML (без C#)

Любой мод на постройки, двери или металлы может добавить себе в XML блок `UQOLModExtension` с `MayRequire="Venenum.UltimateQOL"`. Если у игрока не стоит Ultimate QOL, RimWorld просто проигнорирует этот блок без ошибок.

| Поле в XML | Тип | По умолчанию | Что делает |
|---|---|---|---|
| `nonBurnableMetal` | `bool` | `false` | Делает предмет/материал негорючим при включённом `Balance.FireproofMetals`. |
| `exemptFromClearDoorways` | `bool` | `false` | Разрешает выкладывать и ронять предметы в эту дверь/арку (`QoL.ClearDoorways`). |
| `exemptFromContextualCleaning` | `bool` | `false` | Запрещает пешкам убирать комнату перед/после работы на этом станке или кровати (`QoL.SmartCleaning`). |
| `exemptFromLightsOut` | `bool` | `false` | Запрещает автоматически выключать эту лампу или переводить прибор в ожидание (`QoL.SmartPowerSaving`). |
| `exemptFromInventoryHauling` | `bool` | `false` | Запрещает убирать этот предмет в инвентарь при переноске, стройке и прерывании задач (`QoL.SmartHaulingAndInventory`, `QoL.SmartReplaceAndBuild`, `QoL.SmartKitchenAndFood`). |
| `exemptFromChairOwnership` | `bool` | `false` | Исключает это сиденье из кнопок доступа и проверок `QoL.ChairOwnership`. |

Пример в XML:

```xml
<ThingDef ParentName="BuildingBase">
  <defName>MyMod_ArcaneWorkstation</defName>
  <modExtensions>
    <li Class="UltimateQOL.API.UQOLModExtension" MayRequire="Venenum.UltimateQOL">
      <exemptFromLightsOut>true</exemptFromLightsOut>
      <exemptFromContextualCleaning>true</exemptFromContextualCleaning>
    </li>
  </modExtensions>
</ThingDef>
```

---

## 3. Вариант Б — Мягкая связка на C# (без обязательной зависимости от нашего мода)

Чтобы игрокам не приходилось обязательно качать `Ultimate QOL` ради чужого мода, автор может выбрать один из двух способов:

1. **Отдельная под-сборка через `LoadFolders.xml`:** скомпилировать маленький `MyMod_UQOLCompat.dll` и грузить его только при `<li IfModActive="Venenum.UltimateQOL">Compat/UltimateQOL</li>`.
2. **Обычная рефлексия** (без лишних DLL):

```csharp
using System;
using System.Reflection;
using HarmonyLib;
using Verse;

[StaticConstructorOnStartup]
public static class MyMod_UQOLBridge
{
    static MyMod_UQOLBridge()
    {
        if (ModLister.GetActiveModWithIdentifier("Venenum.UltimateQOL", ignorePostfix: true) == null)
            return;

        Type? api = AccessTools.TypeByName("UltimateQOL.API.UltimateQOLAPI");
        if (api == null) return;

        MethodInfo? regLights = AccessTools.Method(api, "RegisterLightsOutExempt", new[] { typeof(string) });
        regLights?.Invoke(null, new object[] { "MyMod_AlwaysOnBeacon" });
    }
}
```

---

## 4. Вариант В — Прямой C# API (`UltimateQOL.API.UltimateQOLAPI`)

### Проверка состояния модулей
- `ApiVersion` -> `"1.3.0"`
- `IsInitialized` -> `true`, когда модули завершили старт.
- `IsModuleActive(string moduleId)` -> `true`, если модуль включён и реально работает (**вернёт `false`, если все его под-функции уступлены другим модам**).
- `IsModuleYielded(string moduleId, out string? yieldedToModName)` -> `true`, если модуль полностью уступил стороннему моду (или все его под-функции уступили).
- `IsModuleForceOverridden(string moduleId)` -> `true`, если игрок нажал «Перебить мод».
- `GetActiveModuleIds()` -> список ID всех реально работающих сейчас модулей.

### Замороженные ID модулей (`UltimateQOLAPI.ModuleIds.*`)

**QoL и ИИ:**
- `UnlockThreatSpeed` (`"QoL.UnlockThreatSpeed"`) — снятие замедления при угрозах (4 режима + синхронная автопауза)
- `HideFloatingIcons` (`"QoL.HideFloatingIcons"`) — скрытие иконок (Zzz, кресты, сердечки, облачка)
- `ClearDoorways` (`"QoL.ClearDoorways"`) — свободные дверные проёмы
- `NaturalFilthCleanup` (`"QoL.NaturalFilthCleanup"`) — смывание грязи дождём и сроком жизни
- `SmartCleaning` (`"QoL.SmartCleaning"`) — скорость, приоритет, зоны и контекстная уборка
- `MassOrders` (`"QoL.MassOrders"`) — «Разрешить всё» (`Shift+U`), Срочно перенести, Выбрать похожие (`200–9999`), Добыть жилу, Добить + трупы животных (без агриоза/гнилья)
- `AllowToolExtra` *(Obsolete)* (`"QoL.AllowToolExtra"`) — объединён в `QoL.MassOrders`, старый ID поддерживается как прокси для проверок статуса
- `SmartKitchenAndFood` (`"QoL.SmartKitchenAndFood"`) — точное отравление стопок, скоропортящееся, умная кухня
- `SmartCareAndAutonomy` (`"QoL.SmartCareAndAutonomy"`) — забота о больных, воздух, укрытие, наркополитика, сон/досуг, DBH
- `IgnorePassersBy` (`"QoL.IgnorePassersBy"`) — игнорирование прохожих при стройке
- `ChairOwnership` (`"QoL.ChairOwnership"`) — доступ к сиденьям и столам
- `AutoNightOwlSchedule` (`"QoL.AutoNightOwlSchedule"`) — ночной график для «Сов»
- `QuickPawnCommands` (`"QoL.QuickPawnCommands"`) — быстрые приказы ПКМ (изучение, отдых, сон)
- `SmartPowerSaving` (`"QoL.SmartPowerSaving"`) — автосвет и режим ожидания станков
- `PowerAlerts` (`"QoL.PowerAlerts"`) — предупреждения электросети
- `SmartConstruction` (`"QoL.SmartConstruction"`) — умное строительство, разбор и обвалы толстых потолков
- `SmartReplaceAndBuild` (`"QoL.SmartReplaceAndBuild"`) — стройка из инвентаря, удержание стен, порода/вода, перенос настроек
- `SmartFarming` (`"QoL.SmartFarming"`) — авто-вырубка фитофтороза и запрет сбора
- `SmartHaulingAndInventory` (`"QoL.SmartHaulingAndInventory"`) — переноска в рюкзаке, не ронять инвентарь, доставка от торговцев, ближние дела
- `SmartStorageAndStacks` (`"QoL.SmartStorageAndStacks"`) — пустые стеллажи, множители стаков, лимиты/пороги, память стеллажей
- `SmartMedicineAndRescue` (`"QoL.SmartMedicineAndRescue"`) — стабилизация, перенос раненых, спасение, умные аптечки, перевязка
- `TacticalCombatAndSafety` (`"QoL.TacticalCombatAndSafety"`) — боевые позиции, «Найти и уничтожить», успокоение срывов, тушение перекатом
- `SmartBehaviorAndColony` (`"QoL.SmartBehaviorAndColony"`) — авто-исследование, спальные мешки, вечеринки, вход караванов, семья
- `CameraSpeedAndControls` (`"QoL.CameraSpeedAndControls"`) — 4x скорость, зум камеры, слежение, дальность оружия, обратные команды
- `VisualIndicatorsAndColors` (`"QoL.VisualIndicatorsAndColors"`) — цифры урона, цвета качества/черт, переполнение нужд, полоска настроения
- `UIPolishAndAlerts` (`"QoL.UIPolishAndAlerts"`) — сдвиг сообщений, рост навыков, мод-источник, скрытие панели ресурсов

**Баланс и правила:**
- `IgnoreDisturbedSleep` (`"Balance.IgnoreDisturbedSleep"`) — без штрафа за потревоженный сон
- `FireproofMetals` (`"Balance.FireproofMetals"`) — огнеупорные металлы и кабели
- `BuildingQualityAndRoofs` (`"Balance.BuildingQualityAndRoofs"`) — качество от навыка, снос толстых потолков, край карты
- `WorldAndSocialRules` (`"Balance.WorldAndSocialRules"`) — безопасные ловушки, двери пленников, совместимость/родственники/квесты/память
- `ColonyAndItemTweaks` (`"Balance.ColonyAndItemTweaks"`) — навыки, порог смерти, выпас, сено, протезы, бесплатные полы, предметы не оружие

**Производительность:**
- `SaveAndCacheOptimizer` (`"Performance.SaveAndCacheOptimizer"`) — безопасная чистка мёртвых пешек мира и логов

### Регистрация исключений из C#
- `RegisterNonBurnableMetal(string thingDefName)`
- `RegisterLightsOutExempt(string thingDefName)`
- `RegisterClearDoorwaysExempt(string thingDefName)`
- `RegisterContextualCleaningExempt(string thingDefName)`
- `RegisterInventoryHaulExempt(string thingDefName)` *(учитывается в `SmartHaulingAndInventory`, `SmartReplaceAndBuild`, `SmartKitchenAndFood`)*
- `RegisterChairOwnershipExempt(string thingDefName)`

### События массовых приказов и API сидений (`ChairOwnership`)
- Событие `OnAllowEverythingExecuted(Map map, int count)` — после «Разрешить всё».
- Режимы `ChairAccessMode`: `Public (0)`, `ColonistsOnly (1)`, `ColonyAndGuests (2)`, `SlavesOnly (3)`, `Private (4)`, `GuestsOnly (5)`, `Forbidden (6)`, `PrisonersOnly (7)`.
- Методы: `GetChairAccessMode`, `SetChairAccessMode`, `GetChairPrivateOwner`, `SetChairPrivateOwner`, `CanPawnUseChair`.
- Кастомные правила и пункты меню:
  - `RegisterChairAccessRule(rule)` / `UnregisterChairAccessRule(rule)` — правило возвращает `true`/`false` (приоритетно) или `null` (передать управление дальше).
  - `RegisterChairMenuOptionProvider(provider)` / `UnregisterChairMenuOptionProvider(provider)` — добавляет кнопки в меню стула и обеденного стола.
- Событие `OnChairAccessChanged(Building chair, ChairAccessMode mode, Pawn? owner)`.

```csharp
using System.Collections.Generic;
using RimWorld;
using UltimateQOL.API;
using Verse;

[StaticConstructorOnStartup]
public static class MyMod_ChairCompat
{
    static MyMod_ChairCompat()
    {
        if (!UltimateQOLAPI.IsInitialized &&
            ModLister.GetActiveModWithIdentifier("Venenum.UltimateQOL", ignorePostfix: true) == null)
        {
            return;
        }

        UltimateQOLAPI.RegisterChairAccessRule((pawn, chair) =>
        {
            if (chair.def.defName == "MyMod_VIPChair" &&
                pawn.royalty?.HasAnyTitleIn(Faction.OfEmpire) == true)
            {
                return true;
            }
            return null;
        });

        UltimateQOLAPI.RegisterChairMenuOptionProvider((chairs, options) =>
        {
            options.Add(new FloatMenuOption("MyMod: Только колонисты", () =>
            {
                for (int i = 0; i < chairs.Count; i++)
                {
                    UltimateQOLAPI.SetChairAccessMode(chairs[i], ChairAccessMode.ColonistsOnly);
                }
            }));
        });
    }
}
```

---

## 5. Совместимость без использования нашего API

Даже если чужой мод вообще ничего не знает про Ultimate QOL:
1. **Auto-Yield 2.0 и Partial Yield:** при обнаружении аналогичного активного мода перекрывающаяся функция отключается сама.
2. **Точечный `ForceOverride`:** если игрок нажал «Перебить мод», отключаются Harmony-патчи чужого мода **только на тех методах, которые патчит наш модуль**, не ломая остальные функции чужого мода.
3. **`<loadAfter>`:** Ultimate QOL прописывает порядок загрузки после известных аналогов, чтобы корректно видеть их патчи и XML-правки.
