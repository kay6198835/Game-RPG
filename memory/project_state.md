# Project State

Updated **2026-11-28** (doc-truth pass `/doc-sync --auto` at `origin/sprint-24` `d7105421`, after the
2026-11-28 wrap-up). Bug statuses follow the 2026-11-28 triage in `production/qa/bugs/BUG-*.md`, the
source of truth; live list `production/qa/open-bugs.md`. Claim sweep: `production/qa/doc-truth-2026-11-28.md`.
Previous update: **2026-11-22** (`1e5afb3c`). This pass added the "2026-11-22 → 2026-11-28" section;
the sections below it are the earlier snapshots plus their deltas.

## Delta 2026-11-22 → 2026-11-28

| # | Change | Commit(s) | Impact |
|---|--------|-----------|--------|
| R62 | `INegativeReceiver<TCore> : INegativeReceiver` — every hurtbox takes damage again | `e47f5c38` | **BUG-135 FIXED** (runtime, QA run `20261127-0228`) |
| R63 | Room JSON loaded from `RoomFile.roomJson` (`TextAsset`); 20 library entries linked | `7a41d7c4` | Bug #15 / TD-022 fixed in code; Player build not run |
| R64 | Build clean-up: TMP "Examples & Extras" deleted (`TMP_TextInfoDebugTool.cs`), `FasTestEnemyDeath` removed, test scenes → `Assets/QA/Scenes/Test` | `070bc0a5` | BUG-126 looks fixed (NOTE-20261128-4) |
| R65 | Ability damage through `IEffectReceiver.ApplyDamage` (`DamageEffect`); Delivery / Payload split (`DeliveryEffectBase`, `PayloadEffectBase`, `SelfApplyEffect`); dead guard `EffectReceiverBase.IsDead`; `Runtime/SpawnMono/` → `SpawnMonoEffect/`, new `SpawnMono/Trap` | `b001d78e`, `85899a52`, `f2a580b2`, `8377ebaf` | BUG-136 (S3, `Trap`) |
| R66 | `StatModifier.value` is a magnitude (0.1..999), `impactType` serialized, `StatSheet` takes the sign from it; `StatModifierGroup.vitalModifiers` and the `VitalModifier` class removed | `df9e98fe`, `83800891` | **BUG-117 FIXED**; 8 modifier assets without an `impactType` key (NOTE-20261123-1, owner) |
| R67 | Status registry (B6): `ActiveStatus` list in `EffectReceiverBase`, keyed by `(AbilityInstance, effect asset)`, ticks in `Update()`, cleared only on death / respawn; `SourceEffect` deleted | `bb142acc`, `00cc9e56` | BUG-092 / BUG-118 / BUG-100 look resolved in code (NOTE-20261128-2, -3) |

