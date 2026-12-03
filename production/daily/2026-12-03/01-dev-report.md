# Dev Daily Report — 2026-12-03

From: Dev · To: GD/PM · Work date: 2026-12-03 · Sprint: sprint-25 · HEAD: 7d936f26 (= origin/sprint-25; owner branch 7e858948)
Status: OK

Note source: `production/daily/personal-note.md`, confirmed by owner 2026-12-03 14:10 ICT, addendum 15:01, evening addendum 23:46.

## 0. Preflight (S0)
| Check | Result |
|---|---|
| Duplicate guard | No pm-daily row dated 2026-12-04 → run |
| Sync owner commits | OK — owner branch `origin/feature/fix-bug-sprint-25` (124702f7, 38b75964, f91de569, 7e858948) merged --no-ff into `sprint-25` → 7d936f26, pushed |
| Compile | COMPILED 7e858948 (owner folder; 1 uncommitted path compiled too: `Mage Chain Lightning Mana Burn Effect.asset`), 35 s |
| Editor.log | 48 `error CS`, 0 exceptions with an `Assets/Script/` frame (log last written 2026-12-03 23:33, 2 Play Mode entries). Editor-prev.log (14:18): 0 errors |
| Editor.log verdict | TRANSIENT, verified. Errors say `QAProbeTarget` / `TrainingDummy` miss `AdjustCurrentStats(StatModifierGroup, Action)`, `AdjustMaxForDuration(..., Action)`, `AdjustMaxPerTimeForDuration(StatModifierGroup, float, float, Action)`, `AdjustMaxStats(StatModifierGroup, Action)`, `ApplyDamage(float, Vector2)`. At HEAD `IEffectReceiver` (`Assets/Script/Interface/IEffectReceiver.cs:11-23`) declares all of these **with** `AbilityContext context = null` and the implementers (`Assets/QA/Runtime/QAProbeTarget.cs:36,40`, `Assets/Script/FastTest/CombatTest/TrainingDummy.cs:60,63`, `EffectReceiverBase.cs`) match it; the headless compile at HEAD passes. The signatures in the errors (no `context`) exist in no committed file → a mid-edit interface experiment in the Editor session, not at HEAD. `QAEnemySuite.Behaviour.cs` 525 / 560 / 571 (`AbilityContext` → `Action`) is the same cause |
| fix-survival 7d | All PRESENT except BUG-130 fix `224b8ee5` PARTIAL (5 / 7 lines). The 2 missing lines are the 6-line `PlayerDashState.LogicUpdate() { base.LogicUpdate(); }` added by `224b8ee5`; at HEAD (`PlayerDashState.cs:28-32`) `LogicUpdate()` is an empty override. Replaced by the later commits `a1b30b19` / `0904ea93` (the empty override stops the dash state re-entering itself through `PlayerBasicState.LogicUpdate`; owner accepted it when ruling NOTE-20261203-3, BUG-130 Closed). `3cbb1ebb` touches this file by one line only (`playerMovement.StartDashCooldown()` at `:25`) → intentional supersession, not a regression |
| Day mode | Weekday (Friday). Not the 1st of the month |

## 1. Summary
Big data day: three class kits (Mage, Archer, Paladin) authored as YAML only, no C# in those commits. Owner decisions DEC-009…013 applied in `3cbb1ebb` (dash cooldown / Root-Stun block, spawn `LogError`, pause input lock, demo UI cuts, item cleanup). Death states fixed to stop re-entering themselves (`071a405f`), per-time vital effects carry no status. Evening: status-icon art and pivots imported, Volley dir6 re-timed then aligned to all directions.
Static review found two real defects in the dash rules: the `:78` dash branch in `PlayerBasicState` bypasses the new `CanDash` guard (NOTE-20261204-1), and no code produces a Stun lock (NOTE-20261204-2). 47 non-merge commits: 14 game / art / owner commits, 17 QA-run or QA-harness commits, 16 pipeline / docs commits. Guid sweep of all ability assets under `Assets/SO/Skill`: 0 missing references. No zero-valued Value / perTime / timeCount / duration / cooldown / cost / radius rows found in the Mage, Archer and Paladin ability folders.

