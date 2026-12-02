# GD/PM Daily Report — 2026-12-01

From: GD/PM · To: Owner · Work date: 2026-12-01 (Tue) · Sprint: sprint-25 · Stage: FINAL (S4)
Inputs: 01-dev-report.md (confirmed by owner 2026-12-01 23:19; S1 status PARTIAL), 04-qa-report.md (S3 status PARTIAL: run `20261202-0855` analysed; QA cases, known-issue map and `system-state.md` not updated)
Run: 2026-12-02 (Wed, weekday mode) · Build: `sprint-25` @ `e169724c` (owner tip `9a0760c8`) · First `/pm-daily` run, no carried approval items.

## 0. Overdue first (protocol: decisions > 14 days, items > 7 days)
- **S1 regression, top item (not overdue, new today):** enemies cannot damage the player since `9f90b230` (2026-11-29). See §1 and A20261201-23.
- **DEC-001** (bug status lifecycle) is **54 days** old (raised 2026-10-09) — past the 28-day limit: must be decided, cut, or recorded as accepted risk today. Item A20261201-7.
- Needs-owner inbox notes older than 14 days, never moved to the decision log: **NOTE-20261115-7** (17 d), **NOTE-20261117-4** (15 d). Items A20261201-8, -9.
- Approval items older than 7 days: none (first run).

## 1. Executive summary
- Verdict: **BLOCKED** — an S1 regression (NOTE-20261202-5) makes the player immune to every enemy melee and projectile, so the core combat loop, the Saturday playtest (S25-01), S25-03 (death → Game Over) verification and all Paladin / player-damage QA coverage are blocked until it is fixed. On top, the day itself **SLIPPED** (0 of 5 Must items done, S25-03 not started) · evidence: RUNTIME (QA run `20261202-0855`, 22 new FAIL in group A) + STATIC (prefab diff).
- **S1 regression root cause confirmed (STATIC):** commit `9f90b230` (2026-11-29, "update logic trap ability") changed `Assets/Prefab/Player/PlayerTest.prefab` › GameObject `Takedamage` `m_Layer: 7 → 6` (Enemy). Every enemy weapon mask is layer 7 (mask 128), so no enemy hit lands. The Paladin then dies during its own melee combo; QA infers a self-hit (Paladin weapon mask includes layer 6) — inference, not confirmed. The fix is the owner's (Dev): restore the hurtbox to layer 7 and, if the trap needed layer 6, change the trap mask instead (same commit carried the BUG-136 mask half-fix). Bug ID proposed today (A20261201-23) despite the one-day-age rule; the owner may defer the ID one day if the fix lands Wed.
- **DEC-001 is 54 days old (> 28 d):** decide, cut or accept risk today (A20261201-7). Today shows why it matters: of two claimed fixes, QA verified BUG-132 only partially and could not run BUG-133.
- Claimed fixes: BUG-133 knockback — QA NOT RUN (no direction case; group A blocks enemy hits), S2 analysis says it applies to nobody (NOTE-20261202-1, -2) → stays Open. BUG-132 — nameless drop PASS (RUNTIME/EditMode), but `Depot Item 1.asset` keeps a missing Rare 50 % slot (QA-STATIC-02/-10, NOTE-20261202-3) → PARTIAL. Item null-guard and `ItemSpawner` injection PASS. New S2: stat item pickup registers no modifier source (NOTE-20261202-6, listed, not triaged).
- QA pipeline: S3 PARTIAL — runner used `-NoSprintMerge` (`qa/weekly-automation` not merged into sprint-25, A20261201-24) and again deleted 3 tracked files under `Assets/QA/Scenes/` in the owner tree (restored by the orchestrator; runner fix A20261201-25).
- Overdue: DEC-001 54 d (> 28 d); NOTE-20261115-7 17 d and NOTE-20261117-4 15 d (> 14 d, no DEC yet). No approval items > 7 d.

