# Sprint 25 — Daily Plan & Progress Tracker

> **Sprint**: 2026-11-30 (Mon) -> 2026-12-04 (Fri) · playtest Sat 2026-12-05
> **Companion to**: `sprint-25.md` — day-by-day breakdown + live tracker
> **Routines: Mon–Fri 02:00 /daily-standup · Sat 22:00 /weekly-wrapup · Sat 23:00 /doc-sync --auto · Sun 22:00 /weekly-kickoff**
> **Opened**: 2026-11-29 (kickoff, autonomous). Branch `sprint-25` from `sprint-24` tip (`9f90b230`).
> Sprint 24 closed SLIPPED (Must 0.15d / 0.95d, velocity 0.04, ≈3.5d off-plan output, playtest
> done: no). See `sprint-25.md` › Sprint 24 Closure.

---

## Status Verdict

**SLIPPED (day 2, 2026-12-01).** Monday's Must items (S25-01 playtest, S25-02 QA rerun) not done:
no commit on 2026-11-30, Editor.log shows 0 Play Mode entries, no new QA report. Only progress is
`1afb6586` "update dash system" (2026-11-29 23:10, synced into `sprint-25` as `f1c57564`) — S25-04
started early. Evidence: LOG + STATIC (compile-check SKIPPED, Editor open).

## Burn Summary

| Bucket | Est. | Done | Remaining |
|--------|------|------|-----------|
| Must Have (incl. Sat playtest 0.1d) | 0.65d | ~0.05d (S25-04 started) | ~0.6d |
| Should Have | 0.7d | 0 | 0.7d |
| Feature story S25-F1 (capped) | 0.75d | 0 | 0.75d |
| Off-plan | — | — | — |
| Buffer | 1.0d | 0 | 1.0d |

---

## Task Estimates

| ID | Task | Est. | Priority | Carries |
|----|------|------|----------|---------|
| S25-01 | Weekly playtest from `tests/smoke/critical-paths.md` | 0.1d | Must | **32nd** |
| S25-02 | Automated QA rerun (Editor closed) | 0.05d | Must | new |
| S25-03 | BUG-122 remainder + BUG-086 + BUG-065 (death → Game Over) | 0.2d | Must | 4th / 11th / **20th** |
| S25-04 | BUG-130 dash soft lock | 0.2d | Must | 2nd |
| — | Saturday playtest | 0.1d | Must | — |
| S25-05 | BUG-127 Archer + Mage bolt data | 0.05d | Should | 3rd |
| S25-06 | BUG-104 / 103 / 102 / 068 one-liners | 0.15d | Should | 7th–10th |
| S25-07 | BUG-087 death / restart design note | 0.3d | Should | **10th** |
| S25-08 | BUG-096 remainder (doors without spawn marker) | 0.15d | Should | **10th** |
| S25-09 | BUG-136 trap runtime check | 0.05d | Should | new |
| S25-F1 | Ability animation / trap / spawn-effect work, own commits (capped) | ≤0.75d | Feature | — |

---

## Day-by-Day Plan

### Mon 2026-11-30 — Play first, then measure
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-01 Weekly playtest from `tests/smoke/critical-paths.md` (or sign accepted risk) | 0.1d | ⬜ (missed Mon, carried) | playtest done: no; 32nd carry |
| S25-02 Automated QA rerun with the Editor closed | 0.05d | ⬜ (missed Mon, carried) | B6 registry, `EffectReceiverBase`, trap rewrite all untested since `20261127-0228` |

### Tue 2026-12-01 — Death → Game Over
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-03 BUG-122 remainder + BUG-086 + BUG-065 | 0.2d | ⬜ | S1; BUG-065 at 20th carry; damage chain works again |

### Wed 2026-12-02 — Dash
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-04 BUG-130 dash soft lock | 0.2d | 🟡 (`1afb6586`) | QA-PLY-06 still FAILs for 3 classes after `b0cfe539` |
| S25-09 BUG-136 trap runtime check | 0.05d | ⬜ | Mask test fixed in `9f90b230`; one Play Mode pass confirms it |

### Thu 2026-12-03 — Owner feature + restart design
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-F1 Ability animation / trap / spawn-effect work, own commits | ≤0.75d | ⬜ | Declared feature; only after the Must items above |
| S25-07 BUG-087 design note | 0.3d | ⬜ | Death reaches Game Over after S25-03; restart path undefined for 10 sprints |

### Fri 2026-12-04 — Cleanup + buffer
| Task | Est. | Status | Why now |
|------|------|--------|---------|
| S25-08 BUG-096 remainder | 0.15d | ⬜ | S1 soft lock in marker-less rooms |
| S25-05 BUG-127 | 0.05d | ⬜ | Ranged basic attack barely reaches |
| S25-06 One-liners | 0.15d | ⬜ | Carried 7–10 weeks |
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
- Large mixed asset + code commits — keep S25-F1 asset commits free of `.cs`.
- Needs-owner notes (NOTE-20261115-7, NOTE-20261117-4, NOTE-20261122-1, NOTE-20261123-1 data half) — not tasks.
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
