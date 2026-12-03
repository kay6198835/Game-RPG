# Hand-off GD/PM → QA — 2026-12-02

From: GD/PM · To: QA · Build: sprint-25 @ `baa9c960` (COMPILED, 36 s; Editor.log errors are mid-rename transients, resolved at HEAD) · Work date: 2026-12-02 (Wed)

Nothing in this build was tested in Play Mode by Dev. Every claim below is STATIC only.
Suggested run: default P0 + P1, plus `-Deep PLY,VIT,STAT,ABL,ITEM,ENT,STATIC` (A20261201-31: the change scan may
miss the code changes otherwise).

## 1. What changed
| System | Change | Expected behaviour (GDD section / acceptance criterion) |
|---|---|---|
| Player dash (PLY) — `PlayerDashState.cs`, `PlayerBasicState.cs`, `PlayerMovement.cs`, `GameConstants.cs` (`f03a5d09`, `224b8ee5`, `a1b30b19`, `0904ea93`) | Dash speed = `MoveSpeed × DASH_POWER` (`DASH_POWER = 2.5`, a constant, no longer a serialized field); movement only between `AnimationOnAction` and `AnimationOffAction`; `LogicUpdate()` is empty, so the dash leaves **only** on `AnimationEnd` (→ Idle if no move input, else Move); death is checked before dash in `PlayerBasicState`; `Exit()` re-enables the hurtbox and stops the velocity; the 3 `Debug.Log` per dash were removed; class controllers (Paladin, Archer, Mage, Player) now contain `IsDash` | No GDD section yet (proposed A20261202-14). Owner intent: one Space press = one dash of about **1.33 units** (MoveSpeed ≈ 3.2 × 2.5 × 0.167 s window), invulnerable during the OnAction..OffAction window, then Idle or Move, never stuck. A rooted / zero-MoveSpeed player dashes 0 units. Dash cannot re-enter itself (`OnDash` ignores Space while in `PlayerDashState`) |
| Player hurtbox layer (PLY, VIT) — `PlayerTest.prefab` › `Takedamage` (`f03a5d09`) | `m_Layer` 6 → **7 (Player)** again (confirmed at HEAD). **Prefab layer change** — no layer mask changed. Also a stale `dashPower: 0` key was added to the prefab (harmless) | Enemy weapons (mask Player) hit the player; Paladin attacks no longer hit the player (BUG-137) |
| Knockback (VIT → ENT, PLY) — `MovementBase.cs`, `EntityNegativeReciver.cs` (`f03a5d09`) | `MovementBase<TCore>` now implements `IMovement<TCore>`, so the hurtbox finds the movement capability; the enemy override calls `base.OnDamaged` | `character-system.md` › Knockback: push **away** from the attacker, none on a lethal hit. GDD target is 0.3 u over 0.1 s and bosses immune; **code gives ≈ 0.1 u and pushes bosses too** (BUG-133 stays open) |
| Stat system (STAT → VIT, CMB, ENT, STATIC) — `StatModifier.cs`, `StatModifierGroup.cs` (`24702638`, `baa9c960`) | Serialized names renamed with **no `[FormerlySerializedAs]`**: `statsModifiers` → `GetStatsModifiers` (now a public `List`), `targetStatType` / `type` / `impactType` / `value` → `TargetStatType` / `Type` / `ImpactType` / `Value` (public fields). `Source` is a public `object` field (not serialized) | Sign still from `ImpactType`, `Value` a magnitude (`stat-system.md` › ImpactType, AB-E12). Clamp 0.1…999 now happens only when a row goes through `WithSource()` (max-stat path); the current-HP / Mana path reads the authored `Value` raw (a 0 row = no-op) |
| Data migration (STATIC, CMB, ENT, ITEM, ABL) — 24 assets (`8ee8ebb6`) | 10 enemy weapon stats, 2 player weapon stats (`Range Weapon Stats`, `Mage Weapon Stats`) + `SnS_Stat`, item effects, Hawk Eye / Piercing Shot / Paladin effects re-keyed. S1 grep: 0 old keys left in any asset / prefab / scene / json | Every weapon, item and ability keeps its numbers (except the 3 Paladin assets below) |
| Recovery effects (ABL, ITEM) — `RecoveryReductionStatsEffect.cs`, `ModifierCurrentStatsEffect.cs` (`24702638`) | `OnValidate` turns every non-vital row (not HP / Mana / Coin) into an HP row; `RecoveryReductionStatsEffect` also forces `statusType = None` and clears the status config ref | Owner decision E-4: an instant recovery / reduction acts on HP or Mana only |
| Paladin ability data (ABL) — `8ee8ebb6` (side effect of the above, NOTE-20261203-1) | Blessing `Paladin Recovery Reduction Stats Effect`: was MagicDamage / ManaRegen 0 (a no-op) → **HP +0.1 Recovery**. Avatar of Light `Recovery Stat Effect`: → **two HP +0.1 rows** (+0.2 HP). Avatar of Light `Gain For Time Effect`: status ArcaneSurge (6) → **Blur (12)**, row MagicDamage +100000 → **Evasion +0.1, MoveSpeed +0.1** for 20 s | Expect different results in any Paladin Utility / Ultimate case (QA-ABL-01 / -02 Paladin.Utility / .Ultimate): Ultimate no longer gives +100000 MagicDamage. Intended values are an owner question (02 §4 Q1) — report the observed numbers, do not judge them |
| Potion (ITEM) — `New Recovery Effect Definition.asset` (`8ee8ebb6`) | Rows: Mana `Value: 0` (no-op) and **HP +24.1 Flat Recovery** | QA-ITEM-07 on the real potion: current HP +24.1 (clamped at max), Mana unchanged |

