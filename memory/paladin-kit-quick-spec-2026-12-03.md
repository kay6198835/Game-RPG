# Paladin Kit — Quick Spec and Dev Hand-off (2026-12-03)

Type: Tweak. Two passes on 2026-12-03, both owner-approved:
1. Tuning pass (commit `f9b5ad7`): numbers only, structure unchanged.
2. Effect pass (this revision): the owner ruled that `RecoveryReductionStatsEffect` (instant vital change, no
   status) is correct by design and that the Paladin abilities were wrong because effects were missing or of the
   wrong kind (NOTE-20261203-1 context). Effects were chosen from the **class design**, not from what the code
   reads today: Defense on the player, Evasion and AttackSpeed are unfinished features, not unused stats.

Dev-side record for `/dev-daily`. It replaces the placeholder Paladin values listed as-built in
`design/gdd/abilities-v2-system.md`, and fills "self-heal (Blessed Slash), self-buff (Blessing, Avatar of
Light)" from `design/gdd/class-abilities-archer-mage.md` — doc updates for `/daily-review`.

## Class design used
`class-abilities-archer-mage.md`: the Paladin owns the **melee, self-sustaining** role, stands in the middle of
the pack, is the **only sustain class**, and its kit was "DPS-negative" because abilities did not scale with
PhysicalDamage. Pillars: frontline durability, self-sustain, melee damage, holy area.

## Reference values
Paladin at runtime is level 10 (`PaladinStats.asset` `level: 10`): PhysicalDamage (PD) 42, MagicDamage (MD) 40,
HP 270, Mana 170, ManaRegen 2.6/s, HPRegen 3.0/s, Defense 26, Evasion 3.5, MoveSpeed 3.2.

## Kit (owner picks S1, C1, B1, A1)
| Slot | Ability | Effects | Cost / CD |
|---|---|---|---|
| 1 | Blessed Slash | Damage `20 + 0.6 × PD` (≈ 45); **lifesteal**: caster HP +10 flat per hit (`Recipient = Caster`); slash lifetime 0.4 s (≈ 6 u) | 5 Mana / 3 s |
| 2 | Consecrate | Damage `25 + 0.8 × MD` (≈ 57), `Lightning.prefab` r 2 / max 4; **Weaken** (3) on each enemy hit: PD −20 % (PercentAdd) 4 s | 20 Mana / 6 s |
| 3 | Blessing | Self: **Might** (4) PD +20 % and **Haste** (2) AttackSpeed +20 %, MoveSpeed +10 %, both 8 s. No heal | 20 Mana / 12 s |
| 4 | Avatar of Light | Self: instant HP +100; **IronSkin** (8) Defense +50 % (26 → 39); **Blur** (12) Evasion +15 (3.5 → 18.5), MoveSpeed +10 %; **Regeneration** (14) HP +8 every 1 s × 10 (80); 10 s | 60 Mana / 45 s |

Why:
- Blessing is up 8 s of every 12 s (67 %): basic attacks and Blessed Slash hit harder — fixes "DPS-negative".
  Its heal is removed so it is purely offensive.
- Sustain has two sources: steady (Blessed Slash ≈ 3.3 HP/s when slashing on cooldown, plus HPRegen 3.0/s) and
  burst (Avatar: 180 HP = 67 % over 10 s, with Defense and Evasion up).
- Consecrate's Weaken lowers the damage of the pack around the Paladin (frontline role).
- One status per role, no overlap: Might only on Blessing, so it never stacks with Avatar.
- Mana: using everything on cooldown for the first 30 s costs ≈ 240 vs 248 available (170 + 78 regen); then
  ≈ 78 per 30 s, so skills are a choice and basic attacks carry the rest.

## Tuning knobs
| Knob | Default | Range |
|---|---|---|
| Blessed Slash base / scale / lifesteal | 20 / 0.6 / 10 HP | 10–35 / 0.3–1.0 / 5–20 |
| Consecrate base / scale | 25 / 0.8 | 15–40 / 0.5–1.2 |
| Weaken PD / duration | 20 % / 4 s | 10–30 % / 2–6 s |
| Might PD / Haste attack speed / move speed / duration | 20 % / 20 % / 10 % / 8 s | 10–30 % / 10–30 % / 5–20 % / 5–10 s |
| Avatar heal / Defense / Evasion / move speed | 100 / 50 % / 15 / 10 % | 60–140 / 30–80 % / 10–25 / 5–20 % |
| Regeneration tick / count | 8 HP / 10 | 4–12 / 5–12 |
| Avatar duration | 10 s | 8–15 s |

## Asset changes (effect pass)
- `Blessed Slash/Effect/Paladin Recovery Reduction Stats Effect.asset` (was unlinked, old field format, HP +30):
  re-authored as "Paladin Blessed Slash Lifesteal Effect", HP +10 Flat Recovery, `recipient: 0`; linked after the
  damage in `Paladin Spawn Slash Effect` SubEffects.
- New `Consecrate/Effect/Paladin Consecrate Weaken Effect.asset`; linked in `Paladin Spawn Consecrat Effect`.
- Blessing: Might 25 % → 20 %; new `Paladin Blessing Haste Effect.asset`; the HP +40 heal
  (`Blessing/Effect/Paladin Recovery Reduction Stats Effect.asset`) is unlinked, file kept.
- Avatar: new `Avatar of Light Iron Skin Effect.asset` and `Avatar of Light Regeneration Effect.asset`; Blur move
  speed 15 % → 10 %; SelfApply SubEffects = [heal, IronSkin, Blur, Regeneration].

## Dependencies (unfinished features, not blockers)
- Player Defense mitigation (IronSkin), Evasion (Blur), AttackSpeed (Haste) are not read by code yet; those
  halves take effect when the features land.
- Lifesteal relies on `Recipient = Caster` inside a hit delivery. GDD AB-E5 plans to remove `Recipient`; OQ-19
  must then offer a "hit the target and act on the caster" path, or this effect breaks.
- Statuses have no UI / VFX. Heals are flat.

## For QA
- Blessed Slash: each hit on an enemy heals the Paladin 10 HP; a slash that hits nothing heals nothing.
- Consecrate: enemies hit deal 20 % less PhysicalDamage-based damage for 4 s.
- Blessing: PD × 1.2 and MoveSpeed × 1.1 for 8 s; no HP change at cast.
- Avatar: HP +100 at cast, then +8 HP every second for 10 ticks; MoveSpeed × 1.1; Defense / Evasion values on the
  stat sheet raised for 10 s.
