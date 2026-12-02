# Decision Log

Every question that needs the owner lives here as `DEC-NNN` (`.claude/rules/handoff-protocol.md`).
Entries are added or changed only by `/daily-review` after approval. `/pm-daily` reads this file daily and
reports each open entry's age. Entry template: `.claude/docs/templates/daily/decision-entry.md`.

SLA: answer within 7 days · older than 14 days → top of the daily report · older than 28 days → decide, cut,
or record as accepted risk.

Migration: open bug-inbox notes marked "Needs owner" are proposed as `decision` approval items by the first
`/pm-daily` runs and land here once approved.

## Open

### DEC-007 — 4th Archer skill

| Field | Value |
|---|---|
| Raised | 2026-12-01 by owner (source: personal note 2026-12-01 §7; approval item A20261201-12) |
| Decider | Owner (as GD) |
| Options | A: Barbed Arrow (projectile + Bleed tick, existing effect types) · B: Disengage Shot (back-dash + Blind arrow, movement inside an ability) · C: Mark & Execute (HuntersMark, bonus damage on a marked target, needs a new condition) |
| Due | 2026-12-08 |
| Status | Open — carried 2026-12-02: owner does not know the detailed mechanics yet; decide after Hawk Eye / Piercing Shot are bound |
| Outcome | — |
| Follow-up | `class-abilities-archer-mage.md`, Abilities v2 AB-K1 table (A20261201-22) |

## Decided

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
