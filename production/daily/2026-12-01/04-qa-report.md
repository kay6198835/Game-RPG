# QA Daily Report — 2026-12-01

From: QA · To: GD/PM · Build: sprint-25 @ `c6a8addc` · Run: `20261202-1104` · Mode: daily
Status: PARTIAL — the run completed (no RUNNER_ERROR, no SKIPPED; EditMode 101 cases exit 0), but it was
classified without S3a's `67764a5d` config (see Run facts), 9 planned cases have no suite code, and 17 P2 cases
were not selected.

Evidence tier for every run result below: **RUNTIME** (automated Play Mode / Edit Mode run). Root-cause lines
marked STATIC come from reading code or assets at `c6a8addc` in this worktree.

## Run facts

| Item | Value |
|---|---|
| Runner | `run-weekly.ps1`, default P0 + P1, seed 20261031, Unity 2022.3.62f3 |
| Head / base | `origin/sprint-25` `c6a8addc` / previous run `20261202-0855` at `e169724c` |
| Owner folder | `qa/weekly-automation` at `c6a8addc` — **without** S3a's `67764a5d`, so the new `accepted` (A20261201-7) KNOWN entries were not applied; run commit `3740578b` merged with `67764a5d` as `9646141c` (pushed) |
| Tree | clean before and after; no tracked file under `Assets/QA/Scenes` deleted or restored; "No tracked asset was left modified" |
| First attempt | 11:04:39, exit 2 at once — orchestrator passed a mangled `-Project` path (`D:ForkGame-RPG`); no side effects |
| Push | first push rejected (non-fast-forward); fixed by merge + push |
| Change scan | `e169724c..c6a8addc`: 4 commits, docs and QA only → deep P2 for **none**. The code changes of the hand-off (`6079d468`, `e4c73b45`, `9a0760c8`) were already in `e169724c`, so no P2 case of VIT / ITEM / ABL ran (see NOT RUN) |
| Sprint task S25-02 | Run completed with no RUNNER_ERROR / SKIPPED → can close S25-02 |
| Reports | `qa-automation/reports/20261202-1104/report.md`, `results.json`, `summary.json` on `qa/weekly-automation` |

## 1. Run summary

As reported by the runner:

| PASS | FAIL | KNOWN | SKIP | OBS | New FAIL | Fixed | Flaky |
|---|---|---|---|---|---|---|---|
| 190 | 26 | 10 | 11 | 4 | 0 (vs `20261202-0855`) | 0 | 2 — QA-ABL-01.Paladin.Primary / .Secondary (`FPPFF`) |

