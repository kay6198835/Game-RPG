# Hand-off GD/PM → QA — 2026-12-01

From: GD/PM · To: QA · Build: sprint-25 @ `c6a8addc` (COMPILED, 43 s) · Work date: 2026-12-01 (Tue)

Context: a QA run `20261202-0855` (commit `38724ba8`, FAIL) exists on `qa/weekly-automation` from the reverted
2026-12-01 pipeline run. Treat it as history only; run again on `c6a8addc`. If this run completes without
RUNNER_ERROR / SKIPPED, say so in `04` — it can close sprint task S25-02.

## 1. What changed
| System | Change | Expected behaviour (GDD section / acceptance criterion) |
|---|---|---|
| Damage / hurtbox (VIT) — `NegativeReceiverBase.cs`, `CharacterInputBase.cs`, `IMovement.cs` (`6079d468`) | Knockback moved from input into `NegativeReceiverBase.OnDamaged`; push direction = victim − attacker; `ApplyKnockback` moved to new `IMovement<TCore>`; `hitDirectionVector` (hurt facing) also flipped | Damage, HP reduction, take-damage state and death unchanged (`character-system.md` › Damage Rule; Abilities v2 AB-E7 `DamageEffect` → hurtbox pipeline). Knockback: intended push away from the attacker; **by static review no push happens at all** (no `IMovement<TCore>` implementer) |
| Enemy hurtbox (ENT) — `EntityNegativeReciver.cs` | Override of `OnDamaged` does not call the base | Enemy still turns toward the attacker after a hit (`SetPositionToCheck`); no enemy knockback |
| Item (ITEM) — `ItemController.cs`, `ItemSpawner.cs` | Null effect skipped with a warning; `ItemSpawner.objectPoolService` injected by VContainer (`GameLifetimeScope.cs:17`), no longer serialized | Items still drop on enemy death and apply their effect on pickup (QA-ITEM-02..04); no NRE from `ItemSpawner` |
| Item data — `Item/Comsuable/Test.asset` deleted (`e4c73b45`) | BUG-132 claimed fix | No invisible, nameless item drops. `Depot Item 1.asset` still has a tier-50 row pointing at the deleted asset → about half of rolls drop nothing |
| Status config (ABL / STATIC) — `StatusStatsEffect.cs`, `Status Status Config.asset` | New `StatusType` 21-26 (Bleed, HuntersMark, Blind, RapidFire, Longshot, Deadeye) + 6 config rows | Values unique, even = buff / odd = debuff, one config row each; no existing value renumbered (AB-E13) |
| Abilities (ABL) — `Assets/SO/Skill/**`, `Piercing Shot.prefab`, `Chain Lightning.asset` (`e4c73b45`, `9a0760c8`) | Archer Hawk Eye / Piercing Shot rebuilt, `(GDD)` folders deleted, Chain Lightning id + name set | WIP — see section 5. Paladin abilities must be unaffected |
| QA tooling (QA) — `CombatTestSceneBuilder.cs`, `CombatTest.unity` | Test scene path `Assets/QA/Scenes/Test` → `Assets/Scenes/Main/Test` | Runner and suites find and build `CombatTest.unity` at the new path |
| Scene (STATIC) — `MainGamePlay.unity` (`6079d468`) | Scene-placed `Trap` prefab instance removed | Main scene loads with no missing reference; no trap in the main scene |
| Repo / art (STATIC, VISUAL) — `7b4fdd9f`, `b2ab1dc9` | Junk removed; 3D source art moved to ignored `art-source/` | No gameplay asset references a moved guid; 45 `*_capture.unity` tool scenes now have missing references (tools only, relates to BUG-128) |

## 2. Fixes to verify
| Bug / note | Repro steps | Expected after fix | Priority |
|---|---|---|---|
| BUG-133 hit knockback (NOTE-20261202-1) | (a) Paladin hits an enemy with a basic attack from the left; record enemy position over 0.3 s after the hit. (b) An enemy hits the player from the left; record player position over 0.3 s. (c) Repeat from above / right. (d) Note the hurt animation facing (`DIRECTION`) in both cases | Intended: victim pushed **away** from the attacker. **Predicted by static review: FAIL — displacement ≈ 0 for both player and enemy** (`movement` null; entity override skips base; even if wired, ≈ 0.1 u). Report measured displacement and direction, and the hurt facing (toward or away from attacker) as a fact for design (open question) | P1 |
| BUG-132 drop table (NOTE-20261202-2) | Kill ≥ 20 enemies (or call `ItemSpawner.DropItem` ≥ 20 times) with `Depot Item 1`; count drops, check every dropped item has a name and sprite | No nameless / invisible drop, no NRE. Expected by reading: ~50 % of rolls drop nothing (dead tier-50 row) → report the ratio; STATIC check should flag the missing guid `17e6d265…` in `Depot Item 1.asset:18` | P2 |
| BUG-117 fix survival (S0 context) | Regression only | `83800891` still present (fix-survival 7d 17/17) — no case needed beyond existing STAT / VIT ones | P3 |
| Fix-verification list for `04` | For each row above: PASS / FAIL / NOT RUN + reason | Every claimed fix (BUG-133, BUG-132) must have a row | — |

