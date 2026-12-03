# Mage Kit Effects — Quick Spec and Dev Hand-off (2026-12-03)

Type: Tweak (quick-design). Owner approved the numbers on 2026-12-03.
Not stored under `design/` (GD/PM domain): this file is the Dev-side record for `/dev-daily`, which carries
it into `01-dev-report.md` as a **Design deviation** against `design/gdd/class-abilities-archer-mage.md`
(Mage kit M1–M4). The GDD update is an approval item for `/daily-review`.

## Why
The four Mage abilities were empty (`Effects: []`, cooldown 1 s). The owner wants a kit to test now, built
only from the effect classes that exist (DamageEffect, RecoveryReductionPerTimeForDuration,
BuffDebuffStatsForDuration, SpawnProjectileEffect, SpawnSummonEffect + DamageArea). GDD mechanics without code
(chain, stun, freeze, shatter, knockback, burning ground) are replaced for now.

## Reference values
- Mage at runtime is level 10 (`StatSheet.Level` reads `MageStats.asset` `level: 10`): MagicDamage (MD) 40,
  Mana 170, ManaRegen 2.6/s, HP 270. (Corrected 2026-12-03: the first draft used level 1 — MD 29.2, Mana 143 —
  so its "≈" values were low. Coefficients and assets are unchanged.)
- Enemy level 1 HP / Defense: FastSwarm 44/4, Assassin 62/4, RangedCaster 65/4 (Mana 242), Sniper 72/5,
  Scatter 105/8, TrashMelee 152/11, Brute 187/15, Tank 482/43; Elite (lv 8) 252/19; Boss (lv 30) 1080/112.
- Hit damage is mitigated by `100 / (100 + Defense)` (EntityNegativeReciver). Status ticks go straight to the
  vital (true damage) and are flat: a tick cannot scale with MagicDamage.
- A status re-applied by the same cast (key = AbilityInstance + effect asset) refreshes its end time and does
  not stack. The first tick lands when the status is applied.

## Rules and values
| Ability (asset) | Delivery | Payloads (Recipient = Target) | Area / targets | Cost / CD |
|---|---|---|---|---|
| Fireball | SpawnProjectileEffect → `MageFireball.prefab`, offset 0.7, speed 11, lifetime 0.82 s (≈ 9 u), no pierce | Damage `15 + 0.25 × MD` (≈ 25); Burn (11): HP −5 flat every 1 s × 5 ticks | single target | 0 / 0.6 s |
| Chain Lightning ("Thunderbolt") | SpawnSummonEffect at aim point → `MageThunderboltArea.prefab` | Damage `30 + 0.4 × MD` (≈ 46); ManaBurn (15): Mana −10 flat every 0.5 s × 6 ticks | r 1.2 / 8 | 15 Mana / 5 s |
| Frost Nova ("Frozen") | SpawnSummonEffect at aim point → `MageFrozenArea.prefab` | Damage `20 + 0.3 × MD` (≈ 32); Slow (1): MoveSpeed −30% (PercentAdd) 4 s; Exhaust (7): AttackSpeed −20% (PercentAdd) 4 s | r 1.5 / 12 | 20 Mana / 8 s |
| Meteor | SpawnSummonEffect at aim point → `MageMeteorArea.prefab` | Damage `80 + 2.0 × MD` (≈ 160) | r 3.0 / 16 | 50 Mana / 30 s |

Owner's first draft (kept for the record): Fireball 10 + 0.1 MD, Burn 5/1 s/5 s; Thunderbolt ? + 0.05 MD,
r 1, ManaBurn 5/0.5 s/3 s; Frozen ? + 0.1 MD, r 0.5, Slow/Exhaust 10% 5 s; Meteor 2 × MD, r 3. Changed because:
Fireball is the Mage's free basic damage (≈ 8 s to kill a TrashMelee with the draft numbers, ≈ 5 s now); a 0.05 coefficient
does not scale; a 30-mana drain is 12% of a RangedCaster pool; 10% slow is not visible; r 0.5 is half a
character; 2 × MD ≈ 80 is weak for a 30 s ultimate (now ≈ 160: one-shots every light enemy and a TrashMelee,
152 HP / Defense 11).

