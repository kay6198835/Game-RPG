---
status: reverse-documented
source: Assets/Script/System/Abilities/, Assets/Script/Character/Base/AbilityHolderBase.cs, Assets/SO/Skill/
date: 2026-11-13
verified-by: pending owner review
---

# Abilities v2 System Design

> 📜 Change log: [changelog/abilities-v2-system.CHANGELOG.md](changelog/abilities-v2-system.CHANGELOG.md)

> **Status**: Reverse-documented from code — **reviewed by the owner 2026-11-13** (16 questions decided; 3 parked: OQ-4 pending, OQ-9 and OQ-12 deferred; 8 decisions not in code yet — see Rule index) · `[IMPLEMENTED]` unless a rule says otherwise
> **Last Verified**: 2026-11-13, `origin/sprint-22` `a8725a77` · Evidence tier: **STATIC** (code and asset YAML read; nothing was run in Play Mode)
> **Supersedes**: [`skill-ability-system.md`](skill-ability-system.md) (Abilities v1, deleted 2026-11-04 in `6094aa10`)
> **Related**: [`class-abilities-archer-mage.md`](class-abilities-archer-mage.md) (intended Archer / Mage kits, design-first), `docs/systems/abilities/README.md`, ADR-0005, `.claude/rules/weapon-skill-code.md`

## How to read this document

This GDD is the source QA writes test cases from. Every rule carries one tag:

| Tag | Meaning | What QA does with it |
|---|---|---|
| **CONFIRMED** | The owner has decided it. The bug file or ADR that records the decision is cited | Test against it. A deviation is a defect |
| **AS-BUILT** | The code does this today. Nobody has confirmed it is the intended design | Test against it as a regression baseline. A deviation is a change, not automatically a defect |
| **OPEN** | The code is unclear, or code and assets disagree. The owner must decide | Do not write a pass / fail case. See [Open Questions](#open-questions) |

A CONFIRMED rule marked `[PLANNED]` is a decision the code does not follow yet: the rule text states
the design first and the current behaviour second. QA tests the design and reports the gap once
(Acceptance Criteria, section F).

Line numbers refer to `origin/sprint-22` `a8725a77`. Identifiers are spelled exactly as in code,
including intentional typos (`Obstracles`, `Paladin Spawn Consecrat Effect`, `DespawnOneselfAffterDuration`).

---

## Overview

Abilities v2 is the only ability framework in the game (**AB-D1**). An ability is a data asset
(`AbilityDefinition`) that lists an activation type, a cooldown, resource costs, conditions and an
ordered list of effect assets. The player owns up to four abilities, one per slot (Primary,
Secondary, Utility, Ultimate — keys `1` / `2` / `3` / `4`); an enemy or a boss has no slots and
owns any number. Each owned ability runs
as an `AbilityInstance`, which walks four phases per cast — **Start → Cast → Do → Exit** — pays
costs, lets every effect prepare (`TryCast`), applies every effect (`Apply`) and starts the
cooldown. Effects either change stats on a character or spawn a pooled world object (a projectile
or a summon) that reports its hits back to the effect. The same assets and the same runtime serve
the player, enemies and bosses; only the driver that steps the phases differs (animation events for
the player and a boss, frame updates for an enemy).

## Player Fantasy

*"My four keys are my class."* The basic attack is the rhythm of a fight; abilities are the
punctuation — a slash that travels, a rune that warns and then strikes, a short window where I hit
much harder. An ability costs something (Mana, sometimes HP), commits me to an animation in which I
cannot move, and then is gone for a cooldown, so pressing it at the wrong moment is a real mistake
and pressing it at the right one is the highlight of the room. Held abilities are meant to reward
patience: keep the key down to channel or charge, let go to release.

`[PLANNED]` The charge half of that fantasy is not delivered today (**AB-H5**), and three of the
four Paladin cooldowns are placeholder values (**OQ-11**).

---

## Detailed Rules

### 1. Data model

| ID | Tag | Rule |
|---|---|---|
| **AB-D1** | CONFIRMED | Abilities v2 (`Assets/Script/System/Abilities/`) is the only ability path for player and enemy. Abilities v1 (`ActivateSkill`) was deleted at owner request on 2026-11-04 (`6094aa10`; `docs/systems/abilities/README.md` › "v1 (legacy)") |
| **AB-D2** | AS-BUILT | An `AbilityDefinition` holds: `Id` (GUID, generated once), `DisplayName`, `Icon`, `ActivationType`, `Cooldown` (seconds, default 1), `Costs` (list of `StatCost { value, statType }`), `MaxHoldTime` (seconds, default 0), `Conditions`, `Effects` (ordered), `AnimatorOverride` (`AbilityDefinition.cs:14-36`) |
| **AB-D3** | CONFIRMED | Abilities are authored on the character's data asset, never on the weapon and never on the holder component: `AbilityBindings` on `PlayerData` / `EntityData`, `Summon` and `Skills` on `BossData` (AB-N9). Each holder reads its own in `EquipAbilities()`, called by `SetAbility()` (ADR-0005 Amendments 3 and 4; `AbilityHolderBase.cs:66`, `:80-85`) |
| **AB-D4** | CONFIRMED | **`AbilitySlot` belongs to the player only:** a slot is a key and a hotbar box (owner decision 2026-12-29). The player has at most one ability per slot (`Primary`, `Secondary`, `Utility`, `Ultimate`). A binding with no ability is skipped. Two bindings for the same slot: the later one in the list wins (`AbilityHolder.cs:14-35`). Never add a slot value for an enemy or a boss: they own a list of any length (AB-N3, AB-N9) |
| **AB-D5** | CONFIRMED | `SetAbility()` discards every instance and builds new ones. It runs from `CharacterBase.ApplyCharacterData()` (`CharacterBase.cs:23`), so a class pick at the Champion pedestal and every enemy spawn start with all cooldowns at 0. Accepted as intended (owner decision 2026-11-13, OQ-16) |
| **AB-D6** | OPEN | *Deferred by the owner 2026-11-13: `Passive` is meant to be the innate-effect type, its design is not decided in this phase (OQ-12).* `AbilityActivationType` declares `Passive`, but no code gives it a behaviour. The player input treats every type other than `Active` as a held ability (`PlayerInputHandle.cs:284`); `AbilityInstance.CastInstant()` treats it as non-`Hold` (`AbilityInstance.cs:52`). No asset uses it. → **OQ-12** |
| **AB-D7** | AS-BUILT | `Conditions` (ability level) and `SubConditions` (effect level) are evaluated, but no concrete `AbilityConditionDefinition` class exists (`System/Abilities/Conditions/` is gone) and every live asset has both lists empty. Today conditions always pass |

### 2. Activation gate (the key press)

| ID | Tag | Rule |
|---|---|---|
| **AB-G1** | AS-BUILT | A press on a slot key asks `AbilityHolder.TryDoAbility(slot)`. It succeeds only when **all** hold: the slot has an ability, its `CooldownRemaining` is 0, and `AbilityDefinition.TryStart()` passes (`AbilityHolder.cs:45-48`, `AbilityHolderBase.cs:138-146`, `AbilityInstance.cs:91-98`) |
| **AB-G2** | CONFIRMED | `TryStart()` is the single ability-level gate: every condition must be met **and** every entry of `Costs` must be affordable. It is generic over the cost stat (HP and Mana alike) (BUG-076, fixed by `2a83469`; `AbilityDefinition.cs:50-67`) |
| **AB-G3** | AS-BUILT | "Affordable" means `cost.value <= current value`. A cost exactly equal to the current value passes (`AbilityDefinition.cs:64` refuses only on `cost.value > current`) |
| **AB-G4** | AS-BUILT | A refused press does nothing the player can observe: no resource is spent, no cooldown starts, no ability phase begins, the animator controller is not changed, and no feedback is shown or played |
| **AB-G5** | AS-BUILT | A press is ignored while the player is already in the ability state (`PlayerInputHandle.cs:279`). There is no input buffer for abilities |
| **AB-G6** | AS-BUILT | The gate is evaluated at the moment of the key press, but the cast begins only when `PlayerBasicState` (Idle or Move) next reads the `IsSkill` flag. That read has the lowest input priority: equip / unequip, interact, pick up and attack are checked first (`PlayerBasicState.cs:38-72`). For an `Active` ability the flag lives for about one frame (`PlayerInputHandle.cs:284-288`), so an accepted press made while the player is in any other state (attacking, taking damage, …) is dropped without a cast, a cost or a cooldown. For a held ability the flag lasts while the key is down, so the cast begins when the player returns to Idle / Move |
| **AB-G7** | CONFIRMED | `[PLANNED]` **An ability can be activated only while the character is in the Idle or Move state.** A press in any other state does nothing at all: no gate result is kept, nothing is buffered, the animator controller is not touched. This includes a `Hold` ability whose key is pressed during another action and kept down: it does not start when the character returns to Idle / Move — the key must be pressed again (owner decision 2026-11-13, OQ-14, confirmed in follow-up). **Not implemented yet:** today an accepted press swaps the animator controller to the ability's `AnimatorOverride` immediately, inside the input callback (`AbilityHolderBase.cs:143`), even when the cast is then dropped by AB-G6 — for example mid-attack — and a held ability pressed during another action starts when the player returns to Idle / Move (bug-inbox NOTE-20261113-7) |
| **AB-G8** | CONFIRMED | `[PLANNED]` **Aim is taken when the key is released**, not when it is pressed: `Forward`, `DirectionIndex` and `TargetPoint` used by the effects are the values at release (owner decision 2026-11-13, OQ-15). For an `Active` ability press and release are the same moment. **Not implemented yet:** today the cast's `AbilityContext` is built once, at the key press — `Origin` (caster position), `Forward` (aim direction), `DirectionIndex` (8-direction index), `TargetPoint` (player: mouse world position; enemy: the target's position) (`AbilityInstance.cs:111-132`) — and does not change for the rest of the cast, including a long hold (bug-inbox NOTE-20261113-13) |

### 3. Cast life cycle

```
            press accepted (AB-G1)
                    │
                    ▼
   ┌────────┐ dispatch  ┌────────┐ dispatch, not held  ┌────────┐ dispatch  ┌────────┐
   │ Start  │──────────▶│  Cast  │────────────────────▶│   Do   │──────────▶│  Exit  │
   └────────┘ pay       └────────┘ TryCast each effect └────────┘ Apply all └────────┘
              ability      ▲   │   pay effect costs               effects,
              Costs        └───┘                                  start cooldown
                       dispatch while held
                       (Hold only, AB-H2)
```

A **dispatch** is one call of `AbilityHolderBase.HandleInput()`. Who makes the call differs per
character type (AB-L6 for the player, AB-N4 for an enemy).

| ID | Tag | Rule |
|---|---|---|
| **AB-L1** | AS-BUILT | A cast has four phases, `AbilityState.Start`, `Cast`, `Do`, `Exit`, always visited in that order. There is no `None` phase; an instance that has never been cast reports `Start` (`AbilityDefinition.cs:94-100`, `AbilityInstance.cs:14`) |
| **AB-L2** | AS-BUILT | **Start → Cast.** On the first dispatch the ability-level `Costs` are paid (AB-C1) and the phase becomes `Cast`. Nothing else happens (`AbilityInstance.cs:44-48`) |
| **AB-L3** | AS-BUILT | **Cast → Do.** On a dispatch in `Cast`, every effect's `TryCast()` runs in list order and its effect-level costs are paid (AB-C4). Then: an `Active` ability always moves to `Do`; a `Hold` ability moves to `Do` only if it is no longer being held, otherwise it stays in `Cast` and the next dispatch repeats this step (`AbilityInstance.cs:49-57`, `:70-84`) |
| **AB-L4** | AS-BUILT | **Do → Exit.** On a dispatch in `Do`, every non-null effect's `Apply()` runs in list order, **then** the cooldown starts, then the phase becomes `Exit` (`AbilityInstance.cs:58-63`, `:142-159`) |
| **AB-L5** | AS-BUILT | **Exit** does nothing (`AbilityInstance.Exit()` is empty). The instance returns to `Start` only when the next accepted press calls `StartHold()` (`AbilityHolderBase.cs:192-197`). BUG-079 tracks that the reset lives outside the instance; abilities do re-cast |
| **AB-L6** | AS-BUILT | **Player driver.** While in `PlayerSkillWeaponState`, each `AnimationOnAction` animation event makes exactly one dispatch. The animator bool `DoAB` is set to `false` in `Start` and to "not holding" in `Cast`, and is what lets the animator leave the Cast clip. The player leaves the state when an `AnimationEnd` event arrives while the phase is `Exit` (`PlayerSkillWeaponState.cs:28-53`). The number and timing of dispatches therefore come from the clips of the ability's `AnimatorOverride`, not from code. *Not verified:* the event layout of each clip |
| **AB-L7** | CONFIRMED | `[PLANNED]` During the ability state the player's velocity is set to zero on entry and the player cannot move, attack or start another ability. **Taking a hit interrupts the cast — for the player and for an enemy alike.** No effect is applied. What the interrupt costs depends on whether the ability cost was already paid: **not paid yet** (the hit lands before the `Start` dispatch) → nothing is spent **and no cooldown starts**; **already paid** → the cost stays spent (no refund, same as AB-L8) **and the ability goes on cooldown** for its full `Cooldown`, exactly as if it had been cast (owner decisions 2026-11-13, OQ-18 and follow-ups). **Not implemented yet:** today taking damage does not interrupt a cast on either side (HP still drops); only death does, and a cast that does not reach `Do` starts no cooldown (`PlayerUseWeaponState.cs:19`, `:32-36`; `EntityAbilityState.cs:34-41`; bug-inbox NOTE-20261113-13) |
| **AB-L8** | CONFIRMED | If the cast is cut by death after the `Start` dispatch but before the `Do` dispatch, the ability costs are already paid, no effect is applied and no cooldown starts. There is no refund, and this is intended (owner decision 2026-11-13, OQ-3). Revisit only if something other than death can ever interrupt a cast |
| **AB-L9** | CONFIRMED | **The player's animator controller is not restored after a cast.** The ability's `AnimatorOverride` stays active until something else replaces it (`PlayerSkillWeaponState.Exit()` only calls `base.Exit()`) (owner decision 2026-11-13, OQ-13). The enemy side differs and is AS-BUILT: `EntityAbilityState.Exit()` assigns `entityData.animationController` back (`EntityAbilityState.cs:74-80`, AB-N6); the owner asked to review that code |