## 3. Regression scope
| System | Why (wired to a changed system) | Priority (P1 / P2 / P3) |
|---|---|---|
| VIT — player + enemy damage, HP, take-damage state, death (QA-VIT-*, QA-ENT-08) | Hurtbox pipeline edited; every hit passes through it | P1 |
| CMB — basic attacks of all classes reach and damage (QA-CMB-*) | Hit path ends in `NegativeReceiverBase.TakeDamage` | P1 |
| PLY — dash i-frames (`InvicisibleHurtbox`), take-damage facing, input after hit | `CharacterInputBase.OnTakeDamage` changed; dash uses the same hurtbox | P1 |
| ENT — enemy reaction after hit (turn to attacker), chase, death, room clear | `EntityNegativeReciver` override; impact-map VIT → ENT | P1 |
| ITEM — drop on enemy death, pickup, effect apply (QA-ITEM-02..04) | `ItemSpawner` injection changed; impact-map ITEM → ENT | P2 |
| ABL — Paladin abilities that deal damage through `DamageEffect` | Abilities v2 AB-E7: `DamageEffect` → hurtbox pipeline | P2 |
| UI — HP bars (player HUD, enemy bar) | impact-map VIT → UI (`CurrentStatsChanged`) | P2 |
| STATIC — missing script / orphaned keys / missing references on changed `.asset`, `.unity` | 58-file asset commit, art move, deleted assets | P2 |
| QA — runner finds the moved `CombatTest.unity` | Scene path constant changed | P1 (blocks the run) |

## 4. Break cases to explore
- Lethal hit: does the killing blow still play death correctly with no knockback and no take-damage state (`NegativeReceiverBase.cs:39` returns first)?
- Hit during dash between `AnimationOnAction` and `AnimationOffAction`, and leaving dash early (hit / death): does the player stay invulnerable (BUG-130 / NOTE-20261201-5 points still in code)?
- Multi-hit in one frame (two enemies, or an ability with several targets): any NRE in `OnDamaged`?
- Pooled enemy re-spawn after being hit: movement state and turn-to-attacker still correct?
- `CombatTest.unity` still places `Trap.prefab` (not launched): walking into it — NRE at `Trap.cs:28` (BUG-136 second half)? Run as the S25-09 trap check.
- Item pickup immediately on spawn (before `SetDataItem()`): NRE at `ItemController.cs:37` (NOTE-20261202-2 second half, not yet triaged — report as an inbox note if seen)?

## 5. Do not report (accepted risk / WIP)
| Item | Reason | Until |
|---|---|---|
| Mage abilities (all slots) | Owner-accepted WIP, rework in progress (`01-dev-report.md` §7) | Owner marks the rework done (approval item A20261201-7) |
| Archer abilities (Hawk Eye not bound — `Effects: []`; Piercing Shot has no ability asset; Rain Arrows / Volley / Kick-back Trap effects not rebuilt) — NOTE-20261202-3 | Owner-accepted WIP | Same as above |
| Archer / Mage **basic attacks** | **Not** covered by the WIP acceptance — keep testing (BUG-127, BUG-095 known) | — |
| BUG-133 knockback FAIL | Expected by static review; still report it as FAIL in the fix-verification table (do not hide it in known issues) | BUG-133 follow-up commit |
| 45 `*_capture.unity` scenes with missing references | Tool scenes, relates to BUG-128; triage pending (NOTE-20261202-4) | Next triage |

## 6. Rule changes QA can test
- `.claude/rules/bug-inbox.md` (2026-12-01): `/daily-review` is the only BUG-ID allocator → QA writes new findings as inbox notes with Source `qa-auto` only; never a `BUG-NNN` file. Not a game test.
- No gameplay rule changed today.

## 7. Open questions for QA's own judgement
- Hurt animation facing after the `hitDirectionVector` flip: record what you see (toward / away from attacker); design has not decided (02 section 4 Q2). Do not mark PASS / FAIL on facing alone.
- If the knockback case cannot measure displacement reliably (physics step, pooled enemies), report NOT RUN + reason rather than PASS.
- Whether the 2026-12-02 run `20261202-0855` FAILs repeat on `c6a8addc`: compare and list only new FAILs as new.
