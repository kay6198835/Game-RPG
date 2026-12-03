# Owner Approval — 2026-12-02

Report: production/daily/2026-12-02/02-gdpm-report.md · Reviewed: 2026-12-03 (morning, in chat after the attended QA re-run `20261203-0907`) · Session: /daily-review (partial: decisions and section-4 answers; the remaining items wait for explanations the owner asked for)

## Section-4 answers

| Q | Owner answer |
|---|---|
| Q1 Paladin asset values (Blessing / Avatar of Light) | Every stat value is set once, in the stat balance pass. No per-asset fix now |
| Q2 Instant recovery effects and statuses | (a) Instant recovery effects of **skills** carry no status either: keep `RecoveryReductionStatsEffect.OnValidate` (`:7-21`, clears `statusType` / `statusStatsEffect`) and `ModifierCurrentStatsEffect.OnValidate` (items) as they are. The Paladin assets it rewrote (Blessing, Avatar of Light, Blessed Slash) are fixed in the stat balance pass. NOTE-20261203-1 → by design (next `/pm-daily` closes it) |
| Q3 Dash cooldown / Root / Stun | Answered through A20261202-12 (DEC-013) |
| Q4 `BuffRoom_PowerShrine` doors | Buff room must open on entry. Checked 2026-12-03: it is already a `TreasureRoom` (`Maze_Storage.asset` `roomType: 4`), which auto-opens — no code change. The 02 report's "no Buff room type, it will seal" was wrong |
| Q5 D6 / D7 / B3 | Owner asked for full context — pending |
| Q6 Potion Mana row `Value: 0` | Same as Q1: handled in the stat balance pass |
| Q7 Knockback this sprint or later | The knockback logic is done; its numbers (0.3 u, boss immunity values) go to the stat balance pass |
| Q8 36 untracked Erika buff files in the PM worktree | Do as proposed: move them to the owner folder and commit there |

## Decisions
| Item | Decision (approved / rejected / edited / carried) | Owner note | Applied as |
|---|---|---|---|
| A20261202-8 | approved | — | DEC-008 (Decided) |
| A20261202-9 | approved, edited | Q4: Buff room joins the auto-open list | DEC-009 (Decided) |
| A20261202-10 | approved | — | DEC-010 (Decided) |
| A20261202-11 | approved | — | DEC-011 (Decided) |
| A20261202-12 | approved as recommended | Cooldown yes (value in the balance pass), Root blocks, Stun blocks | DEC-013 (Decided) |
| A20261202-24 | approved, edited | Option D: delete the legacy QAProbe tool instead of moving the scene | DEC-012 (Decided); commit `46c8fcf` on `origin/feature/fix-bug-sprint-25` |
| A20261202-21 | approved | Add the dash / item test cases | QA harness task (QA-PLY-07 / -08 / -09 / -10, QA-ITEM-05 / -08 rewrite) |
| A20261202-22 | approved | Q8 | Owner-folder task: move the Erika buff files and commit them on the feature branch |
| A20261202-23 | edited | Owner's cause: the Editor window was not shown / focused, so it could not load. Tonight's run: keep the Editor window visible and check whether it still hangs | QA note for the next `/pm-daily` S3b (see below) |
| A20261202-3 | approved, edited | Mark FIXED now, after the dash re-run on all classes; Closed waits for the max-duration guard (A20261202-26) | BUG-130 → FIXED (QA run `20261203-1200`, QA-PLY-06 PASS × 3) |
| A20261202-6 | rejected | Wrong flow: drops always go through `ItemSpawner.DropItem` → `SetDataItem(rolled)`. The "hand-placed item NRE" came from a static standup read (NOTE-20261202-2), not a QA failure; a hand-placed item is a setup error (E-5, DEC-011) | Not a bug — NOTE-20261202-2 second half closed as Not a bug |
| A20261202-1 | approved | Runtime PASS exists (QA-ENT-08 × 10, run `20261203-0907`) | BUG-137 → CLOSED |
| A20261202-2 | approved | Numbers go to the stat balance pass (Q7) | BUG-133 stays Open, 2026-12-03 section appended |
| A20261202-4 | approved | Owner checks the doors by hand later (QA-MAP-11) | BUG-096 re-scoped, stays Open |
| A20261202-5 | approved | — | BUG-100 → FIXED (STATIC); Closed after the overlapping-buff QA case |
| A20261202-26 | rejected | No max-duration guard: the dash always exits on `AnimationEnd`; a clip without the event is a bug | NOTE-20261203-3 closed by design; BUG-130 → CLOSED |
| A20261202-7 | approved | — | NOTE-20261202-4 → Duplicate of BUG-128 |
| A20261202-25 | approved | — | NOTE-20261203-4 → Duplicate of BUG-133 |
| A20261202-27 | approved | — | NOTE-20261203-5 resolved |
| A20261202-13 … -20 | approved | Plan, GDD / doc and QA known-issue updates | Applied (third pass): sprint-25 daily plan; character-system (dash), abilities-v2, stat-system, map-system, ui-ux-flow + systems-index, item-system; known-issues cleanup on `qa/weekly-automation` `5d9058f7` |
| A20261201-12 | decided by owner | DEC-007: the 4th Archer skill is chosen and in progress | DEC-007 entry to be updated once the skill name is recorded |

