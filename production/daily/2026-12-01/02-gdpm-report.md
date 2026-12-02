# GD/PM Daily Report — 2026-12-01

From: GD/PM · To: Owner · Work date: 2026-12-01 (Tue) · Sprint: sprint-25 · Stage: FINAL (S4)
Inputs: 01-dev-report.md (confirmed by owner 2026-12-01 23:19), 04-qa-report.md (S3 OK — run `20261202-1104`
completed; QA status PARTIAL: classified without S3a config, re-classified by S3c; 9 planned cases have no suite code)
Build: `origin/sprint-25` @ `c6a8addc` (COMPILED, 43 s; Editor.log 0 `error CS`, 0 Play Mode entries)

## 1. Executive summary
- **Overdue (top):** DEC-001 (bug status lifecycle) is **54 days** old — past the 28-day limit; decide, cut or
  record as accepted risk today (A20261201-3). Two Needs-owner notes are past 14 days with no DEC entry
  (NOTE-20261115-7: 17 d → A20261201-8; NOTE-20261117-4: 15 d → A20261201-9); two more are past 7 days
  (A20261201-10, -11). No approval item is carried (age 0 for all).
- Verdict: **SLIPPED** — day 3 of 5; Must burn ~0.05d / 0.65d (S25-03 death → Game Over not touched); QA run
  **FAIL**: an **S1 regression** sits in the sprint build and **both claimed fixes failed** at runtime.
  Evidence: RUNTIME (QA run `20261202-1104`, P0 + P1, EditMode 101 pass) + STATIC + COMPILED + LOG.
- **S1 regression (NOTE-20261202-5, A20261201-24, top priority):** `9f90b230` ("update logic trap ability",
  2026-11-29) moved `PlayerTest.prefab` › `Takedamage` from layer Player (7) to Enemy (6). Enemies cannot
  damage the player (11 FAIL) and the Paladin probably hits himself and dies (7 FAIL cascade, plus 2 KNOWN
  and 4 SKIP hidden by it). It has been in `sprint-25` for 3 days and blocks every runtime check of player
  damage — including S25-03 (death → Game Over), the Must item for Wednesday. Fix is one prefab field (≈0.05d).
- **Claimed fixes:** BUG-133 knockback **FAIL** (QA-ENT-11: enemy is not pushed at all; player side NOT RUN).
  BUG-132 **FAIL** (nameless drop half PASS; dead tier-50 row still drops nothing on ~50 % of rolls). Both stay
  OPEN (A20261201-1, -2). BUG-117 fix survival PASS.
- Sprint: S25-02 (QA rerun) can be credited — the run finished with no RUNNER_ERROR / SKIPPED. Scope check
  sprint-25: +4 off-plan items on an 11-item baseline (+36 %) — FAIL (significant creep); 15th repeat of
  "Must untouched, off-plan done".
- Earlier run note: the first 2026-12-01 run (`116d4d38`) was reverted by the owner (`beee8dbf`) before
  `/daily-review`, so no previous `02` is valid; all 33 items below are new.

## 2. Bugs fixed today
| Bug | Change | QA verification | Proposed status | Approval item |
|---|---|---|---|---|
| BUG-133 (S4) | `6079d468`: knockback moved from `CharacterInputBase` into `NegativeReceiverBase.OnDamaged`; direction now victim minus attacker; `ApplyKnockback` split into new `IMovement<TCore>` | **FAIL (RUNTIME)** — QA-ENT-11: the enemy stays within 0.05 u during the take-damage state; the old wrong-way push (0.1 u) is gone but no push away from the attacker happens. Direction (QA-ENT-18) and player side (QA-VIT-17) NOT RUN — planned, no suite code; the player cannot be hit anyway (NOTE-20261202-5). Hurt facing (MAN-CMB-10) NOT RUN — manual. Matches static review at `c6a8addc`: `MovementBase<TCore>` declares only `: IMovement` (`MovementBase.cs:9`), so `Core.TryGetCapability(out movement)` (`NegativeReceiverBase.cs:23`) leaves `movement` null and `movement?.ApplyKnockback` (`:52`) is a no-op; `EntityNegativeReciver.OnDamaged` (`:17-22`) skips `base.OnDamaged`; even when wired the push is ≈ 0.1 u (`MovementBase.cs:51,100-105`) | **Keep OPEN**; append NOTE-20261202-1 + RUNTIME result | A20261201-1 |
| BUG-132 (S4) | `e4c73b45`: deleted `Item/Comsuable/Test.asset` | **FAIL (RUNTIME, partial PASS)** — PASS: drop has name `Item Test` and a sprite, no NRE (QA-ITEM-02, unit test `CommittedDropTables_…`, QA-STATIC-09). FAIL: `Depot Item 1.asset:18-19` still lists deleted guid `17e6d265…` at tier 50 with `TierRate` 50 → ~50 % of rolls drop nothing (QA-STATIC-02, QA-STATIC-10). Drop ratio (QA-ITEM-13) and spawn-frame pickup NRE (QA-ITEM-14) NOT RUN — no suite code | **Keep OPEN** (invisible-drop half resolved, dead row remains); append NOTE-20261202-2 + RUNTIME result | A20261201-2 |
| BUG-117 (fix survival) | — | PASS — QA-VIT-01…05, -09…-13, QA-STAT-01…07, QA-ITEM-07, QA-ENT-14 | No change | — |

