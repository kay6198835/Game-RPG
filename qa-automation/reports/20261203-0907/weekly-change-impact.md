# Weekly change impact

- Range: `c6a8addcc3` (`c6a8addcc3`) .. `origin/sprint-25` (`ddd92501b1`)
- 28 commits (+7 merge commits), 113 files changed
- Systems that get a deep (P2) run this week: **ABL, CMB, ENT, ITEM, MAP, PLY, STAT, STATIC, VIT**
- The test results for these systems are in `report.md` next to this file (section "Changed this week").

## 1. What landed

| Commit | Date | Author | Subject | Files |
|---|---|---|---|---|
| `ddd92501` | 2026-12-03 | Kay | chore(pm-daily): run log 2026-12-02 | 1 |
| `d82c144b` | 2026-12-03 | Kay | chore(pm-daily): daily pipeline 2026-12-02 | 5 |
| `4ec3564a` | 2026-12-03 | Kay | test(qa): pm-daily S3c triage 2026-12-02 | 3 |
| `067f2732` | 2026-12-03 | Kay | test(qa): weekly automation run 20261203-0234 on origin/sprint-25 - RUNNER_ERROR | 7 |
| `976d6cdd` | 2026-12-03 | Kay | test(qa): pm-daily S3a cases + system-state 2026-12-02 | 8 |
| `baa9c960` | 2026-12-02 | Kay | missed | 1 |
| `aea4dcf5` | 2026-12-02 | Kay | docs(daily): personal note 2026-12-02 | 1 |
| `8ee8ebb6` | 2026-12-02 | Kay | update data missed change name | 24 |
| `24702638` | 2026-12-02 | Kay | fix bug | 6 |
| `0904ea93` | 2026-12-02 | Kay | fix bug | 1 |
| `a1b30b19` | 2026-12-02 | Kay | fix bug | 1 |
| `224b8ee5` | 2026-12-02 | Kay | fix bug | 4 |
| `4f562301` | 2026-12-02 | Claude | docs(memory): final action list, session 2026-12-02 | 1 |
| `f3419a76` | 2026-12-02 | Claude | docs(memory): round 4 decisions (dash state base, item effects), session 2026-12-02 | 1 |
| `21c5f3a7` | 2026-12-02 | Claude | docs(memory): round 3 decisions and item effect check, session 2026-12-02 | 1 |
| `f8fd0cc3` | 2026-12-02 | Claude | docs(memory): owner decisions round 2 and new findings, session 2026-12-02 | 1 |
| `f743b16a` | 2026-12-02 | Claude | docs(memory): updated action list for session 2026-12-02 | 1 |
| `8f94b0f5` | 2026-12-02 | Claude | docs(memory): session check notes 2026-12-02 (BUG-130, BUG-096, demo UI, items) | 1 |
| `c84e65a4` | 2026-12-02 | Kay | docs(readme): point to docs/systems and open-bugs instead of untracked CLAUDE.md | 1 |
| `c14caf0b` | 2026-12-02 | Kay | docs(readme): fix dev scene path (Assets/Scenes/Main/LoadRandomMap.unity) | 1 |
| `5109d7a1` | 2026-12-02 | Kay | docs(process): decision table in pm-daily output, dev-daily diff-based commit mapping; fix BUG-ES-1 row and AB-E17 wording | 6 |
| `f03a5d09` | 2026-12-02 | Kay | fix bug | 4 |
| `9026057e` | 2026-12-02 | Kay | docs(daily-review): apply approvals 2026-12-01 | 33 |
| `51b9055a` | 2026-12-02 | Kay | chore(pm-daily): run log 2026-12-01 | 1 |
| `2ba0f526` | 2026-12-02 | Kay | chore(pm-daily): daily pipeline 2026-12-01 | 5 |
| `723ef9a6` | 2026-12-02 | Kay | test(qa): pm-daily S3c triage 2026-12-01 | 3 |
| `3740578b` | 2026-12-02 | Kay | test(qa): weekly automation run 20261202-1104 on origin/sprint-25 - FAIL | 12 |
| `67764a5d` | 2026-12-02 | Kay | test(qa): pm-daily S3a cases + system-state 2026-12-01 | 8 |

## 2. Systems touched

