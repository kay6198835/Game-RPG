# Weekly change impact

- Range: `dc6721f9ee` (`dc6721f9ee`) .. `origin/sprint-25` (`7d936f2642`)
- 33 commits (+13 merge commits), 1229 files changed
- Systems that get a deep (P2) run this week: **ABL, ENT, ITEM, MAP, PLY, STATIC, UI, VIT**
- The test results for these systems are in `report.md` next to this file (section "Changed this week").

## 1. What landed

| Commit | Date | Author | Subject | Files |
|---|---|---|---|---|
| `7e858948` | 2026-12-03 | Kay | anim(archer): align Volley State 1/3 timing in all directions to dir6 | 14 |
| `f91de569` | 2026-12-03 | Kay | docs(daily): personal note 2026-12-03 evening addendum (status icon WIP, status art, pivots, Volley dir6) | 1 |
| `124702f7` | 2026-12-03 | Kay | update new asset | 934 |
| `a9de3eca` | 2026-12-03 | Kay | docs(daily): personal note 2026-12-03 - drop stale enemy-slide check | 1 |
| `ec2f750d` | 2026-12-03 | Kay | docs(daily): personal note 2026-12-03 addendum | 1 |
| `071a405f` | 2026-12-03 | Kay | update logic effect skill | 4 |
| `eb69b177` | 2026-12-03 | Kay | re ref sprite animation buff archer | 24 |
| `d6500605` | 2026-12-03 | Claude | docs(daily): ask QA to verify BUG-100 and BUG-113 (personal note 2026-12-03) | 1 |
| `d4847c31` | 2026-12-03 | Kay | docs(daily-review): apply approvals 2026-12-03 - fix rebased commit hash (GDD, UI flow) | 3 |
| `f24d1cbe` | 2026-12-03 | Kay | docs(daily-review): apply approvals 2026-12-03 - fix rebased commit hash (production) | 3 |
| `3cbb1ebb` | 2026-12-03 | Kay | feat: apply 2026-12-02 owner decisions (dash rules, spawn errors, demo UI and item cleanup) | 31 |
| `09ad3f2d` | 2026-12-03 | Kay | docs: stat field names, map door rule by room type, demo UI scope, item demo decisions | 4 |
| `7a114d59` | 2026-12-03 | Kay | docs(gdd): dash section (DEC-008/013), instant vital effects carry no status, minimap in demo HUD | 3 |
| `7c842927` | 2026-12-03 | Kay | docs(daily-review): sprint plan, decisions DEC-007/013, approval record, stale probe mentions | 5 |
| `c8fe033b` | 2026-12-03 | Claude | docs(daily): personal note 2026-12-03 | 1 |
| `6b0266f3` | 2026-12-03 | Kay | chore(daily-review): apply 2026-12-03 approvals (BUG-137/130 closed, BUG-100 fixed, inbox triage) | 9 |
| `6c7fcb33` | 2026-12-03 | Kay | docs(daily-review): BUG-130 FIXED (dash verified on all classes) | 3 |
| `86d26610` | 2026-12-03 | Kay | chore(pm-daily): dash verified on all classes 2026-12-02 (two test defects fixed) | 3 |
| `1a970cf4` | 2026-12-03 | Kay | test(qa): weekly automation run 20261203-1200 on origin/sprint-25 - FAIL | 12 |
| `b99ac826` | 2026-12-03 | Claude | feat(abilities): give the Paladin abilities effects that fit the class | 16 |
| `28555644` | 2026-12-03 | Kay | test(qa): park the probe target out of the dash lane | 1 |
| `db08dfa4` | 2026-12-03 | Kay | test(qa): weekly automation run 20261203-1146 on origin/sprint-25 - FAIL | 12 |
| `f9b5ad78` | 2026-12-03 | Claude | feat(abilities): tune the Paladin kit effects and numbers | 12 |
| `f08aa897` | 2026-12-03 | Kay | test(qa): dash probe logs knockback, HP and live summons | 1 |
| `89947456` | 2026-12-03 | Kay | test(qa): weekly automation run 20261203-1133 on origin/sprint-25 - FAIL | 12 |
| `a68c0873` | 2026-12-03 | Claude | feat(abilities): build the Archer kit and fix Mage spec reference level | 23 |
| `2a93368c` | 2026-12-03 | Kay | test(qa): dash probe checks Dash() call, movement MoveSpeed and hurtbox | 1 |
| `586d9eba` | 2026-12-03 | Kay | test(qa): weekly automation run 20261203-1111 on origin/sprint-25 - FAIL | 12 |
| `e6177483` | 2026-12-03 | Claude | feat(abilities): build the Mage kit from existing effect classes | 39 |
| `7d7bd78b` | 2026-12-03 | Kay | test(qa): sample animator clip during the dash | 1 |
| `832e82d3` | 2026-12-03 | Kay | test(qa): weekly automation run 20261203-1059 on origin/sprint-25 - FAIL | 12 |
| `ff93da4d` | 2026-12-03 | Kay | test(qa): dash entry diagnostics in CaseDash | 1 |
| `23a40ce8` | 2026-12-03 | Kay | feat(art): add Erika buff 8-direction animations, materials and sprites | 82 |

