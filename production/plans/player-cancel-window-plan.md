# Player Cancel Window Plan: end attack and ability animations early

> **Status:** steps 1-4 of the decision below are in code, not compiled or played · **Date:** 2026-12-22
>
> **Owner decision 2026-12-22, replaces `cancelDelay` everywhere in this plan:** the window opens on the existing
> clip event `AnimationFinishTrigger`, in attack clips and in the ability `Do` clip (state 3). (1) The flag is
> `PlayerUseWeaponState.isCanCancel`. (2) An attack must have hit first, an ability must have reached `Exit`.
> (3) Dash and move cancel; casting another ability to cancel is not included (question 1 is open). (4) The
> attack rate guard of 3.3 applies. To open a window earlier, move the event in all 8 direction clips.
> **Verified against:** `origin/feature/fix-bug-sprint-25` `35e87c4d`, by reading source, clips and assets.
> Nothing here was compiled or run in Play Mode.
> **Related:** [character GDD](../../design/gdd/character-system.md) ·
> [abilities v2 GDD](../../design/gdd/abilities-v2-system.md) ·
> [attack speed GDD](../../design/gdd/attack-speed-system.md)

## 1. Summary

After an attack or ability has done its work, the player still waits for the rest of the clip. The plan adds a
**cancel window**: from a short time after the hit frame until the clip ends, the player may leave early by
dashing, casting or moving.

- An action can never be cancelled before its hit frame, so a started attack always deals its damage.
- Cancelling does not raise attack rate: the next attack still waits for the original end of the stage.
- Only player states change. Enemies share `Weapon` and `AttackSO` but never read the new fields.

## 2. How it works today

`PlayerUseWeaponState.LogicUpdate()` leaves only on death or on `Status == End`, which the clip event
`AnimationEnd` sets. Dash, move and ability input during that time is ignored, except that an attack click is
buffered for the next combo stage.

Time in seconds from the start of each stage. "Can be saved" assumes the window opens 0.10 s after the hit.

| Class | Stage | Hit | End today | Window opens | Can be saved |
|---|---|---|---|---|---|
| Paladin | 1 | 0.58-0.61 | 0.70 | 0.68-0.70 | 0-0.02 |
| Paladin | 2 | 0.19 | 0.28 | 0.28 | 0 |
| Paladin | 3 | 0.44 | 0.89 | 0.54 | **0.34** |
| Archer | 1 | 0.40 | 0.60 | 0.50 | 0.10 |
| Archer | 2 | 0.73 | 1.15 | 0.83 | **0.32** |
| Archer | 3 | 0.59 | 1.20 | 0.69 | **0.51** |
| Mage | 1 | 0.28 | 0.40 | 0.38 | 0.02 |
| Mage | 2 | 0.68 | 1.10 | 0.78 | **0.32** |
| Mage | 3 | 0.55 | 1.13 | 0.65 | **0.48** |

Abilities: time from the effect (`Do` clip `AnimationOnAction`) to `AnimationEnd`.

| Paladin | s | Archer | s | Mage | s |
|---|---|---|---|---|---|
| Blessed Slash | 0.40 | Piercing Shot | 0.28 | Fireball | 0.37 |
| Consecrate | 0.33 | Volley | 0.39 | Chain Lightning | 0.61 |
| Blessing, Avatar of Light | 0.37 | Hawk Eye | 0.14 | Frost Nova | 0.43 |
| | | Kick-back Trap | 0.13 | Meteor | 0.33 |

The Paladin's first stage gains almost nothing, because its cost is the 0.6 s wind-up, not the recovery. If
that stage feels slow, the clip must be retimed, or wind-up cancel allowed (question 2).

## 3. Rules

### 3.1 When the window is open

| Phase | Attack | Ability |
|---|---|---|
| Before the hit / effect | closed | closed |
| Hit / effect + `cancelDelay` until `AnimationEnd` | **open** | **open** |
| Held ability while the key is down | not applicable | closed: release the key |

`cancelDelay` is authored per action: a new field on `AttackSO` and on `AbilityDefinition`. Default 0.10 s. A
value longer than the clip means the action cannot be cancelled. A field is used instead of the existing
`AnimationFinishTrigger` event because that event is late in many clips: Archer stage 2 fires it at 1.09 s of
1.15 s.

### 3.2 What can cancel, in priority order

| # | Input | Goes to | Condition |
|---|---|---|---|
| 1 | Death | Death | always, as today |
| 2 | Space | Dash | `CanDash` |
| 3 | Ability key 1-4 | Ability | ability gate passes; another ability only, not from inside its own cast |
| 4 | Attack held or buffered | next stage | **not early**: waits for `AnimationEnd`, as today |
| 5 | Move keys | Move | only when attack is neither held nor buffered |