## 2. Bugs fixed today
| Bug | Change | QA verification | Proposed status | Approval item |
|---|---|---|---|---|
| BUG-133 | `6079d468`: knockback moved to `NegativeReceiverBase.OnDamaged`, direction = victim − attacker, `ApplyKnockback` moved to new `IMovement<TCore>` | **NOT RUN** — no case measures knockback direction / displacement; player side blocked by group A (no enemy hit lands). QA-ENT-11 now PASS (was KNOWN for 0.1 displacement) — consistent with zero push as predicted, not a measurement. TakeDamage enter/exit PASS on the enemy side | **Stays Open.** Append "fix attempt `6079d468` ineffective: `MovementBase<TCore>` does not implement `IMovement<TCore>` (`MovementBase.cs:9`, `NegativeReceiverBase.cs:23,52`); `EntityNegativeReciver.OnDamaged` skips base (`EntityNegativeReciver.cs:17-22`); QA NOT RUN 20261202-0855". Fixed in: — | A20261201-1 |
| BUG-132 | `e4c73b45`: `Item/Comsuable/Test.asset` deleted | **PASS** for the nameless drop (EditMode `CommittedDropTables_EveryItemHasANameASpriteAndLoadableEffects`, was KNOWN; QA-STATIC-09 no longer lists `Test.asset`). **FAIL** remainder: QA-STATIC-02 new missing guid `17e6d265…` and QA-STATIC-10 empty Rare slot at 50 % in `Depot Item 1.asset` | **PARTIAL** — close only after the slot is removed or replaced (A20261201-3) | A20261201-2 |
| (no bug) / BUG-120 | `6079d468`: `ItemController` skips a null effect with a warning; `ItemSpawner.objectPoolService` injected, no longer serialized | **PASS** — QA-ITEM-10 (was KNOWN BUG-120) no exception on an empty effect slot (warning text not asserted); QA-ITEM-02..04 drops from pool, no null exception | BUG-120: runtime PASS → Fixed (Closed per DEC-001 outcome) | A20261201-27 |

## 3. Affected systems — what else to check
| Changed system | Wired systems (GDD Dependencies / impact-map) | Risk | Check |
|---|---|---|---|
| **Player hurtbox layer** (`PlayerTest.prefab` › `Takedamage` 7 → 6, `9f90b230`) | impact-map PLY, ENT, VIT, ABL, CMB; physics layer matrix; every enemy weapon / projectile mask (layer 7); Paladin weapon mask (includes 6); Trap ability mask (BUG-136) | **Critical** — confirmed RUNTIME: 22 FAIL; player cannot be damaged; Paladin dies mid-combo | After the fix: re-run PLAYER and ENEMY groups; QA-ENT-08.*, QA-STATIC-08, QA-CMB-02/03.Paladin, QA-ABL-01/03.Paladin.*, QA-PLY-03/05.Archer; trap ability still hits enemies and not the player |
| Damage / knockback (`NegativeReceiverBase`, `CharacterInputBase`, `IMovement`) | impact-map VIT + risks ENT, ABL, UI, STAT; `character-system.md` › Damage Rule, Dependencies (Weapons, Animation, Input); `abilities-v2-system.md` › Dependencies "Damage & Health" (`DamageEffect` → hurtbox pipeline incl. knockback, line 197) | High — every hit passes `OnDamaged`; a null `movement` is silent | Player hit by enemy, enemy hit by Paladin melee and ability; TakeDamage entry/exit, no movement lock; lethal hit (no knockback). Player side unverifiable until group A is fixed |
| Shared interface `IMovement` / `IMovement<TCore>` | impact-map PLY (`Assets/Script/Interface/`); `MovementBase` used by player and enemy | Medium — interface split with no implementer | Movement, dash (`ExitDash`), enemy chase unaffected |
| Items (`ItemController`, `ItemSpawner`) | impact-map ITEM + risk ENT; `item-system.md` | Medium — **QA: stat item pickup adds 0 modifier sources** (QA-ITEM-05/08, NOTE-20261202-6, S2) in the same window | Pickup applies stats AND registers a removable modifier source; drops still from pool (PASS) |
| Item data (`Test.asset` deleted, `Depot Item 1.asset`) | impact-map ITEM + `.asset` → STATIC | Low — missing reference, half the rolls drop nothing (QA-STATIC-10) | A20261201-3 |
| Status config (`StatusStatsEffect.cs`, `Status Status Config.asset`, StatusType 21-26) | impact-map STATIC; `abilities-v2-system.md` AB-E13 | Low | Not flagged by QA |
| Ability assets (Archer kit, deleted (GDD) folders, Mage Chain Lightning re-save) | impact-map ABL + `.asset` → STATIC; `class-abilities-archer-mage.md` | Paladin: FAIL in QA but **masked by group A** (player in `PlayerDeathState`, no ability reaches Do) — not proven broken; Archer group D owner-accepted | Re-run Paladin ability cases after the layer fix |
| Scene `MainGamePlay.unity` (one `Trap.prefab` instance removed) | impact-map STATIC; BUG-136 / NOTE-20261201-3 | Low — possibly intended | QA NOT RUN (no case covers scene trap instances) |

