# QA Daily Report — 2026-12-01

From: QA · To: GD/PM · Build: sprint-25 @ `e169724c` (owner tip `9a0760c8`) · Run: `20261202-0855` (`-NoSprintMerge`) · Mode: daily + deep P2 (ABL, ENT, ITEM, MAP, PLY, STAT, STATIC, UI, VIT)
Status: PARTIAL — run analysed; QA-domain case / known-issue / system-state updates NOT done (turn limit), see §4, §5, §8.

## 1. Run summary
| PASS | FAIL | KNOWN | SKIP | OBS | New FAIL | Fixed | Flaky |
|---|---|---|---|---|---|---|---|
| 193 | 31 | 10 | 17 | 7 | 29 | 3 (QA-ENT-11, QA-STATIC-13, QA-UNIT ItemEffectDataTests drop tables) | 13 suspects (all are cases in group A below; real cause, not timing) |

EditMode: 101 cases, exit 0. Previous baseline `20261127-0228`: PASS 217 / FAIL 2 / KNOWN 13.

### New FAIL grouped by root cause (29)
| Group | Type | Count | Cases | Root cause (from run evidence) |
|---|---|---|---|---|
| A. Player hurtbox on layer `Enemy` (6) | (c) real regression, S1 | 22 | QA-ENT-08.{Assasin, Boss, Brute, Elite, FastSwarm, RangedCaster, Scatter, Sniper, Tank, TrashMelee}; QA-STATIC-08; QA-CMB-02.Paladin, QA-CMB-03.Paladin; QA-ABL-01.Paladin.{Primary, Secondary, Ultimate}; QA-ABL-03.Paladin.{Primary, Secondary, Utility, Ultimate}; QA-PLY-03.Archer, QA-PLY-05.Archer | Every enemy weapon mask is 128 (layer 7); the run reports "player hurtbox layer Enemy (6)", so no enemy melee or projectile can damage the player (projectiles reach 0.01 from the player, HP unchanged). The Paladin cases then die in QA-CMB-02 (Game Over pause, `timeScale = 0`, stuck in `PlayerDeathState`) and every following Paladin / Archer selection case carries that state over. Most likely the Paladin's own melee (enemy layers include layer 6) hits its own hurtbox — inferred, not yet confirmed. All passed in `20261127-0228`. |
| B. Item stat effect has no modifier source | (c) real regression, S2 | 2 | QA-ITEM-05, QA-ITEM-08 | Pickup raises stats (BaseOrds: HP 280→286, Defense 28.5→30; two pickups Defense 30→38) but adds 0 modifier sources, so the item cannot be removed as a unit. Same window as the `ItemController` change in `6079d468`. Related STATIC-09 new line: `New Recovery Effect Definition.asset` now reports "no modifier" (was "HP +10"). |
| C. `Depot Item 1.asset` missing reference / empty Rare slot | (c) data, already covered by NOTE-20261202-3 | 2 | QA-STATIC-02 (new guid `17e6d265…` in Depot Item 1), QA-STATIC-10 (1 empty slot; tier Rare 50% with no item, so half the rolls drop nothing) | Leftover of the BUG-132 `Test.asset` deletion. Evidence added to NOTE-20261202-3 here; no new note. |
| D. Archer kit rework (owner-accepted risk) | (a) expected | 3 | QA-ABL-01.Archer.Secondary (Kick-back Trap summon deals no damage), QA-ABL-03.Archer.Ultimate (Rain Arrows cast with Mana 14 < 15), QA-STATIC-12 (Kick-back Trap info line changed to "costs 5 HP, 1 effect(s)", not in baseline) | Hand-off §5: do not report. Test-side staleness (baseline line), not a game bug. |
| (b) Test defect / stale baseline | — | 0 new (QA-STATIC-12 in D is the only stale baseline line) | — | Flaky flags on group A are a side effect of the regression, not timing. |

Still failing, not new: QA-STATIC-03 (11 new unmapped findings — NOT ASSESSED, turn limit), QA-STATIC-09 (see group B).