### 4. Activation types and holding

| ID | Tag | Rule |
|---|---|---|
| **AB-H1** | AS-BUILT | **Active.** The press starts the cast and the hold flag is cleared automatically about one frame later (`PlayerInputHandle.cs:284-288`). The `Cast` phase therefore dispatches exactly once. Releasing or keeping the key down makes no difference |
| **AB-H2** | CONFIRMED | **Hold** is a channelled cast. While the key is down, every dispatch in `Cast` re-runs the effect preparation step (AB-L3) and stays in `Cast`. The animation event is the intended runtime checkpoint for it (BUG-076 owner review (a); BUG-089 gap 4). After release, the **next** dispatch runs the preparation step one more time and moves to `Do`. A hold spanning *N* Cast events while held therefore prepares *N + 1* times and applies once |
| **AB-H3** | AS-BUILT | While holding, the instance accumulates `CurrentHoldTime`. With `MaxHoldTime > 0` it is clamped to `MaxHoldTime`; with `MaxHoldTime = 0` it is not clamped (`AbilityInstance.cs:34-41`). The timer advances only in states that tick abilities (AB-CD3) |
| **AB-H4** | CONFIRMED | A held ability can be held for as long as the player wants: reaching `MaxHoldTime` does **not** release it. Only releasing the key (or a forced release, AB-C6) ends the hold (owner decision 2026-11-13, OQ-5) |
| **AB-H5** | CONFIRMED | `[PLANNED]` **The hold value handed to the effects is measured at release:** `HoldTime = min(time held, MaxHoldTime)` — the time actually held, capped at the maximum when the key was held longer — and `HoldRatio = HoldTime / MaxHoldTime` (owner decision 2026-11-13, OQ-5). **Not implemented yet — this is BUG-083 (open):** both values are always `0`, because the context is built at the press, before the timer starts, and never rebuilt. No effect reads either value yet, so charge scaling (e.g. Hawk Eye in `class-abilities-archer-mage.md`) cannot work until it is fixed |
| **AB-H6** | CONFIRMED | Whether an ability is `Active` or `Hold` is the ability designer's choice, per ability (owner decision 2026-11-13, OQ-6). Paladin Blessed Slash stays `Hold` as authored; with `MaxHoldTime = 0` and no effect reading the hold value, holding it today only keeps the Cast clip looping and the slash is released when the key is let go |

### 5. Cost model

Two independent cost lists exist. **Ability costs** (`AbilityDefinition.Costs`) are the price of the
cast. **Effect costs** (`AbilityEffectDefinition.Costs`) are the price of an upgrade tier of one effect.

| ID | Tag | Rule |
|---|---|---|
| **AB-C1** | AS-BUILT | Ability costs are checked at the key press (AB-G2) and paid once per cast, all entries, on the `Start` dispatch — not at the press (`AbilityInstance.cs:46`) |
| **AB-C2** | AS-BUILT | Paying subtracts the amount from the caster's current HP / Mana and clamps at 0 (`AbilityHolderBase.cs:107-110`, `VitalStatsBase.cs:92-103`). Affordability is not re-checked at payment time, so a resource that dropped between the press and the `Start` dispatch is simply drained to 0 |
| **AB-C3** | CONFIRMED | `[PLANNED]` **An HP cost can never reduce HP to 0.** An ability with an HP cost is castable only when `current HP > cost` (strictly greater); Mana and other costs keep `>=` (owner decision 2026-11-13, OQ-2). **Not implemented yet:** today the gate uses `>=` for every stat (AB-G3), payment is a vital reduction that does not raise the death flag, and a caster with HP exactly equal to the cost is left alive at 0 HP. Live case: Avatar of Light costs 40 HP (bug-inbox NOTE-20261113-6) |
| **AB-C4** | CONFIRMED | An effect-level `Costs` list is the price of an **upgrade tier** of that effect. On each `Cast` dispatch, for each effect in list order: if its `SubConditions` are met and its own costs are affordable, the costs are paid; otherwise nothing is paid for that effect (BUG-089 "Design intent confirmed by owner"; `AbilityInstance.cs:70-84`, `AbilityEffectDefinition.cs:13-34`) |
| **AB-C5** | CONFIRMED | An effect whose tier was refused **still applies** in `Do`, at its default level. `Apply()` is unconditional by design (BUG-089) |
| **AB-C6** | CONFIRMED | On a `Hold` ability a refused tier **force-releases** the ability: the channel ends and the cast proceeds to `Do` on that same dispatch (BUG-089 gap 2, "cưỡng chế tung chiêu"; `AbilityInstance.cs:79-82`, `:52-56`) |
| **AB-C7** | CONFIRMED | `[PLANNED]` No "gained level" exists yet: paying an effect cost changes nothing about what the effect does. The tier data shape is future work. **Do not author an effect-level `Costs` list until the tier fields exist** — it would take resources and give nothing back. No live effect asset has one. BUG-089 is closed as scaffolding and is to be reopened at the demo or release phase |
| **AB-C8** | AS-BUILT | Because of AB-H2, a held ability charges its effect costs on every `Cast` dispatch, including the final one after release (*N + 1* charges). An enemy charges them exactly twice (AB-N5) |
| **AB-C9** | AS-BUILT | A cost can only name a `VitalStatType` (`HP`, `Mana`, `Coin`). `Coin` has no current value in the vitals store, so it reads as 0 and any `Coin` cost above 0 makes the ability permanently uncastable (`VitalStatsBase.cs:46-56`, `:68-75`) |

### 6. Cooldown model

| ID | Tag | Rule |
|---|---|---|
| **AB-CD1** | AS-BUILT | The cooldown starts on the `Do` dispatch, immediately after all effects are applied, with `CooldownRemaining = AbilityDefinition.Cooldown`. No stat modifies it. A cast that never reaches `Do` starts no cooldown (`AbilityInstance.cs:58-63`, `:155-159`). **Decided exception, not implemented yet:** a cast interrupted by a hit after its cost was paid does start the cooldown; interrupted before the cost was paid, it does not (AB-L7); a cast cut by death does not need one (cooldowns reset on respawn, AB-D5) |
| **AB-CD2** | AS-BUILT | Cooldowns are per ability instance, per character. There is no global cooldown and one ability never blocks another |
| **AB-CD3** | CONFIRMED | Cooldowns and hold timers advance by `Time.deltaTime` only on frames where a state calls `AbilityHolderBase.Processing()`: the basic state of every character, plus its ability state; the holder never ticks itself (owner decision 2026-12-29). **Player:** Idle, Move and the ability state (`PlayerBasicState.cs:44`, `PlayerSkillWeaponState.cs:58`). **Enemy:** Idle, Move and Investigate (`EntityBasicState.cs:47`, when the enemy has an `EntityAbilityHolder`) and the ability state (`EntityAbilityState.cs:42`), so not while it attacks with its weapon. **Boss:** Idle and Move (`BossBasicState`) and the ability state (`BossAbilityState`), so not while it attacks with its weapon or changes phase. For the player they do **not** advance while the player dashes, attacks, equips, interacts, picks up, takes damage or is dead |
| **AB-CD4** | WITHDRAWN | *Withdrawn by the owner 2026-12-29: cooldowns tick in the basic and ability states only (AB-CD3), so a cooldown can take longer than authored, never shorter.* *Was (2026-11-13, CONFIRMED `[PLANNED]`):* **Cooldowns and hold timers count in every state**, from one place, so a cooldown authored as *X* seconds always takes *X* seconds of game time (OQ-1) |
| **AB-CD5** | AS-BUILT | When a cooldown starts, the player's holder raises `AbilityCooldownStarted(slot, duration)`; the HUD hotbar reads it (`AbilityHolder.cs:12`, `:28`). Enemies and bosses raise nothing |
| **AB-CD6** | AS-BUILT | A press during a cooldown is refused (AB-G4). With `Cooldown = 0` the ability can be cast again as soon as the previous cast has left the ability state |

### 7. Effect contract

Every effect asset derives from `AbilityEffectDefinition` and takes part in a cast twice. Since 2026-11-26 every
effect is one of two kinds (AB-E15): a **Delivery** (`DeliveryEffectBase` — spawn, area, wave, self: *who is hit*)
or a **Payload** (`PayloadEffectBase` — damage, stat, heal, drain: *what happens to the one hit*).