## 2. Commits
Range `baa9c960..7d936f26`, 47 non-merge commits (newest first).

| Hash | Branch | Message | Files | Item # |
|---|---|---|---|---|
| 7e858948 | owner | anim(archer): align Volley State 1/3 timing in all directions to dir6 | Archer Volley `.anim` (other 7 directions) | 12 (follow-up named in the note; commit is after the note body) |
| f91de569 | owner | docs(daily): personal note evening addendum | `personal-note.md` | note itself |
| 124702f7 | owner | update new asset | PixelStatusFX art, ~384 Erika / Nightshade `.meta` pivots, Volley dir6 `.anim` | 10, 11, 12 |
| a9de3eca, ec2f750d | owner | docs(daily): personal note drop stale / addendum | `personal-note.md` | note itself |
| 071a405f | owner | update logic effect skill | `EntityDeathState.cs`, `PlayerDeathState.cs`, `RecoveryReductionPerTimeForDuration.cs` | 7, 8 |
| eb69b177 | owner | re ref sprite animation buff archer | 24 Hawk Eye `.anim` | 6 |
| 3cbb1ebb | owner | feat: apply 2026-12-02 owner decisions (dash rules, spawn errors, demo UI and item cleanup) | 19 `.cs`, 6 PlatiumOre assets | 5 |
| 23a40ce8 | owner | feat(art): add Erika buff 8-direction animations | Erika buff sprites / clips | 6 (cited as the art source; no row of its own — see flags) |
| b99ac826 | Claude | feat(abilities): give the Paladin abilities effects | `Assets/SO/Skill/Paladin/Ability/**` | 3 |
| f9b5ad78 | Claude | feat(abilities): tune the Paladin kit effects | `Assets/SO/Skill/Paladin/Ability/**` | 3 |
| a68c0873 | Claude | feat(abilities): build the Archer kit and fix Mage... | `Assets/SO/Skill/Archer/**`, `Archer.asset`, `Piercing Shot.prefab` | 2 |
| e6177483 | Claude | feat(abilities): build the Mage kit from existing effects | `Assets/SO/Skill/Mage/**`, 4 Mage prefabs | 1 |
| 46c8fcfe | owner | chore(qa): remove legacy player-flow probe tool | `Assets/Script/FastTest/QAProbe/**` (6 `.cs` + asmdef + metas deleted) | not in the note (QA / DEC-012 option D; see flags) |
| 2a93368c, f08aa897, 28555644, 7d7bd78b, ff93da4d, d0e5d086 | owner | test(qa): dash probe / CaseDash changes | `QAPlayerFlowSuite.cs` and QA harness | 4 |
| 586d9eba, 89947456, db08dfa4, 1a970cf4, 832e82d3, 95209f05, de283e8d, 067f2732 | owner | test(qa): weekly automation runs `20261203-0234`, `-0907`, `-1038`, `-1059`, `-1111`, `-1133`, `-1146`, `-1200` | `qa-automation/reports/**` | 4 |
| 4ec3564a, 976d6cdd | owner | test(qa): pm-daily S3 triage / S3a cases + system-state 2026-12-02 | `qa-automation/**` | 4 (pipeline) |
| 86d26610, 8f00eca8, 41af2f9a, 9a884b0b, ddd92501, d82c144b | owner | chore(pm-daily): dash verification, run log, daily pipeline 2026-12-02 | `production/daily/**` | 4 (pipeline) |
| 6c7fcb33, 6b0266f3, d4847c31, f24d1cbe, 7c842927, 7a114d59, 09ad3f2d, 3b3b8625, 31f8dc95 | owner | docs(daily-review) / chore(daily-review): approvals applied, BUG-130 FIXED, BUG-137 / 130 closed, sprint plan, DEC-007…013, GDD dash section, stat field names, map door rule | `production/**`, `design/gdd/**`, `docs/**` | 4 (pipeline) |
| c8fe033b, d6500605 | Claude | docs(daily): personal note 2026-12-03; ask QA to verify BUG-100 / BUG-113 | `production/daily/**` | note itself / 8 For QA |