## 4. Unclear issues — double check with owner
| # | Question | Why it matters | Suggested answer |
|---|---|---|---|
| 1 | `PlayerTest.prefab` › `Takedamage` moved to layer 6 (Enemy) in `9f90b230` "update logic trap ability": intended for the trap, or accidental? | S1 regression; decides the fix shape (revert the layer vs. change the trap mask) | Accidental side effect; revert to layer 7 and adjust the trap's mask if it must ignore the player |
| 2 | `51d67704` (BUG-096 door fix) and `48635c65` (its revert) three minutes apart: abandoned, or re-apply later? | BUG-096 is S1 and S25-08 | Say "abandoned" or "re-apply later"; S25-08 stays ⬜ |
| 3 | `Trap.prefab` instance removed from `MainGamePlay.unity` in `6079d468` (NOTE-20261202-4): intended? | Removes the BUG-136 crash path from the main scene if intended | Likely intended; confirm in one word |
| 4 | Archer 4th skill and rebuild of Rain Arrows / Volley / Kick-back Trap this sprint? | Open-ended rework eats the buffer | Decide post-sprint; finish Hawk Eye + Piercing Shot only (A20261201-22) |
| 5 | Depot Item 1 Rare slot: is a 50 % effective drop rate intended? | Reward pacing; QA-STATIC-10 confirms half the rolls drop nothing | Remove the slot and set the intended rate (A20261201-3) |
| 6 | `9a0760c8` "missed" (Mage Chain Lightning `id` / `DisplayName`) — intended? | Harmless per S1 | Confirm; no action |
| 7 | Recipient-on-Delivery-only (AB-E5 / AB-E18): how does life steal trigger only on hit? | Decides implementability | See A20261201-4 |

## 5. Design alignment
Game-designer view on the main proposal (owner, note item 8): **`Recipient` only on Delivery effects** — contradicts AB-E5 (AS-BUILT: every effect names a Recipient) and AB-E18 (CONFIRMED 2026-11-26: a Payload keeps its Recipient; life steal = `DamageEffect` → Target next to a heal → Caster inside one Delivery).
- Pros: one target-resolution point per Delivery; Payloads become "what happens", Deliveries "to whom"; removes the silent no-op of EC-20 and the `DamageEffect`-set-to-Caster warning; simpler authoring.
- Cons: life steal needs a second Delivery on the caster; unless it fires only on hit, the heal triggers on a miss. "Heal = 10 % of damage dealt" gets harder. More assets per ability. Existing Payloads with `Recipient = Caster` need migration (count NOT ASSESSED).
- Life steal impact: no shipped ability uses life steal today.
- Recommendation: record as **PROPOSED** next to AB-E18 (AB-E18 stays CONFIRMED) and open a DEC.

| System | Deviation | Proposal (update GDD / flag code) | Approval item |
|---|---|---|---|
| Abilities v2 (AB-E5 / AB-E18) | Owner proposes `Recipient` only on Delivery effects | Update GDD: add as PROPOSED under AB-E18, open a new DEC | A20261201-4 |
| Damage & Health (`character-system.md`) / Abilities v2 line 197 | Knockback now in `NegativeReceiverBase.OnDamaged`, push = victim − attacker, none on lethal hit | Update GDD; mark `[BROKEN: BUG-133]` until QA PASS | A20261201-5 |
| Abilities v2 / abilities README (status list) | StatusType 21-26 undocumented | Update doc | A20261201-6 |
| Character system › hurtbox / layers | Player hurtbox on Enemy layer contradicts the damage rule (enemies damage the player) | Flag code (bug), no GDD change | A20261201-23 |

