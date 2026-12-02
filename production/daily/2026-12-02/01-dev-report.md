# Dev Daily Report — 2026-12-02

From: Dev · To: GD/PM · Work date: 2026-12-02 (Wed) · Sprint: sprint-25 · HEAD: baa9c960
Status: OK (note confirmed by owner 2026-12-02 22:54; nothing in the note was runtime-tested; two data regressions found by static review, see section 12)

## 0. Preflight (S0)
| Check | Result |
|---|---|
| Duplicate guard | No pm-daily row for 2026-12-03, run proceeds. Last processed work date 2026-12-01 |
| Sync owner commits | OK — `origin/feature/fix-bug-sprint-25` (`baa9c960`) equals `origin/sprint-25`; `origin/qa/weekly-automation` (`723ef9a6`) already contained, nothing to merge |
| PM worktree | 36 untracked asset files (Erika buff 8-dir animations / materials / sprites under `Assets/Sprite/Erika/` and `Assets/Animation/Player/Archer/Ability-Skill/Buff/`), not created by the routine, left untouched and uncommitted (likely owner WIP written into the wrong worktree) |
| Compile | COMPILED `baa9c960` (36 s, owner folder, branch `pm/daily-review-2026-12-01`, no uncommitted changes) |
| Editor.log | 87 `error CS` (last written 2026-12-02 22:39, 0 Play Mode entries): mid-rename transients of the owner's session (`StatModifierGroup.GetStatsModifiers` missing, `RecoveryReductionStatsEffect` `statModifierGroup` / `Enum` / null-to-`StatusType`, `StatEffectBase` ctor with 1 argument). Headless compile at HEAD passes, so resolved by HEAD. `Assets/QA/Runtime/Suites/QAEnemySuite.Items.cs:218/228` were in the list: at HEAD that file already uses the new names (`GetStatsModifiers`, `TargetStatType`, `ImpactType`, `Value`, `Type`), so no QA compile risk. QA-side runtime risk remains in `Assets/QA/Editor/QAStaticChecks.cs:446,449,458,459` (string property paths of the old names, NOTE-20261203-5). Editor-prev.log: 0 errors. Nothing was tested in Play Mode |
| fix-survival 7d | BUG-100 `00cc9e56` PRESENT 3/3, `bb142acc` PRESENT 70/82. BUG-117 `83800891` PARTIAL 10/17 (later `baa9c960`, `24702638`). BUG-132 `e4c73b45` PRESENT 6/6. BUG-133 `6079d468` PRESENT 12/12. BUG-136 `9f90b230` PRESENT. BUG-137 `9f90b230` PRESENT (that commit caused the bug; `f03a5d09` is the claimed fix, so "present" here means the cause is still in history, not that the bug is open) |
| BUG-117 behaviour check | The 17 fix rows were rewritten by the field rename, not removed. The behaviour survives by reading: `ImpactType` is still serialized (public field), `StatSheet` / `EffectReceiverBase` are untouched and still take the sign from `ImpactType`; `Value` stays a magnitude. Weakened: the `Abs` / `Clamp` now lives only in the constructor, so authored rows are not clamped (NOTE-20261203-2). Needs the QA stat cases at HEAD |
| Day mode | weekday (Thursday run) |

## 1. Summary
- 7 owner game commits (`f03a5d09`, `224b8ee5`, `a1b30b19`, `0904ea93`, `24702638`, `8ee8ebb6`, `baa9c960`) plus the note (`aea4dcf5`); all 8 map to a note item. No unexplained game commit.
- Dash rework: constant `DASH_POWER`, death before dash, dash exits only on `AnimationEnd` (empty `LogicUpdate`). Cause of the soft-lock risk is a missing fallback exit (NOTE-20261203-3).
- BUG-137 hurtbox layer restored 6 → 7 and BUG-133 knockback gap closed (`MovementBase : IMovement<TCore>`, entity override calls `base`). Both are claims with no Play Mode run.
- `StatModifier` / `StatModifierGroup` serialized rename without `[FormerlySerializedAs]`: 0 old keys remain in any asset, prefab, scene or json at HEAD (the 24 hand migrations hold), but the E-4 `OnValidate` re-save wiped status bindings and modifier data on 3 Paladin assets (NOTE-20261203-1).
- Knockback after the fix is about 0.1 world unit (NOTE-20261203-4).

## 2. Commits
Range: all commits with author date 2026-12-02 (UTC+7), in `sprint-25` unless noted.

