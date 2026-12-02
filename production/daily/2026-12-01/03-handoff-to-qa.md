# Hand-off GD/PM → QA — 2026-12-01

From: GD/PM · To: QA · Build: sprint-25 @ `e169724c` (owner tip `9a0760c8`) · Work date: 2026-12-01
Evidence so far: COMPILED `9a0760c8`; Editor.log 0 `error CS`, 0 Play Mode entries — no fix below has RUNTIME evidence.

## 1. What changed
| System | Change | Expected behaviour (GDD section / acceptance criterion) |
|---|---|---|
| Damage / knockback (VIT; also ENT, ABL) | `6079d468`: knockback moved from `CharacterInputBase.OnTakeDamage` to `NegativeReceiverBase.OnDamaged`; direction = victim position − attacker position; `ApplyKnockback` moved to new `IMovement<TCore>` | Non-lethal hit pushes the victim **away** from the attacker, once per hit, for `TAKE_DAMAGE_FLAG_DURATION` (0.1 s); lethal hit: no push, death path unchanged; dash (hurtbox off): no hit, no push. `character-system.md` › Damage Rule (`attackPosition` only sets knockback direction), BUG-133 "How to verify" |
| Items (ITEM; also ENT) | `6079d468`: `ItemController` skips a null entry in `effects` with a warning; `ItemSpawner.objectPoolService` is now injected (`[Inject] Construct`), no longer a serialized field | Enemy death still drops an item from the pool (QA-ITEM-02..04); pickup applies the effect; an item with a null effect entry logs one warning and applies the rest without an exception. `item-system.md` acceptance criteria |
| Item data (ITEM, STATIC) | `e4c73b45`: `Item/Comsuable/Test.asset` deleted (BUG-132) | No nameless / spriteless drop. `Depot Item 1.asset:18` still has a missing reference at tier 50 (NOTE-20261202-3) |
| Status config (STATIC) | `e4c73b45`: StatusType 21-26 added to `StatusStatsEffect.cs` + `Status Status Config.asset` | Config asset loads; existing Paladin statuses keep their type (values appended, none renumbered) |
| Ability assets (ABL, STATIC) | `e4c73b45`: Archer kit rework (Hawk Eye, Piercing Shot), deleted (GDD) ability folders, `Stat/Test.asset`, `Test.controller`; `AbilityDefinition` abstract → concrete round trip (net zero diff on `AbilityDefinition.cs`); `9a0760c8` Mage Chain Lightning re-save | Paladin abilities unchanged and working; no missing script / missing reference under `Assets/SO/Skill/Paladin` |
| Scene `MainGamePlay.unity` (STATIC) | `6079d468`: one scene-placed `Trap.prefab` instance removed (-58 lines) | Scene loads with no missing-prefab entry; no `Trap` `NullReferenceException` from a scene-placed trap |

## 2. Fixes to verify
| Bug / note | Repro steps | Expected after fix | Priority |
|---|---|---|---|
| BUG-133 (player) | Pick Paladin; let an enemy hit the player from the left; record player position before and 0.2 s after the hit | Player displaced to the right (away from the attacker), displacement > 0. **GD/PM predicts FAIL — no displacement at all**: `MovementBase<TCore>` does not implement `IMovement<TCore>`, so the lookup returns null (NOTE-20261202-1). Report the measured displacement either way | P1 |
| BUG-133 (enemy) | Paladin melee-hits an enemy from its left; record enemy position before / after | Enemy pushed to the right. **Predict FAIL** for two reasons: NOTE-20261202-1 and `EntityNegativeReciver.OnDamaged` override skips `base.OnDamaged` (NOTE-20261202-2) | P1 |
| BUG-133 (side effects) | After the hits above: can the victim still move / attack; does the TakeDamage state exit | No movement lock left; TakeDamage exits normally | P1 |
| BUG-132 | QA-STATIC-09 and EditMode `ItemEffectDataTests.CommittedDropTables_EveryItemHasANameASpriteAndLoadableEffects` on `Assets/SO/Item/` | No item without name / sprite. Expect a **missing-reference finding** for `Depot Item 1.asset` tier 50 (NOTE-20261202-3) — report it as such, not as a new bug | P2 |
| Item null-effect skip (no bug ID) | Static: confirm no committed item has a null effect; runtime: kill an enemy, pick up the drop | Pickup works; no exception; warning only when an effect entry is null | P2 |
| ItemSpawner injection (no bug ID) | Kill several enemies in the ENEMY scene (QA-ITEM-02..04) | Items spawn from the pool on `ON_ENEMY_DEATH`; no null `objectPoolService` exception | P1 |

