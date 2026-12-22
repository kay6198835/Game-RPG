# Boss Behavior Plan — extend the enemy, do not build a second framework

> **Status:** proposal, no gameplay code changed · **Date:** 2026-12-22
> **Verified against:** `origin/feature/fix-bug-sprint-25` `35e87c4d`, by reading source and assets.
> Nothing here was compiled or run in Play Mode.
> **Related:** [enemy system doc](../../docs/systems/enemy/README.md) ·
> [boss architecture report](../boss-architecture-report.md) (older, larger alternative, see §7)

## 1. Summary

The boss room already spawns a boss, but that boss is a normal enemy with more HP: one melee attack, no
phases, no abilities. The plan keeps `Entity` and its states and adds:

1. fixes to five weak points in the shared enemy behavior (§3),
2. a decision component, `EntityBrain`, that chooses the next attack before the enemy moves (§4.2),
3. one new state, `EntityPhaseChangeState` (§4.4),
4. one data asset, `CombatPattern`, referenced by `EntityData` (§4.1).

An enemy with no `CombatPattern` behaves as it does today. A boss is an `EntityData` that has one, so
there is no `Boss` subclass, and the `Elite` role can use the same feature later.

## 2. How the enemy works today

### 2.1 Frame flow

1. `EnemySpawner` takes the shared `EnemyPrefab` from the pool and calls `Entity.SetCharacterData(data)`:
   rebuild states, reset stats, equip weapon, equip abilities, refill HP, clear input flags, start in Move.
2. `Update` runs `CurrentState.LogicUpdate()`: decisions and transitions.
3. `FixedUpdate` runs `CurrentState.PhysicsUpdate()`: walking along the A* path.
4. Animation events call `Entity.Animation*()`, which only set `Status` on the current state.
5. Damage sets the `IsTakeDamage` flag (0.1 s) or the sticky `IsDeath` flag on `EntityInput`. States read
   the flags; the damage receiver never changes state itself.

### 2.2 State diagram

```mermaid
stateDiagram-v2
    [*] --> Move: spawn
    Move --> Idle: inside attack band, or 10 s without a target
    Idle --> Move: target left the band, or idle timer ended
    Idle --> Attack: in band and weapon ready
    Move --> Attack: in band and weapon ready
    Idle --> Ability: in band and an ability can start
    Move --> Ability: in band and an ability can start
    Attack --> Idle: clip ended, target in band
    Attack --> Move: clip ended, target out of band
    Ability --> Idle: ability reached Exit
    Idle --> TakeDamage: hit
    Move --> TakeDamage: hit
    Investigate --> TakeDamage: hit
    TakeDamage --> Move: already locked, or player seen
    TakeDamage --> Idle: view blocked, or no walkable point
    TakeDamage --> Investigate: attacker out of view
    Investigate --> Move: player seen
    Investigate --> Idle: arrived, or path failed
    Move --> Death: IsDeath, read in every living state
    Death --> [*]: death clip event, back to pool
```

Idle, Move and Investigate share `EntityBasicState.LogicUpdate()`. Its checks run in this order, and the
first match wins:

| # | Check | Next state |
|---|---|---|
| 1 | `IsDeath` | Death |
| 2 | `IsTakeDamage` | TakeDamage |
| 3 | target locked, inside `[MinRangeAttack, MaxRangeAttack]`, `TryDoAnyAbility()` | Ability |
| 4 | `CallAttack()` (weapon equipped, recovery elapsed) and inside the band | Attack |
| 5 | none | refresh distance and target lock, stay |

### 2.3 What each state does

| State | Behavior | Leaves when |
|---|---|---|
| Move | locked: chase, or flee when closer than `MinRangeAttack`; not locked: wander near spawn | see diagram |
| Idle | locked: hold position and face the player; not locked: wait `STR × idleMultiplier` seconds | see diagram |
| Attack | `weaponHolder.Attack()` on enter, `MakeDamage()` on the `OnActivate` event, recovery on `End` | clip end or death; a hit does not interrupt it |
| Ability | steps the ability Start → Cast → Do → Exit from `LogicUpdate`, not from clip events | `Exit` or death; a hit does not interrupt it |
| TakeDamage | stops, plays the hurt clip, then looks toward the hit | clip event |
| Investigate | walks to a point along the hit direction | see diagram |
| Death | emits `ON_ENEMY_DEATH` on the `OnActivate` clip event; spawner and `RoomCell` react | returned to pool |