| ID | Tag | Rule |
|---|---|---|
| **AB-E1** | AS-BUILT | `TryCast(context)` runs in the `Cast` phase and answers "can this effect buy its tier?" (`SubConditions` + effect costs). `Apply(context)` runs in the `Do` phase and performs the effect. `Apply()` runs whatever `TryCast()` answered (AB-C5) |
| **AB-E2** | CONFIRMED | `SpawnSummonEffect.TryCast()` has a deliberate side effect: after its gate passes it spawns the cast-phase telegraph object (BUG-078, closed by design; `SpawnSummonEffect.cs:20-25`) |
| **AB-E3** | OPEN | *Pending by owner statement 2026-11-13 (OQ-4): `TryCast()` exists to carry the accumulation ("stacking") logic of held effects and of sub-effects; that design is not settled yet, so no rule is fixed here.* No general rule says whether a `TryCast()` override may have side effects. Known consequences of the one that does: on a held ability the telegraph is spawned on every `Cast` dispatch (AB-H2); an enemy spawns it twice (AB-N5); and once effect costs are used, a refused tier removes the telegraph while the strike still fires (BUG-089 gap 7, kept as a note). → **OQ-4** |
| **AB-E4** | CONFIRMED | The order of `AbilityDefinition.Effects` is authored data. It sets (1) execution order — `Effects[0]` prepares first and applies first — and (2) resource priority — `Effects[0]` has first claim on the caster's resources. Reordering the list is a balance change (BUG-089 gap 6; `.claude/rules/weapon-skill-code.md:128-136`) |
| **AB-E5** | CONFIRMED `[PLANNED]` | **`Recipient` exists only on Delivery effects; a Payload always applies to `AbilityContext.Target`** (owner, 2026-12-02, daily-review A20261201-5). Choosing *who* receives the effect is the Delivery's job (AB-E15: a Delivery decides who is hit): a spawn effect sets `ctx.Target` to each character it hits, `SelfApplyEffect` sets it to the caster's hurtbox (AB-E17). A Payload (`DamageEffect`, stat effects, heal, drain) has no `Recipient` field; it finds the character owning `ctx.Target` and acts on its `IEffectReceiver`. If `ctx.Target` is empty the Payload silently does nothing. To act on the caster, author a `SelfApplyEffect` Delivery (Blessing, Avatar of Light, Hawk Eye). An ability that must hit the target **and** act on the caster in the same hit is not expressible yet — see **OQ-19**. *Code today (change pending, not scheduled):* `recipient` is still a field of `AbilityEffectDefinition` (every effect, Payloads included, `AbilityEffectDefinition.cs:10-13`); `AbilityInstance.cs:151` copies it into `context.Recipient`; `StatEffectBase.cs:105-106` and `DamageEffect.cs:29-39` read it; `DamageEffect` defaults to `Target` and warns when set to `Caster`. Only the two Hawk Eye timed-buff Payloads use `Caster`, and they sit under a SelfApply whose Target is the caster — no behaviour change when the field moves. *Was (AS-BUILT to 2026-12-02):* Each effect names a `Recipient`: `Caster` (default; a new `DamageEffect` defaults to `Target` and warns when set to `Caster`, 2026-11-26) or `Target`. A stat effect finds the recipient character (caster, or the character owning the collider that was hit) and acts on its `IEffectReceiver`. If the recipient cannot be found — e.g. `Target` on an ability-level effect, where nothing has been hit — the effect silently does nothing (`StatEffectBase.cs:18-24`, `AbilityContext.cs:33-42`) |
| **AB-E6** | AS-BUILT | `SubEffects` of a Delivery (`DeliveryEffectBase`: the spawn effects and `SelfApplyEffect`, AB-E16) are **on-hit effects**: for every reported hit on a hurtbox, after damage, each sub-effect's `Apply()` runs in list order. They skip `TryCast()` and are never charged. They do not run when the hit object has no `INegativeReceiver` (`SpawnEffectBase.cs:36-44`) |
| **AB-E7** | AS-BUILT | Effect catalogue — see the table below |
| **AB-E8** | CONFIRMED `[PLANNED]` | **Stat vs vital** (owner, 2026-11-25). A *stat* is the `StatSheet` `FinalValue` of a `StatType`, changed by removable modifiers. A *vital* (current HP / Mana / Coin) lives in `IVitalComponent`, changed by Recovery / Reduction. A vital has a max **only if** its `VitalStatType` value matches a `StatType`; that stat's `FinalValue` is the cap. Coin matches no stat and has no cap. Today: matches code except Coin, which `LoadVitalStats` never seeds |
| **AB-E9** | WITHDRAWN | *Withdrawn by the owner 2026-11-28: `StatusType` stays on each stat effect (the status config auto-fill reads it there, AB-E13); an ability may hold effects of several statuses.* *Was (2026-11-25, CONFIRMED `[PLANNED]`):* **One `StatusType` per `AbilityDefinition`** (owner, 2026-11-25). An ability that needs two statuses is split into two abilities. Today: `StatusType` is a field of each stat effect (`StatsEffectBase.statusType`) |
| **AB-E10** | WITHDRAWN | *Withdrawn by the owner 2026-11-28: nothing is passed through `AbilityContext`; each effect asset keeps its own `statusType` (needed by the auto-fill, AB-E13).* *Was (2026-11-25, CONFIRMED `[PLANNED]`):* The ability's `StatusType` reaches its effects **at runtime through `AbilityContext`**, on-hit `SubEffects` included. Effect assets store no `StatusType`. Today: read from the effect asset |
| **AB-E11** | WITHDRAWN | *Withdrawn by the owner 2026-11-28: the direction is the `impactType` of each modifier row (AB-E12); no validation of `StatusType = None`, consistent with AB-E13 (a misfit is a game-design error); items have no `StatusType` (item effects are plain stat changes, owner 2026-11-28).* *Was (2026-11-25, CONFIRMED `[PLANNED]`):* A stat effect's `StatImpactType` comes from the status: buff (even value) → Recovery, debuff (odd value) → Reduction. An ability with `StatusType = None` that contains a stat effect fails validation. Item effects (`ModifierCurrentStatsEffect`, `ModifierMaxStatsEffect`) carry their own `StatusType` under the same rule. Today: `StatModifier.impactType` is authored per row (serialized again 2026-11-26, AB-E12); the Editor re-stamps it from `statusType` only when `statusType` changes (`StatsEffectBase.SyncModifiersFromStatusType`: every row's `impactType` is overwritten, a hand-set one included; `None` empties the list). That is the whole support (owner, 2026-11-26): no further validation is planned — a row whose `impactType` contradicts its `statusType`, set by hand afterwards, is a game design error, not a code bug. Same for a wrong class / `statusType` pair: `RecoveryReductionStatsEffect` (current HP / Mana) given a Duration status such as ArcaneSurge gets non-vital rows that `AdjustCurrentStats` skips — the effect does nothing (Avatar of Light `Recovery Stat Effect`, Blessing `Paladin Recovery Reduction Stats Effect`; owner 2026-11-26: created and wired wrong, to be fixed in the assets) |
| **AB-E12** | CONFIRMED | **`StatModifier.value` is a magnitude, `impactType` is the direction** (owner, 2026-11-26, session item A1). `value` is authored in **0.1 … 999** (`[Range]`; the clamp — sign dropped, a 0 row becomes 0.1 — runs only on the `WithSource` path, i.e. when modifiers are added to a `StatSheet`; the constructor and the current-stat path (`AdjustCurrentStats`) read the authored value as it is, so a 0 row there is a no-op; above 999 is test data only, clamped without warning). *Corrected 2026-12-03 (A20261202-15): was "the constructor drops the sign and clamps".* `impactType` is a serialized field on every row — skills, items and equipment alike. **Every reader of `Value` checks `ImpactType` itself**: Reduction → `−Value`, Recovery → `+Value` (`StatSheet.ApplyModifiers`, `EffectReceiverBase.AdjustCurrentStats`, QA). **Current HP / Mana** (`AdjustCurrentStats`, owner code `8377ebaf`): each vital row in turn → `Utility.ModifierStatsCalculate(row, current value)` gives the amount (Flat = `Value`; PercentAdd / PercentMult = `current × Value`), `ImpactType` gives the direction. So a percent row is a percent of the **current** value at that moment — at 0 Mana a percent ManaSurge gives 0, two 50 % HP Reductions remove 75 % (the second reads the lowered HP), and a percent Reduction alone never reaches 0. **⚠️ Design must know — percent Reductions are not blocked:** `PercentMult` Reduction `v` multiplies by `(1 − v)`, so `v = 1` zeroes the stat and `v > 1` makes it negative (two of them multiply back to positive); the `PercentAdd` sum enters as `(1 + ΣRecovery − ΣReduction)`, so Reductions summing above 1 + the Recoveries drive the stat below 0. A Max HP pushed to ≤ 0 clamps current HP to ≤ 0 and **kills** (`VitalStatsBase.OnMaxStatChanged` → `CheckDeath`). Keep a percent Reduction in 0.1 … 1 and mind stacking; no floor / cap in code yet (SD-05). *Was (2026-11-25, temporary):* values always positive, one conversion before `AddModifiersFromSource`, `StatSheet` read the sign of `Value`; *working tree 2026-11-26 (`85899a52`):* `ImpactType` read from the sign of `value` — both replaced by this rule |
| **AB-E13** | CONFIRMED | **Status config = reference data + an Inspector helper; no matching, no validation** (owner, 2026-11-25; revised 2026-11-28). `Status Status Config.asset` is never read at runtime. In the Editor, `StatsEffectBase.OnValidate` assigns the config (`AutoAssignStatusStatsEffect`) and, **only when `statusType` changes**, rebuilds the modifier rows from it (`SyncModifiersFromStatusType`): a stat of the new status keeps its row's value and type, every row's `impactType` is re-stamped (buff → Recovery, debuff → Reduction), rows whose stat is not in the config are dropped, new rows start at 0.1 Flat; `None` empties the list. **Exception (owner Q2, 2026-12-03): instant vital effects carry no status.** `RecoveryReductionStatsEffect` (skills) and `ModifierCurrentStatsEffect` (items) act on current HP / Mana only: their `OnValidate` clears `statusType` / `statusStatsEffect` and converts any non-vital row to HP in the Editor, so the auto-fill never runs for them. **Per-time vital effects may carry a status (DEC-015 = B, owner 2026-12-04):** `RecoveryReductionPerTimeForDuration` (Burn, ManaBurn, Bleed, Regeneration) keeps its `StatusType` — these are statuses in the kit specs and the HUD status icons read it; its rows stay vital-only. *Code today (`071a405f`, `RecoveryReductionPerTimeForDuration.cs:22-23`) still forces None — Dev change pending (Sprint 26 backlog).* `VitalStatType` also lists Coin, which has no current value — a Coin row there is a no-op. Nothing checks that the rows, the effect class or the impact fit the status. Game design picks and trims the rows by hand from `design/balance/status-debuff-stat-combos.md`; a row set that does not fit (Burn / Poison left mixed in one effect, an instant effect on a Duration status, a hand edit overwritten by a later `statusType` change) is a game-design error (owner, 2026-11-26: "the system only supports up to there"). *Was (2026-11-25, `[PLANNED]`): "no auto-fill" — the helper was to be switched off; the owner kept it (2026-11-26), so the rule now describes the code.* |
| **AB-E14** | CONFIRMED `[PLANNED]` | **One effect = one kind of operation** — instant vital (`RecoveryReductionStatsEffect`), vital per tick (`RecoveryReductionPerTimeForDuration` → new `IEffectReceiver.AdjustCurrentPerTimeForDuration`), stat for a duration (`BuffDebuffStatsForDuration`). A mixed status is **two effects in one ability**: Burn = tick `[HP]` + duration `[HPRegen]`; Poison = tick `[HP]` + duration `[PhysicalDamage]`. Today: the tick effect calls `AdjustMaxPerTimeForDuration`, whose body is empty |
| **AB-E15** | CONFIRMED | **Delivery and Payload** (owner, 2026-11-26). `AbilityDefinition.Effects` holds **Delivery** effects only (spawn, area, wave, self). A Delivery's `SubEffects` holds **Payload** effects only. **A Delivery never holds another Delivery:** a chain (projectile → explosion) is written as its own Delivery with its own spawn logic. *Today (2026-11-26, STATIC):* the two base classes exist and every effect derives from one; the lists are still typed `AbilityEffectDefinition`, so the Inspector does not refuse a wrong placement — typing them is still to decide |
| **AB-E16** | CONFIRMED | `SubEffects` exists **only on a Delivery** (`DeliveryEffectBase`). A Payload has no `SubEffects` field, so nothing can be nested under it. *Implemented 2026-11-26 (STATIC):* field moved from `AbilityEffectDefinition` with the same name — the 8 spawn effect assets keep their lists; no Payload asset had a non-empty list |
| **AB-E17** | CONFIRMED | **`SelfApplyEffect`** is the Delivery for self buffs / heals: it sets `AbilityContext.Target` to the **caster's hurtbox collider** (the GameObject carrying `INegativeReceiver`), runs its SubEffects, then restores `Target`. Its Payloads apply to `ctx.Target` — at that moment the caster — like any other Payload (AB-E5, 2026-12-02; *was:* "use `Recipient = Target` like any other", owner, 2026-11-26, option a). *Implemented 2026-11-26 (STATIC):* Blessing and Avatar of Light each have one `… Self Apply Effect` asset holding their two former ability-level effects, now `Recipient = Target` |
| **AB-E18** | WITHDRAWN | *Withdrawn by the owner 2026-12-02 (daily-review A20261201-5): a Payload has no `Recipient` and always applies to `ctx.Target` (AB-E5). Payloads stay flat and never nested (AB-E16). The "hit the target and act on the caster" case moves to OQ-19.* *Was (2026-11-26, CONFIRMED):* A Payload keeps its **`Recipient`**: inside one Delivery all SubEffects share one `ctx.Target` (the hit), so `Recipient = Caster` is how a Payload acts on the caster instead (life steal: `DamageEffect` → Target next to a heal → Caster). Payloads are **flat**, never nested; nesting is only worth it when a child needs the parent's result (heal = 10 % of the damage dealt) — not designed yet (owner, 2026-11-26) |
| **AB-E19** | CONFIRMED | **A dead character takes no new stat or vital effect** (owner, 2026-11-26). Between HP 0 and the despawn at the death animation frame the hurtbox still triggers, so late hits still arrive. *Implemented 2026-11-26 (STATIC):* `EffectReceiverBase.IsDead` (`ICharacterInput.IsDeath`) guards `AdjustCurrentStats`, `AdjustMaxStats`, `AdjustMaxForDuration`, `AdjustMaxPerTimeForDuration`; hit damage was already refused by `NegativeReceiverBase` |
| **AB-E20** | CONFIRMED | **Statuses are cleared only on death** (owner, 2026-11-28; player and enemy). (1) A timed status lives in the receiver's registry (`EffectReceiverBase`, B6) and ends at its own end time, **or when its character dies** (`Update` sees `IsDead` and ends every status) — nothing else clears it. A disable that is not a death (pool release without death, cutscene) keeps the statuses; their end times keep running in game time (`Time.time`), so a status that expired while the object was inactive ends on the first `Update` after re-enable (at most one late tick). (2) `ReloadComponent()` (respawn) also ends every status — a safety net for an enemy released to the pool without dying. (3) Ending a status touches **data only**: its modifiers are removed **by its own source** (the `ActiveStatus`), never `ClearModifiers` (that would drop the weapon's); no `Pool.Despawn`. (4) A player respawn means the run is over; an enemy respawn starts clean; at spawn only the weapon is re-equipped (`ApplyCharacterData`). (5) Death **reactions** (drops, room count, on-death effects) stay on the death events. (6) A dodge / invulnerability disables the hurtbox `Collider2D`, not the hurtbox GameObject. (7) **Changing map loses every status** (owner, 2026-11-28: accepted, not a gap): the map loads a scene (`LoadSceneMode.Single`) and the player object is rebuilt; statuses are not saved. A non-death disable keeps the statuses and their end times keep running (owner, 2026-11-28: keep as is). *Implemented 2026-11-28 (STATIC, `sprint-24`): `bb142acc` (registry, cleared in `OnDisable` / `ReloadComponent`), then the working tree of 2026-11-28 (cleared on death in `Update`, `OnDisable` removed).* *Was (2026-11-26, `[PLANNED]`): "Effects are cleaned up when the character is disabled" — `OnDisable()` and `ReloadComponent()` remove every modifier and timer; tokens `new object()`; a tick's amount fixed at apply.* |
| **AB-E21** | CONFIRMED | **Max HP / Max Mana change** (owner, 2026-11-28: the current behaviour is the rule). `VitalStatsBase.OnMaxStatChanged`: when the max **rises** the current value stays as it is (a +50 Max HP buff gives an emptier bar, not 50 HP); when the max **falls** the current value is clamped down to it (a Max HP buff expiring can take HP away; a Max HP ≤ 0 sets HP to 0 and the character dies through `CheckDeath`, see AB-E12). No floor on Max HP / Mana yet (limits come after the demo) |
| **AB-E22** | CONFIRMED | **Status registry: identity, refresh, stacking, ticks** (owner, 2026-11-27/28, session item B6; closes the status part of OQ-4). A timed stat effect (`BuffDebuffStatsForDuration`, `RecoveryReductionPerTimeForDuration`) becomes one status in the recipient's registry (`IEffectReceiver.ApplyStatus(StatusRequest)`). (1) **Key = (`AbilityInstance` that applied it, effect asset).** `StatusType` is not part of the key — it is a label (UI, dispel later). (2) **Same key → refresh the time only**: end = now + duration; modifiers are not added again, the tick phase is kept. A multi-hit skill (Rain Arrows, 26 waves) therefore gives one status per target. (3) **Other key → its own status; statuses coexist and add up** (several casters, several skills, two assets in one skill). No cap, floor or ceiling during the test phase — limits and the add / multiply formula come after the demo. (4) **Ticks**: first tick on the first frame after the apply, then every `perTime` seconds, `timeCount` ticks in all (duration = `perTime × timeCount`); at most one tick per frame; a refresh extends the end, so more ticks follow. (5) **Not in the registry**: instant effects (`AdjustCurrentStats`) and permanent modifiers (`AdjustMaxStats`, items; source = the receiver). No `AbilityInstance` (legacy calls) → an independent status every call; items do not use statuses (owner, 2026-11-28), so no fallback key is needed now. (6) **Lifetime**: see AB-E20 — ends at its end time, on death, or on respawn; the `ActiveStatus` is its own modifier source. (7) **Game-design rule**: the same effect in one skill must use **one shared asset**; a duplicated asset (Ctrl+D) is a different key, so the two copies stack even with equal values. *Implemented 2026-11-28 (STATIC, not compiled): `bb142acc`, `00cc9e56`.* |