Re-classified by S3c with the merged config (`67764a5d` accepted WIP entries) and the static-baseline fix
committed in `723ef9a6` (same rules as `diff-results.ps1`, applied to this run's `results.json`):

| PASS | FAIL | KNOWN | SKIP | OBS |
|---|---|---|---|---|
| 190 | 22 | 14 | 11 | 4 |

The two "flaky" cases are not flaky: they PASSed through `20261127-0228` and FAIL deterministically on every
`sprint-25` run since `9f90b230` (group A below).

### Root-cause groups (all 26 runner FAILs, plus SKIP / OBSERVED that matter)

| Group | Cases | Count | Carried / new | Verdict |
|---|---|---|---|---|
| **A. Player hurtbox on layer Enemy (6)** — real regression, `9f90b230` (2026-11-29) set `PlayerTest.prefab` › `Takedamage` `m_Layer` 7 → 6 (STATIC, confirmed by diff) | QA-ENT-08 × 10 roles, QA-STATIC-08 | 11 FAIL | Carried from `20261202-0855`; new since `20261127-0228` (all PASS there) | FAIL → **NOTE-20261202-5** |
| A2. Same cause, likely second effect: the Paladin's own melee / abilities target layer 6 and hit his hurtbox → player dies, "stuck in `PlayerDeathState`" (no recovery: BUG-087), and the dead player carries into the next class | QA-CMB-02.Paladin, QA-CMB-03.Paladin, QA-ABL-01.Paladin.Primary / .Secondary / .Ultimate, QA-PLY-03.Archer, QA-PLY-05.Archer | 7 FAIL | Carried; new since `20261127-0228` | FAIL → in NOTE-20261202-5 (not isolated; re-check after the layer fix) |
| A3. Same cascade, hidden by a KNOWN mapping | QA-ABL-01.Paladin.Utility (KNOWN BUG-114, but it never cast: "entered PlayerSkillWeaponState: False", stuck in death); QA-PLY-05.Mage (KNOWN BUG-107, but the weapon equips; symptom is `Time.timeScale = 0` after Confirm, PASS in `20261127-0228`); `timeScale = 0` also in QA-PLY-06.Mage / CMB-02.Paladin | 2 KNOWN | Carried | Mapping questioned — section 8 |
| A4. Same cascade, SKIP | QA-ABL-02.Paladin.* ("first cast never started a cooldown") | 4 SKIP | Carried | Re-run after the fix |
| **B. Stale test expectation** — owner rule Q5 (`00cc9e56`, 2026-11-28, `EffectReceiverBase.cs:72-75`): permanent item modifiers share the receiver as source, "no item is removable on its own" | QA-ITEM-05 (0 new sources per item; stat deltas exact), QA-ITEM-08 (stack +8 exact; per-pickup removal impossible) | 2 FAIL | Carried from `20261202-0855`; new since `20261127-0228` | Test defect (suite code in `Assets/QA`) — catalog marked stale, suite change recommended after GD/PM confirms Q5 (question 1) |
| **C. Stale static baseline** — findings already triaged 2026-11-28 (NOTE-20261127-1 → duplicate of BUG-117; NOTE-20261127-2 → not a bug) | QA-STATIC-03 (10 lines: item effect orphaned keys, Paladin `SubEffects`), QA-STATIC-09 (`New Recovery Effect Definition`: no modifier) | 2 FAIL | Carried since `20261127-0141` | **Fixed** in `723ef9a6` (baseline +11 lines) → KNOWN (baseline debt) |
| **D. BUG-132 residual** — dead tier-50 row in `Depot Item 1.asset` (missing guid `17e6d265…`) | QA-STATIC-02 (1 new finding), QA-STATIC-10 (3 lines) | 2 FAIL | Carried from `20261202-0855` | FAIL — kept FAIL on purpose (claimed fix, not mapped) |
| **E. Owner-accepted WIP (A20261201-7)** — Archer / Mage abilities | QA-ABL-01.Archer.Secondary (Kick-back Trap dealt no damage), QA-STATIC-12 (6 "no effect" lines, Archer / Mage only) | 2 FAIL → KNOWN (WIP) | Carried | Not reported as defects |
| E2. WIP, SKIP / OBSERVED | QA-ABL-01.Archer.Primary / .Utility, QA-ABL-01.Mage.* (Effects empty), QA-ABL-02.Archer.Primary; QA-ABL-02.Mage.* OBSERVED (cast animation outlasts the 1 s cooldown) | 7 SKIP, 4 OBS | Carried | WIP context only |
| **F. Known open bugs (correct mapping)** | QA-PLY-06.Paladin / .Archer / .Mage (BUG-130 dash moved 0), QA-CMB-04.Archer (BUG-095), QA-CMB-04.Mage (BUG-127), QA-CMB-05.Archer / .Mage (BUG-103), QA-STATIC-01 (BUG-128 + baseline debt; includes the capture scenes of NOTE-20261202-4) | 8 KNOWN | Carried | No change |

Counts: runner FAIL 26 = A 11 + A2 7 + B 2 + C 2 + D 2 + E 2. No genuinely new FAIL against `20261202-0855`.

## 2. Fix verification

| Bug / note | Case | Result (PASS / FAIL / NOT RUN — reason) | Evidence |
|---|---|---|---|
| BUG-133 knockback — enemy (NOTE-20261202-1) | QA-ENT-11 (drift line) | **FAIL** — no push at all: the enemy stays within 0.05 u during the take-damage state (QA-ENT-11 PASS "does not move while taking damage"). The old wrong-way push (0.1 u, KNOWN BUG-133 in `20261127-0228`) is gone, but the intended push away from the attacker does not happen — matches the static prediction (`EntityNegativeReciver.OnDamaged` skips the base; no `IMovement<TCore>` implementer) | RUNTIME, `reports/20261202-1104/results.json` QA-ENT-11 |
| BUG-133 knockback — direction (a)/(c) | QA-ENT-18 | NOT RUN — planned, no suite code | — |
| BUG-133 knockback — player (b) | QA-VIT-17 | NOT RUN — planned, no suite code; QA-ENT-08 could not hit the player anyway (group A) | — |
| BUG-133 hurt facing (d) | MAN-CMB-10 | NOT RUN — manual; no playtest this run. Open design question, no verdict on facing | — |
| BUG-132 — no nameless / invisible drop (NOTE-20261202-2) | QA-ITEM-02, QA-UNIT `ItemEffectDataTests.CommittedDropTables_EveryItemHasANameASpriteAndLoadableEffects`, QA-STATIC-09 | **PASS** — drop carries name `Item Test` and a sprite; unit test PASS (was KNOWN BUG-132 in `20261127-0228`); no `Comsuable/Test.asset` finding; no NRE | RUNTIME |
| BUG-132 — drop table clean | QA-STATIC-02, QA-STATIC-10 | **FAIL** — `Depot Item 1.asset` still references the deleted asset (guid `17e6d265…`); "tier Rare has rate 50 % but no item (that share of rolls drops nothing)"; table drop rate reported 50 % | RUNTIME (Edit Mode static check) |
| BUG-132 — ≥ 20 drops, ratio | QA-ITEM-13 | NOT RUN — planned, no suite code. Expected ratio by data: about 50 % of rolls drop nothing | — |
| BUG-132 — pickup before `SetDataItem()` NRE | QA-ITEM-14 | NOT RUN — planned, no suite code | — |
| BUG-117 fix survival (P3) | QA-VIT-01…05, -09…-13, QA-STAT-01…07, QA-ITEM-07, QA-ENT-14 | **PASS** — all PASS | RUNTIME |
| BUG-120 null-effect part (hand-off ITEM row) | QA-ITEM-10 | NOT RUN — P2, change scan selected no deep system | — |

Overall: BUG-133 **FAIL**; BUG-132 **FAIL** (visible-item half PASS, dead-row half FAIL).

## 3. New failures → inbox notes

| Note | Case | Finding | Severity guess |
|---|---|---|---|
| NOTE-20261202-5 | QA-ENT-08 × 10, QA-STATIC-08; likely also QA-CMB-02 / -03.Paladin, QA-ABL-01.Paladin.*, QA-PLY-03 / -05.Archer | `9f90b230` moved the player hurtbox (`PlayerTest.prefab` › `Takedamage`) to layer Enemy (6): no enemy can damage the player; the Paladin probably damages himself and dies. 2 of 2 `sprint-25` runs; PASS before `9f90b230` | S1 |

No other new defect: groups B and C are test-side, D is BUG-132, E is accepted WIP, F are open bugs. Not new
against `20261202-0855` (0 new FAIL), but new to the inbox — the 0855 history was never triaged into a note.

## 4. Cases added or changed

| Case | System | Why (hand-off item) | AUTO / MANUAL |
|---|---|---|---|
| QA-ITEM-05 | ITEM | Expected text marked stale under owner Q5 (one source per item no longer holds) | AUTO (suite change pending) |
| QA-ITEM-08 | ITEM | Expected text marked stale under owner Q5 (per-pickup removal no longer holds) | AUTO (suite change pending) |
| QA-ENT-08.<Role> | ENT | Row records the hurtbox-layer cause (not a test defect) | AUTO |
| `config/static-baseline.txt` | STATIC | +11 triaged findings (QA-STATIC-03 × 10, QA-STATIC-09 × 1) | AUTO |

Commit `723ef9a6` on `qa/weekly-automation` (pushed). No suite code changed (`Assets/QA` is outside this worktree).

## 5. Project knowledge updated

- `qa-automation/knowledge/system-state.md`: header; ENT (hurtbox-layer cause, BUG-133 measured result); ITEM
  (owner Q5 item sources, BUG-132 measured result).

## 6. Coverage gaps

- NOT RUN, planned with no suite code (9): QA-VIT-17, QA-VIT-18, QA-VIT-19, QA-ENT-18, QA-ENT-19, QA-ITEM-13,
  QA-ITEM-14, QA-STATIC-14, QA-STATIC-15 — knockback direction / player knockback, lethal hit and input after a
  hit, multi-hit, pooled re-spawn, drop sampling, spawn-frame pickup, `StatusType` 21-26 config, moved-guid scan.
- NOT RUN, P2 not selected (17): QA-ABL-03 × 12, QA-ENT-06, QA-ITEM-10, QA-MAP-06, QA-MAP-10, QA-PLY-02 —
  reason: the change scan compared against `e169724c`, which already held the code changes, so no system got a
  deep run.
- NOT RUN, manual / charters: MAN-CMB-10 (hurt facing), MAN-VIT-02, MAN-ITEM-05, charters BC-20261201-01…06
  (incl. the S25-09 trap check, BUG-136) — no playtest in this run.
- Player-side combat is effectively untested while group A stands: every case that needs an enemy hit or a
  Paladin attack after the first one is blocked.

## 7. Questions back to GD/PM

1. Is owner rule Q5 (`EffectReceiverBase.cs:72-75`: permanent item modifiers share the receiver source; an
   item cannot be removed on its own) the intended design? If yes, QA rewrites QA-ITEM-05 / -08 in the suite;
   if no, it is a defect and needs an inbox note.
2. Was the `Takedamage` layer change in `9f90b230` deliberate (e.g. to test the trap mask, BUG-136)? If it was,
   the enemy weapon masks and the player weapon masks both need a new plan; NOTE-20261202-5 assumes it was not.
3. Should QA-PLY-05.Mage stay mapped to BUG-107 (file says "FIXED in code"; the weapon now equips)?

## 8. Known-issue changes proposed

| Case | Map to / unmap from | Reason |
|---|---|---|
| QA-ABL-01.Paladin.Utility | Unmap from BUG-114 (while group A stands) | It never casts — the player is dead; the mapping hides a regression |
| QA-PLY-05.Mage | Unmap from BUG-107 | BUG-107 is "FIXED in code"; the mapping only holds because its Status line contains "was PARTIAL". The symptom is `timeScale = 0` after Confirm, PASS in `20261127-0228` |
| QA-UNIT `CommittedDropTables_`, QA-STATIC-09 `Comsuable/Test` | Remove the BUG-132 entries once BUG-132's status changes | Both now PASS / no finding; the dead-row half of BUG-132 is still open |
| QA-ENT-11 | Keep BUG-133 | PASS now; it will FAIL (KNOWN) once a push exists, then the drift check must be relaxed (QA-ENT-18 judges direction) |
| QA-ITEM-10 | Keep BUG-120 | Not run this time; remove after its first PASS |

## 9. Recommendations

1. **Runner:** merge `origin/qa/weekly-automation` into the owner folder's `qa/weekly-automation` before
   classifying (or before starting), so S3a's config (known issues, baseline) is the one applied. This run
   classified without `67764a5d` and its push was rejected for the same reason.
2. **Runner / orchestrator:** quote the `-Project` path; `D:\Fork\Game-RPG` reached the script as
   `D:ForkGame-RPG` on the first attempt.
3. **Change scan:** base the deep-P2 selection on the last run of the **previous** hand-off build (or pass
   `-Deep VIT,ITEM,ABL,ENT` when the hand-off lists code changes), so hand-off systems get their P2 cases.
4. **Flaky detection:** a case that fails on every run since a known commit is a regression, not flaky; the
   `FPPFF` window flagged QA-ABL-01.Paladin.* only because they PASSed before `9f90b230`.
5. **Suite (Assets/QA, owner session):** implement the 9 planned cases (QA-ENT-18 and QA-VIT-17 first, for
   BUG-133); make QA-ENT-11 log the measured drift value, not only the pass line; rewrite QA-ITEM-05 / -08
   after question 1.
6. **Next run:** after NOTE-20261202-5 is fixed, re-run P0 + P1 — expect groups A, A2, A3 and A4 to clear;
   anything left in them is a separate defect.