## 3. Affected systems — what else to check
| Changed system | Wired systems (GDD Dependencies / impact-map) | Risk | Check |
|---|---|---|---|
| **Player hurtbox layer (`PlayerTest.prefab` › `Takedamage`, `9f90b230`) — VIT, PLY, CMB** (found by S3) | Every enemy weapon mask (targets Player 7), every player weapon / ability mask (targets Enemy 6), Trap mask (BUG-136), dash i-frames (`InvicisibleHurtbox`) | **Critical** — player takes no enemy damage; Paladin self-hits; all player-side combat is untestable | After the fix: re-run P0 + P1; groups A, A2, A3, A4 of `04` must clear; then re-test the Trap mask (S25-09) |
| Damage / hurtbox (`NegativeReceiverBase`, `CharacterInputBase`, `IMovement`) — impact-map VIT, PLY | impact-map risk rule → ENT, ABL, UI, STAT. GDD (systems-index): Damage & Health feeds Character, Enemy AI, Melee Combat, HUD, Death & Restart. Abilities v2 AB-E7: `DamageEffect` goes through the same hurtbox pipeline | High — every hit in the game passes here; the hit-facing vector (`hitDirectionVector`, `CharacterInputBase.cs:44`) was flipped too | QA: enemy-side damage PASS; knockback FAIL (no push); player-side checks blocked by the layer regression; hurt facing NOT RUN |
| Enemy hurtbox (`EntityNegativeReciver`) — ENT | Enemy AI turn-to-attacker (`SetPositionToCheck`), Item drop on death (impact-map ENT → ITEM) | Medium | QA: drops on death PASS (QA-ITEM-02) |
| Item (`ItemController`, `ItemSpawner`) — ITEM | impact-map ITEM → ENT (`ItemSpawner` listens to `ON_ENEMY_DEATH`); VContainer injection (`GameLifetimeScope.cs:17`) | Medium — `objectPoolService` now injected | QA: drop + pickup PASS, no NRE; QA-ITEM-10 (BUG-120) and QA-ITEM-14 NOT RUN |
| Item data (`Depot Item 1.asset`) — ITEM, STATIC | Drop table | Low | QA: FAIL (dead tier-50 row, 50 % empty rolls) |
| Item permanent modifiers (owner rule Q5, `00cc9e56`, `EffectReceiverBase.cs:72-75`) — ITEM, STAT | Item stacking, per-item removal | Low (design question) | QA-ITEM-05 / -08 FAIL against the old expectation — test stale or design defect (A20261201-25) |
| Status config (`StatusStatsEffect.cs`, `Status Status Config.asset`) — STATIC, ABL | Abilities v2 AB-E13, AB-E22 status registry | Low — values 21-26 are new | QA-STATIC-14 NOT RUN (no suite code) |
| Ability assets (Archer / Mage, `Piercing Shot.prefab`, `Chain Lightning.asset`) — ABL, STATIC | Player skill state, hotbar UI | Accepted WIP | QA: mapped as WIP (group E), not reported |
| QA tooling (`CombatTestSceneBuilder.cs`, `CombatTest.unity` moved to `Assets/Scenes/Main/Test`) — QA | Runner scene lookup | Medium for the run | QA: runner found the scene; tree clean before / after |
| Scene `MainGamePlay.unity` (Trap instance removed) — STATIC | Trap (BUG-136), S25-09 runtime check | Low | Trap check only in `CombatTest.unity`; charters NOT RUN |
| Repo / art move (`7b4fdd9f`, `b2ab1dc9`) — STATIC, VISUAL | 45 `*_capture.unity` scenes (BUG-128) | Low (tools only) | QA-STATIC-01 KNOWN (BUG-128 + baseline debt); moved-guid scan QA-STATIC-15 NOT RUN |
| Process (`.claude/`, pipeline) — DOCS | No test impact | — | See section 11 |

## 4. Unclear issues — double check with owner
| # | Question | Why it matters | Suggested answer |
|---|---|---|---|
| 1 | Was the removal of the scene-placed `Trap` from `MainGamePlay.unity` (`6079d468`) intended? | Not in the note (NOTE-20261202-4). It also removes the only place the S25-09 trap check could run in the main scene | Yes, keep it removed — the trap belongs to the Kick-back Trap ability; run S25-09 in `CombatTest.unity` |
| 2 | Hurt animation facing: `hitDirectionVector` is now victim minus attacker. Should the take-damage animation face **toward** the attacker (GDD `character-system.md:155`, AC `:228`) or away? | The flip fixes the push but may turn every hurt clip around | Facing toward the attacker, push away: keep two vectors (A20261201-6) |
| 3 | How far should a normal hit push? Today ≈ 0.1 u even after the interface fix | No GDD number exists for hit knockback | Add a tuning knob (e.g. 0.5 u over 0.1 s, bosses immune) in the GDD (A20261201-6) |
| 4 | 4th Archer skill: Barbed Arrow, Disengage Shot, or Mark & Execute? | Archer kit is not castable until complete (NOTE-20261202-3) | Decide with the game designer after Hawk Eye / Piercing Shot are bound (A20261201-12) |
| 5 | When does the Mage / Archer "WIP, do not test" risk end? | QA hides every Mage / Archer ability result while it lasts | Owner names a date or the commit that ends the rework (A20261201-7) |
| 6 | Commit `9a0760c8` "missed" and `6079d468` "fix bug": OK to ask for a bug ID / system in commit messages? | S1 could not map two commits to the note; S3 could not see that `9f90b230` ("update logic trap ability") also touched the player prefab | Process suggestion only, no item |
| 7 | (QA Q2) Was the `Takedamage` layer change 7 → 6 in `9f90b230` deliberate, e.g. to test the trap mask (BUG-136)? The commit title is about the trap ability | If deliberate, every enemy and player weapon mask needs a new plan; if not, it is a one-field revert | Not deliberate — revert to Player (7) and test the trap against a mask that includes Player (A20261201-24) |
| 8 | (QA Q1) Is owner rule Q5 (`EffectReceiverBase.cs:72-75`: permanent item modifiers share the receiver source; an item cannot be removed on its own) the intended design? | Decides whether QA-ITEM-05 / -08 are stale tests or a real defect | Yes — record as DEC and have QA rewrite the two cases (A20261201-25) |
| 9 | (QA Q3) Should QA-PLY-05.Mage stay mapped to BUG-107 (file says "FIXED in code"; the weapon now equips)? | The mapping hides a `Time.timeScale = 0` symptom that PASSed before `9f90b230` | No — unmap; re-check after the layer fix (A20261201-27) |

## 5. Design alignment
Game-designer view (same file, S2).