| System | Files | Examples |
|---|---|---|
| ABL | 11 | `Assets/Script/System/Abilities/Effects/RecoveryReductionStatsEffect.cs`<br>`Assets/SO/Skill/Archer/Ability/Hawk Eye/Effect/Hawk Eye Effect Stats For Duration 1.asset`<br>`Assets/SO/Skill/Archer/Ability/Hawk Eye/Effect/Hawk Eye Effect Stats For Duration.asset`<br>`Assets/SO/Skill/Archer/Ability/Piercing Shot/Effect/Piercing Shot Debuff Stats For Duration.asset`<br>... +7 |
| CMB | 3 | `Assets/SO/Weapons/ArcherWeapon/Range Weapon Stats.asset`<br>`Assets/SO/Weapons/MageWeapon/Mage Weapon Stats.asset`<br>`Assets/SO/Weapons/PaladinWeapon/SnS_Stat.asset` |
| DOCS | 47 | `.claude/rules/bug-inbox.md`<br>`.claude/skills/dev-daily/SKILL.md`<br>`.claude/skills/pm-daily/SKILL.md`<br>`design/balance/status-debuff-stat-combos.md`<br>... +43 |
| ENT | 11 | `Assets/Script/Character/Entity/CoreComponent/EntityNegativeReciver.cs`<br>`Assets/SO/Enemy/Role/Assasin/Weapon/AssasinWeaponStats.asset`<br>`Assets/SO/Enemy/Role/Boss/Weapon/BossWeaponStats.asset`<br>`Assets/SO/Enemy/Role/Brute/Weapon/BruteWeaponStats.asset`<br>... +7 |
| ITEM | 4 | `Assets/Script/System/Item/ItemEffectDefinition/ModifierCurrentStatsEffect.cs`<br>`Assets/SO/Item/Effect/New Recovery Effect Definition.asset`<br>`Assets/SO/Item/Effect/New Stat Modifier Effect Definition - Copy.asset`<br>`Assets/SO/Item/Effect/New Stat Modifier Effect Definition.asset` |
| PLY | 5 | `Assets/Prefab/Player/PlayerTest.prefab`<br>`Assets/Script/Character/Player/CoreComponent/PlayerMovement.cs`<br>`Assets/Script/Character/Player/States/PlayerBasicState.cs`<br>`Assets/Script/Character/Player/States/PlayerDashState.cs`<br>... +1 |
| QA | 29 | `Assets/QA/Editor/QAStaticChecks.cs`<br>`Assets/QA/Runtime/Suites/QAEnemySuite.Behaviour.cs`<br>`qa-automation/cases/break-charters.md`<br>`qa-automation/cases/case-catalog.md`<br>... +25 |
| STAT | 2 | `Assets/Script/System/StatSystem/StatModifier.cs`<br>`Assets/Script/System/StatSystem/StatModifierGroup.cs` |
| VIT | 1 | `Assets/Script/Character/Base/MovementBase.cs` |

## 3. Interaction risks (re-checked by the deep run)

| Changed | Why it can break something else | Also checked |
|---|---|---|
| `Assets/Script/Character/Base/MovementBase.cs` | Knockback and hit facing run for the player and every enemy (QA-ENT-11 drift, QA-VIT-17, QA-ENT-18) | ENT, PLY |
| `Assets/Script/Character/Entity/CoreComponent/EntityNegativeReciver.cs` | Item drop on enemy death and the player pickup (QA-ITEM-02..04) run in the ENEMY scene | ITEM |
| `Assets/Script/System/Item/ItemEffectDefinition/ModifierCurrentStatsEffect.cs`<br>`Assets/SO/Item/Effect/New Recovery Effect Definition.asset`<br>`Assets/SO/Item/Effect/New Stat Modifier Effect Definition - Copy.asset`<br>... +1 | ItemSpawner listens to ON_ENEMY_DEATH; QA-ITEM-02..04 live in the enemy suite | ENT |
| `Assets/Script/System/StatSystem/StatModifier.cs`<br>`Assets/Script/System/StatSystem/StatModifierGroup.cs` | Damage formulas, vitals max values and asset serialization all read the stat system | VIT, CMB, ENT, STATIC |
| `Assets/Script/Utility/GameConstants.cs` | Dash power, knockback duration and room-type names are constants read by player states, the hurtbox pipeline and the map (hand-off 2026-12-02) | VIT, ENT, MAP |
| `Assets/SO/Enemy/Role/Assasin/Weapon/AssasinWeaponStats.asset`<br>`Assets/SO/Enemy/Role/Boss/Weapon/BossWeaponStats.asset`<br>`Assets/SO/Enemy/Role/Brute/Weapon/BruteWeaponStats.asset`<br>... +22 | Asset edits: missing script / orphaned key / saved-modifier checks | STATIC |

## 4. New and deleted

**New runtime scripts (0)** - a script not named in `qa-automation/cases/case-catalog.md` is marked *no case yet*:

- none

**New assets (0)**:

- none

**Deleted (0)**:

- none

## 5. Suggested new cases

Filled in by the Friday Claude task (part C). Until then: one case per *no case yet* script above, AUTO when
the result is a number, state or event, MANUAL when it needs eyes (animation, VFX, layout, feel).
