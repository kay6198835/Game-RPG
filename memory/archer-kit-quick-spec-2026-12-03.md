# Archer Kit Effects — Quick Spec and Dev Hand-off (2026-12-03)

Type: Tweak. Owner described the kit and approved the slots and numbers on 2026-12-03.
Dev-side record for `/dev-daily`: it goes into `01-dev-report.md` as a **Design deviation** against
`design/gdd/class-abilities-archer-mage.md` (Archer kit A1–A4 and the "Unbound shell" row). The GDD update
is an approval item for `/daily-review`. Built only from existing effect classes; no C# change.

## Owner description
- Hawk Eye: buff attack speed and move speed.
- Kick-back Trap: HP loss per second and slow.
- Volley: is the rain of arrows — damage every wave and a move-speed slow.
- Piercing Shot: one strong shot — spawns one projectile; payload is large damage and an armour (Defense) debuff.

## Reference values
- Archer at runtime is level 10 (`ArcherStats.asset` `level: 10`): PhysicalDamage (PD) 42, Mana 170,
  ManaRegen 2.6/s, MoveSpeed 3.2, AttackSpeed 0.95, HP 270.
- Enemy HP / Defense: see `mage-kit-quick-spec-2026-12-03.md`. Hit damage × `100 / (100 + Defense)`;
  status ticks are flat true damage. A re-hit from the same cast refreshes a status, never stacks it.

## Slots (`Archer.asset`)
| Slot | Ability | Change |
|---|---|---|
| 1 | Hawk Eye | unchanged binding |
| 2 | Kick-back Trap | unchanged binding |
| 3 | Volley | unchanged binding; now runs the rain-of-arrows delivery |
| 4 | Piercing Shot | **new** `Piercing Shot Ability.asset` (was `Rain Arrows.asset`) |

`Rain Arrows.asset` is unbound but kept; it still points at the same rain delivery and uses the Paladin
Consecrate animator override by mistake. `Volley.asset` and the new Piercing Shot ability use the Archer
overrides of the same name.

## Rules and values
| Ability | Delivery | Payloads | Cost / CD |
|---|---|---|---|
| Hawk Eye | SelfApplyEffect (`Hawk Eye Selt Apply Effect`) | **Haste** (2), 8 s: MoveSpeed +20%, AttackSpeed +30% (PercentAdd, Recovery) | 20 Mana / 18 s |
| Kick-back Trap | SpawnSummonEffect at the aim point → `Trap.prefab`; triggers on the enemy that steps in; trap lifetime 15 s | **Bleed** (21): HP −8 flat every 1 s × 5 (40 true); **Slow** (1): MoveSpeed −40% (PercentAdd) 3 s | 15 Mana / 8 s |
| Volley (rain) | SpawnSummonEffect at the aim point → `CircleSummon.prefab` → `DamagesInManyPos` (26 waves per direction, each enemy hit at most once per wave) | Damage `4 + 0.1 × PD` (≈ 8.2) per wave; **Slow** (1): MoveSpeed −25% 1.5 s, refreshed by each wave | 25 Mana / 10 s |
| Piercing Shot | SpawnProjectileEffect → `Piercing Shot.prefab`, speed 18, lifetime 0.6 s (≈ 11 u), offset 0.8 | Damage `60 + 1.5 × PD` (≈ 123); **ArmorBreak** (5): Defense −30% (PercentAdd) 6 s | 30 Mana / 12 s |

Why: Volley's prefab has 26 waves, so the per-wave hit is small (an enemy in the middle takes ≈ 8–12 waves,
≈ 65–100 damage). Piercing Shot is the burst button (≈ 111 on a TrashMelee) and the debuff lifts follow-up
hits. Mana: 170 pool + 78 per 30 s; one of each skill costs 90.

## Tuning knobs
| Knob | Default | Range |
|---|---|---|
| Haste move / attack speed / duration | 20% / 30% / 8 s | 10–30% / 15–50% / 5–12 s |
| Bleed tick / interval / count | 8 / 1 s / 5 | 4–12 / 0.5–1 s / 3–6 |
| Trap slow / duration / lifetime | 40% / 3 s / 15 s | 20–60% / 1.5–4 s / 8–20 s |
| Volley per-wave base / scale | 4 / 0.1 | 2–10 / 0.05–0.25 |
| Volley slow / duration | 25% / 1.5 s | 15–40% / 1–2 s |
| Piercing base / scale | 60 / 1.5 | 40–90 / 1.0–2.0 |
| ArmorBreak / duration | 30% / 6 s | 15–50% / 4–8 s |
| Costs / CDs | HE 20/18 · KT 15/8 · V 25/10 · PS 30/12 | — |

## Asset changes
- Hawk Eye: `Hawk Eye Effect Stats For Duration` → RapidFire (22) became Haste (2) with two rows, 8 s; the Might
  effect (`... For Duration 1.asset`) is unlinked from the SelfApply SubEffects (file kept); ability wired.
- Kick-back Trap: cost 5 **HP** → 15 Mana; the old DamageEffect (base 63, scaled with MagicDamage, AbilityName
  copied from Rain Arrows) is unlinked (file kept); new Bleed + Slow effects; summon Lifetime 0 → 15 s.
- Volley: wired to `Archer Spawn Rain Arrows Effect`; rain damage 10 flat → `4 + 0.1 × PD`; new Slow effect.
- Piercing Shot: new ability asset; damage was `10 + 5 × STR` → `60 + 1.5 × PD`; the debuff row (STR, Recovery,
  0 — NOTE-20261203-8) re-authored as ArmorBreak Defense −30%; delivery Lifetime 8 → 0.6; prefab speed 1 → 18
  (the prefab is used only by this delivery).

## Accepted risks
- AttackSpeed is read by no code: Hawk Eye's attack-speed half does nothing yet.
- `pierceCount` is not read by `ProjectileBody`: Piercing Shot stops at the first enemy.
- The trap affects only the enemy that steps in (no area burst).
- Statuses have no UI / VFX. Bleed is flat and does not scale with PD.

## For QA
- Hawk Eye: MoveSpeed 3.2 → 3.84 for 8 s, back after; 20 Mana, 18 s cooldown.
- Kick-back Trap: an enemy stepping on the trap loses 8 HP at t = 0..4 s and moves 40% slower for 3 s;
  an untriggered trap despawns after 15 s; cost is Mana, not HP.
- Volley: enemies in the rain take `4 + 0.1 × PD` per wave hit and stay slowed 25% while waves keep hitting.
- Piercing Shot: projectile flies ≈ 11 u; hit takes `60 + 1.5 × PD` after Defense; the target's Defense is
  30% lower for 6 s (a second shot inside 6 s hits harder).
- NOTE-20261203-8 should be resolved by this change (debuff row re-authored).
