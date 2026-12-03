# QA Daily Report — 2026-12-02

From: QA · To: GD/PM · Build: sprint-25 @ `baa9c960` · Run: `20261203-0234` · Mode: daily (deep P2 for ABL, CMB, ENT, ITEM, MAP, PLY, STAT, STATIC, VIT)
Status: PARTIAL — NOT RUN — Play Mode groups VITALS / ENEMY / PLAYER: Unity hung at group transition, 2×90 min
timeout (RUNNER_ERROR exit 2, no `results.json`, `diff-results.ps1` not run). Only the STATIC group (13 cases),
the SYSTEMS Play Mode group (30 cases) and EditMode (101 tests) produced results.

Evidence tier: **RUNTIME** only for SYSTEMS (Play Mode), STATIC (Edit Mode asset checks run by the harness) and
EditMode unit tests. Everything that needs VITALS / ENEMY / PLAYER — every PLY, VIT, ENT, CMB and ABL Play Mode
case and the Play Mode half of every claimed fix — is **NOT RUN**. Lines marked STATIC below come from reading
assets / code at `baa9c960` in the PM worktree.

## Run facts

| Item | Value |
|---|---|
| Runner | `run-weekly.ps1 -NoSprintMerge`, default P0 + P1, change scan `c6a8addc..baa9c960` → deep P2 for 9 systems |
| QA config applied | S3a `976d6cdd` is an ancestor of the run commit (checked) — S3a known issues, baseline and the `QAStaticChecks.cs` renames were in effect |
| Compile / EditMode | Compile OK; EditMode 101 / 101 passed, Unity exit 0 (`reports/20261203-0234/unit-results.xml`) |
| Play Mode | STATIC 13 cases, SYSTEMS 30 cases (0 FAIL); then stalled at SYSTEMS → VITALS, 90 min TIMEOUT; retry stalled at the same point, second TIMEOUT → RUNNER_ERROR |
| Partials committed | `reports/20261203-0234/partial-STATIC.json`, `partial-SYSTEMS.json`, `run.log`, `state/latest.json` (run commit `067f2732`) |
| Logs | `%LOCALAPPDATA%/GameRPG-QA/logs/20261203-0234-unity-run.log`, `-unity-run-attempt1.log`; good comparison `20261202-1104-unity-run.log` |
| Owner folder | Before: clean on `pm/daily-review-2026-12-01`. After: 3 tracked files deleted by the run — `Assets/QA/Scenes/Test.meta`, `Assets/QA/Scenes/Test/QAPlayerFlow.unity`, `Assets/QA/Scenes/Test/QAPlayerFlow.unity.meta` — restored by the orchestrator with `git checkout HEAD`; now clean, same branch (NOTE-20261203-7) |
| S3c commit | `4ec3564a` on `qa/weekly-automation` (pushed, fast-forward from `067f2732`) |

### Hang diagnosis

| Evidence | Reading |
|---|---|
| Both attempts: last QA line `[QA] SYSTEMS: 30 cases, 0 FAIL`, then `Loaded scene 'Temp/__Backupscenes/0.backup'` (Play Mode exited normally), then only licensing token refreshes / `TrimDiskCacheJob` for 90 min | Play Mode exit completed; the Editor was alive but idle |
| Good run `20261202-1104`: after the same lines comes `QASceneBuilder.Build` → `EditorSceneManager.NewScene` ("Unloading 1 Unused Serialized files…", `Start importing QA_Vitals.unity`, stack `QARunner.Advance:141` ← `OnPlayModeChanged` delayCall `:109`) | In the hung run none of this appears: the deferred `Advance` never reached its first engine call |
| Code between the two points: `OnPlayModeChanged(EnteredEditMode)` → `EditorApplication.delayCall` → `MarkCrashedGroup()` + `QARunConfig.Load()` (two small file reads, `SessionState`) → `Build()` | No game code runs on this path. No exception, no `[QA] runner failed`, no compile error in either log |
| 2026-12-02 game changes (10 files: dash, knockback, stat rename, two `OnValidate`) | None has an Editor hook on the play-mode-exit path; the two new `OnValidate` methods run on asset load and already ran without error during STATIC (QA-STATIC-03 / -09 loaded those assets) |
| Harness diff good → hung run: only comments and the `QAStaticChecks.cs` property-path renames | Not on the transition path |
| Licensing lines also appear at the same moment in the good run (token refresh ~1–3 min after start) | Coincidence of timing, not a distinguishing factor |
| Precedent: `20261127-0228` attempt 1 stalled silently for 90 min (inside PLAYER Play Mode), retry passed | Silent Editor stalls in unattended night runs have happened before |