| Hash | Branch | Message | Files | Item # |
|---|---|---|---|---|
| f03a5d09 | sprint-25 (13:55) | fix bug | `PlayerTest.prefab` (Takedamage layer 6 → 7; added `dashPower: 0`), `MovementBase.cs` (`IMovement` → `IMovement<TCore>`), `EntityNegativeReciver.cs` (`base.OnDamaged`), `PlayerDashState.cs` (3 `Debug.Log` removed, `Exit` clears invincibility) | 1 |
| 224b8ee5 | sprint-25 (16:59) | fix bug | `GameConstants.cs` (`DASH_POWER = 2.5f`), `PlayerMovement.cs` (field no longer serialized, set in `Setup()`), `PlayerBasicState.cs` (`IsDeath` before `IsDash`), `PlayerDashState.cs` (wrapper `LogicUpdate`) | 2, 3 |
| a1b30b19 | sprint-25 (17:02) | fix bug | `PlayerDashState.cs`: exit on `!IsDash` | 4 (superseded) |
| 0904ea93 | sprint-25 (17:05) | fix bug | `PlayerDashState.cs`: `LogicUpdate()` emptied | 4 |
| 24702638 | sprint-25 (22:36) | fix bug | `StatModifier.cs`, `StatModifierGroup.cs` (public fields), `ModifierCurrentStatsEffect.cs`, `RecoveryReductionStatsEffect.cs` (`OnValidate`), `Piercing Shot.asset(.meta)` moved out of `Effect/` | 5, 6, 7 |
| 8ee8ebb6 | sprint-25 (22:44) | update data missed change name | 24 assets: 10 enemy weapon stats, 2 player weapon stats, 11 stat / item / ability effects (potion, Archer, Paladin) | 6, 8 |
| baa9c960 | sprint-25 (22:55) | missed | `StatModifier.cs`: removes `[NonSerialized] public object source` | 6 (the WIP of note section 9, committed 1 minute after the note) |
| aea4dcf5 | sprint-25 (22:54) | docs(daily): personal note 2026-12-02 | the note | the note |

Process / docs commits by the owner (not game code): `35d91fb1` (pm-daily finish-before-next, S3 split in 3), `9026057e` (daily-review of 2026-12-01: 33 files incl. GDDs, decision log, `BUG-137` / `BUG-138` created, `.claude/rules/bug-inbox.md`), `5109d7a1` (decision table in pm-daily, dev-daily diff-based commit mapping, BUG-ES-1 row and AB-E17 wording), `c14caf0b` / `c84e65a4` (README links). Claude memory notes `8f94b0f5`, `f743b16a`, `f8fd0cc3`, `21c5f3a7`, `f3419a76`, `4f562301` (`memory/session-2026-12-02-check-notes.md`, the action list the note cites). Routine commits of 2026-12-01 (context only): `116d4d38`, `beee8dbf` (revert), `2ba0f526`, `51b9055a`, QA `38724ba8`, `67764a5d`, `3740578b`, `723ef9a6`.

Unexplained commits: none. `baa9c960` "missed" is the one-line WIP deletion listed in note section 9. The `MovementBase` `IMovement<TCore>` change is in note item 1. Not mentioned by the note: `dashPower: 0` added to `PlayerTest.prefab` in `f03a5d09` (a stale serialized key once the field stopped being serialized in `224b8ee5`; harmless).

## 3. Changes by system
| System | Files | What changed | Status |
|---|---|---|---|
| Player dash | `PlayerDashState.cs`, `PlayerBasicState.cs`, `PlayerMovement.cs`, `GameConstants.cs` | constant power, death before dash, empty `LogicUpdate`, invincibility cleared on `Exit` | done per note, no fallback exit (NOTE-3) |
| Damage / hurtbox | `PlayerTest.prefab`, `MovementBase.cs`, `EntityNegativeReciver.cs` | layer restored, knockback capability resolved, entity override calls base | done per note, weak push (NOTE-4) |
| Stat system | `StatModifier.cs`, `StatModifierGroup.cs` | read-only properties → public fields, `GetStatsModifiers` is now a `List` field, constructor still clamps | done, 0 unmigrated assets (NOTE-2, NOTE-5) |
| Abilities / items | `RecoveryReductionStatsEffect.cs`, `ModifierCurrentStatsEffect.cs` | `OnValidate` forces vital stat types (HP / Mana / Coin) | data loss on 3 assets (NOTE-1) |
| Data | 24 assets (`8ee8ebb6`), `Piercing Shot.asset` | key rename migration, potion HP +24.1 | see section 12 |

