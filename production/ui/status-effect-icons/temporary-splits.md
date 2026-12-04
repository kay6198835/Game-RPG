# Temporary status splits (icon coverage)

> **Status**: TEMPORARY — accepted by the owner for the current phase (2026-12-04)
> **Reason**: the icon set (`Assets/Sprite/VFX/StatusEffect/icons/PNG/`) has one icon per stat. There is no combined
> icon for "MoveSpeed + AttackSpeed" or "Evasion + MoveSpeed", so each combined status was split into two effect
> assets, one stat each. Totals are unchanged.
> **Revisit when**: a combined icon exists (or the HUD shows one icon per StatusType with a tooltip listing stats).
> Then merge each pair back into one asset.

## Splits

| Ability (class) | Original asset → now | New asset | Total (unchanged) |
|---|---|---|---|
| Hawk Eye (Archer, self, 8 s) | `Hawk Eye Effect Stats For Duration` — Haste, MoveSpeed +20% | `Hawk Eye Rapid Fire Effect` — RapidFire, AttackSpeed +30% | MoveSpeed +20%, AttackSpeed +30% |
| Blessing (Paladin, target, 8 s) | `Paladin Blessing Haste Effect` — Haste, MoveSpeed +10% | `Paladin Blessing Rapid Fire Effect` — RapidFire, AttackSpeed +20% | MoveSpeed +10%, AttackSpeed +20% |
| Avatar of Light (Paladin, target, 10 s) | `Gain For Time Effect` — Blur, Evasion +15 | `Gain For Time Haste Effect` — Haste, MoveSpeed +10% | Evasion +15, MoveSpeed +10% |

Each new asset sits right after its original in the ability's Self Apply `SubEffects` list.

## Side effects to know

- The player sees two icons per cast instead of one (e.g. Hawk Eye = Haste + RapidFire).
- Each asset is its own status key (AB-E22): the two halves refresh together on recast because they share the
  `AbilityInstance`, but they are separate registry entries.
- Design deviation: `design/gdd/class-abilities-archer-mage.md` describes Hawk Eye as one "Haste (MoveSpeed +20 %,
  AttackSpeed +30 %)" and Blessing as "Might + Haste". The numbers still match; only the status split differs.
  Report in `/dev-daily` so `/daily-review` can record it (GDD edit or accepted deviation).