Row 5 needs its condition: without it, holding attack and a move key would drop the combo at every stage.
Equip, Interact and pickup states have no window.

### 3.3 Attack rate guard

Without a guard, tapping a move key after each hit and attacking again would skip every recovery. Archer cycle
time would fall from 2.95 s to 2.02 s, 46 % more attacks per second. So the player's `WeaponHolder` stores
`attackReadyTime`, the original end of the stage, and an attack from Idle or Move waits for it. Cancelling
gives mobility, not damage.

The combo index is kept after a cancel, for as long as `chainWindow` allows (clip length + 0.15 s from the
stage start). Attack → dash → attack then
continues the combo only if the player returns in time. A dash lasts 0.40 s, so at `cancelDelay` 0.10 s only
stage 2 of the Archer and the Mage keeps the combo; every other stage restarts at stage 1.

## 4. Code changes

| Step | File | Change |
|---|---|---|
| 1 | `AttackSO`, `AbilityDefinition` | add `cancelDelay` (default 0.10 s, `Min(0)`) with a tooltip |
| 2 | `PlayerUseWeaponState` | `protected virtual bool IsCancelOpen => false`; in `LogicUpdate()`, after the death check and before the `End` check, run `TryCancel()` when open. Store the time of the hit event |
| 3 | `PlayerAttackState` | override `IsCancelOpen`; reset the hit time on every stage, including chained ones |
| 4 | `PlayerSkillWeaponState` | override `IsCancelOpen`: only when `CurrentAbilityState == Exit`, so effect and cooldown have already happened |
| 5 | `WeaponHolder` (player only) | `attackReadyTime`, checked where Idle / Move start an attack |
| 6 | `PlayerInputHandler` | dash press buffer (about 0.15 s, a serialized field) so a press just before the window opens is not lost; the flag lives 0.10 s today |
| 7 | `Player` animation event relays | ignore `AnimationEnd` and `AnimationFinishTrigger` in the frame of a state change (see 5, first row) |

Do first: **NOTE-20261113-7**. The ability key handler swaps the animator controller in any state, even when the
press does nothing. Ability cancel (row 3) must reject or buffer the press *before* that swap. Dash and move
cancel do not depend on it.

`cancelDelay` must be divided by the attack speed multiplier once that system exists, like the rest of the clip.

## 5. Risks

| Risk | Handling |
|---|---|
| The old clip fires `AnimationEnd` in the same frame as the cancel. The new state receives it, and a dash would end at once | step 7. `AnimationStart` must still pass: the ability state relies on it at time 0 |
| The hit frame is skipped and the damage lost | the window opens only after `AnimationOnAction` has run |
| Escape becomes too easy and enemies stop being a threat | tune `cancelDelay` per stage; long values on finishers keep the commitment |
| A held attack key plus move cancels by accident | row 5 condition in 3.2 |

## 6. Questions for the owner

| # | Question | Recommendation |
|---|---|---|
| 1 | GDD rule **AB-G7** says an ability starts only from Idle or Move. Allow it from the cancel window too? | Yes, and update AB-G7 through `/daily-review` |
| 2 | May dash also cancel the **wind-up**, before the hit? The attack would then deal no damage. The Archer / Mage GDD already allows it for most abilities before cost is paid | Not in the first version. Try it later on Paladin stage 1 |
| 3 | Should a queued attack also start early? The combo gets faster and damage per second rises | No. Use attack speed for that |
| 4 | Keep the combo after a dash? | Yes, within `chainWindow` as today. If more stages should keep it, pause that timer during the dash |

## 7. Order of work

1. Steps 1-3, 5 and 7, with dash and move cancel for attacks only. Playtest the feel on all three classes.
2. Step 6, if presses still feel lost.
3. Step 4, dash and move cancel for abilities.
4. NOTE-20261113-7, then ability cancel (after question 1).

## 8. Acceptance checks

| # | Check |
|---|---|
| 1 | Dash pressed after the window opens leaves the attack within one frame; pressed before the hit, it does not |
| 2 | Every cancelled attack has dealt its damage exactly once |
| 3 | Tapping move between attacks does not raise attacks per second above holding attack |
| 4 | Holding attack and a move key together still plays the full combo |
| 5 | A dash started by cancel lasts its full 0.40 s, also when the cancel lands on the last frame of the clip |
| 6 | Cancelling an ability keeps its effect and its cooldown |
| 7 | Enemy attacks have the same timing as before |
