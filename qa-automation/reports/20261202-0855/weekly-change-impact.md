# Weekly change impact

- Range: `f41f451b6c` (`f41f451b6c`) .. `origin/sprint-25` (`e169724c80`)
- 48 commits (+12 merge commits), 1898 files changed
- Systems that get a deep (P2) run this week: **ABL, ENT, ITEM, MAP, PLY, STAT, STATIC, UI, VIT**
- The test results for these systems are in `report.md` next to this file (section "Changed this week").

## 1. What landed

| Commit | Date | Author | Subject | Files |
|---|---|---|---|---|
| `9a0760c8` | 2026-12-01 | Kay | missed | 1 |
| `733691f4` | 2026-12-01 | Kay | docs(daily): fix confirmation time in personal note 2026-12-01 | 1 |
| `5fac9992` | 2026-12-01 | Kay | docs(daily): personal note 2026-12-01 | 1 |
| `e4c73b45` | 2026-12-01 | Kay | update skill archer | 58 |
| `6079d468` | 2026-12-01 | Kay | fix bug | 6 |
| `b2ab1dc9` | 2026-12-01 | Kay | chore(assets): move 3D source art out of Assets into ignored art-source/ | 795 |
| `7b4fdd9f` | 2026-12-01 | Kay | chore(repo): clean up tracked junk and tighten .gitignore | 275 |
| `25667476` | 2026-12-01 | Kay | docs(process): cut over to the pm-daily pipeline (2026-12-01) | 3 |
| `3da4c5c4` | 2026-12-01 | Kay | docs(skills): add next-step hand-off to dev-daily, pm-daily, daily-review | 3 |
| `8e0b74da` | 2026-12-01 | Claude | docs(process): use the existing QA worktree instead of a new clone | 3 |
| `2e30ce03` | 2026-12-01 | Claude | feat(process): daily Dev -> GD/PM -> QA pipeline (pm-daily) | 19 |
| `48635c65` | 2026-12-01 | Claude | Revert "fix(map): open doors in rooms with no enemies to spawn (BUG-096)" | 7 |
| `51d67704` | 2026-12-01 | Claude | fix(map): open doors in rooms with no enemies to spawn (BUG-096) | 7 |
| `d53dda96` | 2026-12-01 | Kay | chore(module-audit): monthly module quality audit 2026-12 - log row (report and notes landed in cf651da8) | 1 |
| `cf651da8` | 2026-12-01 | Kay | chore(standup): daily standup 2026-12-01 | 4 |
| `1afb6586` | 2026-11-29 | Kay | update dash system | 5 |
| `a4136ef8` | 2026-11-29 | Kay | chore(kickoff): log duplicate firing 2026-11-29 | 1 |
| `44be40d3` | 2026-11-29 | Kay | docs(qa): dev change notes 2026-11-29 - dash test timing, dash direction, spam case proposal | 1 |
| `654ea786` | 2026-11-29 | Kay | chore(kickoff): open sprint-25 2026-11-29 | 4 |
| `9f90b230` | 2026-11-29 | Kay | update logic trap ability | 4 |
| `0a95a300` | 2026-11-29 | Kay | update ability asset for archer | 10 |
| `fc5294e1` | 2026-11-29 | Claude | fix(animation): make Archer Kick-back Trap State 2 one-shot like Blessing | 8 |
| `5893a8ad` | 2026-11-29 | Claude | fix(animation): loop ability State 2 clips on Mage and Archer | 64 |
| `d1ea047a` | 2026-11-29 | Claude | feat(animation): add Interactor clips for Mage and Archer | 34 |
| `c36bb25d` | 2026-11-29 | Claude | fix(animation): add Paladin-style animation events to Mage and Archer base clips | 48 |
| `4067c1a1` | 2026-11-29 | Kay | update animation mage ability | 174 |
| `745e2e8d` | 2026-11-29 | Kay | chore(routine): doc-sync --auto fixes from the 2026-11-28 run | 3 |
| `6c90d730` | 2026-11-29 | Kay | chore(doc-sync): routine log 2026-11-28 | 1 |
| `12c54655` | 2026-11-29 | Kay | docs(doc-sync): doc-truth pass 2026-11-28 - room JSON TextAsset, StatModifier magnitude, abilities code table | 21 |
| `67c350ea` | 2026-11-29 | Kay | update animation ability | 82 |
| `d7fde23b` | 2026-11-28 | Kay | update animation archer | 72 |
| `d7105421` | 2026-11-28 | Kay | chore: ignore .claude/ again (tracked files stay tracked) | 1 |
| `935a615c` | 2026-11-28 | Kay | chore(wrapup): duplicate firing skipped 2026-11-28 | 1 |
| `1e110c3c` | 2026-11-28 | Kay | chore: track .claude/ again (revert the .claude part of c40da7b8) | 301 |
| `109b9e35` | 2026-11-28 | Kay | chore(wrapup): weekly wrap-up 2026-11-28 | 2 |
| `486b3cf4` | 2026-11-28 | Kay | chore(wrapup): bug triage 2026-11-28 - BUG-136 new, BUG-135 and BUG-117 FIXED | 6 |
| `d3e5418e` | 2026-11-28 | Claude | tools: animation review replays non-looping clips | 2 |
| `386414b2` | 2026-11-28 | Claude | tools: animation review can load sprites from a picked Assets folder | 2 |
| `f9d672c3` | 2026-11-28 | Claude | tools: add animation review page grouped by sprite model | 4 |
| `83b8dd31` | 2026-11-28 | Claude | docs(abilities): status registry (B6) - AB-E22, OQ-4 status part closed | 6 |
| `00cc9e56` | 2026-11-28 | Claude | feat(effects): statuses cleared only on death, SourceEffect removed; status docs aligned | 17 |
| `78270214` | 2026-11-27 | Claude | docs(qa): dev change notes 2026-11-28 - status registry (B6) and effect-flow checks | 1 |
| `bb142acc` | 2026-11-27 | Claude | test(status): status registry keyed by (AbilityInstance, effect asset) - B6 trial | 8 |
| `68b90225` | 2026-11-28 | Kay | chore(qa-auto): weekly QA run 20261128-0026 - 0 inbox notes 2026-11-28 | 1 |
| `edaf1b1f` | 2026-11-28 | Kay | test(qa): weekly automation run 20261128-0026 - SKIPPED | 1 |
| `d2323974` | 2026-11-27 | Kay | chore(qa-auto): weekly QA run 20261127-0228 - 2 inbox notes 2026-11-27 | 2 |
| `28b7a780` | 2026-11-27 | Kay | test(qa): weekly automation run 20261127-0228 on origin/sprint-24 - FAIL | 12 |
| `baa295c7` | 2026-11-27 | Kay | test(qa): QA-ABL-01 scattered-summon check follows SpawnEffectBase.Prefab (summonPrefab removed in 8377ebaf) | 2 |