**Open bugs:** 36 (5 S1: BUG-087, 092, 096, 108, 122). **Demo priority (2026-11-28 triage):** BUG-122 / 086 /
065 (death → Game Over) → BUG-130 (dash soft lock) → BUG-096 → Player build (room JSON, BUG-126, BUG-116).
**EventID:** 25 values, unchanged (`EventManager.cs` not touched in range).
**Build:** COMPILED `fa206f82` (2026-11-27 standup); Player build not run. **Root `CLAUDE.md`** untracked since
`c40da7b8` (owner's local copy only).

## Delta 2026-11-15 → 2026-11-22

| # | Change | Commit(s) | Impact |
|---|--------|-----------|--------|
| R53 | `PlayerDashState` (10 player states); dash toggles the hurtbox | `91c42d79`, `67c188b3`, `1e5afb3c` | BUG-130 (S2 dash soft lock) |
| R54 | Map / spawn restructure: `EnemyManager` and Grid under Room, `LevelManager` by reference, start / end rooms by `RoomType` | `5e4ddb06` … `a48ed6c7` | map README re-verified 2026-11-18 |
| R55 | Ranged basic attack scales with `PhysicalDamage`; ShootSpirit removal | `073f2421`, `3a2659ce`, `1d05475a` | NOTE-20261104-4 owner decision |
| R56 | Death event on `PlayerDeathState.AnimationOnAction()`; `OnDeath()` idempotent; boss exit → `UIEvents.RequestReturnToMainMenu()` | `49c58e35`, `abdbb332`, `06adc2a0` | BUG-122 PARTIAL, BUG-086 Open |
| R57 | Enemy hit from out of view → `EntityInvestigateState` | `c613e641` | — |
| R58 | Pathfinding nodes on tile centres, no corner cutting, `IsLineWalkable()` | `0e0dc874` | AStar tests updated |
| R59 | Knockback on hit (`CharacterInputBase` → `IMovement.ApplyKnockback`) | `19540dff` | BUG-133 (direction) |
| R60 | Player spawned through `IObjectPoolService`; `PlayerManager.Enable()` / `Disable()` unused | `be973605` | NOTE-20261122-1 |
| R61 | `INegativeReceiver<TCore>` (`InvicisibleHurtbox`); `NegativeReceiverBase` no longer implements `INegativeReceiver` | `8005d27e` | **BUG-135 (S1): no hit damages anyone** |

**Open bugs:** 37 (6 S1: BUG-087, 092, 096, 108, 122, 135). **Demo priority:** BUG-135 → BUG-122 / 086 /
087 (death → Game Over) → BUG-130 → BUG-096 → BUG-126 (Player build). **EventID:** 25 values, unchanged.
**Build:** COMPILED `a34c8404` (2026-11-20 standup); Player build not run.

## Delta 2026-11-14 → 2026-11-15

No game code changed on `sprint-22` (only `Assets/QA/` suites, QA reports, triage). Owner branch
`docs/gdd-pathfinding-ability` (`f6921dc9`, `3b02df7d`: `PlayerDashState`, Bonfire, `InteractiveObjectsRoom`,
`NormalRoom_20`) is not merged — not reflected; inbox NOTE-20261115-6/7 (Needs owner).

**Triage 2026-11-15:** FIXED in code (awaiting runtime / hand check) — BUG-063, 109, 115, 124. FIXED —
BUG-084 (64 EditMode tests PASS, run `20261114-2357`). New — **BUG-125** (S2, melee stage damage added
twice, `Weapon.FinalDamage()`), **BUG-126** (S2, `using UnityEditor` in a TextMesh Pro example — Player
build break), BUG-127 (S3, Mage bolt speed 1), BUG-128 (S4, capture scenes miss a script).
Sprint-23 order per triage: BUG-122 → BUG-125 → BUG-096/097 → BUG-126 → BUG-117+120+123 → BUG-065+086.

## Delta 2026-11-07 → 2026-11-14

| # | Change | Commit(s) | Impact |
|---|--------|-----------|--------|
| R47 | **Stat split:** `BaseStatsSO` data only (`level`, `PrimaryStatEntry`, `DerivedStatFormula`); per-character `StatSheet : IStatService` owned by `StatHandlerBase`; `Stat` runtime-only, not serialized; 15 stat assets migrated (Paladin INT 100 → 10, Boss HP 4450 → 1080) | `a0e250fb` | BUG-063 site gone, BUG-115 leaked modifiers gone (files unchanged — NOTE-20261114-1); ADR-0001 Amendment 2 |
| R48 | Enemy sight / view cone / idle / move time computed from stats (`EntityData.RangeView()` = MaxRangeAttack × 1.2, etc.) | `a0e250fb`, `38d40925` | Role sight values of 2026-11-04 replaced |
| R49 | Pooled reuse: `Pool.Reload()` moves before activating; `ReloadComponent()` resets velocity / attack timer / hold / action flags; enemy Defense `damage × 100 / (100 + Defense)` | `b33dedf9` | BUG-124 looks fixed; enemy balance table out of date |
| R50 | Assembly definitions (`GameRPG.asmdef`, 3 Editor assemblies, `GameRPG.EditModeTests`), 9 EditMode test files under `Assets/Tests/EditMode/`; `Path` → `NavPath` | `9c11c672`, `47f66ddb`, `d9776bb8` | BUG-084 unblocked in code (compiled 2026-11-13; Test Runner result missing) |
| R51 | Paladin combo + attack-flow debug probe; `WeaponHolderBase` reads `IStatService` lazily | `38d40925` | — |
| R52 | Rain Arrows wired to `RainArrows.prefab`; `_context` read in `Launch()`; clips despawn by event | `285e6900` | BUG-109 item 1 looks fixed |

**Build:** ✅ COMPILED `d9776bb8` + owner working tree (2026-11-13 standup, 148 s). **Player build:** not run.
**EventID:** 25 values (unchanged since `6094aa10`; the list further down predates `ON_ROOM_CLEARED`).

## Delta 2026-11-05 → 2026-11-07

| # | Change | Commit(s) | Impact |
|---|--------|-----------|--------|
| R42 | Death is a sticky input flag: `ICharacterInput.IsDeath` / `OnDeath()`; `NegativeReceiverBase` calls it on a lethal hit; player and enemy states read it first; `OnLethalHit()` deleted; `CharacterInputBase.ReloadComponent()` clears it | `4097be4c`, `1c3a34fc` | Enemy death and respawn path; player death state reached from any state |
| R43 | `Entity.OnEnable()` calls `core.ReloadCore()`; `EntityInput.ReloadComponent()` re-records `spawnPoint` | `d2d45973` | BUG-124 |
| R44 | Renamed serialized keys migrated in data (`SnS_State1-3`, `SnS_Stat`, stat effect assets) | `fbab752a` | BUG-105, BUG-121 FIXED (awaiting runtime) |
| R45 | Player body collider moved off the Player layer | `6f5322f6` | Owner check pending |
| R46 | Room presets limited to five demo roles; Tank clips re-sprited (other assets in `06204474` not checked) | `dd1ec12d` | Content |

**Triage 2026-11-07:** FIXED (awaiting runtime / Player build) — BUG-105, 107, 116, 121. PARTIAL —
BUG-106, 108, 115. New — **BUG-122** (S1: `ON_PLAYER_DEATH` never fires, no Die clip sends
`EndRangeTrigger`), BUG-123 (S3), BUG-124 (S3). Top demo blockers: BUG-122, BUG-096 (Boss room
sealed), BUG-097 (run starts in the boss room).

Snapshot of actual code state. Long form: `CLAUDE.md`. Per-system current docs and change logs:
`docs/systems/<system>/README.md` + `CHANGELOG.md`.

---

## Build status

✅ **Editor: COMPILED** — the 2026-11-05 standup batchmode run on the committed `ea00b3a4`
(`028fdb90` adds only `.md`). **Player build: not run.**
`CharacterData.cs` no longer imports `UnityEditor.Animations` (`6094aa10`), so BUG-116 looks fixed in
code; the bug file is still Open. A pre-push static gate now exists for pushes to `main`
(`3e3f6f10`, `c7fbd69e`, `1da76e9a`).

---

## Structural changes 2026-10-31 → 2026-11-05

| # | Change | Commit(s) | Impact |
|---|--------|-----------|--------|
| R34 | **Abilities v1 deleted** (`System/Skill_Ability/` + SO assets); `WeaponSO` → `System/Item/`; `EntityWeapon`, `EntityEffectStats`, `Spell`, `IEffectable` deleted | `6094aa10` | v2 is the only ability path; checklist 18 resolved in code, no ADR |
| R35 | `EventID` 24 → **25** (`ON_ROOM_CLEARED`, emitted by `RoomCell`, 0 subscribers) | `6094aa10` | — |
| R36 | `CharacterBase.ApplyCharacterData()`; `Entity.SetCharacterData()` called by `EnemySpawner` on every spawn (`EnemySpawnEntry.Data`) | `6094aa10` | BUG-106 enemy half, BUG-107 item 2 look fixed |
| R37 | `StatHandlerBase` on a per-character runtime clone (`CharacterData.CreateRuntimeStats()`); `IStatService<TCore>`; vitals clamp on a lowered max | `6094aa10` | BUG-115 runtime path looks fixed |
| R38 | `CharacterData.animationController` → `RuntimeAnimatorController` + `[FormerlySerializedAs("aima")]`; `EntityData.aima` / `movementVelocities` / `rangeCheckAttack` removed; `StatType.MaxRangeAttack` 112 / `MinRangeAttack` 113; move speed from `StatType.MoveSpeed` | `6094aa10` | BUG-116 looks fixed; BUG-108 |
| R39 | `AutoOpenRoomTypes` (Shop / Rest / Treasure) open doors on load; Buff room authored as `TreasureRoom` | `6094aa10` | BUG-096: only Boss left |
| R40 | `[FormerlySerializedAs("authoredModifiers")]` on `StatModifierGroup.statsModifiers` | `1370136c` | BUG-121 half fixed |
| R41 | `FastTest/QAProbe/` automated player-flow probe | `79ad79b2` | Test tooling only — **deleted 2026-12-03** (DEC-012, `46c8fcf`); `Assets/QA/Runtime/Suites/QAPlayerFlowSuite.cs` replaces it |

Triage hints for Saturday: inbox NOTE-20261105-1 (standup) and NOTE-20261105-2 (this pass).

---

## Structural changes since the last update (2026-10-10 → 2026-10-31)

| # | Change | Commit(s) | Impact |
|---|--------|-----------|--------|
| R24 | `IObjecPoolService` → **`IObjectPoolService`** (file name kept) | `cae75317` | ADR-0004 body not amended |
| R25 | `LightningController` → **`DamageArea`**, `RuneCircleController` → **`CircleSummon`**; Rain Arrows (`DamagesInManyPos`, `RainArrowsProjectile`) | `cae75317`, `5c8245c9` | BUG-072 now on `DamageArea`; BUG-109 |
| R26 | `StartGameSystem/` → **`RoomGameSystem/`**: `PedestalChampionController` (was `ChampitionController`), `UpgradeController`, empty `ShopController` | `041292ce` and earlier | BUG-096, BUG-102 |
| R27 | **`EffectReceiverBase`** + `PlayerEffectReceiver` / `EntityEffectReceiver` (`IEffectReceiver`): timed / per-tick stat effects moved out of `VitalStatsBase`; `SourceEffect` pooled visual | `786c031b`, `6e484f0c` | BUG-071, BUG-100, BUG-117, BUG-118 |
| R28 | `VitalStatsBase` keyed by `VitalStatType`; `IVitalComponent` = current values only; `CharacterBase.Reborn()` → `core.ReloadCore()`; `ON_PLAYER_READY` from `VitalStatsComponent.ReloadComponent()` | `786c031b`, `6e484f0c` | BUG-066/070 shape changed, BUG-114, BUG-119 |
| R29 | `RegenComponent` (`IRegenResource`), `WalletComponent` (`IWallet`), `VitalModifier` | `3d768b3d` | BUG-111, BUG-117 |
| R30 | Item effects: `StatModifierEffect` (abstract), `ModifierMaxStatsEffect`, `ModifierCurrentStatsEffect`, `CoinModifierEffect`; old three deleted | `3d768b3d` | BUG-120; NOTE-20261031-10 |
| R31 | `StatPointSession` extracted; stats panel in the GameplayUI Character tab (`StatsPanel`, `StatRowView`); `StatsUIController` unregistered | `1bc5d2ad`, `24f72474`, `da8275fc` | — |
| R32 | `StatModifierGroup.authoredModifiers` → `statsModifiers` (no `[FormerlySerializedAs]`) | `343a3830` | BUG-121 |
| R33 | `FastTest/CombatTest/` scene builder, `TrainingDummy`, `AttackFlowDebugger` | `87e053b4`, `fc98fa2a` | Test tooling only |

Earlier structural changes (R5–R23) are recorded in `CLAUDE.md` history entries.

---

## Open bugs (bug-file status, 2026-10-31)

| # | Sev | Description | Location |
|---|-----|-------------|----------|
| BUG-116 | S1 | Runtime `CharacterData` imports `UnityEditor.Animations` — Player build fails | `CharacterData.cs:2,20` |
| BUG-108 | S1 | `CharacterData` serialized-key loss on enemy data (stats key restored in `fc98fa2a`; `weaponSO` still unread — NOTE-20261031-7) | `CharacterData.cs` |
| BUG-096 | S1 | Marker-less rooms never open; start room only via the Champion | `RoomGeneraterController.cs` |
| BUG-087 | S1 | PARTIAL: one UIFlow `ON_PLAYER_DEATH` subscriber; no `GameManager` | `PlayerDeathState.cs` |
| BUG-121 | S2 | `authoredModifiers` → `statsModifiers` rename loses authored modifiers | `StatModifierGroup.cs:23-24` |
| BUG-120 | S2 | Item stat effects apply nothing | `StatModifierEffect.cs` |
| BUG-117 | S2 | `VitalModifier` not serializable, sign inverted, reduction applied twice | `VitalModifier.cs`, `EffectReceiverBase.cs:44-52` |
| BUG-113 / 114 / 115 | S2 | Stat "max" has two meanings; vitals snapshot; player mutates the shared stat asset | `BaseStatsSO.cs`, `VitalStatsBase.cs` |
| BUG-110 | S2 | Weapon drop / pickup bookkeeping removed | `WeaponHolderBase.cs` |
| BUG-106 / 107 | S2 | Weapon + abilities only applied by `Player.SetCharacterData()`; 107 PARTIAL | `AbilityHolderBase.cs:77`, `WeaponHolderBase.cs` |
| BUG-109 | S2 | Rain Arrows reads `_context` before `Launch()`; destroys a pooled object | `DamagesInManyPos.cs` |
| BUG-105 | S2 | `attackDamege` → `attackDamage` without `[FormerlySerializedAs]` | `AttackSO.cs:10` |
| BUG-100 | S2 | Timed buffs share one modifier source (now `context.Caster`) | `EffectReceiverBase.cs:86-91` |
| BUG-097, 095, 072, 066/070, 086, 084 | S2 | Unchanged — see `CLAUDE.md` | — |
| BUG-118, 119, 111, 112 | S3 | HoT/DoT throws; heal not clamped; regen breaks once wired; NPC prefabs missing scripts | see `CLAUDE.md` |
| BUG-103, 102, 092, 071, 065, 099, 101, 068, 073, 079, 083, 090 | S3 | Unchanged / see row notes in `CLAUDE.md` | — |
| BUG-104, 098 | S4 | Unchanged | — |
| BUG-063 | — | ACCEPTED (deferred to demo prep) | `Stat.cs` |

---

## EventID enum (current on `sprint-20` — 24 values, unchanged)

`ON_PLAYER_ON_DOOR`, `ON_PLAYER_DEATH`, `ON_REALOAD_GAME`, `ON_LOAD_MAZE_DONE`, `ON_LOAD_MAP`,
`ON_OPEN_DOOR`, `ON_GET_SPAWN_POSITIONS`, `ON_DONE_SPAWN_ENEMY`, `ON_SPAWN_EXTRA_ENEMY`,
`ON_TEST`, `ON_ENEMY_DEATH`, `ON_ROOM_CLEAR`, `ON_OPEN_STATS_PLAYER_UI`,
`ON_CLOSE_STATS_PLAYER_UI`, `ON_INCREASE_STATS_BY_UI`, `ON_DECREASE_STATS_BY_UI`,
`ON_CHANGE_STATS_BY_UI_RUN_TIME`, `ON_UPDATE_STATS_BY_UI`, `ON_REVERT_STATS_BY_UI`,
`ON_RESTORE_STATS_BY_UI`, `ON_RESET_STATS_UI_SESSION`, `ON_DROP_ITEM`, `ON_COLLECT_ITEM`,
`ON_PLAYER_READY`

Still missing: `ON_PLAYER_TAKE_DAMAGE`. `ON_ROOM_CLEAR` has no producer.

---

## Key API changes to be aware of

| Contract | Was | Is now |
|---|---|---|
| Pool service | `IObjecPoolService` | `IObjectPoolService` (file `IObjecPoolService.cs`) |
| Summon runtime | `LightningController`, `RuneCircleController` | `DamageArea`, `CircleSummon` |
| Champion | `StartGameSystem/ChampitionController` | `RoomGameSystem/PedestalChampionController` |
| Stat effects | `IVitalComponent.BuffDebuffForDuration()` etc. | `IEffectReceiver` (`EffectReceiverBase`) |
| Current values | `IVitalComponent` keyed by `StatType` | keyed by `VitalStatType`; missing key → `0` |
| Character reset | `VitalStatsComponent.Reborn()` | `ICharacter.Reborn()` → `CoreBase.ReloadCore()` → `ReloadComponent()` |
| Modifier list field | `StatModifierGroup.authoredModifiers` | `statsModifiers` + `vitalModifiers` (BUG-121, BUG-117) |
| Item effects | `Recovery` / `StatModifier` / `CurrencyEffectDefinition` | `StatModifierEffect` family, `CoinModifierEffect` |
| Room-clear event | `ON_CLEAR_ENEMY` | `ON_OPEN_DOOR` (`221d54be`) |
| `AttackSO` damage field | `attackDamege` | `attackDamage` — old assets keep the old key (BUG-105) |

---

## Stubs / unimplemented

- `EffectReceiverBase.AdjustCurrentPerTimeForDuration()` — `throw new NotImplementedException()` (BUG-118)
- `ShopController` — empty; `UpgradeController` — stub
- `RegenComponent.Regenning()` — no caller (BUG-111)
- `CoinModifierEffect`, `ModifierMaxStatsEffect`, `ModifierCurrentStatsEffect` — `abstract`, cannot be authored
- `UIFlow/Gameplay/Popup/PopupPanel.cs` — empty `: UIPanel`
- UIFlow `RealLoginService`, `RealInventoryProvider`, `RealQuestProvider` — stubs
- `SpawnProjectileBase.pierceCount`, `RoomModel.overflowPercent` — serialized, never read
- `PlayerUserItemState` — extends `MonoBehaviour` (TD-001); `TalentManagger` hardcoded (TD-018)
- `tests/` — only `.gitkeep`; real tests now in `Assets/Tests/EditMode/` (2026-11-12, BUG-084 Test Runner result pending)

---

## Undocumented systems (no GDD / no ADR)

| System | Location | Gap |
|--------|----------|-----|
| Effect receiver / source effect | `Character/Base/EffectReceiverBase.cs`, `Runtime/ImpactMono/` | Plan doc only (`CHANGELOG-DOCS` 2026-10-27); no ADR |
| Regen / Wallet | `RegenComponent.cs`, `WalletComponent.cs` | Wallet in the item GDD direction; no ADR |
| Room game system (Champion / Upgrade / Shop) | `Assets/Script/System/RoomGameSystem/` | No GDD |
| UIFlow | `Assets/Script/UIFlow/` | No GDD, no ADR |
| Projectile layer | `ProjectileBody.cs`, `IProjectilePayload.cs` | No ADR |
| Abilities v2 | `Assets/Script/System/Abilities/` | No GDD of its own |
| Pathfinding, Object pooling | `System/Pathfinding/`, `System/PoolableService/` | No GDD (BUG-052) |

---

## Demo fix priority

1. **BUG-116** — runtime `CharacterData` must not import `UnityEditor` (blocks every Player build).
2. **BUG-121 / BUG-105 / BUG-108 residual** — restore the lost serialized keys; decide a guard for the rename pattern.
3. **BUG-096** — zero-spawn branch in `LoadRoom()` for Boss / Buff / Rest / Shop.
4. **BUG-106 / BUG-110 / BUG-107** — weapon + ability setup outside `SetCharacterData()`; weapon swap bookkeeping.
5. **Stat-reduction epic** — BUG-115 → BUG-113 → BUG-114, with BUG-117 / BUG-119.
6. **BUG-120** and NOTE-20261031-10 — make item effects concrete.
7. **Play Mode smoke** (CombatTest scene now available) — Champion confirm, abilities, ranged weapon, one kill, one room transition.
8. **BUG-066/070**, then death path BUG-086 → BUG-065 → BUG-087.
9. **Bug #15** before the first standalone build; **BUG-084** before TD-014.