**Effect catalogue (AB-E7).**

| Effect asset type | Phase work | What `Apply()` does | State today |
|---|---|---|---|
| `SpawnProjectileEffect` | `TryCast`: gate only | Spawns the projectile prefab (AB-S2); on hit runs its SubEffects against the hit target — it deals **no damage itself** (AB-S3, AB-S11) | Works (BUG-075 fixed). *2026-11-25:* damage moved to a `DamageEffect` SubEffect (STATIC) |
| `SpawnSummonEffect` | `TryCast`: gate, then spawns the telegraph | Spawns the payload prefab at `TargetPoint` (AB-S4…S6); each reported target runs its SubEffects — **no damage itself** (AB-S11) | Works; BUG-072 open on its last Inspector step (the mask now reads `Enemy`, NOTE-20261113-9). *2026-11-25:* damage moved to a `DamageEffect` SubEffect (STATIC) |
| `SelfApplyEffect` *(new 2026-11-26, Delivery)* | gate only | Sets `Target` to the caster's hurtbox, runs its SubEffects, restores `Target` (AB-E17). Logs a warning and does nothing when the caster has no hurtbox | New (STATIC, not run in Unity). Used by Blessing, Avatar of Light |
| `DamageEffect` *(new 2026-11-25, Payload)* | gate only | **The only ability effect that deals hit damage.** `baseDamage + coefficient × caster scalingStat` (AB-S7) through `IEffectReceiver.ApplyDamage` → the hurtbox pipeline (Defense, dead check, TakeDamage state, knockback). A SubEffect of a Delivery; it always damages `ctx.Target` (AB-E5, 2026-12-02). With no target it does nothing, silently (2026-11-26) | New (STATIC, not run in Unity). *Code still has* `Recipient` (default `Target`) and a warning when set to `Caster` — both go away with the AB-E5 field move (pending, not scheduled) |
| `BuffDebuffStatsForDuration` | gate only | Adds the stat modifiers of its `StatModifierGroup` to the recipient for `duration` seconds as one status (AB-E22): same skill + same asset refreshes the time, another key stacks | *2026-11-28 (STATIC):* `IEffectReceiver.ApplyStatus`, registry on the receiver. *Was:* each application had its own pooled `SourceEffect` source (never released, NOTE-20261113-10) |
| `RecoveryReductionStatsEffect` | gate only | Applies the group's **vital** rows (current HP / Mana) once, through `IEffectReceiver.AdjustCurrentStats`; non-vital rows are converted to HP in the Editor (`OnValidate`), and the effect carries no `StatusType` (AB-E13 exception, owner Q2 2026-12-03) | *2026-11-25 (STATIC, `sprint-24`):* runs, but every row loads as Recovery (`impactType` not serialized, AB-E11) — a Reduction heals. *Was (2026-11-13):* no-op, BUG-117 |
| `RecoveryReductionPerTimeForDuration` | gate only | Applies vital rows every `perTime` seconds, `timeCount` times, as one status (AB-E14, AB-E22); may carry a `StatusType` (DEC-015, AB-E13) — first used by Burn, ManaBurn, Bleed, Regeneration (2026-12-03 kits) | *2026-11-28 (STATIC):* `ApplyStatus` with tick rows — ticks run. *2026-11-25 (STATIC, `sprint-24`):* calls `AdjustMaxPerTimeForDuration`, whose body is empty — **does nothing**. *Was (2026-11-13):* throws `NotImplementedException` (BUG-118) |

### 8. Spawn contract

| ID | Tag | Rule |
|---|---|---|
| **AB-S1** | CONFIRMED | **Set-then-invoke.** The spawned object that detects a hit assigns `AbilityContext.Target` (the hit `Collider2D`, or `null` when that collider has no `INegativeReceiver`) and then, in the next statement, invokes the effect's callback. The effect reads the target from the context; when the target is `null` it deals no damage and runs no on-hit effect. The null check is intentional (BUG-072 owner review 2026-09-22; `SpawnProjectileBase.cs:36-42`, `DamageArea.cs:22-31`) |
| **AB-S2** | AS-BUILT | **Projectile.** Spawned in `Do` at `Origin + direction × SpawnOffset`, rotated to the aim direction (`Forward`; if it is near zero, world right). It flies straight at the prefab's `speed` for the effect's `Lifetime` seconds. Touching a collider on the prefab's `blockMask` despawns it with no callback. Touching a collider on `targetMask` makes one callback and despawns it — a projectile hits **one** target (`pierceCount` is serialized but not read). Colliders on neither mask are ignored (`SpawnProjectileEffect.cs:14-36`, `ProjectileBody.cs:31-64`) |
| **AB-S3** | AS-BUILT | A projectile deals **no damage itself**: on hit it runs its SubEffects; the damage is its `DamageEffect` (AB-S7, AB-S11). The attack position passed to the receiver is the cast's `Origin`. The receiver then applies its own Defense. *Was (to 2026-11-24):* flat `SpawnProjectileEffect.baseDamage` |
| **AB-S4** | CONFIRMED | **Summon = two objects in one effect.** `Prefab` is the **telegraph**, spawned in the `Cast` phase at `TargetPoint` with a no-op callback. `summonPrefab` is the **payload**, spawned in the `Do` phase at `TargetPoint`. Telegraph-then-strike is the intended shape (BUG-078 owner review 2026-09-22; Consecrate = `RuneCircle.prefab` then `Lightning.prefab`) |
| **AB-S5** | AS-BUILT | The summon payload acts when an animation event on its own clip calls `Execute()`. `DamageArea` (Lightning) then collects up to `maxTargets` colliders on its `layerMask` within `radius` of itself and reports each one that has an `INegativeReceiver`, one callback per collider (`DamageArea.cs:22-31`). A payload clip with several `Execute()` events strikes several times |
| **AB-S6** | AS-BUILT | Each target a summon reports runs the summon's SubEffects once; the damage is its `DamageEffect`, with the scaling stat read at the moment of the strike (so a buff cast before the strike lands counts). The four existing summons were migrated as `MagicDamage × 1` to keep their numbers. *Was (to 2026-11-24):* `baseDamage + caster MagicDamage` hard-coded in `SpawnSummonEffect` |
| **AB-S7** | CONFIRMED | **Every damaging ability names its own scaling stat and coefficient:** `damage = baseDamage + coefficient × caster stat` (owner decision 2026-11-13, OQ-7). *Implemented 2026-11-25 (STATIC, not run in Unity):* the fields live on `DamageEffect` (`baseDamage`, `scalingStat`, `coefficient`; coefficient 0 = flat). Rain Arrows (`DamagesInManyPos`) now reports each hit through the callback, so it uses its `DamageEffect` and carries on-hit effects (BUG-109 item 3). Migrated values keep today's numbers: projectiles flat, summons `MagicDamage × 1`, the old Rain Arrow flat 10. Still to be authored per ability: the real stat and coefficient (→ OQ-11) |
| **AB-S8** | CONFIRMED | **A spawned object leaves the world in exactly three ways** (owner decision 2026-11-13, OQ-17): (1) it **hits something** (a projectile touching a target or a blocker, AB-S2); (2) its **`Lifetime` runs out** (`Lifetime > 0` on the effect); (3) its **animation finishes** and an animation event on the clip despawns it, the same way a lifetime expiry does (`SpawnMono.DespawnOneSelf()`, back to the pool). With `Lifetime = 0` there is no timer, so way (3) — or (1) — must apply. As built: every live summon effect has `Lifetime = 0`. *Not verified:* that the `RuneCircle` and `Lightning` clips carry the despawn event. *2026-11-25:* `RainArrows` now ends with `DespawnOneSelf()` (was `Destroy()` on a pooled object, BUG-109 item 2; STATIC) |
| **AB-S9** | AS-BUILT | Which layers a spawned object can hit is set on the **prefab**, not derived from the caster. Today `Slash-VFX-GO` targets layer `Enemy` and is blocked by `Obstracles`; `Lightning` and `RainArrows` target `Enemy` |
| **AB-S11** | CONFIRMED | **Two kinds of HP loss** (owner decision 2026-11-25). (1) **Hit damage** — the character reacts (TakeDamage state, knockback, Defense applies): only through `DamageEffect` → `IEffectReceiver.ApplyDamage`. Every ability that deals hit damage must carry a `DamageEffect`; spawn effects and spawned objects never compute damage. (2) **HP loss with no reaction** (DOT tick, drain): `RecoveryReductionStatsEffect` (instant) or `RecoveryReductionPerTimeForDuration` (per tick) → `AdjustCurrentStats`; no Defense, no state change, death still by `CheckDeath`. Weapons (`MeleeWeapon`, `RangeWeapon`, `Projectile`) keep calling `INegativeReceiver.TakeDamage` directly — same pipeline as (1) |
| **AB-S12** | CONFIRMED | **Caster stats are read when the hit lands** (owner, 2026-11-28). `DamageEffect` computes `baseDamage + coefficient × caster's scalingStat` at each hit, from the caster's stats **at that moment** — no snapshot at cast. A buff that starts or ends while a spawn is still hitting (Blessing ending during a 5 s rain) changes the later hits |
| **AB-S10** | CONFIRMED | The attack position handed to the receiver (it sets the direction of the hit reaction) is **the caster's position** — as built (`currentContext.Origin`, AB-S3 / AB-S6). Using the real point of impact instead is preferred **if it is not complicated to do**; until someone does it, the caster's position is correct (owner decision 2026-11-13, OQ-7b) |

### 9. Enemy abilities

