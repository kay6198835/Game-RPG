# QA case catalog

The single list of every QA case. IDs are stable: a case keeps its ID forever, even when its code moves.
A retired case keeps its row with status **Retired**; its ID is never reused.

- **ID**: `QA-<SYS>-NN`. A case run once per class or per ability slot adds a suffix:
  `QA-PLY-05.Paladin`, `QA-ABL-01.Archer.Secondary`.
- **Type**: AUTO = runs in `run-weekly.ps1`, no human. MANUAL = needs eyes or feel; it lives in
  `qa-automation/manual/manual-weekly-checklist.md`. HYBRID = AUTO checks the numbers, MANUAL checks how it
  looks.
- **Priority**: P0 smoke (always runs) · P1 regression (always runs) · P2 deep (runs only in a week when the
  change scan touches that system, or with `-Deep ALL`).
- **Group**: the QA scene that runs it (STATIC runs in Edit Mode with no scene).
- **Planned**: an AUTO row marked **Planned** has its expected result agreed but no suite code yet (written by
  `/pm-daily` S3a, which has no access to `Assets/QA/`). Until the code exists the run cannot produce it; the
  daily QA report lists it as NOT RUN (reason: planned, no suite code) and its check is covered by the MANUAL
  row or charter named in the row. Implement it in the suite named for its system, then drop the marker.
- **Break-case charters** (exploratory sessions with a goal, time box and oracle) live in
  `qa-automation/cases/break-charters.md`.
- **Source**: where the case code lives. Each suite file lists its cases in `Run()` in this order. Exception:
  `QAEnemySuite` runs QA-ENT-09…14, 16, 17, then QA-ITEM-02…12, then QA-ENT-15 and QA-ENT-08 last (those let the
  enemy hit the player).

## Systems

| SYS | System | Group / scene | Suite | Code under test |
|---|---|---|---|---|
| PLY | Player spawn, class pick (Champion monument), states | PLAYER / `QA_PlayerFlow` | `QAPlayerFlowSuite` | `Character/Player/`, `Character/Base/`, `System/PlayerSystem/`, `System/StartGameSystem/` |
| CMB | Basic attack: melee damage + combo, ranged projectiles | PLAYER / `QA_PlayerFlow` | `QAPlayerFlowSuite` | `Weapons/`, `WeaponHolderBase`, `ProjectileBody` |
| ABL | Abilities v2: cast, cost, cooldown, effects | PLAYER / `QA_PlayerFlow` | `QAPlayerFlowSuite` | `System/Abilities/`, `AbilityHolderBase` |
| UI | In-game HUD bound to the player | PLAYER / `QA_PlayerFlow` | `QAPlayerFlowSuite` | `UIFlow/` (`RealPlayerDataProvider`, hotbar) |
| VIT | Current HP / Mana, damage into the player, death | VITALS / `QA_Vitals` | `QAVitalsSuite` | `VitalStatsBase`, `NegativeReceiverBase`, `PlayerDeathState` |
| ENT | Enemy: pooled spawn, weapon, damage, death, respawn; states (idle, move, take damage, death, attack); effect receiver | ENEMY / `QA_Combat` | `QAEnemySuite` (+ `QAEnemySuite.Behaviour.cs`) | `Character/Entity/`, `EffectReceiverBase` |
| EVT | Event bus | SYSTEMS / `QA_Systems` | `QASystemsSuite` | `Manager/EventManager.cs` |
| STAT | Stat modifiers, asset hygiene | SYSTEMS / `QA_Systems` (+ STAT-10 in PLAYER) | `QASystemsSuite` | `System/StatSystem/` |
| POOL | Object pool | SYSTEMS / `QA_Systems` | `QASystemsSuite` | `System/PoolableService/` |
| MAP | Room clear counter, map / room models, room JSON | SYSTEMS / `QA_Systems` | `QASystemsSuite` | `Map/`, `Database-SO/Modal/`, `Assets/Data/Json/Room/` |
| PATH | A* pathfinding | SYSTEMS / `QA_Systems` | `QASystemsSuite` | `System/Pathfinding/` |
| ITEM | Item drop table; drop on enemy death; player pickup; what a pickup gives | SYSTEMS / `QA_Systems` (+ ITEM-02…12 in ENEMY) | `QASystemsSuite`, `QAEnemySuite` (+ `QAEnemySuite.Items.cs`) | `System/Item/`, `ResourceReceiver`, `PlayerResourceReceiverState`, `EffectReceiverBase`, `WalletComponent` |
| STATIC | Asset and source hygiene | STATIC (Edit Mode) | `QAStaticChecks` | `Assets/**` |
| UNIT | EditMode unit tests (NUnit, no scene). One case per test, ID `QA-UNIT.<Class>.<Test>`, always P0; added 2026-11-12 | UNIT (Unity Test Runner, EditMode) | `Assets/Tests/EditMode/*.cs` | `GameRPG` assembly |

The path → system map used by the weekly change scan is `qa-automation/config/impact-map.json`.

## AUTO cases