## 2. Systems touched

| System | Files | Examples |
|---|---|---|
| ABL | 66 | `Assets/Script/System/Abilities/Core/ActiveStatus.cs`<br>`Assets/Script/System/Abilities/Core/ActiveStatus.cs.meta`<br>`Assets/Script/System/Abilities/Effects/BuffDebuffStatsForDuration.cs`<br>`Assets/Script/System/Abilities/Effects/RecoveryReductionPerTimeForDuration.cs`<br>... +62 |
| DOCS | 477 | `.claude/agent-memory/lead-programmer/MEMORY.md`<br>`.claude/agents/accessibility-specialist.md`<br>`.claude/agents/ai-programmer.md`<br>`.claude/agents/analytics-engineer.md`<br>... +473 |
| ENT | 2 | `Assets/Prefab/Enemy/EnemyPrefab.prefab`<br>`Assets/Script/Character/Entity/CoreComponent/EntityEffectReceiver.cs` |
| ITEM | 3 | `Assets/Script/System/Item/ItemController.cs`<br>`Assets/Script/System/Item/ItemSpawner.cs`<br>`Assets/SO/Item/Comsuable/Test.asset` |
| MAP | 4 | `Assets/Script/Map/Room/RoomCell.cs`<br>`Assets/Script/Map/Room/RoomGeneraterController.cs`<br>`Assets/Script/System/Enemy/EnemyManager.cs`<br>`Assets/Script/System/Enemy/EnemySpawner.cs` |
| OTHER | 143 | `.gitignore`<br>`AnimationReview.html`<br>`CCGS Skill Testing Framework/catalog.yaml`<br>`tools/animation-review/build_html.py`<br>... +139 |
| PLY | 7 | `Assets/Prefab/Player/PlayerTest.prefab`<br>`Assets/Script/Character/Base/CharacterInputBase.cs`<br>`Assets/Script/Character/Player/CoreComponent/PlayerInputHandle.cs`<br>`Assets/Script/Character/Player/CoreComponent/PlayerMovement.cs`<br>... +3 |
| QA | 26 | `Assets/QA/Runtime/QAProbeTarget.cs`<br>`Assets/QA/Runtime/Suites/QAPlayerFlowSuite.cs`<br>`Assets/QA/Runtime/Suites/QASystemsSuite.cs`<br>`Assets/QA/Scenes/Test/CombatTest.unity`<br>... +22 |
| STAT | 1 | `Assets/SO/Stat/Test.asset` |
| STATIC | 10 | `Assets/Prefab/Interactable Object/Trap.prefab`<br>`Assets/Prefab/Particle Effect/Attack Projectile/Piercing Shot.prefab`<br>`Assets/Prefab/Particle Effect/Attack Projectile/Piercing Shot.prefab.meta`<br>`Assets/Prefab/Particle Effect/SourceEffect.prefab`<br>... +6 |
| VISUAL | 1157 | `Assets/Animation/Particle Effect/Trap.anim`<br>`Assets/Animation/Player/Archer/Ability-Skill/Hawk Eye/Archer Hawk Eye State 2/erika_attack_arrow_State2_dir0.anim`<br>`Assets/Animation/Player/Archer/Ability-Skill/Hawk Eye/Archer Hawk Eye State 2/erika_attack_arrow_State2_dir1.anim`<br>`Assets/Animation/Player/Archer/Ability-Skill/Hawk Eye/Archer Hawk Eye State 2/erika_attack_arrow_State2_dir2.anim`<br>... +1153 |
| VIT | 2 | `Assets/Script/Character/Base/EffectReceiverBase.cs`<br>`Assets/Script/Character/Base/NegativeReceiverBase.cs` |