Target lock: the player must be in range, inside the view cone and not behind an obstacle. The lock drops
beyond 1.5 × detection range. An enemy dying nearby also alerts others.

### 2.4 The boss today

| Part | State |
|---|---|
| Spawn | works: `RoomType.BossRoom` → `EnemyManager.SpawnBoss()` → `MapModel.EnemyModalBoss` |
| Prefab / data | shared `EnemyPrefab` + `BossEntityData` |
| Animation | full 8-direction set, including Activate / Cast / Do clips of a spin attack that nothing uses |
| Attacks | one stage: 10 damage, range 1, recovery 1 s |
| Abilities | none: `abilityBindings` is empty and `EnemyPrefab` has no `EntityAbilityHolder` |
| Hit reaction | same as a small enemy: a hit while idle or moving costs up to 0.67 s in TakeDamage |
| UI | same small HP bar as other enemies |

## 3. Weak points to fix in the shared enemy (step A)

| ID | Problem | Evidence | Fix |
|---|---|---|---|
| A1 | Enemy abilities do not play their clips. The Boss controller leaves Cast only when `DoAB` is true, and only the player state sets it. An `Active` ability also reaches Exit in a few frames, so there is no wind-up to dodge | `EntityAbilityState.cs:44-71`, `Boss.controller` | step the ability from the clip events, as `PlayerSkillWeaponState` does, and set `DoAB` on release. Keep today's stepping for controllers without these clips |
| A2 | A `Hold` ability casts twice, once on entry and once on release, so its telegraph and per-effect cost repeat | `EntityAbilityState.cs:54,62` → `AbilityInstance.CastInstant()` | on release call `ChangeNextState()`, not `HandleInput()` |
| A3 | Ability cooldowns only tick in Idle, Move, Investigate and Ability. They pause during Attack and TakeDamage | `Processing()` callers | tick once per frame from `EntityBrain` |
| A4 | Attack, TakeDamage and Death wait for a clip event with no fallback. One missing event freezes the enemy, and a frozen boss keeps the doors shut | `EntityAttackState`, `EntityTakeDamageState`, `EntityDeathState` | leave after clip length + 0.5 s and log a warning |
| A5 | Attack and Ability always restore `entityData.animationController`, which would undo a phase-specific controller | `EntityAttackState.cs:67`, `EntityAbilityState.cs:79` | restore a new `Entity.BaseController` property |
| A6 | A hit does not interrupt an enemy attack. The owner wants it to (2026-12-22, NOTE-20261222-1) | `EntityAttackState.cs:19-60` | go to TakeDamage on `IsTakeDamage`, and start recovery on interrupt too; the boss follows question 3 in section 6 |
| A7 | An attack started from Move keeps the walking direction, so it can miss the player or go the opposite way (NOTE-20261222-2) | `EntityAttackState.cs:17,32`, `Weapon.cs:63` | face the player before `weaponHolder.Attack()` and before an ability starts, then keep the aim locked |
| A8 | Recovery is a fixed value per weapon, 1 s for 6 of 10 roles, and ignores `AttackSpeed` (NOTE-20261222-4) | `EntityWeaponHolder.cs:20-24` | owner picks: per-role values, a random range, or scaling by `AttackSpeed` |
| A9 | Attack checks distance only, so a ranged enemy would shoot a wall (NOTE-20261222-7) | `EntityBasicState.cs:45-59` | start a ranged attack only when the shot line is clear; needs the wall layer fix, NOTE-20261222-6 |
| A10 | A locked enemy never loses a player who hides behind a wall (NOTE-20261222-8) | `EntityFindTarget.cs:179-192` | about 3 s without sight: unlock and investigate the last seen position; time tuned later |
| A11 | An enemy in range that may not attack yet just stands still (NOTE-20261222-9) | `EntityIdleState.cs:26-32` | strafe or reposition during recovery, move to a clear line when blocked; per role |

Smaller cleanup in the same step: Move uses a hardcoded 10 s that is not reset on enter, and ignores the
`moveDurationTime` it computes (`EntityMoveState.cs:19-32`).

## 4. Boss design

### 4.1 Data: `CombatPattern`

New ScriptableObject, referenced by one optional field on `EntityData`.