| ID | Pri | Case | Expected | Known bug | Unit mirror |
|---|---|---|---|---|---|
| QA-PLY-01 | P0 | Player spawns once at the spawn point | 1 Player, at the spawn point, camera parented, input/weapon/ability/stat/vital components found | | |
| QA-PLY-02 | P2 | Before a class is picked: attack and ability input | OBSERVED — design open: is an unpicked player meant to be unarmed? | | |
| QA-PLY-03.<Class> | P0 | G at the monument opens the confirm panel | `UIEvents.OpenConfirnPanel` raised exactly once | | |
| QA-PLY-04.<Class> | P1 | Nothing changes before Confirm | `Player.Data` unchanged, no `ON_OPEN_DOOR` | | |
| QA-PLY-05.<Class> | P0 | Confirm applies the class | Data, name, animator controller, weapon (exactly one), HP/Mana full, `ON_OPEN_DOOR` once, unpaused, panel hidden | | |
| QA-PLY-06.<Class> | P1 (fix verification A4 / A5 / BUG-130, 2026-12-02) | Dash (added 2026-11-17, `91c42d79`; expected changed 2026-12-02 for `224b8ee5`, `0904ea93`, `f03a5d09`): class picked, aim 3 units to the right, tap Space. Runs on Paladin, Archer and Mage (all class controllers have `IsDash` since `f03a5d09`). Judged through the state machine probe (`StateMachine.CurrentState is PlayerDashState`), never the removed `Dash: Exit` log | **Today's suite code:** enters `PlayerDashState` within 0.6 s; moves ≥ 0.3, ≥ 70 % toward the aim; back to Idle / Move (WaitIdle). **Target (hand-off 2026-12-02):** distance ≈ 1.33 u (MoveSpeed × `DASH_POWER` 2.5 × ≈ 0.167 s window), tolerance ± 0.3 u scaled by the class MoveSpeed; Idle (no input) or Move (held input) within ≤ 0.6 s of the press; exactly one `PlayerDashState` enter and one exit per Space. S3c reads the "dash moved the player X" and MoveSpeed notes against the 1.33 u target and reports them in the fix-verification row. Harness work needed for the tight asserts: QA-PLY-08 | — (BUG-130 mapping removed 2026-12-02, E3: a dash FAIL is reported FAIL) | |
| QA-PLY-07.<Class> | P1 | Dash spam (owner ask A10, added 2026-12-02; suite code 2026-12-03, DEC-013): 11 Space taps 0.1 s apart (1 s), sampled 2 s | ≥ 1 dash; every gap between two dash entries ≥ `DASH_COOLDOWN` (read by reflection; missing field = FAIL "cooldown not merged"); ≥ 2 dashes in the 1 s of spam (the cooldown re-arms); every entry has an exit and the player is not in `PlayerDashState` at the end. Manual twin MAN-PLY-11. **Hand-off 2026-12-03 (P0, all three classes):** `DASH_COOLDOWN` = 0.5 s exists at `7d936f26` (`public static float`). **HEAD expectation: FAIL** — `PlayerBasicState.cs:78` enters the dash without `CanDash` (NOTE-20261204-1); report as a real FAIL linked to NOTE-20261204-1 (never KNOWN) with the entry count and the entry times. If it PASSes, S3c records the exact tap sequence for S4 | — (NOTE-20261204-1: real FAIL, deliberately unmapped) | |
| QA-PLY-08.<Class> | P1 | **Planned.** A9 `CaseDash()` timing (added 2026-12-02): 10 presses per class, time from the Space press (not from state enter) to the dash exit and to Idle / Move | every press: one enter, one exit, exit ≤ 0.6 s after the press; report min / median / max per class. Harness work needed (new timing loop in `CaseDash`, not a rename). Interim: QA-PLY-06 notes, charter BC-20261202-02 | | || QA-PLY-09 | P2 | Lethal hit mid-dash (added 2026-12-02; suite code 2026-12-03, runs once, last in the player suite because the player stays dead, BUG-087): Space, then damage 100 × max HP through the hurtbox on the first dash frame (before `AnimationOnAction`) | `PlayerDeathState` within 0.45 s of the hit (R1 accepted: death applied when the dash ends, ≤ 0.4 s + 1 frame); no death within 1.5 s = FAIL | — (R1 is encoded in the limit) | |
| QA-PLY-10.<Class> | P1 | Dash blocked by Stun and Root (DEC-013 b / c; suite code 2026-12-03): (1) `PlayerMovement.Lock(source)`, tap Space; (2) MoveSpeed Flat Reduction to 0 (a root has no status of its own: Root = MoveSpeed 0), tap Space | 0 dash entries in 0.6 s for each; MoveSpeed restored after the modifier is removed; a MoveSpeed above 0 under the root modifier is a test-setup FAIL, not a dash result. **Expected changed 2026-12-03 (DEC-013 b):** the old line "rooted: 0 u moved and still leaves the dash" is out of date — a rooted player **cannot start** a dash. Stun is only producible through a direct `IMovement.Lock()` (NOTE-20261204-2, DEC-014: no ability uses Stun), which is what step (1) does. **HEAD expectation: FAIL** on both steps (bypass at `PlayerBasicState.cs:78`, NOTE-20261204-1) — real FAIL, report enters while locked and while rooted | — (NOTE-20261204-1: real FAIL, deliberately unmapped) | |
| QA-UI-01.<Class> | P1 | Hotbar shows every bound ability | named hotbar slots = bound abilities | | |
| QA-CMB-01.<Class> | P0 | Melee hit damage = PhysicalDamage + stage damage (+ CritDamage on crit) | exact value; stage damage > 0 | BUG-105 | |
| QA-CMB-02.<Class> | P1 | Melee combo reaches every stage | highest stage = StageCount | | |
| QA-CMB-03.<Class> | P1 | Melee out of range deals no damage | 0 hits at range + 2.5 | | |
| QA-CMB-04.<Class> | P0 | Arrow hits and despawns | hit within 2.5 s; no live `ProjectileBody` 2 s later | BUG-095 | |
| QA-CMB-05.<Class> | P1 | Shots are at least RecoveryTime apart | min interval ≥ `RangeAttackSO.RecoveryTime` | BUG-103 | |
| QA-CMB-06.<Class> | P1 | Attack with no weapon | no attack state, no damage, no exception | | |
| QA-ABL-01.<Class>.<Slot> | P0 Primary / P1 others | Cast pays cost, starts cooldown, applies effect | cooldown event = definition; cost paid in the activation frame; spawn effect hits (`QAProbeTarget` implements `INegativeReceiver` and `IEffectReceiver` since 2026-11-27: ability damage is a `DamageEffect`) / stat effect visible. **2026-12-02 (`8ee8ebb6`):** Paladin data changed — Blessing (Utility) = HP +0.1 Recovery; Avatar of Light (Ultimate) = two HP +0.1 rows + Blur (12) Evasion +0.1 / MoveSpeed +0.1 for 20 s; the +100000 MagicDamage buff is gone. Record the observed numbers, do not judge them (owner question 02 §4 Q1). BUG-137 cascade: all four Paladin slots must not hit the Paladin himself. **Hand-off 2026-12-03: all 12 abilities judged** (Mage / Archer WIP hold A20261201-7 ended; NOTE-20261203-1 superseded by the Paladin kit). Expected cost / cooldown / damage per class and slot = the kit table in `knowledge/system-state.md` § ABL — Class kits (Mage `e6177483`, Archer `a68c0873` incl. new Piercing Shot on `Slot: 3`, Paladin `f9b5ad78` / `b99ac826`). Every cost is Mana (an HP cost is a FAIL). S3c records observed damage on the probe against the ≈ value; a mismatch is a FAIL line with both numbers, not a balance opinion. Section-5 items (AttackSpeed / Evasion / Defense not read, no pierce, no status VFX) are not FAILs | BUG-114 (Paladin Utility, while its file is open) | |
| QA-ABL-02.<Class>.<Slot> | P1 | No recast while on cooldown | second press: no cast, no cost. 2026-12-03: judged for all three classes (WIP ended) | | |
| QA-ABL-03.<Class>.<Slot> | P2 (P1 for hand-off 2026-12-03) | Refused when the cost cannot be paid | no cast, no cost, player alive. 2026-12-03: judged for all three classes; Fireball costs 0 Mana, so QA-ABL-03.Mage.Primary is a SKIP / OBSERVED (nothing to refuse), not a FAIL | | |
| QA-ABL-04.<Effect> | P1 | **Planned.** Per-time vital ticks (added 2026-12-03, `071a405f`, BUG-092 / BUG-118 context): apply each kit tick effect (Fireball Burn, Chain Lightning ManaBurn, Kick-back Trap Bleed, Avatar of Light Regeneration) through a real `EffectReceiverBase` (enemy for Burn / ManaBurn / Bleed, player for Regen) and sample the vital every frame | first tick on the next frame, then every `perTime`; tick count and total: Burn 5 × −5 HP, ManaBurn 6 × −10 Mana (Mana never below 0), Bleed 5 × −8 HP, Regen 10 × +8 HP (clamped at max HP); no tick at or after the end; no exception; `ActiveStatus.Type` recorded (None allowed, DEC-015). Harness work needed (enemy target with Mana; the probe ignores status effects). Interim: charters BC-20261203-03, -04, -05 | | |
| QA-ABL-05.<Ability> | P2 | **Planned.** Status refresh vs stack (added 2026-12-03): Fireball the same enemy twice within 5 s; Volley two waves on one enemy; Piercing Shot twice within 6 s | Burn refreshes its end time (one Burn, ticks ≤ 5 + refresh, never two Burns); Volley Slow refreshed per wave, enemy hit at most once per wave; second Piercing Shot hits harder (ArmorBreak Defense −30 %); enemy MoveSpeed back to normal after the last slow ends. Interim: BC-20261203-03 | | |
| QA-STAT-10 | P0 | Class stat assets unchanged after a full player run | in-memory `FullStatsValue()` of every class stat asset equal before/after | BUG-115 | |
| QA-VIT-01 | P0 | `ReloadComponent` fills HP and Mana to max | current = `StatHandler.GetStatValue` max | | |
| QA-VIT-02 | P0 | Reduction lowers by exactly the amount, raises `CurrentStatsChanged` once | exact | | |
| QA-VIT-03 | P1 | Reduction larger than current clamps at 0 | 0 | | |
| QA-VIT-04 | P1 | Recovery below max restores exactly the amount | exact | | |
| QA-VIT-05 | P1 | Recovery never pushes above max | ≤ max | BUG-119 | |
| QA-VIT-06 | P0 | Damage through the player hurtbox lowers HP, player survives | 0 < lost ≤ sent | | |
| QA-VIT-07 | P0 | Lethal damage → `PlayerDeathState` + `ON_PLAYER_DEATH` | HP 0, state entered, event emitted. **2026-12-03: BUG-122 fix verification (P0)** — `PlayerDeathState : PlayerState` (`071a405f`); KNOWN mapping removed, a FAIL is a FAIL. Suite runs on Paladin only (`QASceneBuilder` wires `QAVitalsSuite.playerClass` = Paladin); Archer / Mage → QA-VIT-20.<Class> (planned), interim BC-20261203-09 | — (BUG-122 entry removed 2026-12-03) | |
| QA-VIT-08 | P0 (fix verification 2026-12-03) | `ON_PLAYER_DEATH` emitted once per death | exactly 1. **2026-12-03: BUG-086 fix verification** — KNOWN mapping removed | — (BUG-086 entry removed 2026-12-03) | |
| QA-VIT-09 | P1 | Recovery raises `CurrentStatsChanged` once; a zero amount changes nothing (added 2026-11-20) | 1 event; HP +5 exact; zero Reduction / Recovery leave HP | | |
| QA-VIT-10 | P1 | Lowering max HP below current clamps current; raising it again leaves current (added 2026-11-20) | max −25 % exact; current ≤ new max; after removal max restored, current unchanged | | |
| QA-VIT-11 | P1 | Mana at 0 does not kill the player (added 2026-11-20) | no `PlayerDeathState` in 0.5 s, HP > 0 | | |
| QA-VIT-12 | P1 | Recovery / Reduction on Coin (a vital that is never seeded) are safe (added 2026-11-20) | no exception; HP and Mana unchanged | | |
| QA-VIT-13 | P1 | Damage of current HP − 0.5 through the hurtbox leaves the player alive at 0.5 HP (added 2026-11-20) | alive, HP 0.5 (player receiver applies no mitigation) | | |
| QA-VIT-14 | P1 | A non-lethal hit enters `PlayerTakeDamageState` and returns to Idle / Move (added 2026-11-20) | state within 0.5 s; back within 3 s | | |
| QA-VIT-15 | P0 | Player (`NegativeReciver`) and enemy (`EntityNegativeReciver`) hurtboxes implement `INegativeReceiver`, the interface `MeleeWeapon`, `RangeWeapon`, `Projectile` and ability effects look up (added 2026-11-21) | both types assignable to `INegativeReceiver`; spawned player has one | | |
| QA-VIT-16 | P1 | `InvicisibleHurtbox(true)` disables the player hurtbox `BoxCollider2D`, `false` enables it again (dash invincibility, `be973605`, added 2026-11-21) | collider off, then on; state restored | | |
| QA-VIT-17 | P1 | **Planned.** Player knockback (BUG-133, `6079d468`, added 2026-12-01): non-lethal `TakeDamage` on the player hurtbox with the attack position 1 unit to the left, then right, then above; sample the player position every frame for 0.3 s | per direction: displacement > 0.05 and its dot with (player − attacker) > 0 (pushed away). Notes: measured displacement and direction per hit; hurt facing `hitDirection` toward / away from the attacker as OBSERVED (design open, 02 §4 Q2). Predicted FAIL (displacement 0: no `IMovement<TCore>` implementer) — reported FAIL, not KNOWN. Interim: MAN-CMB-10 | | |
| QA-VIT-18 | P1 | **Planned.** Lethal hit and input after a hit (added 2026-12-01): (a) damage ≥ current HP through the hurtbox; (b) a non-lethal hit, wait for Idle / Move, hold D 0.3 s | (a) no `PlayerTakeDamageState`, no displacement, `PlayerDeathState` within 0.5 s, `ON_PLAYER_DEATH` once; (b) player moves right ≥ 0.2, no exception. Interim: QA-VIT-07, QA-VIT-14, charter BC-20261201-01 | | |
| QA-VIT-19 | P2 | **Planned.** Two hits in one frame (added 2026-12-01): two `TakeDamage` calls on the player hurtbox and two on one enemy hurtbox in the same frame, from opposite sides | no exception (`OnDamaged` NRE watch); HP lowered by both hits (enemy: both mitigated); one take-damage entry. Interim: charter BC-20261201-03 | | |
| QA-VIT-20.<Class> | P0 | **Planned.** Player death per class (added 2026-12-03; BUG-086, BUG-122, BUG-065; `071a405f`): Paladin, Archer, Mage; lethal damage through the hurtbox (a) standing, (b) while holding a move direction, (c) mid-dash | `PlayerDeathState` entered exactly once (count enters); `ON_PLAYER_DEATH` exactly once; Game Over panel opens once; velocity ≈ 0 within 0.1 s of entering the state and position change after death < 0.05 u (BUG-065 no slide); mid-dash death within R1 (≤ 0.4 s). Harness work needed (vitals suite is wired to Paladin; a per-class loop like `QAPlayerFlowSuite`). Interim: QA-VIT-07 / -08 (Paladin), QA-PLY-09, charter BC-20261203-09 | | |
| QA-ENT-01 | P0 | Pool spawns the enemy prefab with core components and full HP | active, Entity + vital + stat + hurtbox, HP = max | | |
| QA-ENT-02 | P0 | Spawned enemy has its default weapon (spawn applies `EntityData` like `EnemySpawner.ApplyData()` since 2026-11-05) | `EntityWeaponHolder.Weapon != null` within 1 s | BUG-106 | |
| QA-ENT-03 | P0 | Damage lowers HP by amount × 100 / (100 + Defense); a 1-damage hit still lands (percent mitigation since `b33d1870`, 2026-11-08; was amount − Defense) | exact | | |
| QA-ENT-04 | P0 | Lethal damage emits `ON_ENEMY_DEATH` once, payload = enemy; the suite releases the enemy on that emit like `EnemySpawner.ReleaseEnemy()` (spawn-system contract, owner decision 2026-11-05) | once within 5 s; enemy inactive after the emit; still once 1 s later | | |
| QA-ENT-05 | P1 | Released then re-spawned enemy: same instance, full HP | reused, HP = max | | |
| QA-ENT-06 | P2 | Enemy stat asset unchanged after spawn / damage / respawn | equal | | |
| QA-ENT-07 | P1 | Spawned enemy reads move speed and attack range from its stats (added 2026-11-05, `6094aa10`) | `MoveSpeed` = stat > 0; `MaxRange` = `MaxRangeAttack` > 0; `MinRange` < `MaxRange`; detection range ≥ `MaxRange` | | |
| QA-ENT-08.<Role> | P0 | Enemy attacks the player in range (added 2026-11-05; was only MAN-ENT-02). One run per `EntityData` in `Assets/SO/Enemy/Role`: enemy pinned, player held mid attack range for 8 s (2026-11-17: until the enemy locks, the player is held in front of where it looks — it spawns wandering since `3b02df7d`) | enters `EntityAttackState`; player HP drops; two attack entries ≥ min `attackRate` apart. Notes on failure: target lock / distance / `CallAttack`, attack clip events, mask vs player hurtbox layer. 2026-12-02: all 10 roles FAIL in `20261202-0855` and `-1104` — player hurtbox moved to layer Enemy (6) in `9f90b230` (NOTE-20261202-5); not a test defect. **Hand-off 2026-12-02: BUG-137 fix verification (P0)** — `f03a5d09` restores `Takedamage` to layer Player (7); expect all 10 roles PASS; also note the player displacement after each enemy hit (BUG-133 player side, expect ≈ 0.1 u away from the enemy) | | |
| QA-ENT-09 | P0 | Idle (added 2026-11-12; 2026-11-17: an enemy spawns into `EntityMoveState` since `3b02df7d`, so the case waits for the wander to time out into Idle and records the spawn state as a note): free enemy, player parked out of sight | reaches `EntityIdleState` within max(`MoveDurationTime`, 10 s) + 1.5 s (the no-target wander timeout is a hard-coded 10 s, `EntityMoveState.cs:27`), animator `Idle` true, no target, does not move; leaves for `EntityMoveState` after `IdleDurationTime` | | |
| QA-ENT-10 | P0 | Move, wander (added 2026-11-12): no target, open floor grid (`QAFloorPathGrid`) | enters `EntityMoveState`, animator `Move` true, moves ≥ 0.5; average speed ≤ `MoveSpeed`; never locks the parked player | | |
| QA-ENT-11 | P0 | TakeDamage (added 2026-11-12; **2026-12-02: BUG-133 re-run at `f03a5d09`** — knockback now wired (`MovementBase` implements `IMovement`, enemy override calls `base.OnDamaged`); expect the drift check to FAIL as KNOWN BUG-133 with ≈ 0.1 u; S3c reports the drift value and whether it is away from the attacker (+x side attacker → negative x drift); a boss role hit is recorded separately as an observation; 2026-12-01: the drift line is the enemy knockback measurement for BUG-133 — attacker 1 unit to the right; S3c reads the drift value into the fix-verification row; once a push exists the drift check FAILs as KNOWN BUG-133 and must be relaxed to "only away from the attacker", see QA-ENT-18): one hit of 10 % HP | enters `EntityTakeDamageState` within 0.25 s, animator `TakeDamage` true, HP −10 %, alive, does not move; leaves within 3 s (clip `AnimationFinishTrigger`) into the hit reaction (2026-11-19): `EntityMoveState` if it sees and locks the attacker, `EntityIdleState` if the view is blocked or no straight walkable point exists, else `EntityInvestigateState` | | |
| QA-ENT-12 | P0 | Death state (added 2026-11-12; 2026-11-17: drift is measured from the frame the death state is entered, the enemy may be walking when hit): lethal hit from the spawn state, then lethal hit during the take-damage state | enters `EntityDeathState` within 0.25 s both times, HP 0, animator `Death` true, a hit on a dead enemy is ignored, does not move, `ON_ENEMY_DEATH` follows | | |
| QA-ENT-13 | P1 | Effect receiver, max stats (added 2026-11-12). SKIP when the prefab has no `EntityEffectReceiver` | `AdjustMaxStats` Defense +5 flat applies; removing the source (read back from the stamped modifier: the receiver owns its pooled `SourceEffect` source since `25d869fb`) restores; `AdjustMaxForDuration` 0.5 s applies then expires | | |
| QA-ENT-14 | P1 | Effect receiver, current stats (added 2026-11-12). SKIP when the prefab has no `EntityEffectReceiver` | `AdjustCurrentStats`: a +20 % HP vital modifier heals exactly, a −20 % one damages exactly (BUG-117 fixed in code `f528c087`, PASS 2026-11-17) | | |
| QA-ENT-16 | P1 | Effect receiver, independent sources (added 2026-11-17, `25d869fb`, `cfb6a230`). SKIP when the prefab has no `EntityEffectReceiver` | two `AdjustMaxStats` Defense +5 stack to +10; a 0.5 s `AdjustMaxForDuration` +5 applies on top and expires leaving +10; a second timed buff on a reused pooled source also leaves +10 | | |
| QA-ENT-17 | P1 | DamageEffect on the enemy hurtbox (added 2026-11-27, `b001d78e`, `85899a52`): an Instantiate copy of `Paladin Blessed Slash Damage Effect.asset`, `ctx.Target` = hurtbox collider, no caster | HP drops by `baseDamage x 100 / (100 + Defense)`; Recipient = Target; with `ctx.Target` null nothing changes and nothing throws | | |
| QA-ENT-15 | P0 | Move, chase (added 2026-11-12): player held in the view cone, then moved out of attack range | locks the player within 3 s; enters `EntityMoveState`; closes to `MaxRangeAttack`; keeps the lock; enters `EntityAttackState` within 4 s | | |
| QA-ENT-18 | P1 | **Planned.** Enemy knockback direction (BUG-133, added 2026-12-01): pinned-free enemy, non-lethal `TakeDamage` with the attack position 1 unit left, right, above; sample position every frame 0.3 s; also a real Paladin basic attack from the left | per hit: displacement > 0.05, pushed away from the attacker (dot > 0); enemy still turns toward the attacker afterwards (`SetPositionToCheck`). Predicted FAIL (`EntityNegativeReciver.OnDamaged` skips the base) — reported FAIL, not KNOWN. Interim: QA-ENT-11 drift note, MAN-CMB-10 | | |
| QA-ENT-19 | P2 | **Planned.** Pooled re-spawn after a hit (added 2026-12-01): hit an enemy from the left, kill it, release, re-spawn | re-spawned enemy: full HP, `EntityIdleState` / `EntityMoveState`, `CanMove` true, no leftover look-at target from the old hit, no residual velocity. Interim: QA-ENT-05, charter BC-20261201-04 | | |
| QA-EVT-01 | P0 | Emit delivers the payload to a registered listener | 1 call, same payload | | `EventManagerTests.Emit_DeliversPayloadOnceToRegisteredListener` |
| QA-EVT-02 | P0 | `UnResgister` stops delivery | 0 calls | | `EventManagerTests.UnResgister_StopsDelivery` |
| QA-EVT-03 | P1 | Two listeners both receive; Emit with no listener is safe | 1 + 1, no throw | | `EventManagerTests.Emit_CallsEveryListenerOfTheEventOnce`<br>`EventManagerTests.Emit_AfterEveryListenerRemoved_DoesNotThrow` |
| QA-EVT-04 | P1 | A listener that unregisters itself during Emit (added 2026-11-20) | the others still receive that Emit; it gets no later Emit | | |
| QA-EVT-05 | P2 | A listener that throws (added 2026-11-20) | OBSERVED — design open: listeners after the throwing one are skipped today | | |
| QA-STAT-01 | P0 | Flat modifier adds its value | `(base + level + flat) + equipmentByPrimary` | | `StatSheetTests.FlatModifier_AddsItsValueToFinalValue` |
| QA-STAT-02 | P1 | PercentAdd modifiers sum before multiplying | ×(1 + Σ) once | | `StatSheetTests.PercentAddModifiers_SumBeforeMultiplyingOnce` |
| QA-STAT-03 | P1 | PercentMult multiplies | ×(1 + v) after flat | | `StatSheetTests.PercentMultModifier_MultipliesAfterFlat` |
| QA-STAT-04 | P0 | `RemoveModifiersFromSource` restores the value | back to before, 0 modifiers | | `StatSheetTests.RemoveModifiersFromSource_RestoresValueAndLeavesNoModifier` |
| QA-STAT-05 | P1 | Removing one source keeps another source's modifier | other source kept (BUG-100 pattern) | | `StatSheetTests.RemoveModifiersFromSource_OnProfileSheet_KeepsOtherSourceModifier` |
| QA-STAT-06 | P0 | Working on an Instantiate copy leaves the stat asset unchanged | asset values equal | | `StatSheetTests.CommittedStatAssets_AreUnchangedAfterASheetIsBuffed` |
| QA-STAT-07 | P1 | `StatSheet` reads each `PrimaryStatEntry` as the primary `BaseValue`; two sheets from one profile stay independent (added 2026-11-14, stat split `a0e250fb`) | every primary BaseValue = authored entry; a primary point on sheet A leaves sheet B unchanged | | |
| QA-POOL-01 | P0 | Spawn returns an active instance at the position | active, at position, not the template | | `ObjectPoolManagerTests.Spawn_ReturnsActiveInstanceAtRequestedPosition` |
| QA-POOL-02 | P0 | Release deactivates; next Spawn reuses the same instance | reused | | `ObjectPoolManagerTests.Release_DeactivatesAndNextSpawnReusesTheSameInstance` |
| QA-POOL-03 | P1 | Two spawns without release are distinct | distinct | | `ObjectPoolManagerTests.Spawn_TwiceWithoutRelease_GivesTwoDistinctInstances` |
| QA-MAP-01 | P0 | Room clear: `ON_OPEN_DOOR` once, at the last death | 0 after 2/3 deaths, 1 after 3/3 | | |
| QA-MAP-02 | P1 | Room clear counts an extra spawned enemy | door shut until the extra one dies | | |
| QA-MAP-03 | P1 | `MapModel.GetRandomRoom` deals every room once per cycle | N draws = N distinct rooms | | `MapModelTests.CommittedMapModel_DealsEveryRoomOncePerCycle`<br>`MapModelTests.GetRandomRoom_DealsEveryRoomOncePerCycle` |
| QA-MAP-04 | P1 | `RoomModel.GetSpawnSet` within weight budget + overflow (20 seeds × room) | never empty, total weight ≤ budget × (1 + overflow) (ADR-0003) | | `RoomModelTests.CommittedRooms_SpawnSetStaysWithinBudgetPlusOverflow` |
| QA-MAP-05 | P1 | Every room JSON parses with matching tiles / poses / layers counts | equal and > 0 | | `RoomJsonTests.EveryRoomJson_ParsesWithMatchingTilesPosesAndLayers` |
| QA-MAP-06 | P2 | Combat and boss rooms carry a spawn marker | ≥ 1 `Tile_Spawn_Enemy`; others reported (BUG-096 context) | BUG-096 (Boss room) | |
| QA-MAP-07 | P1 | Room library (`Assets/SO/Dungeon/Maze_Storage.asset`) feeds `BuildMazeRooms` (added 2026-11-19, `e2b7efee`) | ≥ 1 `StartRoom`, ≥ 1 `BossRoom`, ≥ 1 `ShopRoom`, ≥ 1 of Treasure / Rest / Puzzle / Secret; every `filePath` exists | | |
| QA-MAP-08 | P1 | Room clear emits `ON_ROOM_CLEARED` once, before `ON_OPEN_DOOR` (added 2026-11-20) | order `ON_ROOM_CLEARED`, `ON_OPEN_DOOR`; nothing at 1 of 2 deaths | | |
| QA-MAP-09 | P1 | A death after the room is cleared emits nothing more; a new wave in the cell still clears (added 2026-11-20) | `ON_OPEN_DOOR` once for 1 spawn + 3 deaths; a second wave of 1 opens again | | |
| QA-MAP-10 | P2 (P1 for BUG-096 verification 2026-12-03) | A room that spawned 0 enemies (added 2026-11-20) | ~~OBSERVED — design open~~ **Expected changed 2026-12-03 (DEC-009 B1, `3cbb1ebb`):** a 0-enemy combat room keeps its doors shut (no `ON_OPEN_DOOR`) and `EnemySpawner` logs a `LogError` ("… doors stay shut"). The error line is **by design**: `known-issues.json` maps only the `[EnemySpawner]` / `[EnemyManager]` "doors stay shut" lines (accepted DEC-009 B1), on this case and on `QA-LOG.*`; it must never count as an exception FAIL. The suite still reports the shut door as OBSERVED (today's code); S3c reads that OBSERVED as the PASS for BUG-096's 0-enemy half. The case calls `RoomCell.OnDoneSpawnEnemy(0)` directly, so no spawner error is expected in it | DEC-009 B1 (spawner error lines only) | |
| QA-PATH-01 | P0 | A* finds a path to the farthest reachable tile | success, waypoints walkable and adjacent, ends at target | | `AStarTests.CommittedRoom_PathToFarthestReachableTile_IsWalkableAdjacentAndEndsAtTarget` |
| QA-PATH-02 | P1 | A* to a wall tile fails cleanly | `Success == false`, no exception | | `AStarTests.CommittedRoom_PathToAWallTile_FailsCleanly`<br>`AStarTests.FindPath_ToAWallTile_FailsCleanly` |
| QA-PATH-03 | P1 | Same query twice gives the same path | identical waypoints | | `AStarTests.CommittedRoom_SameQueryTwice_GivesTheSamePath`<br>`AStarTests.FindPath_SameQueryAfterAnotherSearch_GivesTheSamePath` |
| QA-PATH-04 | P1 | Nodes on tile centres (added 2026-11-19, `0e0dc874`, committed room) | every node's `WorldPosition` and the 4 points ±0.45 around it map back to that node (`GetNode`, floor mapping) | | `AStarTests` (point-to-tile mapping, synthetic grid) |
| QA-PATH-05 | P1 | No corner cutting (added 2026-11-19, `0e0dc874`, committed room) | every diagonal neighbour link has both side cells walkable; the A* path to the farthest tile keeps the rule | | `AStarTests` (corner rule, synthetic grid) |
| QA-PATH-06 | P2 | `PathfindingGrid.IsLineWalkable` (added 2026-11-19, `0e0dc874`, committed room) | true between two adjacent floor tiles; false into the nearest wall tile; false off the grid | | `AStarTests` (`IsLineWalkable`, synthetic grid) |
| QA-ITEM-01 | P1 | DepotItem rolls only table items; same seed same item | 0 foreign items; deterministic | | `DepotItemTests.CommittedDepot_RollsOnlyItemsOfItsTableAndIsDeterministicPerSeed` |
| QA-ITEM-02 | P0 | Enemy death drops an item (added 2026-11-12, ENEMY scene, the game's `ItemSpawner` + `Depot Item 1`, roll fixed by seed) | exactly one item, at the death position, with the rolled item's name and sprite, on a layer inside the player's pickup mask; a no-drop roll drops nothing (only when the table can miss) | | |
| QA-ITEM-03 | P0 | Player picks up the dropped item with Q (added 2026-11-12) | enters `PlayerResourceReceiverState`; `ON_COLLECT_ITEM` once, payload = the item; item released to the pool; player back to Idle / Move. What the item gave is recorded as a note here; QA-ITEM-05 judges it (BUG-120 fixed in code `25d869fb`, PASS 2026-11-17) | | |
| QA-ITEM-04 | P1 | Q with no item in reach (added 2026-11-12) | no pickup state, no `ON_COLLECT_ITEM` | | |
| QA-ITEM-05 | P0 | Every item in the drop table gives exactly its authored effects (added 2026-11-20, collected through `ItemController.Interact(ResourceReceiver)`) | per item: collected, `ON_COLLECT_ITEM` once, released; each flat max-stat modifier raises its stat by exactly its value; one new modifier source per item; HP / Mana / coin effects exact; percent modifiers OBSERVED. **2026-12-02 (S3c): the "one new modifier source per item" line is stale** — since `00cc9e56` (owner Q5, 2026-11-28, `EffectReceiverBase.cs:72-75`) every permanent modifier (items included) uses the receiver as its source, so a pickup adds 0 new sources and an item is not removable on its own. FAIL on that line only in runs `20261202-0855` / `-1104`. **2026-12-02 (N2, DEC-006): confirmed** — items share the receiver as modifier source until demo end. New expected for that line: the pickup's modifiers carry the receiver as source (0 new sources when the receiver already holds a permanent modifier, else 1 = the receiver); the item is not removable on its own. **2026-12-03: suite rewritten** — the item source is cleared before each item; the line now checks the only new source is the effect receiver; the KNOWN entry was removed. Re-run after the serialized rename (`24702638`, `8ee8ebb6`): every item value must equal the 2026-12-01 run | — | |
| QA-ITEM-06 | P1 | A coin item adds exactly its `coinAmount` on every pickup and nothing else (added 2026-11-20, synthetic item) | +7, then +14 total; stats, HP and Mana unchanged | | |
| QA-ITEM-07 | P1 | An HP / Mana recovery item heals exactly its value, never above max (added 2026-11-20, synthetic items) | HP +10 % and Mana +10 % of max exact below max; at full HP stays at max | | |
| QA-ITEM-07.RealPotion | P1 | **Planned / MANUAL now.** D1 real potion (added 2026-12-02, `8ee8ebb6`): apply `Assets/SO/Item/Effect/New Recovery Effect Definition.asset` (rows: Mana Flat Recovery `Value: 0`, HP Flat Recovery `Value: 24.1`) through an Instantiate'd item and `ItemController.Interact`, player at max HP − 50, then at max HP − 10 | HP +24.1 exact (± 0.05), then capped at max HP; Mana unchanged; `ON_COLLECT_ITEM` once. Note: at `baa9c960` **no item asset references this effect** (guid `7b391542…` has no user), so the potion cannot drop in a run — report as an observation for GD/PM. Harness work needed (load the committed effect into a synthetic ItemSO). Interim: MAN-ITEM-06 | | |
| QA-ITEM-08 | P1 | Two pickups of the same stat item stack under the shared item source (DEC-011 N2; rewritten 2026-12-03) | the item source (the player's `PlayerEffectReceiver`) is cleared first; Defense +8 for two +4 pickups; the only new source is the effect receiver; removing it restores the stat. Per-pickup removal is out of scope until the demo ends | | `ItemEffectDataTests.AddModifiersFromSource_SameItemListFromTwoPickups_StacksAndRemovesIndependently` |
| QA-ITEM-09 | P1 | Player: a permanent item buff survives the expiry of a timed buff on the same stat (added 2026-11-20; QA-ENT-16 is the enemy twin) | STR item +5; timed +5 applies on top; after 0.5 s + 0.5 s STR back to item value | | |
| QA-ITEM-10 | P2 | An item with an empty effect slot, or with no effect, is still collected (added 2026-11-20) | no exception; `ON_COLLECT_ITEM` once. FAILs on the empty slot (NOTE-20261120-5, triaged into BUG-120; KNOWN since 2026-11-27). 2026-12-01: `ItemController.Interact` skips a null effect with a warning → expected PASS on `c6a8addc` (the warning is expected, not a QA-LOG error); a PASS goes into the fix-verification row for BUG-120's null-effect part | BUG-120 | |
| QA-ITEM-11 | P1 | A reused pooled drop shows and gives only the new item (added 2026-11-20) | new name; first item's buff not re-applied; second item's coins given | | |
| QA-ITEM-12 | P1 | Two items in reach: each Q collects one new item, never the released one again (added 2026-11-20, real Q input) | 2 presses → 2 different items, +11 coins, both released (inbox NOTE-20261120-6) | | |
| QA-ITEM-13 | P1 | **Planned.** Drop sampling on `Depot Item 1` (BUG-132, added 2026-12-01): 40 `ON_ENEMY_DEATH` emits through the game's `ItemSpawner` (seeds 1…40), release each drop | every drop has a non-empty name and a sprite; no exception; OBSERVED: drop ratio (expected ≈ 50 % while the tier-50 row points at the deleted `Test.asset`). Interim (runs today): QA-STATIC-02 (missing guid `17e6d265…` in `Depot Item 1.asset`), QA-STATIC-10 (dead tier), QA-ITEM-02, QA-UNIT `ItemEffectDataTests.CommittedDropTables_*`; manual MAN-ITEM-05 | | |
| QA-ITEM-14 | P1 | BUG-100 (fix verification, owner request, hand-off 2026-12-03): two overlapping timed buffs + an item buff on the same stat (added 2026-12-03, A20261202-5 / -21) | STR: item +5, timed +3 for 0.5 s and +2 for 1.5 s through `PlayerEffectReceiver.AdjustMaxForDuration`; all three stack; after the short buff expires item + long remain (+7); after the long one only the item remains (+5); stat restored after cleanup. A FAIL here re-opens BUG-100 | | |
| QA-ITEM-15 | P2 | **Planned.** Pickup in the spawn frame (added 2026-12-01 as a second "QA-ITEM-14"; renumbered 2026-12-03 because the suite owns QA-ITEM-14 for BUG-100 and this row has no code; NOTE-20261202-2 second half): spawn the dropped-item prefab from the pool and call `Interact` before `SetDataItem()` | **2026-12-03 (DEC-011 E-5):** an exception on a hand-placed / un-set item is a setup error, not a bug — record OBSERVED, no inbox note. A **drop from `ItemSpawner`** (data set by the spawner) collected in its spawn frame must not throw. Interim: charter BC-20261201-06 | | |
| QA-ITEM-16 | P2 | **Planned / OBSERVED.** Drop tween (added 2026-12-03, D6 `3cbb1ebb`): enemy death drop | scale grows 0 → 5 and stops; pickup unchanged (QA-ITEM-03). OBSERVED only: does the item end up visibly oversized? Interim: QA-ITEM-02 / -03 notes (record the final `localScale`) | | |
| QA-ENT-20 | P1 | **Planned.** DoT kill (added 2026-12-03, `071a405f` enemy death without `StopMove`): Burn or Bleed tick deals the lethal damage | one `ON_ENEMY_DEATH`, released to the pool, room counter correct (`ON_OPEN_DOOR` once at the last death), status list cleared on re-spawn, no slide after death, item drop unchanged. Interim: QA-ENT-04 / -12, charter BC-20261203-05 | | |
| QA-UI-02 | P1 | **Planned.** BUG-113 (owner request, added 2026-12-03): equip gear with +HP; small hit; heal | HUD max HP / Mana include the gear; heal clamps at the gear-inclusive max; enemy HP bar never above 100 %. Interim: charter BC-20261203-10 | | |
| QA-UI-03 | P1 | **Planned.** Pause input lock (added 2026-12-03, `UIEvents.GamePausedChanged` / `IsGamePaused`): open each pausing panel (incl. during a dash and a cast), press move / attack / ability / Space; close it | no move / attack / ability / dash while open; full input again after close; `IsGamePaused` false at play start. Interim: charter BC-20261203-07 | | |
| QA-UI-04 | P2 | **Planned.** Demo UI cuts (added 2026-12-03, C9 / C10): open Settings and every tab; press K | Settings lists UI keys only; no Skill tab; K does nothing; no EXP bar / line; no NRE on HUD or tab open. Interim: charter BC-20261203-11 | | |
| QA-STATIC-01 | P0 | No asset / prefab / scene references a missing script | every `m_Script` guid resolves | BUG-073 (ShootSpirit) | |
| QA-STATIC-02 | P1 | No SO under `Assets/SO` references a deleted asset | every guid resolves | BUG-090 (ShootSpirit pair) | |
| QA-STATIC-03 | P1 | No serialized key left by a field rename (2026-12-02: `StatModifier` / `StatModifierGroup` renamed to `TargetStatType` / `Type` / `ImpactType` / `Value` / `GetStatsModifiers` with no `[FormerlySerializedAs]`; 24 assets migrated in `8ee8ebb6`) | every YAML key is a serialized property of the type; 0 old keys (`targetStatType`, `type`, `value`, `impactType`, `statsModifiers`) — only the leftovers in NOTE-20261203-5 (`vitalModifiers: []`, stray `impactType: 0`) are known | BUG-105, BUG-108, BUG-121; NOTE-20261203-5 (leftovers only) | |
| QA-STATIC-04 | P0 | No runtime stat modifier saved into a stat asset | no non-empty `modifiers:` list | BUG-115 (BUG-063 deferred) | |
| QA-STATIC-05 | P0 | Runtime scripts use `UnityEditor` only inside `#if UNITY_EDITOR` | none | BUG-116 | |
| QA-STATIC-06 | P0 | Every enabled build scene exists | all files present | | |
| QA-STATIC-07 | P1 | Every enemy role `EntityData` (`Assets/SO/Enemy/Role`) has a weapon, a move speed and a consistent attack range (added 2026-11-05, `6094aa10`) | `Weapon` set; `MoveSpeed` > 0; 0 ≤ `MinRangeAttack` < `MaxRangeAttack` ≤ `rangeCheckFieldOfView` | | |
| QA-STATIC-08 | P1 | Every enemy role weapon can hit the player (added 2026-11-05, static half of QA-ENT-08) | melee `LayerMask` / projectile `targetMask` include the `PlayerTest.prefab` hurtbox layer; projectile prefab has a `Collider2D`; every stage has `directionAttackAnimatorOV`; every `*Attack*` clip in it has `AnimationOnAction` and `AnimationFinishTrigger` or `AnimationEnd`. **2026-12-02 (BUG-137, `f03a5d09`):** player hurtbox back on layer Player (7) → expect PASS; the rule check (every hurtbox layer and every weapon / ability / trap target mask matches Player = 7, Enemy = 6) for **player** weapons, abilities and `Trap.prefab` is planned as QA-STATIC-17 | | |
| QA-STATIC-09 | P1 | Every droppable item has a name, a sprite and at least one loadable effect; every item effect changes something (added 2026-11-20) | only items in a `DepotItem` judged; max-stat effects carry stat modifiers, current-stat effects vital modifiers, no Coin vital modifier, no value 0; coin effects `coinAmount` > 0. **2026-12-02:** property paths renamed in `QAStaticChecks.cs` (`statModifierGroup.GetStatsModifiers`, `Value`, `TargetStatType`); before that the check read nothing and reported "not found (field renamed?)". Expected new finding: `New Recovery Effect Definition.asset` modifier 0 (Mana) has value 0 — the hand-off calls it a no-op row; report it, S3c routes it as an inbox note (data hygiene), not KNOWN | | `ItemEffectDataTests.CommittedDropTables_EveryItemHasANameASpriteAndLoadableEffects` |
| QA-STATIC-10 | P1 | Every drop table is consistent (added 2026-11-20) | no empty slot; no tier rate < 0; declared rates ≤ 100; every listed item's tier has a rate > 0; no rate on a tier with no item | | |
| QA-STATIC-11 | P1 | Every playable class (`Assets/SO/Player/<Class>/`) is complete (added 2026-11-20) | stats (HP > 0, MoveSpeed > 0), animator, weapon with ≥ 1 stage, exactly one ability per slot | | |
| QA-STATIC-12 | P1 | Every ability bound to a class is complete (added 2026-11-20) | Id set and unique, DisplayName, Cooldown > 0, ≥ 1 effect, no empty slot, costs ≥ 0, no Coin cost, one cost per stat; missing Icon is info | | `AbilityDefinitionTests.*` (gate logic) |
| QA-STATIC-13 | P1 | Every class death clip sends `AnimationOnAction` (added 2026-11-20, static half of QA-VIT-07; `PlayerDeathState` emits `ON_PLAYER_DEATH` from `AnimationOnAction()` since `49c58e35`) | every `*Die*` / `*Death*` clip of each class controller has the event. **2026-12-02 (C1, owner ask):** S3c reports per class (Archer, Mage explicitly) how many death clips carry `AnimationOnAction` — `PlayerDeathState.AnimationOnAction()` is the only `ON_PLAYER_DEATH` emitter at `baa9c960`. The Archer / Mage finding stays KNOWN BUG-122 but its count goes into the 04 report | BUG-122 (Archer / Mage) | |
| QA-STATIC-14 | P1 | **Planned.** `StatusType` config (AB-E13, added 2026-12-01: values 21-26 Bleed, HuntersMark, Blind, RapidFire, Longshot, Deadeye) | every enum value unique; even = buff, odd = debuff (per the comment group in `StatusStatsEffect.cs`); exactly one `Status Status Config.asset` row per value; values present on 2026-12-01 never renumbered. Good EditMode unit test candidate | | |
| QA-STATIC-15 | P1 | **Planned.** No gameplay scene / prefab references a moved or deleted guid (added 2026-12-01, art move `7b4fdd9f`, `b2ab1dc9`; `Trap` removed from `MainGamePlay.unity`) | build scenes and `Assets/Prefab/**`: every external guid resolves; `*_capture.unity` findings listed as info (BUG-128 context, NOTE-20261202-4). Interim: QA-STATIC-01 / -02 / -06, MAN-MAP-09 | | |
| QA-STATIC-16 | P2 | **Planned.** E-4 recovery rows (added 2026-12-02, `24702638`): every `RecoveryReductionStatsEffect` and `ModifierCurrentStatsEffect` asset under `Assets/SO` | every row targets HP, Mana or Coin; `RecoveryReductionStatsEffect` has `statusType` None and no status config; list any other stat as a finding. Interim: QA-STATIC-09 (item `ModifierCurrentStatsEffect` rows only, "not a VitalStatType" finding) | | |
| QA-STATIC-17 | P1 | **Planned.** Layer rule (added 2026-12-02, BUG-137 origin; `CLAUDE.md` layer-mask rule): every player and enemy hurtbox layer, every player weapon / ability / `Trap.prefab` target mask | hurtbox: Player = 7, Enemy = 6; player weapons and abilities target 6 and not 7; enemy weapons and traps include 7. Interim: QA-STATIC-08 (enemy side), QA-ENT-08, charter BC-20261201-05 | | |
| QA-MAP-11.<RoomType> | P2 | **Planned / MANUAL now.** B4 non-combat room doors (owner ask, added 2026-12-02): Start, Shop, Rest, Treasure and a "Buff" room in `LoadRandomMap.unity` | Shop / Rest / Treasure doors open on entry (auto-open by type, `RoomGeneraterController.cs:302-304`); Start opens after the Champion pedestal pick (`ON_OPEN_DOOR`); Buff: **no `RoomType` is called Buff** in code at `baa9c960` — report what the room in question is and what happens (OBSERVED, not PASS / FAIL). Interim: MAN-MAP-10. **2026-12-03 (BUG-096 fix verification, owner manual door walk):** Start / Shop / Rest / Treasure **including `BuffRoom_PowerShrine`** open on entry → PASS / FAIL per room type now (no longer OBSERVED); a 0-enemy combat room stays shut (QA-MAP-10) | | |
| QA-LOG.<group> | P0 | Errors logged outside a case | none (created only when it happens) | | |
| QA-RUNNER.<group> | P0 | Group finished Play Mode and wrote its results | created only when a group crashed | | |

The **Unit mirror** column (added 2026-11-12) names the EditMode NUnit test or tests in `Assets/Tests/EditMode/`
that check the same behaviour without a scene. In the weekly run each one is reported as `QA-UNIT.<name>`. A
mirror does not retire the Play Mode case: both run until the owner confirms the EditMode run is green on a
machine with Unity (checklist: `qa-automation/manual/editmode-local-verification.md`). The mirrors of
QA-EVT, QA-STAT-01…05 and QA-POOL use synthetic data; a test named `Committed…` reads the committed assets. Not
mirrored: QA-VIT-01…05 (`VitalStatsBase` needs the character Core hub, and `Awake()` does not run in Edit Mode).
The test files hold more tests than the mirrors listed here.

The **Known bug** column mirrors `qa-automation/config/known-issues.json`, which is what the report uses.

## MANUAL cases

Listed with steps in `qa-automation/manual/manual-weekly-checklist.md`: MAN-PLY-01…05, MAN-CMB-01…04,
MAN-ABL-01…04, MAN-ENT-01…03, MAN-UI-01…04, MAN-MAP-01…03, MAN-AUD-01. Added 2026-12-01 (Part 2):
MAN-CMB-11 (BUG-133 knockback measured, player and enemy), MAN-VIT-02 (hurt facing, OBSERVED), MAN-ITEM-05
(BUG-132 20-kill drop count), MAN-MAP-09 (main scene loads with no trap / missing reference), MAN-ABL-12
(Paladin abilities unaffected by the Archer / Mage asset rebuild). Changed: MAN-CMB-10 (direction now
"away"), scene path of CombatTest.

Added 2026-12-02 (hand-off 2026-12-02; Part 2 of the checklist, with MAN-PLY-08 / MAN-PLY-10 expected updated):
**MAN-PLY-11** dash spam per class (QA-PLY-07 steps, stopwatch + Inspector on
the hurtbox `BoxCollider2D`), **MAN-ITEM-06** real potion (drag the effect into a test item in CombatTest, HP
−50 then pick up: HP +24.1, Mana unchanged), **MAN-MAP-10** Start / Shop / Rest / Treasure / Buff room doors in
`LoadRandomMap.unity` (QA-MAP-11).

## Daily hand-off 2026-12-03 — coverage map (`sprint-25` @ `7d936f26`, run 2026-12-04)

Suggested run: P0 + P1 plus `-Deep PLY,ABL,VIT,ENT,MAP,ITEM,STATIC`. Unity window visible (default). Mage / Archer
WIP hold ended: every class is judged; nothing is KNOWN through A20261201-7 any more.

| Hand-off item | AUTO today (runs in S3b) | Planned AUTO (harness work) | MANUAL / charter |
|---|---|---|---|
| DEC-013 dash rules / NOTE-20261204-1 (P0) | QA-PLY-07 × 3, QA-PLY-10 × 3 — **expected FAIL (real, unmapped)**; report enters per spam window, while locked, while rooted | — | MAN-PLY-11, BC-20261203-01 |
| BUG-130 regression (P0) | QA-PLY-06 × 3 | QA-PLY-08 | — |
| BUG-086 (P0) | QA-VIT-08 (Paladin), mapping removed | QA-VIT-20.<Class> | BC-20261203-09 |
| BUG-122 (P0) | QA-VIT-07 (Paladin), QA-STATIC-13 (all classes), mapping removed | QA-VIT-20.<Class> | BC-20261203-09 (Archer, Mage) |
| BUG-065 no slide (P1) | QA-PLY-09 (death mid-dash, note the drift) | QA-VIT-20.<Class> | BC-20261203-09 |
| BUG-096 (P1) | QA-MAP-10 (shut door; spawner `LogError` accepted DEC-009 B1), QA-MAP-06 | — | QA-MAP-11 (owner door walk incl. `BuffRoom_PowerShrine`) |
| BUG-100 (P1) | QA-ITEM-14, QA-ITEM-09, QA-STAT-05 | — | — |
| BUG-113 (P1) | — | QA-UI-02 | BC-20261203-10 |
| Kits, 12 abilities (P1) | QA-ABL-01 / -02 / -03.<Class>.<Slot> × 3 classes, QA-UI-01 × 3, QA-STATIC-12 | QA-ABL-05 | BC-20261203-02, -03, -06 |
| Per-time ticks (BUG-092 / -118 context) | — (probe ignores status effects) | QA-ABL-04.<Effect> | BC-20261203-03, -04, -05 |
| Death states, enemy (`071a405f`) | QA-ENT-04, QA-ENT-12, QA-MAP-01 / -08 | QA-ENT-20 | BC-20261203-05 |
| Pause input / demo UI cuts | — | QA-UI-03, QA-UI-04 | BC-20261203-07, -11 |
| Items: drop tween, `ResourceType`, PlatiumOre | QA-ITEM-02 / -03, QA-STATIC-02 / -03 | QA-ITEM-16 | — |
| Static `.asset` scope (P2) | QA-STATIC-01 / -02 / -03 / -09 / -12 (Archer / Mage no longer KNOWN) | — | — |
| QA harness (`46c8fcfe`) | compile + every group; `QAProbeTarget` matches `IEffectReceiver` at HEAD | — | — |
| NOTE-20261203-6 stall | run with the window visible; all groups finish → PASS | — | — |
| Art (Hawk Eye dir6, Volley timing, pivots) | — | — | owner manual (not reported) |

## Daily hand-off 2026-12-02 — coverage map (`sprint-25` @ `baa9c960`)

Suggested run: P0 + P1 plus `-Deep PLY,VIT,STAT,ABL,ITEM,ENT,STATIC` (the change scan may miss the code changes).

| Hand-off item | AUTO today (runs in S3b) | Planned AUTO (harness work) | MANUAL / charter |
|---|---|---|---|
| BUG-137 hurtbox layer (P0) | QA-ENT-08 × 10 roles, QA-STATIC-08; cascade QA-CMB-02 / -03.Paladin, QA-ABL-01 / -02.Paladin.*, QA-PLY-03, QA-PLY-05.Archer / .Mage | QA-STATIC-17 | BC-20261201-05 (trap mask) |
| BUG-133 knockback (P1) | QA-ENT-11 (drift = measured push, KNOWN BUG-133), QA-ENT-08 (player side, note) | QA-ENT-18, QA-VIT-17 | MAN-CMB-11, BC-20261202-05 |
| Dash A4 / A5 / BUG-130 (P0) | QA-PLY-06.Paladin / .Archer / .Mage (state probe; distance note vs 1.33 u) | QA-PLY-08 (A9 timing), QA-PLY-09 (R1), QA-PLY-10 | BC-20261202-02…05 |
| A10 dash spam | — | QA-PLY-07 | MAN-PLY-11, BC-20261202-01 |
| E3 known-issues for QA-PLY-06 | BUG-130 mapping removed; R1 mapped on QA-PLY-09 only | — | — |
| E-4 non-vital recovery rows (P2) | QA-STATIC-09 (item rows) | QA-STATIC-16 | — |
| D1 potion HP +24.1 (P1) | QA-STATIC-09 (reads the rows after the rename) | QA-ITEM-07.RealPotion | MAN-ITEM-06 |
| Serialized rename (P1) | QA-STATIC-03, QA-STATIC-09 (paths fixed in `QAStaticChecks.cs`), QA-STAT-01…07, QA-VIT-01…05 / -09…-13, QA-ITEM-05 / -07 / -08, QA-ENT-14, QA-CMB-*, QA-ABL-01 / -02.Paladin | — | — |
| N2 shared item source | QA-ITEM-05 / -08 (rewritten 2026-12-03, KNOWN entries removed) | — | — |
| Paladin ability data | QA-ABL-01 / -02.Paladin.Utility / .Ultimate (observed numbers; Ultimate value line KNOWN NOTE-20261203-1) | — | BC-20261202-06 |
| C1 Archer / Mage death clips | QA-STATIC-13 (count per class, KNOWN BUG-122) | — | — |
| B4 room doors | QA-MAP-01, -08, -10 (logic only) | QA-MAP-11 | MAN-MAP-10 |
| Trap mask (BUG-136) | — | QA-STATIC-17 | BC-20261201-05 |
| `GameConstants.cs` impact rule | `impact-map.json` rule added (→ PLY, risks VIT / ENT / MAP) | — | — |
| Accepted / WIP (not reported) | R1 (QA-PLY-09), R3 and A7 (no case: static code points, never a FAIL), Mage / Archer WIP (A20261201-7), knockback strength / boss (BUG-133), Paladin values (NOTE-20261203-1) | — | — |

## Daily hand-off 2026-12-01 — coverage map

| Hand-off item | AUTO today (runs in S3b) | Planned AUTO | MANUAL / charter |
|---|---|---|---|
| BUG-133 knockback, enemy | QA-ENT-11 (drift note = measured displacement) | QA-ENT-18 | MAN-CMB-10, MAN-CMB-11 |
| BUG-133 knockback, player | — (no player displacement case yet) | QA-VIT-17 | MAN-CMB-11, MAN-VIT-02 (facing) |
| BUG-132 drop table | QA-STATIC-02, QA-STATIC-10, QA-STATIC-09, QA-ITEM-02, QA-UNIT ItemEffectDataTests | QA-ITEM-13 | MAN-ITEM-05 |
| Item null effect / injection | QA-ITEM-10 (expected PASS now), QA-ITEM-02…05, -11, -12 | QA-ITEM-14 | BC-20261201-06 |
| VIT / CMB / PLY / ENT / UI regression | QA-VIT-*, QA-CMB-*, QA-PLY-*, QA-ENT-*, QA-UI-01 (P0 + P1 always) | QA-VIT-18, QA-VIT-19, QA-ENT-19 | BC-20261201-01…04 |
| StatusType 21-26 | — | QA-STATIC-14 | — |
| Scene / art move | QA-STATIC-01, -02, -06 | QA-STATIC-15 | MAN-MAP-09 |
| QA tooling scene path | runner builds `QA_*` scenes, not CombatTest | — | checklist path updated |
| Archer / Mage abilities (WIP) | QA-ABL-*.Archer/Mage, QA-STATIC-12 → KNOWN `WIP A20261201-7` | — | not reported |
| Trap in CombatTest (S25-09) | — | — | BC-20261201-05 |

## ID map from the sprint-20 player-flow probe

`Assets/Script/FastTest/QAProbe/QAPlayerFlowProbe.cs` (branch `qa/player-flow-automation`; the probe was deleted on 2026-12-03, DEC-012 `46c8fcf` — the suite is the only player-flow automation) used local IDs. They map
one to one:

| Old | New | Old | New |
|---|---|---|---|
| A-01 | QA-PLY-01 | C-03 | QA-CMB-04 |
| A-02 | QA-PLY-02 | C-04 | QA-CMB-05 |
| B-01 | QA-PLY-03 | C-05 | QA-CMB-06 |
| B-03 | QA-PLY-04 | D-01 | QA-ABL-01 |
| B-02 | QA-PLY-05 (hotbar part split out as QA-UI-01) | D-02 | QA-ABL-02 |
| C-01 | QA-CMB-01 | D-03 | QA-ABL-03 |
| C-02 | QA-CMB-02 | E-01 | QA-STAT-10 |
| C-02b | QA-CMB-03 | | |

## Adding a case

1. Pick the next free number for the system in the table above and add a row (ID, priority, expected).
2. Add one `yield return Case("QA-SYS-NN", "SYS", QAPriority.Px, "title", Body());` line to the suite's `Run()`
   and write `Body()`: assert with `Check(condition, passText, failText)`; never `Debug.Log` a verdict.
3. Rules: work on `Object.Instantiate` copies of ScriptableObjects; destroy what you create (`Cleanup()`); wait
   with `Wait` / `WaitUntil` (game time is fixed at 60 fps); never compare against `Time.time` directly.
4. If the case fails because of an open bug file, add an entry to `config/known-issues.json`.
5. Run `Tools > QA > Automation > Run Everything` once in the Editor before committing.
