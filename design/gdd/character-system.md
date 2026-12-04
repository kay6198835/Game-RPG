---
status: reverse-documented
source: Assets/Script/Character/
date: 2026-05-19
verified-by: Kiet
---

# Character System Design

> 📜 Change log: [changelog/character-system.CHANGELOG.md](changelog/character-system.CHANGELOG.md)

> **⚠️ Partially superseded 2026-09-11 — the health/stat model below predates the Sprint 12 refactor.**
>
> This GDD describes damage landing on a single health field. Since `9b8d40f` / `f3f5f08`, both
> the player and the enemy split that into three components:
>
> | Concern | Player | Enemy |
> |---|---|---|
> | **Max** stat values (the profile) | `StatHandler : IPlayerStatService` | `EntityStatsHandler` |
> | **Current** values (runtime dictionary) | `VitalStatsComponent : IVitalComponent` | `EntityVitalStats` |
> | Damage entry point | `NegativeReciver`, `ResourceReceiver` | `EntityNegativeReciver` |
>
> Also changed and not reflected below:
> - `INegativeReceiver.TakeDamage` takes a **`float`**, not an `int`.
> - Mitigation is real now: `EntityNegativeReciver.DamageCalculate()` subtracts
>   `StatType.Defense` and clamps at 0. Any damage formula in this document that omits Defense
>   is out of date.
> - The player state machine gained `PlayerResourceReceiverState` (item pickup); `Player.Awake()`
>   now constructs **nine** states.
> - `PlayerData.currentHealth` is still never written and `Reborn()` still has no caller (Bug #6),
>   so this document's death/restart flow remains **[PLANNED]**, not `[IMPLEMENTED]`.
>
> The player-fantasy, input and state-machine sections below are unaffected and still accurate.


> **Note**: Reverse-engineered from existing implementation. Captures current behaviour
> and clarified design intent. Sections marked **[GAP]** describe intended design not yet
> implemented. Sections marked **[BUG]** identify known defects.

**Status**: In Design (implementation-status claims corrected 2026-08-20)

> **Audit note (2026-08-20).** Design intent below is unchanged. Only *descriptive* claims —
> class names, API names, and `[BUG]` markers — were corrected against source. Where a
> `[BUG]` has been fixed it is marked ✅ and kept for history, because other documents still
> cite several of them as open.

---

## Overview

The character system defines movement, combat, and AI behaviour for all living entities in
the dungeon. Two subsystems share the same hierarchical state machine pattern: **Player**
(human-controlled) and **Entity** (AI-controlled enemies). Both use a Core component hub
architecture, ScriptableObject-driven stats, and animation-event-driven combat transitions.

All damage, death, and health changes flow through the `INegativeReceiver` interface.
No MonoBehaviour may directly mutate another entity's health field.

---

## Player Fantasy

The player feels agile and in control — crisp directional movement, weapon attacks that
commit on animation, and skills with distinct charge windows. Combat rewards positioning
and timing, not button mashing: a well-timed dodge or skill cast beats spamming attacks.

Enemies feel dangerous and reactive. They patrol, detect the player, and close the distance
relentlessly. Standing still is punished; fighting multiple enemies at once is risky.
Every enemy encounter should feel like a small puzzle: when to attack, when to dodge,
when to use a skill.

---

## Detailed Rules

### Player States

| State | Entry Condition | Exit Condition | Movement |
|-------|----------------|----------------|----------|
| **Idle** | Default; MoveVector = 0 | MoveVector ≠ 0 | velocity = 0 (deceleration to stop — see Formulas) |
| **Move** | MoveVector ≠ 0 | MoveVector = 0 | velocity = MoveVector × speed |
| **Attack** | LMB + weapon equipped + `CanAttack` passes | `animationFinished` event | frozen (velocity = 0) |
| **Skill** | E or RMB + `CanUseAbility` | `animationFinished` event | frozen (velocity = 0) |
| **TakeDamage** | `INegativeReceiver.TakeDamage()` called | `animationFinished` event | frozen; hurt-animation facing set toward the attacker; pushed away by the hurtbox knockback (see Damage Rule › Knockback) |
| **EquipUnequip** | F key + weapon nearby | `animationFinished` event | frozen |
| **Interact** | G key + interactable nearby | `animationFinished` event | frozen |
| **Dash** | Space (`IsDash`) and `PlayerMovement.CanDash`: no movement lock (Stun), MoveSpeed > 0 (Root), dash cooldown elapsed | Dash clip `AnimationEnd` only → Idle (no input) or Move | direction = move input, else toward the mouse; velocity `MoveSpeed × DASH_POWER` from `AnimationOnAction` to `AnimationOffAction`; hurtbox off in that window |
| **Death** | `IsDeath` (sticky) | — | frozen |

**Transition priority (highest wins when multiple conditions are true):**
`Death > Dash > TakeDamage > EquipUnequip > Interact > Attack > Skill > Move > Idle`

### Dash (DEC-008, DEC-013 — added 2026-12-03)

- One Space press = one dash. `PlayerDashState` ignores input while it runs (`LogicUpdate()` is empty) and
  leaves **only** on the clip's `AnimationEnd` event. Every Dash clip must carry `AnimationOnAction`,
  `AnimationOffAction` and `AnimationEnd`; a Dash clip or override without them is a content bug (owner
  2026-12-03: no max-duration fallback).
- Death is checked before Dash in `PlayerBasicState`, but the dash itself does not check `IsDeath`: a lethal hit
  mid-dash is applied when the dash ends, at most ≈ 0.4 s later (R1, accepted risk).
- Root (MoveSpeed 0) and Stun (any `IMovement.Lock`) block the dash input (DEC-013 b / c). **Both dash entry
  points** in `PlayerBasicState` must test `PlayerMovement.CanDash`: the first branch (`:37`, `3cbb1ebb`) and the
  second `else if (IsDash)` branch at the end of the input chain (`:78`, kept under DEC-008 R3, amended
  2026-12-04). *Code today: `:78` has no `CanDash` test, so the rules have no effect in play — BUG-139 (S2).*
- **Stun (DEC-014, 2026-12-04):** no ability authors a Stun and nothing calls `IMovement.Lock()` yet, so the Stun
  half of DEC-013 (c) is not applicable until the first Stun ability exists; that ability brings the producer.
- A dash cooldown (`DASH_COOLDOWN`) starts when the dash is entered (DEC-013 a).
- `Exit()` re-enables the hurtbox and stops the body.

**Attack gate:** `PlayerBasicState` checks `inputHandler.IsAttack && weaponHolder.Weapon != null && weaponHolder.CanAttack()` each frame (`PlayerBasicState.cs:43-49`). Corrected 2026-08-20 — `CheckCanAttack()` no longer exists. The current weapon API is `CanAttack()` / `CanChain()` / `OnAttackEnter(Player)` / `OnActivate()` / `OnDeactivate()`; cooldown and stage selection live in `Weapon.OnAttackEnter()`.

**Skill lifecycle** (driven by `AbilityHolder` each frame):
```
Enter(player) → Activate() → Cast() [held] → Do() [released or DoNonCast type] → Exit()
```
- `DoNonCast` skills skip the Cast phase and execute immediately
- `Cast` skills wait for the button release before triggering `Do()`
- Cooldown reset occurs in the skill's own `Exit()` implementation

### Enemy (Entity) States

| State | Entry Condition | Exit Condition | Movement |
|-------|----------------|----------------|----------|
| **Idle** | Default; timer expires or enters first | Target detected OR `idleDurationTime` elapsed | random 45° wander |
| **Move** | From Idle; target detected or wander timer | `moveDurationTime` elapsed (no target) OR attack range reached | towards target or random |
| **Attack** | Within `rangeCheckAttack` + `CanAttack` passes | `animationFinished` event | frozen |
| **TakeDamage** | `INegativeReceiver.TakeDamage()` called, health > 0 | `animationFinished` event | frozen; hurt-animation facing set toward the attacker; pushed away by the hurtbox knockback unless a boss (see Damage Rule › Knockback) |
| **Death** | health ≤ 0 **[BUG — unreachable; see Edge Cases]** | despawn | frozen |

**Target detection [BUG — disabled]:** the design is that `EntityInput.Update()` resolves a target within `rangeCheckFieldOfView` every frame. In source, the call is commented out — `EntityInput.cs:67` reads `//GetTargetInRange();`, and that method is the only writer of `targetTransform`. `TargetTransform` is therefore permanently `null`: enemies never detect the player, `EntityMoveState` always takes the no-target branch, and `EntityAttackState.cs:24` would NullRef if reached. Restore it **with** a null guard and `OverlapCircleNonAlloc` (TD-037 / TD-005).

**Obstacle avoidance:** When moving without a target and a wall is detected via raycast,
the entity turns 90° left or right plus a random bonus angle (45–90°) and continues.

**Chase range [GAP]:** `EntityData.rangeCheckChase` still does not exist. Corrected
2026-08-20: after the `EntityMoveState` rewrite the literal `10` at line 27 is a **no-target
timeout in seconds**, not a chase distance — so there are now two gaps, a magic timer and a
missing chase-range field (TD-019).

### Damage Rule

```
INegativeReceiver.TakeDamage(int amountDamage, Vector2 attackPosition)
```

- Called by weapons (`Weapon.OnActivate()`) and projectiles (`Projectile.CheckCollisions()`)
- **Implementors, corrected 2026-08-20** — the design is one implementer per character. Source has:
  - Player: `NegativeReciver` (a `CoreComponent<Core>`, *not* `Core` itself) — implemented, emits `ON_PLAYER_DEATH`
  - Enemy: **two** implementers, which is the defect. `EntityCore.TakeDamage()` throws `NotImplementedException` (BUG-042), while `EntityNegativeReciver.TakeDamage()` decrements its own `currentHealth`, resolves `PlayerInputHandler` off an `EntityCore` (→ NRE) and emits `ON_PLAYER_DEATH` on an *enemy* death (BUG-053)
  - Target shape per story S10-01: `EntityCore` is the sole implementer, health routed through `EntityStatsSO`, `EntityNegativeReciver.cs` deleted
- `attackPosition` is used only for direction — the knockback push and the hurt-animation facing (see below) — it does not affect damage amount
- After health reaches 0, further `TakeDamage` calls are no-ops

### Knockback (owner, 2026-12-02 — daily-review A20261201-6)

- **Owner:** the shared hurtbox, `NegativeReceiverBase.OnDamaged` (the side-effect hook that runs after HP was
  reduced). One rule for the player and for enemies; a subclass may add side effects but must not drop the push.
- **Push direction:** `victim position − attacker position`, normalized — the victim is pushed **away** from the
  attack position.
- **Hurt animation facing:** the TakeDamage animation **faces the attacker** (`attacker position − victim
  position`). This is a **separate vector** from the push: the character looks at the hit's source while it
  slides away from it. The two must not share one field.
- **Strength:** a tuning knob, default **0.3 units over 0.1 s** (see Tuning Knobs).
- **Bosses are not pushed** (they still play the hurt reaction).
- **No push on a lethal hit:** the hit that brings HP to 0 goes to death with no knockback.
- **Code status (2026-12-03):** wiring fixed in `f03a5d09` (`MovementBase` implements `IMovement`; the entity
  override calls the base) — QA-ENT-11 sees the enemy move 0.08 u. The strength (0.3 u) and boss immunity are
  set in the stat balance pass (owner Q7, 2026-12-03); BUG-133 stays open until then.
- **Code status (2026-12-02, superseded):** BUG-133 open — the push is not effective yet. `NegativeReceiverBase.OnDamaged`
  calls `IMovement.ApplyKnockback(direction, TAKE_DAMAGE_FLAG_DURATION)` with a unit vector (≈ 0.1 u, no
  strength knob); `EntityNegativeReciver.OnDamaged` overrides it without calling the base (enemies are not
  pushed); a lethal hit already returns before `OnDamaged`. The facing / push split is not in code:
  `CharacterInputBase` keeps one `hitDirectionVector`.

---

## Formulas

```
# Movement
playerVelocity  = MoveVector.normalized × movementVelocities
                  [GAP: smooth decel target — velocity decays to 0 over ~0.1s on release]
                  [CURRENT: instant stop — rb.velocity = Vector2.zero]

# Entity stats (base + modifier architecture)
entityHealth    = baseHealth + modifiersHealth
entityVelocity  = baseVelocities + modifiersVelocities
entityArmor     = baseArmor + modifiersArmor           [defined, NOT applied in damage calc]

# Damage
finalDamage     = rawDamage                            [CURRENT — no armor reduction]
                  [PLANNED: finalDamage = rawDamage - target.entityArmor]

# Dash (DEC-008)
dashVelocity    = dashDir.normalized × MoveSpeed × DASH_POWER        (DASH_POWER = 2.5)
dashDistance    ≈ MoveSpeed × DASH_POWER × window                   (window = OnAction..OffAction ≈ 0.167 s)
                  e.g. MoveSpeed 3.2 → ≈ 1.33 u; Slow / Haste scale the distance; Root (MoveSpeed 0) blocks the dash
nextDashTime    = dashEnterTime + DASH_COOLDOWN                      (DEC-013 a)

# Hurt-animation facing (faces the attacker)
hurtFacingDir   = Atan2((attackPos - victimPos).x, (attackPos - victimPos).y)
                  → converted to degrees → quantized to 8 directions (45° bins, 0=NE…7=N)

# Knockback push (away from the attacker) — separate vector from hurtFacingDir
pushDir         = normalize(victimPos - attackPos)
pushDisplacement = pushDir × knockbackDistance        over knockbackDuration
                  default knockbackDistance = 0.3 u, knockbackDuration = 0.1 s
                  → push speed = 0.3 / 0.1 = 3 u/s for 0.1 s
pushDisplacement = 0  when the victim is a boss, or when the hit is lethal
                  [CURRENT: unit vector over TAKE_DAMAGE_FLAG_DURATION ≈ 0.1 u; enemies not pushed — BUG-133]
```

---

## Edge Cases

| Scenario | Current Behaviour | Correct Behaviour |
|----------|------------------|-------------------|
| Enemy loses target mid-chase | ✅ **RESOLVED** — `EntityMoveState.LogicUpdate()` now opens with `if (!entityInput.TargetTransform)` and falls back to a 10s timeout → `IdleState` (`EntityMoveState.cs:24-33`) | Guard at top of `LogicUpdate()` — done |
| Player health ≤ 0 | **[PARTIAL]** `NegativeReciver.TakeDamage()` guards at zero and emits `ON_PLAYER_DEATH` (the event now exists in `EventID`). Still missing: it writes its own `currentHealth`, never `PlayerData.currentHealth`; `PlayerDeathState.LogicUpdate()` is commented out and the state is never constructed in `Player.Awake()` (BUG-044); no `GameManager` exists, so `PlayerData.Reborn()` has no caller | Write through to `PlayerData`; construct and restore `PlayerDeathState`; add a `GameManager` that calls `Reborn()` and reloads `StartScene` |
| Entity health ≤ 0 | ✅ **RESOLVED (re-synced 2026-10-09)** — damage now routes `EntityNegativeReciver` → `EntityVitalStats` (one current-HP store, BUG-053 FIXED), and `EntityBasicState` reads it. *Was:* ✅ transition implemented (`EntityBasicState.cs:30-34`) but **unreachable**: it reads `entity.Data.StatsSO.Health`, which nothing decrements. Damage lands on `EntityNegativeReciver.currentHealth` instead — two disconnected stores, so enemies cannot die (TD-036) | One health store, owned by `EntityStatsSO` and written through the Core hub |
| `EntityDeathState` called | ✅ **RESOLVED (re-synced 2026-12-04, `071a405f`)** — `EntityDeathState : EntityState`, constructed in `Entity.LoadState()`; emits `ON_ENEMY_DEATH` **once**, on the death clip's `OnActivate` (`AnimationOnAction`), then clears `Status`; no `StopMove` in `Enter()` (the previous state's exit stops the body). `PlayerDeathState : PlayerState` likewise emits `ON_PLAYER_DEATH` once on `AnimationOnAction` (BUG-086 / BUG-122 FIXED (STATIC)). *Was:* extends `EntityBasicState`, emits on `EndRangeTrigger` | — |
| `EntityStatsSO.ModifiersAmor` read | ✅ **RESOLVED (re-synced 2026-10-09)** — `EntityStatsSO.cs` was deleted (`b0512f4`); entities use `EnemyStatSO : BaseStatsSO` (NEW-2 FIXED). *Was:* **[BUG — still open, 12 weeks]** getter is `get => ModifiersAmor;` and the setter also reads and writes itself → `StackOverflowException`, which is uncatchable and kills the Editor rather than logging. Latent only because armour is not applied in the damage formula yet (`EntityStatsSO.cs:45-56`, TD-011) | Fix getter/setter to use the lowercase `modifiersAmor` field |
| Skill used without weapon | `AbilityHolder` may invoke skill while `WeaponHolder.Weapon == null` — unchecked | `PlayerBasicState` should gate skill check on `WeaponHolder.Weapon != null` |
| Enemy attack at edge of chase range | Possible: entity attacks at range 10f then exits attack but re-enters immediately | `rangeCheckAttack` must be ≤ chase range; gate checked each frame |
| Knockback on a lethal hit | No push: `TakeDamage` returns before `OnDamaged` when the hit is lethal | No push; the character goes to its death state (A20261201-6) |
| Knockback on an enemy / a boss | **[BUG-133]** `EntityNegativeReciver.OnDamaged` overrides the base without calling it — no enemy is pushed | Every non-boss enemy is pushed like the player; a boss is never pushed (A20261201-6) |
| Dash clip never fires `AnimationEnd` | Player stays in `PlayerDashState` | Content bug in the clip / override — no code fallback (owner 2026-12-03) |
| Lethal hit mid-dash | Death applied when the dash ends (≤ 0.4 s) | Accepted (R1, DEC-008) |
| Space while rooted (MoveSpeed 0) or stunned (movement lock) | No dash (`CanDash` false) | Same (DEC-013) |
| Space mashed | One dash per press; a new dash only after `DASH_COOLDOWN` | Same (DEC-013); QA-PLY-07 |
| Slow / Haste during a dash | Distance scales with MoveSpeed | Same (dash uses the live MoveSpeed) |
| Attack position equals the victim position (zero vector) | `normalized` of a zero vector is zero — no push, facing unchanged | No push and keep the previous facing; never divide by zero |
| `AnimationPlayerController.OnEnable` | ✅ **RESOLVED** — line 21 registers `EndAnimation`, mirrored at line 29 (Bug #9) | — |

---

## Dependencies

| System | Role | Direction |
|--------|------|-----------|
| **Weapons** (`Assets/Script/Weapons/`) | `WeaponHolder.Attack()` → `Weapon.OnAttackEnter()` on state entry; `WeaponHolder.MakeDamage()` → `Weapon.OnActivate()` on the animation hit frame | Character → Weapons |
| **Skill/Ability** (`Assets/Script/System/Skill_Ability/`) | `ActivateSkill` SO provides ability lifecycle; `AbilityHolder` drives it | Character → Skills |
| **Event Manager** (`EventManager.cs`) | Corrected 2026-08-20 — `ON_PLAYER_DEATH` and `ON_ENEMY_DEATH` **now exist** (the enum has 24 values at `sprint-17` `cdf68555`; *was:* "20 values"). Only `ON_PLAYER_TAKE_DAMAGE` is still absent, and `.claude/rules/ui-code.md` tells the health bar to bind to it | Character → EventManager |
| **Animation** (`AnimationEventManager.cs`) | `AnimationTrigger` fires weapon/skill; `AnimationFinished` exits states | Character → Animation |
| **Input** (`PlayerInputHandle.cs`, class `PlayerInputHandler`) | Provides `MoveVector`, `DirectionMouse`, `IsAttack`, `IsSkill`, `IsTakeDamage`, plus `BufferIsAttack` for combo buffering; also implements `IAimProvider` so weapons read aim direction through the interface rather than the concrete type | Input → Character |
| **Map** (`RoomController`) | Enemies must be registered with `RoomController` for room-clear tracking | Character → Map |

---

## Tuning Knobs

All values live in ScriptableObject assets — never hardcode in state classes.

| Parameter | SO Asset | Field | Default | Effect |
|-----------|----------|-------|---------|--------|
| Player max health | `PlayerData` | `maxHealth` | 100 | Total health pool |
| Player move speed | `PlayerData` | `movementVelocities` | 10f | Units/frame at full input |
| Enemy health | `EntityStatsSO` | `baseHealth` | varies | Total health before modifiers |
| Enemy base speed | `EntityStatsSO` | `baseVelocities` | 10f | Movement speed |
| Enemy armor | `EntityStatsSO` | `baseArmor` | 0 | Damage reduction **[PLANNED]** |
| Enemy FOV range | `EntityData` | `rangeCheckFieldOfView` | varies | Player detection radius |
| Enemy attack range | `EntityData` | `rangeCheckAttack` | varies | Attack trigger radius |
| Enemy idle duration | `EntityData` | `idleDurationTime` | varies | Seconds before wandering |
| Enemy move duration | `EntityData` | `moveDurationTime` | varies | Seconds before idle |
| Enemy chase range | `EntityData` | `rangeCheckChase` **[GAP — field still missing]** | — | Max pursuit distance. Note: the literal `10` at `EntityMoveState.cs:27` is a no-target **timeout in seconds** after the rewrite, not a chase range (TD-019) |
| Ability cooldown | per `ActivateSkill` SO | per-skill field | varies | Set in `Exit()` phase |
| Dash power | `GameConstants.SettingStats.DASH_POWER` **[CONSTANT — moves to an SO after the balance pass A2]** | — | 2.5 | Dash speed = MoveSpeed × this |
| Dash cooldown | `GameConstants.SettingStats.DASH_COOLDOWN` **[CONSTANT — value set in the balance pass]** | — | 0.5 s (placeholder) | Minimum time between two dash starts (DEC-013) |
| Hit knockback distance | **[PLANNED — field not in code, BUG-133]** | `knockbackDistance` | 0.3 u (feel knob; try 0.2–0.5) | Distance a non-lethal hit pushes the player or a non-boss enemy away from the attacker (A20261201-6) |
| Hit knockback duration | **[PLANNED]** today `GameConstants.SettingStats.TAKE_DAMAGE_FLAG_DURATION` | `knockbackDuration` | 0.1 s (feel knob) | Time over which the push distance is covered |
| Knockback immunity | **[PLANNED]** | per character (bosses) | bosses = immune | A boss plays the hurt reaction but is not pushed |

---

## Acceptance Criteria

### Player Movement
- [ ] Player moves in 8 directions at `PlayerData.movementVelocities` speed
- [ ] Releasing WASD decelerates player to a stop over ~0.1s (not instant)
- [ ] Direction-facing updates from mouse position for attack/skill aiming

### Player Dash
- [x] One Space press = one dash of ≈ MoveSpeed × 2.5 × 0.167 s (≈ 1.33 u at MoveSpeed 3.2), exit ≤ 0.6 s after the press, never stuck (QA-PLY-06, run `20261203-1200`, all classes)
- [ ] Mashing Space: dash starts are at least `DASH_COOLDOWN` apart (QA-PLY-07)
- [ ] No dash while stunned or rooted (QA-PLY-10)
- [ ] A lethal hit mid-dash ends in death within 0.4 s (QA-PLY-09, R1)

### Player Combat
- [ ] LMB with weapon equipped triggers Attack state; movement freezes
- [ ] Damage applies to enemy via `INegativeReceiver.TakeDamage()` on animation trigger
- [ ] Player returns to Idle/Move on `animationFinished`

### Player Skills
- [ ] E/RMB triggers Skill state; `AbilityHolder` drives Start → Cast → Do → Exit
- [ ] `DoNonCast` skills execute immediately without Cast phase
- [ ] Cooldown defined in skill SO prevents immediate re-use after `Exit()`

### Player Damage & Death
- [ ] `INegativeReceiver.TakeDamage()` decrements `PlayerData.currentHealth`
- [ ] On a non-lethal hit the TakeDamage animation **faces the attacker** (8-direction bin of `attacker − player`)
- [ ] On a non-lethal hit the player is pushed **away** from the attacker by 0.3 u (± 0.05 u) over 0.1 s — **currently false** (BUG-133)
- [ ] On a lethal hit the player is not pushed
- [ ] `currentHealth ≤ 0` emits `ON_PLAYER_DEATH`; scene reloads to StartScene

### Enemy AI
- [ ] Enemy detects player within `rangeCheckFieldOfView` and pursues — **blocked**: `GetTargetInRange()` is commented out (TD-037)
- [ ] Enemy loses target and transitions to Idle after `moveDurationTime`
- [ ] Enemy attacks when within `rangeCheckAttack`; player health decrements
- [ ] Enemy avoids walls during random wander
- [x] Enemy null-dereference on target loss is resolved (no NullRef in console) — done

### Enemy Damage & Death
- [ ] `INegativeReceiver.TakeDamage()` decrements entity health via `EntityStatsSO.ModifiersHealth` — **currently false**: damage goes to `EntityNegativeReciver.currentHealth` instead (TD-036)
- [ ] TakeDamage state plays the stun / hurt animation facing the attacker
- [ ] A non-boss enemy hit (non-lethal) is pushed away from the attacker by 0.3 u (± 0.05 u) over 0.1 s — **currently false** (BUG-133: the entity override skips the push)
- [ ] A boss hit is not pushed; a lethal hit pushes no enemy
- [ ] `health ≤ 0` transitions to `EntityDeathState`; entity despawns
- [x] `EntityDeathState` extends `EntityState` (not MonoBehaviour) — done
