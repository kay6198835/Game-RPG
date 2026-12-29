# Documentation Changelog

Every documentation change in this project, with the code change that caused it.

**Why this file exists.** Between 2026-08-22 and 2026-09-09 four structural changes landed in
`Assets/Script/` with no documentation update. By 2026-09-11 that had produced 23 drifted and
9 outdated living documents, including rules files that instructed contributors to write code
that would not compile. This log exists so a documentation change is never again silent about
which code change caused it.

**Conventions used here**
- Every entry names the **cause** (a commit, a file, or a verified source read), not just the effect.
- **Nothing is hard-deleted.** Outdated documents move to `docs/archive/` with a `⚠️ DEPRECATED`
  banner and their original content untouched.
- Dated snapshots (sprint logs, retros, triage reports, playtests) are **historical records** and
  are never rewritten — they were accurate on their own date.

---

## 2026-12-29 — Ability cooldowns tick in the alive state

**Cause.** `AbilityHolderBase.Processing()` is called only by the alive state of each character. Owner decision
2026-12-29, applied directly instead of through `/daily-review`. Evidence: STATIC.

| Document | Change |
|---|---|
| `design/gdd/abilities-v2-system.md` (+ changelog) | AB-CD3 rewritten, AB-CD4 implemented; AB-H3, EC-22, AC-38, AC-39, rule index |
| `docs/systems/abilities/README.md`, `CHANGELOG.md` | Who ticks |
| `docs/diagrams/ability-system-diagrams.md`, `character-architecture-diagrams.md` | `Processing()` moved to the alive state |
| `.claude/rules/weapon-skill-code.md` | Only the alive state ticks cooldowns |

---

## 2026-12-29 — QA stage removed from the daily pipeline

**Cause.** Owner request: `6d375501` deleted `Assets/QA/`, `qa-automation/` (runner, cases, reports) and the QA
documents, so the pipeline's QA stage had nothing to run. Stages are now S0–S2; fixes are verified by the owner's
playtest sheet only.

| Document | Change |
|---|---|
| `.claude/docs/daily-pipeline-protocol.md`, `.claude/skills/pm-daily/SKILL.md` | S3 removed, S4 folded into S2, no QA branch merge |
| `.claude/rules/handoff-protocol.md` | QA role, H2 and H3 removed; Dev owns `Assets/Tests/` and `production/qa/playtests/` |
| `.claude/rules/bug-inbox.md`, `.claude/docs/pm-routine-protocol.md` | RUNTIME evidence = filled playtest sheet |
| `.claude/skills/daily-review/`, `dev-daily/`, `weekly-wrapup/` | QA inputs, `qa-known-issue` type and QA digest line removed |
| `.claude/docs/templates/daily/` | `handoff-to-qa.md`, `qa-report.md` deleted; `gdpm-report`, `dev-report`, `personal-note` updated |
| `production/daily/README.md`, `production/plans/pm-daily-migration.md` | File table updated; plan banner added |
| `.claude/rules/prototype-code.md`, `docs/tech-debt-register.md` (TD-014), `production/ui/status-effect-icons/engine-notes.md`, `.graphifyignore` | Pointers to the deleted `Assets/QA/` removed |
| `production/qa/bug-inbox.md` | NOTE-20261229-1: CombatTest scope misses `RoomGridController` (kept from the deleted `dev-change-notes-2026-12-25.md`) |

---

## 2026-12-29 — Ability slots are player-only; boss abilities documented