## 3. Changes by system
| System | Files | What changed | Status |
|---|---|---|---|
| Mage kit | `Assets/SO/Skill/Mage/Ability/**`, `Assets/Prefab/Particle Effect/Mage/*` | Fireball (projectile + Burn), Thunderbolt / Chain Lightning (area + ManaBurn), Frost Nova (Slow + Exhaust), Meteor; 11 new effect assets, 4 placeholder prefabs | Data done; not Play-tested. Guid sweep OK |
| Archer kit | `Assets/SO/Skill/Archer/Ability/**`, `Archer.asset`, `Piercing Shot.prefab` | Hawk Eye Haste, Kick-back Trap Bleed + Slow, Volley, new Piercing Shot ability bound to slot 3 (replaces Rain Arrows binding), projectile speed 1 → 18 | Data done; not Play-tested. `pierceCount` not read (accepted) |
| Paladin kit | `Assets/SO/Skill/Paladin/Ability/**` | Blessed Slash lifesteal, Consecrate Weaken, Blessing Might + Haste, Avatar of Light heal + IronSkin + Blur + Regeneration | Data done; not Play-tested |
| Dash rules (DEC-008 / 013) | `PlayerMovement.cs`, `MovementBase.cs`, `PlayerBasicState.cs`, `PlayerDashState.cs`, `GameConstants.cs` | `CanDash` (not locked, MoveSpeed > 0, cooldown), `StartDashCooldown()`, `DASH_COOLDOWN = 0.5` placeholder | PARTIAL — second dash branch bypasses the guard (NOTE-20261204-1); Stun has no producer (NOTE-20261204-2) |
| Spawn errors (DEC-009 B1) | `EnemySpawner.cs` | Every failure path `LogError`, plus 0-enemy room check | Done; `Debug.Log` summary line still built each room (not per frame) |
| Gameplay input pause (DEC-010 C8) | `UIEvents.cs`, `UIManager.cs`, `PlayerInputHandle.cs` | `GamePausedChanged` event + `IsGamePaused`; input map disabled while a pausing panel is open | Done; static reset in `UIEvents` Reset covers domain-reload-off |
| Demo UI cuts (C9, C10) | `SettingsPanel.cs`, `KeyBindings.cs`, `SkillTreePanel.cs`, `TabWindow.cs`, `GameplayUIController.cs`, `HUDPanel.cs`, `CharacterPanel.cs` | Gameplay key rows hidden, Skill tab / K key / EXP bar / EXP line removed, `TabPage.IsAvailable` | Done |
| Items (D6, D8, E-2) | `ItemSpawner.cs`, `ItemEffectDefinitionSO.cs`, `ResourceReceiver.cs`, 6 PlatiumOre assets | Drop tween 0 → `dropScale` 5, `ResourceType` enum + field deleted, assets deleted | Done; guid sweep for deleted assets is the owner's (note says no references) |
| Death states | `EntityDeathState.cs`, `PlayerDeathState.cs` | Base class changed to `EntityState` / `PlayerState`; `StopMove()` removed from enemy death `Enter()` | Done. Reviewed: death clips emit `AnimationOnAction` → `OnActivate`; every state that can precede death (TakeDamage, UseWeapon, Move, Investigate) calls `StopMove()` itself, so the removal holds |
| Per-time vital effects | `RecoveryReductionPerTimeForDuration.cs` | `OnValidate` forces `statusType = None`, converts non-vital rows to HP | Done; log-text defect appended to NOTE-20261203-2 |
| Archer animation / art | Hawk Eye 24 clips, Volley 16+ clips, Erika buff sprites, PixelStatusFX, pivots | Hawk Eye uses `erika_buff_dir6` in every direction; Volley State 1 / 3 re-timed on all directions; pivots y 0.425 → 0.5 | Partial (Hawk Eye per-direction sheets pending) |
| QA harness | `Assets/Script/FastTest/QAProbe/**` deleted, `Assets/QA/**` | Legacy probe removed; dash probe diagnostics | QA domain |