**Best guess (medium confidence): harness / Editor-loop stall, not game code.** The deferred `delayCall` scheduled in
`QARunner.OnPlayModeChanged` never ran (or `EnteredEditMode` was never delivered) in the minimized, unattended
Editor (`Start-Process -WindowStyle Minimized`, 04:06 at night). SYSTEMS → VITALS is the first transition that
depends on `delayCall` (STATIC → SYSTEMS runs inside `RunFromCommandLine`), which fits both attempts stopping at
the same point. The harness makes the stall costly: no log when the advance is scheduled or starts, no fallback,
no stall watchdog (90 min per attempt), and `Begin()` deletes partials so the retry redoes finished groups.
Recorded as **NOTE-20261203-6** (QA harness backlog).

**Next step:** (1) today, with the Editor visible and the session unlocked, re-run the missing groups — in the
Editor `Tools > QA > Automation > Run P0 + P1`, or `run-weekly.ps1 -Project D:/Fork/Game-RPG -NoSprintMerge` in
daytime — so VITALS / ENEMY / PLAYER produce the fix verifications below; (2) owner-compiled harness session: log
at schedule / start of `Advance`, add an `EditorApplication.update` fallback when `delayCall` has not fired within
~10 s, a runner watchdog on log growth (~10 min) with resume via `-qaGroups` keeping existing partials, and try
`-WindowStyle Normal`. If the stall reproduces with the Editor visible, the cause is not focus / minimization and
the extra log lines will locate it.

## 1. Run summary

Classified by S3c with the same rules as `diff-results.ps1` (KNOWN mapping + static baseline), applied to the
partials and EditMode results; baseline as committed in `4ec3564a`.

| PASS | FAIL | KNOWN | SKIP | OBS | New FAIL | Fixed | Flaky |
|---|---|---|---|---|---|---|---|
| 137 (STATIC 7, SYSTEMS 29, EditMode 101) | 3 | 3 | 0 | 1 | 0 new case (1 new finding line, QA-STATIC-09) | 1 — QA-STATIC-08 FAIL → PASS | not computed (no `diff-results` run) |

Not run: every VITALS / ENEMY / PLAYER case (P0 + P1 + deep P2) — roughly 190 cases in the last full run.

### Root-cause groups (STATIC raw FAILs: 6)

| Group | Cases | Verdict | Detail |
|---|---|---|---|
| **A. Legacy baseline debt + known bug** | QA-STATIC-01 (99 findings: 77 baseline + 22 BUG-128 capture scenes) | KNOWN | Unchanged from `20261202-1104` |
| **B. Owner-accepted WIP** | QA-STATIC-12 (6 "no effect", Archer / Mage, A20261201-7); QA-STATIC-03 1 Archer / Mage line | KNOWN | Not reported as defects |
| **C. Rename migration (STATIC evidence)** | QA-STATIC-03 (84 findings: 83 baseline + 1 WIP) | KNOWN | 0 renamed-key findings outside the baseline: the potion's orphan `targetStatType` / `value` / `vitalModifiers` and 3 Paladin `SubEffects` orphan keys are gone. Remaining rename leftover `Blessed Slash … (RecoveryReductionStatsEffect): impactType` is already baseline (NOTE-20261203-5). The runner will remark "BUG-105 / BUG-121 say fixed — regression?" on this case: false alarm, their findings no longer occur |
| **D. Stale test baseline (test defect) — fixed** | QA-STATIC-09 info lines `Mana +0`, `HP +24.1` (baseline still had `HP +10`) | Fixed in `4ec3564a` | Potion data changed in `8ee8ebb6` as the hand-off says |
| **E. Real data finding, open note** | QA-STATIC-09 `New Recovery Effect Definition.asset: modifier 0 has value 0` | FAIL (kept on purpose) | The Mana row `Value: 0` is a no-op; already in NOTE-20261203-2 (2), untriaged — no new note. Map or fix after triage |
| **F. BUG-132 residual (claimed fix, kept FAIL)** | QA-STATIC-02 (`Depot Item 1.asset` → missing guid `17e6d265…`), QA-STATIC-10 (empty slot; Rare 50 % has no item) | FAIL | Carried from `20261202-1104`; BUG-132 Open. No new note |