| System | Deviation | Proposal (update GDD / flag code) | Approval item |
|---|---|---|---|
| Abilities v2 — `Recipient` | Owner proposes `Recipient` **only on Delivery** effects. GDD AB-E5 (AS-BUILT) says every effect names a `Recipient`; AB-E18 (CONFIRMED 2026-11-26) says a Payload keeps its `Recipient` so one Delivery can hit the target and act on the caster (life steal). Code unchanged | Update the GDD (proposal is coherent with AB-E15 … AB-E17). See consequences below | A20261201-5 |
| Damage & Health — knockback | Knockback now lives in `NegativeReceiverBase.OnDamaged` (shared hurtbox), direction victim − attacker, skipped on a lethal hit, skipped for enemies (override), magnitude ≈ 0.1 u. `character-system.md` describes knockback only as an animation direction computed as attacker − victim (`:155`), names no owner and no strength; AC `:228`, `:240`. RUNTIME: no push at all (QA-ENT-11) | Update `character-system.md` (Damage Rule, Formulas, Edge Cases, Tuning Knobs, AC); flag code for the two gaps (interface, entity override) via BUG-133 | A20261201-6 |
| Item modifiers — owner rule Q5 | `00cc9e56` (2026-11-28): permanent item modifiers share the receiver as source; no item is removable on its own. QA expectations (QA-ITEM-05 / -08) still assume one source per item | Record as DEC; mirror the rule in `stat-system.md` with A20261201-19; QA rewrites the cases | A20261201-25 |
| Status effects — `StatusType` 21-26 | `RapidFire` 22, `Longshot` 24, `Deadeye` 26, `Bleed` 21, `HuntersMark` 23, `Blind` 25 added (`StatusStatsEffect.cs:33-53`) and in `Status Status Config.asset`; no design doc lists them | Update docs | A20261201-21 |
| Status effects — `Knockback` 17 / `Stun` 19 | Enum comments say "Instant `IMovement.ApplyKnockback`" / "`IMovement.Lock`", but knockback is now a hurtbox side effect and `ApplyKnockback` moved to `IMovement<TCore>` | Note in the same doc update; decide whether ability knockback (Kick-back Trap 3 u) goes through a status or through the hurtbox | A20261201-21 |
| Abilities v2 — `(GDD)` asset folders | `e4c73b45` deleted the `(GDD)` variant folders; GDD AB-K1 table (`abilities-v2-system.md:329-334`), `:289`, `:339` and OQ-10 still cite them. Hawk Eye is now a SelfApply + 2 timed buffs | Update GDD + `class-abilities-archer-mage.md` once the Archer rebuild settles | A20261201-22 |

**Consequences of "Recipient only on Delivery" (A20261201-5), for the owner's decision:**
- What changes: a Payload always acts on `ctx.Target` set by its Delivery. To act on the caster, use a
  `SelfApplyEffect` Delivery (already the pattern for Blessing, Avatar of Light, Hawk Eye). AB-E5 is rewritten,
  AB-E18 is withdrawn, EC-20 (`Recipient = Target` at ability level) and the `DamageEffect` "warns when set to
  Caster" rule disappear, the tuning-knob row `Recipient` (`:416`) moves to Delivery.
- Assets affected today (grep `recipient: 0` = Caster under `Assets/SO/Skill`): only the two Hawk Eye timed-buff
  Payloads use Caster, and they sit under a SelfApply whose Target is the caster anyway — **no behaviour change**.
  Paladin SelfApply Payloads already use Target (AB-E17). Migration cost ≈ re-save of 2 assets + code field move.
- What is lost: **life steal / on-hit self effects** ("damage the target and heal me in the same hit"). AB-E15
  forbids a Delivery inside a Delivery, so after this change no authored data can express it. No current skill
  uses it, but `class-abilities-archer-mage.md` and future items may.
- Options: (a) approve as proposed and record life steal as a new open question (needs an on-hit caster hook
  later); (b) approve, plus a narrow exception "an on-hit SelfApply may sit in `SubEffects`"; (c) keep AB-E18.
- Recommendation (game-designer + producer): **(a)** — simpler data, no live asset breaks, and the lost case is
  not scheduled this phase. We will know it was right if no ability authored before the demo needs a caster-side
  on-hit effect.

## 6. Pending and decision log
Ages are counted to the run date 2026-12-02.

| DEC / item | Question | Age (days) | Status |
|---|---|---|---|
| DEC-001 | Bug status lifecycle: does Fixed need runtime confirmation before Closed? | 54 (raised 2026-10-09, due 2026-10-16) | **> 28 days — decide, cut or accept risk now** (A20261201-3). Today shows why: both "fixed" claims failed at runtime |
| NOTE-20261115-7 (no DEC) | Stats panel key C: restore the toggle (`GameplayUIController.cs:79` still commented at `c6a8addc`) or change the docs | 17 | > 14 days — top of report; proposed as DEC (A20261201-8) |
| NOTE-20261117-4 (no DEC) | Enemy spawns in `EntityMoveState` (`Entity.cs:39-40,47` at `c6a8addc`) and death facing from `AimPoint` — intended? | 15 | > 14 days — top of report; proposed as DEC (A20261201-9) |
| NOTE-20261122-1 (no DEC) | Should the player be despawned on death before Game Over? `PlayerManager.Enable()/Disable()` (`:30-38`) still never called | 10 | > 7 days; proposed as DEC (A20261201-10), feeds S25-07 |
| NOTE-20261123-1 data half (no DEC) | 7 assets with `StatModifier` rows store no `impactType` (load as Recovery): are they all buffs, or re-save? | 9 | > 7 days; proposed as DEC (A20261201-11) |
| 4th Archer skill (new) | Barbed Arrow / Disengage Shot / Mark & Execute | 0 | New; proposed as DEC (A20261201-12) |
| Owner rule Q5 (new, from QA) | Permanent item modifiers share one source; no per-item removal — intended? | 4 (rule committed `00cc9e56`, 2026-11-28) | New; proposed as DEC (A20261201-25) |
| `Takedamage` layer change (new, from QA) | Was `9f90b230` layer 7 → 6 deliberate? | 3 (commit 2026-11-29) | Answer inside the bug-new item (A20261201-24); section 4 Q7 |
| Carried approval items | — | — | None: the previous run was reverted before `/daily-review` |