## 4. Claimed fixes
| Bug / note | Change | Dev tested? | Commit |
|---|---|---|---|
| NOTE-20261203-1 | Owner ruling: instant vital change by design; Paladin assets re-authored | No | b99ac826 |
| NOTE-20261203-8 | Piercing Shot debuff row → ArmorBreak Defense −30 % 6 s | No | a68c0873 |
| S25-12 / DEC-005 | Paladin zero-value effects re-authored | No | f9b5ad78, b99ac826 |
| BUG-100 | No change today; owner asks QA to verify | No | — |
| BUG-113 | No change today; `StatSheet.GetStatValue()` returns `FinalValue` (`StatSheet.cs:43`), `VitalStatsBase.Recovery()` clamps (`:92`); owner asks QA to verify | No | not traced |
| BUG-122, BUG-086, BUG-065 (S25-03) | Death flow done per owner; per-frame re-entry fixed | No (QA runtime PASS: QA-VIT-07 / -08) | 49c58e35 (earlier), 071a405f |
| BUG-096 | B1 part: `LogError` on every `EnemySpawner` failure path | No | 3cbb1ebb |

Static note on the dash decisions (DEC-013 via BUG-130 context): the claimed "Root / Stun block the dash, dash cooldown" is NOT effective at HEAD — see section 12.

## 5. Design deviations (code vs GDD)
| System | GDD section | Code now does | Intended? |
|---|---|---|---|
| Mage / Archer abilities | `class-abilities-archer-mage.md` M1–M4, A1–A4, "Unbound shell" | New kits (see items 1–2) | Yes — `gdd` approval item (from the two memory specs) |
| Paladin values | `abilities-v2-system.md` as-built table; Paladin self-heal / buff intent in `class-abilities-archer-mage.md` | Tuned values, lifesteal / heal / buffs | Yes — `gdd` item from `memory/paladin-kit-quick-spec-2026-12-03.md` |
| Archer slot 3 | `class-abilities-archer-mage.md` | Binds `Piercing Shot Ability.asset` instead of `Rain Arrows.asset` | Yes |
| Per-time vital effects | `abilities-v2-system.md` AB-E13 | Per-time effects carry no `StatusType` (extends the instant-effect exception) | Yes — `gdd` item; open question (section 7 of the note) may reverse it |
| Status icons | `docs/ui/ui-ux-flow.md` HUD, AB-E22 | Not landed (stash only) | Not yet |
| Dash | GDD dash section (DEC-008 / 013, `7a114d59`) | Cooldown and Root / Stun block are specified; code bypasses them at `PlayerBasicState.cs:78` | Intended per owner; the bypass is a defect |

## 6. Rule / process / doc changes
| Path | Change | Intended scope |
|---|---|---|
| (none under `.claude/rules/`) | No rule change today | — |
| `.claude/rules/ai-code.md` | Stale: still says `EntityDeathState : EntityBasicState` (owner flagged in note item 8) | S2 should list it as a doc-sync item |
| `Assets/Script/Character/Player/States/PlayerDisadvantageState.cs:20` | Comment says `PlayerDeathState` derives from this class — stale after `071a405f` | Comment fix, Dev |

