# Changelog — `character-system.md`

Change log for [`design/gdd/character-system.md`](../character-system.md). The document itself is the **current official version**;
this file records **when** it changed, **what** changed (**from → to**) and **why**. Newest first.

Built 2026-10-05 from `git log --follow` and the per-document trail in `docs/CHANGELOG-DOCS.md`.
Where neither source states a reason, the entry says so instead of guessing. From 2026-10-05 on,
append entries by hand (template in `docs/systems/README.md`).

## 2026-12-04 — daily-review A20261203-18: dash entry points, Stun note, death states
- Dash section: both dash entry points must test `CanDash` (DEC-008 R3 amended); the `:78` branch has no test today (BUG-139). Stun block not applicable until a Stun ability exists (DEC-014 = B).
- Edge case "`EntityDeathState` called": `EntityBasicState` / `EndRangeTrigger` → `EntityState`, emit once on `OnActivate`, `Status` cleared; `PlayerDeathState` emits once on `AnimationOnAction` (`071a405f`). Owner approval 2026-12-04.

## 2026-12-02 — daily-review A20261201-6: hit knockback rule
- Damage Rule gains a Knockback subsection: owned by the shared hurtbox (`NegativeReceiverBase.OnDamaged`), player and enemies; push = victim − attacker (away); hurt animation faces the attacker (separate vector); 0.3 u over 0.1 s tuning knob; bosses not pushed; no push on a lethal hit. State tables, Formulas, Edge Cases, Tuning Knobs and AC updated. Owner approval 2026-12-02. Code: BUG-133 open, push not effective yet.

## 2026-10-09 — Edge-case table re-synced (doc-sync --auto)
- **Commit:** branch `pm/doc-sync-2026-10-09` (base `sprint-17` `cdf68555`)
- **From → To:** `EntityStatsSO.ModifiersAmor` "[BUG — still open, 12 weeks]" (`EntityStatsSO.cs:45`) → RESOLVED. The file was deleted in `b0512f4` (NEW-2).
- **From → To:** "Entity health ≤ 0 … unreachable, two disconnected stores" → RESOLVED. Damage now goes `EntityNegativeReciver` → `EntityVitalStats`, and `EntityBasicState` reads `EntityVitalStats` (BUG-053 fixed).
- **From → To:** "the enum has 20 values" → 24 values at `sprint-17` `cdf68555`.
- **Why:** the claim sweep found the citation pointed at a deleted file. The rows had been stale since the 2026-09 entity refactor.
- **Bugs:** NEW-2, BUG-053

## 2026-09-11 — docs: full documentation/code re-synchronisation against HEAD 6d6a8e4
- **Commit:** `bbfb3028` (+25 / −1 lines)
- **Sections touched:** “Character System Design”, “Dependencies”
- **From → To:** (nothing) → `` > **⚠️ Partially superseded 2026-09-11 — the health/stat model below predates the Sprint 12 refactor.** ``
- **From → To:** `` | **Skill/Ability** (`Assets/Script/Skill_Ability/`) | `ActivateSkill` SO provides ability lifecycle; `AbilityHolder` drives it | Character … `` → `` | **Skill/Ability** (`Assets/Script/System/Skill_Ability/`) | `ActivateSkill` SO provides ability lifecycle; `AbilityHolder` drives it | … ``
- **Why:** commit message: “docs: full documentation/code re-synchronisation against HEAD 6d6a8e4”

## 2026-08-22 — chore: park the Skill Enhance ability framework under prototypes/
- **Commit:** `eda31a1e` (+1 / −1 lines)
- **Sections touched:** “Dependencies”
- **From → To:** `` | **Event Manager** (`EventManager.cs`) | Corrected 2026-08-20 — `ON_PLAYER_DEATH` and `ON_ENEMY_DEATH` **now exist** (the enum has 18 … `` → `` | **Event Manager** (`EventManager.cs`) | Corrected 2026-08-20 — `ON_PLAYER_DEATH` and `ON_ENEMY_DEATH` **now exist** (the enum has 20 … ``
- **Why:** commit message: “chore: park the Skill Enhance ability framework under prototypes/”

## 2026-08-21 — docs: correct my own EventID count - the enum has 18 values, not 19
- **Commit:** `01459440` (+1 / −1 lines)
- **Sections touched:** “Dependencies”
- **From → To:** `` | **Event Manager** (`EventManager.cs`) | Corrected 2026-08-20 — `ON_PLAYER_DEATH` and `ON_ENEMY_DEATH` **now exist** (the enum has 19 … `` → `` | **Event Manager** (`EventManager.cs`) | Corrected 2026-08-20 — `ON_PLAYER_DEATH` and `ON_ENEMY_DEATH` **now exist** (the enum has 18 … ``
- **Why:** commit message: “docs: correct my own EventID count - the enum has 18 values, not 19”

## 2026-08-21 — docs(gdd): sync the descriptive sections of five GDDs with source
- **Commit:** `e1cd01f4` (+32 / −22 lines)
- **Sections touched:** “Character System Design”, “Player States”, “Enemy (Entity) States”, “Damage Rule”, “Edge Cases”, “Dependencies” …
- **From → To:** `` **Status**: In Design `` → `` **Status**: In Design (implementation-status claims corrected 2026-08-20) ``
- **From → To:** `` **Attack gate:** `PlayerBasicState` checks `IsAttack && WeaponHolder.Weapon != null && Weapon.CheckCanAttack(player)` each frame. The … `` → `` **Attack gate:** `PlayerBasicState` checks `inputHandler.IsAttack && weaponHolder.Weapon != null && weaponHolder.CanAttack()` each frame … ``
- **From → To:** `` | **Death** | health ≤ 0 **[BUG — not triggered; see Edge Cases]** | despawn | frozen | `` → `` | **Death** | health ≤ 0 **[BUG — unreachable; see Edge Cases]** | despawn | frozen | ``
- … 13 more hunks — `git show e1cd01f4 -- design/gdd/character-system.md`
- **Why:** commit message: “docs(gdd): sync the descriptive sections of five GDDs with source”

## 2026-05-19 — Add design documentation scaffold from brownfield onboarding
- **Commit:** `f8da1430` (+206 / −0 lines)
- **Changed (from → to):** document created (+206 lines)
- **Why:** commit message: “Add design documentation scaffold from brownfield onboarding”