## 7. Risk register
| Risk | New / accepted / expiring | Impact | Mitigation |
|---|---|---|---|
| **S1: player hurtbox on layer Enemy since `9f90b230` (3 days in `sprint-25`)** — enemies cannot damage the player, Paladin self-hits | New (found by S3) | **High** — combat loop broken in the build; S25-03 (death → Game Over) cannot be verified at runtime until fixed; Saturday playtest would be invalid | Fix first on Wed (≈0.05d, A20261201-24); re-run P0 + P1 before S25-03 is claimed |
| Must items (S25-01 playtest, S25-03 death → Game Over) untouched on day 3; playtest at 32nd carry | Existing, worsening | High — sprint goal fails a 15th time | Wed: layer fix, then S25-03; S25-02 closed by this S3 run (A20261201-4) |
| Claimed fixes that do not work (BUG-133, BUG-132) reach "FIXED" without runtime proof | Confirmed today (both FAIL at RUNTIME) | Medium — false progress, bugs reopen later | Keep OPEN (A20261201-1, -2); decide DEC-001 option A (A20261201-3) |
| QA coverage holes: 9 planned cases have no suite code; P2 deep cases skipped by the change-scan base; runner classified without the latest QA config | New | Medium — fixes like BUG-133 cannot be fully verified; false FAIL / KNOWN counts | Runner fixes A20261201-29 … -32; suite work A20261201-33 |
| Known-issue mappings hiding the regression (QA-ABL-01.Paladin.Utility → BUG-114, QA-PLY-05.Mage → BUG-107) | New | Medium — real FAILs read as KNOWN | Unmap (A20261201-26, -27) |
| Mage and Archer abilities WIP, untested, may be broken | Accepted by owner (no end date) | Medium — two of three classes have no tested skills before the demo | Known-issue mapping with an end condition (A20261201-7) |
| Hit feedback: no knockback at all, hurt facing possibly reversed | Confirmed (RUNTIME no push) | Medium — combat feel; visible on every hit | BUG-133 follow-up 0.1d (A20261201-4, -6) |
| Large mixed commits (`e4c73b45`: 58 files incl. 2 `.cs`; `6079d468` scene change not in the note; `9f90b230` "trap ability" also changed the player prefab layer) | Existing, now caused an S1 | Medium-High — reviews miss side effects | Keep asset commits free of `.cs` (S25-F1 AC); one system per commit; prefab layer changes named in the message |
| Overdue owner decisions (DEC-001 54 d; 4 notes 9–17 d without a DEC) | Expiring | Medium — triage blocks on them | A20261201-3, -8 … -11 |

## 8. Sprint progress
Daily-plan baseline (`sprint-25-daily-plan.md`): Must 0.65d (incl. Sat playtest), Should 0.7d, Feature ≤ 0.75d,
buffer 1.0d. Effort below is a PM estimate from the diffs (no time log exists).

- Burn: **~0.05d done / 2.1d planned** (S25-02 credit pending approval of A20261201-4) · Must: ~0.05d / 0.65d
  (only S25-04 partial, from 2026-11-29) · Should 0 / 0.7d
- Planned for Tue 2026-12-01: S25-03 (0.2d) — **not touched** (`PlayerDeathState.cs` unchanged since `49c58e35`).
- Off-plan work today: ≈0.4d of owner time (BUG-133 ≈0.15d, BUG-132 ≈0.05d, repo cleanup ≈0.2d) ≈ **40 % of the
  day**; plus ≈0.5d Archer kit counted against the S25-F1 cap (0.75d) although F1 depends on S25-01 / S25-02
  first and `e4c73b45` breaks the F1 acceptance criterion (asset commit contains `.cs`). Neither off-plan fix
  passed QA, so the 0.2d produced no closed bug. Pipeline set-up commits and the BUG-096 fix + revert
  (`51d67704` / `48635c65`, net zero) are process, not burn.
- Tasks moved: S25-02 ⬜ → ✅ proposed (S3 run `20261202-1104` completed, no RUNNER_ERROR / SKIPPED) · S25-03 ⬜ → ⬜
  (missed Tue, carry to Wed, now behind the layer fix) · S25-04 🟡 (no change) · S25-F1 ⬜ → 🟡 (Archer kit, AC not
  met) · S25-09 ⬜ (Trap now only in `CombatTest.unity`; blocked behind the layer fix).
- Unplanned work added by S3: NOTE-20261202-5 layer fix ≈0.05d (Must-level, from buffer) — buffer 1.0d →
  ≈0.85d after the BUG-133 follow-up (0.1d).
- Scope check (`/scope-check sprint-25`): baseline 11 items (S25-01 … S25-09, S25-F1, Sat playtest); added 4
  (BUG-133 fix, BUG-132 fix, repo cleanup, daily pipeline); removed 0 → **+36 % by items, ≈+29 % by effort
  (0.6d / 2.1d) — Scope Verdict: FAIL (significant creep)**. Recommendation: Keep the S1 layer fix (discovered
  requirement, not creep) and the BUG-133 follow-up as a 0.1d Should funded from buffer; Defer further Archer
  work until S25-03 lands; Flag the S25-F1 AC breach to the owner (A20261201-4).

## 9. Bug trend
- Open: **34** (S1 **5**: BUG-087, -092, -096, -108, -122) → 35 (S1 6) if A20261201-24 is approved · new inbox
  notes today: **5** (NOTE-20261202-1 … -4 from S1, NOTE-20261202-5 from S3) · fixed claimed: 2 (BUG-133,
  BUG-132) · confirmed by QA: **0 / 2** (both FAIL; BUG-132 half PASS).
- Inbox: 16 open notes; 11 are ≥ 1 day old and triaged below (items -8 … -20); NOTE-20261202-5 is proposed the
  same day as an exception (S1, RUNTIME on 2 of 2 runs, defect present since 2026-11-29, re-read at HEAD:
  `PlayerTest.prefab` `Takedamage` `m_Layer: 6`); the other notes from today are carried except where they attach
  to an existing bug (-1, -2, -7).

## 10. Doc debt
| Doc | Out of date because | Approval item |
|---|---|---|
| `design/gdd/character-system.md` (Damage Rule, Formulas `:155`, AC `:228`, `:240`) | Knockback owner, direction and strength changed (`6079d468`) | A20261201-6 |
| `design/gdd/abilities-v2-system.md` AB-E5, AB-E18, EC-20, `:416` | Owner's Recipient-on-Delivery proposal | A20261201-5 |
| `design/gdd/enemy-spawn-system.md` `:108,205,382` | `EnemyManager` is the spawn driver since `5e4ddb06` | A20261201-18 |
| `design/gdd/stat-system.md` `:108,117` | Names `authoredModifiers`; 0 mentions of `ImpactType` / magnitude; owner rule Q5 (shared item source) not recorded | A20261201-19, A20261201-25 |
| `docs/tech-debt-register.md` TD-006, -014, -025, -032, -040, -044 | Rows read open but the code moved (NOTE-20261201-4) | A20261201-20 |
| `design/balance/status-debuff-stat-combos.md`, `docs/systems/abilities/README.md` | `StatusType` 21-26 undocumented; Knockback / Stun comments stale | A20261201-21 |
| `design/gdd/abilities-v2-system.md` AB-K1 table, OQ-10; `design/gdd/class-abilities-archer-mage.md` | `(GDD)` folders deleted; Archer kit rebuilt | A20261201-22 |
| `production/qa/bug-inbox.md` header (`:3-4`), `sprint-25-daily-plan.md` header (`:5`) | Still name `/weekly-wrapup` as the ID allocator and the retired routines | A20261201-23 |