## 2. Fixes to verify
Every claimed fix needs a verification row in `04` (PASS / FAIL / NOT RUN + reason).

| Bug / note | Repro steps | Expected after fix | Priority |
|---|---|---|---|
| **BUG-137** (S1) player hurtbox layer, `f03a5d09` | QA-ENT-08 × 10 roles, QA-STATIC-08; then the 2026-12-01 cascade cases: QA-CMB-02 / -03.Paladin, QA-ABL-01.Paladin.Primary / .Secondary / .Ultimate / .Utility, QA-PLY-03, QA-PLY-05.Archer / .Mage, QA-ABL-02.Paladin.* | Every enemy role damages the player; Paladin does not hit himself; cascade cases PASS or show their own known bug (A20261201-26 / -27 unmappings apply) | P0 |
| **BUG-133** knockback wiring, `f03a5d09` | **QA-ENT-11** (re-run at `f03a5d09` or later) + QA-ENT-08 (player side); QA-ENT-18 / QA-VIT-17 if S25-13 landed (it has not, per 01) | Enemy and player now move **away** from the attacker on a non-lethal hit. Log the measured distance: expect ≈ 0.1 u (code), GDD target 0.3 u. Record a boss hit separately (GDD: boss not pushed; code: pushed). PASS on direction, report distance / boss as observations | P1 |
| **Dash A4 / A5 / BUG-130** (`224b8ee5`, `0904ea93`, `f03a5d09`, class controllers with `IsDash`) | **QA-PLY-06 on all 3 classes** (Paladin, Archer, Mage) | Player moves ≈ 1.33 u (tolerance ± 0.3 u, depends on each class MoveSpeed), then Idle (no input) or Move (held input), within ≤ 0.6 s of the press. The `Dash: Exit` logs were removed in `f03a5d09`: assert **exactly one `PlayerDashState` enter and one exit per Space** via the state machine probe, not the log | P0 |
| E-4 non-vital recovery rows (`24702638`) | QA-STATIC (asset scan of every `RecoveryReductionStatsEffect` / `ModifierCurrentStatsEffect`) | Every row targets HP, Mana or Coin; report any other stat | P2 |
| D1 potion (`8ee8ebb6`) | **QA-ITEM-07** on the real `New Recovery Effect Definition.asset` | HP +24.1 at pickup (capped at max HP), Mana unchanged | P1 |
| Serialized rename migration (`24702638`, `8ee8ebb6`, `baa9c960`) | QA-STATIC-03 / -09 after fixing the property paths; stat cases QA-STAT-01…07, QA-VIT-01…05 / -09…-13, QA-ITEM-05 / -07 / -08, QA-ENT-14, QA-CMB (weapon damage), QA-ABL-01 / -02 (Paladin) | No asset loads an empty modifier list; weapon damage numbers equal the 2026-12-01 run; BUG-117 survival PASS | P1 |

## 3. Regression scope
| System | Why (wired to a changed system) | Priority (P1 / P2 / P3) |
|---|---|---|
| PLY (all player states) | `PlayerBasicState` order changed (death before dash); dash exit path; `GameConstants.cs` is not in `impact-map.json` (falls to STATIC) | P1 |
| VIT (damage, death, i-frames) | Hurtbox layer restored; knockback live; dash i-frames re-enabled on `Exit()` | P1 |
| ENT (enemy hit reaction, chase) | Knockback now moves enemies while `SetPositionToCheck` turns them; A* path following vs knockback velocity | P1 |
| CMB (weapons, player + enemy) | 13 weapon stat assets re-keyed | P1 |
| STAT | Field rename, clamp moved | P1 |
| ITEM | Potion data; QA-ITEM-05 / -08 rewrite per DEC-006 and N2 (shared modifier source until demo end) | P1 |
| ABL (Paladin only; Archer / Mage WIP) | Blessing / Avatar of Light data changed | P2 |
| MAP (doors) | B4 owner ask; no map code changed today | P2 |
| Trap (BUG-136, `CombatTest.unity`) | Trap mask must hit layer 7 now that the hurtbox is back | P2 |
| STATIC | 24 assets, prefab, orphan keys (`vitalModifiers: []`, stray `impactType: 0`) | P1 |