| ID | Tag | Rule |
|---|---|---|
| **AB-N1** | CONFIRMED | An enemy uses the same `AbilityDefinition` assets and the same runtime as the player. The owner component (`EntityAbilityHolder`) is optional on an enemy prefab; bindings come from `EntityData.AbilityBindings`; costs are paid from the enemy's own vitals (ADR-0005 `:230`, `:238-242`) |
| **AB-N2** | CONFIRMED | In the current phase no common enemy (`EntityData`) uses abilities; the boss does (AB-N9) (owner design note, `docs/systems/enemy/CHANGELOG.md:39`, 2026-11-04). Verified: all 11 `EntityData` assets have `abilityBindings: []`. Rules AB-N3…N8 are therefore dormant |
| **AB-N3** | AS-BUILT | **Selection.** Each frame in a basic state, an enemy that has a target inside its attack range tries its abilities in the order of `AbilityBindings` and casts the first one that passes the gate (cooldown and `TryStart()`). The `Slot` of a binding is ignored, so any number is allowed. This check comes before the weapon attack check, so an available ability always wins over a basic attack (`EntityBasicState.cs:45-59`, `EntityAbilityHolder.cs:9-26`) |
| **AB-N4** | AS-BUILT | **Driver.** The enemy has no ability animation events. `EntityAbilityState` makes one dispatch per frame from `LogicUpdate`, so an `Active` ability runs Start, Cast, Do and Exit on four consecutive frames and the enemy returns to Idle. The enemy animator needs an `Ability` bool |
| **AB-N5** | AS-BUILT | **Hold on an enemy.** The `Cast` step is dispatched once on entry, the enemy then waits `MaxHoldTime` seconds, releases, and the `Cast` step is dispatched a second time before `Do`. An enemy hold is always exactly two preparation steps (`EntityAbilityState.cs:49-64`) |
| **AB-N6** | AS-BUILT | The enemy stops moving on entering the ability state; death interrupts it; on exit the enemy's own animator controller is restored |
| **AB-N7** | CONFIRMED | `[PLANNED]` **An ability cast by an enemy hits the player.** Enemies do not use the effect system in this phase (AB-N2); when they do, the first target is the player (owner decision 2026-11-13, OQ-8). **Not implemented yet:** target layers live on the prefab (AB-S9) and every current prefab targets `Enemy`, so an enemy casting any existing ability would hit other enemies and never the player. How the target side is chosen (by caster, or per prefab) is left to implementation (bug-inbox NOTE-20261113-11) |
| **AB-N8** | AS-BUILT | Enemy aim: `Forward` is the enemy's look direction and `TargetPoint` is its target's position, both taken when the ability is selected (AB-G8) |
| **AB-N9** | CONFIRMED | **A boss references its abilities directly.** `BossData` holds one `Summon` and a list `Skills` of any length, in rotation order. `BossAbilityHolder` equips each of them once and finds it by its `AbilityDefinition`; an empty entry is skipped. Each phase has its own `BossData` (`NextPhaseData`), so a phase change swaps the whole set and every ability starts ready. The inherited `AbilityBindings` is not read and is hidden in the Inspector (owner decision 2026-12-29; `BossData.cs`, `BossAbilityHolder.cs`) |

---

## Formulas

All names are serialized field names or runtime members.

```
# Activation gate (AB-G1..G3)
canStart        = CooldownRemaining == 0
                  AND every condition.IsMet(context)
                  AND for every cost in AbilityDefinition.Costs:
                        cost.value <= caster.currentVital[cost.statType]

# Payment (AB-C2)
currentVital[statType] = max(0, currentVital[statType] - cost.value)

# Cooldown (AB-CD1, AB-CD3)
on Do dispatch:        CooldownRemaining = AbilityDefinition.Cooldown
on interrupt by a hit, cost already paid:  CooldownRemaining = AbilityDefinition.Cooldown   # AB-L7, decided, not implemented
on interrupt by a hit, cost not paid yet:  CooldownRemaining unchanged (0)
on a ticking frame:    CooldownRemaining = max(0, CooldownRemaining - Time.deltaTime)

# Hold (AB-H3, AB-H5)
on a ticking frame while holding:
    CurrentHoldTime += Time.deltaTime
    if MaxHoldTime > 0: CurrentHoldTime = min(CurrentHoldTime, MaxHoldTime)
HoldRatio = MaxHoldTime > 0 ? clamp01(CurrentHoldTime / MaxHoldTime) : 0     # always 0 today (BUG-083)

# Channel accounting for a Hold ability (AB-H2, AB-C8)
castDispatches   = N + 1          # N = Cast animation events while the key is down
effectCostPaid   = effect cost × castDispatches     (while affordable)
applyCount       = 1

# Ability hit damage handed to IEffectReceiver.ApplyDamage → TakeDamage (before the receiver's Defense)
abilityDamage = DamageEffect.baseDamage + DamageEffect.coefficient × caster.GetStatValue(DamageEffect.scalingStat)  # AB-S7
# coefficient 0 → flat. Rain Arrows: once per wave per enemy (DamagesInManyPos), each hit = one DamageEffect

# Projectile reach (AB-S2)
maxRange         = SpawnOffset + speed × Lifetime
# Blessed Slash: 0.8 + 15 × 8 = 120.8 units (effectively "until it hits something")

# Timed buff (BuffDebuffStatsForDuration)
t = 0:          recipient stat modifiers += statModifier.statsModifiers
t = duration:   those modifiers are removed
```

`ModifierType`: `Flat = 100`, `PercentAdd = 200` (0.10 = +10 %), `PercentMult = 300`. How a modifier
changes a stat is defined in [`stat-system.md`](stat-system.md).

---

## Ability Catalogue (as authored on `sprint-25`, 2026-12-03)

`statType` 100 = HP, 101 = Mana. Layer `Enemy` = mask 64, `Obstracles` = mask 1024.

> **2026-11-25 (`sprint-24`, STATIC):** every `baseDamage` below now lives on a `DamageEffect` asset in the
> spawn effect's `SubEffects` (`<Ability> Damage Effect.asset`, same folder, `Recipient = Target`). Numbers are
> unchanged: projectiles `coefficient 0`; Consecrate, Rain Arrows (GDD), Chain Lightning, Meteor
> `MagicDamage × 1`; the old Rain Arrow `baseDamage 10` (was `damagePerArrow`), so its "30 (not used)" is go> **2026-12-04 (daily-review A20261203-15):** the three class kits were authored on 2026-12-03 (`e6177483`
> Mage, `a68c0873` Archer, `f9b5ad78` + `b99ac826` Paladin), owner-approved, built only from existing effect
> classes. Values below are the as-built kits; balance references are level 10 (PD 42, MD 40, Mana 170,
> ManaRegen 2.6/s). Hit damage is mitigated by `100 / (100 + Defense)`; per-time ticks are flat true damage; a
> status re-applied by the same cast refreshes, never stacks. Tuning knobs and rationale: the Dev-side quick
> specs `memory/{mage,archer,paladin}-kit-quick-spec-2026-12-03.md`. Not yet runtime-verified (QA
> `20261204-0227` did not reach the gameplay groups).

### Paladin — `Assets/SO/Player/Paladin/Paladin.asset` `[IMPLEMENTED]`

| Slot (key) | Ability | Cost / CD | Delivery | Payloads |
|---|---|---|---|---|
| Primary (`1`) | Blessed Slash | 5 Mana / 3 s | `SpawnProjectileEffect` slash, lifetime 0.4 s (≈ 6 u) | Damage `20 + 0.6 × PD` (≈ 45); lifesteal: caster HP +10 flat per hit (`Recipient = Caster`) |
| Secondary (`2`) | Consecrate | 20 Mana / 6 s | `SpawnSummonEffect` → `Lightning.prefab`, r 2 / max 4 | Damage `25 + 0.8 × MD` (≈ 57); **Weaken** (3) PD −20 % (PercentAdd) 4 s |
| Utility (`3`) | Blessing | 20 Mana / 12 s | Self | **Might** (4) PD +20 %; **Haste** (2) AttackSpeed +20 %, MoveSpeed +10 %; both 8 s; no heal |
| Ultimate (`4`) | Avatar of Light | 60 Mana / 45 s (no HP cost) | Self | instant HP +100; **IronSkin** (8) Defense +50 %; **Blur** (12) Evasion +15, MoveSpeed +10 %; **Regeneration** (14) HP +8 every 1 s × 10; 10 s |

### Archer — `Assets/SO/Player/Archer/Archer.asset` `[IMPLEMENTED]`

| Slot (key) | Ability | Cost / CD | Delivery | Payloads |
|---|---|---|---|---|
| Primary (`1`) | Hawk Eye | 20 Mana / 18 s | `SelfApplyEffect` | **Haste** (2) 8 s: MoveSpeed +20 %, AttackSpeed +30 % (PercentAdd) |
| Secondary (`2`) | Kick-back Trap | 15 Mana / 8 s (was 5 HP) | `SpawnSummonEffect` at the aim point → `Trap.prefab`, triggers on the enemy that steps in, trap lifetime 15 s | **Bleed** (21) HP −8 flat every 1 s × 5; **Slow** (1) MoveSpeed −40 % 3 s |
| Utility (`3`) | Volley | 25 Mana / 10 s | `SpawnSummonEffect` at the aim point → `CircleSummon.prefab` → `DamagesInManyPos` (26 waves per direction, each enemy hit at most once per wave) | Damage `4 + 0.1 × PD` (≈ 8.2) per wave; **Slow** (1) MoveSpeed −25 % 1.5 s, refreshed per wave |
| Ultimate (`4`) | Piercing Shot (`Piercing Shot Ability.asset`, `Slot: 3`) | 30 Mana / 12 s | `SpawnProjectileEffect` → `Piercing Shot.prefab`, speed 18, lifetime 0.6 s (≈ 11 u), offset 0.8 | Damage `60 + 1.5 × PD` (≈ 123); **ArmorBreak** (5) Defense −30 % 6 s |

Piercing Shot replaces Rain Arrows on key 4 (DEC-007, closed 2026-12-04). `Rain Arrows.asset` is unbound but
kept (it still points at the rain delivery and uses the Paladin Consecrate override by mistake).

### Mage — `Assets/SO/Player/Mage/Mage.asset` `[IMPLEMENTED]`

| Slot (key) | Ability (asset) | Cost / CD | Delivery | Payloads |
|---|---|---|---|---|
| Primary (`1`) | Fireball | 0 / 0.6 s | `SpawnProjectileEffect` → `MageFireball.prefab`, speed 11, lifetime 0.82 s (≈ 9 u), offset 0.7, no pierce | Damage `15 + 0.25 × MD` (≈ 25); **Burn** (11) HP −5 flat every 1 s × 5 |
| Secondary (`2`) | Thunderbolt (`Chain Lightning`) | 15 Mana / 5 s | `SpawnSummonEffect` at the aim point → `MageThunderboltArea.prefab`, r 1.2 / max 8 | Damage `30 + 0.4 × MD` (≈ 46); **ManaBurn** (15) Mana −10 flat every 0.5 s × 6 |
| Utility (`3`) | Frozen (`Frost Nova`) | 20 Mana / 8 s | `SpawnSummonEffect` at the aim point → `MageFrozenArea.prefab`, r 1.5 / max 12 | Damage `20 + 0.3 × MD` (≈ 32); **Slow** (1) MoveSpeed −30 % 4 s; **Exhaust** (7) AttackSpeed −20 % 4 s |
| Ultimate (`4`) | Meteor | 50 Mana / 30 s | `SpawnSummonEffect` at the aim point → `MageMeteorArea.prefab`, r 3.0 / max 16 | Damage `80 + 2.0 × MD` (≈ 160) |

The three Mage area prefabs are placeholder copies of `Lightning.prefab` (lightning visuals for all three).

### Known gaps of the as-built kits (accepted, owner 2026-12-03 "test first")

- No code reads **AttackSpeed** (Haste, Exhaust), player **Defense** (IronSkin, ArmorBreak on the player side) or
  **Evasion** (Blur); those halves take effect when the features land.
- `ProjectileBody` does not read `pierceCount` (EC-13): Piercing Shot stops at the first enemy.
- Statuses have no UI / VFX yet; Burn / Bleed / Regeneration ticks are flat and do not scale.
- The Mage kit has no hard control (stun, freeze, chain); the Kick-back Trap affects only the enemy that steps in.
- Blessed Slash lifesteal relies on `Recipient = Caster` inside a hit delivery; AB-E5 / OQ-19 must keep a
  "hit the target, act on the caster" path.

### Authored but bound to no character

`Rain Arrows.asset` (above) and the `(GDD)` variants (`Hawk Eye (GDD)`, `Rain Arrows (GDD)`,
`Fireball (GDD)`, `Chain Lightning (GDD)`, `Meteor (GDD)`) are bound to nothing; the `(GDD)` folders are
scheduled for cleanup (A20261201-22). ~~`ShootSpirit/SpiritBomd`, `ShootSpirit/MainEffect/ShootSpirit`~~ were
deleted 2026-11-16 (BUG-073, BUG-090).