## 11. Rule / process impact
| Rule change | Code / docs covered | Re-check status |
|---|---|---|
| `.claude/rules/bug-inbox.md`: `/daily-review` is the only BUG-ID allocator; Saturday wrap-up disabled | `bug-inbox.md` header, `.claude/scripts/bug-id.sh` callers, skills that used to allocate | Inbox header stale (A20261201-23). Not testable by QA |
| `.claude/rules/handoff-protocol.md`, `.claude/docs/daily-pipeline-protocol.md`, templates, skills `dev-daily` / `pm-daily` / `daily-review` | Whole daily process; sprint tracker header still lists old routines | A20261201-23. Not testable by QA. First full S0–S4 run: S3 exposed three runner gaps (stale QA config, change-scan base, unquoted path) — A20261201-29 … -31 |
| Stage completion rule ("finish before next", `35d91fb1`, 2026-12-02) | `pm-daily` skill, protocol §4 | Applied in this run |

## 12. Milestone / demo readiness
- `production/demo-checklist.md`: **0 / 12** open items ready · moved today: none closed.
  - Item 1 (death → Game Over → restart): **regressed in practice** — with the player hurtbox on layer Enemy,
    enemies cannot kill the player, so the demo loop cannot reach death at all (A20261201-24); S25-03 still
    not started.
  - Item 3 (Player build): not run; BUG-126 code half resolved (A20261201-15).
  - Item 5 (Abilities v2, Paladin smoke): Paladin ability cases fail in the S3 run, but by cascade from the
    layer regression (group A2), not by an ability defect — re-check after the fix.
  - Item 10 (Play Mode checks): BUG-107 mapping questioned by QA (A20261201-27).

## 13. QA results (filled in S4)
- Run: `20261202-1104` (P0 + P1, seed 20261031, HEAD `c6a8addc`) · runner: **PASS 190 / FAIL 26 / KNOWN 10 /
  SKIP 11 / OBS 4**; after S3c re-applied the merged config (`67764a5d`) and the static-baseline fix (`723ef9a6`):
  **PASS 190 / FAIL 22 / KNOWN 14 / SKIP 11 / OBS 4**. EditMode: 101 pass. New FAIL vs `20261202-0855`: 0 (but
  the 0855 history was never triaged, so NOTE-20261202-5 is new to the inbox). Evidence tier: RUNTIME.
- QA status: PARTIAL — the run completed; classified first without S3a config; 9 planned cases have no suite
  code; 17 P2 cases not selected (change-scan base). S25-02 can be credited.
- Fixes verified: **0 / 2** (BUG-133 FAIL; BUG-132 FAIL, visible-item half PASS). BUG-117 survival PASS.
- QA commits on `qa/weekly-automation` (pushed): `67764a5d` (S3a cases + system state), `9646141c` (run merge),
  `723ef9a6` (S3c: catalog stale marks, static baseline +11).

**Fix verification**

| Bug / note | Case | Result | Evidence |
|---|---|---|---|
| BUG-133 knockback — enemy (NOTE-20261202-1) | QA-ENT-11 | **FAIL** — no push (enemy within 0.05 u) | RUNTIME |
| BUG-133 — direction | QA-ENT-18 | NOT RUN — planned, no suite code | — |
| BUG-133 — player | QA-VIT-17 | NOT RUN — no suite code; player cannot be hit (group A) | — |
| BUG-133 — hurt facing | MAN-CMB-10 | NOT RUN — manual, no playtest | — |
| BUG-132 — no nameless drop (NOTE-20261202-2) | QA-ITEM-02, unit `CommittedDropTables_…`, QA-STATIC-09 | **PASS** | RUNTIME |
| BUG-132 — drop table clean | QA-STATIC-02, QA-STATIC-10 | **FAIL** — dead tier-50 row, 50 % of rolls drop nothing | RUNTIME (Edit Mode static) |
| BUG-132 — drop ratio / spawn-frame NRE | QA-ITEM-13, QA-ITEM-14 | NOT RUN — no suite code | — |
| BUG-117 survival | QA-VIT, QA-STAT, QA-ITEM-07, QA-ENT-14 | **PASS** | RUNTIME |
| BUG-120 null-effect | QA-ITEM-10 | NOT RUN — P2 not selected | — |

**Root-cause groups (26 runner FAILs)**

| Group | Cases | Count | Action |
|---|---|---|---|
| A. Player hurtbox on layer Enemy (`9f90b230`) | QA-ENT-08 × 10, QA-STATIC-08 | 11 FAIL | NOTE-20261202-5 → A20261201-24 |
| A2. Same cause — Paladin self-hit, stuck in `PlayerDeathState` chain, dead player carries into next class | QA-CMB-02 / -03.Paladin, QA-ABL-01.Paladin.Primary / .Secondary / .Ultimate, QA-PLY-03 / -05.Archer | 7 FAIL | In the same note; re-check after the fix |
| A3. Same cascade hidden by KNOWN | QA-ABL-01.Paladin.Utility (BUG-114), QA-PLY-05.Mage (BUG-107) | 2 KNOWN | Unmap (A20261201-26, -27) |
| A4. Same cascade, SKIP | QA-ABL-02.Paladin.* | 4 SKIP | Re-run after the fix |
| B. Stale test vs owner rule Q5 | QA-ITEM-05, QA-ITEM-08 | 2 FAIL | Decision A20261201-25, then suite rewrite (A20261201-33) |
| C. Stale static baseline | QA-STATIC-03, QA-STATIC-09 | 2 FAIL → KNOWN | Fixed by QA in `723ef9a6` (QA domain, no approval needed) |
| D. BUG-132 residual | QA-STATIC-02, QA-STATIC-10 | 2 FAIL | A20261201-2 |
| E. Owner-accepted WIP (Archer / Mage) | QA-ABL-01.Archer.Secondary, QA-STATIC-12 (+ 7 SKIP, 4 OBS) | 2 FAIL → KNOWN | A20261201-7 (applied by S3a config) |
| F. Known open bugs, correct mapping | QA-PLY-06 × 3 (BUG-130), QA-CMB-04.Archer (BUG-095), QA-CMB-04.Mage (BUG-127), QA-CMB-05 × 2 (BUG-103), QA-STATIC-01 (BUG-128) | 8 KNOWN | No change |

The two "flaky" cases (QA-ABL-01.Paladin.Primary / .Secondary, `FPPFF`) are not flaky: they fail on every run
since `9f90b230` (group A2).

- QA questions back to GD/PM: (1) owner rule Q5 intended? → section 4 Q8, A20261201-25; (2) `Takedamage` layer
  change deliberate? → section 4 Q7, A20261201-24; (3) QA-PLY-05.Mage → BUG-107 mapping? → section 4 Q9,
  A20261201-27.