## 4. Break cases to explore
- **QA-PLY-07 (new, owner ask A10) dash spam:** hold / mash Space for 5 s on each class. Expect no stuck state, no
  second dash started from inside a dash, and record the share of time the hurtbox is disabled (there is no dash
  cooldown — design question 02 §4 Q3).
- **A9 `CaseDash()` timing:** measure from the Space press (not from state enter) to the dash exit; report the
  distribution over 10 presses per class.
- Dash with a class whose Dash clip is overridden (`Paladin_Dash_Skill.overrideController`): does `AnimationEnd`
  fire? A missing event = permanent stuck (NOTE-20261203-3, no fallback timer). Report the time stuck if it happens.
- Dash while rooted / slowed (MoveSpeed 0 or reduced) and while stunned (`IMovement.Lock`): distance, and whether
  the player is still invulnerable during the window.
- Lethal hit just before `AnimationOnAction` of a dash: death must arrive ≤ 0.4 s later (R1, accepted); anything
  longer, or no death, is a FAIL.
- Hit during dash before i-frames start: knockback and dash velocity both write the Rigidbody — record the end
  position.
- Paladin Ultimate damage before / after: the +100000 MagicDamage buff is gone.

## 5. Do not report (accepted risk / WIP)
| Item | Reason | Until |
|---|---|---|
| Death applied up to 0.4 s late when hit mid-dash (R1) | Owner accepted (note §6) — dash `LogicUpdate` is empty by design | Owner revisits (A2 balance pass) |
| Redundant `IsDash` branch in `PlayerBasicState.cs:78` (R3) | Owner accepted | — |
| No null checks between core components (A7) | Owner accepted, permanent | — |
| Mage / Archer abilities (incl. Hawk Eye `Effects: []`, Piercing Shot) | Owner WIP (A20261201-7) | Owner reports the 4 abilities done |
| Knockback distance 0.1 u instead of 0.3 u, bosses pushed | Known: BUG-133 stays open (S25-10 partial) | Report as observation, mapped to BUG-133 |
| Paladin Blessing / Avatar of Light values 0.1 | Under owner review (NOTE-20261203-1, 02 §4 Q1) | Owner answer |

## 6. Rule changes QA can test
- Prefab layer rule (`CLAUDE.md` › layer masks; BUG-137 origin) → QA-STATIC-08: every hurtbox layer and every
  weapon / ability / trap target mask matches Player = 7, Enemy = 6.
- Serialized rename rule (R3.5: rename needs `[FormerlySerializedAs]` or migrated assets) → owner accepted the
  migration path; QA-STATIC-03 must report 0 orphan / renamed keys except the known leftovers (NOTE-20261203-5).
- DEC-001 lifecycle → every verification row above decides FIXED → Closed for BUG-137 / BUG-130.

## 7. Open questions for QA's own judgement
- **Owner QA asks from the note (all expected in `04`):** QA-PLY-06 on 3 classes (A3); A9 `CaseDash` timing;
  E3 update `known-issues.json` for QA-PLY-06 (remove the BUG-130 mapping when it PASSes; map only R1 timing);
  A10 new case QA-PLY-07 dash spam; N2 update QA-ITEM-05 / -08 (shared modifier source until demo end, DEC-006);
  `Assets/QA/Editor/QAStaticChecks.cs:446,449,458,459` still use the old names (`statModifierGroup.statsModifiers`,
  `value`, `targetStatType`) → change to `statModifierGroup.GetStatsModifiers`, `Value`, `TargetStatType` and
  re-run the stat cases for items, weapons and abilities; D1 QA-ITEM-07 on the real potion (HP +24.1);
  C1 check that the Archer and Mage **death clips** carry the death Animation Event (BUG-122 / S25-03 context);
  B4 Play Mode check that **Start, Shop, Rest and Buff** rooms open their doors (code auto-opens Shop / Rest /
  Treasure by type, Start via the Champion pedestal; a Buff room type is not in the list — report what happens);
  BUG-137 / BUG-133 re-run QA-ENT-08 / QA-ENT-11 at `f03a5d09` or later.
- `impact-map.json` has no rule for `Assets/Script/Utility/GameConstants.cs` (dash, knockback constants) — QA may
  add one (→ PLY, VIT) in its own domain.
- 36 untracked Erika buff asset files sit in the PM worktree (not committed by the pipeline) — make sure the QA
  run does not pick them up.
