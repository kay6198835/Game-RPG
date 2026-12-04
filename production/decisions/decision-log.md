# Decision Log

Every question that needs the owner lives here as `DEC-NNN` (`.claude/rules/handoff-protocol.md`).
Entries are added or changed only by `/daily-review` after approval. `/pm-daily` reads this file daily and
reports each open entry's age. Entry template: `.claude/docs/templates/daily/decision-entry.md`.

SLA: answer within 7 days · older than 14 days → top of the daily report · older than 28 days → decide, cut,
or record as accepted risk.

Migration: open bug-inbox notes marked "Needs owner" are proposed as `decision` approval items by the first
`/pm-daily` runs and land here once approved.

## Open

_None._

## Decided

### DEC-008 — Dash mechanics

| Field | Value |
|---|---|
| Raised | 2026-12-02 by owner (source: personal note 2026-12-02 §5–§6; approval item A20261202-8) |
| Decider | Owner (as GD / Dev) |
| Options | Recorded as decided in the 2026-12-02 check session (items A2, A3 / N8, A7, R1, R3) |
| Due | — |
| Status | Decided |
| Outcome | Dash power is the constant `DASH_POWER` 2.5 × MoveSpeed (≈ 1.33 u at MoveSpeed 3.2), so Root (MoveSpeed 0) blocks the distance. The dash moves between the OnAction and OffAction animation events and exits only on `AnimationEnd`. R1: death during a dash is applied after the dash ends (≤ 0.4 s late), accepted until the demo. R3: the redundant `IsDash` branch in `PlayerBasicState` stays — **amended 2026-12-04** (A20261203-2, option B): since DEC-013 that branch (`PlayerBasicState.cs:78`) must also check `playerMovement.CanDash`, so both dash entry points obey the cooldown / Root / lock rules (BUG-139). A7: no null checks between core components (permanent; a missing component is a setup bug). A2: final `DASH_POWER` value in the stat balance pass — 2026-12-03 |
| Follow-up | A20261202-14 (character-system GDD dash section), A2 balance pass (Sprint 26) |

### DEC-009 — Room spawn failures and room set

| Field | Value |
|---|---|
| Raised | 2026-12-02 by owner (source: personal note 2026-12-02 §6; approval item A20261202-9) |
| Decider | Owner (as GD) |
| Options | Recorded as decided (items B1, B2, B3, N7) |
| Due | — |
| Status | Decided |
| Outcome | B1: any spawn failure, or a combat / boss room that spawns 0 enemies, is a data bug — `LogError`, never auto-open the doors (B2 merged into B1). B3: no Puzzle or Secret rooms. N7: bonfires go in upgrade rooms; the Start-room bonfire is for testing only. 2026-12-03 addition (owner Q4): the Buff room must open on entry. Already true — `BuffRoom_PowerShrine` is authored as `RoomType.TreasureRoom` (`roomType: 4` in `Maze_Storage.asset`), which is in `AutoOpenRoomTypes` (`RoomGeneraterController.cs:300-305`); no code change. There is no separate Buff room type — 2026-12-03 |
| Follow-up | A20261202-4 (BUG-096 re-scope), A20261202-17 (map-system GDD: Buff room = TreasureRoom), QA-MAP-11 manual door check |

### DEC-010 — Demo UI scope

| Field | Value |
|---|---|
| Raised | 2026-12-02 by owner (source: personal note 2026-12-02 §6; approval item A20261202-10) |
| Decider | Owner (as GD / UX) |
| Options | Recorded as decided (items C3, C6–C10) |
| Due | — |
| Status | Decided |
| Outcome | C8: player input is disabled while any pausing panel is open. C9: gameplay key-rebinding rows are hidden for now. C10: minimap on; skill tree and EXP removed. C3 (between-room upgrade screen) deferred — the bonfire covers stat upgrades. C6 (pickup notification) and C7 (damage numbers) dropped — 2026-12-03 |
| Follow-up | A20261202-18 (ui-ux-flow doc), Sprint 26 backlog C8–C10 |

### DEC-011 — Items and coin for the demo

