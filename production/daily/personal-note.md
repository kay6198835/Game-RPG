# Daily Summary — 2026-12-01 (Tue)

Date: 2026-12-01
Sprint: sprint-25
Branch: origin/feature/fix-bug-sprint-25
HEAD: e4c73b45 (before this note's commit)
Confirmed by owner: yes — 2026-12-01 23:40

## 1. Work done
| # | Item | Why | Commits / files | Status (done / partial / WIP / experiment) |
|---|---|---|---|---|
| 1 | Daily pipeline cut-over (pm-daily, dev-daily, daily-review) | New Dev → GD/PM → QA hand-off process | `3da4c5c4`, `25667476` | done |
| 2 | Repo cleanup; 3D source art moved out of `Assets/` into ignored `art-source/` | Smaller repo, no junk tracked | `7b4fdd9f`, `b2ab1dc9` | done |
| 3 | Hit knockback moved from `CharacterInputBase.OnTakeDamage` to `NegativeReceiverBase.OnDamaged`; direction flipped to push away from the attacker; `ApplyKnockback` split into `IMovement<TCore>` | BUG-133 (victim was pushed toward the attacker) | `6079d468` (`CharacterInputBase.cs`, `NegativeReceiverBase.cs`, `IMovement.cs`, `MainGamePlay.unity`) | done (not tested in Play Mode) |
| 4 | `ItemController.Interact` skips null effects with a warning; `ItemSpawner.objectPoolService` no longer serialized (VContainer injects it) | Follow-up of deleting the test item asset (null effect refs) | `6079d468` (`ItemController.cs`, `ItemSpawner.cs`) | done |
| 5 | Archer kit: 6 new `StatusType` values (buff: RapidFire 22, Longshot 24, Deadeye 26; debuff: Bleed 21, HuntersMark 23, Blind 25) + entries in `Status Status Config.asset`; Hawk Eye = SelfApply Delivery + 2 timed stat buffs; Piercing Shot = projectile Delivery + damage + timed debuff, new `Piercing Shot.prefab` | Build the Archer ability set on Abilities v2 | `e4c73b45` (amended from local `377945b0`, never pushed) | WIP |
| 6 | Deleted the old `(GDD)` ability folders for Archer (Hawk Eye, Rain Arrows) and Mage (Chain Lightning, Fireball, Meteor); deleted `Item/Comsuable/Test.asset`, `Stat/Test.asset`, `Slash FX/Test.controller` | Remove duplicate / test assets | `e4c73b45` | done |
| 7 | `AbilityDefinition` was made `abstract` (no concrete subclass existed, so all 12 ability assets incl. Paladin lost their script); reverted to concrete class with `[CreateAssetMenu]` | Mistake, reverted the same evening | `377945b0` (local) → reverted inside `e4c73b45` | done (reverted) |

## 2. Bugs touched
| Bug / note | What was done | Tested in Play Mode? | Confidence (high / medium / low) |
|---|---|---|---|
| BUG-133 | Knockback direction = victim position − attacker position; applied once in `NegativeReceiverBase.OnDamaged` | No | medium |
| BUG-132 | `Item/Comsuable/Test.asset` (nameless, sprite-less drop) deleted — owner proposes FIXED | No | high |

## 3. Pending
- S25-03 (BUG-122 remainder, BUG-086, BUG-065, death → Game Over) — not touched today; `PlayerDeathState.cs` unchanged since `49c58e35` (2026-11-19). Carried.
- Archer kit: Rain Arrows, Volley, Kick-back Trap effects not rebuilt yet; 4th Archer skill not chosen.
- `e4c73b45` is not pushed yet (branch ahead 1) — pushed together with this note.

## 4. Risk accepted
| Risk | Why accepted | Until |
|---|---|---|
| Mage and Archer abilities are untested and may be broken | Owner is actively reworking both kits | Archer / Mage kit rework done (owner will say) |

## 5. Changes to flow / rule / doc / design intent
- New daily pipeline rules and skills (`.claude/rules/handoff-protocol.md`, dev-daily / pm-daily / daily-review) — intended: yes — affects the whole process.
- Knockback now applied by `NegativeReceiverBase` (hurtbox pipeline), not by `CharacterInputBase` — intended: yes — affects Damage & Health (Designed) and the Abilities v2 GDD line "hurtbox pipeline (Defense, dead check, TakeDamage state, knockback)".
- 6 new Archer `StatusType` values — intended: yes — affects Abilities v2 / status effect docs (not listed there yet).
- **Proposed GDD change (owner):** `Recipient` should exist only on Delivery effects. Payload effects should not know who receives them; they apply to `AbilityContext.Target` only. This contradicts GDD `abilities-v2-system.md` AB-E5 / AB-E18 (CONFIRMED 2026-11-26: a Payload keeps `Recipient` so life steal = DamageEffect → Target next to a heal → Caster in one Delivery). If approved, life steal and similar caster-side payloads need their own Delivery (e.g. a SelfApply-style Delivery). Needs a `gdd` approval item.

## 6. Decisions made today
- Revert `AbilityDefinition` to a concrete class — making it abstract without subclasses broke every ability asset.
- Propose the Recipient-on-Delivery-only rule as a GDD change (see section 5).

## 7. Open questions / unsure
- 4th Archer skill mechanic — undecided. Candidates: Barbed Arrow (projectile + Bleed tick, uses existing effect types); Disengage Shot (back-dash + Blind arrow, movement inside an ability); Mark & Execute (HuntersMark, then bonus damage on a marked target, needs a new condition).
- Idea only, not scheduled: add a timed buff/debuff effect for vital stats (MaxHP / MaxMana).
- Idea only, not scheduled: rename stat effects to be more intuitive. Candidate names: `RecoveryReductionStatsEffect` → `InstantVitalChange`; `RecoveryReductionPerTimeForDuration` → `VitalChangeOverTime`; `BuffDebuffStatsForDuration` → `TimedStatModifier`; new vital buff/debuff → `TimedVitalModifier`.

## 8. For QA
- Please test: hit knockback direction (BUG-133) — hit an enemy as Paladin and get hit by an enemy; both victims must be pushed away from the attacker, not toward it.
- Known broken, do not report: Mage and Archer abilities (owner is reworking both kits).

## 9. Uncommitted / WIP
- None uncommitted. Archer kit in `e4c73b45` is WIP.

## 10. Tomorrow plan and blockers
- Plan: S25-04 BUG-130 dash soft lock; continue Archer kit; Play Mode check of BUG-133 knockback.
- Blockers: none.
