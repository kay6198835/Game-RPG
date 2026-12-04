# Sprint 25 — Daily Plan & Progress Tracker

> **Sprint**: 2026-11-30 (Mon) -> 2026-12-04 (Fri) · playtest Sat 2026-12-05
> **Companion to**: `sprint-25.md` — day-by-day breakdown + live tracker
> **Pipeline (since 2026-12-01): owner evening /dev-daily · 02:00 /pm-daily (Dev → GD/PM → QA → GD/PM) · morning /daily-review (approvals, bug IDs, plan changes)**
> **Opened**: 2026-11-29 (kickoff, autonomous). Branch `sprint-25` from `sprint-24` tip (`9f90b230`).
> Sprint 24 closed SLIPPED (Must 0.15d / 0.95d, velocity 0.04, ≈3.5d off-plan output, playtest
> done: no). See `sprint-25.md` › Sprint 24 Closure.

---

## Status Verdict

**SLIPPED (day 5, 2026-12-04 — `/daily-review` of report 2026-12-03).** Last sprint day. Must: S25-03 🟡 (death
re-entry fixed in `071a405f`, BUG-086 / BUG-122 FIXED (STATIC); DEC-004 despawn not wired, BUG-065 slide and
BUG-087 restart without evidence). S25-F1 ✅ but over cap (≈1.1d / 0.75d: Mage, Archer, Paladin kits). New S2
BUG-139 (dash `:78` skips `CanDash`). QA `20261204-0227` PARTIAL (night hang after SYSTEMS, NOTE-20261203-6).
Scope check FAIL (+40 % items, ≈+52 % effort). Evidence: COMPILED + STATIC + partial RUNTIME (STATIC / SYSTEMS).

*Previous verdict:* **SLIPPED (day 4, 2026-12-03 — `/daily-review` of report 2026-12-02).** Must: S25-11 ✅ (BUG-137 Closed,
RUNTIME), S25-04 ✅ (BUG-130 Closed, RUNTIME `20261203-1200`); S25-03 still untouched (Thu first). Off-plan
Wed ≈0.3d (stat rename / E-4 / migration); scope check FAIL +33 %. Thu: owner decisions of 2026-12-02
implemented (`3cbb1ebb`) and QA cases written (`5d9058f7`) — both off-plan, approved in review.

*Previous verdict:* **SLIPPED (day 3, 2026-12-02 — `/daily-review` of report 2026-12-01).** S25-02 done (QA run
`20261202-1104` completed). New S1 regression BUG-137 (player hurtbox on layer Enemy since `9f90b230`) is
Wednesday's first task (S25-11). Tuesday's S25-03 not touched. Both claimed fixes of 2026-12-01 (BUG-133,
BUG-132) failed at runtime. ≈0.4d off-plan on Tue (BUG-133, BUG-132, repo cleanup). Evidence: RUNTIME +
COMPILED + STATIC.

## Burn Summary

| Bucket | Est. | Done | Remaining |
|--------|------|------|-----------|
| Must Have (incl. Sat playtest 0.1d, + S25-11 0.05d) | 0.7d | ~0.35d (S25-02 ✅, S25-11 ✅, S25-04 ✅) | ~0.35d (S25-03, playtest) |
| Should Have (+ S25-10, S25-12, S25-13) | 1.15d | ~0.3d (S25-10 🟡 wiring, S25-13 ✅ ITEM rewrite + dash cases) | ~0.85d |
| Feature story S25-F1 (capped) | 0.75d | ≈1.1d (Mage / Archer / Paladin kits, `e6177483`, `a68c0873`, `f9b5ad78`, `b99ac826`) — over cap, stopped (owner Q6 = A) | 0 |
| Off-plan | — | ≈1.0d (Tue ≈0.4d BUG-133 / BUG-132 / cleanup; Wed ≈0.3d stat rename; Thu ≈0.32d `3cbb1ebb`, `071a405f`, art) | — |
| Buffer | 1.0d | 0.5d used by S25-10 / -11 / -12 / -13 + off-plan | ~0.1d |

---

## Task Estimates