## 6. Pending and decision log
`production/decisions/decision-log.md` exists; 1 open entry. Ages counted to the run date 2026-12-02.

| DEC / item | Question | Age (days) | Status |
|---|---|---|---|
| DEC-001 | Does "Fixed" need runtime confirmation before "Closed"? | 54 | Open, **> 28 d — decide, cut or accept risk** (A20261201-7). Today: 1 of 3 claims fully verified at runtime |
| NOTE-20261115-7 (no DEC) | Stats panel key C: restore toggle or change docs? | 17 | Needs owner → A20261201-8 |
| NOTE-20261117-4 (no DEC) | Enemy spawns in Move; death facing from `AimPoint`: intended? | 15 | Needs owner → A20261201-9 |
| NOTE-20261122-1 (no DEC) | `PlayerManager.Enable()/Disable()` never called — despawn on death? | 10 | Needs owner → A20261201-10 |
| NOTE-20261123-1 data half (no DEC) | Stat-modifier assets without stored `impactType` | 9 | Needs owner → A20261201-11 |

## 7. Risk register
| Risk | New / accepted / expiring | Impact | Mitigation |
|---|---|---|---|
| **Player immune to enemy damage (NOTE-20261202-5)** | New, S1, live since `9f90b230` (2026-11-29) | Core loop broken; playtest and Paladin / death-path verification impossible; 3 days unseen | A20261201-23; owner fix Wed first thing; QA re-run PLAYER + ENEMY; add a hurtbox-layer assertion case |
| Prefab / layer edits slip in under unrelated commit messages | New | Same class of silent regression | QA STATIC case on hurtbox layers; Dev note lists prefab changes |
| Claimed fixes without runtime evidence | New | Bugs closed on a claim | DEC-001 option A |
| Silent capability lookup against an unimplemented interface | New | Hides interface-split defects | BUG-133 completion; knockback displacement case |
| QA runner deletes tracked files in the owner tree on switch-back | Repeat (2026-11-27, 2026-12-01) | Owner tree loses `Assets/QA/Scenes` files; risk of committing a deletion | A20261201-25; orchestrator restore until fixed |
| QA results not merged / QA knowledge not updated (S3 PARTIAL) | New | sprint-25 runs without the latest QA cases; known-issue map stale | A20261201-24, -26 |
| Mage and Archer abilities untested | Accepted (owner) | Kit regressions unseen | A20261201-20 |
| Playtest at 32nd carry | Existing, now blocked | No runtime evidence on critical path | Fix group A first; S25-01 |
| Off-plan feature work ahead of Must items | New (repeat of sprint 24) | Sprint closes SLIPPED | A20261201-21 |
| Stat item pickup not removable (NOTE-20261202-6) | New, S2 | Item buffs stack / cannot be removed | Triage tomorrow |

## 8. Sprint progress
- Burn: Must ~0.05d / 0.65d (S25-04 🟡) · Must: 0 / 5 (S25-01, -02, -03, -04, Sat playtest)
- Off-plan work today: ~1d (STATIC estimate) — ~100 % of the day — scope creep watch.
- Tasks moved: S25-03 ⬜ → carry to Wed · S25-04 🟡 · S25-01 / S25-02 ⬜ (2nd day missed; S25-02 QA run happened but PARTIAL) · S25-F1 ⬜ → 🟡 (Archer early) · S25-08 ⬜ (BUG-096 fix reverted)
- Scope check (sprint-25 baseline, 11 items): additions = 5 (BUG-133, BUG-132, item guard/injection, pipeline cut-over, repo cleanup) → **+45 % by item count → FAIL (Significant Creep)**; by effort small (~0.3d) except the one-off pipeline cut-over. New unplanned Must-level work from QA: hurtbox layer fix (est. optimistic 0.05d / expected 0.1d / pessimistic 0.25d if the trap mask must be reworked) and NOTE-20261202-6 (not estimated, not triaged).
- Estimate for the rest of the week: Must ~0.6d + BUG-133 completion 0.1d + layer fix 0.1d = ~0.8d against ~3 working days and 1.0d buffer. Achievable **only if** Wed starts with the layer fix and Wed–Thu go to Must items. Confidence: Medium-Low (two missed Must days, a live S1).