## Notes for QA (next S3 run)

- A20261202-23: run S3b with the Unity Editor window **visible** (not minimized) and record whether the
  SYSTEMS → VITALS transition still hangs. `run-weekly.ps1` starts Unity with `-WindowStyle Minimized`
  (line 150); the comparison needs a visible start. Report the result as the A20261202-23 verification row.
- Day-time run `20261203-0907` (attended, minimized, 22 min) did not hang.

## Applied changes
| File | Change | Commit |
|---|---|---|
| `production/decisions/decision-log.md` | DEC-008, DEC-009, DEC-010, DEC-011, DEC-012, DEC-013 added as Decided | (this commit) |
| `production/daily/2026-12-02/05-owner-approval.md` | This file | (this commit) |
| `production/qa/bugs/BUG-130.md` | Status → FIXED (runtime evidence `20261203-1200`), Fixed in filled | 2026-12-03 BUG-130 commit |
| `production/qa/open-bugs.md` | Regenerated (`bug-id.sh open`): BUG-130 removed | 2026-12-03 BUG-130 commit |

## Carried to next report
Waiting for the explanations the owner asked for on 2026-12-03 (A20261202-3, -4, -5, -6, -20, -26, QA-ITEM-08)
or not yet reviewed:
- A20261202-1, -2, -4, -5, -7 — age 1 day (A-5: QA adds a case for two overlapping timed buffs + an item buff under A20261202-21)
- A20261202-13, -14, -15, -16, -17, -18, -19, -20 — age 1 day
- A20261202-25, -26, -27 — age 1 day
- A20261201-12 (DEC-007) — age 2 days

## Second pass (2026-12-03 afternoon)
Applied: BUG-137 / BUG-130 CLOSED, BUG-100 FIXED (STATIC), BUG-096 / BUG-133 / BUG-128 appended, inbox notes
NOTE-20261202-4, NOTE-20261203-3, -4, -5, -7 triaged, `open-bugs.md` regenerated.
Not yet applied: A20261202-13 … -20 text edits, DEC-007 update, the approved Dev / QA tasks (DEC-013, DEC-010
C8–C10, DEC-011 D6 / D8 / E-2, B1 `LogError`, A20261202-21 test cases).

## Third pass (2026-12-03 afternoon, owner: "do the approved work")
| Area | Done | Commit |
|---|---|---|
| Dev (feature branch, pushed; merged into `sprint-25` `e0b4dfa5`) | DEC-013 dash cooldown + Root / Stun gate; B1 `LogError`; C8 input off while paused; C9 gameplay key rows hidden; C10 skill tree tab / K key / EXP removed; D6 drop scale 0 → 5; D8 `PlatiumOre 0-5` deleted; E-2 `ResourceType` deleted. Headless compile passes. N6 left to the owner; minimap scene check open | `3cbb1ebb` |
| QA (`qa/weekly-automation`, pushed) | QA-PLY-07 / -09 / -10, QA-ITEM-05 / -08 rewritten for N2, QA-ITEM-14 (BUG-100), known-issues cleanup (A20261202-20), runner `-UnityWindowStyle Normal` (A20261202-23) | `5d9058f7` |
| Docs (this commit) | A20261202-13 … -19, DEC-007 / DEC-013 rows, stale QAProbe mentions | (this commit) |

## Fourth pass (2026-12-03, owner request)

| Item | Decision | Owner note | Applied as |
|---|---|---|---|
| Stale commit hash | approved (owner asked) | The dev commit was rebased onto the owner's personal-note commit before the push: `b346e8c3` became `3cbb1ebb`, merged into `sprint-25` as `e0b4dfa5` | Hash replaced in `item-system.md`, `map-system.md`, `ui-ux-flow.md`, `decision-log.md`, `sprint-25-daily-plan.md` and this file |
