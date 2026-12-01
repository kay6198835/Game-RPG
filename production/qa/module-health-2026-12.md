# Module Quality Audit — December 2026

**Run**: 2026-12-01 (autonomous scheduled run — `pm-monthly-module-audit`; session date 2026-12-01,
day-of-month 1 passes the first-Monday guard although the date is a Tuesday — the Monday 22:00 slot fired late)
**Window**: `6c61ccdb` (2026-11-02, the November audit) → `origin/sprint-25` `f1c57564` (2026-12-01: today's
standup merged the owner's `1afb6586` "update dash system" into `a4136ef8`).
~62 non-merge commits touched `Assets/Script/`, `design/gdd/` or `docs/architecture/` (sprints 21-25).
**Evidence tier**: STATIC (code + docs read at `a4136ef8`; `1afb6586` read at its committed state).
Runtime and compile evidence is cited from bug files (automated QA runs up to `20261127-0228`).

**Autonomous-mode choices made**
- Module set re-derived from `systems-index.md`: `skill-ability-system.md` is now **Superseded** (v1 deleted
  from code in `6094aa10`, 2026-11-04) and is not scored. Two modules join: `abilities-v2-system.md` and
  `pathfinding-system.md` (both Reverse-documented 2026-11-13). **10 scored modules.** Reverse-documented
  modules are treated as *In Progress* (drift informational).
- `class-abilities-archer-mage.md` is still not in `systems-index.md` (November recommendation 8 not done);
  its code lives in Abilities v2 and is scored there.
- Scored inline, not one subagent per module, to keep the unattended run cheap (same choice as Oct / Nov).
- Bug status taken from the bug files' `**Status**` line. `open-bugs.md` lists BUG-092 as S1 because its
  `**Severity**` header was never lowered; its status line says S1 → S3 and NOTE-20261128-2 says it looks
  resolved — scored as S3. Inbox notes are cited but do not count toward thresholds.
- `1afb6586` reached `sprint-25` during this run (standup merge `f1c57564`); it is reviewed in
  NOTE-20261201-5, which records as an inbox note what the standup logged as prose in the daily plan.
- The PM worktree held the standup's uncommitted `sprint-25-daily-plan.md` edit; this run left it unstaged
  and untouched.
- No follow-up skill was run. Each flagged row says "Not run — requires owner decision".

## Module Scorecard

| Module | Status (index) | Verdict | Bugs (open, traced) | Tech Debt (open, traced) | Test Evidence | Top Finding |
|--------|----------------|---------|---------------------|--------------------------|---------------|-------------|
| animation-system.md | Designed | **HEALTHY** (watch) | 0 (BUG-122 death-clip events scored under character) | TD-016 | None (EditMode) | No code change under `Character/Player/Animation/`. Watch: BUG-122 — Archer / Mage Die clips carry no animation event at all; the event contract is this GDD's to own |
| character-system.md | Designed | **CRITICAL** | S1: BUG-087 (partial), BUG-108 (partial), BUG-122 (partial). S2: BUG-065, BUG-086, BUG-114, BUG-130. S3: BUG-111. S4: BUG-104, BUG-133, BUG-134 | TD-018, TD-019, TD-037, TD-041, TD-045 | None (EditMode); QA-auto RUNTIME (BUG-130 3/3 classes, BUG-135 fixed) | Death flow still has three S1 partials (Sprint 25 Must). Dash (BUG-130) soft-locks every class; the feature-branch fix `1afb6586` still leaves the hurtbox disabled if the state exits early (NOTE-20261201-5). GDD has 0 mentions of Dash, `EffectReceiverBase`, `ActiveStatus`, the investigate state or hit knockback push |
| weapons-system.md | Designed | **AT RISK** | S2: BUG-095 (partial), BUG-110 (deferred by owner). S3: BUG-103, BUG-127 | TD-006 | None | Improved inside the tier: BUG-105 fixed in data, BUG-125 fixed (RUNTIME), ranged damage settled and the GDD updated in the same day (`3a2659ce` → `20cf6ca5`). Mage bolt speed `1` (BUG-127, RUNTIME) is the visible one left |
| map-system.md | In Progress | **CRITICAL** | S1: BUG-096 (latent for committed rooms). S3: BUG-099 | TD-020, TD-024, TD-026, TD-027, TD-028 (TD-022 resolved; TD-025 / TD-032 look resolved, NOTE-20261201-4) | **Yes** — `RoomJsonTests`, `RoomModelTests`, `MapModelTests` (15 `[Test]`) | Big month: rooms load from `TextAsset` (Player builds), start / boss picked by `RoomType`, required room groups guaranteed, Shop / Rest / Treasure auto-open. Still CRITICAL on the threshold only: BUG-096's early returns in `EnemySpawner` (`SpawnRoom` / `SpawnBoss`) never emit `ON_OPEN_DOOR`; Puzzle / Secret rooms are not in `AutoOpenRoomTypes` (`RoomGeneraterController.cs:300-305`) |
| stat-system.md | Designed | **AT RISK** | S2: BUG-100 (NOTE-20261128-3: looks resolved by the status registry), BUG-113, BUG-114 | TD-038 | **Yes** — `StatSheetTests` (15), `StatPointSessionTests` (10) | `BaseStatsSO` split into data + `StatSheet` (`a0e250fb`) and A1 made `StatModifier.value` a magnitude with a serialized `impactType` (`83800891`). The GDD still names `authoredModifiers` and has no `ImpactType` / magnitude rule (NOTE-20261201-2) — routed to doc-sync on 2026-11-07, not done |
| enemy-spawn-system.md | **Approved** | **AT RISK** | S4: BUG-098. BUG-ES-2 (GDD row now stale — see finding) | TD-030, TD-031, TD-039 (accepted) | **Yes** — `RoomModelTests`, `MapModelTests` | Confirmed drift on the only Approved module: `5e4ddb06` made `EnemyManager` the spawn driver (`SpawnRoom` / `SpawnBoss`, boss from `MapModel`), but the GDD still says `EnemyManager` has no `Awake` / state and "neither driver routes through `EnemyManager`" (`:205`, `:382`, BUG-ES-2 row `:108`); 0 mentions of `SpawnBoss` (NOTE-20261201-1). `/consistency-check` owed since October |
| attack-speed-system.md | Designed | **HEALTHY** | 0 | — | N/A | Still not implemented: `StatType.AttackSpeed` read only by `GameConstants.cs:176` (display name) |
| item-system.md | Reverse-documented | **AT RISK** | S2: BUG-120 (partial — pickup RUNTIME PASS, null guard left). S3: BUG-123, BUG-131. S4: BUG-132 | TD-054 | **Yes** — `DepotItemTests` (8), `ItemEffectDataTests` (13) | BUG-121 fixed in data, BUG-117 fixed (RUNTIME). Coin effect still cannot be authored (BUG-123) |
| pathfinding-system.md *(new)* | Reverse-documented | **HEALTHY** | 0 | TD-034, TD-035 (deferred perf, ≤20 enemies) | **Yes** — `AStarTests` (20) | First month in the audit. `NavPath` rename fixed a build break (`d9776bb8`); tile-centre nodes, no corner cutting, line-walk check (`0e0dc874`). ADR-0006 still `Proposed` |
| abilities-v2-system.md *(new)* | Reverse-documented (owner-reviewed 2026-11-13) | **AT RISK** | S2: BUG-072, BUG-083. S3: BUG-068, BUG-079, BUG-092 (looks resolved, NOTE-20261128-2), BUG-118 (looks resolved), BUG-136 (half fixed, NOTE-20261201-3) | TD-040 (stale — v1 is deleted, NOTE-20261201-4) | **Yes** — `AbilityDefinitionTests` (8) | First month with a GDD. The most active module (Delivery / Payload split, `DamageEffect`, status registry B6, Trap / summon objects); GDD + changelog updated in the same commits (`85899a52`, `b001d78e`, `00cc9e56`, `83b8dd31`) — the healthiest doc discipline in the repo. Charge scaling (BUG-083) and summon targets (BUG-072) still open |

**Tally**: 2 CRITICAL (character, map), 5 AT RISK (weapons, stat, enemy-spawn, item, abilities v2),
3 HEALTHY (animation, attack-speed, pathfinding).

**Systemic, every module**: the first EditMode suite landed — `GameRPG.asmdef` + `Assets/Tests/EditMode/`
(`9c11c672`, 2026-11-12), **11 test files, 101 `[Test]`** covering map / room data, stat sheet, stat points,
items, A*, ability definitions, event manager and pooling. This is the first month any module has test
evidence. Still no tests for character, weapons or animation, and no PlayMode tests (the automated QA run
remains the RUNTIME source). TD-014 / TD-044 in the register still read "0 test files / 0 asmdef"
(NOTE-20261201-4).

## Change-Impact: Approved/Designed Modules Touched This Cycle

| Module | Status | Files Touched | Commit(s) | In-Scope? | Recommended Follow-Up | Run This Cycle? |
|--------|--------|---------------|-----------|-----------|-----------------------|-----------------|
| enemy-spawn-system.md | **Approved** | `System/Enemy/EnemyManager.cs`, `EnemySpawner.cs`, `Database-SO/Modal/MapModel.cs` | `5e4ddb06` feat(enemy) "EnemyManager under Room, direct spawn calls, MapModel boss"; `c613e641`; `d2d45973` "coding need check"; `06adc2a0` "update syntax and logic"; `1370136c` "fix bug add skill" | **Mixed** — `5e4ddb06` was the planned map restructure, but it changed the spawn driver this GDD describes and the GDD was only doc-truth-banner touched (`12c54655`). The other three are off-plan with no story ID | `/consistency-check` on `enemy-spawn-system.md` (owed since October); ADR-0002 (`EnemyManager` singleton) re-read against the new role | Not run — requires owner decision |
| character-system.md | Designed | ~60 files under `Character/**` + `Interface/INegativeReciver.cs`, `IEffectReceiver.cs`, `ICharacterInput.cs` | Dash: `f6921dc9`, `3b02df7d`, `91c42d79`, `be973605`, `8005d27e`, `67c188b3`, `1e5afb3c`, `1afb6586`; death: `4097be4c`, `1c3a34fc`, `49c58e35`; knockback `19540dff`; abilities work in `EffectReceiverBase`: `b001d78e`, `85899a52`, `8377ebaf`, `df9e98fe`, `bb142acc`, `00cc9e56`, `4067c1a1` "update animation mage ability" | **Mostly no** — the ability / status work (S24-F1) and dash / knockback (off-plan, "coding need check") reshaped the character's receivers and state machine; `8005d27e` caused the NOTE-20261121-1 "nothing can be damaged" S1 regression (BUG-135, since fixed). GDD not touched in the window | `/consistency-check` on `character-system.md`; `/architecture-review` for ADR-0005 (still `Proposed`) | Not run — requires owner decision |
| stat-system.md | Designed | `StatModifier.cs`, `StatModifierGroup.cs`, `VitalModifier.cs`, `StatSheet.cs` (new), `BaseStatsSO.cs`, `Stat.cs`, `PrimaryStatEntry.cs`, `DerivedStatFormula.cs`, `StatType.cs` | `a0e250fb` refactor(stats) (in scope, GDD banner `8a114568`); `83800891` feat(stats) A1 (abilities feature); `df9e98fe` "add status effect"; `25d869fb`, `f528c087`, `1370136c`, `6094aa10` (bug-fix batches) | **Mixed** — the split was stat work; A1 and the status effect were abilities work that changed modifier semantics (sign now from `ImpactType`) without a stat GDD edit | `/consistency-check` on `stat-system.md` (NOTE-20261201-2) | Not run — requires owner decision |
| weapons-system.md | Designed | `Weapon.cs`, `MeleeWeapon.cs`, `RangeWeapon.cs`, `WeaponHolderBase.cs` | `3a2659ce`, `073f2421`, `b9263280` (GDD `20cf6ca5`); `b92b6f2a` BUG-125; `38d40925` "paladin combo"; `1370136c`; `06adc2a0` | **Yes, mostly** — ranged damage and BUG-125 were weapon work and the GDD was updated the same day. `38d40925` / `06adc2a0` are small, untracked | None beyond the open bugs | — (not flagged) |

**Not flagged:** `animation-system.md` (no change in its code paths), `attack-speed-system.md` (not
implemented), `map-system.md`, `item-system.md`, `pathfinding-system.md`, `abilities-v2-system.md` (In Progress
or Reverse-documented — changes are informational).

**GDD / ADR files changed in the window:** `abilities-v2-system.md` (design + doc updates, 6 commits),
`weapons-system.md` (`20cf6ca5`, `e6c826e5`, `8a114568`), `stat-system.md` + ADR-0001 (`8a114568`, doc-truth),
`skill-ability-system.md` (`f6921dc9`, `1d05475a` — marked Superseded), `pathfinding-system.md` + ADR-0006 (new,
`f6921dc9`), ADR-0002 (`f6921dc9`), `systems-index.md` (`f6921dc9`), `map-system.md` / `enemy-spawn-system.md`
(`12c54655`, doc-truth). None is a design revision of an Approved GDD, so `/propagate-design-change` is not
indicated. ADR-0001 / 0002 / 0005 / 0006 are all still `Proposed`.

**Count: 3 cross-module impact flags** (1 Approved, 2 Designed).

## Trend vs. Previous Audit (2026-11)

| Module | Nov 2026 | Dec 2026 | Change |
|--------|----------|----------|--------|
| animation-system.md | HEALTHY | HEALTHY | ↔ |
| character-system.md | CRITICAL | CRITICAL | ↔ — BUG-116 fixed; BUG-122 (from NOTE-20261101-1) and BUG-130 new; BUG-135 regression came and went |
| weapons-system.md | AT RISK | AT RISK | ↔ — improving (BUG-105, BUG-125 fixed) |
| skill-ability-system.md | HEALTHY | — | retired (Superseded, v1 deleted) |
| map-system.md | CRITICAL | CRITICAL | ↔ — strong progress (TD-022 resolved, RoomType selection, first tests); BUG-096 still open |
| stat-system.md | AT RISK | AT RISK | ↔ — BUG-115, BUG-119, BUG-121 fixed; tests added; GDD drift persists |
| enemy-spawn-system.md | AT RISK | AT RISK | ↔ — new drift from `5e4ddb06`; `/consistency-check` still not run (3rd month) |
| attack-speed-system.md | HEALTHY | HEALTHY | ↔ |
| item-system.md | AT RISK | AT RISK | ↔ — BUG-117, BUG-121 fixed; BUG-120 partial |
| pathfinding-system.md | — | HEALTHY | new |
| abilities-v2-system.md | *(informational AT RISK)* | AT RISK | first scored month |

Net: 0 tier changes, 1 retired, 2 new. CRITICAL count 2 → 2. November recommendations checked:
1 (serialized-rename guard) **done** — `.githooks/pre-push` runs `static-check.sh` (TD-048 / TD-051, S21-09);
2 (BUG-096/097) half — BUG-097 no longer open, BUG-096 open (latent); 3 (death) partly — BUG-122 filed and
partly fixed, still Sprint 25 Must; 4 (BUG-116) **done in code**, Player build still not run; 5 (ADR reviews)
not done; 6 (`character-system.md` / `stat-system.md` updates) not done; 7 (enemy-spawn `/consistency-check`)
not done; 8 (`class-abilities-archer-mage.md` in the index) not done.

## New Bugs / Debt Found This Cycle

Recorded as notes in `production/qa/bug-inbox.md` (Source `module-audit`, no bug IDs — `/weekly-wrapup`
triages on Saturday):

- **NOTE-20261201-1** (S4, STATIC) — `enemy-spawn-system.md` (Approved) is stale against `5e4ddb06`:
  `EnemyManager` now drives `SpawnRoom` / `SpawnBoss`; GDD `:108`, `:205`, `:382` say otherwise; no `SpawnBoss`.
- **NOTE-20261201-2** (S4, STATIC) — `stat-system.md` still names `authoredModifiers` (`:108`, `:117`) and has no
  `ImpactType` / magnitude rule from A1 (`83800891`); NOTE-20261103-3 was routed to doc-sync on 2026-11-07 and
  is still not reflected.
- **NOTE-20261201-3** (S3, STATIC) — BUG-136 triage hint: the `LayerMask` vs layer compare is fixed
  (`9f90b230`, `Trap.cs:26`); the null-`_context` half (scene instance never `Launch()`ed) is not addressed.
- **NOTE-20261201-4** (S4, STATIC) — tech-debt register entries stale against code: TD-014 / TD-044 (tests +
  asmdef now exist), TD-025 (start / end by `RoomType`), TD-032 (`Maze_Load_Room` deleted), TD-040 (v1
  deleted), TD-006 (`SlashAbility.cs` deleted).
- **NOTE-20261201-5** (S3, STATIC) — review of the dash fix `1afb6586` (merged as `f1c57564`): `Exit()` still never
  re-enables the hurtbox, `TryGetCapability` result unchecked, three unguarded `Debug.Log` concatenations in
  `Enter()`. Relates to BUG-130 and NOTE-20261121-2.

Existing items re-seen, not re-filed: BUG-096 (the `AutoOpenRoomTypes` / spawn early-return shape is already
in its 2026-11-20 triage block), BUG-092 / BUG-118 / BUG-100 / BUG-126 (open triage hints NOTE-20261128-2..4).

## Recommended Actions Next Cycle

1. **Finish the death flow (character, CRITICAL):** BUG-122 + BUG-086 + BUG-065 are Sprint 25 Must; then
   BUG-087 (Game Over / `ON_PLAYER_DEATH` subscriber). These three S1 partials are what keeps character CRITICAL.
2. **Close BUG-096 with one guard:** in `EnemySpawner.SpawnRoom()` / `SpawnBoss()` emit `ON_OPEN_DOOR` on every
   early return (fix direction already in the bug file). That alone would move map out of CRITICAL.
3. **Restore the hurtbox in `PlayerDashState.Exit()`** before calling BUG-130 done (NOTE-20261201-5; the
   fix is already merged), then re-run the automated QA dash cases for BUG-130.
4. **Run `/consistency-check` on `enemy-spawn-system.md`** — the only Approved module, owed for three months,
   now with concrete drift (NOTE-20261201-1). If the owner prefers, downgrade it from Approved to Designed.
5. **Doc-sync pass on `stat-system.md` and the tech-debt register** (NOTE-20261201-2, NOTE-20261201-4) — both
   are mechanical and have been carried.
6. **Write EditMode tests for the character receivers** (`VitalStatsBase` recovery clamp, `EffectReceiverBase`
   status expiry) — the suite now exists, and the two CRITICAL / most-churned modules have none.
7. **ADR reviews** (`/architecture-review`): ADR-0005 (character composition) and ADR-0006 (pathfinding) out of
   `Proposed`; ADR-0002 re-checked against `EnemyManager`'s new spawn role.
8. **Add `class-abilities-archer-mage.md` to `systems-index.md`** (carried from November) and lower BUG-092's
   `**Severity**` header so `open-bugs.md` stops counting it as S1.