| Field | Value |
|---|---|
| Raised | 2026-12-02 by owner (source: personal note 2026-12-02 §6; approval item A20261202-11) |
| Decider | Owner (as GD) |
| Options | Recorded as decided (items D6–D9, N2, N6, E-2, E-5) |
| Due | — |
| Status | Decided |
| Outcome | D9: coin buys stats at the bonfire; no shop for the demo. N2: all permanent item modifiers share one source until the end of the demo (extends DEC-006). E-2: delete the `ResourceType` field and enum. D8: delete `PlatiumOre 0-5.asset`. N6: owner fixes the coin level-up. D6: dropped items tween from scale 0 to scale 5. D7: `CheckRate()` left as is, checked later. E-5: a hand-placed item without `SetDataItem()` is a setup error, not a bug — 2026-12-03 |
| Follow-up | A20261202-19 (item-system GDD), QA-ITEM-05 / -08 rewrite (A20261202-21) |

### DEC-012 — Owner test scene inside the QA scene folder

| Field | Value |
|---|---|
| Raised | 2026-12-03 by gdpm (source: NOTE-20261203-7; approval item A20261202-24) |
| Decider | Owner (as Dev) |
| Options | A: move `QAPlayerFlowRunner.ScenePath` out of `Assets/QA/Scenes/` · B: runner restores tracked files · C: accept a nightly restore · D (owner): delete the legacy tool |
| Due | — |
| Status | Decided |
| Outcome | D: the legacy player-flow probe (`Assets/Script/FastTest/QAProbe/`, 12 files) and its scene `Assets/QA/Scenes/Test/QAPlayerFlow.unity` were deleted — the probe was already ported to `Assets/QA/Runtime/Suites/QAPlayerFlowSuite.cs`. Commit `46c8fcf` on `origin/feature/fix-bug-sprint-25`; headless compile passes — 2026-12-03 |
| Follow-up | NOTE-20261203-7 resolved once `46c8fcf` reaches `sprint-25`; stale mentions in `qa-automation/cases/case-catalog.md`, `memory/project_state.md`, `production/qa/test-cases/s20-player-flow-manual-pending.md` |

### DEC-013 — Dash abuse rules (cooldown, Root, Stun)

| Field | Value |
|---|---|
| Raised | 2026-12-03 by gdpm (source: 02 §4 Q3; approval item A20261202-12) |
| Decider | Owner (as GD) |
| Options | (a) dash cooldown yes / no · (b) Root blocks the dash input yes / no · (c) Stun (`IMovement.Lock`) blocks the dash yes / no |
| Due | — |
| Status | Decided |
| Outcome | (a) yes — a dash cooldown is added; its value is set in the stat balance pass (A2). (b) yes — a rooted player cannot start a dash (no i-frames while rooted). (c) yes — a stunned / locked player cannot start a dash — 2026-12-03 |
| Follow-up | Done 2026-12-03: `PlayerMovement.CanDash` (no lock, MoveSpeed > 0, cooldown) gates `PlayerBasicState`; `DASH_COOLDOWN` 0.5 s placeholder (`3cbb1ebb`, merged into `sprint-25` `e0b4dfa5`); GDD dash section (A20261202-14); QA-PLY-07 / -10 (`5d9058f7`) |

### DEC-007 — 4th Archer skill

| Field | Value |
|---|---|
| Raised | 2026-12-01 by owner (source: personal note 2026-12-01 §7; approval item A20261201-12) |
| Decider | Owner (as GD) |
| Options | A: Barbed Arrow (projectile + Bleed tick, existing effect types) · B: Disengage Shot (back-dash + Blind arrow, movement inside an ability) · C: Mark & Execute (HuntersMark, bonus damage on a marked target, needs a new condition) |
| Due | 2026-12-08 |
| Status | Decided |
| Outcome | None of A / B / C. The Archer binds four abilities: Hawk Eye, Kick-back Trap, Volley and **Piercing Shot** on key 4 (`Slot: 3`), which replaces Rain Arrows (`a68c0873`). The 4th-skill task is dropped from S25-F1 — 2026-12-04 (approval item A20261203-5) |
| Follow-up | `class-abilities-archer-mage.md` (A20261203-16), Abilities v2 catalogue + AB-K1 / `(GDD)` folder cleanup (A20261203-15, carried A20261201-22) |