## 9. Bug trend
- Open: 36 (S1 5: BUG-087, BUG-092, BUG-096, BUG-108, BUG-122; +1 S1 proposed via A20261201-23) · new notes today: 6 (NOTE-20261202-1..6; -5 proposed for ID today, others not triaged) · fixed claimed: 2 (BUG-133, BUG-132) · confirmed by QA: 0 full, 1 partial (BUG-132), 1 NOT RUN (BUG-133); BUG-120 verified PASS as a side effect

## 10. Doc debt
| Doc | Out of date because | Approval item |
|---|---|---|
| `design/gdd/character-system.md` › Damage Rule | Knockback push location and direction (`6079d468`) | A20261201-5 |
| `design/gdd/abilities-v2-system.md` / `docs/systems/abilities/README.md` | StatusType 21-26 missing | A20261201-6 |
| `design/gdd/abilities-v2-system.md` AB-E18 | Owner proposal on Recipient not recorded | A20261201-4 |
| `design/gdd/enemy-spawn-system.md` | `EnemyManager` is the spawn driver (NOTE-20261201-1) | A20261201-16 |
| `design/gdd/stat-system.md` | `authoredModifiers` name, `ImpactType` / magnitude (NOTE-20261201-2) | A20261201-17 |
| `docs/tech-debt-register.md` | TD-006, -014, -025, -032, -040, -044 stale (NOTE-20261201-4) | A20261201-18 |
| `design/gdd/class-abilities-archer-mage.md` | Archer kit rework | NOT ASSESSED — kit WIP (A20261201-20) |

## 11. Rule / process impact
| Rule change | Code / docs covered | Re-check status |
|---|---|---|
| `.claude/rules/handoff-protocol.md` + `/dev-daily`, `/pm-daily`, `/daily-review`, `daily-pipeline-protocol.md` (`2e30ce03`, `8e0b74da`, `3da4c5c4`, `25667476`) | Process only | Applied in this run. Follow-ups: sprint-25 plan routines line (A20261201-21); `bug-inbox.md` header (A20261201-19). First run exposed two pipeline defects: runner switch-back deletes `Assets/QA/Scenes` (A20261201-25) and `-NoSprintMerge` leaves QA results unmerged (A20261201-24) |
| `.gitignore`, repo cleanup, 3D source art → `art-source/` (`7b4fdd9f`, `b2ab1dc9`) | Repo layout | QA: QA-STATIC-03 has 11 new unmapped findings, NOT ASSESSED (turn limit) — may include moved-art references; review in next QA run |

## 12. Milestone / demo readiness
- `production/demo-checklist.md`: NOT ASSESSED — not in the input list for this run. Note: the demo is not playable as designed while NOTE-20261202-5 is open (player cannot take damage).