```
CombatPattern
  staggerable        bool    false = hits never enter TakeDamage and never push
  approachTimeout    float   pick another attack if this one is not in range in time
  phases[]
    hpThreshold      0-1     phase starts at or below this HP ratio; first phase = 1
    attacks[]
      source         Weapon | Primary | Secondary | Utility | Ultimate
      minRange, maxRange
      weight                 random weight among usable attacks
      recovery               pause after the attack: the player's opening
      maxInARow              prevents repeating one move
    abilities[]              slot + AbilityDefinition, equipped when the phase starts
    statModifiers            StatModifierGroup, for example speed or damage up
    animatorOverride         optional
    summons[]                prefab + EntityData + count, spawned when the phase starts
```

Damage, cooldown and effects stay in `AttackSO` and `AbilityDefinition`. The pattern only decides which
one to use and when. `OnValidate` checks that thresholds descend, the first is 1, ranges are ordered and
every phase has an attack.

### 4.2 `EntityBrain`: choose first, then approach

Today an enemy walks to one fixed distance and then uses the first ability that is ready. A boss needs
the reverse: pick the attack, then walk to the distance that attack needs.

- `EntityBrain` is a new core component on `EnemyPrefab`. It holds the current phase, the chosen attack,
  the pending phase and the last-attack history.
- `EntityFindTarget.MinRange` / `MaxRange` return the chosen attack's range when a pattern exists,
  otherwise the stats as now. Chase, flee, comfort range and Idle then work without changes.
- A usable attack is off cooldown, affordable and below `maxInARow`. If none is usable, the boss holds
  position.
- `EntityBasicState` asks the brain what to do and still performs the transition itself. The brain never
  references a state class, as `engine-code.md` requires.

⚠️ `ChaseToTarget()` only requests a path when the *player* changes grid cell. When the chosen range
changes, the brain must also force a new path, or the boss stands still in front of a still player.

### 4.3 New transition order

| # | Check | Next state |
|---|---|---|
| 1 | `IsDeath` | Death |
| 2 | **a phase change is pending** | **PhaseChange** |
| 3 | `IsTakeDamage` **and staggerable** | TakeDamage |
| 4 | the brain's chosen attack is ready and in range | Attack or Ability |
| 5 | none | move, hold or wander as now |

```mermaid
stateDiagram-v2
    [*] --> Approach
    Approach --> Hold: in range, still recovering
    Hold --> Approach: player moved, or new attack chosen
    Approach --> Strike: chosen attack ready and in range
    Hold --> Strike: chosen attack ready and in range
    Strike --> Hold: clip ended, recovery starts
    Approach --> PhaseChange: HP below next threshold
    Hold --> PhaseChange: HP below next threshold
    PhaseChange --> Approach: roar ended, new phase active
    Approach --> Dead: HP is 0, from any state
    Dead --> [*]
```

`Approach` is Move, `Hold` is Idle, `Strike` is Attack or Ability. Only `PhaseChange` is a new class.

### 4.4 `EntityPhaseChangeState`

On enter: stop, disable the hurtbox with the existing `InvicisibleHurtbox(true)`, play the roar.
On the clip event, or after a timeout: apply modifiers, abilities, controller and summons.
On exit: enable the hurtbox, choose a new attack, go to Move.

Rules:

- An attack in progress always finishes first, so the player can trust its telegraph.
- One large hit that crosses two thresholds enters the deepest phase, once.
- A lethal hit kills at once. Phases are not extra lives.
- A damage-over-time tick ignores the hurtbox, so this state also checks `IsDeath`.
- `EntityBrain.ReloadComponent()` returns to phase 1 and re-enables the hurtbox. It must also be added to
  `CharacterBase.ApplyCharacterData()`, which reloads a fixed list of components.
- A phase controller must be an `AnimatorOverrideController` of `Boss.controller`.

### 4.5 First boss, proposed content

Uses only clips that exist now. All numbers are starting values for playtest.

| Phase | HP | Attacks (weight, range, recovery) | Change on entry |
|---|---|---|---|
| 1 | 100-60% | Slash (70, 0.5-1.6, 1.2 s), Spin (30, 0-2.0, 1.8 s) | none |
| 2 | 60-25% | Slash (45, 0.5-1.6, 1.0 s), Spin (30, 0-2.0, 1.5 s), Ground strike at the player (25, 2-6, 1.5 s) | +10% speed, 2 TrashMelee |
| 3 | 25-0% | Slash (35, 0.5-1.6, 0.8 s), Spin (40, 0-2.0, 1.2 s), Ground strike (25, 2-6, 1.2 s) | +10% speed, +15% damage, no summons |

