---
status: authored
source: Assets/Script/System/StatSystem/, ToolExcel/stat_system_formula_reference.xlsx
date: 2026-07-07
revised: 2026-08-21 (owner ratified the plain-class StatModifierGroup shape and the field renames;
both implementation defects the 2026-08-20 audit found are now fixed. Design intent unchanged.)
verified-by: Kiet
---

# Stat System Design

> 📜 Change log: [changelog/stat-system.CHANGELOG.md](changelog/stat-system.CHANGELOG.md)

> **⚠️ Renamed 2026-09-11 — `StatsSO` is now `BaseStatsSO`.** The class was deleted in `b0512f4`
> and re-added as `BaseStatsSO` in `1c0742e`, with `EnemyStatSO : BaseStatsSO` for enemies.
> **The API surface did not change** — `Get()`, `GetStat()`, `GetStatValue()`,
> `AddModifiersFromSource()`, `RemoveModifiersFromSource()`, `AddPrimaryPoint()`,
> `GetStatUnusedBonus()`, `OnStatChanged` and `StatsViewDTO` are all still there, so every rule,
> formula and acceptance criterion below remains valid as written. Only the type name and the
> file path (`Assets/Script/System/StatSystem/`) moved. See ADR-0001's 2026-09-11 amendment.
>
> **New since this GDD was authored, and not yet designed here:**
> - `StatPointAllocator` — an allocation *session* (accept / revert / restore) layered over
>   `AddPrimaryPoint()`, driving the `ON_RESET_STATS_UI_SESSION` event.
> - `StatHandler : IPlayerStatService` and `VitalStatsComponent : IVitalComponent` — the split
>   between **max** values (the profile) and **current** values (a runtime dictionary). This GDD
>   describes only the profile half.
> - ~~⚠️ **BUG-063 is open**: `Stat.modifiers` is re-serialized behind `#if UNITY_EDITOR`
>   (`Stat.cs:63-65`), reopening the data-corruption bug this system already suffered once.~~
>   **Re-synced 2026-11-14:** since `a0e250fb` (stat split, 2026-11-09) `Stat` is a runtime record that
>   is serialized nowhere, so runtime modifiers cannot reach an `.asset`. `BaseStatsSO` holds data only;
>   a per-character `StatSheet` computes every value. The rules and formulas below are unchanged in
>   intent; the class that runs them is now `StatSheet` — see `docs/systems/stats/README.md`. BUG-063's
>   file still says ACCEPTED (deferred), pending triage (NOTE-20261114-1).


**Status**: In Design

> **Detailed numbers live in the spreadsheet, not here.** The concrete per-entity
> coefficients, base constants, and `perLevel` values for every stat are maintained in
> **`ToolExcel/stat_system_formula_reference.xlsx`** (Player + 5 enemy archetypes + Boss).
> This GDD describes the system in general terms and defers all per-entity detail to that
> file so there is a single source of truth for the numbers.

---

## Overview

The stat system turns a small set of **primary stats** (STR, DEX, INT, VIT, LUK) into the
full set of **derived stats** every character uses in combat (health, damage, defense,
attack speed, crit, regen, etc.). Every character — the player and all enemies — shares the
same data-driven formula shape; only the coefficients differ per entity. Values are authored
in ScriptableObjects and read at runtime through `BaseStatsSO`.

The system is **level-aware**: each derived stat may grow with the character's level through a
dedicated `perLevel` term, on top of its primary-stat contribution.

---

## Player Fantasy

Progression feels tangible: leveling up and investing primary points visibly raises the
numbers that matter, while build choices (dumping STR vs VIT vs LUK) create distinct play
styles. Enemies of different archetypes feel mechanically different — a tank soaks hits, a
swarm dies fast but overwhelms — because the same formula produces different shapes from
different coefficients.

---

## Detailed Rules

- **Primary stats**: STR, DEX, INT, VIT, LUK. Authored per entity; the player also gains
  points on level-up to allocate.
- **Derived stats**: computed from primary stats via a per-entity formula. They are never
  authored directly — always recalculated when a primary stat or level changes.
- **Stat groups** (governs whether `perLevel` is used):
  - *Flat / resource* (HP, Mana, PhysicalDamage, MagicDamage, Defense, MagicDefense,
    HPRegen, ManaRegen) — **may** use `perLevel` for guaranteed vertical growth.
  - *Percentage / soft-capped* (AttackSpeed, CritChance, CritDamage, MoveSpeed, Evasion,
    LifeSteal) — **`perLevel = 0`**; flat per-level growth here compounds degenerately.
  - *Fixed* (CrowdControlResist, AttackRange) — constant, not driven by the formula.