## 2. Systems touched

| System | Files | Examples |
|---|---|---|
| ABL | 71 | `Assets/Script/System/Abilities/Effects/RecoveryReductionPerTimeForDuration.cs`<br>`Assets/SO/Skill/Archer/Ability/Hawk Eye/Effect/Hawk Eye Effect Stats For Duration.asset`<br>`Assets/SO/Skill/Archer/Ability/Hawk Eye/Effect/Hawk Eye Selt Apply Effect.asset`<br>`Assets/SO/Skill/Archer/Ability/Hawk Eye/Hawk Eye.asset`<br>... +67 |
| DOCS | 27 | `design/gdd/abilities-v2-system.md`<br>`design/gdd/character-system.md`<br>`design/gdd/item-system.md`<br>`design/gdd/map-system.md`<br>... +23 |
| ENT | 1 | `Assets/Script/Character/Entity/States/EntityDeathState.cs` |
| ITEM | 14 | `Assets/Script/System/Item/ItemEffectDefinition/ItemEffectDefinitionSO.cs`<br>`Assets/Script/System/Item/ItemSpawner.cs`<br>`Assets/SO/Item/PlatiumOre 0.asset`<br>`Assets/SO/Item/PlatiumOre 0.asset.meta`<br>... +10 |
| MAP | 1 | `Assets/Script/System/Enemy/EnemySpawner.cs` |
| PLY | 7 | `Assets/Script/Character/Player/CoreComponent/PlayerInputHandle.cs`<br>`Assets/Script/Character/Player/CoreComponent/PlayerMovement.cs`<br>`Assets/Script/Character/Player/States/PlayerBasicState.cs`<br>`Assets/Script/Character/Player/States/PlayerDashState.cs`<br>... +3 |
| QA | 49 | `Assets/QA/Runtime/Suites/QAPlayerFlowSuite.cs`<br>`qa-automation/reports/20261203-1059/change-impact.json`<br>`qa-automation/reports/20261203-1059/report.md`<br>`qa-automation/reports/20261203-1059/results.json`<br>... +45 |
| STATIC | 10 | `Assets/Prefab/Particle Effect/Attack Projectile/Piercing Shot.prefab`<br>`Assets/Prefab/Particle Effect/Mage.meta`<br>`Assets/Prefab/Particle Effect/Mage/MageFireball.prefab`<br>`Assets/Prefab/Particle Effect/Mage/MageFireball.prefab.meta`<br>... +6 |
| UI | 9 | `Assets/Script/UIFlow/Core/UIEvents.cs`<br>`Assets/Script/UIFlow/Core/UIManager.cs`<br>`Assets/Script/UIFlow/Gameplay/GameplayUIController.cs`<br>`Assets/Script/UIFlow/Gameplay/HUD/HUDPanel.cs`<br>... +5 |
| VISUAL | 1038 | `Assets/Animation/Player/Archer/Ability-Skill/Buff.meta`<br>`Assets/Animation/Player/Archer/Ability-Skill/Buff/erika_buff_dir0.anim`<br>`Assets/Animation/Player/Archer/Ability-Skill/Buff/erika_buff_dir0.anim.meta`<br>`Assets/Animation/Player/Archer/Ability-Skill/Buff/erika_buff_dir1.anim`<br>... +1034 |
| VIT | 2 | `Assets/Script/Character/Base/MovementBase.cs`<br>`Assets/Script/Character/Player/CoreComponent/ResourceReceiver.cs` |

## 3. Interaction risks (re-checked by the deep run)

