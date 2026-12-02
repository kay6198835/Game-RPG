# Dev Daily Report — 2026-12-01

From: Dev · To: GD/PM · Work date: 2026-12-01 (Tue) · Sprint: sprint-25 · HEAD: c6a8addc
Status: OK (note confirmed by owner 2026-12-01 23:19; one claimed fix does not work by static review, see section 4)

## 0. Preflight (S0)
| Check | Result |
|---|---|
| Sync owner commits | OK — `origin/feature/fix-bug-sprint-25` and `origin/qa/weekly-automation` already contained in `origin/sprint-25` (0 ahead), nothing to merge |
| Compile | COMPILED c6a8addc (43 s, no uncommitted changes) |
| Editor.log | 0 `error CS`, 0 exceptions in `Assets/Script/` (Editor.log last 2026-12-02 09:48, Editor-prev.log 2026-12-01 23:22, 0 Play Mode entries; Editor not running at 10:43) |

Day mode: weekday (Wed run, work date Tue). fix-survival 7d runs separately (S2 receives it).

## 1. Summary
- 13 non-merge commits in `d53dda96..9a0760c8`: 4 process-doc, 2 repo cleanup, 2 map (fix + revert, net zero), 2 owner code/asset commits (`6079d468`, `e4c73b45`), 2 note commits, 1 unexplained (`9a0760c8` "missed").
- BUG-133 knockback: direction flipped correctly, but by static review the knockback is **never applied** (`MovementBase` does not implement `IMovement<TCore>`, so the capability lookup returns null). NOTE-20261202-1.
- BUG-132: item deleted, but `Depot Item 1.asset` still references it (half of drops are dead). NOTE-20261202-2.
- Asset-level risks checked and OK: `AbilityDefinition` is concrete, ability `m_Script` guid intact, `StatusType` 21-26 do not collide.
- Archer kit is WIP and not castable (`Hawk Eye` has no effects bound, no Piercing Shot ability asset). Risk accepted by owner.

## 2. Commits
Range `d53dda96..9a0760c8`, non-merge, all on `origin/sprint-25`. Dates 2026-12-01.

| Hash | Branch | Message | Files | Item # |
|---|---|---|---|---|
| 51d67704 | sprint-25 | fix(map): open doors in rooms with no enemies to spawn (BUG-096) (Claude, 03:27 UTC) | 7: `RoomCell`, `RoomGeneraterController`, `EnemyManager`, `EnemySpawner`, `QASystemsSuite`, `BUG-096.md` | NOT IN NOTE |
| 48635c65 | sprint-25 | Revert of 51d67704 (Claude, 03:30 UTC) | same 7 files, net zero | NOT IN NOTE |
| 2e30ce03 | sprint-25 | feat(process): daily Dev -> GD/PM -> QA pipeline (Claude) | 19 files, `.claude/docs`, skills, rules | 1 |
| 8e0b74da | sprint-25 | docs(process): use the existing QA worktree (Claude) | 3 files | 1 |
| 3da4c5c4 | sprint-25 | docs(skills): next-step hand-off | 3 skill files | 1 |
| 25667476 | sprint-25 | docs(process): cut over to pm-daily | `bug-inbox.md` rule, migration plan, routine-log | 1 |
| 7b4fdd9f | sprint-25 | chore(repo): clean up tracked junk, tighten .gitignore | 275 files | 2 |
| b2ab1dc9 | sprint-25 | chore(assets): move 3D source art to ignored `art-source/` | 795 files | 2 |
| 6079d468 | sprint-25 | fix bug | 6 files: `CharacterInputBase`, `NegativeReceiverBase`, `IMovement`, `ItemController`, `ItemSpawner`, `MainGamePlay.unity` | 3, 4 (scene change partly unexplained) |
| e4c73b45 | sprint-25 | update skill archer | 58 files: `StatusStatsEffect.cs`, `CombatTestSceneBuilder.cs`, Status Config, Archer/Mage ability assets, `Piercing Shot.prefab`, `CombatTest.unity`, deleted Test assets | 5, 6, 7 |
| 5fac9992 | sprint-25 | docs(daily): personal note | note | the note |
| 733691f4 | sprint-25 | docs(daily): fix confirmation time | note | the note |
| 9a0760c8 | sprint-25 | missed (23:23, after the note) | `Chain Lightning.asset`: `id` + `DisplayName` filled | NOT IN NOTE |