Mana budget: the first 30 s has ≈ 248 Mana (170 pool + 78 regen); 1 Meteor + 3 Frozen + 6 Thunderbolt costs
200. After that ≈ 78 Mana per 30 s, so skills are a choice and Fireball carries base damage. If that feels too
tight, tune Mage ManaRegen rather than the costs.

## Tuning knobs
| Knob | Default | Range |
|---|---|---|
| Fireball base / scale | 15 / 0.25 | 8–30 / 0.1–0.4 |
| Burn tick / interval / count | 5 / 1 s / 5 | 3–10 / 0.5–1 s / 3–6 |
| Thunderbolt base / scale | 30 / 0.4 | 15–40 / 0.05–0.5 |
| ManaBurn tick / interval / count | 10 / 0.5 s / 6 | 5–15 / 0.5–1 s / 4–8 |
| Thunderbolt radius / max | 1.2 / 8 | 0.8–2.0 / 4–12 |
| Frozen base / scale | 20 / 0.3 | 10–30 / 0.1–0.35 |
| Slow / Exhaust / duration | 30% / 20% / 4 s | 10–40% / 10–30% / 2–6 s |
| Frozen radius / max | 1.5 / 12 | 0.5–3.0 / 4–16 |
| Meteor base / scale | 80 / 2.0 | 0–110 / 1.0–2.5 |
| Meteor radius / max | 3.0 / 16 | 2.5–4.0 / 8–16 |

## Files
- Abilities (modified): `Assets/SO/Skill/Mage/Ability/{Fireball,Chain Lightning,Frost Nova,Meteor}/*.asset` —
  id (was empty), DisplayName, Cooldown, Costs, Effects.
- Effects (new): `Assets/SO/Skill/Mage/Ability/*/Effect/Mage * Effect.asset` (11 assets).
- Prefabs (new, placeholders): `Assets/Prefab/Particle Effect/Mage/`
  - `MageFireball.prefab` — copy of `MagicBolt.prefab` + `SpawnProjectileBase` (speed 11, target layer 6,
    block layer 10).
  - `MageThunderboltArea / MageFrozenArea / MageMeteorArea.prefab` — copies of `Lightning.prefab` (DamageArea,
    lightning clips with `Execute` + `DespawnOneSelf` events) with radius / maxTargets changed. Visuals are
    lightning for all three until real VFX exist.
- Written as YAML outside the Editor: open the project once and check the Console for import errors.

## Accepted risks (owner, 2026-12-03: "test first")
- AttackSpeed is read by no code: Exhaust is applied but has no gameplay effect.
- StatusType is stored on the receiver but read by no UI / VFX: statuses are invisible to the player.
- Burn and ManaBurn are the first assets that use `RecoveryReductionPerTimeForDuration`: tick path untested.
- The kit has no hard control (stun, freeze): the Mage's "area and control" identity is weaker than the GDD.
- Burn is flat and does not scale with MD: it falls off late game.

## For QA
- Fireball: one enemy takes `15 + 0.25 × MD` (after Defense), then −5 HP at t = 0, 1, 2, 3, 4 s; a re-hit
  refreshes Burn, does not stack it.
- Thunderbolt: every enemy within 1.2 u of the aim point (max 8) is damaged and loses 10 Mana every 0.5 s × 6.
- Frozen: every enemy within 1.5 u (max 12) is damaged; MoveSpeed −30% for 4 s, then back to normal.
- Meteor: every enemy within 3.0 u (max 16) takes `80 + 2 × MD`.
- Mana cost paid and cooldown as listed; Paladin and Archer abilities unchanged.

## Side finding (not in scope)
- `Assets/SO/Skill/Archer/Ability/Piercing Shot/Effect/Piercing Shot Debuff Stats For Duration.asset` has a
  modifier row `TargetStatType: 0` (STR), `ImpactType: 0` (Recovery), `Value: 0` on a Slow status.