| ID | Task | Est. | Priority | Carries |
|----|------|------|----------|---------|
| S25-01 | Weekly playtest from `tests/smoke/critical-paths.md` | 0.1d | Must | **32nd** |
| S25-02 | Automated QA rerun (Editor closed) — ✅ run `20261202-1104` | 0.05d | Must | new |
| S25-03 | BUG-122 remainder + BUG-086 + BUG-065 (death → Game Over) | 0.2d | Must | 4th / 11th / **20th** |
| S25-04 | BUG-130 dash soft lock | 0.2d | Must | 2nd |
| — | Saturday playtest | 0.1d | Must | — |
| S25-05 | BUG-127 Archer + Mage bolt data | 0.05d | Should | 3rd |
| S25-06 | BUG-104 / 103 / 102 / 068 one-liners | 0.15d | Should | 7th–10th |
| S25-07 | BUG-087 death / restart design note | 0.3d | Should | **10th** |
| S25-08 | BUG-096 remainder (doors without spawn marker) | 0.15d | Should | **10th** |
| S25-09 | BUG-136 trap runtime check | 0.05d | Should | new |
| S25-F1 | Ability animation / trap / spawn-effect work, own commits (capped) | ≤0.75d | Feature | — |
| S25-10 | BUG-133 follow-up: `MovementBase<TCore>` implements `IMovement<TCore>`, entity override calls `base.OnDamaged`, push 0.3 u / 0.1 s, bosses immune | 0.1d | Should | new (buffer) |
| S25-11 | BUG-137 set `PlayerTest.prefab` › `Takedamage` layer back to 7 (Player), re-check Trap mask, QA P0 + P1 rerun | 0.05d | Must | new (buffer) |
| S25-12 | Check `impactType` on 7 stat-effect assets (re-save), review `Gain For Time Effect` +100000 and the two zero-value Paladin effects (DEC-005) | 0.1d | Should | new (buffer) |
| S25-13 | QA suite (`Assets/QA`): implement QA-ENT-18 + QA-VIT-17 (knockback); rewrite QA-ITEM-05 / -08 per DEC-006 | 0.25d | Should | new (buffer) |

---

## Day-by-Day Plan

### Mon 2026-11-30 — Play first, then measure
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-01 Weekly playtest from `tests/smoke/critical-paths.md` (or sign accepted risk) | 0.1d | ⬜ (missed Mon, carried) | playtest done: no; 32nd carry |
| S25-02 Automated QA rerun with the Editor closed | 0.05d | ✅ (Wed, run `20261202-1104`) | B6 registry, `EffectReceiverBase`, trap rewrite all untested since `20261127-0228` |

### Tue 2026-12-01 — Death → Game Over
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-03 BUG-122 remainder + BUG-086 + BUG-065 | 0.2d | ⬜ (not touched Tue, moved to Wed) | S1; BUG-065 at 20th carry; damage chain works again |

### Wed 2026-12-02 — Layer fix, death → Game Over, dash
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-11 BUG-137 hurtbox layer back to 7 | 0.05d | ✅ (`f03a5d09`; Closed 2026-12-03, QA-ENT-08 × 10) | S1 regression: no enemy can damage the player; blocks runtime checks of S25-03 |
| S25-03 BUG-122 remainder + BUG-086 + BUG-065 (+ DEC-004 despawn on death) | 0.2d | ⬜ (from Tue) | Must; needs S25-11 first |
| S25-04 BUG-130 dash soft lock | 0.2d | ✅ (Closed 2026-12-03, QA-PLY-06 × 3 run `20261203-1200`; no max-duration guard — owner rejected A20261202-26) | *was 🟡 (`1afb6586`)* | QA-PLY-06 still FAILs for 3 classes after `b0cfe539`; `Exit()` hurtbox / null check / logs open (BUG-130 2026-12-02 section) |
| S25-10 BUG-133 follow-up | 0.1d | 🟡 wiring done (`f03a5d09`, QA-ENT-11 0.08 u); strength / boss immunity → stat balance pass (owner Q7) | Claimed fix not effective at runtime (QA-ENT-11) |
| S25-09 BUG-136 trap runtime check | 0.05d | ⬜ | Mask test fixed in `9f90b230`; one Play Mode pass confirms it |

### Thu 2026-12-03 — Owner feature + restart design
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-03 BUG-122 remainder + BUG-086 + BUG-065 | 0.2d | 🟡 (`071a405f`: death states emit once, no re-entry — BUG-086 / BUG-122 FIXED (STATIC); DEC-004 despawn and BUG-065 left) | Must, untouched for 3 days |
| S25-F1 Ability animation / trap / spawn-effect work, own commits | ≤0.75d | ✅ over cap (≈1.1d): Mage, Archer, Paladin kits; DEC-007 closed (Piercing Shot on key 4); Hawk Eye per-direction sheets and Volley direction check → Sprint 26 (owner Q6 = A) | Declared feature; only after the Must items above |
| S25-07 BUG-087 design note | 0.3d | ⬜ | Death reaches Game Over after S25-03; restart path undefined for 10 sprints |