**AB-K1 (RETIRED 2026-12-04).** *Was:* the Archer and Mage slots are intentionally empty shells (owner
decision 2026-11-13, OQ-10). All three classes now carry authored kits; QA judges every class (A20261203-22).

**AB-K2 (RETIRED 2026-12-04).** *Was:* the Paladin values are temporary test values (+100000 MagicDamage,
+200 % PhysicalDamage, 1 s cooldowns; OQ-11). Replaced by the tuned Paladin kit above. The AB-S7 scaling stat
and coefficient are now authored per ability (see the Payloads columns).

ty.

### Enemies

No enemy has an ability bound (AB-N2).

---

## Edge Cases

| # | Situation | What happens | Rule |
|---|---|---|---|
| EC-1 | Press a slot with no ability bound | Nothing | AB-G1 |
| EC-2 | Press while Mana (or HP) is below an ability cost | Nothing: no cast, no spend, no cooldown, no feedback | AB-G2, AB-G4 |
| EC-3 | Press with the resource exactly equal to the cost | Mana: cast proceeds, Mana ends at 0. HP: **design** — refused (HP must be greater than the cost); **today** — cast proceeds and the caster stays alive at 0 HP | AB-G3, AB-C3 (`[PLANNED]`) |
| EC-4 | Press during cooldown | Nothing | AB-CD6 |
| EC-5 | Press a second ability key during a cast | Ignored, not buffered | AB-G5 |
| EC-6 | Press an `Active` ability while attacking or taking damage | **Design** — nothing happens at all; **today** — gate may pass, cast is dropped, animator controller is swapped | AB-G7 (`[PLANNED]`), AB-G6 |
| EC-7 | Hold a `Hold` ability key while attacking, keep it down | **Design** — nothing; the key must be pressed again in Idle / Move; **today** — cast begins when the player returns to Idle / Move | AB-G7 (`[PLANNED]`), AB-G6 |
| EC-8 | Take non-lethal damage during a cast | **Design** — the cast is interrupted (player or enemy); no effect; cost already paid → stays spent and the ability goes on cooldown; cost not paid yet → nothing spent, no cooldown; **today** — HP drops, cast continues | AB-L7 (`[PLANNED]`) |
| EC-9 | Die during a cast, before `Do` | Cast ends; ability cost stays spent; no effect; no cooldown (intended) | AB-L8 |
| EC-10 | Resource drops between the press and the `Start` dispatch | Payment drains what is left to 0; the cast continues | AB-C2 |
| EC-11 | Two abilities cost the same resource | Each is gated on its own at its own press | AB-CD2 |
| EC-12 | Projectile touches a wall (`Obstracles`) | Despawns, no damage | AB-S2 |
| EC-13 | Projectile touches two enemies in a line | Only the first one touched is hit | AB-S2 |
| EC-14 | Projectile touches a target-layer collider with no `INegativeReceiver` | Despawns; no damage; no on-hit effects | AB-S1 |
| EC-15 | Summon strike with no enemy in `radius` | Animation plays, nothing is damaged; cost and cooldown are still spent | AB-S5 |
| EC-16 | More than `maxTargets` (4) enemy colliders inside a Lightning strike | At most 4 colliders are considered; which ones is engine-defined | AB-S5 |
| EC-17 | An effect slot in `Effects` is empty (null) | Skipped in both `Cast` and `Do` | AB-L3, AB-L4 |
| EC-18 | A spawn effect has no `Prefab` | Warning logged, nothing spawned for that step; the rest of the cast continues | `SpawnEffectBase.cs:11-15` |
| EC-19 | Same timed buff cast again before it expires | The modifiers stack (two independent applications); each expires on its own timer | AB-E7 |
| EC-20 | *Removed 2026-12-02 (daily-review A20261201-5): a Payload has no `Recipient` and is never an ability-level effect (AB-E5, AB-E15). Was: "Stat effect with `Recipient = Target` used as an ability-level effect — does nothing".* | — | AB-E5 |
| EC-21 | Class re-picked at the Champion pedestal | All four instances rebuilt; cooldowns reset to 0 | AB-D5 |
| EC-22 | Cooldown running while the player spends time attacking | The cooldown pauses for that time | AB-CD3 |
| EC-23 | ~~Cast a shell ability (Archer 1-3, Mage 1-4)~~ — **retired 2026-12-04**: no shell is bound any more (AB-K1 retired) | — | AB-K1 |

---

## Dependencies

| System | Direction | Contract |
|---|---|---|
| Character / Core hub (`Character/Base/`) | Abilities depend on it | `AbilityHolderBase<TCore>` is a core component; it resolves vitals, stats and input through `Core.TryGetCapability`. `CharacterBase.ApplyCharacterData()` calls `SetAbility()` |
| Character data (`CharacterData`, `PlayerData`, `EntityData`, `BossData`) | Abilities depend on it | Player: `AbilityBindings` (slot → `AbilityDefinition`). Enemy: the same list, read in order. Boss: `Summon` + `Skills` |
| Stat System ([`stat-system.md`](stat-system.md)) | both ways | Reads `MagicDamage` for summon damage; writes timed stat modifiers through `IEffectReceiver` → `IStatService.AddModifiersFromSource` / `RemoveModifiersFromSource` |
| Vitals (`VitalStatsBase`) | Abilities depend on it | Reads current HP / Mana for the gate; pays costs with `Reduction()` |
| Damage & Health (`INegativeReceiver`) | Abilities → damage | `TakeDamage(float amountDamage, Vector2 attackPosition)` on the hit collider |
| Input (`PlayerInputHandler`, `ICharacterInput`) | Abilities depend on it | Four slot actions (keys `1`-`4`), `AimDirection`, `AimDirectionIndex`, `AimPoint` |
| Player state machine | drives abilities | `PlayerBasicState` enters `PlayerSkillWeaponState` on `IsSkill`; the latter dispatches on `AnimationOnAction` |
| Enemy AI | drives abilities | `EntityBasicState` selects, `EntityAbilityState` dispatches; cast range = attack range |
| Boss AI | drives abilities | `BossAnalyz` selects from `BossData`, `BossAbilityState` dispatches on animation events |
| Animation System ([`animation-system.md`](animation-system.md)) | Abilities depend on it | `AbilityDefinition.AnimatorOverride`; player parameters `StateSkill`, `DoAB`, bool `Ability`; clip events `AnimationOnAction` / `AnimationEnd`; summon clips call `Execute()` |
| Object pooling (`IObjectPoolService`) | Abilities depend on it | Every spawned object is taken from and returned to the pool; it is the only member of `IAbilityServices` |
| Weapons ([`weapons-system.md`](weapons-system.md)) | shared component | `ProjectileBody` / `ProjectileConfig` / `IProjectilePayload` are shared with ranged weapons. Abilities do not need a weapon: they can be cast unarmed |
| UIFlow HUD | depends on abilities | Hotbar icons from `AbilityBindings`; cooldown display from `AbilityCooldownStarted` |
| Class kits ([`class-abilities-archer-mage.md`](class-abilities-archer-mage.md)) | depends on abilities | Design-first content that this framework must be able to express |

---

## Tuning Knobs

| Knob | Where | Effect | Notes |
|---|---|---|---|
| `Cooldown` | `AbilityDefinition` | Seconds before the slot can be cast again | Default 1; all bound abilities use 1 |
| `Costs[]` (`value`, `statType`) | `AbilityDefinition` | Price of a cast, HP and / or Mana | Do not use `Coin` (AB-C9) |
| `ActivationType` | `AbilityDefinition` | `Active` (press) or `Hold` (channel until release) | `Passive` has no behaviour (AB-D6) |
| `MaxHoldTime` | `AbilityDefinition` | Clamp of the hold timer; enemy hold length | Has no gameplay effect for the player today (AB-H4, AB-H5) |
| `Effects[]` order | `AbilityDefinition` | Execution order and resource priority | A balance decision (AB-E4) |
| `AnimatorOverride` | `AbilityDefinition` | Clips of the cast; their events set how fast the phases advance and how often a hold dispatches | AB-L6 |
| `Costs[]`, `SubConditions[]` | effect asset | Tier price / tier condition | **Do not author** until tiers exist (AB-C7) |
| `Recipient` | Delivery effect asset only | Whose hurtbox becomes `ctx.Target` for the Delivery's Payloads; a Payload has no `Recipient` | AB-E5 `[PLANNED]` — code still has the field on every effect (pending, not scheduled) |
| `SubEffects[]` | Delivery effect asset (spawn effects, `SelfApplyEffect`) | On-hit effects — Payloads only | AB-E6, AB-E15 |
| `baseDamage`, `scalingStat`, `coefficient` | `DamageEffect` (SubEffect of the spawn effect) | Damage per hit | `baseDamage + coefficient × stat`; 0 = flat (AB-S7) |
| `SpawnOffset`, `Lifetime` | spawn effect asset | Spawn distance in front of the caster (projectile); seconds until despawn | `Lifetime` 0 on a summon = no timed despawn (AB-S8) |
| `Prefab` / `summonPrefab` | `SpawnSummonEffect` | Telegraph / payload | AB-S4 |
| `speed`, `targetMask`, `blockMask` | projectile prefab (`SpawnProjectileBase`) | Flight speed; what it hits; what stops it | `pierceCount` is not read |
| `radius`, `layerMask`, `maxTargets` | `DamageArea` prefab (Lightning) | Strike area, what it hits, cap on colliders per strike | |
| `arrowRadius`, `enemyMask`, `maxTargetsPerPoint`, impact waves | `DamagesInManyPos` prefab (RainArrows) | Rain Arrows pattern per direction | Damage is the ability's `DamageEffect` (`damagePerArrow` removed 2026-11-25) |
| `statModifier`, `duration` | `BuffDebuffStatsForDuration` | Which stats change, by how much, for how long | |

---

## Acceptance Criteria

Format: **Given / When / Then**, with numbers. Use a Paladin unless stated. "Test today" says whether
the criterion can be checked on the current build; criteria on OPEN rules are listed separately and
must not be used as pass / fail until the owner answers.

### A. Gate, cost and cooldown — CONFIRMED / AS-BUILT

| ID | Criterion | Rule | Test today |
|---|---|---|---|
| AC-01 | Given Mana = 14, when Consecrate (`2`, 15 Mana) is pressed, then no cast animation plays, Mana stays 14, no rune or lightning spawns, and the hotbar shows no cooldown | AB-G2, AB-G4 | Yes |
| AC-02 | Given Mana = 15, when Consecrate is pressed, then the cast runs and Mana = 0 after the Start phase | AB-G3, AB-C1 | Yes |
| AC-03 | Given Mana = 100, when Blessing (`3`, 10 Mana) is cast to completion, then Mana = 90 — the cost is charged exactly once | AB-C1 | Yes |
| AC-04 | Given HP = 39 and Mana = 100, when Avatar of Light (`4`, 40 HP + 50 Mana) is pressed, then nothing happens and HP = 39, Mana = 100 | AB-G2 | Yes |
| AC-05 | Given HP = 100 and Mana = 49, when Avatar of Light is pressed, then nothing happens and HP = 100, Mana = 49 (no partial payment) | AB-G2 | Yes |
| AC-06 | Given HP = 100 and Mana = 100, when Avatar of Light is cast, then HP = 60 and Mana = 50 | AB-C1 | Yes |
| AC-07 | Given Consecrate has just reached its Do phase, when `2` is pressed again while the player stands idle for less than 1.0 s, then nothing happens; pressed after 1.0 s of idle time, it casts | AB-CD1, AB-CD6 | Yes |
| AC-08 | Given Consecrate is on cooldown, when Blessing (`3`) is pressed, then Blessing casts — one slot's cooldown does not block another | AB-CD2 | Yes |
| AC-09 | When any ability reaches its Do phase, then the hotbar slot for that ability starts a cooldown display of `Cooldown` seconds (1 s for every Paladin ability) | AB-CD5 | Yes |
| AC-10 | Given a slot with no ability bound (use `BaseData.asset`), when its key is pressed, then nothing happens and no error is logged | AB-G1 | Yes |
| AC-11 | Given a cast is in progress, when another ability key is pressed, then it is ignored and does not fire after the cast ends | AB-G5 | Yes |
| AC-12 | Given a cast is in progress, when WASD is held, then the player does not move until the cast ends | AB-L7 | Yes |
| AC-13 | *Build behaviour only — superseded as a requirement by AC-44 (owner decision 2026-11-13).* Given a cast is in progress, when the player takes a non-lethal hit, then HP drops by the hit and the cast still completes (effect applied, cooldown started) | AB-L7 | Yes — expected to change |
| AC-14 | Given the Paladin is picked again at the Champion pedestal while an ability is on cooldown, then that ability is castable immediately | AB-D5 | Yes |