Unexplained commits:
- `51d67704` + `48635c65`: Claude map fix and its revert (BUG-096 door soft-lock). Net effect on tree is zero, `BUG-096.md` restored. Context only; BUG-096 stays as it was.
- `9a0760c8` "missed": two-line asset change, `Chain Lightning.asset` now has `id: 5ee32957-…` and `DisplayName: Chain Lightning` (was empty, placeholder in NOTE-20261120-2). `m_Script` guid unchanged. Looks like a file left out of `e4c73b45`; the Mage kit is under rework (risk accepted).
- `MainGamePlay.unity` change inside `6079d468`: the note names the scene only for BUG-133, but the diff removes the placed `Trap` prefab instance. NOTE-20261202-4.

Context only (not this work date): 38724ba8 (QA run), 116d4d38 + beee8dbf (pm-daily run, reverted), 35d91fb1 (process doc), all 2026-12-02.

## 3. Changes by system
| System | Files | What changed | Status |
|---|---|---|---|
| Damage / hurtbox | `NegativeReceiverBase.cs`, `CharacterInputBase.cs`, `IMovement.cs` | Knockback moved to `OnDamaged`, direction = victim minus attacker, `ApplyKnockback` split into `IMovement<TCore>`; input hit direction also flipped (`OnTakeDamage`) | done per note, not effective (section 12, NOTE-1) |
| Item | `ItemController.cs`, `ItemSpawner.cs` | null effect skipped with warning; `objectPoolService` no longer serialized (`GameLifetimeScope.cs:17` registers `ItemSpawner`, so VContainer injects it) | OK |
| Status | `StatusStatsEffect.cs`, `Status Status Config.asset` | 6 new `StatusType` (21-26) + 6 config rows | OK |
| Abilities (Archer / Mage) | `Assets/SO/Skill/**`, `Piercing Shot.prefab` | Hawk Eye / Piercing Shot rebuilt, GDD folders deleted, `Chain Lightning` id set | WIP |
| QA tooling | `CombatTestSceneBuilder.cs`, `CombatTest.unity` | scene path `Assets/QA/Scenes/Test` to `Assets/Scenes/Main/Test` | OK (path constant matches the new scene) |
| Repo / assets | 1000+ files | junk removed, 3D source art moved out | dangling capture scenes (NOTE-4) |
| Process | `.claude/`, `production/plans` | daily pipeline | see section 6 |

## 4. Claimed fixes
| Bug / note | Change | Dev tested? | Commit | Static review |
|---|---|---|---|---|
| BUG-133 | knockback direction flipped, applied once in `NegativeReceiverBase.OnDamaged` | No | 6079d468 | **Does not work by reading**: `movement` is null (NOTE-20261202-1). Direction math is right |
| BUG-132 | `Item/Comsuable/Test.asset` deleted | No | e4c73b45 | Item gone, but `Depot Item 1.asset` keeps a dangling tier-50 slot (NOTE-20261202-2) |

## 5. Design deviations (code vs GDD)
| System | GDD section | Code now does | Intended? |
|---|---|---|---|
| Damage & Health / Abilities v2 | hurtbox pipeline "(Defense, dead check, TakeDamage state, knockback)" | knockback is in `NegativeReceiverBase.OnDamaged` (matches the GDD line); lethal hit skips it; `EntityNegativeReciver` override does not call base | yes (per note), but incomplete |
| Abilities v2 | AB-E5 / AB-E18 (Payload keeps `Recipient`, CONFIRMED 2026-11-26) | not changed in code; owner proposes `Recipient` only on Delivery | proposal, needs a `gdd` approval item |
| Status effects | status docs | 6 new `StatusType` values not listed in docs | yes, doc owed |