## 4. Claimed fixes
| Bug / note | Change | Dev tested? | Commit | Static review |
|---|---|---|---|---|
| BUG-137 | `Takedamage` layer 6 → 7 in `PlayerTest.prefab` | no | f03a5d09 | Layer value confirmed in the diff (`m_Layer: 7`). Layer masks were not changed |
| BUG-133 | `MovementBase<TCore> : IMovement<TCore>`; `EntityNegativeReciver.OnDamaged` calls `base` | no | f03a5d09 | Both gaps of NOTE-20261202-1 closed by reading. Push is about 0.1 unit (NOTE-20261203-4) |
| Dash cut by input / re-entry (A4, A5) | death before dash; `LogicUpdate` empty | no | 224b8ee5, 0904ea93 | Re-entry gone by reading (`OnDash` returns while in `PlayerDashState`). Stuck risk without `AnimationEnd` (NOTE-20261203-3) |
| E-4 non-vital recovery stat | `OnValidate` switches to HP | no | 24702638 | Works, but wipes `statusType` / `statusStatsEffect` (NOTE-20261203-1) |
| Rename migration | 24 assets migrated | no | 8ee8ebb6 | 0 old keys left at HEAD (NOTE-20261203-5) |
| D1 potion | HP +24.1 row | no | 8ee8ebb6 | Row present (`New Recovery Effect Definition.asset`), plus a Mana row `Value: 0` |

## 5. Design deviations (code vs GDD)
| System | GDD section | Code now does | Intended? |
|---|---|---|---|
| Character system (dash) | dash section | Distance ≈ MoveSpeed × 2.5 × 0.167 s ≈ 1.33 unit, window OnAction..OffAction, exit only on `AnimationEnd`, death after the dash (≤ 0.4 s), Root blocks dash through MoveSpeed | yes (note section 5), `gdd` approval item. `DASH_POWER` is a `public static float` in code, not an SO value (balance pass A2 pending) |
| Abilities v2 / stat system | recovery effects | Recovery effects accept HP / Mana (and Coin) only; others switch to HP in the Editor | yes, `gdd` approval item; see NOTE-1 for the side effect |
| Stat system | `StatModifier` fields | public fields `TargetStatType / Type / ImpactType / Value / Source`, `StatModifierGroup.GetStatsModifiers` a mutable list | yes; the GDD (stat-system.md) still describes read-only serialized fields. Doc item |
| Damage & Health | hurtbox pipeline | Player hurtbox on layer 7 again | yes, BUG-137 |

## 6. Rule / process / doc changes
| Path | Change | Intended scope |
|---|---|---|
| `.claude/rules/bug-inbox.md` | daily-review edits (`9026057e`) | bug writers; S2 should re-check |
| `.claude/skills/pm-daily/SKILL.md`, `.claude/docs/daily-pipeline-protocol.md` | finish-before-next rule, S3 split in prepare / run / report (`35d91fb1`), decision table (`5109d7a1`) | this pipeline; S2 / S3 behaviour changes from the next run |
| `.claude/skills/dev-daily/SKILL.md` | diff-based commit mapping (`5109d7a1`) | `/dev-daily` |
| Prefab layer: `PlayerTest.prefab` › `Takedamage` 6 → 7 | note section 5 | BUG-137; QA re-checks hurtbox / knockback cases (QA-ENT-08, QA-ENT-11) |
| `README.md` | scene path and doc links | none |

## 7. Pending and risk accepted
- A2 `DASH_POWER` balance pass; D7, C3 deferred; no shop (D9).
- Accepted by owner: death during dash applies after the dash (R1, up to 0.4 s); redundant `IsDash` branch kept (R3); no null checks between core components (A7, permanent); rename without `[FormerlySerializedAs]` accepted until the QA stat re-run. Static result: 0 old keys remain, so the accepted risk is smaller than stated; the real residual risk is NOTE-1.

## 8. Decisions taken by Dev
Note section 6 (owner decisions, not Dev code): dash (A2, A3/N8, R1, R3, A7 dropped); rooms (B1: LogError and no auto-open doors on a 0-enemy or failed spawn, B3 dropped, N7 bonfire in upgrade rooms); UI (C3 deferred, C6 / C7 dropped, C8 input disabled while a pausing panel is open, C9 hide rebinding rows, C10 enable minimap, remove skill tree / EXP); items (D9, N2 shared modifier source until demo end, D6, D7, E-5 dropped, E-2 delete `ResourceType`, D8 delete `PlatiumOre 0-5.asset`, N6 owner fixes level-up with coin). B1 contradicts the 2026-12-01 map work on BUG-096 (door soft-lock); S2 should check it against BUG-096.

## 9. Requests to GD/PM
- `gdd` items: dash section (character-system); recovery effect rule (abilities-v2 / stat-system); stat-system `StatModifier` field description.
- Decision log: B1 (`LogError`, no auto-open), N2 (shared modifier source until demo end, relates to BUG-100), C8-C10, D9.
- Triage hints: NOTE-20261202-1 code half and NOTE-20261202-5 (layer) look resolved by `f03a5d09` (needs runtime); NOTE-20261201-5 half resolved (`Exit` clears invincibility, logs removed), the null-check half remains in NOTE-20261203-3.