### B. Life cycle and holding — CONFIRMED / AS-BUILT

| ID | Criterion | Rule | Test today |
|---|---|---|---|
| AC-15 | For one cast of an `Active` ability, the phase order logged is Start, Cast, Do, Exit, each exactly once | AB-L1, AB-H1 | Yes (debug log or `AbilityHolder` Inspector) |
| AC-16 | For an `Active` ability, holding the key down for 3 s or tapping it gives the same result: one cast | AB-H1 | Yes |
| AC-17 | Given Blessed Slash (`1`, Hold) is pressed and the key is kept down for 2 s, then no slash is spawned during those 2 s; when the key is released, exactly one slash is spawned | AB-H2, AB-L3 | Yes |
| AC-18 | Given Blessed Slash is held for 2 s and released with Mana = 100 at the start, then Mana = 95 — the ability cost is charged once, not per loop (no effect costs are authored) | AB-C1, AB-C7 | Yes |
| AC-19 | In every effect asset under `Assets/SO/Skill/`, `Costs` and `SubConditions` are empty | AB-C7 | Yes (asset scan) |
| AC-20 | Given an ability with effects `[A, B]`, then A's spawn / log precedes B's in both the Cast and Do phases; with the list reordered to `[B, A]`, B precedes A | AB-E4 | Yes (test asset) |
| AC-21 | `[PLANNED]` Given a `Hold` ability whose effect has a cost the caster cannot pay, when it is cast, then the effect still applies once at its default level, nothing is charged for the effect, and the ability fires without waiting for the key release | AB-C5, AB-C6 | No — needs a test asset; untested design (BUG-089 reopen list, gap 2) |

### C. Effects and spawned objects — CONFIRMED / AS-BUILT

| ID | Criterion | Rule | Test today |
|---|---|---|---|
| AC-22 | Given a TrainingDummy with Defense = 0 in front of the Paladin, when Blessed Slash hits it, then it loses exactly 30 HP, whatever the Paladin's PhysicalDamage or MagicDamage | AB-S3 | Yes |
| AC-23 | Given two enemies in a line, when Blessed Slash is fired along the line, then only the nearer one loses HP and the slash disappears on it | AB-S2 | Yes |
| AC-24 | Given a wall between the Paladin and an enemy, when Blessed Slash is fired, then the slash disappears at the wall and the enemy loses 0 HP | AB-S2 | Yes |
| AC-25 | When Blessed Slash is released, then the slash appears 0.8 units from the player in the aim direction taken at the key press, and travels at 15 units / s | AB-S2, AB-G8 | Yes |
| AC-26 | When Consecrate is cast, then a rune circle appears at the mouse position taken at the key press **before** the lightning, and the lightning appears at the same position — two objects, in that order | AB-S4, AB-E2 | Yes |
| AC-27 | Given a TrainingDummy with Defense = 0 within 2 units of the strike point and a Paladin whose MagicDamage is *M*, when the Consecrate lightning strikes, then the dummy loses exactly `30 + M` HP per strike event | AB-S6 | Yes — closes BUG-072 if it passes |
| AC-28 | Given a TrainingDummy more than 2 units from the strike point, when the lightning strikes, then it loses 0 HP; Mana is still spent and the cooldown still starts | AB-S5 | Yes |
| AC-29 | Given the Stats panel is open, when Blessing is cast, then PhysicalDamage and STR rise for 3 s (STR by exactly 20) and return to their previous values afterwards | AB-E7 | Yes |
| AC-30 | Given Blessing is cast twice 1.5 s apart, then STR is +40 between the second cast and the first expiry, +20 until the second expiry, then back to base | AB-E7, EC-19 | Yes |
| AC-31 | Given Avatar of Light is cast, then MagicDamage is higher by 100000 for 20 s and returns to its previous value afterwards | AB-E7 | Yes |
| AC-32 | Given Avatar of Light is active, when Consecrate strikes a Defense-0 dummy, then the damage uses the buffed MagicDamage (`30 + M + 100000`) | AB-S6 | Yes |
| AC-33 | Casting Blessing or Avatar of Light changes current HP and Mana only by the cost — the "recovery" effect in each restores nothing | AB-E7 (BUG-117) | Yes — expected to change when BUG-117 is fixed |
| AC-34 | Given a slash hits a collider on layer `Enemy` that has no `INegativeReceiver`, then the slash disappears, nothing is damaged and no error is logged | AB-S1 | Yes (test object) |
| AC-49 | Blessing and Avatar of Light, now cast through `SelfApplyEffect` (2026-11-26), give exactly the results of AC-29, AC-30, AC-31 and AC-33 on the caster, and no warning is logged | AB-E17 | Yes — not run yet |
| AC-50 | Given an enemy at 0 HP still playing its death animation, when a projectile carrying a `BuffDebuffStatsForDuration` hits it, then no modifier is added to it (its stats in a debugger do not change) | AB-E19 | Yes — not run yet |

### D. Enemy (dormant) and boss

| ID | Criterion | Rule | Test today |
|---|---|---|---|
| AC-35 | Every `EntityData` asset has an empty `abilityBindings` list | AB-N2 | Yes (asset scan) |
| AC-36 | `[PLANNED]` Given an enemy with an `EntityAbilityHolder`, an `Active` ability and a target in attack range, then it casts the ability before using its weapon, pays the cost from its own Mana / HP, and does not cast again until `Cooldown` seconds of ticking time have passed | AB-N1, AB-N3 | No — no enemy is set up for it |
| AC-51 | Given a `BossData` with more than four `Skills`, when the boss is equipped, then every skill can be ready and cast, and the player's hotbar still shows exactly four boxes | AB-N9, AB-D4 | Partly — EditMode `BossDecisionTests` covers equipping; casting needs Play Mode |

### E. Criteria waiting on an owner decision — do not use as pass / fail

| ID | Observation on the current build | Open rule |
|---|---|---|
| — | *None left.* The three questions still open (OQ-4 `TryCast()` stacking, OQ-9 enemy hold, OQ-12 `Passive`) have no live content to observe |

(AC-O1 … AC-O6 were all decided on 2026-11-13 and moved to section F: AC-37, AC-38, AC-41, AC-42, AC-43, AC-46.)

### F. Decided by the owner on 2026-11-13 — design is fixed, code not changed yet

A failure here is the known gap between the decision and the current build, not a new defect.
Report it against the rule, once.

| ID | Criterion | Rule | Result expected on the current build |
|---|---|---|---|
| AC-37 | Given HP = 40 and Mana = 100, when Avatar of Light (40 HP + 50 Mana) is pressed, then nothing happens and HP = 40, Mana = 100. Given HP = 41, the cast runs and HP = 1 | AB-C3 | **Fails** at HP = 40: the cast runs, HP = 0, the player stays alive (NOTE-20261113-6) |
| AC-38 | Given Consecrate has just reached its Do phase (cooldown 1 s), when the player attacks continuously for 3 s and then presses `2`, then Consecrate does not cast: the cooldown did not count during the attacks | AB-CD3 | Expected to pass (code read, not run) |
| AC-39 | Given any ability with `Cooldown` = *X*, then the time from its Do phase until it can be cast again is *X* s (± 1 frame) of time spent in Idle, Move and the ability state; time spent dashing, attacking, taking damage, picking up or interacting is added on top | AB-CD3 | Expected to pass (code read, not run) |
| AC-40 | Given a spawn effect authored with `baseDamage` = *B*, scaling stat *S* and coefficient *k*, when it hits a Defense-0 target, then the target loses exactly `B + k × S` HP; with *k* = 0 it loses exactly *B* | AB-S7 | Testable since 2026-11-25 (`DamageEffect`). Not run yet |
| AC-41 | Given the player dies after the Start phase and before the Do phase of a cast, then the ability cost stays spent, no effect is applied and the ability is not on cooldown after respawn | AB-L8 | Passes (hard to time by hand; use a debug kill) |
| AC-42 | Given the player is in a sword swing (or any state other than Idle / Move), when `2` (Consecrate) is pressed with enough Mana, then nothing happens: no cast now or later, Mana unchanged, no cooldown, and the swing animation is not altered | AB-G7 | **Fails**: no cast, but the character's animation set is swapped mid-swing (NOTE-20261113-7) |
| AC-43 | Given Blessed Slash is held, when the mouse is moved to a new direction and the key is released, then the slash flies in the direction aimed **at release** | AB-G8 | **Fails**: it flies in the direction aimed at the press (NOTE-20261113-13) |
| AC-44 | Given a cast is in progress and the cost is already paid (after the Start phase), when the player takes a non-lethal hit before the Do phase, then the cast stops, no effect is applied, the cost stays spent and the ability **is on cooldown for its full `Cooldown`** (1 s for Consecrate). Given the hit lands before the Start phase, the cast stops, nothing was spent and the ability is **not** on cooldown — it can be pressed again at once. The same holds for an enemy hit while casting | AB-L7 | **Fails**: the cast completes (this replaces AC-13, which describes the build). Enemy half not testable (AB-N2) |
| AC-45 | Given a `Hold` ability with `MaxHoldTime` = 1.2 s: held 0.6 s then released → the effects receive `HoldTime` = 0.6, `HoldRatio` = 0.5; held 3 s then released → `HoldTime` = 1.2, `HoldRatio` = 1.0, and the ability did not fire by itself at 1.2 s | AB-H4, AB-H5 | **Fails / not testable**: both values are always 0 (BUG-083) and no bound ability has `MaxHoldTime > 0`. The "did not fire by itself" half passes |
| AC-46 | Given an Archer (keys `1`-`3`) or a Mage (keys `1`-`4`), when the key is pressed, then the cast animation plays, HP and Mana are unchanged, nothing is spawned, and the slot is on cooldown for 1 s | AB-K1 | **Retired 2026-12-04** — all classes carry authored kits; replaced by the per-ability checks of the kit specs (QA-ABL-01 … -05) |
| AC-47 | `[PLANNED]` Given an enemy that casts a damaging ability at the player, then the player loses HP and no other enemy does | AB-N7 | **Not testable**: no enemy has an ability (AB-N2); every prefab targets `Enemy` |
| AC-48 | Every spawned ability object is gone from the scene (returned to the pool) after one of: it hit something, its `Lifetime` ran out, or its animation finished. After casting Consecrate 10 times and waiting 10 s, no `RuneCircle` or `Lightning` instance is active | AB-S8 | To be run — not verified statically. Rain Arrows is expected to fail (BUG-109 item 2) |

---

## Open Questions

The owner reviewed this list on 2026-11-13. A struck-through row is **decided**: the first cell
names the decision and the rule that now carries it, and the rule text is authoritative — the
"Options" and "Recommendation" cells are kept only as the record of what was asked. Three rows are
parked and still open: **OQ-4** (pending), **OQ-9** (deferred until the demo is done — raise it
again then) and **OQ-12** (deferred). **OQ-19** (added 2026-12-02) has its direction chosen but is not
scheduled.