## 7. Pending and risk accepted
Pending (owner): kit runtime check in the Editor (Console import errors, each ability in Play Mode); GDD updates for the three kits (`gdd` approval item); Hawk Eye per-direction sprite sheets (`eb69b177`); minimap check that `MapGridController` is active in `LoadRandomMap` (C10); Play Mode check of `3cbb1ebb`; QA-MAP-11 door check.

Risk accepted (owner): AttackSpeed read by no code (Haste / Exhaust no effect); player Defense mitigation and Evasion not read (IronSkin, Blur); no UI / VFX for statuses, Mage areas use lightning placeholder VFX; `pierceCount` not read (Piercing Shot stops at first enemy); lifesteal relies on `Recipient = Caster` (AB-E5 / OQ-19); Burn, ManaBurn, Bleed, Regeneration are first users of `RecoveryReductionPerTimeForDuration` (tick path unverified in Play Mode).

## 8. Decisions taken by Dev
- Kit numbers set through `/quick-design`, references at runtime level 10; owner approved each kit.
- Instant vital change without status is by design; assets were wrong, not the system.
- Stats are designed from the class design, not from what code reads today.
- Paladin kit: S1, C1, B1, A1.
- DEC-007: no 4th Archer skill; all three classes bind four abilities; close DEC-007 and drop the skill task from S25-F1.
- `RecoveryReductionPerTimeForDuration` restores / reduces the current vital permanently over time, no `StatusType`.
- The Mage / Archer WIP hold (A20261201-7, NOTE-20261202-3) ends; QA reports all classes from now on.

## 9. Requests to GD/PM
- `gdd` approval items: the three kits (`class-abilities-archer-mage.md`, `abilities-v2-system.md`); AB-E13 per-time exception (decide after the status-icon open question: may a per-time effect keep a `StatusType`, e.g. vital stats only?).
- Close DEC-007; drop the skill task from S25-F1; S25-03 closure waits for BUG-122 / -086 / -065 review (propose Closed from QA-VIT-07 / -08 evidence).
- Propose BUG-130 follow-up: NOTE-20261204-1 (dash guard bypass) is code-level evidence that DEC-013 is not met at HEAD; S2 may attach it to BUG-130 (Closed) or a new item.
- `.claude/rules/ai-code.md` stale line (section 6).

## 10. For QA (from the note)
- Kits: the "For QA" sections of the three `memory/*-kit-quick-spec-2026-12-03.md`; verify by stat / vital values, cost paid, cooldown; run QA-ABL-01 / -02 / -03 for all 12 abilities (failures are real results now).
- BUG-100 (two overlapping timed buffs + an item buff; expire one, the rest stay) and BUG-113 (gear +HP, small hit, heal; HUD max HP / Mana include gear; enemy HP bar never above 100 %): verify today, owner requests.
- S25-03: QA-VIT-07 / -08 on all three classes; Game Over panel opens once after `ON_PLAYER_DEATH`; `PlayerDeathState` entered once.
- `3cbb1ebb`: QA-PLY-07 (dash spam vs `DASH_COOLDOWN`), QA-PLY-10 (Stun / Root block the dash), B1 `LogError` on failed / 0-enemy spawn (QA-MAP-10 logs an error by design), C8 no input while a pausing panel is open, C9 Settings shows UI keys only, C10 no Skill tab / K key / EXP bar / EXP line, D6 drops grow 0 → 5.
- S1 static warning for QA: expect QA-PLY-07 to FAIL (dash re-enters despite cooldown via `PlayerBasicState.cs:78`) and QA-PLY-10 to cover Root only (no Stun producer) — NOTE-20261204-1 / -2.
- Known broken, do not report: Volley State 1 / 3 timing (alignment was finished in `7e858948` after the note body; re-check dirs 0–7), Hawk Eye shows dir6 sprite in every direction, no UI / VFX for statuses, Mage area abilities show lightning placeholder VFX, AttackSpeed / Evasion / player Defense have no gameplay effect, Piercing Shot does not pierce.