### DEC-014 — Stun producer for the DEC-013 (c) dash rule

| Field | Value |
|---|---|
| Raised | 2026-12-04 by gdpm (source: NOTE-20261204-2; 02 §4 Q2 of 2026-12-03; approval item A20261203-3) |
| Decider | Owner (as GD) |
| Options | A: add `Lock` / `Unlock` on a Stun status in `EffectReceiverBase` now (≈0.1d, Sprint 26) · B: record DEC-013 (c) as not applicable until a Stun ability exists |
| Due | — |
| Status | Decided |
| Outcome | B: no demo kit authors Stun and nothing calls `IMovement.Lock()`, so DEC-013 (c) is not applicable until the first Stun ability is built; the producer is built with that ability. QA tests Root and a direct `IMovement.Lock()` only — 2026-12-04 |
| Follow-up | `character-system.md` dash section Stun note (A20261203-18); NOTE-20261204-2 resolved by this decision |

### DEC-015 — `StatusType` on per-time vital effects

| Field | Value |
|---|---|
| Raised | 2026-12-04 by owner (source: personal note 2026-12-03 §7; 02 §4 Q3; approval item A20261203-4) |
| Decider | Owner (as GD / Dev) |
| Options | A: keep `OnValidate` forcing `StatusType.None` · B: allow a `StatusType` on per-time effects (`RecoveryReductionPerTimeForDuration`: Burn, ManaBurn, Bleed, Regeneration); instant effects stay None · C: allow on all stat effects |
| Due | — |
| Status | Decided |
| Outcome | B: per-time vital effects may carry a `StatusType` (they are statuses in the kit specs and the HUD status icons need one); instant effects keep None (AB-E13) — 2026-12-04 |
| Follow-up | Dev: remove the forced None in `RecoveryReductionPerTimeForDuration.OnValidate` (`:22-23`) and restore the status on the authored assets (Sprint 26 backlog); GDD AB-E13 (A20261203-17) |

### DEC-016 — Which runner copy the night QA run uses

| Field | Value |
|---|---|
| Raised | 2026-12-04 by qa (source: NOTE-20261204-5; 04 §7 of 2026-12-03; approval item A20261203-24) |
| Decider | Owner (as PM / Dev) |
| Options | A: always run the QA-branch copy of `run-weekly.ps1` · B: merge the QA branch into the owner branch before each run · C: keep the owner-branch copy |
| Due | — |
| Status | Decided |
| Outcome | B: the QA branch (`qa/weekly-automation`) is merged into the owner's working branch before each run, so the runner and `Assets/QA` fixes the QA stage made reach the copy that runs — 2026-12-04 |
| Follow-up | `/pm-daily` S3b: merge `origin/qa/weekly-automation` into the owner branch before the run (skill edit, owner — `.claude/skills/pm-daily/SKILL.md`); then re-test the visible-window change `5d9058f7` against NOTE-20261203-6; NOTE-20261204-3 (local-only QA merge, push rejected) to the QA backlog |

### DEC-001 — Bug status lifecycle: does "Fixed" need runtime confirmation before "Closed"?

| Field | Value |
|---|---|
| Raised | 2026-10-09 by owner (source: `.claude/rules/bug-inbox.md` › Bug status) |
| Decider | Owner (as PM) |
| Options | A: Fixed → Closed only after QA or playtest PASS (RUNTIME) · B: Fixed is final; Closed not used · C: keep current words, decide later |
| Due | 2026-10-16 (decided 54 days after raising) |
| Status | Decided |
| Outcome | **A** — a bug marked FIXED becomes Closed only after a QA run or playtest PASS (RUNTIME evidence). The daily pipeline's S3 fix-verification table supplies that evidence. On 2026-12-01 both claimed fixes (BUG-133, BUG-132) failed at runtime — 2026-12-02 (`/daily-review`, A20261201-3) |
| Follow-up | Update `.claude/rules/bug-inbox.md` › Bug status (done in `/daily-review` 2026-12-02) |