## 13. QA results (filled in S4)
- Run `20261202-0855` (`-NoSprintMerge`, build `e169724c`): PASS 193 / FAIL 31 / KNOWN 10 / SKIP 17 / OBS 7 · EditMode 101 pass (exit 0) · baseline `20261127-0228`: PASS 217 / FAIL 2 / KNOWN 13 · evidence: RUNTIME.
- New FAIL: 29, by root cause — **A. player hurtbox on layer Enemy (22, S1, NOTE-20261202-5; root cause `9f90b230` confirmed STATIC)** · B. stat item no modifier source (2, S2, NOTE-20261202-6) · C. Depot Item 1 missing ref / empty Rare slot (2, NOTE-20261202-3) · D. Archer kit rework (3, owner-accepted, do-not-report). 13 flaky suspects are all group A (real cause, not timing).
- Newly passing: QA-ENT-11, QA-STATIC-13, QA-UNIT drop-table test, QA-ITEM-10.
- Fixes verified: 1 / 2 claimed bugs, partial (BUG-132 PASS for nameless drop, data remainder FAIL; BUG-133 NOT RUN). Non-bug changes: item null-guard PASS, `ItemSpawner` injection PASS. Paladin abilities FAIL but masked by group A — not proven broken. Trap scene change NOT RUN.
- S3 status PARTIAL: no cases added (needed: knockback direction/displacement, hurtbox layer assertion, MainGamePlay trap, hand-off §4 charters); known-issue changes (§8 of 04) not applied; `system-state.md` not updated; nothing committed to `qa/weekly-automation` except the runner results commit `38724ba8` (pushed); not merged into sprint-25. QA-STATIC-03 11 unmapped findings NOT ASSESSED.
- Runner side effect: deleted `Assets/QA/Scenes/Test/QAPlayerFlow.unity` (+ `.meta`) and `Assets/QA/Scenes/Test.meta` in the owner tree; restored to HEAD by the orchestrator (owner tree clean). Same defect as 2026-11-27.
- QA questions back to GD/PM: (1) layer fix before any Paladin sign-off, then re-run PLAYER and ENEMY groups — agreed, priority 1 below; (2) "was the hurtbox layer changed on purpose, which commit?" — answered: `9f90b230` (2026-11-29, trap ability), not `6079d468`; intent asked in §4 Q1.

## 14. Suggested priorities for the next working day (Wed 2026-12-02)
1. **Owner (Dev): restore `PlayerTest.prefab` › `Takedamage` to layer 7** (fix the trap mask instead if it needed layer 6), Play Mode check that an enemy hit lowers HP and the Paladin survives its combo — S1, blocks everything else (~0.1d).
2. BUG-133 completion: `MovementBase<TCore> : IMovement<TCore>` and `base.OnDamaged(...)` in `EntityNegativeReciver`; Play Mode hit check (0.1d).
3. QA re-run PLAYER + ENEMY groups after 1-2; QA writes the hurtbox-layer and knockback-direction cases; merge `qa/weekly-automation` (A20261201-24).
4. S25-03 (death → Game Over: BUG-122 remainder, BUG-086, BUG-065) — S1, carried from Tue.
5. Answer DEC-001 (54 d) and the two > 14-day notes (A20261201-7, -8, -9).
6. Archer kit only after 1-4 (S25-F1 cap ≤ 0.75d).
- Backlog ideas from the note (not scheduled, no item): timed vital buff/debuff effect; stat-effect renames.