## 2. Fix verification
| Bug / note | Case | Result (PASS / FAIL / NOT RUN — reason) | Evidence |
|---|---|---|---|
| BUG-133 (player pushed away from attacker) | QA-ENT-11 (no direction case) | NOT RUN — no case measures knockback displacement or direction; also blocked by group A (enemies cannot hit the player at all) | QA-ENT-11 now PASS (was KNOWN for "victim moved 0.1 during take-damage"): consistent with zero displacement as predicted by NOTE-20261202-1, but not a measurement |
| BUG-133 (enemy pushed away from Paladin) | — | NOT RUN — no case; Paladin melee cases die first (group A) | — |
| BUG-133 (side effects: TakeDamage exits, no movement lock) | QA-ENT-11 | PASS (enemy side) | Non-lethal hit enters and leaves TakeDamage; player side NOT RUN (no enemy hit lands) |
| BUG-132 (no nameless / spriteless drop) | QA-UNIT ItemEffectDataTests.CommittedDropTables_EveryItemHasANameASpriteAndLoadableEffects; QA-STATIC-09 | PASS | EditMode test PASS (was KNOWN); STATIC-09 no longer lists `Comsuable/Test.asset`. Expected missing-reference finding for `Depot Item 1.asset` present in QA-STATIC-02 / -10 (NOTE-20261202-3) |
| ItemController null-effect skip | QA-ITEM-10 | PASS | Was KNOWN (BUG-120); now PASS — no exception on an empty effect slot. Warning text not asserted |
| ItemSpawner `objectPoolService` injection | QA-ITEM-02..04 | PASS | Enemy death drops from the pool; no null `objectPoolService` exception |
| Paladin abilities unchanged | QA-CMB-02/03.Paladin, QA-ABL-01/03.Paladin.* | FAIL | Group A: player in `PlayerDeathState` after the combo; no ability reaches Do, no cost paid. Masked, not proven broken in the ability assets themselves — re-run after the layer fix |
| Trap removed from `MainGamePlay.unity` | — | NOT RUN — no case covers the main scene's trap instances (NOTE-20261202-4) | — |

## 3. New failures → inbox notes
| Note | Case | Finding | Severity guess |
|---|---|---|---|
| NOTE-20261202-5 | QA-ENT-08.* (10), QA-STATIC-08, QA-CMB-02/03.Paladin, QA-ABL-01/03.Paladin.*, QA-PLY-03/05.Archer | Player hurtbox is on layer `Enemy` (6): no enemy can damage the player; Paladin dies during its own melee combo (likely self-hit) | S1 |
| NOTE-20261202-6 | QA-ITEM-05, QA-ITEM-08 (+ QA-STATIC-09 line) | Stat item pickup changes stats but registers no modifier source; cannot be removed as a unit | S2 |
| NOTE-20261202-3 (evidence added) | QA-STATIC-02, QA-STATIC-10 | Depot Item 1 missing ref + empty Rare tier at 50% | S4 (existing) |

## 4. Cases added or changed
| Case | System | Why (hand-off item) | AUTO / MANUAL |
|---|---|---|---|
| NOT ASSESSED — turn limit | — | Not written. Needed: knockback direction/displacement case for player and enemy (BUG-133), player hurtbox layer case, MainGamePlay trap scene case, break-case charters from hand-off §4 | — |

## 5. Project knowledge updated
- `qa-automation/knowledge/system-state.md`: NOT updated — turn limit. Nothing committed to `qa/weekly-automation`.

## 6. Coverage gaps
- Knockback direction and magnitude (player and enemy) — BUG-133 cannot be verified by any case.
- Player hurtbox layer has no direct assertion; it is only seen through QA-ENT-08 / QA-STATIC-08.
- `MainGamePlay.unity` trap instances (NOTE-20261202-4).
- Item warning on a null effect entry (log text not asserted).
- QA-STATIC-03: 11 new unmapped findings not reviewed — NOT ASSESSED, turn limit.

## 7. Questions back to GD/PM
- Group A blocks almost all Paladin and player-damage coverage; recommend the layer fix before any Paladin sign-off and a re-run of PLAYER and ENEMY groups.
- Was the player hurtbox layer changed on purpose (e.g. with the knockback move in `6079d468`)? The run cannot tell which commit did it.

## 8. Known-issue changes proposed
| Case | Map to / unmap from | Reason |
|---|---|---|
| QA-ENT-11 | unmap BUG-133 | Now PASS; but keep BUG-133 open until a direction case exists |
| QA-UNIT ItemEffectDataTests.CommittedDropTables_*, QA-STATIC-09 `Test.asset` | unmap BUG-132 | Now PASS |
| QA-ITEM-10 | unmap BUG-120 | Now PASS |
| QA-STATIC-13 | unmap BUG-122 death-clip line | Now PASS |
| QA-STATIC-12 Kick-back Trap line, QA-ABL-01.Archer.Secondary, QA-ABL-03.Archer.Ultimate | add to `config/static-baseline.txt` (static line) as owner-accepted (A20261201-20); runtime Archer cases have no bug file, so `known-issues.json` cannot map them | Hand-off §5. NOT applied — turn limit |
