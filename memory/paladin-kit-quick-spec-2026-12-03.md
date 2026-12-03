# Paladin Kit Tuning — Quick Spec and Dev Hand-off (2026-12-03)

Type: Tuning. Owner: "the current skill effects are right; only adjust the effects and the numbers".
Structure (deliveries, prefabs, which effects are linked) is unchanged. Owner approved the numbers on
2026-12-03 with the defaults below. Dev-side record for `/dev-daily`: it replaces the placeholder values that
`design/gdd/abilities-v2-system.md` lists in its as-built Paladin table (cooldowns 1 s, Blessing +200 %,
Avatar test value) — a doc update for `/daily-review`.

## Reference values
Paladin at runtime is level 10 (`PaladinStats.asset` `level: 10`): PhysicalDamage (PD) 42, MagicDamage (MD) 40,
HP 270, Mana 170, ManaRegen 2.6/s, Defense 26. Enemy values: see `mage-kit-quick-spec-2026-12-03.md`.

## Values
| Slot | Ability | Effect changes | Cost / CD (was) |
|---|---|---|---|
| 1 | Blessed Slash | Damage 30 flat → `20 + 0.6 × PD` (≈ 45); slash Lifetime 8 s → 0.4 s (≈ 6 u at speed 15) | 5 Mana / 3 s (5 / 1 s) |
| 2 | Consecrate | Damage `30 + 1.0 × MD` → `25 + 0.8 × MD` (≈ 57), `Lightning.prefab` r 2 / max 4 unchanged | 20 Mana / 6 s (15 / 1 s) |
| 3 | Blessing | Buff `statusType` None → **Might** (4): PD +25 % (PercentAdd) for 8 s; the +200 % PD and STR +20 rows removed. Heal HP +0.1 → **+40 HP** flat (≈ 15 %) | 20 Mana / 12 s (10 / 1 s) |
| 4 | Avatar of Light | Heal: duplicate HP +0.1 rows → one **+100 HP** flat (≈ 37 %). **Blur** (12) kept: Evasion +15 (flat, %-unit: 3.5 → 18.5) and MoveSpeed +15 % (PercentAdd) for 10 s (was +0.1 / +0.1 flat, 20 s) | 60 Mana / 45 s (40 HP + 50 Mana / 1 s) |

Why: Blessed Slash ≈ 41 on a TrashMelee after Defense (4 slashes), a supplement to the melee basic attack;
Consecrate ≈ 51 on up to 4 enemies is the Paladin's pack damage; Blessing and Avatar keep the Paladin the only
sustain class (class-abilities GDD). The HP cost was removed: the gate lets an HP cost leave the caster alive
at 0 HP (AB-C3 `[PLANNED]`, NOTE-20261113-6). Mana: 170 pool + 78 per 30 s; using everything on cooldown for
30 s costs ≈ 260, so skills are a choice.

## Owner defaults taken (2026-12-03)
- Avatar of Light keeps **Blur** (the status the asset has today). History: the asset was ArcaneSurge with a
  test value (MagicDamage +100000) until an Editor re-save changed it (NOTE-20261203-1).
- The unlinked `Blessed Slash/Effect/Paladin Recovery Reduction Stats Effect.asset` (HP +30) stays unlinked: a
  caster heal on a target hit relies on `Recipient = Caster`, which AB-E5 plans to remove (OQ-19).
- Consecrate keeps the shared `Lightning.prefab` (r 2, max 4 targets).

## Tuning knobs
| Knob | Default | Range |
|---|---|---|
| Blessed Slash base / scale / lifetime | 20 / 0.6 / 0.4 s | 10–35 / 0.3–1.0 / 0.3–0.8 s |
| Consecrate base / scale | 25 / 0.8 | 15–40 / 0.5–1.2 |
| Might PD / duration | 25 % / 8 s | 15–40 % / 5–12 s |
| Blessing heal | 40 HP | 25–60 |
| Avatar heal | 100 HP | 60–140 |
| Blur evasion / move speed / duration | 15 / 15 % / 10 s | 10–25 / 10–25 % / 8–15 s |

## Accepted risks
- Statuses have no UI / VFX.
- Heals are flat (do not scale with level or stats).
- NOTE-20261203-1 (`RecoveryReductionStatsEffect.OnValidate` nulls `statusType` and does not call base) is not
  fixed here; the two heal effects now author `statusType: 0` and `syncedStatusType: 0` to match what it forces.

## For QA
- Blessed Slash: ≈ 6 u reach, `20 + 0.6 × PD` per hit, 3 s cooldown.
- Consecrate: up to 4 enemies in r 2 take `25 + 0.8 × MD`; 20 Mana, 6 s.
- Blessing: PD × 1.25 for 8 s, then back; HP +40 at cast.
- Avatar of Light: HP +100 at cast; Evasion +15 and MoveSpeed × 1.15 for 10 s; costs 60 Mana and no HP.