## 15. Approval list
| ID | Type | Proposed action | Evidence | Default if not approved | Age (days) |
|---|---|---|---|---|---|
| A20261201-1 | bug-status | BUG-133: keep **Open** (not Fixed); append fix attempt `6079d468` and why it is ineffective (no `IMovement<TCore>` implementer; enemy override skips base); note unused `CharacterInputBase.movement` (`:28,33`) and the stray doc comment in `IMovement.cs`; record QA NOT RUN (no direction case; group A blocks enemy hits). Link NOTE-20261202-1, -2 (no new ID) | NOTE-20261202-1, -2; 01 §4; 04 §2 (RUNTIME: QA-ENT-11 PASS, direction NOT RUN) | carry; BUG-133 stays Open as filed | 0 |
| A20261201-2 | bug-status | BUG-132: set **PARTIAL** — nameless drop verified PASS (EditMode drop-table test, QA-STATIC-09); missing Rare 50 % slot remains in `Depot Item 1.asset` (QA-STATIC-02 guid `17e6d265…`, QA-STATIC-10); link NOTE-20261202-3 | NOTE-20261202-3; 04 §1 group C, §2 (RUNTIME + STATIC) | carry; stays Open | 0 |
| A20261201-3 | decision | New DEC: Depot Item 1 Rare 50 % slot — A: remove slot, accept 50 % · B: remove slot, restore intended rate explicitly · C: add a real Rare item. Recommend B | NOTE-20261202-3; QA-STATIC-10 (half the rolls drop nothing) | carry | 0 |
| A20261201-4 | gdd | `abilities-v2-system.md` AB-E18: add "PROPOSED (owner 2026-12-01): `Recipient` only on Delivery effects" with §5 pros/cons; AB-E5 / AB-E18 keep status; open a new DEC (A: adopt + on-hit caster Delivery · B: adopt, accept heal-on-miss · C: keep AB-E18). Recommend A or C | 01 §5, §8, §9 | carry; GDD unchanged | 0 |
| A20261201-5 | gdd | `character-system.md` › Damage Rule (+ `abilities-v2-system.md:197`): knockback push away from attacker, applied once in `NegativeReceiverBase.OnDamaged`, none on lethal hit, strength from data (open); mark `[BROKEN: BUG-133]` until QA PASS | `6079d468`; NOTE-20261202-1, -2 | carry | 0 |
| A20261201-6 | doc | Add StatusType 21-26 to the status list in `abilities-v2-system.md` / `docs/systems/abilities/README.md` | `e4c73b45`; 01 §3 | carry | 0 |
| A20261201-7 | decision | DEC-001 (54 d, > 28 d): decide now. Recommend **A** — Fixed → Closed only after QA or playtest PASS; else record as accepted risk | decision-log DEC-001; today 1 of 3 claims fully runtime-verified | must be decided — if not approved, record as accepted risk | 0 (DEC age 54) |
| A20261201-8 | decision | Open DEC for NOTE-20261115-7: stats panel key C — A: restore toggle · B: Bonfire-only + update docs | `GameplayUIController.cs:79` | carry (note 17 d) | 0 |
| A20261201-9 | decision | Open DEC for NOTE-20261117-4: spawn in Move / death facing from `AimPoint` — A: intended · B: restore | QA run `20261117-1620` | carry (note 15 d) | 0 |
| A20261201-10 | decision | Open DEC for NOTE-20261122-1: player despawn on death — A: wire `Enable()` · B: delete methods. Tie to S25-03 / BUG-087 | `PlayerManager.cs:30,35` | carry (note 10 d) | 0 |
| A20261201-11 | decision | Open DEC for NOTE-20261123-1 data half: assets with no stored `impactType` — A: buffs · B: re-save as Reduction | 5 `Assets/SO` assets store the key | carry (note 9 d) | 0 |
| A20261201-12 | bug-status | NOTE-20261128-2 → BUG-118 / BUG-092: Resolved in code, runtime tick check pending; BUG-118 stays deferred | NOTE-20261128-2 | carry | 0 |
| A20261201-13 | bug-status | NOTE-20261128-3 → BUG-100: Resolved in code, runtime check pending — hand to QA | NOTE-20261128-3 | carry | 0 |
| A20261201-14 | bug-status | NOTE-20261128-4 → BUG-126: PARTIAL (code half done, Player build pending) | NOTE-20261128-4 | carry | 0 |
| A20261201-15 | bug-status | NOTE-20261201-3 → Duplicate of BUG-136; NOTE-20261201-5 → Duplicate of BUG-130 (append HEAD findings) | `git grep` at `e169724c` | carry | 0 |
| A20261201-16 | gdd | NOTE-20261201-1 → doc drift: `/consistency-check` on `enemy-spawn-system.md` | NOTE-20261201-1 | carry | 0 |
| A20261201-17 | gdd | NOTE-20261201-2 → doc drift: `stat-system.md` rename + `ImpactType` / magnitude | `StatModifier.cs:40` | carry | 0 |
| A20261201-18 | doc | NOTE-20261201-4 → re-verify TD-006, -014, -025, -032, -040, -044 | NOTE-20261201-4 | carry | 0 |
| A20261201-19 | doc | `production/qa/bug-inbox.md` header: `/weekly-wrapup` → `/daily-review` as only ID allocator | `bug-inbox.md:3-4` | carry | 0 |
| A20261201-20 | qa-known-issue | Map Mage and Archer ability cases as owner-accepted until the kit is declared done; add QA-STATIC-12 Kick-back Trap line to `config/static-baseline.txt` (group D; runtime Archer cases have no bug file, so not in `known-issues.json`) | 01 §7, §10; 04 §1 group D, §8 | carry; QA treats them as do-not-report | 0 |
| A20261201-21 | plan | `sprint-25-daily-plan.md`: log 2026-12-01 (off-plan ~1d; S25-03 carried; S25-F1 → 🟡); add **S25-00 hurtbox layer fix (0.1d, Must, Wed first)** and **S25-04b BUG-133 completion (0.1d, Wed)**; no further S25-F1 work until S25-03 is done; routines line → `/dev-daily` · `/pm-daily` · `/daily-review` | 01 §2, §7; §8, §14 above | carry; plan unchanged | 0 |
| A20261201-22 | decision | New DEC: Archer 4th skill and rebuild scope this sprint. Recommend: decide in sprint 26 planning; finish Hawk Eye and Piercing Shot only | 01 §3, §7 | carry | 0 |
| A20261201-23 | bug-new | **NOTE-20261202-5 → new BUG (S1): player hurtbox on Enemy layer — enemies cannot damage the player; Paladin dies in its own combo (self-hit inferred).** Root cause: `9f90b230` (2026-11-29) `PlayerTest.prefab` › `Takedamage` `m_Layer: 7 → 6`. Fix is the owner's (Dev): restore layer 7, adjust trap mask if needed. Proposed today despite the one-day-age rule because it is S1 and blocks the playtest; **owner may defer the ID one day** if the fix lands Wed (then record as fixed-same-day on the note) | 04 §1 group A (22 FAIL, RUNTIME); prefab diff of `9f90b230` (STATIC) | defer one day; note stays open, triaged in tomorrow's run | 0 |
| A20261201-24 | other | Merge `qa/weekly-automation` (incl. runner results `38724ba8`) into `sprint-25` — run used `-NoSprintMerge` | 04 header; orchestrator check | carry; sprint-25 lacks today's QA results | 0 |
| A20261201-25 | other | Fix the QA runner switch-back that deletes tracked `Assets/QA/Scenes/` files (`Test/QAPlayerFlow.unity` + `.meta`, `Test.meta`) in the owner tree; add a post-run `git status` guard that fails the run on tracked deletions. Repeat of 2026-11-27 | orchestrator restore today; 2026-11-27 occurrence | carry; orchestrator keeps restoring after each run | 0 |
| A20261201-26 | qa-known-issue | Apply QA §8 known-issue changes: unmap BUG-133 from QA-ENT-11 (BUG-133 stays Open until a direction case exists); unmap BUG-132 from the drop-table test and QA-STATIC-09 `Test.asset` line; unmap BUG-120 from QA-ITEM-10; unmap the BUG-122 death-clip line from QA-STATIC-13. Also ask QA to add a hurtbox-layer assertion and a knockback direction/displacement case | 04 §4, §6, §8 (RUNTIME) | carry; QA map stays stale | 0 |
| A20261201-27 | bug-status | BUG-120: QA-ITEM-10 PASS at runtime (no exception on an empty effect slot, `6079d468`) → **Fixed** (Closed if DEC-001 = A, since this is a QA PASS) | 04 §2 (RUNTIME) | carry; BUG-120 stays as filed | 0 |

Totals: 27 items — bug-new 1 · bug-status 7 · decision 7 · gdd 4 · doc 3 · plan 1 · qa-known-issue 2 · other 2 · rule 0.
Inbox triage summary (no ID allocated): Duplicate 2 (NOTE-20261201-3 → BUG-136, NOTE-20261201-5 → BUG-130) · Resolved in code / runtime pending 3 (NOTE-20261128-2, -3, -4) · Not a bug, doc drift 3 (NOTE-20261201-1, -2, -4) · Needs owner → decision 4 (NOTE-20261115-7, -20261117-4, -20261122-1, -20261123-1) · Confirmed (bug-new) 1 (NOTE-20261202-5, same-day exception, may be deferred). New today, listed not triaged: NOTE-20261202-1, -2, -3, -4, -6 (NOTE-20261202-6: S2 stat item pickup registers no modifier source, QA-ITEM-05/08).