## 3. Interaction risks (re-checked by the deep run)

| Changed | Why it can break something else | Also checked |
|---|---|---|
| `Assets/Script/Character/Base/EffectReceiverBase.cs`<br>`Assets/Script/Character/Base/NegativeReceiverBase.cs` | One base for player and enemy vitals; abilities pay costs and apply effects through it; the HUD reads CurrentStatsChanged | ENT, ABL, UI, STAT |
| `Assets/Script/Character/Entity/CoreComponent/EntityEffectReceiver.cs` | Item drop on enemy death and the player pickup (QA-ITEM-02..04) run in the ENEMY scene | ITEM |
| `Assets/Script/Map/Room/RoomCell.cs`<br>`Assets/Script/Map/Room/RoomGeneraterController.cs`<br>`Assets/Script/System/Enemy/EnemyManager.cs`<br>... +1 | Room clear depends on ON_ENEMY_DEATH from pooled enemies | ENT |
| `Assets/Script/System/Abilities/Core/ActiveStatus.cs`<br>`Assets/Script/System/Abilities/Core/ActiveStatus.cs.meta` | Cast gating and cooldowns drive the player skill state, enemy abilities and the hotbar | PLY, ENT, UI |
| `Assets/Script/System/Item/ItemController.cs`<br>`Assets/Script/System/Item/ItemSpawner.cs`<br>`Assets/SO/Item/Comsuable/Test.asset` | ItemSpawner listens to ON_ENEMY_DEATH; QA-ITEM-02..04 live in the enemy suite | ENT |
| `Assets/SO/Config/Status Status Config.asset`<br>`Assets/SO/Item/Comsuable/Test.asset`<br>`Assets/SO/Skill/Archer/Ability/Hawk Eye (GDD)/Effect/Archer Hawk Eye Damage Effect.asset`<br>... +25 | Asset edits: missing script / orphaned key / saved-modifier checks | STATIC |