- **Enemy variety** is layered on top of the archetype formula by a **rank** tier
  (creep / elite / champion) and a separate **boss** definition. Rank and boss scaling
  parameters are maintained in the spreadsheet and the combat balance doc.
- **Modifiers** `[IMPLEMENTED]`: buffs, equipment, and effects attach as `StatModifier`s on top of
  the computed base value; they never mutate the base. A bundle of modifiers (one piece of
  equipment, one buff, one upgrade card) is authored as a `StatModifierGroup` and attached
  or detached as a unit, keyed by **source**:
  - `BaseStatsSO.AddModifiersFromSource(source, modifiers)` attaches the whole bundle;
    `BaseStatsSO.RemoveModifiersFromSource(source)` detaches everything from that source.
  - `source` is matched by reference identity, so it must be the **owning instance** (the equipped
    item instance, MonoBehaviour, or ability instance) — never a value type and never the shared
    group asset, or two copies of the same asset cannot be detached independently.
  - Bulk operations recalculate derived stats once for the whole bundle, not once per modifier.
  - `Stat` itself only ever adds or removes a single modifier; all iteration lives in `BaseStatsSO`.

> ✅ **Owner decision 2026-08-21 — the shipped shape is ratified.** This GDD originally specified a
> `StatModifierGroupSO` **asset**, reusable across weapons and authored independently. What shipped
> is `StatModifierGroup` (`Assets/Script/System/StatSystem/StatModifierGroup.cs`), a plain
> `[System.Serializable]` class embedded directly in `WeaponStats` — no asset file, no cross-weapon
> reuse. **That plain-class shape is now the decision**, consistent with the precedent ADR-0003 set
> when it accepted the same SO→plain-class downgrade for `EnemyModal` as final. The
> `ApplyTo(BaseStatsSO, source)` / `RemoveFrom(BaseStatsSO, source)` API is unchanged, so everything above
> still describes runtime behaviour accurately.
>
> Field names were disambiguated in the same pass — there were three things called `modifiers`:
> `WeaponStats.modifiers` → **`WeaponStats.StatModifiers`**, and
> `StatModifierGroup.modifiers` → **`StatModifierGroup.authoredModifiers`**, renamed again in `343a3830`
> to **`StatModifierGroup.statsModifiers`**, and on 2026-12-02 (`24702638`, `8ee8ebb6`) to the public
> list **`StatModifierGroup.GetStatsModifiers`**. `StatModifier` fields are now public
> **`TargetStatType` / `Type` / `ImpactType` / `Value` / `Source`**. There is **no `FormerlySerializedAs`**
> any more: the 24 assets were migrated in the same change (QA-STATIC-03, 0 old keys), but an asset from an
> older branch loads with an empty modifier list.

- **Modifier direction — `ImpactType`** `[IMPLEMENTED]` (owner, 2026-11-26; mirrors
  [`abilities-v2-system.md`](abilities-v2-system.md) AB-E12). `StatModifier.value` is a **magnitude** and is
  never negative. The clamp (sign dropped, 0.1 … 999) runs only on the `WithSource` path when modifiers are
  added to a `StatSheet`; the constructor keeps the authored value. The **serialized `ImpactType`** of
  each row decides the sign: `Recovery` = add, `Reduction` = subtract. `StatSheet.ApplyModifiers` applies it
  (`StatSheet.cs:189-190`: Reduction → `−Value`, Recovery → `+Value`), and every other reader of `Value`
  (`EffectReceiverBase.AdjustCurrentStats` for current HP / Mana) checks `ImpactType` the same way. A
  negative number in a data file is never how a reduction is written.
- **Modifier sources — owner rule Q5** (DEC-006, approved 2026-12-02). **Permanent item modifiers use the
  receiver as their source** (`EffectReceiverBase.AdjustMaxStats` → `AddModifiersFromSource(this, …)`,
  `EffectReceiverBase.cs:72-75`): every permanent modifier of a character shares that one source, so they
  stack, never expire, and are removed only all together (`RemoveModifiersFromSource(receiver)`) or by the
  stat reload on respawn — **no single item can be removed on its own**. **Timed statuses are their own
  source**: each `ActiveStatus` adds and removes its own modifiers (AB-E20, AB-E22). This narrows the
  "owning instance" rule above for item pickups: an item instance is not a modifier source.

