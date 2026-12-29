# Ultimate QOL — Changelog

Format is based on [Keep a Changelog](https://keepachangelog.com/).  
Version scheme: `0.{Milestone}.{MajorPatches}.{MinorFixes}` (currently `0.89.3.46 Beta`).

---

## [0.89.3.46 Beta] — 2026-12-29

Comprehensive stability, balance, and feature audit pass across 11 core QoL modules, architectural unification of the Mass Orders suite, and developer ergonomics improvements.

> **Save Compatibility:** 100% save-game safe. Scribe settings automatically migrate to schema `SettingsVersion = 3`. All persisted `DefName` identifiers, job drivers, and public API contracts remain fully compatible.

### Major Changes & Architectural Unification
- **Merged `QoL.AllowToolExtra` into `QoL.MassOrders` (`MassOrdersModule`):**
  - Unlocked full unified management of the Allow Tool and Allow Dead Animals suites in a single module card (`ReplacedBaseModsCount = 2`).
  - Extracted and removed `AllowToolExtraModule.cs` while preserving runtime `[Obsolete]` status proxies in `UltimateQOLAPI` for zero external mod breakage.
  - Re-anchored Orders category designators logically next to their single-target vanilla counterparts:
    - *Mine* → **Mine Connected**
    - *Slaughter* → **Finish Off**
    - *Haul* → **Haul Urgently**
    - *Forbid* / *Allow All* → **Select Similar**
  - Added configurable **"Select Similar" maximum limit slider (`200` to `9999` items)** with direct multi-selection bypass beyond the vanilla 200-item cap.
  - Settings migration: automated Scribe pipeline `SettingsVersion = 3` transparently carries over all user preferences from `QoL.AllowToolExtra.*` into `QoL.MassOrders.*`.
- **`QoL.UnlockThreatSpeed` (`NoForcedSlowdownModule`):**
  - Added 4 selectable threat reaction modes: ignore completely, or softly step speed down once to `1x` / `2x` / `3x` without locking speed controls.
  - Added instant live unlock of active raid slowdowns when toggled mid-threat.
  - Embedded direct in-card selector synchronized with RimWorld's built-in *"Pause on urgent letter"* game preference.
- **Developer & Modder Tools (UI / Dev Mode):**
  - Search filters in Mod Settings and the *Origins & Extensions* window now match C# module class names (`module.GetType().Name`).
  - When RimWorld *Dev Mode* is active, exact source `.cs` filenames are displayed on profile cards in *Origins & Extensions* and in the *Compatibility* module list.

### Minor Fixes & Module Polishing (46 Fixes Total)

#### `QoL.MassOrders` (`MassOrdersModule`)
- **Scaria & Immediate Rot Protection:** Automatically skips corpses infected with the `Scaria` hediff and corpses that rot immediately upon death. Added configurable `SkipScariaAnimals` toggle (default: `true`).
- **Mental State Timing Fix:** Memorized manhunter status via Prefix to prevent losing aggressive flag when `InMentalState` clears on death.
- **Faction Safety:** Fixed non-player animals being falsely classified as hostile, ensuring friendly caravan pack animals are never marked for auto-unforbid or execution.
- **Item-Only Filter on Allow All:** Restricted `Shift+U` map-wide unforbid strictly to `ThingCategory.Item`, preventing accidental unlocking of player-forbidden doors, vents, and buildings.
- **Haul Urgently Persistence:** Postponed designation removal to successful job completion (`JobDriver.Cleanup`), fixing designations vanishing prematurely if haulers were interrupted mid-path.
- **Friendly Pawn Protection on Finish Off:** Blocked execution designations on friendly and neutral downed pawns during box-selection (accessible only via forced `Shift+Click`).
- **Select Similar Altitude Ordering:** Seed selection now prioritizes topmost render layers (`altitudeLayer`), avoiding selecting underlying power cables or flooring beneath items.

#### `QoL.SmartCleaning` (`SmartCleaningModule`, `UltimateCleaningMapComponent`, `Dialog_CleaningPriority`)
- **Contextual Eating Room Anchor:** Fixed pawns cleaning their current position before fetching meals; cleaning now targets the actual dining room anchor (`TargetIndex.B`) after food delivery.
- **Stuck Prevention & Reservation Checks:** Filth selection now verifies `reservationManager.IsReserved`, adds a 240-tick stuck timeout, and blacklists unreachable filth for the remainder of the task.
- **Map Component Performance:** Eliminated redundant `RemoveAll` iterations on every filth scan by deferring area list cleanup to mutation and load phases.
- **Pre-Pathing TPS Guard:** Added fast Prefix to `HasJobOnThing` that aborts path calculations immediately when `CleanOnlyListedAreas` is enabled and filth lies outside assigned zones.
- **Multi-Save Cache Safety:** Added automatic invalidation of `_roomPriorityCache` upon switching `Current.Game` instances.
- **Bed Rest Protection:** Prevented pre-sleep cleaning routines when rest is critically low (`< 5%`) or immediately after game load.
- **Zone UI Polish:** Reused static scratch buffers in `Dialog_CleaningPriority` to reduce GC allocations and disabled text wrapping to prevent truncated zone names.

#### `QoL.SmartKitchenAndFood` (`SmartKitchenAndFoodModule`)
- **Stable Freshness Sorting:** Replaced unstable `List.Sort` with a 5-bucket stable partitioning algorithm, preserving spatial distance order for ingredients in identical freshness tiers.
- **Inventory Safety Filter:** Prevented stashing corpses, stone chunks, minified furniture, and non-storable items into pawn inventory upon job interruption, respecting `UQOLModExtension.exemptFromInventoryHauling`.
- **Smart Bench Delivery Throttling:** Restricted `HaulWholeStackForBills` substitution strictly to scenarios where target shelf capacity can hold extra surplus items (`count > needed`).
- **Deterioration Rate Check Optimization:** Replaced full stat evaluations on unroofed goods with fast abstract def checks and increased rain hauling urgency to score `8f`.
- **Food Poisoning Clean-Up:** Ensured poison cause resets cleanly to `Unknown` when merged stacks reach zero poisoned units.

#### `QoL.SmartCareAndAutonomy` (`SmartCareAndAutonomyModule`)
- **Sleep Mood Mode Toggle:** Added 3-state selector for mood settling during sleep: honest convergence to target mood (`CurInstantLevel`, default), neutral 50% convergence, or upward-only convergence to 50%.
- **Cooldown Cache Isolation:** Linked doctor gift and meal-packing cooldown dictionaries to active `Current.Game` state to avoid cross-save lockouts.
- **Daytime Recreation Integrity:** Removed premature 80% joy throttle during unrestricted schedule slots (`Anything`), preserving maximum joy bonuses.
- **Juvenile & Teetotaler Protection:** Prohibited doctors from offering recreational drugs or alcohol to children, juveniles, or pawns with teetotaler traits.
- **Wander Scope & Prison Cells:** Confined bad-weather wandering overrides to free colonists without active duty states and prevented colonists from stealing meals inside prison cells.
- **Compilation Safety:** Eliminated nullable reference warnings (`CS8600`, `CS8604`) in optional Dubs Bad Hygiene reflection wrappers.

#### `QoL.IgnorePassersBy` (`IgnorePassersByModule`)
- **Sleeping Pawn Respect:** Ensured `IgnoreStandingAwakePawns` does not bypass asleep pawns resting on the floor (`!pawn.Awake()`).
- **Directional Wall Nudging:** Reworked post-construction wall displacement to find nearest walkable, standable, fire-free cells biased towards the builder's side.
- **Teleportation Handling:** Added `Notify_Teleported` and pather resets to maintain correct animation interpolation and job states when displaced.

#### `QoL.ChairOwnership` (`ChairOwnershipModule`, `ChairOwnershipMapComponent`)
- **Zero-Allocation Access Checks:** Replaced `Enum.IsDefined` reflection with direct range checks on hot reservation paths.
- **Lazy Maintenance Resolution:** Deferred designation lookups (`Deconstruct`, `Uninstall`, `PaintBuilding`) behind public access checks.
- **Stackalloc Adjacent Counter:** Implemented stack-allocated buffer for counting table chairs, eliminating heap allocations while browsing furniture gizmos.

#### `QoL.AutoNightOwlSchedule` (`AutoNightOwlScheduleModule`)
- Cached `NightOwl` trait and `Darkness` meme def lookups on initialization, removing repeated `DefDatabase` dictionary queries on pawn generation.

#### `QoL.QuickPawnCommands` (`QuickPawnCommandsModule`)
- **Recreation Job Fallback Guard:** Suppressed invalid fallback jobs when interactive joy givers (`JoyGiver_WatchBuilding`) fail prerequisite checks.
- **Powered Joy Verification:** Verified active power on recreation buildings before displaying context menu options.
- **Shared Recreation Reservation:** Relaxed strict reservations for multi-user joy buildings (television viewing, chess tables).
- **Slave Bed Assignment Safety:** Prevented assigning free colonists to slave beds and vice versa.
- **Menu Race Condition Protection:** Validated pawn controllability at click execution time.
- **Cached Joy Givers:** Cached building-to-joy-giver associations to accelerate right-click context menu construction.

#### `QoL.SmartPowerSaving` (`SmartPowerSavingModule`)
- **Preserved Modded Power Outputs:** Stopped overwriting active bench power outputs, allowing external energy mods and upgrades to apply cleanly.
- **Conscious Downed Pawn Visibility:** Maintained room lighting for conscious downed colonists to prevent "In the dark" mood penalties.
- **Biotech & Anomaly Building Safety:** Added built-in standby exemptions for Gestators, Growth Vats, Biosculpters, Mech Chargers, Band Nodes, Subcores, and Holding Platforms.
- **Directional Wall Lamp Sensing:** Excluded cells directly behind wall fixtures to prevent outdoor street lamps from binding to indoor rooms.

#### `QoL.PowerAlerts` (`PowerAlertsModule`)
- **Disconnected Generator False Positives:** Fixed alert considering two generators mutually connected with zero consumers as a valid circuit.
- **Accurate Rain Sampling:** Tied rain short-circuit warnings to precise map rain rates (`> 0.01f`).
- **Alert UI Polishing:** Added overflow counters (`... (+N)`) for alert culprit listings and expanded settings drawer height.

#### Localization & String Fixes
- Corrected malformed XML tag `UQOL_Sub_Store_ShelfEmptyLabel` in English keyed dictionary.
- Added comprehensive localization strings for `SleepMoodMode` and `SelectSimilarLimit`.

### Verified Modules (Audited & Unchanged)
- **`QoL.HideFloatingIcons` (`HideFloatingIconsModule`):** Verified clean-room implementation (`Zzz`, healing crosses, hearts, speech/thought bubbles) and live toggle safety.
- **`QoL.ClearDoorways` (`ClearDoorwaysModule`):** Verified zero-tick `GenPlace.PlaceSpotQualityAt` door protection and `UQOLModExtension` / API exemptions.
- **`QoL.NaturalFilthCleanup` (`NaturalFilthCleanupModule`):** Verified weather and lifetime filtering algorithms and ThingDef backup/restore integrity.

> **Testing Disclaimer:** All changes passed rapid live-engine verification and basic scenario testing. However, due to the breadth of systems covered, edge-case behavior in heavily modded environments may differ slightly from expectations. Please submit diagnostic reports via the *Compatibility* tab upon encountering anomalies.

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
