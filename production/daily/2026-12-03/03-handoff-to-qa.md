# Hand-off GD/PM → QA — 2026-12-03

From: GD/PM · To: QA · Build: sprint-25 @ `7d936f26` (COMPILED) · Work date: 2026-12-03 · Run date 2026-12-04 (Fri, weekday)

Run notes for S3b: start Unity with the window **visible** (`-UnityWindowStyle Normal`, owner request A20261202-23)
and record whether the SYSTEMS → VITALS transition stalls (verification row for NOTE-20261203-6 / A20261203-14).
The Mage / Archer WIP hold (A20261201-7) **ends today**: report results for all three classes.

## 1. What changed
| System | Change | Expected behaviour (GDD section / acceptance criterion) |
|---|---|---|
| Dash rules (PLY) — `3cbb1ebb` | `PlayerMovement.CanDash` = no movement lock, MoveSpeed > 0, cooldown elapsed; `StartDashCooldown()` on dash enter; `DASH_COOLDOWN` = 0.5 s (placeholder) | Design (`character-system.md` Dash, DEC-013): a press during the 0.5 s cooldown, while rooted (MoveSpeed 0) or while `IMovement.Lock` is held does **not** enter `PlayerDashState` (no i-frames). **Static warning (NOTE-20261204-1):** at HEAD `PlayerBasicState.cs:78` enters the dash without `CanDash`, so expect QA-PLY-07 and QA-PLY-10 (Root / Lock) to **FAIL** — report it as a real FAIL linked to NOTE-20261204-1, not KNOWN |
| Mage kit (ABL) — `e6177483` | Key 1 Fireball: projectile speed 11, ≈9 u, damage `15 + 0.25 × MD` (≈25), Burn HP −5 every 1 s × 5 (t = 0…4 s), cost 0, CD 0.6 s · Key 2 Chain Lightning ("Thunderbolt"): area r 1.2 at the aim point, max 8, damage `30 + 0.4 × MD` (≈46), ManaBurn Mana −10 every 0.5 s × 6, 15 Mana, CD 5 s · Key 3 Frost Nova ("Frozen"): r 1.5, max 12, damage `20 + 0.3 × MD` (≈32), Slow MoveSpeed −30 % 4 s, Exhaust AttackSpeed −20 % 4 s, 20 Mana, CD 8 s · Key 4 Meteor: r 3.0, max 16, damage `80 + 2 × MD` (≈160), 50 Mana, CD 30 s | Values after Defense as listed; a Fireball re-hit refreshes Burn (end time), does not stack it; enemy MoveSpeed back to normal after 4 s |
| Archer kit (ABL) — `a68c0873`, `Archer.asset` | Key 1 Hawk Eye: self Haste MoveSpeed +20 % (3.2 → 3.84), AttackSpeed +30 %, 8 s, 20 Mana, CD 18 s · Key 2 Kick-back Trap: trap at the aim point, lifetime 15 s; the enemy that steps in: Bleed HP −8 every 1 s × 5, Slow MoveSpeed −40 % 3 s; 15 Mana, CD 8 s · Key 3 Volley: rain at the aim point, `4 + 0.1 × PD` (≈8.2) per wave, each enemy at most once per wave, Slow −25 % 1.5 s refreshed per wave; 25 Mana, CD 10 s · Key 4 (`Slot: 3`) **Piercing Shot** (new ability, replaces Rain Arrows): projectile speed 18, ≈11 u, damage `60 + 1.5 × PD` (≈123), ArmorBreak Defense −30 % 6 s; 30 Mana, CD 12 s | Costs are Mana (never HP); a second Piercing Shot inside 6 s hits harder; untriggered trap despawns at 15 s |
| Paladin kit (ABL) — `f9b5ad78`, `b99ac826` | Key 1 Blessed Slash: `20 + 0.6 × PD` (≈45), caster heals +10 HP per enemy hit, slash ≈6 u (0.4 s); 5 Mana, CD 3 s · Key 2 Consecrate: `25 + 0.8 × MD` (≈57), r 2, max 4, Weaken PD −20 % 4 s on each enemy hit; 20 Mana, CD 6 s · Key 3 Blessing: self Might PD +20 %, Haste AttackSpeed +20 % / MoveSpeed +10 %, 8 s, no heal; 20 Mana, CD 12 s · Key 4 Avatar of Light: HP +100 at cast, IronSkin Defense +50 % (26 → 39), Blur Evasion +15 (3.5 → 18.5) / MoveSpeed +10 %, Regeneration +8 HP every 1 s × 10; 10 s; 60 Mana, CD 45 s | A slash that hits nothing heals nothing; healing never exceeds max HP; stats return after the duration |
| Per-time vital effects (ABL) — `071a405f` | `RecoveryReductionPerTimeForDuration.OnValidate` forces `statusType = None`, converts non-vital rows to HP | Ticks: first tick on the next frame, then every `perTime`, `timeCount` ticks in all, no tick at or after the end. Burn / ManaBurn / Bleed / Regeneration are the first users. The `ActiveStatus` type may read None (design open, DEC-015) — record the type you observe, do not FAIL on it |
| Death states (PLY, ENT) — `071a405f` | `PlayerDeathState : PlayerState` (no inherited per-frame `ChangeState`); `EntityDeathState : EntityState`, no `StopMove()` in `Enter()` | Player: `PlayerDeathState` entered once, `ON_PLAYER_DEATH` once, Game Over panel once, no slide. Enemy: `ON_ENEMY_DEATH` once per death, released to the pool, room counter and item drop unchanged |
| Spawner errors (MAP) — `3cbb1ebb` | Every `EnemySpawner` failure path and a combat room with 0 enemies → `Debug.LogError`; doors stay shut | QA-MAP-10: an error line **is expected** (by design, DEC-009 B1); the harness must not count that error as a FAIL / exception |
| Gameplay input pause (UI → PLY) — `3cbb1ebb` | `UIEvents.GamePausedChanged` / `IsGamePaused`; `PlayerInputHandler` disables the Control map while a pausing panel is open | No move / attack / ability / dash while a pausing panel is open; full input again after it closes; static reset on play start |
| Demo UI cuts (UI) — `3cbb1ebb` | Settings shows UI keys only (C9); Skill tab, K key, EXP bar and EXP line removed; `TabPage.IsAvailable` (C10) | No Skill tab, K does nothing, no EXP bar / line, no NRE on HUD or tab open |
| Items (ITEM) — `3cbb1ebb` | Drop tween scale 0 → 5 (D6); `ResourceType` enum + field removed (E-2); `PlatiumOre 0-5.asset` deleted (D8, 0 references) | Drops appear and grow to scale 5; pickup unchanged; old `ResourceType` keys in item assets are orphaned and harmless |
| QA harness — `46c8fcfe` | Legacy `Assets/Script/FastTest/QAProbe/**` deleted (DEC-012 D) | Nothing in the suite should reference it; compile passes |
| Art (VISUAL, manual only) | Hawk Eye 24 clips use `erika_buff_dir6`; Volley State 1 / 3 re-timed in all directions (`7e858948`); PixelStatusFX; ≈384 Erika / Nightshade pivots y 0.425 → 0.5 | Not testable by automation |