- Runner recommendations taken into the approval list: merge `origin/qa/weekly-automation` before classifying
  (A20261201-29), quote `-Project` (A20261201-30), change-scan base (A20261201-31), flaky detection
  (A20261201-32), suite work for the 9 planned cases (A20261201-33).

## 14. Suggested priorities for the next working day
1. **NOTE-20261202-5 layer fix (≈0.05d, S1):** `PlayerTest.prefab` › `Takedamage` back to layer Player (7);
   check the Trap mask separately. Nothing else on the player side can be verified until this lands.
2. S25-03 death → Game Over (BUG-122 remainder, BUG-086, BUG-065) — Tuesday's Must item, S1, BUG-065 at 20th
   carry; only verifiable once item 1 is in.
3. BUG-133 follow-up (≈0.1d): `MovementBase<TCore> : …, IMovement<TCore>`, `base.OnDamaged(...)` in
   `EntityNegativeReciver`, a real knockback strength.
4. Answer A20261201-3 (DEC-001, 54 days) and the four overdue Needs-owner notes in `/daily-review`.
5. BUG-132: remove the tier-50 row from `Depot Item 1.asset` or bind a real item (≈0.02d, Editor).
6. Re-run QA P0 + P1 after items 1–3 (expect groups A–A4 to clear); Saturday playtest prep for S25-01.