- **Slash:** existing weapon stage. The hit lands at 0.87 s, already a readable wind-up.
- **Spin:** `Hold` ability, 0.6 s wind-up, area damage around the boss. Uses the Activate / Cast / Do clips.
- **Ground strike:** marker at the player's position, damage after 0.8 s. Punishes staying at range.
- Ability prefabs made for the player hit the Enemy layer. The boss needs variants that hit `Player`.
- The roar has no clip. Use the Activate clip until there is art.

### 4.6 Balance check before tuning

Computed from `BossStats` (level 12) against `design/balance/combat-balance-2026-07-07.md` §7:

| Value | Asset | Target at L12 | Note |
|---|---|---|---|
| HP | 2590 | 1540 | 68% above target |
| Defense | 31 | 20 | with HP, about 1.8× the intended effective HP |
| Damage per slash | 50.8 | 57.2 | close |

At this level the fight would run well over the ~30 s target. Set HP and Defense before judging the
phases, or slow phases will look like a behavior problem.

### 4.7 Room and UI

- **Summons:** emit `ON_SPAWN_EXTRA_ENEMY` with a `RequestSpawnEnemy`. The spawner creates the enemy *and*
  `RoomCell` counts it. Spawning from the pool directly would break the count. Check the prefab before
  emitting: the count rises even when the spawn is refused, which would keep the doors shut.
- **Doors:** they open when the boss and all summons are dead, as the counter already works.
- **Boss HP bar:** add one event, `ON_BOSS_SPAWNED` (payload `ICharacter`), emitted by `SpawnBoss()`. The
  HUD then listens to `IVitalComponent.CurrentStatsChanged`, as it does for the player.

## 5. Implementation steps

Each step can be merged alone and leaves the game playable.

| Step | Work | Size | Done when |
|---|---|---|---|
| 1 | A1-A11 and the Move timer | L | with a clip event removed the enemy recovers and logs a warning; a hit interrupts a small enemy's attack; a RangedCaster that just backed off shoots at the player; a ranged enemy never shoots a wall; apart from A6-A11 every role plays as before |
| 2 | `CombatPattern`, `EntityBrain`, range override, forced repath | M | roles without a pattern are unchanged; a boss with two attacks uses both and respects `maxInARow` |
| 3 | `EntityPhaseChangeState`, stagger and knockback immunity, reset on reuse | M | phases change at 60% and 25%; a hit crossing both enters phase 3 once; a respawned boss starts in phase 1 |
| 4 | Spin and Ground strike assets, player-layer variants, `EntityAbilityHolder` on `EnemyPrefab`, summons | M | both abilities damage the player only; doors open after boss and summons die |
| 5 | Boss HP bar, balance pass, playtest | S-M | fight lasts 28-35 s; a standing player dies in 5-7 hits |

Steps 1 and 2 carry the most risk because every enemy runs that code. Attack selection and phase
selection should be plain C# methods that take the random value as a parameter, so EditMode tests can
cover them.

Documents to update with the code: enemy README and changelog, a boss GDD (8 sections), and an ADR for
`EntityBrain` (0007 is the next free number).

## 6. Decisions for the owner

| # | Question | Recommendation |
|---|---|---|
| 1 | This plan, or the framework in the older report? | This plan for the first boss |
| 2 | May the boss use abilities? The 2026-11-04 rule says enemies do not | Yes, boss only; other roles keep empty bindings |
| 3 | Can the boss be staggered? | No. Recovery time is the player's opening. This also covers the boss knockback immunity left open in BUG-133 |
| 4 | Do summons die with the boss? | No, keep the current door rule. Revisit after playtest |

## 7. Relation to the older report

`boss-architecture-report.md` proposes a separate boss controller, its own state machine and its own
action system outside weapons and abilities. That gives more freedom for unusual mechanics, but the
project would maintain a third way to attack. Two of its assumptions have also changed: enemies now reset
correctly on pool reuse, and `ON_SPAWN_EXTRA_ENEMY` already spawns as well as counts.

Return to it when a boss needs something this plan cannot express, such as several parts with separate HP
or attacks that run at the same time.