SYSTEMS: 29 PASS + QA-MAP-10 OBSERVED (0-enemy spawn never opens the door — matches owner decision B1; context
BUG-096). QA-MAP-06 (new P2) PASS: `BuffRoom_PowerShrine`, `NormalRoom_20`, `RestRoom_Campfire`,
`ShopRoom_Merchant`, `StartRoom_Entrance` have 0 spawn markers. QA-STAT-01…07, EVT, POOL, PATH, MAP-01…10, ITEM-01
all PASS — no change against `20261202-1104`.

## 2. Fix verification

| Bug / note | Case | Result (PASS / FAIL / NOT RUN — reason) | Evidence |
|---|---|---|---|
| **BUG-137** player hurtbox layer (`f03a5d09`) | QA-STATIC-08 | **PASS (STATIC only)** — "player hurtbox layer Player (7)", "10 role weapons can hit the player" (was FAIL, 10 masks, in `20261202-1104`). This is an Edit Mode asset check: it proves the prefab / mask data, not that damage lands. Under DEC-001 it supports FIXED, **not** Closed | RUNTIME harness, STATIC nature (`partial-STATIC.json`) |
| BUG-137 | QA-ENT-08 × 10 roles; cascade QA-CMB-02 / -03.Paladin, QA-ABL-01.Paladin.*, QA-ABL-02.Paladin.*, QA-PLY-03, QA-PLY-05.Archer / .Mage | **NOT RUN** — ENEMY / PLAYER groups not reached (hang) | — |
| **BUG-133** knockback (`f03a5d09`) | QA-ENT-11, QA-ENT-08 (player side) | **NOT RUN** — ENEMY group not reached. QA-ENT-18 / QA-VIT-17 planned, no suite code | — |
| **Dash A4 / A5 / BUG-130** | QA-PLY-06.Paladin / .Archer / .Mage; QA-PLY-07 (spam), A9 timing | **NOT RUN** — PLAYER group not reached; QA-PLY-07 / -09 planned, no suite code | — |
| **E-4** non-vital recovery rows (`24702638`) | asset scan (no automated case yet; QA-STATIC-16 / -17 planned) | **PASS (STATIC, by S3c reading)** — 4 assets of `RecoveryReductionStatsEffect` / `ModifierCurrentStatsEffect`: potion Mana 0 / HP 24.1; Avatar of Light Recovery HP 0.1 × 2; Blessing HP 0.1; Blessed Slash HP 30. Every row HP or Mana; 0 old keys | STATIC |
| **D1** potion (`8ee8ebb6`) | QA-ITEM-07.RealPotion | **NOT RUN** — Play Mode group not reached. Data matches the hand-off (QA-STATIC-09 info: `HP +24.1`, `Mana +0`) | STATIC |
| **C1** Archer / Mage death clips (BUG-122 context) | QA-STATIC-13 | **PASS** — Archer, Mage, Paladin: 8 death clips each send `AnimationOnAction`. The runtime death path (QA-VIT-07, BUG-122 `EndRangeTrigger`) is NOT RUN | RUNTIME harness, STATIC nature |
| **Serialized rename migration** (`24702638`, `8ee8ebb6`, `baa9c960`) | QA-STATIC-03 / -04 / -09; QA-STAT-01…07; EditMode | **PASS where run** — QA-STATIC-03: 0 renamed-key findings outside baseline (leftover `impactType` only, NOTE-20261203-5); QA-STATIC-04 PASS ("no stat asset carries saved modifiers", now reading `GetStatsModifiers`); QA-STATIC-09 reads the new rows (no "field renamed?" line); QA-STAT-01…07 PASS; EditMode 101 / 101. **NOT RUN**: QA-VIT-01…05 / -09…-13, QA-ITEM-05 / -07 / -08, QA-ENT-14, QA-CMB weapon damage, QA-ABL-01 / -02 Paladin — so "weapon damage equals the 2026-12-01 run" and BUG-117 survival in VIT are unverified | RUNTIME (SYSTEMS, STATIC, EditMode) |
| B4 doors (Start, Shop, Rest, Buff) | QA-MAP-11 (MANUAL, planned), QA-MAP-10, QA-MAP-06 | **NOT RUN** for B4 itself (manual). Context: QA-MAP-10 OBSERVED (0-enemy room stays sealed, as B1); QA-MAP-06 lists the Buff room with 0 spawn markers | RUNTIME (SYSTEMS) |