| Changed | Why it can break something else | Also checked |
|---|---|---|
| `Assets/Script/Character/Base/MovementBase.cs` | Knockback and hit facing run for the player and every enemy (QA-ENT-11 drift, QA-VIT-17, QA-ENT-18) | ENT, PLY |
| `Assets/Script/Character/Entity/States/EntityDeathState.cs`<br>`Assets/Script/Character/Player/CoreComponent/ResourceReceiver.cs` | Item drop on enemy death and the player pickup (QA-ITEM-02..04) run in the ENEMY scene | ITEM |
| `Assets/Script/System/Enemy/EnemySpawner.cs` | Room clear depends on ON_ENEMY_DEATH from pooled enemies | ENT |
| `Assets/Script/System/Item/ItemEffectDefinition/ItemEffectDefinitionSO.cs`<br>`Assets/Script/System/Item/ItemSpawner.cs`<br>`Assets/SO/Item/PlatiumOre 0.asset`<br>... +11 | ItemSpawner listens to ON_ENEMY_DEATH; QA-ITEM-02..04 live in the enemy suite | ENT |
| `Assets/Script/UIFlow/Core/UIEvents.cs` | The Champion pick flow opens the confirm panel through UIEvents | PLY |
| `Assets/Script/Utility/GameConstants.cs` | Dash power, knockback duration and room-type names are constants read by player states, the hurtbox pipeline and the map (hand-off 2026-12-02) | VIT, ENT, MAP |
| `Assets/SO/Item/PlatiumOre 0.asset`<br>`Assets/SO/Item/PlatiumOre 1.asset`<br>`Assets/SO/Item/PlatiumOre 2.asset`<br>... +54 | Asset edits: missing script / orphaned key / saved-modifier checks | STATIC |

## 4. New and deleted

**New runtime scripts (0)** - a script not named in `qa-automation/cases/case-catalog.md` is marked *no case yet*:

- none

**New assets (24)**:

- `Assets/Prefab/Particle Effect/Mage/MageFireball.prefab`
- `Assets/Prefab/Particle Effect/Mage/MageFrozenArea.prefab`
- `Assets/Prefab/Particle Effect/Mage/MageMeteorArea.prefab`
- `Assets/Prefab/Particle Effect/Mage/MageThunderboltArea.prefab`
- `Assets/SO/Skill/Archer/Ability/Kick-back Trap/Effect/Archer Kick-back Trap Bleed Effect.asset`
- `Assets/SO/Skill/Archer/Ability/Kick-back Trap/Effect/Archer Kick-back Trap Slow Effect.asset`
- `Assets/SO/Skill/Archer/Ability/Piercing Shot/Piercing Shot Ability.asset`
- `Assets/SO/Skill/Archer/Ability/Rain Arrow/Effect/Archer Rain Arrow Slow Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Chain Lightning/Effect/Mage Chain Lightning Damage Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Chain Lightning/Effect/Mage Chain Lightning Mana Burn Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Chain Lightning/Effect/Mage Chain Lightning Spawn Summon Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Fireball/Effect/Mage Fireball Burn Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Fireball/Effect/Mage Fireball Damage Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Fireball/Effect/Mage Fireball Spawn Projectile Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Frost Nova/Effect/Mage Frost Nova Damage Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Frost Nova/Effect/Mage Frost Nova Exhaust Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Frost Nova/Effect/Mage Frost Nova Slow Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Frost Nova/Effect/Mage Frost Nova Spawn Summon Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Meteor/Effect/Mage Meteor Damage Effect.asset`
- `Assets/SO/Skill/Mage/Ability/Meteor/Effect/Mage Meteor Spawn Summon Effect.asset`
- `Assets/SO/Skill/Paladin/Ability/Avatar of Light/Effect/Avatar of Light Iron Skin Effect.asset`
- `Assets/SO/Skill/Paladin/Ability/Avatar of Light/Effect/Avatar of Light Regeneration Effect.asset`
- `Assets/SO/Skill/Paladin/Ability/Blessing/Effect/Paladin Blessing Haste Effect.asset`
- `Assets/SO/Skill/Paladin/Ability/Consecrate/Effect/Paladin Consecrate Weaken Effect.asset`

**Deleted (6)**:

- `Assets/SO/Item/PlatiumOre 0.asset`
- `Assets/SO/Item/PlatiumOre 1.asset`
- `Assets/SO/Item/PlatiumOre 2.asset`
- `Assets/SO/Item/PlatiumOre 3.asset`
- `Assets/SO/Item/PlatiumOre 4.asset`
- `Assets/SO/Item/PlatiumOre 5.asset`

## 5. Suggested new cases

Filled in by the Friday Claude task (part C). Until then: one case per *no case yet* script above, AUTO when
the result is a number, state or event, MANUAL when it needs eyes (animation, VFX, layout, feel).