## 15. Approval list
| ID | Type | Proposed action | Evidence | Default if not approved | Age (days) |
|---|---|---|---|---|---|
| A20261201-24 | bug-new | **TOP PRIORITY.** NOTE-20261202-5 → **Confirmed, S1**: allocate a BUG for "player hurtbox `Takedamage` on layer Enemy (6) since `9f90b230` — enemies cannot damage the player, Paladin self-hits and stays in the `PlayerDeathState` chain". Fix direction: set `PlayerTest.prefab` › `Takedamage` `m_Layer` back to 7 (Player); if the change was meant for the trap test (BUG-136), fix the Trap mask instead. Re-run P0 + P1 (expect groups A–A4 to clear). If the owner says the change was deliberate (section 4 Q7), reject and open a DEC for the new mask plan | STATIC at `c6a8addc`: `Assets/Prefab/Player/PlayerTest.prefab` `Takedamage` `m_Layer: 6`; `TagManager.asset` 6 = Enemy, 7 = Player; `git show 9f90b230` (28 lines in the prefab). RUNTIME: QA-ENT-08 × 10 + QA-STATIC-08 FAIL (11), QA-CMB-02 / -03.Paladin, QA-ABL-01.Paladin.×3, QA-PLY-03 / -05.Archer FAIL (7); 2 of 2 `sprint-25` runs; all PASS in `20261127-0228` | Carry; note stays open and stays the first line of the next digest | 0 |
| A20261201-1 | bug-status | BUG-133: keep **OPEN** (do not mark FIXED); append NOTE-20261202-1 and the RUNTIME result: fix `6079d468` is not effective — enemy not pushed at all; no `IMovement<TCore>` implementer, entity override skips `base.OnDamaged`, push magnitude ≈ 0.1 u; fix direction `MovementBase<TCore> : CoreComponentBase<TCore>, IMovement<TCore>` + `base.OnDamaged(...)` + a strength value. Player side and direction NOT RUN (no suite code) | RUNTIME: QA-ENT-11 FAIL (enemy within 0.05 u), run `20261202-1104`. STATIC: `NegativeReceiverBase.cs:14,23,52`; `MovementBase.cs:9,51,100-105`; `EntityNegativeReciver.cs:17-22`; `IMovement.cs:26-29`; COMPILED `c6a8addc` | Carry; bug file unchanged | 0 |
| A20261201-2 | bug-status | BUG-132: keep **OPEN**; append NOTE-20261202-2 and the RUNTIME result: nameless / invisible drop resolved (`Test.asset` deleted, `e4c73b45`), but `Depot Item 1.asset` keeps the dangling tier-50 row (≈50 % empty rolls); close after the row is removed or rebound | RUNTIME: QA-ITEM-02 + unit `CommittedDropTables_…` + QA-STATIC-09 PASS; QA-STATIC-02, QA-STATIC-10 FAIL. STATIC: `Depot Item 1.asset:18-19,23-24` | Carry; bug file unchanged | 0 |
| A20261201-3 | decision | DEC-001 (54 days, > 28): decide now. Recommended **option A** — Fixed → Closed only after a QA or playtest PASS; the daily S3 fix-verification table makes it cheap. Otherwise record as accepted risk | `decision-log.md` DEC-001; today both "fixed" claims failed at RUNTIME (section 13) | Recorded as **accepted risk** in the next review (past 28 days — cannot carry again) | 0 |
| A20261201-4 | plan | Update `sprint-25-daily-plan.md`: add **S25-11 NOTE-20261202-5 layer fix 0.05d (Must, from buffer) as Wed first task**; then S25-03 (missed Tue); mark **S25-02 done** (S3 run `20261202-1104` completed, no RUNNER_ERROR / SKIPPED); S25-F1 🟡 with AC breach noted (`e4c73b45` mixes `.cs` and assets); log off-plan BUG-133 / BUG-132 / repo cleanup (≈0.4d, neither fix passed QA); add **S25-10 BUG-133 follow-up 0.1d (Should, from buffer)**; verdict SLIPPED | Section 8; `git log d53dda96..9a0760c8`; `04-qa-report.md` run facts | Carry; plan unchanged (S25-02 stays open) | 0 |
| A20261201-5 | gdd | Abilities v2: adopt "`Recipient` only on Delivery" — rewrite AB-E5, withdraw AB-E18, drop EC-20 and the DamageEffect Caster warning, move the `Recipient` tuning row to Delivery; add open question "life steal / on-hit caster effect" (option a, section 5) | `abilities-v2-system.md:171,184,197,378,416`; asset grep `recipient: 0` (2 Payloads, both under SelfApply) | Carry; GDD keeps AB-E5 / AB-E18 | 0 |
| A20261201-6 | gdd | `character-system.md` Damage & Health: knockback is owned by the shared hurtbox (`NegativeReceiverBase.OnDamaged`), push = victim − attacker, none on a lethal hit, applies to player and enemies; separate the hurt-animation facing (toward attacker, `:155`) from the push direction; add a hit-knockback strength / duration tuning knob; update AC `:228`, `:240`. Pending owner answers to section 4 Q2–Q3 | `6079d468`; `CharacterInputBase.cs:44`; `character-system.md:84,108,132,155,228,240`; RUNTIME QA-ENT-11 (no push) | Carry; GDD unchanged | 0 |
| A20261201-7 | qa-known-issue | Mage and Archer abilities: map as owner-accepted WIP (do not report) until the owner marks the rework done; include NOTE-20261202-3 (Hawk Eye `Effects: []`, no Piercing Shot ability asset). Basic attacks of Archer / Mage stay in scope. (Staged by S3a in `67764a5d`; approval makes it official) | `01-dev-report.md` §7; `Hawk Eye.asset:23`; `04` group E (QA-ABL-01.Archer.Secondary, QA-STATIC-12) | Carry; S3a entries stay as staged | 0 |
| A20261201-8 | decision | New DEC from NOTE-20261115-7 (17 d): stats panel key C — restore `GameplayUIController.cs:79` toggle or change `CLAUDE.md` › Input and UI docs. Triage outcome: Needs owner | `GameplayUIController.cs:79` (still commented at `c6a8addc`) | Carry (moves to top of report as > 14 days) | 0 |
| A20261201-9 | decision | New DEC from NOTE-20261117-4 (15 d): enemy spawns in `EntityMoveState`; death facing from `AimPoint` — confirm intended (then QA-ENT-09 expectation becomes Move) or flag code. Triage outcome: Needs owner | `Entity.cs:39-40,47` at `c6a8addc`; report `20261117-1620` | Carry (moves to top of report as > 14 days) | 0 |
| A20261201-10 | decision | New DEC from NOTE-20261122-1 (10 d): despawn the player on `ON_PLAYER_DEATH` before Game Over? `Enable()` / `Disable()` are never called; comment `:40` stale. Answer feeds S25-07 (BUG-087 note). Triage outcome: Needs owner | `PlayerManager.cs:30-40,54-57` at `c6a8addc` | Carry | 0 |
| A20261201-11 | decision | NOTE-20261123-1: triage code half **Resolved in week** (`83800891`, `[SerializeField] impactType`); new DEC for the data half — 7 assets store no `impactType` and load as Recovery: 3 item effects (`New Recovery Effect Definition`, `New Stat Modifier Effect Definition`, `… - Copy`), Avatar of Light `Gain For Time Effect` and `Recovery Stat Effect`, Blessing `Paladin Recovery Reduction Stats Effect`, `SnS_Stat.asset` — confirm buff or re-save | grep `targetStatType` (12 assets) vs `impactType` (5) under `Assets/SO` at `c6a8addc` | Carry | 0 |
| A20261201-12 | decision | New DEC: 4th Archer skill — Barbed Arrow, Disengage Shot or Mark & Execute | `01-dev-report.md` §9; `class-abilities-archer-mage.md` | Carry | 0 |
| A20261201-13 | bug-status | NOTE-20261128-2 → **Duplicate** of BUG-092 / BUG-118: append evidence (`perTime` / `timeCount` serialized, no `NotImplementedException` at HEAD). BUG-092 stays PARTIAL until a runtime tick check; BUG-118 stays Open, deferred post-demo (owner 2026-11-17) | `RecoveryReductionPerTimeForDuration.cs:6,8`; grep `NotImplementedException` 0 hits | Carry; note stays open | 0 |
| A20261201-14 | bug-status | NOTE-20261128-3 → **Duplicate** of BUG-100: append evidence (per-status modifier source, B6 registry). Keep OPEN until QA checks two overlapping timed buffs + an item buff | `EffectReceiverBase.cs` unchanged since `9f90b230`; AB-E22 | Carry; note stays open | 0 |
| A20261201-15 | bug-status | NOTE-20261128-4 → **Resolved in week** (code half): `Assets/TextMesh Pro/` has no `Examples & Extras` at `c6a8addc` (`070bc0a5`). BUG-126 → FIXED (STATIC); the Player build check stays on the demo checklist | `ls "Assets/TextMesh Pro"` at `c6a8addc` | Carry; BUG-126 status unchanged | 0 |
| A20261201-16 | bug-status | NOTE-20261201-3 → **Duplicate** of BUG-136: append — mask half fixed `9f90b230` (STATIC); the same commit moved the player hurtbox layer (A20261201-24), so the trap mask must be re-checked after that fix; scene-placed instance removed from `MainGamePlay.unity` (`6079d468`) but `CombatTest.unity` still places `Trap.prefab`, and `Trap.cs:28` writes `_context.Target` with no null check. Keep OPEN; S25-09 runtime check | `Trap.cs:23-29` at `c6a8addc`; grep guid `53e07ce6` → `CombatTest.unity` only; `git show 9f90b230 --stat` | Carry; note stays open | 0 |
| A20261201-17 | bug-status | NOTE-20261201-5 → **Duplicate** of BUG-130: append — at `c6a8addc` `PlayerDashState.Exit()` still does not call `InvicisibleHurtbox(false)`, `negativeReceiver` unchecked (`:28` → `:34`, `:39`), 4 unguarded `Debug.Log` per dash. Keep OPEN | `PlayerDashState.cs:23-25,28,32-40,56-61`; RUNTIME QA-PLY-06 × 3 KNOWN BUG-130 (dash moved 0) | Carry; note stays open | 0 |
| A20261201-18 | doc | NOTE-20261201-1 → **Not a bug (doc drift)**: doc update of `enemy-spawn-system.md` — `EnemyManager` drives `SpawnRoom` / `SpawnBoss` (BUG-ES-2 row, "unchanged since 2026-07-09") | `EnemyManager.cs:14,51-60`; `enemy-spawn-system.md:108,205,382` | Carry; doc unchanged | 0 |
| A20261201-19 | doc | NOTE-20261201-2 → **Not a bug (doc drift)**: `stat-system.md` — `authoredModifiers` → `statsModifiers`; add `ImpactType` / magnitude rule (mirror AB-E12); add owner rule Q5 if A20261201-25 is approved | `stat-system.md:108,117`; 0 `ImpactType` mentions | Carry; doc unchanged | 0 |
| A20261201-20 | doc | NOTE-20261201-4 → **Not a bug (doc drift)**: re-verify and close / re-scope TD-006, TD-014, TD-025, TD-032, TD-040, TD-044 in `docs/tech-debt-register.md` | NOTE-20261201-4 evidence | Carry; register unchanged | 0 |
| A20261201-21 | doc | Document `StatusType` 21-26 (RapidFire, Longshot, Deadeye, Bleed, HuntersMark, Blind) with their stats in `design/balance/status-debuff-stat-combos.md` and `docs/systems/abilities/README.md`; note that `Knockback` 17 / `Stun` 19 comments no longer match `IMovement` | `StatusStatsEffect.cs:33-53`; `Status Status Config.asset` | Carry; docs unchanged | 0 |
| A20261201-22 | doc | Abilities v2 AB-K1 table (`:329-334`), `:289`, `:339`, OQ-10 and `class-abilities-archer-mage.md`: remove `(GDD)` folder references, describe the rebuilt Hawk Eye (SelfApply + 2 timed buffs) and Piercing Shot — after the Archer rebuild settles | `git ls-tree HEAD Assets/SO/Skill/{Archer,Mage}/Ability/` (no `(GDD)` folders) | Carry; docs unchanged | 0 |
| A20261201-23 | doc | Update `production/qa/bug-inbox.md` header (`:3-4`: `/weekly-wrapup` allocates) and `sprint-25-daily-plan.md` header (`:5`: retired routines) to the 2026-12-01 pipeline | `.claude/rules/bug-inbox.md`; `daily-pipeline-protocol.md` | Carry; headers unchanged | 0 |
| A20261201-25 | decision | New DEC from QA question 1: confirm owner rule Q5 — permanent item modifiers share the receiver as source and no item can be removed on its own — as intended design. Recommended **yes**: record the DEC, mirror in `stat-system.md` (with A20261201-19), and QA rewrites QA-ITEM-05 / -08 in the suite (A20261201-33). If **no**: QA writes an inbox note (defect) instead | `00cc9e56` (2026-11-28); `EffectReceiverBase.cs:72-75`; RUNTIME QA-ITEM-05 (0 new sources per item), QA-ITEM-08 (stack +8, no per-pickup removal) FAIL; `04` group B | Carry; QA-ITEM-05 / -08 stay FAIL with the catalog "stale" mark | 0 |
| A20261201-26 | qa-known-issue | Unmap QA-ABL-01.Paladin.Utility from BUG-114 while NOTE-20261202-5 stands — it never casts ("entered PlayerSkillWeaponState: False", player dead); re-map only if it still fails the BUG-114 way after the layer fix | `04` group A3, §8; run `20261202-1104` results | Carry; mapping kept (case reads KNOWN) | 0 |
| A20261201-27 | qa-known-issue | Unmap QA-PLY-05.Mage from BUG-107 (QA question 3): BUG-107 is "FIXED in code", the weapon now equips; the current symptom (`Time.timeScale = 0` after Confirm) PASSed in `20261127-0228` and is likely the group A cascade — re-check after the layer fix, new note if it remains | `04` group A3, §8; BUG-107 Status line | Carry; mapping kept (case reads KNOWN) | 0 |
| A20261201-28 | qa-known-issue | When BUG-132's status changes, remove its known-issue entries for unit `CommittedDropTables_…` and QA-STATIC-09 `Comsuable/Test` (both now PASS / no finding). Keep QA-ENT-11 → BUG-133 (relax the drift check once a push exists; QA-ENT-18 judges direction) and QA-ITEM-10 → BUG-120 (remove after first PASS) | `04` §8; RUNTIME results above | Carry; mappings unchanged | 0 |
| A20261201-29 | other | QA tooling (owner / QA): the runner (or `pm-daily` S3b) merges `origin/qa/weekly-automation` into the owner folder's `qa/weekly-automation` **before** the run, so S3a's config (known issues, baseline) is applied and the push is not rejected | `04` Run facts: run classified without `67764a5d`; first push non-fast-forward; 4 FAIL → KNOWN only after manual re-classification | Carry; S3c keeps re-classifying by hand | 0 |
| A20261201-30 | other | QA tooling (owner): quote the `-Project` path when the orchestrator calls `run-weekly.ps1` (first attempt received `D:ForkGame-RPG`, exit 2) | `04` Run facts, first attempt 11:04:39 | Carry; first attempt may fail again (no side effects) | 0 |
| A20261201-31 | other | QA tooling (owner / QA): base the change-scan deep-P2 selection on the last run of the **previous** hand-off build (or pass `-Deep <systems>` from `03-handoff-to-qa.md` when it lists code changes), so hand-off systems get their P2 cases | `04` Run facts: scan `e169724c..c6a8addc` saw docs / QA only; 17 P2 cases NOT RUN (incl. QA-ITEM-10, QA-ABL-03 × 12) | Carry; hand-off systems may miss P2 again | 0 |
| A20261201-32 | other | QA tooling (QA): flaky detection — a case that fails on every run since a known commit is reported as a regression, not flaky | `04` §1: QA-ABL-01.Paladin.Primary / .Secondary flagged `FPPFF` but deterministic since `9f90b230` | Carry; regressions may read as flaky | 0 |
| A20261201-33 | other | Suite work in `Assets/QA` (owner session, QA cannot edit it): implement the 9 planned cases — **QA-ENT-18 and QA-VIT-17 first** (BUG-133), then QA-VIT-18 / -19, QA-ENT-19, QA-ITEM-13 / -14, QA-STATIC-14 / -15; make QA-ENT-11 log the measured drift; rewrite QA-ITEM-05 / -08 after A20261201-25. Estimate: 0.5d / **1.0d expected** / 1.5d, confidence Medium (patterns exist in the suite). Recommended funding this sprint: only QA-ENT-18 + QA-VIT-17 (≈0.25d, buffer) after the BUG-133 follow-up; the rest next sprint | `04` §6 coverage gaps, §9 rec. 5 | Carry; the 9 cases stay NOT RUN | 0 |
<!-- Types: bug-new · bug-status · decision · doc · gdd · plan · qa-known-issue · rule · other.
     Carried items keep their original ID and show their age. -->

Totals: 33 items — bug-new 1 · bug-status 7 · decision 7 · plan 1 · gdd 2 · qa-known-issue 4 · doc 6 · other 5.
A20261201-24 is listed first because it is the only S1 regression; IDs keep their order of creation.

Not proposed today (notes from 2026-12-02, < 1 day old, carried to the next triage): NOTE-20261202-2 second half
(`ItemController.effects` never serialized → NRE in `Interact()` before `SetDataItem()`, `ItemController.cs:9,37`;
QA-ITEM-14 NOT RUN), NOTE-20261202-3 (covered by A20261201-7 meanwhile), NOTE-20261202-4 (Trap removal — section 4
Q1; capture scenes, relates to BUG-128).