Overall: no claimed fix has RUNTIME gameplay evidence today. BUG-137 / BUG-130 / BUG-133 stay as they are
(FIXED-candidate at most for BUG-137 on STATIC evidence); none can move to Closed.

## 3. New failures → inbox notes

| Note | Case | Finding | Severity guess |
|---|---|---|---|
| NOTE-20261203-6 | QA-RUNNER (VITALS / ENEMY / PLAYER) | QA harness: the Editor stalls at the SYSTEMS → VITALS transition (deferred `delayCall` never runs), 2 × 90 min, no fallback / watchdog / resume → 3 of 5 groups lost. QA backlog | S2 (blocks all Play Mode verification) |
| NOTE-20261203-7 | — (run side effect) | The run deletes 3 owner-tracked files under `Assets/QA/Scenes/Test/` written by the Dev-side `QAPlayerFlowRunner` | S4 |

No new game defect: STATIC FAILs are baseline / WIP / BUG-128 / BUG-132 / NOTE-20261203-2 (already open).

## 4. Cases added or changed

| Case | System | Why (hand-off item) | AUTO / MANUAL |
|---|---|---|---|
| `config/static-baseline.txt` | STATIC | QA-STATIC-09 potion info lines updated (`HP +10` → `Mana +0`, `HP +24.1`); 7 lines removed that no longer occur at `baa9c960` (potion orphan keys / "no modifier", 3 Paladin `SubEffects`), so a regression re-fails | AUTO |
| `config/known-issues.json` | STATIC | QA-STATIC-13 BUG-122 entry removed: the finding is gone (C1 PASS); a regression must show as FAIL | AUTO |

Commit `4ec3564a` (`qa-automation/` only). No C# changed by S3c. Cases from S3a (`976d6cdd`: QA-PLY-06…10,
QA-ITEM-07.RealPotion, QA-STATIC-16 / -17, QA-MAP-11) unchanged; the planned ones still need suite code.

## 5. Project knowledge updated

- `qa-automation/knowledge/system-state.md`: QA tooling (run `20261203-0234` stall, manual re-run advice,
  `QAPlayerFlowRunner` scene path); new section "QA config — 2026-12-03 (S3c)" (baseline / known-issue changes,
  STATIC verdicts at `baa9c960`).

## 6. Coverage gaps

- **All Play Mode gameplay at `baa9c960`** (VITALS, ENEMY, PLAYER): dash on 3 classes, knockback, hurtbox layer at
  runtime, Paladin ability values, potion pickup, weapon damage after the re-key — NOT RUN.
- Planned with no suite code: QA-PLY-07 (dash spam), QA-PLY-08…10, QA-STATIC-16 / -17 (E-4 scan — done by hand
  today), QA-VIT-17 / -18 / -19, QA-ENT-18 / -19, QA-ITEM-13 / -14, QA-STATIC-14 / -15.
- Manual: QA-MAP-11 (B4 doors incl. Buff room), MAN-CMB-10, charters BC-20261201-01…06 (trap BUG-136).
- Break cases of hand-off §4 (dash timing distribution, override-controller dash, rooted / stunned dash,
  lethal hit before OnAction, hit during dash, Paladin Ultimate before / after) — none run.

## 7. Questions back to GD/PM