| # | Question | Options | Recommendation |
|---|---|---|---|
| ~~OQ-1~~ ✅ **decided 2026-12-29: (b)** → AB-CD3 (replaces (a) of 2026-11-13, AB-CD4 withdrawn) | Should cooldowns (and hold timers) count in every state, or only in Idle / Move / ability state as today? (AB-CD3, AB-CD4) | (a) Count always, from one place (the holder's own update) · (b) Keep as is and document "attacking pauses cooldowns" as a mechanic · (c) Count always except while dead | **(a)** (recommended in 2026-11, not kept). A cooldown the HUD shows as "1 s" should take 1 s. The current pause is invisible to the player and makes the hotbar display wrong |
| ~~OQ-2~~ ✅ **decided 2026-11-13: (a)** → AB-C3 | Can an HP cost kill, and what is the minimum HP to cast? (AB-C3, AB-G3) | (a) Require `HP > cost` — the cast can never reduce HP to 0 · (b) Allow `HP >= cost` and let the cost kill (route it through damage / death) · (c) Allow it but leave 1 HP | **(a)**. One-character change in the gate for HP costs only, and it removes the "alive at 0 HP" state. Keep `>=` for Mana |
| ~~OQ-3~~ ✅ **decided 2026-11-13: (a)** → AB-L8 | Cost is paid at the Start animation event; cooldown starts at Do. If the caster dies in between, the cost is lost. Accept? Should anything other than death be able to interrupt? (AB-L8) | (a) Accept, no refund · (b) Pay at Do instead of Start · (c) Refund on interruption | **(a)**, written down as intended. It only happens on death today, where a refund is meaningless. Revisit if stagger / interrupt is ever added |
| **OQ-4** ⏸ **pending (owner, 2026-11-13)** — `TryCast()` is reserved for the stacking logic of held effects and sub-effects; that design is not settled | May a `TryCast()` override have side effects? (AB-E3) | (a) No — move the telegraph out of `TryCast()` into an explicit cast-phase hook · (b) Yes, but only cosmetic ones (telegraphs, VFX, sound), never damage or resources, and at most once per cast · (c) Yes, unrestricted | **(b)**. It keeps Consecrate as is, and "once per cast" removes the repeated telegraph on held abilities and on enemies. Also decide here whether a refused tier should still show the telegraph (BUG-089 gap 7). *2026-11-26 (session, not decided):* the stacking of on-hit statuses is being decided with the status registry — one entry per status key, a new application replaces the entry with the same key; candidate keys `StatusType`, effect asset, `(AbilityInstance, effect asset)`, `AbilityInstance` alone. Owner leaning `AbilityInstance`; also open: floor / cap (SD-05), tick phase on refresh. Blocks AB-E20. *2026-11-26 (owner):* the Casting phase is the **power build-up** phase — `TryCast` must not spawn / apply; `SpawnSummonEffect.TryCast`'s `base.Apply` is commented out (it doubled every summon hit) until the Casting flow is redesigned. *2026-11-28 (owner):* the status-stacking part is **decided** → AB-E22 (key `(AbilityInstance, effect asset)`, same key refreshes the time, other keys stack, limits after the demo). Still open here: the `TryCast()` side-effect question above |
| ~~OQ-5~~ ✅ **decided 2026-11-13: (b)** hold freely, value = time held capped at `MaxHoldTime`, measured at release → AB-H4, AB-H5 (BUG-083 is the fix) | What is holding for, on the player side? What should `HoldTime` / `HoldRatio` mean and when are they measured? Should the ability release by itself at `MaxHoldTime`? (AB-H4, AB-H5, BUG-083) | (a) Charge: measure at release, effects scale by `HoldRatio`, auto-release at `MaxHoldTime` · (b) Charge without auto-release (hold at full charge as long as wanted) · (c) Channel only: remove the two fields | **(a)** for charge abilities such as Hawk Eye (`MaxHoldTime` 1.2 s in the design-first GDD). It needs BUG-083 fixed first. Decide (b) vs (a) per ability if needed |
| ~~OQ-6~~ ✅ **decided 2026-11-13:** `Hold` or `Active` is the designer's choice per ability → AB-H6 | Is Blessed Slash meant to be `Hold`? It has `MaxHoldTime = 0` and nothing to charge. (AB-H6) | (a) Make it `Active` · (b) Keep `Hold` and give it a charge (damage or range by `HoldRatio`) · (c) Keep as is | **(a)** until OQ-5 is implemented; then (b) if a charged slash is wanted |
| ~~OQ-7~~ ✅ **decided 2026-11-13: (a)** → AB-S7 | How should ability damage scale with the caster? (AB-S7) | (a) Each spawn effect names a scaling stat and a coefficient: `damage = baseDamage + coefficient × stat` · (b) Projectiles add PhysicalDamage, summons add MagicDamage · (c) Flat damage everywhere | **(a)**. It covers Paladin (physical) and Mage (magic) with one rule, and matches the code comment "need fix to flexible stat type". Rain Arrows should then deal damage through the effect callback so it follows the same rule and can carry on-hit effects. Also decide whether the hit position passed to the receiver should be the strike point rather than the caster's position |
| ~~OQ-7b~~ ✅ **decided 2026-11-13: (a)**, and (b) if it is not complicated → AB-S10 | Split out of OQ-7, not decided with it: which position is handed to the receiver as the attack position (it sets the direction of the hit reaction) — the caster's position at the key press (today, AB-S3 / AB-S6) or the point where the projectile / strike actually landed? | (a) The caster's position (today) · (b) The projectile's position at impact / the centre of the strike | **(b)**. An enemy hit by a lightning strike behind it should react away from the strike, not away from the player |
| ~~OQ-8~~ ✅ **decided 2026-11-13:** an enemy's ability hits the player → AB-N7 | When an enemy casts, who can its projectile / summon hit? (AB-N7, AB-S9) | (a) Target layers are chosen by the caster's side at spawn time · (b) Separate prefabs per side (player version, enemy version) · (c) Enemies never use these abilities | **(a)**. One asset per ability stays true (AB-N1). Not urgent while AB-N2 holds |
| **OQ-9** ⏸ **deferred (owner, 2026-11-13)** — enemies do not use abilities in this phase; **raise again once the demo is done** | An enemy hold runs the Cast step exactly twice; a player hold runs it once per animation event. Should they match? (AB-N5, AB-C8) | (a) Enemy: one Cast step, wait `MaxHoldTime`, then Do · (b) Enemy: repeat the Cast step on a fixed interval while waiting · (c) Leave as is | **(a)**. Simplest to reason about and to test; decide together with OQ-4 |
| ~~OQ-10~~ ✅ **decided 2026-11-13: (a)** empty on purpose in this phase → AB-K1 | Archer and Mage bind empty shells while the `(GDD)` assets with numbers are bound to nothing. Which set is the truth, and what should QA test? (AB-K1) | (a) Shells are intentional until Phase 2; QA skips Archer 1-3 and Mage 1-4 · (b) Bind the `(GDD)` assets now as temporary content · (c) Delete one of the two sets | **(a)** now, with (b) as soon as the placeholder prefabs are acceptable. Either way, record the decision in `class-abilities-archer-mage.md` |
| ~~OQ-11~~ ✅ **decided 2026-11-13: (a)** temporary test values, kept for now → AB-K2 | What are the real Paladin numbers? Every cooldown is 1 s, Avatar of Light gives +100000 MagicDamage for 20 s on a 1 s cooldown, Blessing gives +200 % PhysicalDamage. (AB-K2) | (a) Treat as placeholders and tune against the ±15 % target in `class-abilities-archer-mage.md` · (b) Confirm as intended | **(a)**. QA should not derive balance cases from these values until tuned |
| **OQ-12** ⏸ **deferred (owner, 2026-11-13)** — `Passive` = innate effect; design not decided in this phase | What is `Passive`? (AB-D6) | (a) Out of scope: mark the value "not supported" · (b) Design it: effects applied on equip, no key, no cooldown | **(a)** for the demo |
| ~~OQ-13~~ ✅ **decided 2026-11-13: (b)** not restored → AB-L9 | Should the player's animator controller be restored after a cast, as the enemy's is? (AB-L9) | (a) Yes, restore the character's own controller on leaving the ability state · (b) No — the next weapon / ability override replaces it anyway | **(a)**, for symmetry and so an ability's clips can never leak into movement or attack animation |
| ~~OQ-14~~ ✅ **decided 2026-11-13: (a)** abilities activate only in Idle / Move → AB-G7 | What should a press outside Idle / Move do? (AB-G6, AB-G7) | (a) Reject it before the gate — nothing changes · (b) Buffer it and cast when the current action ends (as attacks are buffered) · (c) Leave as is | **(a)** as the minimum (it removes the animator swap); **(b)** if ability buffering is wanted for feel |
| ~~OQ-15~~ ✅ **decided 2026-11-13:** aim is taken at key release → AB-G8 | Is aim locked at the key press or taken at release for a held ability? (AB-G8) | (a) Lock at press (today) · (b) Re-read aim at the Do phase · (c) Per ability | **(b)**. A held, aimed ability that ignores where the player is aiming on release feels wrong; it comes almost free with the BUG-083 fix |
| ~~OQ-16~~ ✅ **decided 2026-11-13: (a)** → AB-D5 | Cooldowns reset to 0 on a class pick and on respawn (AB-D5). Accept? | (a) Accept · (b) Carry cooldowns over | **(a)** |
| ~~OQ-17~~ ✅ **decided 2026-11-13:** three ways — on hit, on lifetime end, on an animation-end event → AB-S8 | Who is responsible for removing a summon object when `Lifetime = 0`? (AB-S8) | (a) Rule: every summon prefab releases itself from its last animation event (`DespawnOneSelf()`) · (b) Rule: `Lifetime` must be greater than 0 on every summon effect | **(a)** plus fixing BUG-109 item 2, so one rule covers telegraphs and payloads |
| ~~OQ-18~~ ✅ **decided 2026-11-13: (b)** a hit interrupts; a cost already paid stays spent → AB-L7 | A cast cannot be interrupted by damage (AB-L7). Intended "commitment with super-armour", or should a hit cancel it? | (a) Intended · (b) Hits interrupt (then OQ-3 needs a refund rule) | **(a)**. It matches the "committed" combat pillar and avoids a refund rule |
| **OQ-19** 🧭 **direction chosen, not scheduled (owner, 2026-12-02, daily-review A20261201-5)** — no current skill needs it | With `Recipient` only on Delivery (AB-E5) and no Delivery inside a Delivery (AB-E15), how does an ability damage the target **and** heal the caster in the same hit (life steal, heal = % of the damage dealt)? | (a) A **new Delivery type derived from `DeliveryEffectBase`** with **two recipient lists** (e.g. `TargetEffects` and `CasterEffects`); on every hit both lists run — `TargetEffects` with `ctx.Target` = the character hit, `CasterEffects` with `ctx.Target` = the caster's hurtbox · (b) Allow an on-hit `SelfApplyEffect` inside `SubEffects` (exception to AB-E15) · (c) Keep a `Recipient` on Payloads (AB-E18, withdrawn) | **(a) chosen by the owner.** Payloads stay `Recipient`-free and flat. Still to design when a skill needs it: how a caster-side Payload reads the result of the target-side one (heal = % of damage) |

---

## Rule index

| Tag | Count | Rules |
|---|---|---|
| CONFIRMED | 47 | AB-D1, D3, D4, D5 · AB-G2, G7, G8 · AB-L7, L8, L9 · AB-H2, H4, H5, H6 · AB-C3, C4, C5, C6, C7 · AB-CD3 · AB-E2, E4, E5, E8, E12, E13, E14, E15, E16, E17, E19, E20, E21, E22 · AB-S1, S4, S7, S8, S10, S11, S12 · AB-N1, N2, N7, N9 · AB-K1, K2 |
| ↳ of which `[PLANNED]` | 9 | Decided, **code does not follow yet**: AB-G7 (Idle / Move only), AB-G8 (aim at release), AB-L7 (a hit interrupts), AB-H5 (hold value at release, BUG-083), AB-C3 (`HP > cost`), AB-N7 (enemy ability hits the player), AB-E8, AB-E14 (status & stat effects, 2026-11-25), AB-E5 (`Recipient` only on Delivery, 2026-12-02) |
| AS-BUILT | 36 | AB-D2, D7 · AB-G1, G3, G4, G5, G6 · AB-L1…L6 · AB-H1, H3 · AB-C1, C2, C8, C9 · AB-CD1, CD2, CD5, CD6 · AB-E1, E6, E7 · AB-S2, S3, S5, S6, S9 · AB-N3, N4, N5, N6, N8 |
| OPEN | 2 | AB-D6 (`Passive`, deferred) · AB-E3 (`TryCast()` side effects / stacking, pending) |
| WITHDRAWN | 5 | AB-E9, E10, E11 (status on the ability / passed by context / impact from status — withdrawn 2026-11-28; text kept) · AB-E18 (Payload keeps its `Recipient` — withdrawn 2026-12-02; text kept) · AB-CD4 (cooldown counts in every state — withdrawn 2026-12-29; text kept) |
| **Total** | **90** | 2026-12-29: AB-CD4 withdrawn, AB-CD3 AS-BUILT → CONFIRMED; AB-N9 added (boss abilities), AB-D4 rewritten (slots are player-only; AS-BUILT → CONFIRMED). 2026-12-02 (daily-review A20261201-5): AB-E5 rewritten (`Recipient` only on Delivery; AS-BUILT → CONFIRMED `[PLANNED]`), AB-E18 withdrawn, EC-20 removed, OQ-19 added (life steal, direction chosen, not scheduled). AB-E22 (status registry) added on 2026-11-28. AB-E21 and AB-S12 added on 2026-11-28 (Max HP change, caster stats read at hit); AB-E9…E11 withdrawn the same day (kept, counted under WITHDRAWN). AB-E15…E20 added on 2026-11-26 (Delivery / Payload, `SelfApplyEffect`, dead guard, cleanup on disable). AB-S11 added and AB-S7 implemented on 2026-11-25 (`DamageEffect`). AB-E8…E14 added on 2026-11-25 (status & stat effects). AB-S10 was added on 2026-11-13 for OQ-7b. **3 questions remain**, all parked by the owner: OQ-4 (pending — `TryCast()` stacking design), OQ-9 (deferred — enemy hold, raise again after the demo), OQ-12 (deferred — `Passive`). Decided 2026-11-13: OQ-1, 2, 3, 5, 6, 7, 7b, 8, 10, 11, 13, 14, 15, 16, 17, 18 |