### Fri 2026-12-04 — Cleanup + buffer

> Friday scope decided by the owner 2026-12-04 (02 §4 Q4 = A): **only the first three rows**. Every other row
> moves to Sprint 26 (✂️ below).

| Task | Est. | Status | Why now |
|------|------|--------|---------|
| BUG-139 add `CanDash` at `PlayerBasicState.cs:78` (DEC-008 R3 amended, option B) | 0.02d | ⬜ | S2: DEC-013 dash rules have no effect in play |
| S25-03 remainder: DEC-004 despawn on `ON_PLAYER_DEATH` (`PlayerManager.Enable()` has no caller), BUG-065 slide check | 0.1d | ⬜ | Must, 20th carry for BUG-065 |
| Attended QA run (Editor closed, screen unlocked, QA-branch runner, `-Deep PLY,VIT,ABL,ENT,ITEM -NoSprintMerge`) after the two rows above (A20261203-25, owner Q7 = B) | 0.1d | ⬜ | 9 claimed fixes NOT RUN; DEC-001 closures need RUNTIME |
| S25-08 BUG-096 remainder | 0.15d | ✂️ → Sprint 26 (BUG-096 FIXED (STATIC); only the QA-MAP-11 manual door walk left) | S1 soft lock in marker-less rooms |
| S25-05 BUG-127 | 0.05d | ✂️ → Sprint 26 | Ranged basic attack barely reaches |
| S25-06 One-liners | 0.15d | ✂️ → Sprint 26 | Carried 7–10 weeks |
| S25-12 `impactType` asset check | 0.1d | ✂️ → Sprint 26 | DEC-005 |
| S25-13 QA suite knockback cases + ITEM-05 / -08 rewrite | 0.25d | ✂️ → Sprint 26 (knockback cases left); ITEM-05 / -08 rewritten, QA-ITEM-14 (BUG-100), QA-PLY-07 / -09 / -10 added (`5d9058f7`); knockback cases QA-ENT-18 / QA-VIT-17 left | BUG-133 has no player-side runtime check; DEC-006 |
| Buffer | 1d | — | Off-plan work |

### Sat 2026-12-05 — Weekly playtest
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| Weekly playtest (`tests/smoke/critical-paths.md` + `playtest-sheet.sh` sheet; Fri QA run as input) | 0.1d | ⬜ | Reserved every week |

---

## Risks (live)

- Playtest at 32nd carry — owner decision: record one sheet or sign accepted risk.
- No runtime evidence for code after `075711d9` (B6 status registry `00cc9e56`, `EffectReceiverBase`
  `4067c1a1`, `Trap.cs` `9f90b230`) — S25-02 Monday.
- Automated runner SKIPS while the Unity Editor is open (2026-11-28) — close it before the run.
- Large mixed asset + code commits — keep S25-F1 asset commits free of `.cs` (breached by `e4c73b45`, 2026-12-01).
- Needs-owner notes resolved 2026-12-02 (DEC-002 … DEC-006). Open decision: DEC-007 (4th Archer skill).
- ~~Mage / Archer abilities are owner-accepted WIP~~ — hold ended 2026-12-04 (A20261203-22): QA reports all classes.
- Night QA runs hang after SYSTEMS (NOTE-20261203-6, 3 nights of 3); runtime evidence comes from attended runs until fixed. DEC-016 = B: merge the QA branch into the owner branch before each run.
- `gh` unavailable — draft PR not opened.

---

## Daily Log

_(appended by `/daily-standup`)_

### 2026-12-01 (Tue) — standup
- No Monday standup run recorded in `routine-log.md` for 2026-11-30; this entry covers Mon + Tue.
- Sync: merged owner branch `origin/feature/fix-bug-sprint-25` (local branch, 1 commit `1afb6586`)
  into `sprint-25` → `f1c57564`.
- `1afb6586` "update dash system": `PlayerDashState` now dashes along `MoveVector` (falls back to
  mouse aim), sets `DIRECTION` on enter; `Player.controller` and `CombatTest.unity` changed.
  BUG-130 points still open at this commit (STATIC): `Exit()` does not call
  `InvicisibleHurtbox(false)`, `negativeReceiver` has no null check, only `Player.controller` changed
  (BUG-130 root cause is the class controllers applied by `SetCharacterData()`), and four
  `Debug.Log` calls per dash were left in. S25-04 marked 🟡, not ✅.
