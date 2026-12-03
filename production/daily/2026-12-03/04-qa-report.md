# QA Daily Report — 2026-12-03

From: QA · To: GD/PM · Build: sprint-25 @ `7d936f26` · Run: `20261204-0227` · Mode: daily (change scan → deep P2 for ABL, ENT, ITEM, MAP, PLY, STATIC, UI, VIT)
Status: PARTIAL — S3b partial: Play Mode gameplay groups VITALS / ENEMY / PLAYER NOT RUN (runner hang at SYSTEMS → VITALS, NOTE-20261203-6 reproduced on both attempts, `RUNNER_ERROR` exit 2)

## 1. Run summary
Only STATIC (13) and SYSTEMS (30) produced results (partial files from the retry; attempt 1 stopped at the same point
with identical verdicts). Verdicts below are the effective ones against `known-issues.json` / `static-baseline.txt`
at `a9971cef` (this S3c triage); the runner itself classified nothing (no `results.json`).

| PASS | FAIL | KNOWN | SKIP | OBS | New FAIL | Fixed | Flaky |
|---|---|---|---|---|---|---|---|
| 37 | 1 | 4 | 0 | 1 | 0 | 1 | 0 |

- Compile OK (02:27-02:33). EditMode unit tests 101 / 101 PASS (exit 0).
- STATIC raw: PASS 8 / FAIL 5. QA-STATIC-01 99 findings (unchanged, KNOWN: 77 baseline + 22 BUG-128 capture scenes);
  -02 15 (unchanged, KNOWN: 14 baseline + Depot Item 1 → BUG-132); -03 75 (was 84, KNOWN, see below); -09 7
  (was 13, FAIL carried); -10 3 (unchanged, KNOWN → BUG-132).
- QA-STATIC-12 FAIL → **PASS** (Fixed; was KNOWN under the A20261201-7 WIP entry): all 12 abilities of the 3 classes
  are complete; Archer kit `a68c0873` and Mage kit `e6177483` bound their effects.