## 2. Fixes to verify
| Bug / note | Repro steps | Expected after fix | Priority |
|---|---|---|---|
| BUG-086 | Kill the player (each class) with lethal damage through the hurtbox | `ON_PLAYER_DEATH` exactly once (QA-VIT-08), `PlayerDeathState` entered once (count enters) | P0 |
| BUG-122 | Same, all three classes | QA-VIT-07 PASS; Game Over panel opens once | P0 |
| BUG-065 | Kill the player while moving (hold a direction) and while dashing, each class | Velocity ≈ 0 within 0.1 s of entering `PlayerDeathState`; position change after death < 0.05 u | P1 |
| BUG-096 | QA-MAP-10 (0-enemy room) + QA-MAP-11 (owner manual door walk) | 0-enemy combat room: `LogError` + doors shut; Start / Shop / Rest / Treasure (incl. `BuffRoom_PowerShrine`) open on entry | P1 |
| BUG-100 (owner request) | Two overlapping timed buffs + one item buff; let one timed buff expire | Only the expired buff's modifiers leave; the other timed buff and the item buff stay (QA-ITEM-14 / the overlapping-buff case) | P1 |
| BUG-113 (owner request) | Equip gear with +HP; take a small hit; heal | HUD max HP / Mana include the gear; heal clamps at the gear-inclusive max; enemy HP bar never above 100 % | P1 |
| DEC-013 dash rules / NOTE-20261204-1 | QA-PLY-07: press Space every 0.1 s for 3 s per class; QA-PLY-10: MoveSpeed 0 (Root) and a direct `IMovement.Lock()`, press Space | Design: dash enters ≤ once per 0.5 s; no dash while rooted / locked. **HEAD expectation: FAIL** (bypass at `PlayerBasicState.cs:78`) — report counts (enters per 3 s, enters while rooted) | P0 |
| BUG-130 regression | QA-PLY-06 × 3 | Still PASS (one dash per press, ≈1.3–1.44 u, exit ≈0.45 s) | P0 |
| Kits (12 abilities) | QA-ABL-01 / -02 / -03 per class and slot | Cast works, cost paid, CD as listed (§1), refused when the cost cannot be paid; record observed damage / tick totals against §1 | P1 |
| BUG-092 / BUG-118 context (per-time ticks) | Fireball Burn, Thunderbolt ManaBurn, Trap Bleed, Avatar Regeneration | Tick count and total match §1 (Burn 5 × −5 HP, ManaBurn 6 × −10 Mana, Bleed 5 × −8 HP, Regen 10 × +8 HP); no exception | P1 |
| NOTE-20261203-6 harness stall | Run with the window visible | All groups finish → verification row PASS; stall → same diagnosis lines as `20261203-0234` | P1 |