## 6. Rule / process / doc changes
| Path | Change | Intended scope |
|---|---|---|
| `.claude/rules/bug-inbox.md` | `/daily-review` becomes the only BUG-ID allocator; Saturday wrap-up disabled | all bug writers; S2 should re-check inbox and `bug-id.sh` users |
| `.claude/rules/handoff-protocol.md`, `.claude/docs/daily-pipeline-protocol.md`, templates | new Dev to GD/PM to QA hand-off | whole process |
| `.claude/skills/{dev-daily,pm-daily,daily-review}` | new skills, next-step hand-off lines | pipeline |
| `production/plans/pm-daily-migration.md`, `routine-log.md` | cut-over record | process |

## 7. Pending and risk accepted
- S25-03 (BUG-122 remainder, BUG-086, BUG-065, death to Game Over) not touched; `PlayerDeathState.cs` unchanged since `49c58e35`. Carried.
- Archer kit: Rain Arrows, Volley, Kick-back Trap effects not rebuilt, 4th skill not chosen.
- Risk accepted: Mage and Archer abilities untested and may be broken, until the owner says the rework is done.

## 8. Decisions taken by Dev
- `AbilityDefinition` reverted to a concrete class. Verified at HEAD: `public class AbilityDefinition : ScriptableObject` with `[CreateAssetMenu]` (`AbilityDefinition.cs:11-12`), script guid `39d6bd5f…` equals the `m_Script` of Paladin, Mage and Archer ability assets. No ability asset lost its script.
- Recipient-on-Delivery-only proposed as a GDD change (section 9).

## 9. Requests to GD/PM
- `gdd` approval item: `Recipient` only on Delivery effects (contradicts AB-E5 / AB-E18); life steal would need its own SelfApply-style Delivery.
- Doc item: add `StatusType` 21-26 to the Abilities v2 / status docs.
- Ideas, not scheduled: timed vital buff/debuff effect; stat effect renames (`InstantVitalChange`, `VitalChangeOverTime`, `TimedStatModifier`, `TimedVitalModifier`).
- Open question: 4th Archer skill (Barbed Arrow, Disengage Shot, Mark & Execute).

## 10. For QA (from the note)
- Test hit knockback direction (BUG-133): hit an enemy as Paladin and get hit by an enemy; both must be pushed away from the attacker. Static review predicts **no push at all** (NOTE-20261202-1), so a FAIL here is expected until `MovementBase` implements `IMovement<TCore>`.
- Known broken, do not report: Mage and Archer abilities.

## 11. Uncommitted / WIP (invisible to the pipeline)
- None uncommitted. Archer kit in `e4c73b45` is WIP; `9a0760c8` (Chain Lightning ids) was committed after the note.

## 12. Static review findings (rules, null safety, state machine, hot path) → inbox notes
Files reviewed: all 7 changed `.cs` in range. Rules checked: state machine (no change), null safety, hot path (none touched; no allocation added), damage chain (`INegativeReceiver` path unchanged), R3.5 renamed keys (`ItemSpawner` field de-serialized, scene may keep an orphan key, harmless), R3.6 `?.Invoke()` (no delegate added). `CombatTestSceneBuilder.cs` and `StatusStatsEffect.cs` clean.

| Note | file:line | Finding |
|---|---|---|
| NOTE-20261202-1 | `NegativeReceiverBase.cs:14,23,52`, `MovementBase.cs:9`, `EntityNegativeReciver.cs:17-22` | S2, STATIC + COMPILED: BUG-133 knockback never applied, `movement` null (no `IMovement<TCore>` implementer); entity override skips `base.OnDamaged` |
| NOTE-20261202-2 | `Depot Item 1.asset`, `ItemController.cs:9,37-45` | S4, STATIC: dangling slot to deleted `Test.asset` (50 % of rolls drop nothing); `effects` list not serialized |
| NOTE-20261202-3 | `Hawk Eye.asset:23`, `Piercing Shot/Effect/Piercing Shot.asset` | S4, STATIC: Archer kit not castable (no effects bound, no Piercing Shot ability asset); asset-level checks for `AbilityDefinition` and `StatusType` 21-26 pass |
| NOTE-20261202-4 | `MainGamePlay.unity`, `Assets/Sprite/*/Scenes/*_capture.unity` | S4, STATIC: unexplained Trap instance removal; 45 capture scenes reference moved art |