## 10. For QA (from the note)
- QA-PLY-06 on the 3 dash classes at `8ee8ebb6` (about 1.33 unit, Idle or Move after, exactly one `Dash: Exit` log per Space). The `Dash: Exit` debug logs were removed in `f03a5d09`, so that assertion needs a different probe.
- A9 `CaseDash()` measures from the Space press; E3 update `known-issues.json` for QA-PLY-06; A10 new case QA-PLY-07 dash spam; N2 update QA-ITEM-05 / 08; D1 QA-ITEM-07 checks the real potion (HP +24.1); C1 events in Archer / Mage death clips; B4 Play Mode check that Start, Shop, Rest and Buff rooms open doors; BUG-137 / BUG-133 re-run QA-ENT-08 / QA-ENT-11 on `f03a5d09`.
- Serialized rename: `QAStaticChecks.cs` lines 446, 449, 458, 459 still use the old names (`statModifierGroup.statsModifiers`, `value`, `targetStatType`); re-run stat cases for items, weapons, abilities.
- Static prediction for QA: Blessing, Avatar of Light Recovery Stat and Gain For Time assets changed data (NOTE-1), expect different results from any ability case using them.
- Known broken, do not report: death applied up to 0.4 s late mid-dash (R1).

## 11. Uncommitted / WIP (invisible to the pipeline)
- `StatModifier.cs` `source` field removal: committed as `baa9c960` at 22:55, 1 minute after the note. No uncommitted source change at HEAD.
- 36 untracked Erika buff asset files exist only in the PM worktree (see Preflight).

## 12. Static review findings (rules, null safety, state machine, hot path) → inbox notes
Files reviewed: all 9 changed `.cs` in the range (`MovementBase`, `EntityNegativeReciver`, `PlayerDashState`, `PlayerBasicState`, `PlayerMovement`, `GameConstants`, `StatModifier`, `StatModifierGroup`, `ModifierCurrentStatsEffect`, `RecoveryReductionStatsEffect`) plus the 24 assets of `8ee8ebb6` and a full grep of `Assets/` for the old keys. Rules: state machine (new behaviour stays a state subclass; empty `LogicUpdate` is by design but has no fallback), null safety (A7 accepted; `negativeReceiver` unchecked, NOTE-3), hot path (no allocation added; `Dash()` spawns a pooled effect only), damage chain (`INegativeReceiver` path unchanged; knockback now live), R3.5 renamed serialized keys (no `[FormerlySerializedAs]`, but 0 unmigrated assets at HEAD; `FormerlySerializedAs("authoredModifiers")` and its "keep forever" comment were removed, so any old branch asset with `authoredModifiers` or `statsModifiers` will load empty), R3.6 `?.Invoke()` (no delegate added), code conventions (`[Range]` on a non-serialized private field in `PlayerMovement.cs:10`, `DASH_POWER` a mutable `public static float` rather than a const or SO value, comments removed from `StatModifier.cs`).

| Note | file:line | Finding |
|---|---|---|
| NOTE-20261203-1 | `RecoveryReductionStatsEffect.cs:7-20`; Blessing / Avatar of Light effect assets | S3, STATIC: `OnValidate` (no `base` call) nulls `statusType` and `statusStatsEffect`; `8ee8ebb6` lost the status binding and rows of 2 assets and rewrote the Avatar of Light Gain For Time row (`MagicDamage 100000` → `Evasion` / `MoveSpeed` 0.1) |
| NOTE-20261203-2 | `ModifierCurrentStatsEffect.cs:7-19`; `StatModifier.cs:30-36` | S4, STATIC: misleading warning, no `SetDirty`, `Value` not clamped for authored rows (Mana row `Value: 0` in the potion), mutable public fields on shared SO data |
| NOTE-20261203-3 | `PlayerDashState.cs:27-31,58-64` | S3, STATIC: only `AnimationEnd` exits the dash, no fallback timer; `Exit` sets `IS_DASH` to `IsDash`; `negativeReceiver` unchecked; `Dash()` ignores locks and knockback |
| NOTE-20261203-4 | `NegativeReceiverBase.cs:49-53`, `MovementBase.cs:100-106` | S4, STATIC: BUG-133 now live by reading, push is 1 u/s × 0.1 s = 0.1 unit |
| NOTE-20261203-5 | 2 stat definition assets, Blessed Slash asset, `QAStaticChecks.cs:446-459` | S4, STATIC: migration complete (0 old keys); only orphan `vitalModifiers: []`, a stray `impactType: 0` and stale QA string paths remain |
