[API_GUIDE.md](https://github.com/user-attachments/files/36976962/API_GUIDE.md)
# Ultimate QOL — Modder DevKit & Integration Guide (API 1.3.0)

- **PackageId:** `Venenum.UltimateQOL`
- **Target:** RimWorld 1.7 (.NET 10 / C# / Harmony 3)
- **Public API Assembly:** `UltimateQOL.dll` (`namespace UltimateQOL.API`)
- **API Version:** `1.3.0`

---

## 1. Frozen Contracts & Stability Guarantees (1.x)

If you integrate your mod with Ultimate QOL, the following contracts are **strictly frozen** across all `1.x` updates, refactorings, and module expansions:

1. **Mod Identity & Harmony Owners**
   - `PackageId`: `Venenum.UltimateQOL` (safe to use in `MayRequire="Venenum.UltimateQOL"` and `IfModActive="Venenum.UltimateQOL"`).
   - Harmony owner IDs: `Venenum.UltimateQOL.<ModuleId>` (e.g. `Venenum.UltimateQOL.QoL.ChairOwnership`) and `Venenum.UltimateQOL.Diagnostics`. You can safely target them with `[HarmonyBefore]` / `[HarmonyAfter]`.
2. **XML `UQOLModExtension` Contract**
   - Full type: `UltimateQOL.API.UQOLModExtension`.
   - Field names (`nonBurnableMetal`, `exemptFromClearDoorways`, `exemptFromContextualCleaning`, `exemptFromLightsOut`, `exemptFromInventoryHauling`, `exemptFromChairOwnership`) will never be renamed or removed in `1.x`.
3. **Saved XML DefNames**
   - `JobDef`: `UQOL_DeliverFromInventory`, `UQOL_HaulToInventory`, `UQOL_UnloadHauledInventory`, `UQOL_CarryInjuredPawn`, `UQOL_CalmDownPawn`, `UQOL_StopDropAndRoll`, `UQOL_FinishOffJob`.
   - `WorkGiverDef`: `UQOL_UnloadInventoryHaul`, `UQOL_HaulUrgentlyWork`, `UQOL_FinishOffWork`.
   - `DesignationDef`: `UQOL_HaulUrgently`, `UQOL_FinishOff`.
4. **`ChairAccessMode` Enum Values**
   - Underlying integer values `0..7` are persisted in player saves and will never be renumbered. Future modes, if any, will only be appended at `>= 8`.
5. **Module IDs (`UltimateQOLAPI.ModuleIds`)**
   - All 31 active `ModuleId` strings are frozen (used both in player settings and public API). If a module is ever split or reorganized internally, legacy IDs remain supported via migrations/queries.
   - **Legacy alias:** `ModuleIds.AllowToolExtra` (`"QoL.AllowToolExtra"`) is marked `[Obsolete]` after being merged into `"QoL.MassOrders"`, and remains supported as a transparent status proxy in `IsModuleActive`, `IsModuleYielded`, and `IsModuleForceOverridden`.
6. **C# API Lifecycle & Error Isolation**
   - All `Register*` methods are **order-independent and thread-safe**: you may call them in a `Mod` constructor, a `[StaticConstructorOnStartup]` static constructor, or after `UltimateQOLBootstrap`. Late registrations automatically invalidate internal caches and trigger live re-application for `Def`-mutating/caching modules (`Balance.FireproofMetals`, `QoL.SmartPowerSaving`).
   - All callbacks (`RegisterChairAccessRule`, `RegisterChairMenuOptionProvider`, `OnAllowEverythingExecuted`, `OnChairAccessChanged`) are individually wrapped in exception guards; an exception in one external handler is logged via `Log.ErrorOnce` and never breaks Ultimate QOL or other subscribers.

---

## 2. Option A — XML Integration (Zero C# Dependency)

Add `UltimateQOL.API.UQOLModExtension` to any `ThingDef` with `MayRequire="Venenum.UltimateQOL"`. If the player does not have Ultimate QOL installed, RimWorld safely ignores the element during XML loading.

### Available Flags

| XML Field | Type | Default | Effect |
|---|---|---|---|
| `nonBurnableMetal` | `bool` | `false` | Forces flammability to `0%` when `Balance.FireproofMetals` is active (even if not in `Metallic` category). |
| `exemptFromClearDoorways` | `bool` | `false` | Allows dropping/placing items on this door/gate tile (useful for custom archways or pass-through gates). |
| `exemptFromContextualCleaning` | `bool` | `false` | Prevents `QoL.SmartCleaning` from inserting room-cleaning steps before/after using this workbench or bed. |
| `exemptFromLightsOut` | `bool` | `false` | Prevents `QoL.SmartPowerSaving` from turning off this lamp or putting this device into standby. |
| `exemptFromInventoryHauling` | `bool` | `false` | Prevents `QoL.SmartHaulingAndInventory`, `QoL.SmartReplaceAndBuild`, and `QoL.SmartKitchenAndFood` from stashing this item in pawn inventory. |
| `exemptFromChairOwnership` | `bool` | `false` | Excludes this sittable building from `QoL.ChairOwnership` gizmos, inspect lines, and reservation checks. |

### XML Example

```xml
<ThingDef ParentName="BuildingBase">
  <defName>MyMod_ArcaneWorkstation</defName>
  <!-- ... -->
  <modExtensions>
    <li Class="UltimateQOL.API.UQOLModExtension" MayRequire="Venenum.UltimateQOL">
      <exemptFromLightsOut>true</exemptFromLightsOut>
      <exemptFromContextualCleaning>true</exemptFromContextualCleaning>
    </li>
  </modExtensions>
</ThingDef>
```

---

## 3. Option B — Soft C# Integration (No Hard Dependency Required)

You do **not** need to require Ultimate QOL as a mod dependency. Pick either pattern:

### Pattern 1: Sub-Assembly via `LoadFolders.xml` (Recommended for Rich Integrations)

Compile a small compatibility DLL (`MyMod_UQOLCompat.dll`) referencing `UltimateQOL.dll` with `<Private>false</Private>` (`ExcludeAssets="runtime"`), and load it conditionally only when `Venenum.UltimateQOL` is active:

```xml
<!-- LoadFolders.xml -->
<loadFolders>
  <v1.7>
    <li>/</li>
    <li>1.7</li>
    <li IfModActive="Venenum.UltimateQOL">Compat/UltimateQOL</li>
  </v1.7>
</loadFolders>
```

### Pattern 2: Pure Reflection (Zero Extra DLL)

Ideal when you only need to register a few `defName` exemptions or check if a module is active:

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

        MethodInfo? regMetal = AccessTools.Method(api, "RegisterNonBurnableMetal", new[] { typeof(string) });
        regMetal?.Invoke(null, new object[] { "MyMod_Titanium" });
    }
}
```

---

## 4. Option C — Direct C# API (`UltimateQOL.API.UltimateQOLAPI`)

### 4.1 Core & Module Status

- `string ApiVersion` -> `"1.3.0"`
- `bool IsInitialized` -> `true` once `ModuleManager.InitializeAll()` has completed.
- `bool IsModuleActive(string moduleId)`
  - Returns `true` if the module is enabled and actually running.
  - **Note on combo modules:** If a combo module has yielded **100% of its sub-features** to active external mods (`IsAllFeaturesYielded`), `IsModuleActive` returns `false` so your code is never misled into thinking Ultimate QOL is handling those features.
- `bool IsModuleYielded(string moduleId, out string? yieldedToModName)`
  - Returns `true` if the module yielded (either as a whole module or across all of its sub-features) to external mod(s).
- `bool IsModuleForceOverridden(string moduleId)`
  - Returns `true` if the user pressed **Override Mod** on a yielded module.
- `IReadOnlyList<string> GetActiveModuleIds()`
  - Returns all currently active module IDs (excluding yielded / all-sub-yielded modules).

### 4.2 Frozen Module IDs (`UltimateQOLAPI.ModuleIds`)

Use `UltimateQOLAPI.ModuleIds.*` constants in C# to avoid typos:

#### QoL & AI (`ModuleCategory.QoL`)
| Constant (`ModuleIds.*`) | Frozen String ID | Scope |
|---|---|---|
| `UnlockThreatSpeed` | `"QoL.UnlockThreatSpeed"` | Unlocks 2x/3x speed during threats (4 modes + synced pause selector) |
| `HideFloatingIcons` | `"QoL.HideFloatingIcons"` | Hides sleep Zzz / healing crosses / hearts / bubbles |
| `ClearDoorways` | `"QoL.ClearDoorways"` | Prevents dropping items inside door tiles |
| `NaturalFilthCleanup` | `"QoL.NaturalFilthCleanup"` | Rain/snow washing & max filth lifetime |
| `SmartCleaning` | `"QoL.SmartCleaning"` | Cleaning speed, room/zone priorities, contextual cleaning |
| `MassOrders` | `"QoL.MassOrders"` | Allow All (`Shift+U`), Haul Urgently, Select Similar (`200–9999`), Mine Connected, Finish Off, auto-allow dead wild/hostile animals (skipping Scaria/rotten) |
| `AllowToolExtra` *(Obsolete)* | `"QoL.AllowToolExtra"` | Merged into `QoL.MassOrders`; legacy ID remains supported by status queries |
| `SmartKitchenAndFood` | `"QoL.SmartKitchenAndFood"` | Food poison stack math, perishables, smart kitchen & inventory stash |
| `SmartCareAndAutonomy` | `"QoL.SmartCareAndAutonomy"` | Sick care gifts, outdoor joy, sheltering, mood/drug/sleep autonomy |
| `IgnorePassersBy` | `"QoL.IgnorePassersBy"` | Prevents passers-by from blocking construction |
| `ChairOwnership` | `"QoL.ChairOwnership"` | Seat & table access control + Chair API |
| `AutoNightOwlSchedule` | `"QoL.AutoNightOwlSchedule"` | Night-shift timetable for Night Owls / UV-sensitive / Darkness |
| `QuickPawnCommands` | `"QoL.QuickPawnCommands"` | Right-click Research / Chill / Sleep orders |
| `SmartPowerSaving` | `"QoL.SmartPowerSaving"` | Auto lights off & idle workbench standby |
| `PowerAlerts` | `"QoL.PowerAlerts"` | Grid alerts (disconnected, low battery, rain short, low/wasted fuel, blocked) |
| `SmartConstruction` | `"QoL.SmartConstruction"` | Smarter construction, roof-safe deconstruction/mining, thick roof collapse |
| `SmartReplaceAndBuild` | `"QoL.SmartReplaceAndBuild"` | Build from inventory, staged replace, rock/water blueprints, settings transfer |
| `SmartFarming` | `"QoL.SmartFarming"` | Auto-cut blight + Allow Harvest toggle on zones & planters |
| `SmartHaulingAndInventory` | `"QoL.SmartHaulingAndInventory"` | Multi-item inventory hauling, keep inventory on down/death, trader delivery, nearby work |
| `SmartStorageAndStacks` | `"QoL.SmartStorageAndStacks"` | Empty new shelves, stack multipliers, per-storage limits/refill, storage memory |
| `SmartMedicineAndRescue` | `"QoL.SmartMedicineAndRescue"` | Field stabilize, injured carry, urgent rescue, smart med tier, re-tend |
| `TacticalCombatAndSafety` | `"QoL.TacticalCombatAndSafety"` | Defensive positions, Search & Destroy, Snap Out, Stop/Drop/Roll |
| `SmartBehaviorAndColony` | `"QoL.SmartBehaviorAndColony"` | Auto next research, bedroll preference, manual parties, Caravan Enter Here, invite relatives |
| `CameraSpeedAndControls` | `"QoL.CameraSpeedAndControls"` | 4x speed (`4`), camera zoom bounds, Follow Me (`Home`), Range Finder (`R`), Reverse Commands |
| `VisualIndicatorsAndColors` | `"QoL.VisualIndicatorsAndColors"` | Damage numbers, quality/trait colors, need overflow badge, portrait mood bar |
| `UIPolishAndAlerts` | `"QoL.UIPolishAndAlerts"` | Message Y-offset, Level Up alerts, Def mod source in Info Card, hide resource readout |

#### Balance & Rules (`ModuleCategory.Balance`)
| Constant (`ModuleIds.*`) | Frozen String ID | Scope |
|---|---|---|
| `IgnoreDisturbedSleep` | `"Balance.IgnoreDisturbedSleep"` | Disables "Disturbed sleep" memory thought |
| `FireproofMetals` | `"Balance.FireproofMetals"` | Sets flammability of metallic stuffs & conduits to 0% |
| `BuildingQualityAndRoofs` | `"Balance.BuildingQualityAndRoofs"` | Deterministic quality, tier offset, removable thick roofs, map edge limit |
| `WorldAndSocialRules` | `"Balance.WorldAndSocialRules"` | Safe traps, prisoner keys, compatibility/relations, comms quests, goodwill, ugly, fading memories |
| `ColonyAndItemTweaks` | `"Balance.ColonyAndItemTweaks"` | Skill decay/XP cap, lethal threshold, grazing, hay rot, prosthetics, worthless floors, non-weapon items |

#### Performance (`ModuleCategory.Performance`)
| Constant (`ModuleIds.*`) | Frozen String ID | Scope |
|---|---|---|
| `SaveAndCacheOptimizer` | `"Performance.SaveAndCacheOptimizer"` | Safe dead world-pawn cleanup & log trimming |

---

### 4.3 Def Exemptions (Runtime Registration)

All lookups use exact `StringComparer.Ordinal` matching against `ThingDef.defName`:

- `RegisterNonBurnableMetal(string thingDefName)` -> `Balance.FireproofMetals`
- `RegisterLightsOutExempt(string thingDefName)` -> `QoL.SmartPowerSaving`
- `RegisterClearDoorwaysExempt(string thingDefName)` -> `QoL.ClearDoorways`
- `RegisterContextualCleaningExempt(string thingDefName)` -> `QoL.SmartCleaning`
- `RegisterInventoryHaulExempt(string thingDefName)` -> `QoL.SmartHaulingAndInventory`, `QoL.SmartReplaceAndBuild`, `QoL.SmartKitchenAndFood`
- `RegisterChairOwnershipExempt(string thingDefName)` -> `QoL.ChairOwnership`

---

### 4.4 Mass Orders Events

- `event Action<Map, int> OnAllowEverythingExecuted`
  - Fired after the user triggers **Allow All** (`Shift+U` or Orders button), passing `(map, unforbidCount)`.

---

### 4.5 Chair Ownership & Seating Access API

#### `ChairAccessMode` Enum (Frozen Values)

```csharp
public enum ChairAccessMode
{
    Public = 0,
    ColonistsOnly = 1,
    ColonyAndGuests = 2,
    SlavesOnly = 3,
    Private = 4,
    GuestsOnly = 5,
    Forbidden = 6,
    PrisonersOnly = 7
}
```

#### Methods & Events

- `ChairAccessMode GetChairAccessMode(Building chair)`
- `void SetChairAccessMode(Building chair, ChairAccessMode mode)` *(also fires `OnChairAccessChanged`)*
- `Pawn? GetChairPrivateOwner(Building chair)` *(returns specific owner if assigned, or `null` for automatic room-occupant mode)*
- `void SetChairPrivateOwner(Building chair, Pawn? owner)` *(sets mode to `Private` and fires `OnChairAccessChanged`)*
- `bool CanPawnUseChair(Pawn pawn, Building chair)` *(evaluates full access logic including exemptions, custom rules, and room beds)*
- `void RegisterChairAccessRule(Func<Pawn, Building, bool?> rule)`
- `void UnregisterChairAccessRule(Func<Pawn, Building, bool?> rule)`
  - Rules are evaluated in registration order; the **first non-null** `bool` returned overrides Ultimate QOL's built-in mode checks. Return `null` to pass through.
- `void RegisterChairMenuOptionProvider(Action<IReadOnlyList<Building>, List<FloatMenuOption>> provider)`
- `void UnregisterChairMenuOptionProvider(Action<IReadOnlyList<Building>, List<FloatMenuOption>> provider)`
  - Appends custom `FloatMenuOption` items to both chair gizmo menus and dining-table batch seat menus.
- `event Action<Building, ChairAccessMode, Pawn?> OnChairAccessChanged`

#### Chair API Example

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

        // 1. Custom access rule: allow royal pawns to sit on our VIP chair regardless of room mode
        UltimateQOLAPI.RegisterChairAccessRule((pawn, chair) =>
        {
            if (chair.def.defName == "MyMod_VIPChair" &&
                pawn.royalty?.HasAnyTitleIn(Faction.OfEmpire) == true)
            {
                return true;
            }
            return null;
        });

        // 2. Add a custom preset button to the Chair / Table Seats gizmo menu
        UltimateQOLAPI.RegisterChairMenuOptionProvider((chairs, options) =>
        {
            options.Add(new FloatMenuOption("MyMod: Colonists Only", () =>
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

## 5. Coexistence Without Using Our API (Harmony & Auto-Yield 2.0)

Even if your mod does not reference Ultimate QOL at all:

1. **Auto-Yield 2.0 & Partial Yield:** If a standalone mod replaces or overlaps one of our modules (or a single sub-feature inside a combo module), Ultimate QOL detects its active `packageId` and disables the overlapping feature automatically.
2. **Targeted `ForceOverride`:** If a user explicitly chooses **Override Mod** in settings, Ultimate QOL unpatches the external mod's hooks **only on the exact `MethodBase`s patched by that Ultimate QOL module**, leaving all unrelated features of your mod intact.
3. **Load Order:** Ultimate QOL declares `<loadAfter>` for known overlapping/integrated mods so Harmony patches and XML edits are already initialized when compatibility checks run.