## 3. Regression scope
| System | Why (wired to a changed system) | Priority (P1 / P2 / P3) |
|---|---|---|
| VIT (damage, death) | `NegativeReceiverBase` is the shared hurtbox for player and enemies (impact-map risk → ENT, ABL, UI, STAT) | P1 |
| ENT (enemy hit / death / drop) | Enemy receiver override; item drop on enemy death | P1 |
| ABL — Paladin only | `DamageEffect` goes through the hurtbox pipeline; `AbilityDefinition` abstract → concrete revert must not have broken Paladin assets | P1 |
| PLY (movement, dash) | `IMovement` interface split; `MovementBase` shared; dash disables the hurtbox | P2 |
| UI (HP bar) | HUD reads `CurrentStatsChanged` on hits | P2 |
| ITEM | Null-effect guard, injection, drop table | P2 |
| STATIC (assets, scene) | Deleted assets, StatusType append, Trap instance removed, 3D art moved to ignored `art-source/` | P2 |
| MAP (doors) | BUG-096 fix `51d67704` and revert `48635c65` — net zero; confirm doors behave as before | P3 |

## 4. Break cases to explore
- Multi-hit in one frame (Paladin ability with several targets): one push per victim per hit, not stacked.
- Hit during dash i-frames, and dash immediately after being hit (knockback 0.1 s vs dash movement).
- Lethal hit: no knockback, death animation and Game Over path as before.
- Hit while already in TakeDamage (spam enemy attacks): no permanent `CanMove = false`.
- Pooled enemy re-used after death: drop still spawns, receiver state reset.

## 5. Do not report (accepted risk / WIP)
| Item | Reason | Until |
|---|---|---|
| Mage abilities | Owner-accepted risk, kit rework in progress | Owner declares the kit done (approval A20261201-20) |
| Archer abilities (incl. Hawk Eye `Effects: []`, missing Piercing Shot ability asset, Rain Arrows / Volley / Kick-back Trap not rebuilt) | Owner-accepted risk, WIP in `e4c73b45` | Same |
| HoT / DoT (`RecoveryReductionPerTimeForDuration`, BUG-118) | Owner deferred post-demo (NOTE-20261117-2) | Post-demo |

Report anything else (including Paladin ability failures) as normal.

## 6. Rule changes QA can test
- `.claude/rules/handoff-protocol.md` (H3): every claimed fix needs a verification row → `04-qa-report.md` has a PASS / FAIL / NOT RUN + reason row for BUG-133 (player, enemy, side effects) and BUG-132.
- Repo cleanup / `art-source/` move → STATIC missing-reference sweep of scenes and prefabs shows no reference into the moved art.

## 7. Open questions for QA's own judgement
- Runtime triage hints (no owner input needed, run if time allows): NOTE-20261128-3 / BUG-100 (two overlapping timed buffs + an item buff — expiry removes only its own modifiers); NOTE-20261128-2 / BUG-118 code path is deferred, so skip it.
- If the BUG-133 check shows any displacement, re-read whether it comes from physics overlap rather than `ApplyKnockback` before calling it PASS.
- Whether the `Trap` removal from `MainGamePlay.unity` changes any existing trap case (owner intent unconfirmed, NOTE-20261202-4).