## 4. New and deleted

**New runtime scripts (1)** - a script not named in `qa-automation/cases/case-catalog.md` is marked *no case yet*:

- `Assets/Script/System/Abilities/Core/ActiveStatus.cs` - *no case yet*

**New assets (7)**:

- `Assets/Prefab/Particle Effect/Attack Projectile/Piercing Shot.prefab`
- `Assets/SO/Skill/Archer/Ability/Hawk Eye/Effect/Hawk Eye Effect Stats For Duration 1.asset`
- `Assets/SO/Skill/Archer/Ability/Hawk Eye/Effect/Hawk Eye Effect Stats For Duration.asset`
- `Assets/SO/Skill/Archer/Ability/Hawk Eye/Effect/Hawk Eye Selt Apply Effect.asset`
- `Assets/SO/Skill/Archer/Ability/Kick-back Trap/Effect/Archer Kick-back Trap Damage Effect.asset`
- `Assets/SO/Skill/Archer/Ability/Kick-back Trap/Effect/Archer Kick-back Trap Summon Effect.asset`
- `Assets/SO/Skill/Archer/Ability/Piercing Shot/Effect/Piercing Shot Debuff Stats For Duration.asset`

**Deleted (384)**:

- `Assets/Prefab/Particle Effect/SourceEffect.prefab`
- `Assets/QA/Scenes/Test/ObjectPooling.unity`
- `Assets/QA/Scenes/Test/Test AI.unity`
- `Assets/Script/System/Abilities/Runtime/ImpactMono/SourceEffect.cs`
- `Assets/SO/Item/Comsuable/Test.asset`
- `Assets/SO/Skill/Archer/Ability/Hawk Eye (GDD)/Effect/Archer Hawk Eye Damage Effect.asset`
- `Assets/SO/Skill/Archer/Ability/Hawk Eye (GDD)/Hawk Eye (GDD).asset`
- `Assets/SO/Skill/Archer/Ability/Piercing Shot/Piercing Shot.asset`
- `Assets/SO/Skill/Archer/Ability/Rain Arrows (GDD)/Effect/Archer Rain Arrows Damage Effect.asset`
- `Assets/SO/Skill/Archer/Ability/Rain Arrows (GDD)/Effect/Archer Rain Arrows Summon Effect.asset`
- `Assets/SO/Skill/Archer/Ability/Rain Arrows (GDD)/Rain Arrows (GDD).asset`
- `Assets/SO/Skill/Mage/Ability/Chain Lightning (GDD)/Chain Lightning (GDD).asset`
- `Assets/SO/Skill/Mage/Ability/Chain Lightning (GDD)/Effect/Mage Chain Lightning Damage Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Chain Lightning (GDD)/Effect/Mage Chain Lightning Summon Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Fireball (GDD)/Effect/Mage Fireball Damage Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Fireball (GDD)/Effect/Mage Fireball Projectile Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Fireball (GDD)/Fireball (GDD).asset`
- `Assets/SO/Skill/Mage/Ability/Meteor (GDD)/Effect/Mage Meteor Summon Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Meteor (GDD)/Meteor (GDD).asset`
- `Assets/SO/Stat/Test.asset`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/Arrow_DIFF.png`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/Arrow_NM.jpg`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/Bow_DIFF.jpg`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/Bow_NM.jpg`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/Erika_Archer_Clothes_diffuse.png`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/Erika_Archer_Clothes_normal.png`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/FemaleFitA_Body_diffuse.png`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/FemaleFitA_eyelash_diffuse.png`
- `Assets/Sprite/Erika/Animations/erika_attack.fbm/FemaleFitA_StdNM.png`
- `Assets/Sprite/Erika/Animations/erika_attack.fbx`

## 5. Suggested new cases

Filled in by the Friday Claude task (part C). Until then: one case per *no case yet* script above, AUTO when
the result is a number, state or event, MANUAL when it needs eyes (animation, VFX, layout, feel).