1. Re-run the missing groups today in an attended Editor (QA's recommendation), or wait for the next night run?
   Without it, none of today's P0 fix claims (BUG-137 runtime, dash BUG-130) can be verified.
2. NOTE-20261203-2 (2): is the potion's Mana `Value: 0` row intended (then QA baselines the QA-STATIC-09 line) or
   should the row be deleted from the asset?
3. NOTE-20261203-7: may `QAPlayerFlowRunner.ScenePath` move out of `Assets/QA/` (Dev-owned code), or should the
   runner preserve tracked files there?

## 8. Known-issue changes proposed

| Case | Map to / unmap from | Reason |
|---|---|---|
| QA-STATIC-13 | Unmapped from BUG-122 (done, `4ec3564a`) | Archer / Mage death clips now send `AnimationOnAction`; BUG-122 runtime half stays on QA-VIT-07 |
| QA-STATIC-03 | Remove the BUG-105 (`attackDamege`) and BUG-121 (`authoredModifiers`) finding entries after their status changes | Both findings are gone; the entries only produce a "says fixed — regression?" remark |
| QA-STATIC-09 | Map `modifier 0 has value 0` once NOTE-20261203-2 is triaged (or baseline it if by design) | Keeps a known data no-op from failing every run |
| QA-STATIC-02 / -10 | Keep FAIL | BUG-132 dead tier-50 row, claimed fix not complete |

## 9. Addendum: attended re-run 20261203-0907 (2026-12-03 09:07, owner asked for it)

Run `20261203-0907` on the owner folder (Editor closed, `-NoSprintMerge -UnityTimeoutMin 30`). The sprint HEAD was
`ddd92501`, and the game code is the same as `baa9c960`. Every group finished in 22 min with no hang. Result: exit 1,
PASS 220 / FAIL 7 / KNOWN 10 / SKIP 13 / OBSERVED 8, EditMode 101/101. QA commit `de283e8d` was pushed to
`qa/weekly-automation`. The runner again deleted the 3 tracked files `Assets/QA/Scenes/Test.meta` and
`Assets/QA/Scenes/Test/QAPlayerFlow.unity` (+ `.meta`). They were restored with `git checkout HEAD`, and the
owner folder is clean again on `pm/daily-review-2026-12-01` (NOTE-20261203-7 confirmed a second time).

The night hang (NOTE-20261203-6) did not reproduce in daytime. This supports the guess that the minimized or idle
night Editor stalls, and that game code is not the cause.

### Fix verification update (replaces the NOT RUN rows of section 3)

| Claimed fix | Case | Result |
|---|---|---|
| BUG-137 hurtbox layer 6 -> 7 | QA-ENT-08 x10 roles, QA-STATIC-08 | **PASS (RUNTIME)**: all 10 enemy roles hit the player and the player loses HP. This was FAIL in 20261202-1104. Eligible for Closed under DEC-001 |
| BUG-133 knockback wiring | QA-ENT-11 | **KNOWN (partial)**: the enemy now moves 0.08 in the take-damage state, so the wiring works. Strength is about 0.1 u against 0.3 u in the GDD, and bosses are not immune. Stays Open |
| Dash A4 / A5 (BUG-130) | QA-PLY-06.Paladin / .Archer / .Mage | **Correction 2026-12-03 10:40: TEST DEFECT, fix not judged.** `CaseDash` started measuring only after a 0.6 s entry watch and only while still in `PlayerDashState`; the dash (~0.4 s, exits on `AnimationEnd`) was already over, so the loop never ran and `farthest` stayed at its initial 0 (printed with `0.##`, so "0" only means < 0.005). The owner's manual dash works. Fixed in QA `d0e5d086` (samples every frame from the Space press, 4-decimal distance, timeline, peak speed; expected MoveSpeed × DASH_POWER × 0.167 s ± 0.3, exit ≤ 0.6 s); needs a re-run. Original text, now known wrong: **FAIL (RUNTIME)**: "dash moved the player only 0" on all 3 classes, at MoveSpeed 3.2. The symptom is identical to 20261202-1104, where it was KNOWN under BUG-130, so the claimed fix has no runtime effect in the harness. It is not a new regression. Root cause is open: either the game (velocity set on `AnimationOnAction` is cleared, or the dash direction is zero with no mouse aim in batch) or the harness (the A9 timing case is not yet coded). Needs a manual dash check in the Editor (MAN-PLY-08 / MAN-PLY-11) |
| E-4 recovery rows HP / Mana only | QA-ITEM-07, STATIC scan | PASS |
| D1 potion HP +24.1 | QA-ITEM-07 (test item) | PASS. The real potion asset is still not in any drop table (QA-ITEM-07.RealPotion is planned) |
| C1 death clip events | QA-STATIC-13, QA-VIT-07 | **PASS (RUNTIME)**: lethal damage enters PlayerDeathState and emits ON_PLAYER_DEATH |
| Rename migration | STAT-01..07, ITEM, ENT-13/14/16, ABL Paladin | PASS. QA-ABL-01 Paladin x4 PASS (was FAIL) |

### Remaining FAIL (7)

- **QA-PLY-06 x3**: dash, as above. Real (game or harness), tracked under BUG-130 / NOTE-20261203-3.
- **QA-ITEM-08**: "0 new source(s) for two pickups". This is a test defect: the case still expects one source per
  pickup, but owner decision N2 / DEC-006 says all items share one source. The S3a known-issue entry covers
  QA-ITEM-05 only. QA must rewrite or KNOWN-map QA-ITEM-08 (harness work already listed).
- **QA-STATIC-02 / -10**: BUG-132 residual (Depot Item 1 dead Rare row), FAIL on purpose.
- **QA-STATIC-09**: potion Mana row `Value: 0` (NOTE-20261203-2, section 4 Q6).

The flaky-suspect list (25) is the FFPPF pattern caused by the BUG-137 fix and the earlier runs. These cases are not flaky.

## 10. Addendum: dash re-run 20261203-1038 (after the CaseDash fix `d0e5d086`)

Run `20261203-1038` (owner folder, Editor closed, `-NoSprintMerge -UnityTimeoutMin 30`): compile OK, EditMode
101/101, PASS 215 / FAIL 5 / KNOWN 10 / SKIP 7 / OBSERVED 4, new FAIL 0, 11 min. QA commit `95209f05`. The owner
folder was clean before and after; no tracked file was deleted (the legacy scene is gone, DEC-012).

| Case | Result | Measured (from the Space press) |
|---|---|---|
| QA-PLY-06.Paladin | **PASS** | enter 0.017 s, exit 0.450 s, 1 entry, peak speed 8.0000, distance 1.4400 (expected 1.3360 ± 0.30) |
| QA-PLY-06.Archer | **PASS** | same as Paladin: 0.017 s / 0.450 s / 1 entry / 8.0000 / 1.4400 |
| QA-PLY-06.Mage | **FAIL** | enter 0.017 s, exit 0.450 s, 1 entry, **peak speed 0.0000, distance 0.0000** |

- Paladin and Archer: dash A4 / A5 verified at runtime (one dash per press, exits on `AnimationEnd` within 0.6 s,
  distance within tolerance; the 1.44 vs 1.336 gap is the frame quantisation of the 0.167 s window).
- Mage: the state enters and exits on the same timeline (so `AnimationEnd` fires), but the body never gets a
  velocity. The Mage dash clips are identical to the Archer ones (OnAction 0.1 s, OffAction 0.267 s, End 0.4 s, all
  8 directions) and `Mage.controller` uses the same dash blend tree; no cause found by reading. Open questions:
  whether `AnimationOnAction` reaches `PlayerDashState` for Mage, and whether the Mage case is affected by the
  Archer cases that run before it (Archer Kick-back Trap left the player stuck in `PlayerSkillWeaponState` for
  4 s). Needs the owner's manual dash with **Mage** and, if it works by hand, a harness check (run Mage first).
- Remaining FAILs are known: QA-ENT-11 (BUG-133 strength, 0.1 u), QA-ITEM-05 / -08 (stale per-item source,
  A20261202-21), Archer / Mage ranged and WIP abilities.

## 11. Addendum: Mage dash cause found, all classes PASS (run 20261203-1200)

The owner's manual Mage dash works, so QA probed the harness over three runs (`20261203-1059`, `-1111`, `-1146`).
For Mage, every input matched Paladin and Archer (dash vector (1, 0), `dashPower` 2.5, `MoveSpeed` 3.2, `CanMove`,
Dynamic body), the animator played `Mage_Dash_dir5`, `Dash()` was called and the hurtbox turned off on
`AnimationOnAction`, with no knockback, no damage and no leftover summon — yet the velocity was 0 right after.

**Cause (test defect):** the solid `QAProbeTarget` collider, left by the Archer ranged / ability cases at
(4.32, 3.20), sat 0.6 u to the right of the player after the Mage pick moved it to (3.72, 3.20). The dash ran into it
and stopped at once. Fixed in QA `28555644`: `CaseDash` parks the target 6 u below the player and logs its position.

| Case | Run `20261203-1200` |
|---|---|
| QA-PLY-06.Paladin | **PASS**: enter 0.017 s, exit 0.450 s, 1 entry, 1.2800 u |
| QA-PLY-06.Archer | **PASS**: enter 0.017 s, exit 0.450 s, 1 entry, 1.4400 u |
| QA-PLY-06.Mage | **PASS**: enter 0.017 s, exit 0.450 s, 1 entry, 1.2800 u |

Totals: PASS 216 / FAIL 4 / KNOWN 10 / SKIP 7 / OBSERVED 4, new FAIL 0, EditMode 101/101 (QA commit `1a970cf4`).
**Dash A4 / A5 (BUG-130) is verified at runtime on all three classes**; A20261202-3 can move BUG-130 to FIXED,
and to Closed once the max-duration guard (A20261202-26) is decided. The diagnostic notes stay in the case.