## 11. Uncommitted / WIP (invisible to the pipeline)
- `stash@{0}` (WIP on `124702f7`): status-icon data path (`EffectReceiverBase.cs`, `Config/StatusStatsEffect.cs`, `Abilities/Core/ActiveStatus.cs`, `Abilities/Effects/StatEffectBase.cs`, `CombatTest.unity`). Not committed, not scheduled; the pipeline cannot review it.
- `Assets/SO/Skill/Mage/Ability/Chain Lightning/Effect/Mage Chain Lightning Mana Burn Effect.asset`: local change (`statusType` 15 → None, per-time rule); owner discards, returns each time the asset is opened until the section-7 question of the note is decided.
- Editor session: a mid-edit `IEffectReceiver` signature change (48 `error CS` in Editor.log, not at HEAD) — see Preflight.

Flags (commits the note does not fully explain):
- `23a40ce8` (Erika buff 8-direction art): only cited inside item 6; it adds the sprites and clips with no row of its own. Low risk, art only.
- `46c8fcfe` (deletes `Assets/Script/FastTest/QAProbe/**`, 6 `.cs`): not in the note; matches DEC-012 option D (inbox NOTE-20261203-7 closed), so intended. Note item 4 lists only the dash probe commits.
- `7e858948` and `f91de569` are after the note body: described by the evening addendum (item 12), covered.
- All other game commits map to a note row.

## 12. Static review findings (rules, null safety, state machine, hot path) → inbox notes
Files reviewed: all 22 changed `.cs` of `071a405f` and `3cbb1ebb`; kit assets by guid sweep and zero-value grep (no `.cs` in `e6177483`, `a68c0873`, `f9b5ad78`, `b99ac826`, `23a40ce8`, `eb69b177`, `124702f7`, `7e858948`).

| Note | file:line | Finding |
|---|---|---|
| NOTE-20261204-1 (new, S2) | `PlayerBasicState.cs:37`, `:78` | Dash guard `CanDash` added at `:37`, but `else if (inputHandler.IsDash) → DashState` remains at `:78` with no guard; reached whenever no equip / interact / resource / attack / skill input is active → cooldown, Root and lock do not block the dash. Relates to BUG-130, NOTE-20261121-2 |
| NOTE-20261204-2 (new, S4) | `PlayerMovement.cs:46`, `MovementBase.cs:88-99`, `StatusStatsEffect.cs:49` | `IsLocked` is never true: no caller of `IMovement.Lock()` in `Assets/Script`, no asset with `statusType: 19` → Stun half of DEC-013 has no producer |
| NOTE-20261203-2 (existing, evidence appended) | `RecoveryReductionPerTimeForDuration.cs:10-23` | `OnValidate` copy has the same always-HP log text (and names `ModifierCurrentStatsEffect`) — not a new note |
| Checked, no finding | `EntityDeathState.cs`, `PlayerDeathState.cs` | State machine rule OK (new behaviour in own states, no per-frame re-entry); `OnActivate` is emitted by `AnimationOnAction` (`Entity.cs:80`); enemy death emits `ON_ENEMY_DEATH` once and clears `Status` |
| Checked, no finding | `PlayerInputHandle.cs` C8 | Subscribe in `OnEnable`, unsubscribe in `OnDisable`; `IsDash` auto-resets after `DASH_DURATION` (`:318`) so a blocked press is not latched; `UIEvents` reset clears the event and flag |
| Checked, no finding | `EnemySpawner.cs`, `ItemSpawner.cs`, UI files | No hot-path allocation added; `?.Invoke()` used (`UIEvents.SetGamePaused`); no renamed serialized field (E-2 deletes a field, `ResourceType` assets cleaned); no layer / mask change in `3cbb1ebb` |
| Accepted, not a note | `GameConstants.cs` `DASH_COOLDOWN` | Hardcoded static float, owner-marked placeholder until the stat balance pass (DEC-013) |