## 3. Regression scope
| System | Why (wired to a changed system) | Priority (P1 / P2 / P3) |
|---|---|---|
| PLY (dash, death, champion pick) | Dash gate, death states, pause input lock (`UIEvents` risk rule → PLY) | P1 |
| ABL / UI hotbar | 12 new ability assets; hotbar binds `AbilityBindings` (QA-UI-01 × 3) | P1 |
| VIT | Death flow, per-time ticks through `EffectReceiverBase`, lifesteal / heal clamps | P1 |
| ENT | Enemy death without `StopMove`, slows applied to enemies, death release | P1 |
| MAP | Spawner `LogError`, room clear on `ON_ENEMY_DEATH` | P2 |
| ITEM | Drop tween, `ResourceType` removal, drops on enemy death | P2 |
| STATIC | New / changed `.asset` files (missing script, orphaned keys, zero-value rows) under `Assets/SO/Skill/**`, deleted PlatiumOre | P2 |

## 4. Break cases to explore
- Press Space exactly when the cooldown ends and on the same frame as an ability key — one dash, no double entry.
- Cast Avatar of Light at full HP (heal must clamp), then let Regeneration run while taking damage.
- Fireball the same enemy twice inside 5 s: Burn refreshes, total ticks ≤ 5 + refresh, never two Burns.
- Thunderbolt on an enemy with 0 Mana: no negative Mana, no exception.
- Kill an enemy with a Bleed / Burn tick (DoT kill): one `ON_ENEMY_DEATH`, room counter correct, status list cleared.
- Kick-back Trap placed, room cleared before anyone steps in — trap despawns at 15 s, no NRE.
- Open and close each pausing panel during a dash and during a cast; input must come back.
- Die while a timed buff (Haste / Blessing) is active, then restart: no buff carried over.

## 5. Do not report (accepted risk / WIP)
| Item | Reason | Until |
|---|---|---|
| AttackSpeed has no gameplay effect (Hawk Eye / Blessing Haste, Frost Nova Exhaust) | Owner accepted; no code reads it | Stat balance pass |
| Player Defense mitigation and Evasion not read (IronSkin, Blur) | Owner accepted | Stat balance pass |
| Piercing Shot does not pierce (`pierceCount` unread) | Owner accepted | Later |
| No status UI / VFX; Mage areas use lightning placeholder VFX | Owner WIP (status-icon stash) | Status-icon work |
| Hawk Eye shows the dir6 sprite in every direction | Per-direction sheets pending | Sprint 26 |
| Volley State 1 / 3 timing | Aligned in `7e858948`; owner re-checks dirs 0–7 manually | Owner check |
| Ability numbers (damage, heal, costs) are first-pass kit values | Stat balance pass owns final numbers; report mismatches with §1, not balance opinions | Stat balance pass |
| Death applied up to 0.4 s late mid-dash (R1) | DEC-008 accepted | Demo |
| Knockback 0.1 u vs GDD 0.3 u, bosses pushed (BUG-133) | Numbers in the balance pass | Stat balance pass |
| Pickup before `SetDataItem()` throws (hand-placed item) | DEC-011 E-5: setup error, not a bug | — |
| `LogError` from a failed / 0-enemy spawn (QA-MAP-10) | DEC-009 B1 by design | — |
| Per-time effect `ActiveStatus.Type` = None | Design open (DEC-015) | Owner decision |
| Stun cannot be produced in game (no ability uses Stun) | NOTE-20261204-2, Needs owner (DEC-014) — test Stun only through a direct `IMovement.Lock()` | Owner decision |

Not on this list on purpose: the dash cooldown / Root bypass (NOTE-20261204-1) — it is a real FAIL.

## 6. Rule changes QA can test
- No rule change today. Stale rule text (`.claude/rules/ai-code.md`) on enemy death → check "exactly one
  `ON_ENEMY_DEATH` per enemy death and release to the pool" (ENT death cases).
- DEC-013 b changes the QA-PLY-10 expectation: the catalog line "rooted: 0 u moved and still leaves the dash" is
  out of date — the design is "a rooted player cannot start a dash" (update in S3a).
- DEC-001: a FIXED bug is Closed only on RUNTIME PASS — fill the verification rows for BUG-086, -122, -065, -096,
  -100, -113 with PASS / FAIL / NOT RUN + reason.

## 7. Open questions for QA's own judgement
- The kits use per-time ticks with `StatusType` None: if two different per-time effects from the same ability hit
  one target (none today), do they refresh each other? Note only if observed.
- Is the drop tween to scale 5 visibly correct, or does the item end up oversized? (OBSERVED, no FAIL.)
- If QA-PLY-07 shows the cooldown working after all (the `:78` branch not reached in your harness path), record
  the exact input sequence — S4 needs it to decide whether NOTE-20261204-1 stays S2.
