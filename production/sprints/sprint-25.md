# Sprint 25 — 2026-11-30 to 2026-12-04

**Status: OPEN.** Opened 2026-11-29 (`pm-weekly-kickoff`, autonomous run — no owner present).
Branch `sprint-25`, created on the remote from the `sprint-24` tip (`9f90b230`, "update logic trap
ability"). `gh` CLI unavailable (`gh: program not found`) — draft PR **not** auto-created; run manually:

```bash
gh pr create --draft --base sprint-24 --head sprint-25 --title "Sprint 25"
```

**Review mode:** lean — producer feasibility gate skipped.
**Tracker:** `sprint-25-daily-plan.md`.
**Inputs:** `sprint-24.md`, `sprint-24-daily-plan.md` (wrap-up handoff 2026-11-28),
`production/qa/bug-triage-2026-11-28.md`, `production/session-state/routine-log.md`, `git log --all`
since 2026-11-28. No milestone file and no risk register exist — risks are tracked here.

---

## Sprint 24 Closure (recorded by this kickoff)

- **Verdict:** SLIPPED (2026-11-28 wrap-up, evidence RUNTIME (automated QA `20261127-0228`) + LOG +
  STATIC; no playtest sheet).
- **Done (planned):** S24-02 BUG-135 (`e47f5c38`, FIXED by QA run `20261127-0228`), S24-05 BUG-126
  (`070bc0a5`). BUG-117 FIXED as a side effect of the A1 `StatModifier` redesign.
- **Partial:** S24-04 BUG-130 — dash state wired (`b0cfe539`), QA-PLY-06 still FAIL for all 3 classes.
- **Not started:** S24-01 playtest, S24-03 death → Game Over, S24-06…09, S24-F1.
- **Velocity:** 0.15d / 4d = **0.04** (Must-only 0.15d / 0.95d). Sprint 18 0.0, 19 0.01, 20 0.13,
  21 0.08, 22 0.16, 23 0.43, 24 0.04.
- **Off-plan owner output:** ≈3.5d (status effects, room TextAsset, `DamageEffect`, trap, Delivery /
  Payload split, A1 `StatModifier`, B6 status registry, animation review tool, animation fixes).
- **Playtest done: no** — `playtest-2026-11-28.md` empty. Playtest at its **32nd** carry.
- **New confirmed bugs:** BUG-136 (S3 Trap, 2026-11-28 triage). S1 open: 5.
- **After the wrap-up (Sat 22:00 → Sun 22:00, not triaged):** animation commits `d7fde23b`,
  `67c350ea`, `4067c1a1` (also `EffectReceiverBase.cs`), `c36bb25d`, `d1ea047a`, `5893a8ad`,
  `fc5294e1`; `0a95a300` / `9f90b230` rewrite `Trap.cs` on `SpawnSummonBase` with a correct
  `LayerMask` bit test — the BUG-136 mask half looks fixed (STATIC only; runtime unverified).
- **Carry-over:** S24-01 playtest, S24-03 BUG-122 / 086 / 065, S24-04 BUG-130, S24-06 BUG-127,
  S24-07 one-liners, S24-08 BUG-087 note, S24-09 BUG-096 remainder.

---

## Sprint Goal

**Finish death → Game Over and unlock dash (BUG-130), confirmed by one automated QA rerun and one
recorded playtest — the first in 32 weeks.**

---

## Capacity

- Total days: 5
- Buffer (20%): 1 day
- Available: 4 days

Velocity 0.04 and ≈3.5d of off-plan output last week. Planned load: Must 0.65d + Should 0.7d +
Feature 0.75d = **2.1d of 4.0d** — deliberately low; the Must set is smaller than Sprint 24's
(0.95d) so it can be closed even if most of the week again goes to ability work.

0.1d is reserved on **Saturday 2026-12-05** for the weekly playtest (`tests/smoke/critical-paths.md`
+ the `playtest-sheet.sh` sheet). The Friday QA automation run is an input, not a substitute.

---

## Carryover from Previous Sprint

| Task | Times carried | Reason | New Estimate |
|------|---------------|--------|--------------|
| Playtest / Play Mode smoke (S24-01) | **32nd** | Never recorded | 0.1d — Mon, first (S25-01) |
| BUG-122 remainder + BUG-086 + BUG-065 (S24-03) | 4th / 11th / **20th** | Not started | 0.2d (S25-03) |
| BUG-130 dash soft lock (S24-04) | 2nd | Dash state wired, runtime still FAIL | 0.2d (S25-04) |
| BUG-127 Archer + Mage (S24-06) | 3rd | Not started | 0.05d (Should, S25-05) |
| One-liners (S24-07) | 7th–10th | Not started | 0.15d (Should, S25-06) |
| BUG-087 design note (S24-08) | **10th** | Not started | 0.3d (Should, S25-07) |
| BUG-096 remainder (S24-09) | **10th** | Not started | 0.15d (Should, S25-08) |
| S24-F1 Erika / dash VFX | 2nd | Owner worked on ability animation instead | Replaced by S25-F1 (current owner theme) |
| S24-D1…D6 | — | Unchanged | Kept deferred (S25-D1…D6) |

---

## Tasks

### Must Have (Critical Path)

| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|--------------|---------------------|
| S25-01 | **Weekly playtest from `tests/smoke/critical-paths.md` — first task Monday (32nd carry).** One sheet in `production/qa/playtests/`; failing rows recorded FAIL with the bug ID, not skipped | owner (Kay) | 0.1 | None | Sheet filled PASS/FAIL/SKIP per row, **or** a signed accepted-risk note in this file |
| S25-02 | **Automated QA rerun** with the Editor closed (`run-weekly.ps1`) — covers B6 status registry (`00cc9e56`), `EffectReceiverBase` (`4067c1a1`), trap rewrite (`9f90b230`) and BUG-130 | owner (Kay) | 0.05 | None | A run with no RUNNER_ERROR / SKIPPED; new FAILs become inbox notes |
| S25-03 | **BUG-122 remainder + BUG-086 + BUG-065** — no self re-entry in `PlayerDeathState`, death event on Archer / Mage Die clips, movement stopped, event emitted once | gameplay-programmer | 0.2 | None (damage restored) | QA-VIT-07 PASS; Game Over panel for all three classes; no slide |
| S25-04 | **BUG-130 (S2)** — dash soft lock: QA-PLY-06 still FAILs after `b0cfe539`; check `PlayerBasicState.cs:31` self re-entry and the Dash transition exit | gameplay-programmer | 0.2 | S25-02 run as baseline | QA-PLY-06 PASS for every class; Space never locks input |
| — | Saturday 2026-12-05 weekly playtest | owner (Kay) | 0.1 | — | Sheet filled before `/weekly-wrapup` |

Must-Have total = **0.65d**.

### Should Have

| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|--------------|---------------------|
| S25-05 | BUG-127 (S3) — Archer + Mage bolt `speed` / `lifetime` data | owner (Kay) | 0.05 | None | QA-CMB-04/05 PASS |
| S25-06 | One-liners — BUG-104 `Exit()` log, BUG-103, BUG-102, BUG-068 `:28` | gameplay / ui-programmer | 0.15 | None | Each visible in `git diff` |
| S25-07 | BUG-087 design note — who owns `ON_PLAYER_DEATH` → Game Over → restart, player `Reborn()`, despawn on death (NOTE-20261122-1) | game-designer / producer | 0.3 | S25-03 | Short note in `design/` or an ADR |
| S25-08 | BUG-096 remainder (S1) — rooms without a `Tile_Spawn_Enemy` marker open their doors | gameplay-programmer | 0.15 | None | Empty room opens doors on entry; no soft lock |
| S25-09 | BUG-136 (S3) runtime check — mask test fixed in `9f90b230` (STATIC); confirm the trap damages once per entry with no NRE | owner (Kay) | 0.05 | S25-02 | Trap row PASS in playtest or QA run |

Should-Have total = **0.7d**. Must + Should = 1.35d.

### Feature story (owner, declared main work, capped)

| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|--------------|---------------------|
| S25-F1 | Ability animation / trap / spawn-effect work (the theme of last week's off-plan commits) — asset and animation changes **in their own commits**, separate from `.cs` changes | owner (Kay) | **0.75 cap** | S25-01, S25-02 first | Asset commits contain no `.cs`; automated suite rerun after the last code commit |

### Nice to Have / Deferred

| ID | Task | Agent/Owner | Est. Days | Note |
|----|------|-------------|-----------|------|
| S25-D1 | Effect-source follow-up (B6 registry landed `00cc9e56`) | owner (Kay) | ≤0.5 | 5th defer |
| S25-D2 | BUG-092 + BUG-066/070 verify, BUG-118, BUG-119, BUG-113, BUG-114, BUG-100, BUG-071 | gameplay-programmer | 0.9 | Doc-sync notes NOTE-20261128-2/3 say some look resolved — triage first |
| S25-D3 | Missing-script assets BUG-073 / 090 / 112 / 128 | owner (Editor) | 0.25 | — |
| S25-D4 | BUG-111 `RegenComponent` | gameplay-programmer | 0.15 | — |
| S25-D5 | Git LFS for `.fbx`, TD-040 ADR, BUG-083, weapon architecture review (`b364c303`) | technical-director / lead-programmer | 1.0 | Carried since S19 |
| S25-D6 | BUG-110 weapon drop / pickup bookkeeping | gameplay-programmer | 0.15 | Deferred by owner decision (NOTE-20261116-3) |

---

## Risks

| Risk | Probability | Impact | Mitigation |
|------|------------|--------|------------|
| Playtest slips a 33rd time | High | High | S25-01 first Monday, 0.1d only; or sign accepted risk |
| Untested code since the last QA run (B6 registry, `EffectReceiverBase`, trap) | High | High | S25-02 on Monday with the Editor closed |
| Off-plan work outruns Must (15th time) | High | Medium | Must kept at 0.65d; ≈1.9d unplanned slack |
| Automated runner skips while the Editor is open | Known | Medium | Owner closes Unity before the Friday run, or runs it by hand |
| No `gh` CLI | Known | Low | Manual PR command above |

## Dependencies on External Factors

- Owner Unity Editor time (S25-01, S25-02, S25-05) — nothing can be runtime-verified without it.
- `gh` CLI install for automated PRs.

---

## Definition of Done for this Sprint

- [ ] S25-01 playtest sheet filled (or accepted-risk signed) — Monday
- [ ] S25-02 automated QA run completed (not SKIPPED)
- [ ] S25-03 committed — QA-VIT-07 PASS, Game Over for all classes
- [ ] S25-04 committed — QA-PLY-06 PASS for all classes
- [ ] Saturday 2026-12-05 playtest sheet filled

## QA Plan

> ⚠️ **No QA Plan** (`production/qa/qa-plan-sprint-25.md` not found). Autonomous run: option [B]
> recorded by default. S25-01, S25-02 and the Saturday playtest are the de facto QA gate.

## Notes

- Playtest guard (`playtest done: no`) puts S25-01 first Monday.
- Open / needs-owner inbox notes (NOTE-20261115-7, NOTE-20261117-4, NOTE-20261122-1,
  NOTE-20261123-1 data half, NOTE-20261128-2..4) are **not** tasks.
- Post-wrap-up commits are noted above but not triaged — Saturday's `/weekly-wrapup` owns that.
- `production/sprint-status.yaml` not updated (`.md`-only run).