- QA-STATIC-03 84 → 75: −12 `PlatiumOre 0-5.asset` orphan keys (assets deleted, D8), −1 Blessed Slash stray
  `impactType`; +4 `ResourceType` orphan keys in 4 item effect assets (E-2 field removal, hand-off §1 "orphaned and
  harmless"). With the S3a config (`05151777`) the case would read FAIL: the removed A20261201-7 WIP entry had
  covered `Rain Arrow/Effect/Archer Rain Arrow Damage Effect.asset (DamageEffect): SubEffects`. Both root causes are
  stale baseline / config, fixed in `a9971cef` (§8) — not a regression.
- QA-STATIC-09 FAIL (carried from `20261203-1200`): only `New Recovery Effect Definition.asset: modifier 0 has value
  0` (NOTE-20261203-2 item 2, still untriaged); −6 PlatiumOre "in no drop table" lines (assets deleted).
- SYSTEMS 30: PASS 29, OBSERVED 1 (QA-MAP-10, expected per DEC-009 B1). 0 FAIL.
- 200 cases of the `20261203-1200` full run were not run tonight.

FAIL grouping by root cause:

| Root cause | Cases | Action |
|---|---|---|
| Owner-accepted WIP / by design | QA-STATIC-03 `ResourceType` × 4 (DEC-011 E-2); QA-MAP-10 OBSERVED (DEC-009 B1) | Mapped (`accepted: DEC-011 E-2`); MAP-10 needs no change |
| Test defect / stale baseline | QA-STATIC-03 Rain Arrow `SubEffects` (WIP entry removed in S3a); QA-STATIC-02 / -10 Depot Item 1 not mapped although BUG-132 Status names them | Baseline line + BUG-132 findings entries (`a9971cef`) |
| Known open bug | QA-STATIC-01 (BUG-128), -02 / -10 (BUG-132) | KNOWN |
| Real defect, already in inbox | QA-STATIC-09 zero-value modifier (NOTE-20261203-2) | Stays FAIL until triaged |
| Real regression | none | — |

Side effects of the run:
- The runner auto-committed the owner's 1 uncommitted file as `40d0004f` "coding need check" on the owner's local
  branch; the orchestrator undid it (`reset --mixed 7e858948`) — owner folder identical to before the run (1 modified
  path, branch `origin/feature/fix-bug-sprint-25`). No `Assets/QA/Scenes` file deleted.
- The runner's local `qa/weekly-automation` lacked the S3a commit `39c47cc0` → push rejected; orchestrator merged
  `origin/qa/weekly-automation` into run commit `6c04d5dd` → `05151777` and pushed (NOTE-20261204-3).
- The run executed the owner-branch copy of `run-weekly.ps1` (minimized window), not the QA-branch copy with the
  visible-window change `5d9058f7` (NOTE-20261204-5).
- Unity logs are not lost: `%LOCALAPPDATA%/GameRPG-QA/logs/20261204-0227-unity-run.log` and `-unity-run-attempt1.log`
  (the `RUNNER ERROR` line points at a report-folder path that no longer exists, NOTE-20261204-4).
- S3c commit `a9971cef` pushed to `origin/qa/weekly-automation` (fast-forward from `05151777`).

## 2. Fix verification
| Bug / note | Case | Result (PASS / FAIL / NOT RUN — reason) | Evidence |
|---|---|---|---|
| BUG-086 | QA-VIT-08 (× 3 classes) | NOT RUN — VITALS group not reached (runner hang) | `run.log`; no `partial-VITALS.json`. STATIC side: QA-STATIC-13 PASS (every class death clip sends `AnimationOnAction`) |
| BUG-122 | QA-VIT-07 (× 3 classes) | NOT RUN — VITALS group not reached | as above; QA-STATIC-13 PASS is static only |
| BUG-065 | PLY death-while-moving / dashing cases | NOT RUN — PLAYER group not reached | `run.log` |
| BUG-096 | QA-MAP-10, QA-MAP-06, QA-MAP-11 | PASS — 0-enemy half (SYSTEMS): `ON_DONE_SPAWN_ENEMY` with 0 enemies keeps the door shut, as DEC-009 B1 requires; QA-MAP-06 PASS. NOT RUN — QA-MAP-11 (owner manual door walk) and the `EnemySpawner` `LogError` path (QA-MAP-10 calls `RoomCell.OnDoneSpawnEnemy(0)` directly, no spawner line expected) | `partial-SYSTEMS.json` QA-MAP-10 OBSERVED, QA-MAP-06 PASS |
| BUG-100 | QA-ITEM-14 / overlapping-buff case | NOT RUN — Play Mode group not reached | `run.log` |
| BUG-113 | gear max HP / Mana + heal clamp cases | NOT RUN — Play Mode group not reached | `run.log` |
| DEC-013 / NOTE-20261204-1 | QA-PLY-07, QA-PLY-10 (× 3 classes) | NOT RUN — PLAYER group not reached; the expected FAIL (`PlayerBasicState.cs:78` bypass) is still unconfirmed at runtime | `run.log` |
| BUG-130 regression | QA-PLY-06 × 3 | NOT RUN — PLAYER group not reached | `run.log` |
| Kits (12 abilities) | QA-ABL-01 / -02 / -03 per class and slot | NOT RUN (runtime) — Play Mode group not reached. STATIC data check PASS: QA-STATIC-12 lists every cost and cooldown equal to hand-off §1 (Fireball 0.6 s / no cost; Chain Lightning 5 s / 15 Mana; Frost Nova 8 s / 20; Meteor 30 s / 50; Hawk Eye 18 s / 20; Trap 8 s / 15; Volley 10 s / 25; Piercing Shot 12 s / 30; Blessed Slash 3 s / 5; Consecrate 6 s / 20; Blessing 12 s / 20; Avatar 45 s / 60); no HP cost remains | `partial-STATIC.json` QA-STATIC-12 |
| BUG-092 / BUG-118 (per-time ticks) | Burn, ManaBurn, Bleed, Regeneration tick cases | NOT RUN — Play Mode group not reached | `run.log` |
| NOTE-20261203-6 harness stall | whole run, window visible | FAIL — stall reproduced on both attempts at SYSTEMS → VITALS; but the visible window was **not** applied (stale owner-branch runner, NOTE-20261204-5), so the window hypothesis is untested | `%LOCALAPPDATA%/GameRPG-QA/logs/20261204-0227-unity-run*.log` (last `[QA]` line = SYSTEMS summary, then backup-scene load + licensing only) |

Totals: PASS 1 · FAIL 1 · NOT RUN 9 (all NOT RUN rows: runner hang). Other hand-off §1 items: QA harness
`46c8fcfe` (QAProbe deleted) PASS — compile OK and STATIC / SYSTEMS ran without a reference to it; Death states,
input pause, demo UI cuts, item drop tween, QA-UI-01 × 3 — NOT RUN (Play Mode groups).

## 3. New failures → inbox notes
| Note | Case | Finding | Severity guess |
|---|---|---|---|
| NOTE-20261203-6 (updated) | runner | Stall reproduced on night run `20261204-0227`, both attempts, same stop point; 3 night stalls vs 0 in 8 day runs; visible window never applied; logs located | S2 |
| NOTE-20261204-3 (new) | runner | Runner merges only into the local `qa/weekly-automation`, misses remote QA commits → push rejected (12-02, 12-04), stale known-issues used | S4 |
| NOTE-20261204-4 (new) | runner | Unity logs moved to `%LOCALAPPDATA%` with no pointer in the committed report; `RUNNER ERROR` line names a removed path | S4 |
| NOTE-20261204-5 (new) | runner | S3b runs the owner-branch copy of `run-weekly.ps1`; QA runner fixes (visible window `5d9058f7`) never take effect | S3 |

No new game-code FAIL.

## 4. Cases added or changed
| Case | System | Why (hand-off item) | AUTO / MANUAL |
|---|---|---|---|
| — | — | No case changed in S3c (S3a cases in `39c47cc0` stand; they did not run) | — |

## 5. Project knowledge updated
- `qa-automation/knowledge/system-state.md`: not changed (no new runtime evidence on gameplay systems).
- `qa-automation/config/known-issues.json`, `qa-automation/config/static-baseline.txt`: see §8 (`a9971cef`).

## 6. Coverage gaps
- Every Play Mode gameplay group (VITALS, ENEMY, PLAYER, incl. ABL / ITEM / ENT deep P2) has no runtime evidence for
  `7d936f26`; the last runtime evidence for those systems is `20261203-1200` at an older head.
- QA-MAP-10 does not drive `EnemySpawner`, so the DEC-009 B1 `LogError` path for a failed / 0-enemy spawn is untested.
- Piercing Shot has no Icon (QA-STATIC-12 info line, hotbar shows no picture) — not a FAIL; visual check only.

## 7. Questions back to GD/PM
- Should S3b run the QA-branch copy of `run-weekly.ps1` from tonight on (NOTE-20261204-5)? Without it, the
  visible-window verification for NOTE-20261203-6 cannot happen in any night run.
- Can the owner run one attended re-run this morning so DEC-013 / BUG-086 / -122 / -065 / -100 / -113 and the kits
  get runtime evidence before `/daily-review`?

## 8. Known-issue changes proposed
| Case | Map to / unmap from | Reason |
|---|---|---|
| QA-STATIC-02, QA-STATIC-10 | map findings `^Assets/SO/Item/Depot Item 1\.asset: ` → BUG-132 (applied `a9971cef`) | BUG-132 Status (Open) names QA-STATIC-02 / -10 as its open half; any other guid / table stays FAIL |
| QA-STATIC-03 | map findings `(…Effect): ResourceType` → `accepted: DEC-011 E-2` (applied) | Hand-off §1 Items: `ResourceType` removed, orphaned keys harmless |
| QA-STATIC-03 | `static-baseline.txt` + Rain Arrow damage effect `SubEffects` (applied) | Empty key (NOTE-20261127-2 class), asset unbound since Piercing Shot replaced Rain Arrows; was covered by the removed WIP entry |
| QA-STATIC-09 | no change — stays FAIL | Zero-value modifier is NOTE-20261203-2 (untriaged); map only after `/daily-review` decides it |

## 9. Recommendations
- Owner, this morning (attended, screen unlocked, Editor closed for the project folder): run the QA-branch runner
  copy — `git show origin/qa/weekly-automation:qa-automation/scripts/run-weekly.ps1` to a temp file, then
  `-Project D:/Fork/Game-RPG -Deep PLY,VIT,ABL,ENT,ITEM -NoSprintMerge`. It gives runtime rows for every NOT RUN item
  in §2 and a day-time datapoint with the visible window.
- Until NOTE-20261203-6 is fixed, treat night runs as STATIC + SYSTEMS only; keep fix verifications (DEC-001
  RUNTIME gate) on attended runs.
- Runner fixes for NOTE-20261204-3 / -4 / -5 are QA-domain work (QA backlog); NOTE-20261203-6 needs an owner-compiled
  session for the `QARunner` watchdog.