**Cause.** `b12f9f78`, `a3b405e0` (PR kay6198835/Game-RPG#86, merged into `origin/feature/boss-lich` as `0e751310`):
`AbilityHolderBase` holds a list, `AbilitySlot` stays with the player, `BossData` references its abilities. Owner
request 2026-12-29, applied directly instead of through `/daily-review`. Evidence: STATIC.

| Document | Change |
|---|---|
| `design/gdd/abilities-v2-system.md` (+ changelog) | AB-D4 slots player-only, AB-N3 list order, new AB-N9 (boss) and AC-51, line references |
| `docs/architecture/adr-0005-unified-character-contract.md` (+ changelog) | Amendment 4 |
| `docs/systems/abilities/README.md`, `CHANGELOG.md` | "Who owns which abilities", how to add a boss skill or a player slot |
| `docs/systems/{character,enemy,ui}/README.md`, `CHANGELOG.md` | Holder row, enemy order, hotbar source |
| `docs/ui/ui-ux-flow.md` (+ changelog) | Cooldown event owner, `HotbarSlots` |
| `docs/diagrams/ability-system-diagrams.md`, `character-architecture-diagrams.md` (+ changelogs) | Holder classes, `BossData` |
| `.claude/rules/weapon-skill-code.md`, `scriptableobject-data.md` | Holder table, "never add a slot for an enemy or a boss", `BossData` |

---

## 2026-11-28 — Doc-truth pass: room JSON TextAsset, StatModifier magnitude, abilities code table (HEAD `d7105421`)

**Cause.** `7a41d7c4` (room JSON from `TextAsset`, Bug #15 / TD-022), `070bc0a5` (build clean-up: TMP examples,
`FasTestEnemyDeath`, test scenes moved), `df9e98fe` + `83800891` (`StatModifier` magnitude + `impactType`,
`vitalModifiers` removed), `f2a580b2` / `bb142acc` / `00cc9e56` (abilities runtime folder rename, `ActiveStatus`,
`SourceEffect` deleted). Routine `pm-weekly-doc-truth`; claim sweep `production/qa/doc-truth-2026-11-28.md`
(483 claims, 61 STALE — 59 carried, 2 new, both fixed).

| Document | Change |
|---|---|
| `docs/systems/map/README.md`, `CHANGELOG.md`, `room-generation-architecture.md` | Room JSON read from `RoomFile.roomJson`; Bug #15 row → fixed in code, Player build pending |
| `design/gdd/map-system.md` (+ changelog) | Bug #15 paragraph, edge case row, acceptance note re-synced; old text kept as `*Was:*` |
| `design/gdd/enemy-spawn-system.md` (+ changelog) | Note: `FasTestEnemyDeath.cs` deleted, `EntityDeathState` is the only `ON_ENEMY_DEATH` emitter |
| `docs/tech-debt-register.md` (+ changelog) | TD-022 → RESOLVED IN CODE, close after a Player build |
| `production/demo-checklist.md` | Item 3 "Build-safe room JSON" removed (done in code, `7a41d7c4`) and folded into the Player build item; items renumbered 1-12 |
| `docs/systems/stats/README.md`, `CHANGELOG.md` | `StatModifier` (magnitude, `impactType`), `StatModifierGroup` (`statsModifiers` only), `VitalModifier.cs` (enum only), sign rule in `ApplyModifiers` |
| `docs/systems/abilities/README.md`, `CHANGELOG.md` | Code table: `ActiveStatus`, `SpawnMonoEffect/`, `SpawnMono/Trap`, `SourceEffect` deleted, `Conditions/` gone |
| `docs/systems/items/README.md`, `CHANGELOG.md` | BUG-100 row: shared-source text replaced by the B6 per-status source; status Open per file |
| `.claude/rules/prototype-code.md` | Test scene folder `Assets/Scenes/Test/` → `Assets/QA/Scenes/Test/` |
| `memory/project_state.md` | Delta 2026-11-22 → 2026-11-28 (R62-R67) |
| `production/qa/bug-inbox.md` | NOTE-20261128-2 (BUG-092 / BUG-118), -3 (BUG-100), -4 (BUG-126) — triage hints, no status change |

**Notable.** Root `CLAUDE.md` is untracked since `c40da7b8` (2026-11-23), so its index lines were not edited.
Three open bugs look resolved in code by this week's commits (BUG-100, BUG-118, BUG-126) and BUG-092's residual
has been gone since `51f8d2d4` (2026-10-12) — left for Saturday triage. `docs/architecture/effect-source-plan.md`
still describes the deleted pooled `SourceEffect` (superseded plan, not a living doc — left).

## 2026-11-28 — Status registry (B6) documented (`sprint-24`)

**Cause.** Code `bb142acc` (status registry) and `00cc9e56` (cleanup on death) had no rule or README section yet; GDD OQ-4 still read "pending". Owner decisions B6 (2026-11-27/28). Evidence: STATIC.

| Document | Change |
|---|---|
| `design/gdd/abilities-v2-system.md` | AB-E22 added; AB-E20 point 7; two catalogue rows; OQ-4 note; rule index |
| `design/gdd/changelog/abilities-v2-system.CHANGELOG.md` | Entry for the above |
| `docs/systems/abilities/README.md` | New section "Status registry (B6)"; tick / mixed-status lines; migration table marked withdrawn; tick Open issues row struck through |
| `docs/systems/abilities/CHANGELOG.md` | Entry for the above |
| `design/balance/status-debuff-stat-combos.md` | Stacking / shared-asset rule for game design |

---

## 2026-11-28 — AB-E9…E11 withdrawn (`sprint-24`)

**Cause.** Owner decision 2026-11-28: status stays on each effect (auto-fill, AB-E13), direction per row (AB-E12), no validation, items have no status. No code change. Evidence: STATIC.

| Document | Change |
|---|---|
| `design/gdd/abilities-v2-system.md` | AB-E9, E10, E11 → WITHDRAWN (text kept); rule index |
| `design/gdd/changelog/abilities-v2-system.CHANGELOG.md` | Entry for the above |
| `docs/systems/abilities/README.md` | "Status" points 2–7 replaced by points 2–4; old points kept as *Was* |
| `design/balance/status-debuff-stat-combos.md` | "How to use" bullet on `StatusType` rewritten; old text kept as *Was* |

---

## 2026-11-28 — AB-E20 revised, AB-E21 / AB-S12 added; SourceEffect removed (`sprint-24`)

**Cause.** Owner decisions 2026-11-28: statuses cleared only on death (item 20), Max HP change behaviour kept (item 19), caster stats read at hit (item 18), `SourceEffect` removed (Q5). Code changed in the same working tree (`EffectReceiverBase`, `StatusStatsEffect.cs`, two prefabs, `SourceEffect` deleted). Evidence: STATIC.

| Document | Change |
|---|---|
| `design/gdd/abilities-v2-system.md` | AB-E20 rewritten (old text kept as *Was*); AB-E21, AB-S12 added; rule index |
| `design/gdd/changelog/abilities-v2-system.CHANGELOG.md` | Entry for the above |
| `docs/systems/abilities/README.md` | Open issues row on `EffectReceiverBase` leak / `SourceEffect`: 2026-11-28 state appended |
| `docs/systems/abilities/CHANGELOG.md` | Entry for the code change |
| `qa-automation/cases/dev-change-notes-2026-11-28.md` | Addendum: cleanup on death, `AdjustMaxStats` source |

---

## 2026-11-28 — Status config: AB-E13 aligned with the code (`sprint-24`)

**Cause.** GDD AB-E13 said "no auto-fill" (`[PLANNED]`), but `StatsEffectBase.OnValidate` still auto-fills and the owner kept it (2026-11-26). Owner asked to fix the docs (2026-11-28). Evidence: STATIC.

| Document | Change |
|---|---|
| `design/gdd/abilities-v2-system.md` | AB-E13 rewritten (auto-fill kept as a helper, no validation, misfit = game-design error), no longer `[PLANNED]`; rule index PLANNED 14 → 13. Old wording kept as *Was* |
| `design/gdd/changelog/abilities-v2-system.CHANGELOG.md` | Entry for the above |
| `docs/systems/abilities/README.md` | "Status" point 1 and the Burn / Poison Open issues row; old wording kept as *Was* |
| `docs/systems/abilities/CHANGELOG.md` | Entry for the above |
| `design/balance/status-debuff-stat-combos.md` | "How to use" block: auto-fill note added; old wording kept as *Was* |

---

## 2026-11-26 — Abilities changelog: Exit transitions deleted (`sprint-24`)

**Cause.** The state → Exit transition deleted from 4 spawn effect controllers (was only Has Exit Time off in `6dd66791`).

| Document | Change |
|---|---|
| `docs/systems/abilities/CHANGELOG.md` | Entry for the above |

**Findings.** STATIC only (no Unity).

## 2026-11-26 — Abilities changelog: spawn effect controllers (`sprint-24`)

**Cause.** `m_HasExitTime` 1 → 0 on the Exit transition of 4 spawn effect controllers.

| Document | Change |
|---|---|
| `docs/systems/abilities/CHANGELOG.md` | Entry for the above |

**Findings.** STATIC only (no Unity).

## 2026-11-26 — Abilities changelog: Consecrate clip loop fix (`sprint-24`)

**Cause.** 16 `Paladin_Consecrate_State1/3` clips (no loop, padded end) and `Paladin.controller` Activate → Cast exit time.

| Document | Change |
|---|---|
| `docs/systems/abilities/CHANGELOG.md` | Entry for the above |

**Findings.** STATIC only (no Unity).

## 2026-11-26 — Abilities: StatModifier sign rule A1 (`sprint-24`)

**Cause.** Owner decision 2026-11-26 (session item A1) and its code in the working tree: `StatModifier.impactType`
serialized again, `value` a magnitude in 0…999; `StatSheet.ApplyModifiers` and `QAEnemySuite.Items` read the sign from `ImpactType`; owner commit `8377ebaf`
(`AdjustCurrentStats` through `Utility.ModifierStatsCalculate`, percent of the current value).

| Document | Change |
|---|---|
| `design/gdd/abilities-v2-system.md` | AB-E12 rewritten (no longer `[PLANNED]`), AB-E11 note, rule index PLANNED 15 → 14; OQ-4 note (Casting = power build-up, `SpawnSummonEffect.TryCast` no longer spawns) |
| `design/gdd/changelog/abilities-v2-system.CHANGELOG.md` | Entry; the earlier 2026-11-26 entry now names commit `85899a52` |
| `docs/systems/abilities/README.md` | Open issues row for `impactType`; "Values and sign" block rewritten |
| `docs/systems/abilities/CHANGELOG.md` | Entries (A1; `SpawnSummonEffect.TryCast` + RainArrows clips); the earlier 2026-11-26 entry now names commit `85899a52` |

**Findings.** STATIC only (no Unity).

## 2026-11-26 — Abilities: Delivery / Payload decisions (`sprint-24`, `85899a52`)

**Cause.** Owner decisions 2026-11-26 (session) and the code they produced in the working tree: `DeliveryEffectBase`,
`PayloadEffectBase`, `SelfApplyEffect` (new), `SubEffects` moved off `AbilityEffectDefinition`, `EffectReceiverBase.IsDead`,
`DamageEffect` recipient default; Blessing / Avatar of Light assets rewired. Not committed — the owner commits once the
open items A1 (`StatModifier` sign flow) and B6 (status registry key) are decided.

| Document | Change |
|---|---|
| `design/gdd/abilities-v2-system.md` | AB-E15…E20 added; AB-E5, AB-E6, catalogue, Tuning Knobs, AC-49, AC-50, rule index; notes on AB-E11 and OQ-4 |
| `design/gdd/changelog/abilities-v2-system.CHANGELOG.md` | Entry for the above; the two 2026-11-25 entries now name commit `b001d78e` |
| `docs/systems/abilities/README.md` | Code table; "Delivery and Payload" block; Open issues rows for `impactType` and `EffectReceiverBase` |
| `docs/systems/abilities/CHANGELOG.md` | Entry; the two 2026-11-25 entries now name commit `b001d78e` |

**Findings.** STATIC only (no Unity). README header "Last verified" left at 2026-11-05 — no full re-verification was done.

## 2026-11-22 — Doc-truth pass after the 2026-11-21 wrap-up (HEAD `1e5afb3c`)

**Cause.** Code on `sprint-23` since `d0d814b6`: `c613e641` (enemy investigate), `0e0dc874` (pathfinding grid
rules), `49c58e35` / `06adc2a0` (death flow), `19540dff` (knockback), `be973605` (player spawned through the
pool), `8005d27e` (`INegativeReceiver<TCore>` split — BUG-135), `67c188b3`, `1e5afb3c` (dash). Claim sweep:
`production/qa/doc-truth-2026-11-22.md`.

| Document | Change |
|---|---|
| `CLAUDE.md` | Last-updated line; Code map "9 states" → "10 states" |
| `docs/systems/character/README.md` + `CHANGELOG.md` | Receiver interface (BUG-135), pooled player spawn, `PlayerDashState`, death event on `AnimationOnAction`, Open issues re-aligned to bug files |
| `docs/systems/enemy/README.md` + `CHANGELOG.md` | State list + "Hit from out of view" paragraph (`EntityInvestigateState`) |
| `docs/systems/pathfinding/README.md` + `CHANGELOG.md` | "Grid rules" paragraph (tile centres, `FloorToInt`, corner rule, `IsLineWalkable`) |
| `docs/systems/dependency-injection/README.md` + `CHANGELOG.md` | Player spawn row: `IObjectPoolService.Spawn()`; `Enable()` / `Disable()` have no caller |
| `docs/systems/event-system/README.md` + `CHANGELOG.md` | `ON_PLAYER_DEATH` producer row |
| `memory/project_state.md` | Delta 2026-11-15 → 2026-11-22 |

**Findings.** `CLAUDE.md` › Architecture "single implementer `NegativeReceiverBase`" is false while BUG-135 is
open — left (it states the intended contract; CLAUDE.md edits are limited to index lines). New inbox note
NOTE-20261122-1. `open-bugs.md` content already matches `bug-id.sh open` (audit "STALE" was line endings only).

## 2026-11-19 — UI end-of-run flows: player death, boss death (`feature/fix-bug-sprint-23`)

**Cause.** `49c58e35` made `ON_PLAYER_DEATH` fire once; owner asked for the death UI flow to be documented and for
a call that returns to the main menu after the boss dies. Code: `UIEvents.RequestReturnToMainMenu()` +
`GameplayUIController.OnReturnToMainMenu()`.

| Document | Change |
|---|---|
| `docs/ui/ui-ux-flow.md` | New 6.4 (player death → Game Over) and 6.5 (boss death → interact → main menu); per-frame death wording removed; `UIEvents` row updated |
| `docs/ui/changelog/ui-ux-flow.CHANGELOG.md` | Entry for the above |

---

## 2026-11-19 — CLAUDE.md holds no data; owner files + commit gate (`sprint-23`)

**Cause.** Owner review of the first cut: CLAUDE.md still copied bugs (23 rows), the EventID table and the
demo checklist, and `@docs/engine-reference/unity/VERSION.md` added 118 lines to every session (~394 lines
loaded). The 300-line limit was an instruction to the model only, applied to `/doc-sync` only. Official
Claude Code guidance (`code.claude.com/docs/en/memory`): under 200 lines; imports count.

| Document | Change |
|---|---|
| `CLAUDE.md` | 253 → 107 lines, no `@import`. Summaries + paths only: "Where things live" table, folder → doc code map, conventions, one-line current state |
| `production/qa/open-bugs.md` | New — generated by `bash .claude/scripts/bug-id.sh open`; never edited by hand |
| `production/demo-checklist.md` | New — owner of the open demo items (moved out of CLAUDE.md) |
| `docs/systems/event-system/README.md` | Spawn row: `ON_GET_SPAWN_POSITIONS` unused since 2026-11-18 |
| `.claude/scripts/bug-id.sh` | New `open` command; audit §3 flags bug rows copied into CLAUDE.md, §4 checks open-bugs.md is current |
| `.claude/hooks/validate-commit.sh` | Blocking gate: CLAUDE.md being committed + its imports > 200 lines → exit 2 (watched failing at 257 and 108+118; reads the working copy when the same command stages it) |
| `.claude/skills/doc-sync/SKILL.md` | Phase 5a: data goes to owner files; CLAUDE.md edits limited to the Last-updated line, code map, one-line summaries; budget 200 |
| `.claude/skills/weekly-wrapup/SKILL.md` | Regenerate open-bugs.md after triage; update the one CLAUDE.md "Bugs:" line |
| `.claude/skills/module-quality-audit/SKILL.md` | Bug density reads open-bugs.md, not a CLAUDE.md table |
| `.claude/skills/setup-engine/SKILL.md` | Project override: engine data to VERSION.md / technical-preferences.md, no import in CLAUDE.md |

## 2026-11-19 — CLAUDE.md cut to a current-state index (`sprint-23`)

**Cause.** Setup audit 2026-11-19 (`~/.claude/audits/2026-11-19-audit.md`, finding 1): root `CLAUDE.md` was
1,682 lines (~52k tokens, ~31% of every session's starting context). Most of it was dated "Previous entry"
blocks, `*Was:*` notes and a 128-row bug table duplicating `production/qa/bugs/`. `/doc-sync` prepended a
new block every pass, so the file grew by design.

| Document | Change |
|---|---|
| `CLAUDE.md` | Rewritten to 253 lines: overview, environment, where-the-truth-lives table, folder-level layout, architecture summaries, EventID table, conventions, open S1/S2 bugs only (23 rows, statuses from the bug files, `bug-id.sh audit` clean), open demo items. `@docs/engine-reference/unity/VERSION.md` import moved to column 0 |
| `docs/archive/CLAUDE-history-2026-11-19.md` | New — verbatim copy of the old file with an archive header |
| `.claude/skills/doc-sync/SKILL.md` | Phase 1/2/3/5a/6 and write rules: update CLAUDE.md in place, no Previous-entry blocks, delete FIXED bug rows and done demo items, layout at folder level, 300-line budget check in the verdict |
| `production/qa/bug-inbox.md` | NOTE-20261119-1: ShootSpirit assets deleted in `e6c826e5`, BUG-073 / BUG-090 still Open |

## 2026-11-18 — CLAUDE.md session entry for the map / spawn restructure (`sprint-23`)
- **Cause:** owner request; read at `sprint-23` `e7a76186`.
- `CLAUDE.md` — new "Last updated" entry (2026-11-18 session); Repository Layout (`RoomGeneraterController`, `LevelManager`, `EntityDeathState` emits on `OnActivate`, `Data/Json/Room/` start / boss content); Map flow (Bug #13 teleport line was stale); Known Bugs rows #16 / BUG-096 / BUG-097 got dated session notes (statuses unchanged, per the bug files); Coding Conventions (`LevelManager` no longer a singleton or in DI).

## 2026-11-18 — Map README refreshed (`sprint-23`)
- **Cause:** owner request; read at `sprint-23` `7e6e2156`.
- `docs/systems/map/README.md` — brought in line with the 2026-11-18 code and room data; `docs/systems/map/CHANGELOG.md`.

## 2026-11-18 — Room generation architecture doc refreshed (`sprint-23`)
- **Cause:** owner request; source read at `sprint-23` `3015e9cf`.
- `docs/systems/map/room-generation-architecture.md` — rewritten to the current code and room data; `docs/systems/map/CHANGELOG.md`.

## 2026-11-18 — Champion / Bonfire moved to the start room (`sprint-23`)
- **Cause:** owner request — room data follow-up to the type-based start / end placement.
- `docs/systems/map/CHANGELOG.md`.

## 2026-11-18 — RoomGeneraterController cleanup (`sprint-23`)
- **Cause:** owner-approved removal of redundant fields / dead code in `RoomGeneraterController` and `LevelManager`.
- `CLAUDE.md` — Repository Layout (`LevelManager`), Map / Dungeon Generation flow.
- `docs/systems/map/room-generation-architecture.md` (components table, §2 flow, §6), `docs/systems/map/CHANGELOG.md`.

## 2026-11-18 — Start / end rooms by RoomType, required room groups (`sprint-23`)
- **Cause:** owner request — fix the BUG-097 placement in code and guarantee a Shop and a support / special room per run.
- `CLAUDE.md` — Map / Dungeon Generation flow (Known Bugs rows unchanged: status is the triage's call).
- `docs/systems/map/room-generation-architecture.md` (§2 flow, §6 weaknesses), `docs/systems/map/README.md`, `docs/systems/map/CHANGELOG.md`; inbox note for the triage.

## 2026-11-18 — Per-run room list runtime only, Maze_Load_Room deleted (`sprint-23`)
- **Cause:** owner request — `RoomGeneraterController._dungeonRoomSO` became a runtime `List<RoomFile>` (`_mazeRooms`).
- `CLAUDE.md` — Repository Layout (`SO/Dungeon/`), Inspector setup (also corrects "`RoomGridController` needs `_dungeonRoomSO`": the field was on `RoomGeneraterController`).
- `docs/systems/map/room-generation-architecture.md`, `docs/systems/map/README.md`, `docs/systems/map/CHANGELOG.md`.

## 2026-11-18 — LevelEditorTool reduced to room CRUD (`sprint-23`)
- **Cause:** owner request — the tool takes `LevelManager` + its own `DungeonRoomSO` and only does map CRUD.
- `CLAUDE.md` — Repository Layout (`LevelEditorTool`), Demo checklist item 3.
- `docs/systems/map/room-generation-architecture.md`, `docs/systems/map/CHANGELOG.md`.

## 2026-11-18 — Grid under Room, LevelManager / LevelEditorTool split, non-looping death clips (`sprint-23`)
- **Cause:** owner request — death clips play once; `Grid` becomes a child of `Room`; `LevelManager` is wired by reference from `RoomGeneraterController` (no DI) and its authoring part becomes a separate tool.
- `CLAUDE.md` — Repository Layout (`LevelManager`, `LevelEditorTool`, `LevelEditorToolEditor`, `RoomGeneraterController`, `GameLifetimeScope`), DI registration list, Map flow, Inspector setup.
- `docs/systems/map/room-generation-architecture.md`, `docs/systems/map/CHANGELOG.md`, `docs/systems/enemy/CHANGELOG.md`.

## 2026-11-18 — EnemyManager under Room + MapModel boss (`sprint-23`)
- **Cause:** owner request — `EnemyManager` becomes a child of `Room`, `RoomGeneraterController` calls it directly, `MapModel.EnemyModalBoss` spawns in `BossRoom`.
- `CLAUDE.md` — Repository Layout (`EnemyManager`, `EnemySpawner`), Map / Dungeon Generation flow, Inspector setup, Event System (`ON_GET_SPAWN_POSITIONS` unused).
- `docs/systems/map/room-generation-architecture.md`, `docs/systems/map/CHANGELOG.md`, `docs/systems/enemy/CHANGELOG.md`.

## 2026-11-18 — Room generation architecture doc (`sprint-23`)
- **Cause:** owner request for the room generation / control architecture; verified source read of `Assets/Script/Map/` and `LevelEdit/LevelManager.cs` at `sprint-23` `4a2237e`.
- `docs/systems/map/room-generation-architecture.md` — NEW: layers, components, init flow, `LoadRoom()`, event loop, scene setup, known weaknesses. No code changed.

## 2026-11-16 — Sprint 23 fix branch: ranged damage model, ShootSpirit removal (`origin/feature/fix-bug-sprint-23`)
- **Cause:** owner decision "basic attacks scale with PhysicalDamage, MagicDamage only for magic skills" (`3a2659ce`); owner request to remove ShootSpirit (`e6c826e5` + follow-up).
- `docs/systems/weapons/README.md` + `CHANGELOG.md`, `design/gdd/weapons-system.md` + changelog — ranged hits deal the stored `finalDamage`; `nextFireTime` citations BUG-093 → BUG-103 (BUG-101).
- `docs/systems/abilities/README.md` + `CHANGELOG.md`, `docs/diagrams/ability-system-diagrams.md`, `design/gdd/abilities-v2-system.md`, `design/gdd/skill-ability-system.md`, `.claude/rules/prototype-code.md` — ShootSpirit assets no longer listed as live.
- `production/qa/bugs/BUG-073.md` — dated re-verification appended (status left to triage); inbox NOTE-20261116-5…7.

## 2026-11-15 — Doc-truth pass: 2026-11-15 triage statuses, BUG-125…128 (HEAD `063b5f87`)

**Cause.** `/doc-sync --auto` (routine `pm-weekly-doc-truth`) over `a8725a77..063b5f87` on `sprint-22`.
No game `.cs` changed (only `Assets/QA/` suites, `2c3fe106` / `94f1acac`); the cause is the 2026-11-15
triage (`b5e3238b`): BUG-063 / 109 / 115 / 124 → FIXED in code, BUG-084 → FIXED, BUG-125…128 filed.
Claim sweep: `production/qa/doc-truth-2026-11-15.md`.

| Document | Change |
|---|---|
| `CLAUDE.md` | Header entry; Known Bugs status for BUG-063 / 084 / 109 / 115 / 124 per files; rows BUG-125…128; `Weapon.cs` layout note (BUG-125); Demo Checklist 19 / 23 marked done, items 32 / 33 added |
| `docs/systems/enemy/` | README respawn paragraph + Open issues (BUG-124 out, BUG-125 in); CHANGELOG entry |
| `docs/systems/stats/` | README Last verified (no longer "working tree, not compiled"), Open issues (BUG-063 / 115 out, BUG-113 in); CHANGELOG entry |
| `docs/systems/weapons/` | README Open issues: mislabelled BUG-095 / BUG-093 corrected to BUG-105 (FIXED) / BUG-103; BUG-125, BUG-127 added; CHANGELOG entry |
| `.claude/rules/test-standards.md` | "assemblies not compiled — unverified" note replaced by the verified compile + 64 PASS |
| `memory/project_state.md` | Delta 2026-11-14 → 2026-11-15 |

Notable: the weapons README had carried the BUG-101 mislabelled IDs since 2026-10-05.

## 2026-11-14 — Doc-truth pass: stat split, enemy sight / Defense, NavPath, asmdef tests (HEAD `a8725a77`)

**Cause.** `/doc-sync --auto` (routine `pm-weekly-doc-truth`) over `c6f3ccf2..a8725a77` on `sprint-22`:
`38d40925` (Paladin combo; enemy find-target / movement), `a0e250fb` (stat split — committed; the entry
below was written against the working tree), `b33dedf9` (pooled reset, percent Defense), `9c11c672` /
`47f66ddb` (assembly definitions, EditMode tests), `d9776bb8` (`Path` → `NavPath`), `285e6900` (Rain
Arrows). Claim sweep: `production/qa/doc-truth-2026-11-14.md`. No 2026-11-14 wrap-up had landed, so bug
statuses follow the 2026-11-07 triage.

| Document | Change |
|---|---|
| `CLAUDE.md` | New header entry; Layout: `EntityData` (computed sight / timers), `NavPath.cs`, `StatSheet` "committed", `tests/` → `Assets/Tests/EditMode/`; damage chain percent Defense; Enemy Definitions; row notes on BUG-063, 084, 109, 115, 124; checklist items 19, 20 |
| `docs/systems/enemy/README.md` + `CHANGELOG.md` | Sight range from stats; percent mitigation; pooled reset (BUG-124); balance-target table flagged Out of date |
| `docs/systems/pathfinding/README.md` + `CHANGELOG.md` | `Path` → `NavPath`; assembly + `AStarTests` |
| `docs/architecture/adr-0001-…md` + changelog | Banner + Amendment 2 (stat split, facts only; supersede is an owner call) |
| `design/gdd/stat-system.md` + changelog | BUG-063 banner struck and re-synced |
| `design/gdd/weapons-system.md` + changelog | Defense formula, stat source, BUG-093 → BUG-103 citation |
| `.claude/rules/scriptableobject-data.md` | BUG-063 paragraph re-synced (rule kept) |
| `memory/project_state.md` | Rewritten for `a8725a77` |
| `production/qa/bug-inbox.md` | NOTE-20261114-1 (triage hint) |

## 2026-11-13 — Abilities v2 GDD written (working tree on `sprint-22`, not committed)

**Cause.** Abilities v2 (`Assets/Script/System/Abilities/`) has been the only ability path since `6094aa10`
(2026-11-04) and had no GDD; `design/gdd/skill-ability-system.md` still described the deleted v1. QA needs a
written, checkable source for test cases (demo checklist item 21). Code and assets read at `origin/sprint-22`
`a8725a77`; no `.cs`, scene, prefab or ScriptableObject was changed. Evidence tier: STATIC. The owner asked for
local changes only: nothing was committed or pushed, and no branch or pull request was created.

**Changed.** New `design/gdd/abilities-v2-system.md` (71 rules: 14 CONFIRMED, 44 AS-BUILT, 13 OPEN; per-class
ability catalogue; 23 edge cases; 36 acceptance criteria + 6 held on open rules; 18 open questions) with
`design/gdd/changelog/abilities-v2-system.CHANGELOG.md`. `design/gdd/skill-ability-system.md` marked superseded
by one banner (content untouched) + its change log. Updated `design/gdd/systems-index.md` rows 10 and 25 + its
change log, `docs/systems/README.md` (design-doc column), `docs/systems/abilities/README.md` and `CHANGELOG.md`,
and `production/qa/bug-inbox.md` (NOTE-20261113-6 … -11).
**Same day, owner decisions.** OQ-1, OQ-2, OQ-3, OQ-7 and OQ-16 were decided as recommended: cooldowns count in
every state (AB-CD4), an HP cost needs `HP > cost` (AB-C3), no refund when a cast is cut by death (AB-L8),
per-effect damage scaling stat + coefficient (AB-S7), cooldowns reset on class pick / respawn (AB-D5). The GDD now
reads **19 CONFIRMED / 43 AS-BUILT / 9 OPEN**, 14 open questions; three of the confirmed rules are `[PLANNED]`
(code not changed). Acceptance criteria AC-37 … AC-41 added; NOTE-20261113-12 added, NOTE-20261113-6 amended.
**Same day, second round.** The owner answered the rest: OQ-5, 6, 7b, 8, 10, 11, 13, 14, 15, 17, 18 decided;
OQ-4 pending (`TryCast()` stacking design), OQ-9 deferred until the demo is done, OQ-12 deferred (`Passive`).
Final state of the GDD: **72 rules — 31 CONFIRMED (8 of them `[PLANNED]`, code not changed), 39 AS-BUILT, 2 OPEN;
3 parked questions**; AC-42 … AC-48 added, AB-S10 added. Bug inbox: NOTE-20261113-7, -8, -11 amended,
NOTE-20261113-13 added.
**Not changed:** `CLAUDE.md` (demo checklist items 18 and 21, the "no GDD for v2" statements, the Avatar of Light
cost wording "40 Mana + 50 HP" — the asset stores 40 HP + 50 Mana), `.claude/rules/weapon-skill-code.md` (stale
line citations), `design/gdd/class-abilities-archer-mage.md`, `docs/diagrams/ability-system-diagrams.md`,
`docs/architecture/tr-registry.yaml`, and every bug file — left for `/doc-sync` and the Saturday triage.

## 2026-11-13 — Pathfinding GDD and ADR-0006 written (branch `docs/gdd-pathfinding`)

**Cause.** BUG-052: `Assets/Script/System/Pathfinding/` has run since 2026-07 with no GDD and no ADR, and QA
needs a written source for test cases. Code read at `origin/sprint-22` `a8725a77`; no `.cs`, scene, prefab,
ScriptableObject or room JSON was changed. Evidence tier: STATIC.

**Changed.** New `design/gdd/pathfinding-system.md` (41 rules: 3 CONFIRMED, 27 AS-BUILT, 11 OPEN; 34 acceptance
criteria; 10 open questions) and `docs/architecture/adr-0006-grid-astar-pathfinding.md` (Proposed, retroactive),
each with its `changelog/` file. Updated `design/gdd/systems-index.md` row 22, `docs/systems/pathfinding/README.md`
and `CHANGELOG.md`, a pointer note in ADR-0002, and `production/qa/bug-inbox.md` (NOTE-20261113-2 … -5).
**Not changed:** `CLAUDE.md` (BUG-052 row and layout — left for `/doc-sync` and the Saturday triage),
`docs/registry/architecture.yaml`, `docs/architecture/tr-registry.yaml`.

## 2026-11-09 — Stat split: data-only BaseStatsSO + StatSheet (uncommitted working tree)

**Cause.** Local stat-system refactor (owner request, not committed): `BaseStatsSO` reduced to data
(`level`, `primaryStats`, `derivedStats`), new `StatSheet` calculator and `PrimaryStatEntry`, `StatHandlerBase`
owns a sheet instead of an `Instantiate`d clone, `EntityData` AI values take the enemy `IStatService`.

**Changed.** `docs/systems/stats/README.md` (rewritten for the new design), `docs/systems/stats/CHANGELOG.md`,
`CLAUDE.md` Repository Layout entries for `StatSheet`, `PrimaryStatEntry`, `BaseStatsSO`, `StatHandlerBase`.

## 2026-11-07 — Doc-truth pass: death input flag, 2026-11-07 triage statuses (HEAD `c6f3ccf2`)

**Cause.** `4097be4c` / `1c3a34fc` (death read from `ICharacterInput.IsDeath`, `OnLethalHit()` deleted),
`d2d45973` (`Entity.OnEnable()` → `core.ReloadCore()`, `EntityInput` re-records `spawnPoint`),
`fbab752a` (renamed serialized keys migrated in data), `6f5322f6`, `dd1ec12d`; and the 2026-11-07
bug triage (`5e77ef55`: 7 status changes, BUG-122…124 filed). Claim sweep:
`production/qa/doc-truth-2026-11-07.md`. No `.cs` file changed.

| Document | Change |
|---|---|
| `CLAUDE.md` | Header entry; Damage Chain (enemy + player death via `IsDeath`); layout + state-machine notes on `PlayerDeathState` (BUG-122); Known Bugs: BUG-105/107/116/121 → FIXED, BUG-106/108/115 → PARTIAL per files, rows BUG-122/123/124 added, row #8 note; checklist 27 done, 29/30 notes, item 31 added |
| `docs/systems/enemy/README.md` + CHANGELOG | "Death on a lethal hit" rewritten (input flag, `ReloadComponent()`), respawn anchor + BUG-124 |
| `docs/systems/character/README.md` + CHANGELOG | Death paragraph; BUG-122 added; BUG-094 citation corrected to BUG-104 |
| `docs/systems/event-system/README.md` + CHANGELOG | `ON_PLAYER_DEATH` producer note: never emitted today (BUG-122) |
| `docs/systems/items/README.md` + CHANGELOG | BUG-121 FIXED (awaiting runtime), BUG-123 added |
| `memory/project_state.md` | Header + 2026-11-05 → 2026-11-07 delta |

**Notable.** The Phase 0 scripts ran from the owner's folder at `acacdf6c`, which predates the
triage commit, so `bug-id.sh audit` reported 0 mismatches; the seven mismatches were found by reading
the bug files in the PM worktree and are fixed above.

## 2026-11-05 — Doc-truth pass: Abilities v1 deleted, EventID 25, ApplyCharacterData (HEAD `028fdb90`)

**Cause.** `79ad79b2` (QA probe), `1370136c` "fix bug add skill", `6094aa10` "fix bug, add asset room,
enemy, data" (merged into `sprint-21` by `ea00b3a4`). Routine `pm-weekly-doc-truth`, fired Thursday;
claim sweep in `production/qa/doc-truth-2026-11-05.md`. No `.cs` file changed.

| Document | Change |
|---|---|
| `CLAUDE.md` | New header entry; layout (Skill_Ability / EntityWeapon / EntityEffectStats / Spell / IEffectable deleted, WeaponSO moved, QAProbe, StatHandlerBase, CharacterData, EntityData, StatType 112/113, EventManager 25); enemy wiring; Abilities section → one framework; map flow (auto-open, ON_ROOM_CLEARED, ApplyData); Event System 25 values; Enemy Definitions; convention "Skills"; checklist 18 resolved in code, 29 note; Known Bugs row notes #16, BUG-096/100/106/107/108/115/116/118/121 (statuses unchanged, per files) |
| `docs/systems/event-system/README.md` + CHANGELOG | 25 values, `ON_ROOM_CLEARED` producer, auto-open `ON_OPEN_DOOR` producer |
| `docs/systems/abilities/README.md` + CHANGELOG | Status "working tree" → committed; assets row (Archer / Mage / ShootSpirit) |
| `docs/systems/map/README.md` + CHANGELOG | Room-open flow, Bug #16 / BUG-096 rows |
| `docs/systems/weapons/README.md` + CHANGELOG | Equip paragraph: `CharacterData.Weapon` + `EquipDefaultWeapon()` |
| `docs/systems/enemy/README.md` + CHANGELOG | Attack paragraph; records that the 2026-11-04 "none yet" entries landed in `6094aa10` |
| `docs/systems/character/README.md` + CHANGELOG | Data paragraph (runtime clone, `animationController`, `ApplyCharacterData`) |
| `memory/project_state.md` | Header, build status, R34–R41 |
| `production/qa/bug-inbox.md` | NOTE-20261105-2 (triage hint) |

**Findings.** Seven Open bug files look fixed or partly fixed in code (BUG-096, 100, 106, 107, 115,
116, 121) — left for Saturday's triage. Still **Out of date**: `design/gdd/skill-ability-system.md`
and `character-system.md` (describe v1), `ON_CLEAR_ENEMY` in Approved GDDs / ADR-0002 / `map-code.md`,
`Conditions/` paths in two rule files, ADR-0004 / ADR-0005 bodies, character README vitals section,
stats README (runtime clone), `docs/tech-debt-register.md`.

## 2026-11-04 — Lethal-hit death; buff room auto-opens

**Cause.** Owner decisions (uncommitted working tree): `NegativeReceiverBase.TakeDamage()` sends a hit with
damage ≥ current HP straight to the death state; `BuffRoom_PowerShrine` retyped `TreasureRoom` in
`Maze_Storage.asset`; damage calculation and crit pending; enemies use no abilities by design.

| Document | Change |
|---|---|
| `docs/systems/enemy/README.md` | New "Death on a lethal hit" section; no-ability design note |
| `docs/systems/enemy/CHANGELOG.md` | New entry |
| `docs/systems/map/CHANGELOG.md` | New entry (buff room) |
| `production/qa/bug-inbox.md` | NOTE-20261101-2 marked fixed in working tree; NOTE-20261104-2/-3/-4 marked owner-pending |

---

## 2026-11-04 — Abilities v1 deleted; enemy sight and health bar

**Cause.** Owner request (uncommitted working tree): Abilities v1 (`System/Skill_Ability/`, six SO assets,
`EntityWeapon`, `Spell` + prefab, `IEffectable`) and `EntityEffectStats` deleted; `WeaponSO` moved to
`System/Item/`; enemy sight from `rangeCheckFieldOfView`; enemy health bar redraws on stat change.

| Document | Change |
|---|---|
| `docs/systems/abilities/README.md` | Title, status, code table and v1 section mark v1 deleted |
| `docs/systems/README.md` | Abilities row drops `System/Skill_Ability/` |
| `docs/systems/enemy/README.md` | Component list, sight paragraph, open-issue row for `EntityWeapon` removed |
| `docs/systems/enemy/CHANGELOG.md` | New entry |

⚠️ **Not updated here** (left for the next `/doc-sync`): `CLAUDE.md` and `.claude/rules/{gameplay-code,
weapon-skill-code,scriptableobject-data,prototype-code}.md` still describe v1 as present.

---

## 2026-11-04 — Enemy sight range and temporary sprites

**Cause.** Owner request: `EntityFindTarget` sight range reads `MaxRangeAttack`; enemy role clips borrow
Paladin sprites until real art exists (uncommitted working tree).

| Document | Change |
|---|---|
| `docs/systems/enemy/README.md` | Placeholders bullet (sprites) and range paragraph (sight range) |
| `docs/systems/enemy/CHANGELOG.md` | New entry |

---

## 2026-11-04 — MoveSpeed and attack-range stats

**Cause.** Owner request: enemy and player movement read `StatType.MoveSpeed`; new derived stats
`MaxRangeAttack` / `MinRangeAttack` replace the prefab-wide `EntityFindTarget` ranges; two dead
`EntityData` fields commented out (uncommitted working tree).

| Document | Change |
|---|---|
| `docs/systems/enemy/README.md` | New paragraph + per-role range table |
| `docs/systems/enemy/CHANGELOG.md` | New entry |
| `docs/systems/stats/README.md` | `StatType` row lists 112 / 113 |
| `production/qa/bug-inbox.md` | NOTE-20261104-5 (`RegenComponent : MovementBase`), NOTE-20261104-6 (`EntityFindTarget.range` 0 on the prefab) |

---

## 2026-11-04 — Enemy room presets (four tiers)

**Cause.** Owner request for more varied room models. Seven new `RoomModel` assets under
`Assets/SO/Database/Room/Role/`, all listed in `MapModel.asset` (uncommitted).

| Document | Change |
|---|---|
| `docs/systems/enemy/README.md` | Spawn chain rewritten; new room-preset table with simulated enemy counts |
| `docs/systems/enemy/CHANGELOG.md` | New entry |

---

## 2026-11-04 — Enemy roster: Brute, Sniper, Scatter, Elite

**Cause.** Owner request for more enemy roles with balanced data. Working-tree assets (uncommitted):
four new roles cloned from TrashMelee / RangedCaster and tuned; `RoomModel_Roles` now lists nine roles.

| Document | Change |
|---|---|
| `docs/systems/enemy/README.md` | Roster table + balance-target table for the four roles; spawn chain now nine roles |
| `docs/systems/enemy/CHANGELOG.md` | New entry |
| `production/qa/bug-inbox.md` | NOTE-20261104-1…4 (enemy speed not data-driven, flat crit damage, Tank immune to Paladin melee, ranged ignores stats) |

---

## 2026-11-04 — Enemy role roster replaces Knight

**Cause.** Owner decision: the six enemy stat profiles (TrashMelee, FastSwarm, Tank, Assasin,
RangedCaster, Boss) are the enemy set and Knight is no longer used. Working-tree changes on
`origin/feature/add-effect-component` (uncommitted): enemy animator moved from `EntityData.aima` to
`CharacterData.animationController`; per-role assets generated under `*/Enemy/Role/`; `MapModel` now lists
only `RoomModel_Roles`; `EnemyPrefab.data` defaults to `TrashMeleeEntityData`; the `EnemySpawner.roomModel`
initial value in `LoadRandomMap.unity` points to `RoomModel_Roles`; `EntityEffectReceiver`
rebased on `EffectReceiverBase` and added to `EnemyPrefab`.

| Document | Change |
|---|---|
| `docs/systems/enemy/README.md` | New section "Content — role roster": roster table, asset layout, spawn chain, placeholders, Knight retired (files kept) |
| `docs/systems/enemy/CHANGELOG.md` | New entry 2026-11-04 |

Not changed, by design: ADR-0005, `docs/architecture/character-migration-plan.md` and
`design/gdd/animation-system.md` mention Knight only as historical content or naming examples.

---

## 2026-11-03 — S21-09 process gate (owner decision C + B)

**Cause.** S21-09 (11th carry) asked for a process-gate decision. The owner chose C + B: a committed
`.githooks/pre-push` running `.githooks/static-check.sh` (serialized-rename and Editor-API checks,
always) and `.claude/scripts/compile-check.sh` (headless compile when the Editor is closed).

| Document | Change |
|---|---|
| `production/sprints/sprint-21.md` | New section "S21-09 Decision"; Definition of Done item ticked |
| `production/sprints/sprint-21-daily-plan.md` | S21-09 row → done |
| `docs/tech-debt-register.md` | TD-048, TD-051 → In progress (see its CHANGELOG) |
| `production/sprints/sprint-21.md` (same day) | Hook scope narrowed to pushes to `main` (owner); trade-off recorded |

## 2026-10-31 — Doc-truth pass (HEAD `e8baf251`, `origin/sprint-20`)

**Cause.** 21 non-merge commits on `sprint-20` since `ec625d07` touched 145 files under
`Assets/Script/` — chiefly `cae75317` / `5c8245c9` (the `sprint-18` renames and Rain Arrows, now on
the sprint branch), `3d768b3d` (regen, wallet, item effects), `786c031b` / `6e484f0c` (effect
receiver), `1bc5d2ad` / `24f72474` (`StatPointSession`), `041292ce` (pick champion), `87e053b4` /
`fc98fa2a` (CombatTest), `343a3830`. The 2026-10-19 pass was interrupted (`2433b6ee`) before its
README fixes landed. Claim sweep: `production/qa/doc-truth-2026-10-31.md`.

| Document | Change |
|---|---|
| `CLAUDE.md` | Header entry; layout (pool interface, `DamageArea` / `CircleSummon` / Rain Arrows / `SourceEffect`, `RoomGameSystem/`, `EffectReceiverBase` + receivers, `RegenComponent`, `WalletComponent`, `VitalModifier`, `StatPointSession`, item effects, `CharacterData` / `CharacterBase`, `CombatTest/`, new interfaces); DI snippet; conventions (pool typo now file-only); event history note; Known Bugs: BUG-107 → PARTIAL, rows BUG-110…121, row notes 066/070/071/072/096/100/102/106/108/109; checklist items 28 (note), 29, 30 |
| `docs/systems/{abilities,dependency-injection,object-pooling,weapons,items,stats,event-system,map,ui}/README.md` | Renamed classes / interface, deleted item effects, stat asset path, `ON_PLAYER_READY` emitter; items README `Last verified` |
| matching `CHANGELOG.md` ×9 | One entry each |
| `memory/project_state.md` | Rewritten for `sprint-20` |
| `production/qa/bug-inbox.md` | NOTE-20261031-7…10 |

**Findings.** Third silent serialized-rename loss in six weeks (BUG-121, after BUG-105 / BUG-108).
BUG-116 (S1) blocks any Player build. `GetCurrentStatValue()` now returns `0` on a missing key.

**Left out of date:** `ON_CLEAR_ENEMY` in `map-code.md`, `enemy-spawn-system.md`, `map-system.md`,
ADR-0002; deleted `Conditions/` dirs in `prototype-code.md` / `weapon-skill-code.md`; ADR-0004 /
ADR-0005 bodies; `docs/systems/character/README.md` vitals section (needs a rewrite for the
`VitalStatsBase` / `EffectReceiverBase` split); `docs/tech-debt-register.md` TD-043 / TD-052.

## 2026-10-27 — Effect source plan (owner request)

**Cause:** source read of `6e484f0c` "update logic effect" on `feature/add-effect-component`: timed stat buffs are
added with a `null` source, no concrete `IEffectReceiver` is attached to any character, per-cast state sits on
effect ScriptableObjects, and `StatModifier.targetStat` was renamed without `[FormerlySerializedAs]`. No `.cs`
file was changed.

| Document | Change |
|---|---|
| `docs/architecture/effect-source-plan.md` | **New** — proposed design (one pooled `SourceEffect` per applied effect), impact analysis, Play Mode checks. Status: Proposed, not an ADR |

---

## 2026-10-27 — Core component access plan (owner request)

**Cause:** owner design discussion on internal vs external access to core components, read against
source at HEAD `05dcf63`. No `.cs` file changed.

| Document | Change |
|---|---|
| `docs/architecture/core-component-access-plan.md` | **New** — approved plan, not implemented |
| `docs/architecture/changelog/core-component-access-plan.CHANGELOG.md` | **New** |

---

## 2026-10-20 — Item system GDD + item cleanup (owner request)

**Cause:** owner design decisions 2026-10-20 (no inventory; Wallet + coin-paid primary stats; no level
system; per-run coin) and a code cleanup in `Assets/Script/System/Item/` (class `ItemEffectDefinition`
→ `ItemEffectDefinitionSO`; `ItemSO.StyleItem` removed; `PrefabRandomItem.cs` deleted).

| Document | Change |
|---|---|
| `design/gdd/item-system.md` | **New** — reverse-documented GDD + section 9 *Design Direction* |
| `design/gdd/changelog/item-system.CHANGELOG.md` | **New** |
| `design/gdd/systems-index.md` | Row 26: "Implemented, undesigned" → "Reverse-documented", links the GDD |
| `docs/systems/items/README.md` | Pickup key G → **Q**; `IObjectPoolService` (`cae7531`); rename/removals; open issues (Currency no-op, BUG-100, TD-030, TD-054, Merchant/NPC missing scripts) |
| `docs/systems/items/CHANGELOG.md` | Entries for `cae7531` and this change |
| `docs/tech-debt-register.md` | **TD-054** — unify `RarityTierItem` and UIFlow `ItemRarity` |
| `production/qa/bug-inbox.md` | **NOTE-20261020-1** — `Merchant.prefab` / `NPC.prefab` scripts never committed |
| `CLAUDE.md` | Item lines in Repository Layout; Input Bindings gains "Pick up item — Q" |

---

## 2026-10-10 — Remove redundant files (owner request)

**Cause:** owner review of a redundancy scan (2026-10-10). Every item was checked for references
(code, scene/prefab/asset GUIDs, routine prompts) before removal.

| Removed | Why it was redundant |
|---|---|
| `.ccgs-staging/settings.json` | Byte-identical to the installed `.claude/settings.json` |
| `.claude/worktrees/cool-noyce-af2d46`, `heuristic-moore-d8e6c8` | Empty gitlinks (mode 160000) left by earlier Claude sessions; not registered worktrees |
| `Assets/Script/Character/Boss/` (+ folder metas), `Assets/Script/Handler/` | Only `.meta` files, residue of the reverted boss feature |
| `Assets/Script/Interface/IReasourceReceiver` (+ `.meta`) | Empty file with no extension |
| `Assets/SO/Skill/Conditions/Has Enough Mana Condition.asset` (+ folder) | Its script was deleted in `2a83469` (BUG-090); only the already-broken ShootSpirit assets (BUG-073) referenced it |
| `.claude/scripts/godot-parse-check.gd` | Godot-only helper; referenced only in Godot branches of `/dev-story` and `/setup-engine` |
| `.claude/skills/weekly-sprint/` | Legacy Mon/Fri ritual. Last caller was `pm-weekly-wrapup` until its 2026-10-09 rewrite; no active routine calls it |
| `production/review-schedule.md` | Superseded by `production/review-flow.md` §7 |

Updated: `production/review-flow.md` (§8, §9 #9, header), `docs/skill-reference.md` (header, §9 row).

**Not removed — would break the project:** `Assets/Script/Map/Legacy/Door.cs` + `Room.cs` (attached to
23 + 1 components in `Assets/Scenes/Main/SetLevel.unity`) and `Assets/Script/Manager/AnimationEventManager.cs`
(`AnimationPlayerController.cs:17-29` registers on it; deleting it is a compile error). Owner decision pending.

---

## 2026-10-10 — Doc-truth pass: 221d54be reached sprint-18 (ON_OPEN_DOOR, scene move, Champion); bug table follows the 2026-10-10 triage (HEAD `617bb2bb`)

**Cause.** `42a81260` "update flow" merged feature branch `221d54be` "logic open door at start room" into
`sprint-18` (`c6cbc57a`): `EventID.ON_CLEAR_ENEMY` → `ON_OPEN_DOOR`, `LoadRandomMap.unity` moved out of
`Main/Test/`, working `ChampitionController`, new `ConfirnPanel`, `ICharacter.SetCharacterData()`,
`PlayerIntertorState.AnimationOnAction()`. The 2026-10-10 wrap-up triage (`ad0a7dd2`) moved BUG-064 to
FIXED in code, BUG-087 to PARTIAL, and filed BUG-103/104/105. Claim sweep:
`production/qa/doc-truth-2026-10-10.md` (587 claims, 92 flagged, 0 FALSE).

| Document | Change |
|---|---|
| `CLAUDE.md` | New header entry; main dev scene path (×2); `ICharacter`, `ChampitionController`, `ConfirnPanel`, `RoomCell`, `PlayerIntertorState` layout notes; map flow + Event System table → `ON_OPEN_DOOR`; Known Bugs BUG-064 / BUG-087 statuses from files, BUG-096 / BUG-102 re-checked, rows BUG-103/104/105 added; Bug #13 citation `:91` → `:90`; Demo Checklist 8, 26 (BUG-093 → BUG-103), new item 27 (BUG-105); conventions cite BUG-105 |
| `memory/project_state.md` | Rewritten for `sprint-18` |
| `docs/systems/{map,enemy,event-system,character,ui}/` | README + CHANGELOG entry each |
| `design/gdd/map-system.md`, `design/gdd/enemy-spawn-system.md` | Re-synced banner (read `ON_CLEAR_ENEMY` as `ON_OPEN_DOOR`); body left as written |
| `docs/architecture/adr-0002-…md` | Event-name note under Status; Decision untouched |
| `docs/ui/ui-ux-flow.md` | Scene path; banner notes `ConfirnPanel` (sections 6-8 left Out of date) |
| `docs/architecture/character-migration-plan.md` | Smoke-test scene path |
| `.claude/rules/map-code.md` | Room Clear Condition → `ON_OPEN_DOOR` |
| `.claude/rules/scriptableobject-data.md`, `.claude/skills/doc-sync/SKILL.md` | `attackDamege` lesson cites BUG-105 (was BUG-095, BUG-101 residue) |

**Notable findings.** The start room can now be opened by the Champion, but only when one is placed;
BUG-096 stays open for Boss / Buff / Rest / Shop. `ICharacter` gained a method while ADR-0005 Amendment 1
still says "`Transform` only" — left for an owner Amendment. Root `README.md:101` and
`Assets/Script/UIFlow/README.md:39` still name `Main/Test/LoadRandomMap` (outside the doc-sync set).

## 2026-10-09 — Doc-truth pass: bug table follows the bug files; BUG-099 claims corrected (HEAD `cdf68555`)

**Cause.** Routine `pm-weekly-doc-truth` (`/doc-sync --auto`). Phase 0 claim sweep:
`production/qa/doc-truth-2026-10-09.md`. Code commits on `sprint-17` since the last sync (`cb0de496`):
`7f632021` (StatModifierGroup `Apply`/`Remmove` deleted, `ChampitionController` stub),
`5d1986db` (`IsCleared` moved into `OpenDoors()`, `PopupPanel` stub) and `f30b8343` (assets). Bug
files BUG-096…BUG-102 (filed 2026-10-05…09) and BUG-101 (the ID collision) drove most of the edits.
No `.cs` file was changed.

| Document | Change |
|---|---|
| `CLAUDE.md` | New header entry. Known Bugs: BUG-064 → PARTIAL and BUG-087 → OPEN, to match their files. BUG-093/094/095 rewritten to the defects in their files (BUG-101). Rows BUG-096…BUG-102 added. Layout: `StartGameSystem/`, `Popup/` added; `Conditions/` marked gone; `Data/Json/Room/` door claim corrected (BUG-099). Checklist 24 citation corrected |
| `memory/project_state.md` | Rewritten for `sprint-17` `cdf68555` |
| `design/gdd/map-system.md` (+ change log) | Banner; edge-case row and acceptance criterion for marker-less rooms reset (BUG-096/099); BUG-097 note |
| `design/gdd/attack-speed-system.md` (+ change log) | `StatsSO.cs:272` blocker marked cleared |
| `design/gdd/character-system.md` (+ change log) | Two edge-case rows resolved (NEW-2, BUG-053); EventID count 20 → 24 |
| `docs/systems/map/README.md` + `CHANGELOG.md` | Flow corrected (no zero-spawn branch); `IsCleared` move; BUG-096/097 listed |
| `docs/systems/enemy/README.md` + `CHANGELOG.md` | Marker-less rooms *do* emit `ON_GET_SPAWN_POSITIONS` |
| `docs/architecture/adr-0002-…md` (+ change log) | Path note under Status (`System/Enemy/`) |
| `docs/architecture/adr-0005-…md` (+ change log) | ⚠️ Out of date banner — `StatModifierGroup.Apply/Remmove` deleted; Amendment left to owner |
| ADR-0003, `enemy-spawn-system.md` change logs | ⚠️ Out of date — `RarityTier` (BUG-098) |
| `.claude/rules/weapon-skill-code.md` | `Abilities/Conditions/` is gone, not empty |
| `production/qa/bug-inbox.md` | NOTE-20261009-9…12 (bug-file status lag; the three BUG-101 orphan defects) |

**Notable findings.**
- Two doc syncs in a row wrote a fix as done on the strength of a commit message (BUG-099). Phase 0
  now catches that, but only if its scripts exist: `pm-routine-protocol.md`, `doc-claims.sh` and
  `bug-id.sh` are on an unmerged branch (`42a81260`) and not on `sprint-17`.
- The `attackDamege` serialization loss (S2, likely silent) still has no bug ID because of the
  BUG-101 collision. It is NOTE-20261009-12.

---

## 2026-10-09 — PM routines redesigned: bug inbox, weekly playtest, doc-truth routine (no code changed)

**Cause:** owner review of run 2 (`production/qa/reviews/skill-audit-2026-10-09.md`) — four open
process gaps (bug-ID authority, doc-vs-code check, regression sweep, runtime evidence), and routine
runs stalling on approval prompts (2026-09-20, 2026-10-04, 2026-10-07) because
`.claude/settings.local.json` was invalid JSON (missing commas, line 97), so every allow rule in it
was ignored. Owner decisions: routines may write any `.md`, nothing else; push only to `sprint-*`,
special changes via a branch merged into the sprint; headless compile at 02:00; doc-sync Sat 23:00;
bug IDs only at Saturday triage; weekly ~30-min playtest on Saturday; bug-status lifecycle pending.

| File | Change |
|---|---|
| `.claude/rules/bug-inbox.md` | **New.** Notes during the week, IDs only at Saturday triage |
| `.claude/docs/pm-routine-protocol.md` | **New.** PM worktree `D:/Fork/Game-RPG-pm` (detached HEAD), `.md`-only writes, routine vs special commits, evidence tiers, run log |
| `.claude/scripts/{bug-id,fix-survival,doc-claims,editor-log,compile-check,playtest-sheet}.sh` | **New**, read-only helpers |
| `.claude/skills/daily-standup`, `weekly-wrapup`, `weekly-kickoff`, `doc-sync`, `module-quality-audit`, `bug-report`, `bug-triage` | Rewired to the inbox rule and protocol; `doc-sync` Phase 0 + `--auto`; wrap-up reads the playtest sheet and runs the fix-survival sweep; kickoff creates the sprint branch on the remote and guards the weekly playtest |
| `.claude/settings.local.json` | JSON repaired (two missing commas, one duplicate removed) |
| `.ccgs-staging/settings.json` | Staged allow rules for the routines (`.md` edits, scripts, PM worktree git, sprint/pm pushes, draft PR, PM skills). Direct edit of `.claude/settings.json` was refused by the auto-mode classifier; owner installs |
| `~/.claude/scheduled-tasks/pm-*` | Prompts rewritten to call the skills with `--auto`; new `pm-weekly-doc-truth` (Sat 23:00); completion notifications on |
| `production/qa/bug-inbox.md` | **New**, 3 notes (BUG-096 fix gone; two Editor-log findings) |
| `production/session-state/routine-log.md` | **New** |
| `tests/smoke/critical-paths.md` | **New** — 10-step weekly smoke list |
| `production/qa/playtests/playtest-2026-10-10.md` | **New** — first weekly playtest sheet |
| `production/review-flow.md` | v3 row; cadence table |
| `docs/skill-reference.md` (+ changelog) | §9 PM skills re-synced; weekly cycle note |

Verified on HEAD `221d54be`: `bug-id.sh next` → `BUG-103`; `bug-id.sh audit` → BUG-064/087/093/094/095
status mismatches; `fix-survival.sh 30` → BUG-096 fix `40d2c793` GONE (1/4 lines); `doc-claims.sh` →
567 claims, 86 STALE incl. `Main/Test/LoadRandomMap.unity` and 37× `ON_CLEAR_ENEMY`;
`editor-log.sh` → today's Play Mode sessions; `compile-check.sh` → COMPILED (exit 0, 38 s, no file
changed by Unity).

---

## 2026-10-09 — Full review run 2 + review flow v2 (no code changed)

**Cause:** CCGS v1.1.2 install changed 257 files under `.claude/` after run 1 (`959268bd`, `7c90520b`,
`d64047a8`, `ec44e9be`), and game commits `ada2c1a8` / `221d54be` landed unreviewed. Owner asked for a
review of the skill set, a full review flow, and an assessment of design and feature state, docs only.

| File | Change |
|---|---|
| `production/qa/reviews/skill-audit-2026-10-09.md` | **New.** R1 re-run: status of every 2026-10-08 finding, 7 new tooling findings (N-1…N-7), skill-to-phase map for all 81 skills |
| `production/review-flow.md` | **v2.** R1 mandatory after any `.claude/` change; R3.5 contract-rename sweep; R3.6 static-event null-invoke check; cadence table corrected to the real cron (standup 02:00, not 10:00); §9 status; §10 revision history |
| `production/qa/reviews/project-review-2026-10-09.md` | **New.** Run 2 (delta on run 1): verdict AT RISK (static); champion select coupled to BUG-097; doc drift from the `ON_CLEAR_ENEMY` → `ON_OPEN_DOOR` rename and the `LoadRandomMap` scene move |
| `production/qa/bugs/BUG-102.md` | **New (S3).** Confirm-panel static events raised with `.Invoke()`; `SetConfirm()` field mapping |
| `production/qa/bugs/BUG-097.md` | Re-verification note: champion tiles live in `BossRoom_ThroneArena.json`; fix order changed |

Not edited (listed as drift for the next `/doc-sync`): `CLAUDE.md` (scene path, `ON_CLEAR_ENEMY`,
BUG-093..095 IDs), `.claude/rules/map-code.md`, `design/gdd/map-system.md`,
`docs/systems/{map,enemy,event-system}/README.md`, `docs/ui/ui-ux-flow.md`, `docs/skill-reference.md`.

---

## 2026-10-08 — Dissolve the vendored CCGS folder into the project

**Cause.** Owner request: distribute `.claude/Claude-Code-Game-Studios-main/` into the project's own layout.
Details and the per-file decision: `production/qa/reviews/ccgs-upgrade-2026-10-08.md` §11.

| Document / file | Change |
|---|---|
| `.claude/Claude-Code-Game-Studios-main/` | **Removed** — duplicates of live files deleted, the rest moved |
| `docs/ccgs/` | **New** — framework reference (README index, CHANGELOG, UPGRADING, LICENSE, guides, `rules-upstream/`) |
| `docs/CLAUDE.md`, `design/CLAUDE.md` | **New** — upstream directory instructions, adapted to Unity 2022.3 and the project's 8-section GDD rule |
| `docs/architecture/tr-registry.yaml`, `design/registry/entities.yaml` | **New** — empty registries read by the story pipeline and `/consistency-check` |
| `.gitattributes`, `.gitignore` | LF for shell scripts and `.claude` Markdown; per-developer CCGS files ignored |
| `production/qa/reviews/ccgs-rules-comparison-2026-10-08.md` | Source path updated to `docs/ccgs/rules-upstream/` |

---

## 2026-10-08 — Remove duplicated skills and agents from the vendored CCGS copy

**Cause.** Owner request after the merge. `cmp` showed the vendored `.claude/skills` and `.claude/agents` were
byte-identical to the live copies (130 files) plus 10 unmerged Godot/Unreal agents.

| Document / file | Change |
|---|---|
| `.claude/Claude-Code-Game-Studios-main/.../.claude/skills/`, `.../.claude/agents/` | **Deleted** (140 files). Live `.claude/skills` (81) and `.claude/agents` (39) unchanged |
| `.claude/skills/weekly-sprint/` | **Kept** — still invoked by the `pm-weekly-wrapup` and `weekly-monday-kickoff` scheduled routines |
| `production/qa/reviews/ccgs-upgrade-2026-10-08.md` | §10 addendum |

---

## 2026-10-08 — CCGS upgrade, approval pass: rules scoping, filtered Unity reference, config finalize

**Cause.** Owner approved the remaining upgrade items, asked to keep (and filter) the upstream Unity
reference instead of dropping it, and asked for a detailed view of the eight upstream rules not merged.

| Document / file | Change |
|---|---|
| `.claude/rules/*.md` (13 files) | Frontmatter `description:` + `globs:` → `paths:` with globs corrected to the current tree. Rules now load only when a matching file is touched. Bodies unchanged |
| `docs/engine-reference/unity/` | **New:** `breaking-changes.md`, `deprecated-apis.md`, `current-best-practices.md`, `PLUGINS.md`, `modules/` (8), `plugins/` (3) from CCGS — written for Unity 6.3, each with a project banner and inline 2022.3 verdicts; **new** `UNITY-2022.3-FILTER.md` (summary table). `VERSION.md` links them and warns about `/setup-engine refresh` |
| `docs/engine-reference/unity/changelog/VERSION.CHANGELOG.md` | Entry for the above |
| `project.yaml` | `modes.review_mode: lean` re-added (equal to the `standard` expansion) so `--finalize` could verify it |
| `production/review-mode.txt` | **Deleted** by `migrate-v1-config.sh --finalize` (value preserved in `project.yaml`) |
| `production/qa/reviews/ccgs-rules-comparison-2026-10-08.md` | **New.** Item-by-item comparison of upstream `gameplay-code`, `ai-code`, `ui-code`, `engine-code`, `data-files`, `shader-code`, `narrative`, `network-code` vs the project rules, with which globs would fire here |
| `production/qa/reviews/ccgs-upgrade-2026-10-08.md` | §9 addendum: hooks and settings still blocked by the session classifier; merged versions staged in `.ccgs-staging/` (not committed) with an install command |

---

## 2026-10-08 — CCGS framework upgrade to v1.1.2 (skills, agents, framework docs)

**Cause.** Owner added the upstream Claude Code Game Studios v1.1.2 template in `df1d09d3`
(`.claude/Claude-Code-Game-Studios-main/`) and asked for a detailed comparison and a merge. Local
framework files dated from the 2026-05-01 import (`489c5510`) and, except for the files listed below,
had never been edited. Full comparison: `production/qa/reviews/ccgs-upgrade-2026-10-08.md`.

| Document / file | Change |
|---|---|
| `.claude/skills/*` (72 template skills) | Replaced with upstream v1.1.2; `settings` and `vertical-slice` added. Project-own skills (`daily-standup`, `weekly-kickoff`, `weekly-wrapup`, `weekly-sprint`, `module-quality-audit`, `doc-sync`, `ui-screen`) untouched |
| `.claude/agents/*` | 26 updated, 13 added (closes the missing-agent finding); 10 Godot/Unreal specialists not taken |
| `.claude/docs/*` | 48 updated, 56 added; `technical-preferences.md` kept local; `review-workflow.md` and `templates/skill-test-spec.md` kept. Local note in `director-gates.md` (`3e0ee09d`) superseded by the upstream rewrite |
| `.claude/scripts/`, `.claude/statusline.sh` | **New** (upstream helpers) |
| `.claude/rules/skill-authoring.md`, `.claude/rules/agent-memory.md` | **New** (upstream). Other upstream rules not taken — reasons in the comparison doc §5 |
| `CCGS Skill Testing Framework/` | **New** at repo root; required by `skill-test` / `skill-improve` |
| `project.yaml` | **New.** From `migrate-v1-config.sh`, completed by hand (engine version, specialists, naming, budgets, `modes.rigor: standard`, `project.stage: Production`) |
| `production/migration-report.md` | **New** (script output). Legacy files not finalized |
| `.claude/hooks/*`, `.claude/settings.json` | **Not changed** — blocked by the session permission classifier; owner plan in comparison doc §6. `yaml-helper.sh` is required by 68 upstream skills |
| `docs/engine-reference/unity/` | Unchanged — upstream files target Unity 6.3, project pins 2022.3 |

---

## 2026-10-08 — Full review flow, skill audit and project review (review-only)

**Cause.** Owner request: audit the project's skill set, design an end-to-end review flow, and assess
the current design and feature state. HEAD `1b24ef7b` (`sprint-17`). No `.cs`, asset, scene, rule,
skill or hook was changed; `CLAUDE.md` was not edited (its drift is listed for the next `/doc-sync`).

| Document / file | Change |
|---|---|
| `production/review-flow.md` | **New.** Nine-phase review pipeline (R0 snapshot → R8 record), evidence tiers (`RUNTIME` / `COMPILED` / `STATIC` / `CLAIMED`), bug-ID authority rule, documentation-claim sweep, regression sweep, cadence mapped to the routines that actually run, and 8 recommended skill/hook changes |
| `production/qa/reviews/skill-audit-2026-10-08.md` | **New.** Phase R1: 79 skills / 26 agents; 13 missing agents in 6 team skills; required inputs that do not exist (`design/registry/entities.yaml`, architecture master doc, smoke critical paths); 14 skills assume `src/`; hook defects; three process seams (ID authority, doc-claim verification, regression sweep) |
| `production/qa/reviews/project-review-2026-10-08.md` | **New.** First run of the flow: demo verdict AT RISK (static only, 118 days since last playtest), feature matrix, design coverage (7 live systems without a GDD, 3 of 5 ADRs `Proposed` but implemented), review of unreviewed commits `5d1986db` / `7f632021`, documentation drift list, process metrics, ranked actions |
| `production/qa/bugs/BUG-100.md` | **New, S2.** Timed buff expiry strips all modifiers sharing source `this` in `VitalStatsBase` (item buffs, overlapping Blessing casts) |
| `production/qa/bugs/BUG-101.md` | **New, S3.** `CLAUDE.md` BUG-093/094/095 describe different defects than the bug files with those IDs |
| `production/qa/reviews/` | **New directory** for dated full-review and tooling-audit snapshots |

---

## 2026-10-05 — Mermaid lint guard

**Cause.** A `;` inside a `sequenceDiagram` message (`character-architecture-diagrams.md` §10,
line 277) ended the statement early and the diagram rendered as a parse error.

| Document / file | Change |
|---|---|
| `docs/diagrams/character-architecture-diagrams.md` | `;` → `,` in the §10 message |
| `.claude/hooks/lint-mermaid.py` | **New.** Pattern linter for Mermaid blocks: `;` and bare `#` in sequence messages, unquoted flowchart labels with brackets, `end` as a node id, `<>` generics in class diagrams, unclosed fences. Whole repo clean after the fix |
| `.claude/hooks/validate-commit.sh` | Runs the linter on staged `.md` files and **blocks** the commit on a finding |
| `.claude/rules/mermaid-diagrams.md` | **New** rule (globs `**/*.md`): syntax pitfalls per diagram type and the verify step |
| `.claude/rules/design-docs.md`, `.claude/skills/doc-sync/SKILL.md`, `docs/systems/README.md` | Point at the rule and require a clean lint run |

---

## 2026-10-05 — Doc sync against HEAD `93ba6d8e` (38 commits, sprints 16-17) + per-system layout

**Cause.** `git diff c0067f4..93ba6d8e`: shared projectile layer (`5b035b73`, `b7a0af5e`,
`7c637c0e`), runtime player spawn and LevelManager DI (`5b035b73`, `0bc36406`), start-room teleport
(`9154763f`), ability input split (`3a395fe9`), UIFlow (`0c38633d`…`f8f180d0`), 20-room data set
(`213fa5a6`…`40d2c793`). No `.cs` file was changed by this pass.

| Document | Change |
|----------|--------|
| `CLAUDE.md` | New header entry; Repository Layout (UIFlow, ProjectileBody, IProjectilePayload, orphan `IReasourceReceiver`, deleted `bullet.cs` / `BulletDataSO.cs` / `IResourceReceiver.cs`, PlayerManager, GameLifetimeScope, LevelManager, room set); VContainer registration block; Known Bugs — Bug #12, Bug #13, BUG-064 FIXED; BUG-087, BUG-092 PARTIAL; BUG-093, BUG-094, BUG-095 NEW; Demo Checklist items 9, 13, 21 updated, 25-26 added; Input Bindings; Scene Map; damage chain; `attackDamege` struck from the intentional-typo list |
| `memory/project_state.md` | Rewritten (was 2026-09-11, skipped by three passes) |
| `docs/systems/` | **New.** One folder per system (12) with `README.md` (current official doc) + `CHANGELOG.md` (when / what / from → to / why), plus an index. History before 2026-10-05 reconstructed from this file, `CLAUDE.md` and `git log -S` |

**Findings worth reading.**
- **BUG-095** — `AttackSO.attackDamege` was renamed `attackDamage` in `ddcc0a5c` (2026-09-01) without
  `[FormerlySerializedAs]`; `SnS_State1-3.asset` still store the old key, so the player sword loses its 55
  stage damage and hits for `PhysicalDamage` only (`WeaponHolderBase.CalculateCurrentDamage()`). `CLAUDE.md`, `.claude/rules/scriptableobject-data.md` and `.claude/rules/design-docs.md` still
  name `attackDamege` as a live intentional typo — the rules files were **not** edited in this pass.
- Fix dates located with `git log -S` differ from the date this pass found them: BUG-092 build fix and
  BUG-064 → `5b035b73` (09-28), Bug #13 → `9154763f` (09-30), Bug #12 → `0bc36406` (10-02).
- **Same day, second step — change logs for the other living documents.** 23 documents (10 GDDs,
  5 ADRs + 2 architecture notes, 2 diagrams, `ui-ux-flow.md`, `skill-reference.md`,
  `tech-debt-register.md`, `VERSION.md`) kept their paths and got `changelog/<doc>.CHANGELOG.md`
  beside them, generated from `git log --follow` + diff hunks (sections touched, first line removed →
  first line added) + this file's per-document rows. Each document gained a two-line `📜 Change log`
  link and nothing else. Ten of them open with an `⚠️ Out of date against code` entry listing stale
  statements (weapons-system, skill-ability-system, map-system, ability-system-diagrams,
  tech-debt-register, ADR-0002, ADR-0004, ADR-0005, character-migration-plan,
  character-architecture-analysis) — corrected in the third step below.
- **Third step — drift fixed.** All ten documents were corrected against source: `weapons-system.md`
  (ProjectileBody, damage formula, abilities decoupled, acceptance criteria), `skill-ability-system.md`
  (v1 users), `map-system.md` (Bug #13 fixed, 20 rooms, no-spawn rooms, injected `LevelManager`),
  `ability-system-diagrams.md` (wiring notes + new §10 current damage path), `tech-debt-register.md`
  (TD-023, TD-050 closed; TD-010 corrected; TD-052, TD-053 new), ADR-0004 (status banner + Amendment 1),
  ADR-0002 (status note), ADR-0005 / character-migration-plan / character-architecture-analysis
  (residual annotations). Each change log's ⚠️ entry was replaced by a "Re-synced" entry listing every
  from → to. Also: `.claude/rules/scriptableobject-data.md` gained the `[FormerlySerializedAs]` rule and
  `design-docs.md` its formula example; `.claude/skills/doc-sync/SKILL.md` now maintains
  `docs/systems/`, the per-document change logs and this file. BUG-095 re-scoped: melee keeps
  `PhysicalDamage`, it loses only the 55 stage damage (`WeaponHolderBase.CalculateCurrentDamage()`).
  `.claude/hooks/validate-commit.sh` and `detect-gaps.sh` now skip `*/changelog/*`.
- `CLAUDE.md` was stored with CRLF plus 81 stray `\r\r\n` sequences; editing normalised them, so the
  committed diff of that file will be larger than its content change.

---

## 2026-09-25 — Post-pull re-verification against HEAD `c0067f4` (ADR-0005 refactor + two fix commits)

**Cause.** Three days and eleven commits after the 2026-09-22 pass, the branch had moved from
`2a83469` to `c0067f4`. The largest change is **ADR-0005 Amendments 1-3**, which rebuilt the
character layer around shared base classes and, as a side effect, changed the Abilities v2 damage
contract. No bug documentation had been updated for any of it. Every tracked bug was re-read against
source at the new HEAD. **No `.cs` file was changed in this pass.**

### What the code did

| Commits | Change |
|---|---|
| `2aa225e` … `ece3257` | ADR-0005: `ICharacter` as identity, `CharacterInputBase`, `NegativeReceiverBase`, `StatHandlerBase`, `VitalStatsBase`, `MovementBase`/`IMovement`, `WeaponHolderBase`/`IWeaponHolder`, `AbilityHolderBase`/`EntityAbilityHolder`, `CharacterData`. `EntityAttack.cs` deleted |
| `379c267` | merge into `origin/feature/fix-player-control` |
| `b0b1337` "fix bug" | BUG-074, BUG-071 part 1, `RangeWeapon` field attribute, `DamageReceiverBase` renamed `NegativeReceiverBase` |
| `c0067f4` "fixing" | BUG-071 part 2, BUG-082 residual — **and introduced BUG-092** |

### The architectural change that invalidated the most documentation

`IAbilityServices` was reduced from five members to one:

```csharp
public interface IAbilityServices
{
    IObjecPoolService Pool { get; }
}
```

`NegativeReceiver`, `Vital`, `Stats` and `ResourceReceiver` are gone from it. The hit target now
travels as `AbilityContext.Target` (a `Collider2D`), with effects resolving `INegativeReceiver` from
it themselves, and character data is read through `IAbilityOwner.GetCurrentStatValue()` so the same
`AbilityDefinition` runs for a player or an enemy. **The set-then-invoke contract is unchanged in
shape** — assign the target, then invoke the callback, once per target — only the field it assigns
changed. `SpawnProjectileBase.cs:32-33` is still the reference implementation.

Every document that described `Services.NegativeReceiver` was therefore wrong, including CLAUDE.md's
damage chain and its Abilities v2 section.

### Status changes — eight bugs closed, two merged, one new

| Bug | Change | Evidence |
|---|---|---|
| **BUG-043** | Open → **FIXED** | `EntityAttack.cs` deleted in `f7d98b1`; the hardcoded `TakeDamage(10, …)` is gone |
| **BUG-068** | Open → **Open, scope reduced** | `AbilityHolderBase.cs:121` now null-guards `GetAbility()`. `CurrentActivationType` (`:28`) still dereferences unguarded |
| **BUG-071** | Open → **PARTIAL**, S2 → S3 | `StartCoroutine` added (`b0b1337`), dead `count` removed and parameter renamed (`c0067f4`). The recursion through the public wrapper remains |
| **BUG-074** | Open → **FIXED** | `Utility.cs:304` returns `addedValue - baseValue` — the delta. Verified exactly one caller |
| **BUG-080** | Open → **FIXED** | `ResourceReceiver` is now `: Interact` with an empty body; the field is gone |
| **BUG-081** | Open → **FIXED** | One `INegativeReceiver` implementer (`NegativeReceiverBase<TCore>`); both enemy prefabs carry 0 references to the player receiver |
| **BUG-082** | working tree → **committed** | `c0067f4` gave all three `AbilityEffectDefinition` lists `= new()`, closing the last residual |
| **BUG-088** | PARTIAL → **FIXED** | `/100f` (`379c267`) then `Random.Range(30, 75)` (`b0b1337`). The `EntityNegativeReciver.cs:27` line was removed by the refactor |
| **BUG-091** | working tree → **committed FIXED** | `379c267`; no residual |
| **BUG-066 + BUG-070** | two bugs → **one site** | Both moved into the shared `VitalStatsBase.cs:28,39,41,45,52,54,58`. One guard closes both |
| **BUG-092** | — | **NEW, S1.** `c0067f4` deleted `perTime` and left two uses of it. The project does not compile |

### One claim of mine, caught and corrected before it was written

A first draft of the BUG-079 entry asserted that ADR-0005 widened that bug, on the reasoning that an
enemy has no button to press and so could never call `StartHold()`. That is false:
`EntityAbilityState.Enter():27` calls `abilityHolder.StartHold()`, and `LogicUpdate():61-63` leaves
the `Exit` state by changing to `IdleState`. The enemy path gets the same forced reset the player
does. The entry was rewritten to say so explicitly, and BUG-079 stays S3.

### BUG-092 — the second compile break in four days

`c0067f4` deleted `public float perTime;` from `RecoveryReductionPerTimeForDuration.cs` and left both
call sites reading it (`:14`, `:17`) — `error CS0103`, twice. Same class of failure as BUG-088
(`723fab1`, four days earlier), same consequence: `Assembly-CSharp` does not build, so nothing in
this register can be verified in the Editor.

The bug file also records a second defect in the same file that survives the compile fix:
`timeCount` (`:8`) is `private` with no `[SerializeField]`, so Unity never serializes it, `[Range(1, 10)]`
draws nothing, and every HoT/DoT asset runs exactly one instant tick — silently.

Filed as **TD-051**, deliberately *not* merged into TD-048: TD-051 is the recurrence record that
justifies scheduling TD-048 (a pre-push compile check), which is now the highest-value open process
item in the project.

### Documents changed

| Document | Change |
|---|---|
| `production/qa/bugs/BUG-092.md` | **NEW.** The compile break, the GUID-level grep that proves no declaration exists, the second (serialization) defect, and the fix |
| `production/qa/bugs/BUG-063/064/065/066/068/070/071/072/073/074/079/080/081/082/083/084/086/087/088/090/091.md` | `## Re-verification — 2026-09-25 (HEAD c0067f4)` appended to each, with file:line evidence. Status lines updated for the eleven that changed, each keeping its previous text after `*Previous status line:*` |
| `production/qa/open-issues-2026-09-25.md` | **NEW.** Consolidated snapshot replacing the 2026-09-22 one: what changed, the blocker table, per-area entries, verified counts, suggested order |
| `production/qa/open-issues-2026-09-22.md` | `⚠️ SUPERSEDED` banner added at the top; content untouched |
| `docs/tech-debt-register.md` | **TD-050** (orphan `.meta` from the `NegativeReceiverBase` rename) and **TD-051** (BUG-092 as TD-048's recurrence) added. TD-042, TD-047, TD-049 marked **Closed**; TD-041 marked merged; TD-045 scope reduced. All five keep their original text after `**Original text follows.**` |
| `CLAUDE.md` | Header rewritten for HEAD `c0067f4`; Known Bugs table updated for the eleven status changes; the stale `ICharacter`, `IAbilityServices`, `EntityAttack` and damage-chain claims corrected |

### Counts, and a broken hook

32 bug files: **15 closed/fixed**, **1 accepted (deferred)**, **2 partial**, **14 open**.

`.claude/hooks/session-start.sh:29-34` prints `Open bugs: NN` by iterating over *both*
`production/qa/bugs` and `production` recursively and summing the results, so it counts every file
twice and counts closed bugs as open. It reported **62** for 31 files. The number has been wrong in
every session banner since the hook was written.

### Constraint check

No `.cs` file changed. No `production/sprint-status.yaml` change. The owner's uncommitted
`PlayerInputHandle.cs` was backed up before the pull and left untouched.

---

## 2026-09-22 (sixth pass, same day) — Owner review round 4: BUG-089 closed by design

**Cause.** The seven-gap audit of the gain-tier flow was put to the owner. Five gaps were answered,
all five answers hold, and the bug closes. This entry records the answers and what was promoted out
of the bug rather than dropped with it.

### The answers

| Gap | Owner's position | Outcome |
|---|---|---|
| **1** — paying buys nothing; nothing carries "paid" to `Apply()` | The gain fields are not designed yet; the flow is deliberately laid down to open the path later | **Accepted — not a defect.** Re-classified as *planned, unimplemented* |
| **3** — `Costs` is one all-or-nothing bundle, not a tier ladder | Same: the data shape for tiers is future work | **Accepted — not a defect** |
| **2** — a refusal calls `CancelHold()` and terminates the channel | **Intentional.** Not enough resource → no tier up **and the ability is force-released**. `CancelHold()` is the mechanism | **Withdrawn.** The reading was wrong — the design is not "drop to default and keep channelling", it is "drop to default and fire now", which is exactly what `CastInstant():50-54` does |
| **4** — charged per animation event; sustain-vs-purchase undefined | Scaffolding; and the per-animation event **is required** — it is what allows the check to happen at runtime each loop | **Accepted — by design.** The animation event is the intended runtime checkpoint |
| **6** — effect list order decides who gets the resource | **Also intentional and important**, because the same order decides which effect runs first and last. Belongs with the per-effect cost as one shared authoring note | **Accepted — promoted to a documented rule** |
| **7** — a refused tier removes the Consecrate telegraph | Note it; only Active abilities are in use | **Recorded as a note.** Not filed, not scheduled |
| **5** — `HoldRatio` always `0f` | not raised | Unchanged — independent, tracked as **BUG-083** |

### Verified: nothing is affected today

| Ability asset | `ActivationType` |
|---|---|
| `Avatar of Light.asset` | `0` — Active |
| `Blessing.asset` | `0` — Active |
| `Consecrate.asset` | `0` — Active |
| `Paladin Blessed Slash Ability.asset` | `1` — Hold |
| `SpiritBomd.asset` | `1` — Hold (part of the broken ShootSpirit pair) |

Three of the four live Paladin abilities are Active, so the `Hold` branch at
`AbilityInstance.cs:50-53` is skipped for them entirely. Every effect asset has `SubConditions: []`
and no serialized `Costs` key, so `TryCast()` returns `true` unconditionally and `CancelHold()` at
`:79` is never reached. The owner's "current logic is not affected" claim checks out against the
assets.

### Promoted out of the bug — three new rules in `.claude/rules/weapon-skill-code.md`

1. **Effect list order is authored data, not an implementation detail.** `AbilityDefinition.Effects`
   order sets execution order (`Casting()` and `Execute()` both walk it by index) *and* resource
   priority (`Effects[0]` has first claim, so a later effect can be refused because an earlier one
   already spent the resource). Reordering in the Inspector changes both. Balance decision.
2. **Per-effect `Costs` is an upgrade-tier price, not a go/no-go gate** — with the force-release
   behaviour on `Hold` spelled out.
3. ⚠️ **Do not author a per-effect `Costs` list until the tier fields exist.** Nothing carries "paid"
   through to `Apply()` and no effect has a second power level, so a cost authored today would take
   the player's resources and give nothing back.

### One residual loose end, recorded and not pursued

`AbilityInstance.IsHolding` and `AbilityHolder.IsHolding` are two fields for one fact. The forced
release calls the instance's `CancelHold()` directly, so the holder still reports `true` afterwards.
It self-heals — the state has already moved to `Do`, so
`PlayerSkillWeaponState.AnimationOnAction():30-40` takes its `else` branch next event, and the
holder's flag is cleared on button release (`PlayerInputHandle.cs:243`/`:273`). Worth knowing before
anything new reads `AbilityHolder.IsHolding`; not worth a fix on its own.

### Reopen trigger recorded, same pass

Owner decision: **BUG-089 is closed as scaffolding, not as resolved, and is to be reopened when the
project reaches the demo or release phase** — which of the two is the owner’s call then.

The two conditions that make it harmless today are both temporary. The serialized `Costs` field is
visible in the Inspector on every effect asset with no in-code guard, so a designer will eventually
author one; the rule added to `.claude/rules/weapon-skill-code.md` is the only thing in the way, and
a rule in a file is not a guard in code. And force-release (gap 2) is correct by design but has
**never actually run** — `Paladin Blessed Slash Ability.asset` is the only `Hold` ability and it
carries no effect costs, so `CancelHold()` at `Casting():79` has never been reached in play. It is
untested design, not proven design.

`BUG-089.md` now ends with a seven-point re-check list, numbered to match the original gap audit so
the two can be read side by side on reopening. The file must not be deleted or folded into another
bug — that numbering is the checklist.

### Documents changed

| Document | Change |
|---|---|
| `production/qa/bugs/BUG-089.md` | `## CLOSED — owner review round 4` appended: the answer table, the `ActivationType` audit, the rule promoted out of gap 6, the gap 7 note, the `IsHolding` loose end, and a five-step specification for whoever implements the tier feature. Status → CLOSED |
| `.claude/rules/weapon-skill-code.md` | Three rules added above the existing cost rules |
| `CLAUDE.md` | BUG-089 row rewritten as CLOSED, original text kept after "*Original entry:*" |
| `production/qa/open-issues-2026-09-22.md` | Counts updated (18 open), the §1 BUG-089 entry rewritten as closed-with-notes, the blocker table and I-1 adjusted |

### Constraint check

No `.cs` file changed in this pass. No commit beyond the documentation commit, no force push.

---


## 2026-09-22 (fifth pass, same day) — Owner review round 2: BUG-072 proposal applied, BUG-089 and BUG-091 item 1 restated

**Cause.** Three responses from the owner: approval of the BUG-072 buffer proposal, a request for a
clearer explanation of BUG-089, and a challenge to BUG-091 item 1 (*"mục 1 t trả return mà"*).
`git fetch --all` was re-run first — **remote unchanged at `2a83469`**; all `.cs` edits remain local
and uncommitted.

### Code changed — `LightningController.cs`, with owner approval

```diff
-    [SerializeField] private float radius;
-    [SerializeField] private Collider2D[] _buffer;
-    [SerializeField] private LayerMask layerMask;
+    [SerializeField] private float radius = 2f;
+    [SerializeField] private LayerMask layerMask;
+    [SerializeField] private int maxTargets = 16;
     [SerializeField] private int randomIndex;
+    private Collider2D[] _buffer;
+
+    protected override void Awake()
+    {
+        base.Awake();
+        _buffer = new Collider2D[maxTargets];
+    }
```

`Execute()` untouched — its shape was already correct. A serialized `Collider2D[]` is given
**length 0** by Unity, and `OverlapCircleNonAlloc` writes at most `results.Length` hits, so the query
was returning `0` on every call, silently. Allocating in `Awake()` also satisfies
`.claude/rules/engine-code.md`. `base.Awake()` is mandatory — `SpawnSummonBase.Awake()` is what
caches `animator`, which `Launch()` uses on the next frame.

The owner subsequently tuned `maxTargets` from `16` to `4`. Recorded, not changed: it caps how many
enemies one Consecrate strike can damage, which is a balance decision, and the field exists precisely
so that number is visible and editable.

⚠️ **BUG-072 does not close yet.** `layerMask` ships as `0` = *Nothing* and has no safe code default
(a literal would be a hardcoded layer index, forbidden by `engine-code.md` and `ai-code.md`), so it
must be set on `Lightning.prefab`. Confirm the fix by an enemy losing HP, not by a clean Console —
every failure mode in this bug has been silent.

### BUG-091 item 1 — the early return covers one case out of four

The owner is right that the guard returns. It is joined by `&&`, so it returns **only when both lists
are empty**:

| `Conditions` | `Costs` | `LEFT && RIGHT` | returns early? | what runs next |
|---|---|---|---|---|
| empty/null | empty/null | `true` | yes | — |
| 2 entries | 2 entries | `false` | no | both loops fine |
| **null** | **2 entries** | `false` | **no** | `foreach (… in Conditions)` → **NRE** |
| **2 entries** | **null** | `false` | **no** | `foreach (… in Costs)` → **NRE** |

The guard protects the case that needs no protection — an empty list iterates zero times and throws
nothing anyway — and skips the two that do. Fix recorded: one `if (list != null)` per loop, with the
combined early return deleted. A **fifth site** was found in the same file: `GetCostValues()`
(`:74-77`) walks `Costs` with neither a list guard nor an element guard.

### BUG-089 — restated as one worked example

Effect A costs 20 Mana (a per-effect `Costs` entry), player has 10. At `Cast`: `A.TryCast()` returns
`false`, so `PayCost(A.Costs)` is skipped — A is **not** charged — and `CancelHold()` runs. `:54`
then advances to `Do`, where `Execute():147` calls `A.Apply()` with no check of any kind.
**Refusing an effect currently makes it free, not blocked.**

Left as a question rather than a defect claim, because one reading makes it intentional: `TryCast()`
gates only the `Cast` phase, and `Apply()` is the ability resolving — which is exactly the Consecrate
telegraph/payload shape. Owner picks one: write that rule into `.claude/rules/weapon-skill-code.md`,
or give `Execute()` a record of which effects refused. Dormant either way — every live effect asset
has `SubConditions: []` and no serialized `Costs`, so `TryCast()` cannot return `false` today.

### Documents changed

| Document | Change |
|---|---|
| `production/qa/bugs/BUG-072.md` | `## Proposal applied` appended: the diff, a before/after table with the reason for each change, the `base.Awake()` warning, and the remaining Inspector step spelled out. Status line rewritten |
| `production/qa/bugs/BUG-089.md` | `## Restated plainly` appended: the 20-Mana worked example step by step, the two readings in a decision table, and the per-asset audit proving it dormant |
| `production/qa/bugs/BUG-091.md` | `## Owner review round 2` appended: the four-row truth table for the `&&` guard, the per-list fix, the newly found `GetCostValues()` site, and a six-row status table for the bug's items |
| `CLAUDE.md` | BUG-072, BUG-089 and BUG-091 rows rewritten to match |


### Round 3, minutes later — BUG-082 and BUG-091 closed by the owner

Three more edits landed in the working tree while this entry was being written:

- `AbilityDefinition.cs:25` — `public List<StatCost> Costs = new();`
- `AbilityDefinition.cs:67-75` — `CheckPayCostValid()` **deleted** (zero callers, body already
  inlined into `TryStart()`)
- `AbilityEffectDefinition.cs:26` — operands swapped to `Costs == null || Costs.Count == 0`

**BUG-082 is FIXED** — both sites gone, one swapped and one deleted.
**BUG-091 is FIXED** — four of its six items fixed outright, and the `= new()` makes the other two
(the `&&` early return, and `GetCostValues()` walking `Costs` unguarded) **unreachable**: all three
lists on `AbilityDefinition` now carry initialisers, so no loop on that class can meet a null. What
is left is cosmetic — the `&&` block at `:52-55` is now redundant and reads as a null guard it no
longer needs to be. Recorded as a tidy-up, explicitly not recommended for sprint time.

One adjacent site found while verifying and **not** folded into either bug:
`AbilityEffectDefinition.SubConditions` (`:7`) has no `= new()` and is dereferenced at `:13`
(`if (SubConditions.Count > 0)`). Same shape, other class, one character.

The owner also tuned `LightningController.maxTargets` from `16` to `4` — a balance decision,
recorded and not changed.

### Constraint check

Two `.cs` files changed across passes four and five, both at explicit owner request:
`SpawnProjectileBase.cs` (BUG-075, one word) and `LightningController.cs` (BUG-072, buffer
allocation). `EntityMovement.cs` and `AbilityDefinition.cs` are the owner's own uncommitted work and
were not touched. No commit, no push.

---


## 2026-09-22 (fourth pass, same day) — Owner review of the post-fetch findings; BUG-075 fixed in code

**Cause.** The post-fetch findings from the entry below were put to the owner. Four were challenged
or decided, one fix was requested, and four uncommitted `.cs` edits had appeared in the working tree
since that entry was written. `git fetch --all` was re-run first: **the remote is unchanged at
`2a83469`** — every edit described here is local and uncommitted.

This is the first pass in this series that changed a `.cs` file, and it did so at explicit owner
request. That request supersedes the "no `.cs` edits" constraint for this one file only.

### Code changed — one file, at owner request

`Assets/Script/System/Abilities/Runtime/SpawnMono/SpawnProjectileBase.cs:29`

```diff
-    private void OnTriggerEnter(Collider other)
+    private void OnTriggerEnter2D(Collider2D other)
```

**BUG-075 → FIXED.** One word, no other change. The body (`:31-33`) was already correct and is the
reference implementation of the set-then-invoke contract; it had simply never been dispatched to.
No null guard was added, deliberately: `TryGetComponent` leaves the receiver null for a non-receiver
collider, and the effect's `if (negativeReceiver != null)` guard is what handles that.

Two things the fix exposes, recorded in `BUG-075.md` but not filed as bugs: the projectile does not
despawn on hit and so re-triggers on everything it passes through, and it carries no layer mask.

### Owner decisions and corrections

| Item | Owner position | Verified outcome |
|---|---|---|
| **BUG-088** — build break | *"t đâu thấy có issue gì"* | **Half right.** `Random.range` → `Random.Range`, `trasnform.postion` → `transform.position`, `Vector3.Lerp` → `Vector2.Lerp` are all fixed in the working tree and the project compiles, which is why nothing is visible. ❌ **`Random.Range(10, 100)/100` is still integer division.** Both operands are `int`, the largest numerator is 99, and `99 / 100 == 0` — so `rangeToCheck` is `0` on every call, `Vector2.Lerp(a, b, 0)` returns `a`, and the method assigns the entity its own position. The feature is dead and reports nothing. Fix: `/ 100f`. **S1 → S3 once the build fix is committed** |
| **BUG-089** — refused `TryCast()` | *"không return nữa đây là method void"*, *"casting đã chuyển sang void"* | **Accepted; claim re-framed and fix sketch withdrawn.** With `Casting()` `void`, `CancelHold()` reads as the channel terminator for a `Hold` ability and `CastInstant():52` is then correct — that half of the original finding is wrong and is withdrawn. What remains is a question, not an assertion: `Execute():139-148` calls `Apply()` on every effect unconditionally, so an effect that refused at `Cast` still fires at `Do`, and pays nothing. **Dormant** — audited every `.asset` under `Assets/SO/Skill/`: every live Paladin effect has `SubConditions: []` and no serialized `Costs`, so `TryCast()` cannot return `false` today. **S2 → S3** |
| **BUG-090** — orphaned condition asset | *"đã xóa script đó"* | **Correct, and that is the premise of the bug, not a refutation.** The **script** `HasEnoughManaCondition.cs` was deleted (BUG-077, correctly closed). The **asset** `Assets/SO/Skill/Conditions/Has Enough Mana Condition.asset` is still on disk — re-verified by `ls` and by `git status` showing no deletion — and its `m_Script` guid `6f896bb2…` now resolves to 0 files. `ShootSpirit.asset` and `SpiritBomd.asset` still reference it. **Open, unchanged** |
| **BUG-063** — `[SerializeField]` on `Stat.modifiers` | keep through development, remove at demo prep | **Recorded as ACCEPTED (deferred).** This is a deliberate trade and it supersedes the "one-line fix, no blocker, carried 29+ cycles" framing in this file and in `CLAUDE.md`. The cost is documented alongside it: Play Mode in the Editor *is* `UNITY_EDITOR`, the leak is silent, and it has already reached git once. Mitigation recorded: check `git status` for a dirty `Assets/SO/Stat/*.asset` after any Play Mode session. Re-evaluation triggers listed |
| **BUG-082 / BUG-091** — *"tại sao phải đảo toán hạng"* | question | **Answered in `BUG-091.md`.** `\|\|` evaluates left to right and evaluates the right operand only when the left is `false`. In `Costs.Count == 0 \|\| Costs == null`, `.Count` runs first, so when `Costs` is null it throws before the null test is ever reached: the guard is unreachable in the only case it exists for. Swapping works because `Costs == null` is safe on a null reference and short-circuits before `.Count`. Latent, not live — Unity's serializer materialises an empty list on asset load |

### Owner fixes found in the working tree (uncommitted, not by this pass)

| File | Change | Effect |
|---|---|---|
| `EntityMovement.cs` | three identifier/type fixes | **BUG-088 partial** — builds again; integer division survives |
| `AbilityDefinition.cs` | `if (condition == null) continue;` and `if (cost == null) continue;` added to `TryStart()` | **BUG-091 defect 2 closed.** `StatCost` is a `class` (`:98`) so `cost == null` is valid. Also absorbs BUG-090's one live consequence |
| `LightningController.cs` | overlap query implemented — `OverlapCircleNonAlloc`, assign receiver, `base.Execute()` per target | **BUG-072 partial.** Shape is correct. ⚠️ `_buffer` is a serialized `Collider2D[]` that nothing allocates, so Unity gives it **length 0** and `OverlapCircleNonAlloc` returns `0` every call, silently. `radius` and `layerMask` also default to `0` / *Nothing*, and none of the three fields exist yet in `Lightning.prefab:119-122`. Recommended: allocate in an `Awake()` override that calls `base.Awake()` (which caches the Animator) |

### Documents changed

| Document | Change |
|---|---|
| `production/qa/bugs/BUG-075.md` | `## FIXED — 2026-09-22, at owner request` appended with the diff, the reason no null guard was added, and the two exposed follow-ups. Status line rewritten, previous one kept inline |
| `production/qa/bugs/BUG-063.md` | `## Owner decision — ACCEPTED for the development phase` appended: the decision, what the acceptance costs, three mitigations, and the re-evaluation triggers |
| `production/qa/bugs/BUG-088.md` | `## Owner review` appended: which defects are fixed, then integer division demonstrated with a value table and a two-line proof. Severity path S1 → S3 stated |
| `production/qa/bugs/BUG-089.md` | `## Owner review` appended: `void` design accepted, `Hold`-path claim and `bool`-return sketch withdrawn, the remaining item restated as a design question, and the per-asset audit proving it dormant |
| `production/qa/bugs/BUG-090.md` | `## Owner review` appended: the script/asset distinction in a two-row table, with the `ls` and `grep` output re-run after the review |
| `production/qa/bugs/BUG-091.md` | `## Owner review` appended: the operand-order answer in full, the owner's element guards recorded as closing defect 2, and a four-row table of what is still open |
| `production/qa/bugs/BUG-072.md` | `## Owner fix` appended: the implementation recorded as correct in shape, then the three zero-defaulting fields, with the `Awake()` override sketch and the `base.Awake()` warning |
| `CLAUDE.md` | Header block extended with the four working-tree edits and the two decisions. Rows rewritten for BUG-063 (ACCEPTED), BUG-072 (PARTIAL), BUG-075 (FIXED), BUG-088 (PARTIAL), BUG-089 (S3, re-framed), BUG-091 (PARTIAL) — each keeping its original text after "*Original entry:*" |

### Constraint check

One `.cs` file changed, at explicit owner request: `SpawnProjectileBase.cs`, one word. The three
other modified `.cs` files are the owner's own uncommitted work and were not touched. No commit, no
push.

---


## 2026-09-22 (third pass, same day) — Post-fetch re-verification against HEAD `2a83469`

**Cause.** `git fetch` brought two commits that landed after both of the day's earlier passes:
`723fab1` ("coding") and `2a83469` ("coding"). Both were re-read against source. Every statement
below cites the file and line it was read from. No `.cs` file was modified in this pass.

The two earlier entries for 2026-09-22 are left intact above, including the claims this entry
supersedes, so the drift stays auditable.

### Headline: the project does not compile at HEAD

`723fab1` added `EntityMovement.SetPositionToCheck()` (`EntityMovement.cs:161-165`) containing two
identifiers that do not exist — `Random.range` (the member is `Random.Range`) and
`trasnform.postion`. `Assembly-CSharp` fails with CS0117 and CS0103.

Consequence for this register: **no bug in it can be verified in the Editor until that is fixed.**
Everything recorded in this pass is static analysis. Filed as **BUG-088** (S1, Priority 1), with the
systemic cause filed as **TD-048** — there is no CI, no compiling pre-push hook, and no `.asmdef`,
so nothing in the pipeline compiles this project except a human opening Unity.

Two further defects live in the same five lines and are invisible until it builds:
`Random.Range(0, 100)` binds the `int` overload, so `/100` is integer division and the value is
always `0`, making `Vector3.Lerp` return the entity's own position; and a `Vector3` result is
assigned into a `Vector2` field, against `.claude/rules/gameplay-code.md`.

### Three bugs closed by `2a83469`

| Bug | Evidence |
|---|---|
| **BUG-076** (all four sub-items) | `AbilityDefinition.TryStart()` (`:50-64`) is a single gate that walks `Conditions` once and then compares each `Costs` entry against `abilityContext.Services.Vital.GetCurrentStatValue(cost.statType)` — generic over `StatType`, so Avatar of Light's 50 HP cost is validated where the Mana-only condition could not see it. That closes **(b′)**. `ValidateConditions()`, `TryPayCost()` and the `AbilityHolder.cs:109-112` walk are all deleted, leaving one walk — that closes **(c)**. (a) was already by design, (b) already withdrawn |
| **BUG-077** | `HasEnoughManaCondition.cs` and its `.meta` deleted. All four Paladin ability assets rewritten from a one-entry `Conditions` list to `Conditions: []`. No code path writes runtime values into a committed condition asset any more |
| **BUG-085** | `NotDeadCondition.cs` and its `.meta` deleted. `Assets/Script/System/Abilities/Conditions/` is now empty, so the `[CreateAssetMenu]` hazard — a designer authoring a silent no-op gate — is gone with it |

`Casting()` was also renamed `TryCast()` (`AbilityEffectDefinition.cs:11`), exactly as the owner said
it would be in the review recorded in the entry above.

### Four bugs filed

| ID | Sev | Summary |
|---|---|---|
| **BUG-088** | S1 | `EntityMovement.SetPositionToCheck()` does not compile. Blocks everything. Also: integer division makes the method a no-op once fixed, and `EntityNegativeReciver.cs:27` dereferences a `GetCoreComponent` result unguarded on the live damage path |
| **BUG-089** | S2 | A refused `TryCast()` does not stop the cast. `Casting():79` responds to a refusal by calling `CancelHold()` — which clears `IsHolding`, the very flag `CastInstant():52` tests — so the ability skips its hold check, falls through to `ChangeState(Do)`, and `Execute()` applies the refused effect with no gate and starts the cooldown. Also desynchronises `AbilityInstance.IsHolding` from `AbilityHolder.IsHolding` |
| **BUG-090** | S3 | `Assets/SO/Skill/Conditions/Has Enough Mana Condition.asset` survived the deletion of its script. Its `m_Script` guid `6f896bb258601fc4cb5fc183399618ea` resolves to 0 `.meta` files; `ShootSpirit.asset` and `SpiritBomd.asset` still reference it, and both are reachable from `PlayerTest.prefab` |
| **BUG-091** | S3 | `AbilityDefinition.TryStart()` lost the `if (condition == null) continue` guard the deleted `ValidateConditions()` had — which is what BUG-090's asset would trigger; its `&&` early-return lets a null `Costs` or `Conditions` reach a `foreach`; and `CheckPayCostValid()` (`:67-75`) was added with zero callers, reproducing BUG-082's null-check-after-dereference verbatim in a second file |

BUG-089 and BUG-091 are grouped as **TD-049** — one commit, one review pass closes all three loose
ends.

### Verified unchanged

`LightningController.cs` was touched by `723fab1`, but the change is one trailing-space line; the
overlap query is still three comment lines, so **BUG-072** stands exactly as the owner review scoped
it. Also re-read and unchanged: BUG-063 (`Stat.cs:63-66`), BUG-068 (`GetAbility()` still zero
callers), BUG-071, BUG-073 (plus a second broken reference, see BUG-090), BUG-074, BUG-075
(`OnTriggerEnter(Collider)` still 3D at `:29`), BUG-079, BUG-080, BUG-082, BUG-083, BUG-084
(`find Assets -name "*.asmdef"` still returns 0), BUG-086, BUG-087.

### Documents changed

| Document | Change |
|---|---|
| `production/qa/bugs/BUG-088.md` … `BUG-091.md` | **New.** Full evidence, reproduction, fix sketch and cross-references for each |
| `production/qa/bugs/BUG-076.md` | `## Re-verification — 2026-09-22 (post-fetch …)` appended: the `TryStart()` gate quoted, the three-walk table showing each site deleted, Status → **FIXED**. The owner-review section above it is untouched |
| `production/qa/bugs/BUG-077.md`, `BUG-085.md` | Same heading appended, deletion evidence quoted, Status → **FIXED**; BUG-077 points at BUG-090 and BUG-091 as the residuals it did *not* close |
| `production/qa/bugs/BUG-072.md` | Appended: `723fab1`'s change to the file is whitespace only; scope unchanged; note that it cannot be tested until BUG-088 lands |
| `production/qa/bugs/BUG-082.md` | Appended: the defect now exists at **two** sites, the second added by `2a83469`; BUG-091 recommends deleting rather than fixing the new one |
| `production/qa/bugs/BUG-068.md`, `BUG-073.md`, `BUG-079.md`, `BUG-083.md` | Appended dated re-verification blocks. BUG-073 gains a second missing-script reference; BUG-079 gains a note that BUG-089's fix sketch routes through `Exit()` and so inherits it |
| `CLAUDE.md` | New dated header block at the top, with the compile break first; the previous header demoted to "Previous entry" intact. BUG-076/077/085 rows rewritten as FIXED with their original text preserved after "*Original entry:*"; four new rows BUG-088…BUG-091; the "v2 does not currently work" block and the repo-layout annotations for `AbilityInstance` / `AbilityContext` / `AbilityEffectDefinition` / `Conditions/` updated; demo-checklist item 21 re-ordered behind BUG-088 with the old ordering kept beneath it |
| `docs/tech-debt-register.md` | **TD-048** (no compile gate anywhere — the root cause of BUG-088) and **TD-049** (the three loose ends from `2a83469`) added. Nothing removed |
| `docs/diagrams/ability-system-diagrams.md` | **§1–§8 left unedited.** New **§9** appended: what the two commits did, the build break, a redrawn activation-path diagram showing the single `TryStart()` gate and BUG-089's fall-through, a corrections table against §6/§8, revised strengths/weaknesses, and a revised fix order with BUG-088 as step 0. Navigation block at the top updated to point at §9 first |
| `.claude/rules/weapon-skill-code.md` | Rewritten where it now reads false: `Casting()` → `TryCast()` throughout, the three dispatch methods renamed, the ability-scope-cost warning replaced with the shipped `TryStart()` gate and the instruction to author costs in `AbilityDefinition.Costs` rather than a per-stat condition class, the shared-`ScriptableObject` rule updated to note its example was deleted (while the rule stands for `Stat.modifiers`), and two new warnings added for BUG-089 and BUG-091 |

### Constraint check

`git diff --stat -- '*.cs'` is empty. No `.cs` file was modified, no commit was made, no push. The
working tree contains documentation changes only.

---


## 2026-09-22 (later same day) — Owner review: three findings corrected or retracted

**Cause.** The findings from the re-verification pass earlier the same day were put to the owner.
Three were challenged. Each was re-checked against source and against the live `.asset` files; two
were wrong, one was misattributed. This entry records the corrections and, per the log's own
convention, **nothing from the earlier entry was deleted** — the claim and its rebuttal both stay on
the record.

### What changed

| Finding | Owner's position | Verified outcome |
|---|---|---|
| **BUG-072** — framed as an architectural defect: "`Action<AbilityContext>` cannot carry a hit target, so per-hit state is smuggled through a shared mutable field" | `SummonExecute` is a callback invoked elsewhere, after the caller has set `Services.NegativeReceiver`; the `!= null` guard is deliberate | **Owner right — escalation WITHDRAWN.** Set-then-invoke is the intended contract and is already correctly implemented at `SpawnProjectileBase.cs:31-33` (assign, then `_callback.Invoke` — adjacent and synchronous, so no interleaving window; the earlier "overwritten by whichever object last hit" claim was wrong). The summon invoke wiring exists too: `SpawnSummonBase.cs:12-15` fires the callback from a Unity Animation Event and `LightningController.cs:18` calls `base.Execute()`. **Only the overlap query is missing** — `LightningController.cs:12-19`, still three comment lines. Bug returns to its original scope |
| **BUG-078** — "double spawn from two prefab fields, still open" | Deliberate: the effect controls two objects within one effect | **Owner right — finding RETRACTED, bug CLOSED.** Verified in `Assets/SO/Skill/Paladin/Ability/Consecrate/Effect/Paladin Spawn Consecrat Effect.asset`: `Prefab` → `RuneCircle.prefab` (Cast-phase telegraph; `Execute()` = `//Do nothing`, correct for something that deals no damage), `summonPrefab` → `Lightning.prefab` (Do-phase payload, `SummonExecute`). Telegraph-then-strike. `RuneCircleController` being an empty subclass is consistent. The inverted-return half remains fixed in `73ab8e7`, so the whole bug is closed with no code change |
| **BUG-076 (a)** — "Hold re-charges per-effect cost every dispatch" | Correct flow, intended | **Accepted as by design** (channelled cast). Additionally verified **dormant**: no effect asset in the project carries a serialized `Costs` list — all seven predate the field added in `73ab8e7`, so `TryPayEffectCost()` returns at `statCosts.Count == 0`. Blessed Slash (the only `Hold` ability) pays its 5 Mana once from the ability-scope list |
| **BUG-076 (b)** — "`TryPayEffectCost` never checks affordability" | The check is already in the base class; `Casting()` will be renamed `TryCasting()` to make that legible | **Owner right for the effect-scope list — WITHDRAWN.** `AbilityEffectDefinition.Casting():20` calls `CheckPayCostValid()`, and `AbilityInstance.cs:83-86` pays only inside that gate. **But the ability-scope list has no gate at all**: `TryPayCost()` (`:164-178`) pays unconditionally and `HasEnoughManaCondition` reads `StatType.Mana` only. `Avatar of Light.asset` costs 40 Mana (`statType: 101`) **+ 50 HP** (`statType: 100`); the HP half is validated by nothing, and `Reduction()` clamps at 0. Re-filed as **BUG-076 (b′)**, S2, live |
| **BUG-076 (c)** — "conditions walked 3× per activation" | Not understood | **Stands.** Restated in full in `BUG-076.md` with the complete call chain: `AbilityHolder.cs:109-112` (walk 1), `AbilityInstance.cs:44` (walk 2), `AbilityInstance.cs:166-171` (walk 3 — a verbatim duplicate of walk 2, five lines later in the same call). Each walk writes to a committed `.asset` via BUG-077 ⇒ three asset writes per button press |

### Net effect on the bug list

- **BUG-078: CLOSED** (S1 → non-issue). Half fixed, half retracted.
- **BUG-072: still open, scope reduced** to its original filing — summon target resolution
  unimplemented. The "no v2 effect deals damage" *outcome* is unchanged and still true, but the
  *cause* is now correctly stated as two independent implementation gaps (BUG-075 for projectiles,
  BUG-072 for summons), not one design flaw. Either can be fixed without the other.
- **BUG-076: S1 → S2**, re-scoped a second time. (a) and (b) resolved; (b′) and (c) open.
- **TD-046: WITHDRAWN** — kept in the register as the record of a retracted claim, marked
  *do not action*.
- Two behaviours are now recorded as **confirmed by design** rather than defects: the channelled
  per-effect cost on `Hold` abilities, and the `if (negativeReceiver != null)` guard pattern in the
  spawn effects.

### Documents changed

| Document | Change |
|---|---|
| `production/qa/bugs/BUG-072.md` | `## Owner review — 2026-09-22` appended: escalation withdrawn, set-then-invoke confirmed correct with the reference implementation cited, scope returned to the missing overlap query, revised fix sketch using `OverlapCircleNonAlloc` per `.claude/rules/engine-code.md` |
| `production/qa/bugs/BUG-078.md` | `## Owner review` appended with the asset evidence; **Status → CLOSED**, severity annotated as downgraded-to-non-issue. Follow-up suggested (not filed): `[Header]`/`[Tooltip]` on `Prefab` vs `summonPrefab`, since the two are indistinguishable in the Inspector and that is what caused the misreading |
| `production/qa/bugs/BUG-076.md` | `## Owner review` appended: (a) accepted by design + the per-asset `Costs` audit proving it dormant; (b) withdrawn with the gate chain quoted; (b′) newly stated with the Avatar of Light asset evidence; (c) restated in full with the three-walk call chain. Severity S1 → S2, Priority 1 → 2, Status rewritten |
| `docs/tech-debt-register.md` | TD-046 rewritten as WITHDRAWN/Void with the reason, marked *do not action this entry* |
| `CLAUDE.md` | BUG-072, BUG-075, BUG-076 and BUG-078 rows rewritten. "v2 does not currently work" block rewritten around the two-independent-gaps table instead of the withdrawn architectural claim, and the closed/by-design items listed. Damage-chain ability branch rewritten to state the contract first, then the two gaps |
| `.claude/rules/weapon-skill-code.md` | Four rules rewritten: the spawn-damage contract is now stated positively as set-then-invoke with `SpawnProjectileBase.cs:31-33` named as the shape to copy; `Casting()` documented as a gate (rename to `TryCasting()` noted) with the two-object case called out as legitimate; the shared-`ScriptableObject` rule split so `_context`/`.dir` is described as load-bearing rather than a violation; the cost rule rewritten around one-off vs channelled cost, with the ability-scope affordability gap (b′) as the live warning |
| `docs/diagrams/ability-system-diagrams.md` | **§6 and §7 left unedited.** New **§8 Owner review** appended: corrections table, a corrected damage-path diagram (contract → two independent gaps), a corrected Consecrate sequence diagram (telegraph → payload), and revisions to §7 — weakness #1 withdrawn, #2 softened, #3 split, #5 re-aimed, a new strength added for the one-off/channelled cost distinction, and a revised fix order that no longer blocks on a design decision |
| `production/sprint-status.yaml` | Owner decision (option C) recorded — see below |

### Owner decision — S14-01 / S14-14 (option C)

Both stories cover bugs that are now fixed in code but have no Play Mode confirmation. The owner
chose **not to close them**.

Implemented conservatively: **no `status:` value was changed and no story was closed.** Only the
free-text `blocker:` field on S14-01 (BUG-067) and S14-14 (BUG-069) was filled in, recording what
landed, what evidence exists, and what is still missing. `needs-verification` was deliberately **not**
introduced as a status value — it is not in this file's vocabulary (`backlog` / `ready-for-dev` /
`done`) and `/story-done` would not understand it. A dated comment block explaining all of this was
added under the file's existing "DO NOT edit manually" header. Both stories should be closed through
`/story-done` after the first Play Mode session.

---

## 2026-09-22 — Bug-documentation re-verification pass

**Cause.** Two ability commits landed after the 2026-09-21 doc-sync and were never reviewed:
`73ab8e7` ("coding update flow ability, update logic cost") and `e2cb75e` ("done"), reaching `main`
through the merge `d17fcc5`. `CLAUDE.md` still declared HEAD `15242e6`. Separately, the 2026-09-21
pass had introduced three claims that source does not support. Every tracked bug and the
tech-debt register were re-read against `Assets/Script/` at `d17fcc5`.

**Scope constraint.** Documentation only. **No `.cs` file was changed** —
`git diff --stat` shows zero source files touched. `production/sprint-status.yaml` was deliberately
not edited: closing a story is a production decision for the owner, made through `/story-done`.
Status changes below therefore live in the bug files and `CLAUDE.md`, and the sprint files still
list the old state — see "Handover" at the end.

### Status changes, with evidence

| Bug | Was | Now | Decisive evidence |
|---|---|---|---|
| BUG-069 | Open ("apparently fixed, unverified") | **FIXED** | Full loop present: `AbilityHolder.cs:107` calls `CanStart()`; `AbilityInstance.cs:192` sets; `:23-30` ticks; driven by `AbilityHolder.cs:51-59` from `PlayerBasicState.cs:32` / `PlayerSkillWeaponState.cs:68`; gated at `PlayerInputHandle.cs:254` |
| BUG-067 | Apparently fixed (unverified) | **FIXED** | `ResourceReceiver.cs:17-24` polarity correct; consumer `RecoveryEffectDefinition.cs:13` confirms. Two *unrelated* defects in the same file split out as BUG-080 / BUG-081 rather than closed with it |
| BUG-078 | Open (two defects in one) | **PARTIAL** | Inverted return fixed in `73ab8e7` (`SpawnSummonEffect.cs:20-25`); double spawn still open — `Casting()` spawns `Prefab`, `Apply()` spawns `summonPrefab`, at states `Cast` and `Do` of the same cast |
| BUG-076 | Open (double-charge) | **RE-SCOPED, open** | Original defect fixed by a design change: two disjoint cost lists now exist (`AbilityDefinition.cs:25`, `AbilityEffectDefinition.cs:9`). Three new defects replace it — see below |
| BUG-072 | Open — PLAUSIBLE | **Open — CONFIRMED, widened** | The only writer of `Services.NegativeReceiver` repo-wide is `SpawnProjectileBase.cs:32`, inside the dead 3D callback; `AbilityContext.cs:37-47` never assigns it ⇒ always null ⇒ **no Abilities v2 effect deals any damage** |
| BUG-073 | Open (suspected) | **Open — CONFIRMED by GUID** | `ShootSpirit.asset:12` guid `ac9ac7c011812d042ac992007bc0cf48` resolves to **0** `.meta` files under `Assets/` |
| BUG-079 | Open, S2 | **Open, S3** | Consequence corrected — see below |
| BUG-066 / BUG-070 | Two separate entries | Open, **recorded as one defect, two instances** | Near-verbatim duplicate classes; neither file contains a single `TryGetValue`/`ContainsKey` |

### Claims corrected — all three originated in the 2026-09-21 pass

1. **BUG-063 — the `#if UNITY_EDITOR` guard is not a mitigation.** `CLAUDE.md` framed it as
   narrowing the blast radius. Play Mode in the Editor *is* `UNITY_EDITOR`, which is precisely the
   leak path the capitalised comment at `Stat.cs:49-62` warns about; the guard only protects the
   player build, where `.asset` files are read-only anyway. The framing is why a three-line deletion
   has been carried 29+ cycles. Corrected in `CLAUDE.md` (Known Bugs row, tree annotation) and
   `production/qa/bugs/BUG-063.md`.
2. **BUG-079 — "castable once per scene load" is false.** `AbilityHolder.StartHold()` (`:143-148`)
   forces `ChangeState(AbilityState.Start)` on every fresh press via `PlayerInputHandle.cs:254-256`,
   so abilities do re-cast. What remains is a layering defect: the instance cannot reset itself.
   Severity lowered S2 → S3. Also propagated: `docs/diagrams/ability-system-diagrams.md` lines 226
   and 248 still carry the wrong claim and are flagged in the handover below.
3. **BUG-074 — there is no work-in-progress fix.** An earlier review recorded an uncommitted,
   ineffective edit in `Assets/Script/Utility/Utility.cs` (a dead `finalValue` variable). Verified
   2026-09-22: `git status --porcelain` is empty and `ModifierStatsCalculate` (`Utility.cs:274-304`)
   contains no such variable. Anyone picking BUG-074 up starts from the untouched version.

### Eight defects filed for the first time

| ID | Severity | Summary |
|---|---|---|
| BUG-080 | S1 | `ResourceReceiver.vitalStatsComponent` (`:5`) is assigned only inside `ReceverModifierGroup()` (`:13`); `Recovery()`/`Reduction()`/`BuffDebuffForDuration()` dereference it unresolved. Live on the item-pickup path via `RecoveryEffectDefinition.cs:13`. `TakeDamage()` escapes only via a shadowing local |
| BUG-081 | S2 | Two `INegativeReceiver` implementers with byte-identical bodies, **both on `PlayerTest.prefab`** (verified by GUID). Player-side twin of the closed BUG-053. Secondary: `EnemyPrefab.prefab` carries the *player* `NegativeReciver` and no `EntityNegativeReciver` |
| BUG-082 | S3 | `if (Costs.Count == 0 \|\| Costs == null)` — `\|\|` short-circuits, so the null test is unreachable. Latent only because Unity's serializer materialises empty lists; becomes live the moment code-constructed instances appear (i.e. in tests) |
| BUG-083 | S2 | `AbilityContext.HoldTime` / `.HoldRatio` are plain fields snapshotted by `BuildContext()` *before* `StartHold()` zeroes the counter, and never rebuilt — always `0f`. Masked because all four Paladin abilities have `MaxHoldTime = 0` |
| BUG-084 | S2 | **No `.asmdef` anywhere under `Assets/`**, and `tests/` sits outside the Unity asset tree. Test Runner can neither compile nor discover a test. Precondition of TD-014, not a symptom |
| BUG-085 | S3 | `NotDeadCondition.IsMet()` body commented out, always `true`. Dormant (no asset references it) but carries `[CreateAssetMenu]` |
| BUG-086 | S2 | `PlayerDeathState.LogicUpdate()` never consumes `Status` and never changes state ⇒ `ON_PLAYER_DEATH` emitted every frame. Violates the durable-`Status` contract in `manager-event-code.md`. Was only a parenthetical inside BUG-065 |
| BUG-087 | S1 | `ON_PLAYER_DEATH` has zero subscribers; no `GameManager` exists; player `VitalStatsComponent` has no reset path; `ON_REALOAD_GAME` has 0 emitters and 0 subscribers. **Death is a permanent hard lock.** Closes the open half of Bug #6 / S10-08 |

BUG-076's three replacement defects are recorded inside `BUG-076.md` rather than as new IDs, since
they occupy the same code and the same open design question: (a) Hold abilities re-charge
per-effect cost every dispatch (`AbilityInstance.cs:57-65`, live on Blessed Slash); (b)
`TryPayEffectCost()` (`:155-162`) never checks affordability and `Reduction` clamps at 0, so an
unaffordable cast drains to zero instead of being refused; (c) conditions are evaluated 3× per
activation (`AbilityHolder.cs:109-112`, `AbilityInstance.cs:44`, `:166-171`), each evaluation
writing to a committed asset via BUG-077.

### Documents changed

| Document | Change |
|---|---|
| `CLAUDE.md` | New header entry (HEAD corrected `15242e6` → `d17fcc5`). Known Bugs preamble rewritten with this pass's status changes and the three corrections. All fifteen BUG-063…BUG-079 rows rewritten from source; eight rows added (BUG-080…BUG-087). "v2 is not healthy" block rewritten around BUG-072 as the subsuming defect. Damage-chain section: player branch rewritten (death is a dead end), new "Player ability hits anything — ❌ DOES NOT WORK AT ALL" branch added. Repo-layout annotations updated on 12 lines. Demo checklist: items 6, 20 and 21 rewritten; items 23 (test pipeline) and 24 (death recovery path) added |
| `production/qa/bugs/BUG-063…079.md` | Dated `## Re-verification — 2026-09-22` section appended to each, with file:line evidence. Status lines updated on 067, 069, 072, 074, 076, 078, 079, 066, 070. `**Priority**` field added to BUG-075…079, which had none and appeared in no sprint or carry-over list. BUG-079 severity S2 → S3 |
| `production/qa/bugs/BUG-080…087.md` | New, in the existing BUG-*.md format |
| `docs/tech-debt-register.md` | Header date and counts updated (43 → 47 items). TD-014 re-scoped as blocked by TD-044. TD-044 (asmdef/test pipeline), TD-045 (death recovery path), TD-046 (`NegativeReceiver` shared mutable state / callback signature), TD-047 (duplicate player `INegativeReceiver`) added |
| `.claude/rules/weapon-skill-code.md` | "Rules that exist because of open bugs" block rewritten. Corrected a wrong bug ID (`SpawnEffectBase._context`/`.dir` is BUG-078, not BUG-079). Four rules added: no v2 effect deals damage today; `Casting()` and `Apply()` run at different phases of one cast; the 3D trigger form compiles clean with no warning; `HoldTime`/`HoldRatio` are always `0f`; cost now comes from two disjoint lists |
| `.claude/rules/test-standards.md` | Warning added under "Unity Test Naming": the `tests/EditMode/` / `tests/PlayMode/` paths this file prescribes do not compile, and no test can be written to them until BUG-084 / TD-044 is resolved. This file has prescribed non-working paths since it was written |
| `docs/diagrams/ability-system-diagrams.md` | **Additive only — §1–§5 untouched.** Pointer block added under the existing defect list, then **§6 Current Version** (five stale §1–§3 annotations tabulated, plus three new source-drawn diagrams: the two-list cost model, the damage dead end, the `SpawnSummonEffect` double spawn) and **§7 System assessment** (7 strengths / 11 weaknesses, ranked, with a recommended fix order that puts the two undefined contracts first) appended |
| `docs/CHANGELOG-DOCS.md` | This entry |

### Handover — deliberately left for the owner

- **`production/sprint-status.yaml` not touched.** Its own header requires `/story-done`. BUG-067
  and BUG-069 are now FIXED and their stories should be closed there by the owner.
- **`production/sprints/sprint-15.md` line 39** still reads "Open bugs: 13 (BUG-052, 063-066,
  070-074 + verify-only 067/069)". BUG-075…079 were never added to any sprint or carry-over list,
  and BUG-080…087 are new. Sprint files are dated records and were not rewritten.
- **`docs/diagrams/ability-system-diagrams.md`** — **addressed 2026-09-22 by addition, not rewrite**,
  per owner instruction. Lines 200, 207, 226 and 248 still carry the pre-`73ab8e7` cost model and the
  wrong BUG-079 consequence; they are deliberately left in place and are instead tabulated as stale
  in the new §6.1, so the drift remains auditable. §6 supplies the current diagrams and §7 the
  strengths/weaknesses assessment. Regenerating §1–§3 in place is still open, and is a larger job.
- **Estimates now known to be wrong**: sprint-14 S14-13 and the sprint-15 test story estimate
  "write the first EditMode test" at 0.3d; BUG-084 must land first, and it entails splitting
  `Assembly-CSharp`.

---

## 2026-09-21 — Abilities v2 re-synchronisation + Paladin direction renumber

**Cause.** Branch `origin/feature/fix-player-control`, HEAD `15242e6`. Between `8295539`
("update spawn effect", 2026-09-17) and `7cceda2` ("done paladin consecrate ability", 2026-09-19)
the Abilities v2 **effect layer and runtime layer were replaced wholesale**, and the Paladin sprite
set was imported. No documentation entry accompanied either. Verified by direct source read of all
23 files under `Assets/Script/System/Abilities/`, plus image inspection of the Paladin sprite sheets
against `paladin_8dir_controller` state names.

### What the code did that no document recorded

| Change | Evidence |
|---|---|
| `SkillState` enum renamed **`AbilityState`**, `None` member removed | `AbilityDefinition.cs:74-80` |
| `DamageInFrontEffect`, `LungeForwardEffect`, `ShootObjectEffect`, `PlayDebugLogEffect` deleted | `Effects/` now holds seven different files |
| `AbilityRuntimeHelpers`, `SpiritOrbProjectile`, `SpiritDoTBehaviour` deleted | `Runtime/` restructured into `BaseController/` + `SpawnMono/` |
| New `SpawnEffectBase` → `SpawnProjectileEffect` / `SpawnSummonEffect` | `Effects/SpawnEffectBase.cs` |
| New `StatsEffectBase` → `RecoveryReductionStatsEffect` / `RecoveryReductionPerTimeForDuration`; new `BuffDebuffStatsForDuration` | `Effects/StatEffectBase.cs` (⚠️ file/class name mismatch) |
| New runtime layer `SpawnMono` → `SpawnProjectileBase` / `SpawnSummonBase` → `SlashProjectile`, `LightningController`, `RuneCircleController` | `Runtime/` |
| **New and never documented anywhere**: `IAbilityServices` / `AbilityServices` — the service bundle carried on every `AbilityContext` | `AbilityContext.cs:20-47` |
| `AbilityEffectDefinition` gained `SubConditions`, `SubEffects` and the `Casting()` hook | `AbilityEffectDefinition.cs` |
| v2's live content became the **Paladin ability set** (Consecrate, Blessed Slash, Blessing, Avatar of Light) | `Assets/SO/Skill/Paladin/Ability/` |
| Paladin sprite sets imported numbered `dir0 = N`, counter-clockwise — against `DirectionResolver` | `Assets/Sprite/Paladin/Sprites/` |

### Documents changed

| Document | Change |
|---|---|
| `CLAUDE.md` | Header entry for this pass. `System/Abilities/` subtree re-listed file-by-file against source. `AbilityHolder` row corrected (`AbilityState`, `AbilityServices`, `abilityBindings` overwritten in `Start()`). "Skill / Ability — TWO frameworks" section rewritten: lifecycle box, effect-hierarchy table, runtime layer, live asset paths, open-defect list. `SO/Skill/` inventory corrected. Thirteen rows added to Known Bugs (BUG-067…BUG-079). Demo checklist items 21 and 22 added. |
| `docs/diagrams/ability-system-diagrams.md` | **§1–§3 rewritten from source.** The 2026-09-11 pass corrected this file's status banner but left the diagrams describing the deleted Spirit Orb prototype. New architecture flowchart, activation sequence and lifecycle state diagram, each annotated with the open bug that breaks that step. §4–§5 kept and explicitly marked HISTORICAL. Deletion table added at the top. |
| `.claude/rules/weapon-skill-code.md` | Abilities v2 section: `SkillState` → `AbilityState`; effect-hierarchy table added; `abilityBindings` authoring location corrected; `IAbilityServices` documented; three new prohibitions added (no per-cast state on an effect/condition SO, no new `Casting()` override until its contract is defined, 2D trigger callbacks are `OnTriggerEnter2D`). |
| `design/gdd/skill-ability-system.md` | v1/v2 comparison table: lifecycle corrected to `AbilityState: Start → Cast → Do → Exit`; live v2 assets updated to the Paladin set. Cross-system table: the "`PlayerInputHandle` provides a `SkillState` enum" row was wrong and is corrected. |
| `design/gdd/animation-system.md` | **New section "8-direction index convention"** under Formulas — the `DirectionResolver` index table (0 = down-left, clockwise), the asset classes it binds, and the Paladin renumber precedent. This convention had never been written down, which is how the Paladin set was imported against a different one. Header re-verification banner updated. |
| `production/qa/bugs/BUG-075.md` … `BUG-079.md` | New. See below. |

### Bugs filed this pass

| ID | Severity | Summary |
|---|---|---|
| BUG-075 | S1 | `SpawnProjectileBase` uses the 3D `OnTriggerEnter(Collider)` signature in a 2D project — Unity never dispatches it, so every projectile ability deals zero damage |
| BUG-076 | S1 | Ability cost paid in `TryActivateInstant()` **and** again per effect inside `Casting()` — a 3-effect ability charges its full `Costs` four times per cast |
| BUG-077 | S1 | `HasEnoughManaCondition.currentMana` / `.costMana` are public serialized fields written on every `IsMet()` — runtime state committed into a `.asset`, same class as BUG-063 |
| BUG-078 | S1 | `SpawnSummonEffect.Casting()` returns its gate inverted (charges cost on the failure path) and spawns the summon in both `Casting()` and `Apply()` |
| BUG-079 | S2 | `AbilityInstance.Exit()` body is commented out — `State` never returns to `Start`, so an `Active` ability is castable once per scene load. Also collects three minor findings not separately filed |

Per the owner's decision on 2026-09-21, **no ability code was changed in this pass** — BUG-076 and
BUG-078 in particular cannot be fixed without first defining what `AbilityEffectDefinition.Casting()`
is for, and v2 still has no GDD (BUG-052, demo-checklist item 18).

### Asset change: Paladin direction renumber

`DirectionResolver.Calculate()` yields index 0 = **down-left (SW)**, running clockwise. The Knight
sprite sets already follow it (verified by rendering `KnightSnS/Block/Direction_0..7.png`). The
imported Paladin `cast` and `idle` sets were numbered `dir0 = N`, counter-clockwise — confirmed both
by rendering the sheets and by the compass suffixes on `paladin_8dir_controller`'s own state names
(`a1_cast_dir0_n`, `a1_cast_dir1_nw`, …).

Renumbered with the involution `0↔3, 1↔2, 4↔7, 5↔6`, applied to:

- 32 PNGs (`paladin_{cast,idle}_dirN.png` + `_NormalMap.png`) and their `.meta`
- the sprite names and `nameFileIdTable` keys inside every `.png.meta`
- 16 generated `.anim` and 16 `.mat` (files, and `m_Name` inside)
- `paladin_8dir_controller`: 16 state names **and** the 16 `direction` parameter thresholds that
  select them, so state and condition moved together

Unity references are GUID-based, so content followed each file through the rename and nothing broke.
Confirmed afterwards: `paladin_cast_dir0.png` is the SW sheet, `a1_cast_dir0_sw` is reached by
`direction == 0`, and the three pre-existing `Knight_Consecrate_State*_dir 0` clips (which already
pointed at the SW sheet by GUID) still resolve to it.

### Asset change: Consecrate directional clips

`Paladin Consecrate.overrideController` previously overrode only three clips — `dir 0` of
`Knight_SpinAttack_State1/2/3`. Generated the remaining 21 clips (`dir 1`…`dir 7` × 3 states) by
remapping each frame of the `dir 0` clips onto the corresponding sheet by **sprite ordinal**, so the
frame ranges, sample rate and Animation Events are identical across all eight directions:

| State | Sheet frames | Animation events |
|---|---|---|
| State1 (wind-up) | 0–30 | `AnimationStart` @0, `AnimationOnAction` @0.4167, `AnimationFinishTrigger` @0.625 |
| State2 (hold loop) | 29–30 | inherited from `dir 0` |
| State3 (release) | 31–88 | inherited from `dir 0` |

All 24 entries are now wired in the override controller.

---

## 2026-09-11 — Full documentation/code re-synchronisation

**Scope:** all living documentation. **Verified against:** HEAD `6d6a8e4`, branch
`origin/feature/synce-doc-and-code`. **Code changed:** none — this was a documentation-only pass.

### Root causes

Four structural code changes drove almost every edit below.

| ID | Change | Commit(s) | Date |
|---|---|---|---|
| **R1** | Seven directories moved under `Assets/Script/System/` — `Enemy/`, `Pathfinding/`, `Poolable/`→`PoolableService/`, `StatSystem/`, `Skill_Ability/`, `Item/`, `LifetimeScope/`. 77 renames | `1c0742e` (also `853fe39`, `f7acffc`, `0686619`) | 2026-09-03 |
| **R2** | **VContainer 1.19.0** dependency injection adopted; `GameLifetimeScope` composition root | `aa4e620` | 2026-08-22 |
| **R3** | `StatsSO.cs` deleted → `BaseStatsSO` + `EnemyStatSO`; `StatPointAllocator` added | `b0512f4`, `1c0742e` | 2026-08-28 / 09-03 |
| **R4** | `prototypes/skill-enhance-abilities/Scripts/` (17 files) promoted into `Assets/Script/System/Abilities/`; `AbilityHolder` rewritten to drive it | `9b8d40f`, `5c7afba` | 2026-09-09 |

Secondary causes: `INegativeReceiver.TakeDamage` changed `int` → `float` (`f3f5f08`); `EventID`
grew 20 → 23; a boss system was added and reverted (`ffe1976` → `4421fdc`, `ff67f4d`).

---

### Updated

#### `CLAUDE.md` — rewritten (563 → 743 lines)
**Cause:** R1, R2, R3, R4 + three false bug statuses.
**Changed:**
- Repository Layout rebuilt against the real tree (R1), with a Was→Is migration table so older
  documents remain readable.
- New sections: **Dependency Injection** (R2), **Player stat / vitals split**, **Skill / Ability —
  TWO frameworks now coexist** (R4), **Orphan directories**.
- `EventID` corrected 20 → **23** (`ON_RESET_STATS_UI_SESSION`, `ON_DROP_ITEM`, `ON_COLLECT_ITEM`),
  with the count history extended rather than replaced.
- Damage Chain rewritten: `float` signature, BUG-053 path now working, Defense mitigation.
- Package list: added VContainer 1.19.0, Timeline 1.7.7; noted DOTween is an Asset Store import.
- **Three bug-status corrections** — each was actively misleading:
  - `BUG-053` listed OPEN → it is **FIXED** (`f3f5f08`; `production/qa/bugs/BUG-053.md` had said so
    since 2026-09-06 — this table never followed the bug file).
  - `BUG-044` claimed the fix "properly stops `PlayerMovement`" → **false**;
    `PlayerDeathState.Enter()` only calls `base.Enter()`. Split out as `BUG-065`.
  - `NEW-4` claimed `Stat.modifiers` is no longer serialized → **regressed**; `Stat.cs:63-65`
    re-serializes it behind `#if UNITY_EDITOR`. Now `BUG-063`.
- Resolved a self-contradiction: the header claimed `EntityFindTarget` was deleted while the
  wiring section required it. The file exists — the header was wrong.
- Demo checklist gained items 18–20 (ability-framework decision, BUG-063, zero tests).
**Evidence:** `EventManager.cs`; `INegativeReciver.cs:7`; `Stat.cs:63-65`; `PlayerDeathState.cs:10-13`;
`EntityNegativeReciver.cs:18-25`; `Player.cs:58`; `GameLifetimeScope.cs`.

#### `README.md` — links repaired
**Cause:** R1.
**Changed:** 7 deep links to `Assets/Script/{Pathfinding,StatSystem}/…` were **404 on GitHub** after
the move — on the repository's public-facing page. All repointed and each verified to resolve on
disk. Project-structure block rebuilt; size corrected `~10k lines / 174 files` → `~11k / 194`.
**Note:** the commit that broke these links was `f7acffc`, *"chore(portfolio): prep repo for clean
public release"*.

#### `memory/project_state.md` — rewritten
**Cause:** R1–R4; three sprints stale (last updated 2026-08-21).
**Changed:** every row of the open-bug table was wrong — 7 bugs listed as open are fixed, 2 pointed
at deleted files (`EntityStatsSO.cs`, `EntityWeaponMelee.cs`), and it stated `prototypes/` "does not
exist". Rewritten with a structural-changes table, a key-API-changes table, and a re-prioritised
fix list.

#### `.claude/rules/gameplay-code.md`
**Cause:** `f3f5f08` (signature), R2.
**Changed:** `TakeDamage(int …)` → **`float`** — this rule would have produced non-compiling code
for three sprints. Added a **Dependency Resolution** section distinguishing the three mechanisms
(Core hub / DI / Inspector), and a max-vs-current stat ownership rule.

#### `.claude/rules/weapon-skill-code.md`
**Cause:** `f3f5f08`, BUG-043/046 closure, R4.
**Changed:** `int` → `float`; removed guidance referencing the deleted `EntityWeaponMelee`;
**"Skill Lifecycle Contract (ActivateSkill)" rewritten as a two-framework section** — the player
no longer uses the lifecycle this rule described.

#### `.claude/rules/engine-code.md`
**Cause:** R2.
**Changed:** "Components discover siblings via `Core.GetCoreComponent<T>()`, **never direct field
references**" was contradicted by shipped DI. Amended to give DI and the Core hub disjoint scopes,
and to constrain `GameLifetimeScope` from becoming a hub.

#### `.claude/rules/ai-code.md`
**Cause:** Bug #7 closed long ago; BUG-053/066; R3.
**Changed:** removed the stale instruction *"`EntityDeathState` must extend `EntityState` — fix the
base class bug before shipping"*. Added a **Damage Reception** section (one `INegativeReceiver` per
enemy, Defense in `DamageCalculate()`, the BUG-066 key-guard warning) and corrected the stat source
to `EnemyStatSO` / `EntityStatsHandler`.

#### `.claude/rules/scriptableobject-data.md`
**Cause:** R3 + the Sprint 8–10 rename.
**Changed:** `WeaponMeleeStats` → `MeleeWeaponStats`; `StatsCharacter` base → **`BaseStatsSO`**.
Added a **Runtime vs Authored Serialization** table — the distinction behind the project's only
committed data-corruption incident, currently regressed as BUG-063.

#### `.claude/rules/manager-event-code.md`
**Cause:** `EventID` 20 → 23.
**Changed:** added an **EventID Count** section. Flagged explicitly that
`ON_PLAYER_TAKE_DAMAGE` — which this rule instructs the health bar to bind to — **has never
existed**, and pointed to `EntityUIController` as the working push-based pattern.

#### `.claude/rules/ui-code.md`
**Cause:** R2, R3, the stat/vitals split.
**Changed:** added a table of where player values actually come from (current → `VitalStatsComponent`,
max → `StatHandler`), noted `PlayerData.currentHealth` is not a valid source (Bug #6), documented
the two deliberately-unregistered DI components, and recorded that `StatsUIController` still writes
gameplay state — a standing `ui-code.md` violation that survived the DI refactor.

#### `.claude/rules/prototype-code.md`
**Cause:** R4.
**Changed:** added a **Promotion Log**. The 2026-09-09 promotion bypassed this file's own Promotion
Rules (rewrite to production standards), and the residual prototype-grade code is named.

#### `.claude/rules/map-code.md`
**Cause:** verification only.
**Changed:** a re-verification stamp. **All five bugs it lists were checked in source and are still
open exactly as described** — this file needed no correction.

#### `docs/engine-reference/unity/VERSION.md`
**Cause:** R2.
**Changed:** package table corrected from `manifest.json` — **VContainer 1.19.0 was missing
entirely**, plus Timeline, Test Framework, uGUI and a note that DOTween is vendored and invisible to
the manifest. The **"UI Toolkit … not recommended for runtime UI"** guidance was **reversed**: runtime
UI Toolkit had already shipped (`UIController.cs`), so the file was contradicting the codebase every
time it was read. Added a VContainer API-notes section and a git-URL supply-chain risk note.

#### `docs/architecture/adr-0001-statsystem-dual-data-structure.md`
**Cause:** R3.
**Changed:** header warning + a **2026-09-11 Amendment**. The class the ADR is written about
(`StatsSO`) no longer exists; `BaseStatsSO` keeps the same API surface, so **the decision itself
stands unmodified** — this was a rename, not a redesign. The amendment also records that the
data-corruption hazard the ADR warns about has **regressed** (BUG-063), and that the source comment
saying "NEVER add `[SerializeField]`" did not prevent it.

#### `docs/architecture/adr-0002-enemymanager-singleton-exception.md`
**Cause:** R1, R2.
**Changed:** second amendment — path move, and a note that **ADR-0004 supersedes this ADR's
premise**. A singleton is no longer *necessary* for cross-system access; the exception is retained
only because `EntityMovement` reads it on runtime-spawned enemies, the case DI handles worst.

#### `design/gdd/stat-system.md`
**Cause:** R3.
**Changed:** all `StatsSO` references → `BaseStatsSO` + a scope banner. **Rules, formulas and
acceptance criteria are unchanged and still valid** — only the type name and path moved. Banner also
flags what this GDD does *not* yet cover: `StatPointAllocator`, the max/current split, and BUG-063.

#### `design/gdd/skill-ability-system.md`
**Cause:** R4.
**Changed:** scope banner. This GDD is **not obsolete but now partial** — it documents v1
(`ActivateSkill`), which still drives weapons and enemies, while the **player** moved to v2. A
comparison table names which is which. v2 is deliberately *not* retro-designed here: one system =
one GDD (`.claude/rules/design-docs.md`), and no ADR has decided whether the two converge.

#### `design/gdd/character-system.md`
**Cause:** the Sprint 12 stat/vitals split; `f3f5f08`.
**Changed:** banner mapping the three-component split for both player and enemy, the `float`
signature, Defense mitigation, the ninth player state, and confirmation that death/restart remains
`[PLANNED]`.

#### `design/gdd/enemy-spawn-system.md`
**Cause:** BUG-033/BUG-053 closure, R1, R2.
**Changed:** status banner. **The algorithm did not drift** — `GetSpawnSet()` still matches. Four
status corrections (BUG-033 fixed, epic unblocked, path moved, DI-resolved); the three genuinely
open items are restated.

#### `design/gdd/weapons-system.md`, `attack-speed-system.md`, `map-system.md`, `animation-system.md`
**Cause:** R1, R3, `f3f5f08`; verification.
**Changed:** verification banners. `map-system.md` and `animation-system.md` had **no drift** — all
five map bugs re-confirmed open, and the `StatusAnimation` handoff unchanged. `weapons-system.md`
and `attack-speed-system.md` took `float` / `BaseStatsSO` / path corrections only.

#### `design/gdd/systems-index.md`
**Cause:** R2, R4, the Item system.
**Changed:** **three systems added** (24 DI, 25 Abilities v2, 26 Item) — all shipped without ever
entering the index. "Built without a GDD" corrected 4 → **7**. "Next Systems to Design" re-ordered:
the ability-framework decision is now the top blocker.

#### `docs/diagrams/ability-system-diagrams.md` — banner **inverted**
**Cause:** R4.
**Changed:** the banner said *"These diagrams do NOT describe the ability system the game runs"* and
*"ships no SO assets … nothing can instantiate it"*. **Both became false on 2026-09-09.** This is now
the most accurate description of the player's live ability system. Rewritten with the three deltas
that occurred during promotion (`AbilitySystem` absorbed into `AbilityHolder`;
`ShootSpiritOrbEffect` → `ShootObjectEffect`; `DamageInFrontEffect.Apply()` uncommented).
**Evidence that it is wired:** `Assets/SO/Skill/ShootSpirit/{ShootSpirit,SpiritBomd}.asset`,
`Assets/SO/Skill/Conditions/New Has Enough Mana Condition.asset`.

#### `prototypes/skill-enhance-abilities/README.md`
**Cause:** R4.
**Changed:** Result `[IN PROGRESS — never finished, never wired]` → **`[VALIDATED — promoted 2026-09-09]`**.
Original body retained unedited as the historical record; a **Promotion (2026-09-09)** section audits
the promotion against this README's own four "if you pick this back up" steps — steps 1–3 done,
step 4 (rewrite to production standards) **partial**.

#### `docs/tech-debt-register.md`
**Cause:** R1–R4 + source re-verification of every entry.
**Changed:** 39 → 43 items.
- **TD-011 → VOID** — carried at Critical/Priority-1 for 14 weeks against `EntityStatsSO.cs`,
  a file deleted in `b0512f4`.
- **TD-036 → CLOSED** — every sub-item verified fixed; two residuals re-filed as TD-041/TD-042
  rather than left buried.
- **TD-038 → REOPENED (regression)** — now BUG-063.
- **TD-005 re-scoped**, **TD-003 widened**, **TD-031** corrected (`prototypes/` does exist).
- **New:** TD-040 (two ability frameworks, no ADR), TD-041 (BUG-066 key guard),
  TD-042 (BUG-043 residual), TD-043 (orphan `.meta`-only directories).

#### `docs/registry/architecture.yaml`
**Cause:** R2 + a pre-existing syntax defect.
**Changed:** added the `vcontainer_dependency_injection` decision (ADR-0004). Corrected the
forbidden-patterns note: the allocating-`OverlapCircle` entry pointed at the **deleted**
`EntityWeaponMelee.cs`; `GameObject.Find` re-confirmed as the only remaining instance
(`FollowPlayer.cs:24`); the UI-mutates-state violation re-confirmed — it survived the DI refactor
and now writes through `IPlayerStatService` (`StatsUIController.cs:110,158,172`).
**Also fixed a pre-existing defect:** this file **did not parse as YAML** — an unquoted `:` inside a
`scope:` value, present at HEAD before this pass. A machine-readable registry that no parser can
read is worse than none. Converted to a block scalar; the file now parses.

#### `production/epics/index.md`
**Cause:** TD-036 closure; R2, R4, Item system.
**Changed:** the enemy-spawn epic's end-to-end blocker is recorded as gone. "Systems with code but
no epic" grew 4 → **7**; all three new entries shipped through un-storied commits.

#### `production/qa/bugs/BUG-052.md`
**Cause:** R2 (partial closure), R4, Item system.
**Changed:** one subsystem left the list (DI, now ADR-0004); three joined (Item, Abilities v2, UI).
The gap **grew rather than closed**.

#### `.claude/agent-memory/lead-programmer/MEMORY.md`
**Cause:** R1–R4.
**Changed:** re-synced. It had gone stale within three sprints of its last rewrite — noted in the
header as a recurring property of shortcut files, with a seven-line delta summary.

#### `docs/skill-reference.md`
**Cause:** file count drift.
**Changed:** 79 → **80** skills; **3 → 4 ADRs**, with ADR-0004's 20-day retroactive gap named.

#### `.claude/skills/module-quality-audit/SKILL.md`
**Cause:** R1.
**Changed:** path note. This skill's path-based scans would **silently return nothing** for moved
modules, reporting them as unchanged rather than as missing.

#### `Assets/Animation/DUPLICATE_NOTE.md`
**Cause:** `.claude/rules/language-reporting.md` (stored `.md` must be English) + re-verification.
**Changed:** rewritten in English with the original Vietnamese preserved verbatim below. Counts
**re-verified: 155 `.anim` in each folder**, still unresolved after 13 sprints. Added why this cannot
be settled from the repository alone (`.anim` files do not record their referencing Animator).

---

### Created

#### `docs/architecture/adr-0004-vcontainer-dependency-injection.md` — **new**
**Cause:** R2 — the largest architectural change in the project shipped with no ADR.
**Contents:** context (three competing resolution mechanisms, and the singleton pressure that
produced `LevelManager`/TD-023), the decision as implemented, five alternatives with reasons for
rejection — including `ScriptableObject`-as-service-locator, rejected because this project has
already been burned by SO persistence (TD-038/BUG-063) — consequences, the git-URL supply-chain
risk, a source-verified checklist, and three open questions.
**Status:** Accepted (retroactively documented). The 20-day gap between `aa4e620` and this ADR is
recorded in the ADR itself as the reason it exists.

#### `docs/CHANGELOG-DOCS.md` — this file.

---

### Archived (moved, not deleted)

| From | To | Reason |
|---|---|---|
| `docs/reviews/melee-combat-review.md` | `docs/archive/reviews/melee-combat-review.md` | Every class it reviews is deleted or rewritten. `WeaponMelee.Attack()` (section A) became `MeleeWeapon.OnActivate()` and is now the project's *reference* implementation — the opposite of the review's finding. `EntityWeaponMelee.cs` (section B) was **deleted**. Its header verdict ("both melee directions deal no reliable damage", "0 of 16 issues fixed") was true at HEAD `7995066` on 2026-07-30 and is false today. Content untouched; banner names each superseding document. |
| `docs/adoption-plan-2026-05-19.md` | `docs/archive/adoption-plan-2026-05-19.md` | A one-time `/adopt` onboarding checklist from project start, 13 sprints ago. Living in `docs/` invited reading it as an outstanding to-do list. Content untouched; banner points to the four documents that now carry its concerns. |

`docs/reviews/` is now empty and was removed. `docs/archive/` was created by this pass.

---

### Historical snapshots — banner added, content untouched

These are accurate records of their own date. They were **not rewritten**; each received a
`📅 HISTORICAL SNAPSHOT` banner because each was being read as a current assessment.

| Document | Why the banner |
|---|---|
| `docs/architecture/architecture-review-2026-07-13.md` | Its CONCERNS verdict and "8 GDDs · 3 ADRs" counts are from 2026-07-13; there are now 4 ADRs, ADR-0001's subject class is deleted, and three further systems shipped undocumented. |
| `production/qa/module-health-2026-08.md` | **Every** CRITICAL verdict in its scorecard has since been resolved; its "skill-ability-system HEALTHY" verdict is also stale after R4. |
| `design/balance/combat-balance-2026-07-07.md` | Two of its four cited source files no longer exist at those paths (`StatsSO.cs` deleted; `DerivedStatFormula.cs` moved). The **numbers were not re-derived** in this pass and may still be valid — the banner says so explicitly and names what to re-validate against. |

---

### Deliberately NOT changed

| Set | Count | Reason |
|---|---|---|
| `production/sprints/`, `production/retros/`, `production/qa/bug-triage-*`, `production/qa/playtests/`, `production/session-state/`, `design/gdd/gdd-cross-review-*` | ~59 | **Point-in-time records.** Their stale paths and bug statuses were correct on their own date. Rewriting them would destroy the project's history — the opposite of this pass's purpose. |
| `.claude/docs/*.md` (9 files), `.claude/docs/templates/` (38), `.claude/docs/hooks-reference/` (6) | 53 | Checked for drift (stale paths, `StatsSO`, `EntityWeaponMelee`, `TakeDamage(int`): **zero hits**. Generic tooling and blank templates, not project documentation. |
| `.claude/skills/` (79 of 80), `.claude/agents/` (26) | 105 | Engine- and project-agnostic. Only `module-quality-audit/SKILL.md` hardcoded project paths. |
| All source code | 194 `.cs` | **This pass was documentation-only by instruction.** Every defect found in code — BUG-063, BUG-065, BUG-066, BUG-064 sub-item 7, the orphan directories, the `AbilityHolder` null dereference — was **documented, not fixed**, and is tracked in `CLAUDE.md`, `docs/tech-debt-register.md` and `production/qa/bugs/`. |

---

### Findings that need a decision (documentation cannot resolve these)

1. **BUG-063** — `Stat.modifiers` re-serialized (`Stat.cs:63-65`). A one-line fix, no technical
   blocker, carried 24+ triage cycles, and it can corrupt committed `.asset` files. It has already
   happened once.
2. **Two ability frameworks, no ADR** (TD-040) — v1 drives weapons/enemies, v2 drives the player.
   Until this is decided, `design/gdd/skill-ability-system.md` cannot be made authoritative and
   Abilities v2 cannot be designed at all.
3. **The documentation gap is systemic, not incidental.** Four structural changes shipped across
   three sprints with zero doc updates, in a project that runs weekly wrap-ups and monthly module
   audits. Both rituals read documents rather than diffing the tree, so neither could see R1–R4.
   Consider a pre-commit or weekly check that diffs `Assets/Script/`'s directory list against
   `CLAUDE.md`'s Repository Layout.