### DEC-002 — Stats panel key C

| Field | Value |
|---|---|
| Raised | 2026-11-15 by gdpm (source: NOTE-20261115-7; approval item A20261201-8) |
| Decider | Owner (as GD) |
| Options | A: restore the C toggle (`GameplayUIController.cs:79`) · B: no C key — change the docs |
| Due | 2026-11-22 |
| Status | Decided |
| Outcome | **B** — there is no stats-panel key; the stats panel opens only when the player interacts with a bonfire. The commented-out toggle stays out — 2026-12-02 |
| Follow-up | UI / input docs updated (A20261201-8); root `CLAUDE.md` › Input edited locally (untracked); NOTE-20261115-7 → Not a bug (by design) |

### DEC-003 — Enemy spawn state and death facing

| Field | Value |
|---|---|
| Raised | 2026-11-17 by qa (source: NOTE-20261117-4, run `20261117-1620`; approval item A20261201-9) |
| Decider | Owner (as GD) |
| Options | Spawn: A intended Move · B back to Idle. Death facing: A `AimPoint` intended · B face the attack direction |
| Due | 2026-11-24 |
| Status | Decided |
| Outcome | Spawn in `EntityMoveState` is **intended** (QA-ENT-09 expects Move). Death facing must follow the **attack direction** (toward the attacker), not the character's own `AimPoint` → defect BUG-138 — 2026-12-02 |
| Follow-up | BUG-138; QA-ENT-09 expectation = Move |

### DEC-004 — Despawn the player on death before Game Over

| Field | Value |
|---|---|
| Raised | 2026-11-22 by doc-sync (source: NOTE-20261122-1; approval item A20261201-10) |
| Decider | Owner (as GD) |
| Options | A: yes — hide / despawn the player on `ON_PLAYER_DEATH` before Game Over · B: no — the body stays |
| Due | 2026-11-29 |
| Status | Decided |
| Outcome | **A** — the player is despawned on death before the Game Over screen. `PlayerManager.Enable()` / `Disable()` (`:30-40,54-57`) are never called today, so this is not wired yet — 2026-12-02 |
| Follow-up | Part of S25-07 / S25-03 death → Game Over (BUG-087 / BUG-122); NOTE-20261122-1 → Triaged (owner task) |

### DEC-005 — `StatModifier.impactType` data on old assets

| Field | Value |
|---|---|
| Raised | 2026-11-23 by standup (source: NOTE-20261123-1 data half; approval item A20261201-11) |
| Decider | Owner (as Dev) |
| Options | A: re-save the assets so the YAML stores `impactType` · B: accept the default (Recovery) |
| Due | 2026-11-30 |
| Status | Decided |
| Outcome | Accept for now — all 7 assets without an `impactType` key are buffs / heals, so the default Recovery is correct today (`[SerializeField]` exists since `83800891`). Owner adds a sprint task to check and re-save them (S25-12), including `Gain For Time Effect` MagicDamage +100000 (test value?) and the two Paladin effects whose values are 0 (`Recovery Stat Effect`, Blessing `Paladin Recovery Reduction Stats Effect`; may relate to BUG-114) — 2026-12-02 |
| Follow-up | S25-12; NOTE-20261123-1 → Resolved in week (code half `83800891`) |

### DEC-006 — Owner rule Q5: permanent item modifiers share one source

| Field | Value |
|---|---|
| Raised | 2026-12-02 by qa (source: `04-qa-report.md` 2026-12-01 question 1; approval item A20261201-25) |
| Decider | Owner (as GD) |
| Options | A: intended design · B: defect — each item must be removable on its own |
| Due | 2026-12-09 |
| Status | Decided |
| Outcome | **A** — permanent item modifiers use the receiver as their source (`EffectReceiverBase.cs:72-75`, `00cc9e56`); no single item can be removed on its own. Timed statuses are their own source — 2026-12-02 |
| Follow-up | `stat-system.md` (A20261201-19); QA rewrites QA-ITEM-05 / -08 in the suite (A20261201-33, S25-13) |