- Mon Must items S25-01 / S25-02 not done (no commit, Editor.log 0 Play Mode entries). Carried.
- Runtime: compile-check SKIPPED (Editor open); Editor.log + Editor-prev.log 0 `error CS`, 0
  `Assets/Script/` exceptions.
- Verdict: SLIPPED — Monday's playtest + QA rerun missed; ~3 working days left for ~0.6d Must.

### 2026-12-02 (Wed) — daily-review of report 2026-12-01
- Tue work (personal note 2026-12-01): BUG-133 knockback move (off-plan), BUG-132 test asset deleted (off-plan),
  repo cleanup + art move (off-plan, ≈0.4d total), Archer kit WIP `e4c73b45` (S25-F1, mixes `.cs` and assets —
  F1 acceptance breached). S25-03 not touched.
- QA run `20261202-1104`: PASS 190 / FAIL 26 / KNOWN 10 (re-classified FAIL 22 / KNOWN 14); S25-02 ✅.
  BUG-133 FAIL (no push), BUG-132 partial (dead tier-50 row). New S1 BUG-137 (hurtbox layer, `9f90b230`).
- Added S25-10, S25-11 (Must, first today), S25-12, S25-13 from the buffer. New bugs BUG-137, BUG-138.
- Decisions: DEC-001 A (Closed needs RUNTIME PASS), DEC-002 … DEC-006 decided; DEC-007 open.
- Verdict: SLIPPED — Must ≈0.1d / 0.7d on day 3.

### 2026-12-03 (Thu) — daily-review of report 2026-12-02
- QA: attended re-run `20261203-0907` (no hang, 22 min) and dash harness fix run `20261203-1200` (QA-PLY-06 PASS × 3).
- Bugs: BUG-137 Closed, BUG-130 Closed (guard A20261202-26 rejected), BUG-100 FIXED (STATIC), BUG-096 re-scoped,
  BUG-133 stays Open (numbers to the balance pass). Decisions DEC-008 … DEC-013 recorded; DEC-007 chosen, in progress.
- Owner decisions of 2026-12-02 implemented in `3cbb1ebb` (merged into `sprint-25` `e0b4dfa5`): DEC-013 dash
  cooldown + Root / Stun gate, B1 `LogError`, C8 / C9 / C10, D6, D8, E-2. Pulled forward from the Sprint 26 backlog by
  the owner (off-plan, ≈0.3d). N6 stays with the owner. Minimap scene check (C10) open.
- Legacy QAProbe tool deleted (DEC-012, `46c8fcf`); Erika buff art committed (`23a40ce`).
- Sprint 26 backlog: A2 stat balance pass (dash power / cooldown, knockback 0.3 u + boss immunity, Paladin values,
  potion Mana row), N6 coin level-up, QA-ENT-18 / QA-VIT-17.
- Verdict: SLIPPED — Must ≈0.35d / 0.7d on day 4; S25-03 first on Thu.

### 2026-12-04 (Fri) — daily-review of report 2026-12-03
- Thu work (personal note 2026-12-03): Mage / Archer / Paladin kits (S25-F1, over cap), `3cbb1ebb` owner decisions,
  `071a405f` death states (S25-03 part), Erika buff art, status icon art, Volley dir6 timing (`7e858948`).
- QA `20261204-0227` PARTIAL: STATIC + SYSTEMS 43 cases (37 PASS / 1 FAIL carried / 4 KNOWN / 1 OBS), EditMode 101/101;
  gameplay groups NOT RUN (night hang). Runner auto-commit of owner work undone.
- Bugs: BUG-139 (S2, dash `:78`), BUG-140 (S4, `OnValidate` log); BUG-086, BUG-122, BUG-096 → FIXED (STATIC); BUG-065 stays Open.
- Decisions: DEC-007 closed, DEC-008 R3 amended (B), DEC-014 B, DEC-015 B, DEC-016 B. Q4 = A (owner, 2026-12-04): Friday = BUG-139 fix + S25-03 remainder + attended QA run only; S25-05 / -06 / -08 / -12 / -13 → Sprint 26.
- Sprint 26 backlog: S25-07, S25-05 / -06 / -09, Hawk Eye per-direction sheets + Volley direction check, BUG-140,
  DEC-015 code (`RecoveryReductionPerTimeForDuration.OnValidate` keeps `StatusType`), stale comment
  `PlayerDisadvantageState.cs:20` (A20261203-20), pm-daily S3b merge of the QA branch (DEC-016, owner skill edit).
- Verdict: SLIPPED — S25-03 partial on the last sprint day; playtest 32nd carry.