> ✅ **Both defects found by the 2026-08-20 audit are now fixed.**
>
> 1. **Runtime modifiers no longer persist.** `Stat.modifiers` used to carry `[SerializeField]`
>    against its own doc-comment and ADR-0001; two leaked `STR +1 Flat` modifiers reached
>    `Assets/SO/Stat/PlayerStats.asset` and `Test.asset` and were committed to git. The assets were
>    cleaned on `sprint-10`, and the attribute was removed on 2026-08-21, so the leak cannot recur.
>    Note the distinction that caused the confusion: `StatModifierGroup.GetStatsModifiers` (was `statsModifiers` / `authoredModifiers`; the
>    bundle on `WeaponStats`) is **correctly** serialized and must stay that way — `SnS_Stat.asset`
>    authors real data there. Only `Stat.modifiers`, the per-stat runtime list, is non-serialized.
> 2. **Derived stats recalculate again.** `BaseStatsSO.RecalculateDerived()` previously skipped its
>    update when *any one* of four values matched (`||` where `&&` was needed), so derived stats
>    stopped updating unless `isDevMode` was on. Fixed on `sprint-10`; the guard now ANDs all
>    comparisons and `AddPrimaryPoint()` calls `RecalculateDerived()` directly.

---

## Formulas

The general formula shape (identical for every entity; coefficients differ per entity):

```
derivedStat = baseConstant + level × perLevel + Σ(primaryStat × coefficient)
```

- `baseConstant` — the stat's floor at level 0 with no primary contribution.
- `perLevel` — flat growth per level (0 for percentage/fixed stats).
- `coefficient` — how much each contributing primary stat adds.
- Percentage stats additionally apply a `clamp(value, min, max)`.

> **The per-entity `baseConstant`, `perLevel`, and coefficients for all 16 derived stats,
> for the player and every enemy archetype + boss, are stored in
> `ToolExcel/stat_system_formula_reference.xlsx`.** The TTK-balanced level 1→20 curve and the
> creep/elite/champion + boss multipliers are in `design/balance/combat-balance-2026-07-07.md`
> and the live emulator `design/balance/stat_system_leveled_v2.xlsx`.

This formula is implemented once in code by
[`DerivedStatFormula.Evaluate()`](../../Assets/Script/System/StatSystem/DerivedStatFormula.cs); the
GDD/Excel numbers map 1:1 onto its `baseConstant`, `perLevel`, and `contributions` fields.

---

## Edge Cases

| Scenario | Expected behaviour |
|----------|--------------------|
| Percentage stat given a `perLevel > 0` | Disallowed by design — keep `perLevel = 0` (see Detailed Rules) |
| Derived formula references another derived stat | Not allowed — contributions reference **primary** stats only, to avoid circular dependency |
| Level set below 1 | Clamped to 1 (`BaseStatsSO.Level` setter) |
| Missing `StatType` in the authored list | Backfilled to 0 on load (`EnsureInitialized`) |
| Duplicate / null stat entries | Dropped on load, keeping the List ↔ Dictionary 1:1 invariant |

---

## Dependencies

| System | Relationship |
|--------|-------------|
| Damage & Health | Consumes HP / Defense / damage stats; damage application should apply Defense (currently `finalDamage = rawDamage` — see combat balance doc) |
| Character / Enemy AI | Each entity owns a `BaseStatsSO`; enemy `Level` is intended to track dungeon floor |
| Per-Run Upgrades | Upgrade cards add primary points / modifiers through the `BaseStatsSO` API |
| HUD | Subscribes to `BaseStatsSO.OnStatChanged` to display health/mana/etc. |

Storage architecture (List + runtime Dictionary) is recorded in
[ADR-0001](../../docs/architecture/adr-0001-statsystem-dual-data-structure.md).

---

## Tuning Knobs

All concrete values are **edited in `ToolExcel/stat_system_formula_reference.xlsx`** and then
mirrored into the ScriptableObject assets. The knobs are:

| Knob | Meaning |
|------|---------|
| `baseConstant` (per stat, per entity) | stat floor |
| `perLevel` (per flat stat, per entity) | vertical growth per level |
| primary `coefficient` (per stat, per entity) | build/identity weighting |
| primary stat allocation | player build direction |
| rank multipliers (creep/elite/champion) | enemy power tier — see balance doc |
| boss formula | boss stat curve — see balance doc |

---

## Acceptance Criteria

- [x] Every derived stat recalculates when a primary stat or the level changes — fixed on
      `sprint-10`; `AddPrimaryPoint()` now also calls `RecalculateDerived()` directly.
- [ ] Percentage/fixed stats have `perLevel = 0`.
- [ ] Derived formulas reference only primary stats (no derived-on-derived).
- [ ] The coefficients in the SO assets match `ToolExcel/stat_system_formula_reference.xlsx`.
- [ ] `BaseStatsSO.Get(StatType)` returns the authored value for every stat at O(1).
