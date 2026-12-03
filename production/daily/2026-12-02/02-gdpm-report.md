# GD/PM Daily Report — 2026-12-02

From: GD/PM · To: Owner · Work date: 2026-12-02 (Wed) · Sprint: sprint-25 · Stage: FINAL (S4)
Inputs: 01-dev-report.md (confirmed by owner 2026-12-02 22:54), 04-qa-report.md (**PARTIAL** — run
`20261203-0234` RUNNER_ERROR; VITALS / ENEMY / PLAYER not run)
Build: `sprint-25` @ `baa9c960` (COMPILED, 36 s). Run date 2026-12-03 (Thu, weekday mode).
S3 status: S3a OK (`976d6cdd`) · S3b **PARTIAL** (Unity hung at SYSTEMS → VITALS, 2 × 90 min timeout) · S3c OK (`4ec3564a`).

## 1. Executive summary
- Overdue: **none.** No approval item carried > 7 days; no DEC open > 14 days (DEC-007 is 2 days old).
- Verdict: **SLIPPED** — day 4 of 5. S25-03 (death → Game Over, Must, BUG-065 at 20th carry) was planned Tue,
  moved to Wed and **not touched again**; 2 working days left. Evidence: STATIC + partial RUNTIME (STATIC group,
  SYSTEMS Play Mode, EditMode 101 / 101). The QA run was PARTIAL, so even without the slip the verdict could not
  exceed CONCERNS.
- QA (S3): STATIC 13 + SYSTEMS 30 + EditMode 101 ran — **0 new failures**; QA-STATIC-08 FAIL → **PASS** (BUG-137
  layer / masks correct in data). VITALS / ENEMY / PLAYER **did not run** (harness stall, NOTE-20261203-6, S2), so
  **no claimed fix has runtime gameplay evidence**: BUG-137 can go to FIXED, not Closed; BUG-130 / BUG-133 / dash
  stay pending. The run also deleted 3 owner-tracked QA test-scene files (restored; NOTE-20261203-7).
- Good day for the S1 / Must list by code: **BUG-137** layer back to 7 (`f03a5d09`, verified in the prefab and by
  QA-STATIC-08), **BUG-130 / S25-04** dash rework (death before dash, no self re-entry, `IsDash` in all class
  controllers, `Exit()` re-enables the hurtbox), **BUG-133** wiring fixed. Dash and knockback remain claims.
- Off-plan: `StatModifier` serialized rename + E-4 `OnValidate` + 24-asset migration (≈0.3d). It silently
  rewrote 3 Paladin effect assets (NOTE-20261203-1): Avatar of Light Ultimate loses its +100000 MagicDamage
  buff, Blessing / Avatar recovery rows became HP +0.1. Owner must confirm the intended numbers (§4 Q1).
- New risk: the dash now leaves **only** on `AnimationEnd` with no fallback timer (NOTE-20261203-3) — the exact
  failure shape of BUG-130. Recommend a 0.05d max-duration guard before calling S25-04 done.
- Carried: A20261201-12 (1 day), A20261201-22 (approved, deferred).
- First thing today: re-run the Play Mode groups in an attended Editor (A20261202-23) — it is the only way to
  verify BUG-137 at runtime before S25-03 (death → Game Over) depends on it.

## 2. Bugs fixed today
| Bug | Change | QA verification | Proposed status | Approval item |
|---|---|---|---|---|
| BUG-137 (S1) | `f03a5d09`: `PlayerTest.prefab` › `Takedamage` `m_Layer` 6 → 7 (re-read at `baa9c960`: `m_Layer: 7`, `PlayerTest.prefab:15`); no mask changed | QA-STATIC-08 **PASS** (layer 7, 10 role weapons can hit the player; was FAIL). QA-ENT-08 × 10 + cascade **NOT RUN** (hang) | **FIXED (STATIC)**; Closed only after QA-ENT-08 runtime PASS (DEC-001 A) | A20261202-1 |
| BUG-133 (S4) | `f03a5d09`: `MovementBase<TCore> : …, IMovement<TCore>` (`MovementBase.cs:9`), `EntityNegativeReciver.OnDamaged` calls `base` (`:19`) | QA-ENT-11 **NOT RUN** (ENEMY group not reached) | **Keep OPEN** — direction / wiring fixed; strength ≈ 0.1 u (`NegativeReceiverBase.cs:51-52`, unit vector × 0.1 s) vs GDD 0.3 u; bosses still pushed (no immunity in code). S25-10 AC not met | A20261202-2 |
| BUG-130 (S2) | `224b8ee5` (death before dash), `0904ea93` (empty `LogicUpdate`, no self re-entry), `f03a5d09` (`Exit()` → `InvicisibleHurtbox(false)`, logs removed); `IsDash` now in Paladin / Archer / Mage / Player controllers (grep) | QA-PLY-06 × 3 **NOT RUN** (PLAYER group not reached) | **Keep OPEN** — the condition for FIXED (QA-PLY-06 PASS × 3) was not met. Residual: no fallback exit (NOTE-20261203-3, merged into BUG-130 by A20261202-26); `negativeReceiver` unchecked is by design A7 | A20261202-3, -26 |
| BUG-096 (S1) | No code today; owner decision B1 (failed / 0-enemy spawn in a combat room → `LogError`, no auto-open). At HEAD non-combat rooms open by type (`RoomGeneraterController.cs:211-213,300-305`: Shop, Rest, Treasure) and the start room via the Champion pedestal (`PedestalChampionController.cs:46`) | B4 (QA-MAP-11, manual) **NOT RUN**. Context PASS / OBS: QA-MAP-06 lists `BuffRoom_PowerShrine` with 0 spawn markers; QA-MAP-10 OBSERVED a 0-enemy room stays sealed (matches B1) | **Re-scope** (stays Open): remaining work = `LogError` on the `EnemySpawner` early returns (`:43-50,62-68`, today `LogWarning`) + confirm the Buff room type opens | A20261202-4 |
| BUG-100 (S2) | No code today; owner decision N2 (permanent item modifiers share one source until demo end) | QA-ITEM-05 / -08 **NOT RUN** (VITALS group not reached); S3a mapped their stale "one source per item" lines to DEC-006 N2 | **FIXED (STATIC)** for the timed-status half (`bb142acc` / `00cc9e56`); per-item removal recorded as accepted (DEC-006 + N2) | A20261202-5 |

Other claims (not bugs): E-4 recovery restriction (`24702638`) — **PASS (STATIC, S3c asset read)**; D1 potion
HP +24.1 — data matches (QA-STATIC-09), pickup QA-ITEM-07 NOT RUN; rename migration — **PASS where run**
(QA-STATIC-03 / -04 / -09, QA-STAT-01…07, EditMode 101 / 101), weapon damage / VIT / ITEM Play Mode NOT RUN.

## 3. Affected systems — what else to check
| Changed system | Wired systems (GDD Dependencies / impact-map) | Risk | Check |
|---|---|---|---|
| Player dash (`PlayerDashState`, `PlayerBasicState`, `PlayerMovement`, `GameConstants`) — PLY | `character-system.md` Dependencies: Input (Space flag, 0.1 s window), Animation (`AnimationOnAction` / `Off` / `End` in each class Dash clip and the `Paladin_Dash_Skill` override), Damage & Health (i-frames via `InvicisibleHurtbox`); Stat system (`MoveSpeed` scales distance); `class-abilities-archer-mage.md:114-116` (Dash cancels ability Start). `GameConstants.cs` has **no impact-map rule** | High — the dash exit depends on one clip event per controller; Slow / Haste / Blur now change dash distance | QA-PLY-06 × 3, new QA-PLY-07 spam, A9 timing; break cases in `03` §4 |
| Player hurtbox layer (prefab) — PLY, VIT | Every enemy weapon mask (Player 7), every player weapon / ability mask (Enemy 6), Trap mask (BUG-136), dash i-frames | High (was S1) | QA-ENT-08, QA-STATIC-08, Paladin cascade cases |
| Knockback (`MovementBase`, `EntityNegativeReciver`) — VIT → ENT, ABL, UI, STAT; IMovement → ENT, PLY | Enemy AI turn-to-attacker (`SetPositionToCheck`), A* path following (knockback vs path velocity), Death (no push on lethal), bosses (GDD immune) | Medium — first time enemies are actually pushed | QA-ENT-11 (distance logged), boss observation |
| Stat system (`StatModifier`, `StatModifierGroup`) — STAT → VIT, CMB, ENT, STATIC | `stat-system.md` Dependencies: Damage & Health, Character / Enemy AI, Per-Run Upgrades, HUD; weapons (`Weapon.cs:92`), items (`EffectReceiverBase.cs:53,75`), statuses (`:139`), `StatSheet.cs:94` (`WithSource` clamp) | High — renamed serialized fields without `[FormerlySerializedAs]`; S1 grep shows 0 old keys at HEAD | All stat / weapon / item cases; QA-STATIC-03 / -09 after the QA path fix |
| Recovery effects (`RecoveryReductionStatsEffect`, `ModifierCurrentStatsEffect` `OnValidate`) — ABL, ITEM | Abilities v2 AB-E11 / AB-E13 (status auto-fill), AB-K1 table (Blessing, Avatar of Light); item effects | Medium — Editor-time rewrite of assets on every validate; already changed 3 Paladin assets | Paladin Utility / Ultimate cases; NOTE-20261203-1 triage next run |
| Item data (potion) — ITEM → ENT | Drop on enemy death, pickup | Low | QA-ITEM-07 real potion |
| QA harness (`QAStaticChecks.cs:446-459`) — QA | QA-STATIC-03 / -09 property paths | Medium for the run (false "field renamed?" findings) | Done in S3a `976d6cdd`; QA-STATIC-03 / -09 read the new names (0 "field renamed?" lines) |
| Rooms (no code; B1 / B4) — MAP → ENT | `map-system.md`, BUG-096, BUG-099 | S1 class if a Buff room stays sealed | B4 Play Mode check |

## 4. Unclear issues — double check with owner
| # | Question | Why it matters | Suggested answer |
|---|---|---|---|
| 1 | NOTE-20261203-1: the re-save in `8ee8ebb6` changed 3 Paladin assets. Are these the values you want? Blessing recovery → HP +0.1; Avatar of Light recovery → 2 × HP +0.1; Avatar of Light "Gain For Time" → status Blur (12), Evasion +0.1 / MoveSpeed +0.1 for 20 s (was ArcaneSurge, MagicDamage +100000) | The Ultimate lost its huge test buff; the recovery rows are 0.1 placeholders. AB-E11 already said both recovery assets were "wired wrong, fix in the assets" (owner 2026-11-26), so this may be your S25-12 fix | Treat as S25-12 in progress: author real numbers (e.g. Blessing heal, Avatar heal, Blur values) from `status-debuff-stat-combos.md`; remove the duplicate HP row in Avatar |
| 2 | Should an instant recovery effect be able to carry the instant statuses Heal (18), ManaSurge (20), ManaBurn (15)? `RecoveryReductionStatsEffect.OnValidate` now forces `statusType = None` and skips `base.OnValidate()` | AB-E13 says every stat effect keeps its `statusType` for the auto-fill; the new code makes those three enum values unusable | Keep None for now (simplest), record in AB-E13 that instant effects have no status; revisit with the HUD / dispel work |
| 3 | Dash rules: (a) no cooldown — mashing Space gives the hurtbox off ≈ 40 % of the time (0.167 s of each ≈ 0.4 s dash); (b) a rooted player (MoveSpeed 0) still gets the i-frames; (c) a stun (`IMovement.Lock`) does not stop `Dash()` (`PlayerMovement.cs:38` writes `rb.velocity` directly) | Dash is the core defensive verb; these define whether it can be abused | (a) add a dash cooldown knob (e.g. 0.5 s) after the A2 balance pass; (b) + (c) Root / Stun block the dash input entirely (A20261202-12) |
| 4 | Which room type is `BuffRoom_PowerShrine`, and should it open on entry? Code auto-opens Shop / Rest / Treasure only (`RoomGeneraterController.cs:300-305`) | B4 expects Start / Shop / Rest / Buff to open; a sealed Buff room is a run soft-lock (BUG-096) | Add the buff room's type to the auto-open list if it has no enemies |
| 5 | 01 §7 says D7 and C3 are deferred; §8 lists "D6, D7, E-5 dropped" and "B3 dropped". What are D6, D7 and B3, and is D7 deferred or dropped? | S2 cannot see the memory notes; the DEC entries need the exact wording | Owner states each in `/daily-review` |
| 6 | Potion: the Mana row has `Value: 0` (a no-op on the current-stat path). Remove it, or give it a mana amount? | A 0 row looks like data; on the max-stat path the same row would become +0.1 by the clamp. QA asks the same (04 §7 Q2): QA-STATIC-09 keeps FAILing on `modifier 0 has value 0` until this is answered | Remove the row (then the QA-STATIC-09 FAIL clears without a known-issue entry) |
| 7 | Knockback: finish S25-10 this sprint (0.3 u / 0.1 s, bosses immune) or defer to Sprint 26? | GDD (A20261201-6) says 0.3 u and bosses immune; code gives 0.1 u and pushes bosses | Defer — 2 days left and S25-03 is still untouched |
| 8 | 36 untracked Erika buff asset files are in the PM worktree (`Assets/Sprite/Erika/`, `Assets/Animation/Player/Archer/Ability-Skill/Buff/`). Yours? | The pipeline never commits them; they may be lost or picked up by a run | Move them to the owner folder and commit there |

## 5. Design alignment
Game-designer view (S2). Sources: `character-system.md`, `stat-system.md`, `abilities-v2-system.md`,
`map-system.md`, `item-system.md`, `docs/ui/ui-ux-flow.md`.

| System | Deviation | Proposal (update GDD / flag code) | Approval item |
|---|---|---|---|
| Character — **dash** | `character-system.md` has **no Dash state at all** (Player States table `:78-86`, priority line `:89`, no tuning knob). The only dash text is in the superseded v1 `skill-ability-system.md:155-160,222-223,285` (`DashAbility`, mouse direction, `dashingPower` SO). Code: direction = move input, else mouse; speed = `MoveSpeed × DASH_POWER (2.5)` during OnAction..OffAction (≈ 1.33 u); i-frames in that window; exit only on `AnimationEnd`; death checked before dash, but applied after the dash (≤ 0.4 s, R1); Root blocks the dash only through MoveSpeed = 0; `DASH_POWER` is a `public static float`, not an SO value (Tuning Knobs rule `:220`) | Update GDD: add a Dash row (entry Space, exit `AnimationEnd`, movement formula), place Dash in the transition priority (Death > Dash > …), Formulas (`dashDistance = MoveSpeed × DASH_POWER × window`), Edge Cases (death mid-dash R1; missing clip event → stuck, needs a guard; Slow / Haste change distance; Root, Stun, spam per §4 Q3), Tuning Knob `DASH_POWER` 2.5 `[CONSTANT — SO after balance pass A2]`. Flag code: fallback exit (NOTE-20261203-3) | A20261202-14 |
| Abilities v2 / stat — **recovery is HP / Mana only** (E-4) | AB-E11 / AB-E13 describe `statusType` on every stat effect and the auto-fill; code now forces `statusType = None` on `RecoveryReductionStatsEffect` and converts non-vital rows to HP in the Editor (both instant classes). `VitalStatType` includes **Coin**, so a Coin row passes the check though Coin has no current value (AB-C9, AB-E8). AB-E12 says "a 0 row becomes 0.1" — true only on the `WithSource` path. AB-K1 rows `:298-299` (Blessing, Avatar of Light) are stale | Update GDD: new rule "an instant vital effect (`RecoveryReductionStatsEffect`, `ModifierCurrentStatsEffect`) acts on HP / Mana only; non-vital rows are converted to HP in the Editor; it carries no `StatusType`" (pending §4 Q2); note Coin; correct the AB-E12 clamp sentence; refresh AB-K1 rows after §4 Q1. Flag code: `OnValidate` without `base.OnValidate()`, misleading warning, no `SetDirty` (NOTE-20261203-2, next triage) | A20261202-15 |
| Stat system — field names | `stat-system.md:106-110` names `statsModifiers` and says data is "preserved through `FormerlySerializedAs("authoredModifiers")`" — both gone; `:112-118` names lowercase `value` / `impactType` and says the constructor clamps every row | Doc update: `GetStatsModifiers` (public `List`), public fields `TargetStatType / Type / ImpactType / Value / Source`, no `FormerlySerializedAs` (an asset from an older branch loads empty), clamp only via `WithSource` | A20261202-16 |
| Map — rooms B1 / B3 / N7 | `map-system.md:28,44,406,468` still describe the reverted `40d2c793` rule ("rooms without markers open at once", "doors stay sealed"); code opens Shop / Rest / Treasure by type and Start via the pedestal. Owner B1: a combat room whose spawn fails or yields 0 enemies logs an error and **keeps its doors shut** — this deliberately differs from the BUG-096 fix direction ("emit `ON_OPEN_DOOR` on every early return"). N7: upgrade rooms get a bonfire (the only place the stats panel opens, DEC-002) | Update GDD: door rule by room type (auto-open list), B1 failed-spawn rule (loud error, no auto-open — a content bug must be visible), N7 bonfire in upgrade rooms; re-scope BUG-096 (A20261202-4); BUG-099 (doc drift) can then close | A20261202-17 |
| UI — C8 / C9 / C10 | Owner decisions not yet in `docs/ui/ui-ux-flow.md`: gameplay input disabled while a pausing panel is open (C8), rebinding rows hidden (C9), minimap enabled; skill tree and EXP removed (C10). C3 deferred, C6 / C7 dropped | Doc update in `ui-ux-flow.md` (and `systems-index.md` row 16 Minimap); code follows in Sprint 26 | A20261202-18 |
| Items — D6–D9 / N2 / E-2 / N6 | `item-system.md:134` still says item and timed buff share source `this` (BUG-100); DEC-006 + N2 now: items share the receiver source **until demo end**, timed statuses own source. E-2: delete `ResourceType` (still serialized, e.g. potion `ResourceType: 1`). D9: no shop (scope table `:22,31` agrees). D8: delete `PlatiumOre 0-5.asset`. N6: owner fixes level-up with coin (`:175-180` Wallet section is "proposed") | Update GDD: Edge Cases `:134`, scope (no shop for the demo), remove `ResourceType`, coin level-up (N6) once built; D6 / D7 wording after §4 Q5 | A20261202-19 |

## 6. Pending and decision log
Ages counted to the run date 2026-12-03.

| DEC / item | Question | Age (days) | Status |
|---|---|---|---|
| DEC-007 | 4th Archer skill (Barbed Arrow / Disengage Shot / Mark & Execute) | 2 (raised 2026-12-01, due 2026-12-08) | Open, within SLA — carried as A20261201-12 |
| A20261201-12 | Same DEC-007 approval item | 1 | Carried (owner: mechanics not known yet) |
| A20261201-22 | Abilities v2 AB-K1 / OQ-10 / `class-abilities-archer-mage.md` `(GDD)` folder cleanup | 1 | Approved, deferred until the Archer kit is done — tracked, no decision needed |
| Owner decisions of 2026-12-02 (note §6) | Dash A2 / A3 / N8 / R1 / R3 / A7; rooms B1 / B3 / N7; UI C3 / C6–C10; items D6–D9 / N2 / E-2 / E-5 / N6 | 0 (decided by owner, not yet logged) | Record as DEC-008 … DEC-011 (Decided) — A20261202-8 … -11 |
| Dash rules (new) | Cooldown; Root / Stun block the dash? | 0 | New open DEC — A20261202-12 |
| QA test-scene location (new, S4) | `QAPlayerFlowRunner` saves a tracked scene under the QA-owned, git-ignored `Assets/QA/Scenes/`; the night run deletes it (NOTE-20261203-7) | 0 | New open DEC — A20261202-24 |
| Inbox "Needs owner" without a DEC | none open (all open notes are < 2 days and not marked Needs owner) | — | — |
| DEC-001 … DEC-006 | — | — | Decided 2026-12-02 |

## 7. Risk register
| Risk | New / accepted / expiring | Impact | Mitigation |
|---|---|---|---|
| S25-03 death → Game Over untouched on day 4 (Tue + Wed planned); BUG-065 at 20th carry; demo item 1 | Existing, worsening | High — sprint goal fails a 15th time | Thu first task (0.2d); nothing else until it is in |
| Dash exits only on `AnimationEnd`, no fallback (NOTE-20261203-3) | New | High — any missing / interrupted clip event soft-locks the run (BUG-130 shape) | Max-duration guard 0.05d as S25-04 remainder; QA break case with the Paladin override |
| Editor-time `OnValidate` rewrites shared SO data (3 Paladin assets changed unnoticed) | New | Medium — silent balance changes on any re-save | §4 Q1; `base.OnValidate()`; diff asset commits for `statusType` changes |
| Serialized rename without `[FormerlySerializedAs]` | Accepted by owner | Low at HEAD (0 old keys); any asset on an old branch loads empty | QA-STATIC-03 after path fix |
| Death up to 0.4 s late mid-dash (R1) | Accepted by owner | Low | Known-issue entry; revisit with A2 |
| Knockback weaker than GDD, bosses pushed | Existing (BUG-133) | Low-Medium (feel) | Defer S25-10 remainder (§4 Q7) |
| Mixed commits: `24702638` "fix bug" = stat rename + E-4 + asset move; untracked owner files in the PM worktree | Existing | Medium — reviews miss side effects | One system per commit; asset commits separate (S25-F1 AC) |
| Playtest at 32nd carry; Saturday playtest is the last chance this sprint | Existing | High | Sat 2026-12-05 0.1d reserved |
| QA harness stalls at the SYSTEMS → VITALS transition in the unattended night run (NOTE-20261203-6; 2nd silent stall after `20261127-0228`) | New | High — 3 of 5 groups lost; no runtime verification of any Must fix this sprint if it repeats; 3 h of night budget burnt | Attended re-run today; harness watchdog / `delayCall` fallback / resume in an owner-compiled session (A20261202-23) |
| Night run deletes owner-tracked files under `Assets/QA/Scenes/Test/` (NOTE-20261203-7) | New | Medium — silent loss of owner work if the orchestrator does not restore | Orchestrator restore (done today); DEC A20261202-24 |

## 8. Sprint progress
Baseline `sprint-25-daily-plan.md` (after the 2026-12-02 review): Must 0.7d, Should 1.15d, Feature ≤ 0.75d,
buffer 1.0d (≈0.1d left). Effort below is a PM estimate from the diffs.

- Burn: **≈0.6d done (claimed) / 2.6d planned** · Must: ≈0.35d / 0.7d claimed (S25-02 ✅, S25-11 code ✅,
  S25-04 code ✅ pending QA + guard) — **0 Must items runtime-verified today** · Should: S25-10 ≈0.05d of 0.1d,
  S25-12 partial (assets re-saved, values open), S25-09 / S25-13 not started.
- Planned for Wed: S25-11 ✅ (code) · S25-03 ⬜ **missed again** · S25-04 🟡 → code done · S25-10 🟡 partial ·
  S25-09 ⬜.
- Off-plan work today: ≈0.3d (stat field rename, E-4 `OnValidate`, 24-asset migration) ≈ **45 % of the day**.
  `DASH_POWER` constant counts as S25-04; the re-save of the Paladin / potion assets overlaps S25-12.
- Tasks moved: S25-11 ⬜ → ✅ (STATIC, Closed with QA) · S25-04 🟡 → 🟡 (code done, guard + QA left) ·
  S25-10 ⬜ → 🟡 · S25-12 ⬜ → 🟡 · S25-03 ⬜ → ⬜ (Thu first).
- **Scope check (`/scope-check sprint-25`):** baseline 15 items (11 original + S25-10 … S25-13 approved
  2026-12-02). Unapproved additions so far: BUG-132 fix, repo cleanup, pipeline set-up (Tue), stat rename +
  migration, E-4 recovery restriction (Wed) = **5 (+33 %)**, removed 0; by effort ≈0.7d off-plan / 2.6d
  planned ≈ **+27 %**. **Scope Verdict: FAIL** — Significant Creep (25–50 %).
  - Keep: E-4 / migration (done; needed for the rename it caused). Cut: nothing new before S25-03.
    Defer to Sprint 26: A2 balance pass, S25-10 strength / boss immunity, C8–C10 UI, E-2, D8, N6, B1 `LogError`
    (unless the Buff room is sealed). Flag: a 16th "Must untouched, off-plan done" week.
  - Run `/scope-check sprint-25` again after cuts are made to verify the verdict improves.

## 9. Bug trend
- Open: **37** (S1 6: BUG-087, -092, -096, -108, -122, -137; S2 11; S3 14; S4 6) → 36 if A20261202-1 is
  applied (BUG-137 FIXED), + 1 if A20261202-6 is approved (BUG-130 no longer drops: QA-PLY-06 not run).
- New inbox notes today: **7** (NOTE-20261203-1 … -5 from S1, STATIC; NOTE-20261203-6 S2 harness stall and
  NOTE-20261203-7 S4 deleted owner files from S3) · fixed claimed: **3** bugs (BUG-137, BUG-133 partial,
  BUG-130) + E-4, D1, migration · confirmed by QA: **0 at runtime**; STATIC-tier support for BUG-137
  (QA-STATIC-08 PASS), E-4 and the migration. Open count after approvals: 36 (BUG-137 FIXED); BUG-130 stays Open.
- S4 triage of the same-day notes where obvious: NOTE-20261203-3 → BUG-130 residual (A20261202-26);
  NOTE-20261203-4 → Duplicate of BUG-133 (A20261202-25); NOTE-20261203-5 → resolved, no bug (A20261202-27).
  NOTE-20261203-1 and -2 wait for §4 Q1 / Q2 / Q6 (next run).
- Inbox triage today (notes ≥ 1 day old): NOTE-20261202-2 second half → Confirmed S4 (A20261202-6);
  NOTE-20261202-4 capture scenes → Duplicate of BUG-128 (A20261202-7).

## 10. Doc debt
| Doc | Out of date because | Approval item |
|---|---|---|
| `design/gdd/character-system.md` | No Dash state, formula, edge cases or knob | A20261202-14 |
| `design/gdd/abilities-v2-system.md` AB-E11, AB-E12, AB-E13, AB-K1 `:298-299` | E-4 recovery rule; clamp sentence; Paladin data changed | A20261202-15 |
| `design/gdd/stat-system.md:106-118` | Field rename, `FormerlySerializedAs` removed, clamp moved | A20261202-16 |
| `design/gdd/map-system.md:19,28,44,406,468` | Door rule by room type; B1; N7 | A20261202-17 |
| `docs/ui/ui-ux-flow.md`, `systems-index.md` row 16 | C8–C10 | A20261202-18 |
| `design/gdd/item-system.md:134` and scope / Wallet sections | N2, E-2, D9, N6 | A20261202-19 |
| Still pending from 2026-12-01 | AB-K1 `(GDD)` folders (A20261201-22, deferred) | carried |

## 11. Rule / process impact
| Rule change | Code / docs covered | Re-check status |
|---|---|---|
| `.claude/rules/bug-inbox.md` (DEC-001 A lifecycle, `9026057e`) | Bug status lines; S3 fix-verification table | Applied in §2 (FIXED (STATIC) → Closed only after S3 PASS). QA-testable through `03` §6 |
| `pm-daily` finish-before-next, S3 split (`35d91fb1`); decision table (`5109d7a1`) | This pipeline | Applied in this run |
| `dev-daily` diff-based commit mapping (`5109d7a1`, report Q6 follow-up) | `/dev-daily` | Worked: 01 mapped all 8 commits; one unmentioned side effect still slipped (`dashPower: 0` in the prefab) |
| Prefab layer change named in the note (BUG-137 lesson) | `PlayerTest.prefab` | Named in note and 01 §6 — QA-STATIC-08 re-checks |

## 12. Milestone / demo readiness
- `production/demo-checklist.md`: 0 / 12 ready (last count 2026-12-01; not re-read by S2) · moved today: none
  closed (no runtime evidence).
  - Item 1 (death → Game Over → restart): **unblocked** by the BUG-137 fix (enemies can kill the player again)
    but S25-03 not started.
  - Dash (core verb): code complete for all classes, QA-PLY-06 NOT RUN (harness stall).
  - Hurtbox data for item 1 confirmed by QA-STATIC-08; damage landing at runtime (QA-ENT-08) not yet run.

## 13. QA results (filled in S4)

> **Update 2026-12-03 09:31:** the owner asked for an attended re-run, `20261203-0907` (full, 22 min, no hang).
> PASS 220 / FAIL 7 / KNOWN 10.
> - BUG-137 has **RUNTIME PASS** (QA-ENT-08 x10), so A20261202-1 can go to Closed.
> - Dash BUG-130: QA-PLY-06 x3 "moved 0" was a **test defect** (corrected 10:40: `CaseDash` measured only after the dash had ended; fixed in QA `d0e5d086`, re-run pending). The owner's manual dash works. A20261202-3 waits for the re-run.
>   **Re-run `20261203-1038`:** Paladin and Archer PASS (1.44 u, exit 0.45 s, one dash per press); **Mage FAIL**
>   (enters and exits the dash, but peak speed 0, distance 0). Cause unknown; owner manual Mage check needed
>   (`04` section 10).
>   **Resolved (run `20261203-1200`):** the Mage FAIL was a test defect — the solid probe target, left at
>   (4.32, 3.20) by the Archer cases, blocked the Mage dash lane. With the target parked (QA `28555644`), all three
>   classes PASS (1.28–1.44 u, exit 0.45 s, one dash per press). BUG-130 dash fix verified at runtime (`04` section 11).
> - BUG-133: the enemy moves 0.08 on a hit, about 0.1 u against 0.3 u in the GDD (partial).
> - C1 death has RUNTIME PASS (QA-VIT-07).
> - QA-ITEM-08 FAIL is a test defect (N2 shared source).
>
> Details are in `04-qa-report.md` section 9. The tables below are from the night run and are superseded where they differ.
Source: `04-qa-report.md`, run `20261203-0234` on `sprint-25` @ `baa9c960`, daily mode with deep P2 for 9 systems.

**Run status: PARTIAL.**

| Stage | Result | Commit / evidence |
|---|---|---|
| S3a (QA config before the run) | OK — cases QA-PLY-06…10, QA-ITEM-07.RealPotion, QA-STATIC-16 / -17, QA-MAP-11 added; `QAStaticChecks.cs` property paths renamed; `impact-map.json` rule for `GameConstants`; known issues: BUG-130 mapping removed from QA-PLY-06, R1 accepted on QA-PLY-09, BUG-133 / DEC-006 N2 / NOTE-20261203-1 / -5 entries | `976d6cdd` |
| S3b (runner) | **PARTIAL — RUNNER_ERROR (exit 2).** STATIC 13 cases, SYSTEMS 30 cases, EditMode 101 tests ran; Unity then hung at the SYSTEMS → VITALS group transition, 90 min timeout, retry hung at the same point, second timeout. **VITALS / ENEMY / PLAYER NOT RUN** (≈ 190 cases). No `results.json`, `diff-results.ps1` not run | `067f2732` (partials, `run.log`) |
| S3b side effect | The run deleted 3 owner-tracked files in `D:/Fork/Game-RPG`: `Assets/QA/Scenes/Test.meta`, `Assets/QA/Scenes/Test/QAPlayerFlow.unity`, `.unity.meta` — restored by the orchestrator with `git checkout HEAD`; owner folder clean on the same branch | NOTE-20261203-7 |
| S3c (classification, config after the run) | OK — partials classified with the `diff-results.ps1` rules; `static-baseline.txt` QA-STATIC-09 potion lines updated, 7 stale lines removed; QA-STATIC-13 BUG-122 entry removed | `4ec3564a` (pushed) |

- Run: **PASS 137** (STATIC 7, SYSTEMS 29, EditMode 101) · **FAIL 3** · **KNOWN 3** · SKIP 0 · OBS 1 (QA-MAP-10)
  · new FAIL: **0 cases** (1 new finding line in QA-STATIC-09, already NOTE-20261203-2) · fixed: 1 (QA-STATIC-08
  FAIL → PASS) · flaky: not computed.
- Fixes verified: **0 / 6 at RUNTIME**; STATIC-tier support for 3 (BUG-137 data, E-4, migration where run).

**Fix verification**

| Bug / claim | Case | Result | Proposed status effect |
|---|---|---|---|
| BUG-137 hurtbox layer | QA-STATIC-08 | **PASS (STATIC nature)** — layer 7, 10 role weapons can hit the player | FIXED allowed (A20261202-1) |
| BUG-137 | QA-ENT-08 × 10, cascade QA-CMB-02 / -03.Paladin, QA-ABL-01 / -02.Paladin.*, QA-PLY-03, QA-PLY-05 | **NOT RUN** — ENEMY / PLAYER not reached | Not Closed (DEC-001) |
| BUG-133 knockback | QA-ENT-11 (QA-ENT-18 / QA-VIT-17 planned, no suite code) | **NOT RUN** | Stays Open (A20261202-2) |
| BUG-130 / dash A4 / A5 | QA-PLY-06.Paladin / .Archer / .Mage (QA-PLY-07 / -09 planned) | **NOT RUN** | Stays Open (A20261202-3) |
| E-4 non-vital recovery rows | asset read by S3c (QA-STATIC-16 / -17 planned) | **PASS (STATIC)** — 4 assets, every row HP or Mana, 0 old keys | No bug; GDD item A20261202-15 |
| D1 potion | QA-ITEM-07.RealPotion | **NOT RUN**; data matches (QA-STATIC-09 `HP +24.1`, `Mana +0`) | — |
| C1 death clips (BUG-122 context) | QA-STATIC-13 | **PASS** — 8 death clips per class send `AnimationOnAction`; runtime QA-VIT-07 NOT RUN | BUG-122 unchanged |
| Serialized rename migration | QA-STATIC-03 / -04 / -09, QA-STAT-01…07, EditMode | **PASS where run**; VIT / ITEM / CMB / ABL weapon-damage cases NOT RUN | NOTE-20261203-5 resolved (A20261202-27) |
| B4 doors | QA-MAP-11 (manual) | **NOT RUN**; QA-MAP-06 PASS (Buff room has 0 spawn markers), QA-MAP-10 OBSERVED (0-enemy room sealed = B1) | A20261202-4 |

**STATIC root-cause groups (6 raw FAILs)**

| Group | Cases | Verdict |
|---|---|---|
| A. Legacy baseline + BUG-128 capture scenes | QA-STATIC-01 (99 findings) | KNOWN, unchanged |
| B. Owner-accepted WIP (A20261201-7) | QA-STATIC-12 (6), QA-STATIC-03 1 line | KNOWN |
| C. Rename migration | QA-STATIC-03 (84 = 83 baseline + 1 WIP) | KNOWN — 0 renamed-key findings outside the baseline; the "BUG-105 / BUG-121 regression?" remark is a false alarm |
| D. Stale test baseline | QA-STATIC-09 potion info lines | Fixed in `4ec3564a` (test defect) |
| E. Real data finding | QA-STATIC-09 `New Recovery Effect Definition.asset: modifier 0 has value 0` | FAIL on purpose — NOTE-20261203-2 (2), §4 Q6 |
| F. BUG-132 residual | QA-STATIC-02 (missing guid in `Depot Item 1.asset`), QA-STATIC-10 (Rare 50 % slot empty) | FAIL — BUG-132 claimed fix incomplete, stays Open |

**Hang diagnosis (QA, medium confidence): harness / Editor-loop stall, not game code.**
- Both attempts: last line `[QA] SYSTEMS: 30 cases, 0 FAIL`, then Play Mode exited normally, then 90 min of
  licensing / cache lines only. In the good run `20261202-1104` the next step (`QASceneBuilder.Build` via
  `QARunner.Advance`, scheduled with `EditorApplication.delayCall` in `OnPlayModeChanged`) logs at once; here it
  never started.
- No game code is on that path; the 2026-12-02 game changes have no play-mode-exit Editor hook; the two new
  `OnValidate` methods already ran during STATIC without error; the harness diff is comments and path renames.
- SYSTEMS → VITALS is the first transition that depends on `delayCall` (STATIC → SYSTEMS runs inside
  `RunFromCommandLine`), which fits both attempts stopping at the same point in a minimized, unattended Editor.
  Precedent: `20261127-0228` attempt 1 stalled silently for 90 min.
- Harness gaps: no log when the advance is scheduled / starts, no fallback if `delayCall` does not fire, no
  stall watchdog (90 min per attempt), `Begin()` deletes partials so the retry repeats finished groups.
- PM reading: the cause is plausible but unproven; the first attended re-run decides it — if it also stalls with
  the Editor visible, focus / minimization is ruled out and the harness needs the extra log lines first.

- QA questions back to GD/PM (04 §7):
  1. Re-run the missing groups today in an attended Editor, or wait for the next night run? → **Re-run today**
     (A20261202-23); without it no Must fix of this sprint is verified before Saturday.
  2. Potion Mana `Value: 0` row: intended or delete? → owner question §4 Q6 (recommend delete).
  3. `QAPlayerFlowRunner.ScenePath`: move out of `Assets/QA/` or make the runner preserve tracked files? →
     decision A20261202-24 (recommend move).
- QA known-issue proposals (04 §8): remove the QA-STATIC-03 BUG-105 / BUG-121 finding entries once those bugs'
  status is confirmed; QA-STATIC-09 value-0 line waits for §4 Q6; QA-STATIC-02 / -10 stay FAIL (BUG-132) —
  folded into A20261202-20.

## 14. Suggested priorities for the next working day
1. **Attended QA re-run** (start of day, Editor visible, session unlocked): `Tools > QA > Automation > Run P0 + P1`
   or `run-weekly.ps1 -Project D:/Fork/Game-RPG -NoSprintMerge` — verifies BUG-137 at runtime, dash (BUG-130)
   and knockback (BUG-133). Report the result in tonight's personal note.
2. **S25-03 death → Game Over** (0.2d, Must, 3rd planned day) — BUG-122 remainder, BUG-086, BUG-065, DEC-004
   despawn. Testable once the hurtbox is back on layer 7 (data confirmed by QA-STATIC-08).
3. **Dash guard** (0.05d, S25-04 remainder): force the exit after clip length + margin (NOTE-20261203-3).
4. Answer §4 Q1 (Paladin numbers) and Q6 (potion Mana row) — 10 minutes in the Inspector.
5. Close the Editor before 02:00 so tonight's S3 can run; harness watchdog work only after S25-03 is in.
6. Saturday playtest prep (S25-01, 32nd carry).

## 15. Approval list
| ID | Type | Proposed action | Evidence | Default if not approved | Age (days) |
|---|---|---|---|---|---|
| A20261202-1 | bug-status | BUG-137 → **FIXED (STATIC)**, Fixed in `f03a5d09`; append QA run `20261203-0234`: QA-STATIC-08 PASS (layer 7, 10 role weapons can hit the player); QA-ENT-08 × 10 NOT RUN. **Not Closed** (DEC-001) — Closed after QA-ENT-08 runtime PASS | `PlayerTest.prefab:15` `m_Layer: 7` at `baa9c960`; `partial-STATIC.json` (04 §2) | Carry; bug stays Open | 0 |
| A20261202-2 | bug-status | BUG-133: keep **OPEN**; append 2026-12-03 section: wiring fixed in `f03a5d09` (`MovementBase.cs:9`, `EntityNegativeReciver.cs:19`); remaining: strength 0.1 u vs GDD 0.3 u (`NegativeReceiverBase.cs:51-52`), no boss immunity, facing / push vectors not split; S25-10 partial; QA-ENT-11 NOT RUN (run `20261203-0234`) | Code at `baa9c960`; `character-system.md:135-151,235-237`; NOTE-20261203-4; 04 §2 | Carry | 0 |
| A20261202-3 | bug-status | BUG-130: **keep OPEN** (S4 update — the FIXED condition, QA-PLY-06 PASS × 3, was not met: PLAYER group NOT RUN). Append the code fixes (`224b8ee5`, `0904ea93`, `f03a5d09`; `IsDash` in the 4 controllers) and "QA-PLY-06 NOT RUN, run `20261203-0234` harness stall". FIXED + Closed together when QA-PLY-06 PASSes × 3 **and** the max-duration guard (A20261202-26) is in | `PlayerDashState.cs:27-31,58-64`; `PlayerBasicState.cs:32-41`; `PlayerInputHandle.cs:313`; grep `m_Name: IsDash` (4 controllers); 04 §2 | Carry; bug stays Open | 0 |
| A20261202-4 | bug-status | BUG-096: append owner decision B1 and the HEAD state; re-scope to (1) `EnemySpawner` early returns log `LogError` (no auto-open, by design B1), (2) every marker-less non-combat room type opens on entry (Shop / Rest / Treasure today; Buff per §4 Q4); verify with B4 Play Mode check (QA-MAP-11 manual, NOT RUN). Append QA context: QA-MAP-10 OBSERVED (0-enemy room stays sealed, as B1), QA-MAP-06 PASS (Buff room has 0 spawn markers → it will seal unless its type is auto-opened). Stays Open | `RoomGeneraterController.cs:207-219,300-305`; `PedestalChampionController.cs:46`; `EnemySpawner.cs:43-68`; 04 §1 SYSTEMS | Carry | 0 |
| A20261202-5 | bug-status | BUG-100 → **FIXED (STATIC)** for overlapping timed buffs (status registry `bb142acc` / `00cc9e56`, each `ActiveStatus` its own source); record the item half as accepted by DEC-006 + N2 (shared receiver source until demo end). Closed after a QA check of two overlapping timed buffs + an item buff (QA-ITEM-05 / -08 NOT RUN today; S3a mapped their stale per-item source lines to DEC-006 N2) | `EffectReceiverBase.cs:69-76,139`; AB-E22; DEC-006; `976d6cdd` known issues | Carry | 0 |
| A20261202-6 | bug-new | NOTE-20261202-2 (second half) → **Confirmed, S4**: "`ItemController.effects` is a `[SerializeField] IReadOnlyList` (never serialized), so `Interact()` throws NRE at `foreach (var effect in effects)` when an item was not set up by `SetDataItem()` (scene-placed item)". Fix direction: null guard + plain `List` / drop the attribute. Latent: spawned drops always call `SetDataItem()` | `ItemController.cs:9,17-22,37` at `baa9c960` (re-read) | Carry; note stays open | 0 |
| A20261202-7 | bug-status | NOTE-20261202-4 (capture scenes half) → **Duplicate of BUG-128**: append — after the art move `b2ab1dc9` the `*_8dir_capture.unity` scenes also reference moved `.fbx` / `*_inplace.anim` guids; delete them or move to `art-source/` with BUG-128. Trap half already answered (intended) | NOTE-20261202-4; BUG-128 | Carry | 0 |
| A20261202-8 | decision | Record **DEC-008 Dash (Decided 2026-12-02)**: A3 / N8 constant `DASH_POWER` 2.5 × MoveSpeed (Root blocks by MoveSpeed); exit only on `AnimationEnd`; R1 death after the dash ≤ 0.4 s = accepted risk; R3 redundant branch kept; A7 no null checks between core components (permanent); A2 balance pass pending (due: Sprint 26) | 01 §5, §7, §8 | Carry; decisions live only in memory notes | 0 |
| A20261202-9 | decision | Record **DEC-009 Rooms (Decided)**: B1 failed / 0-enemy combat spawn → `LogError`, no auto-open; B3 dropped (wording per §4 Q5); N7 bonfire in upgrade rooms | 01 §8 | Carry | 0 |
| A20261202-10 | decision | Record **DEC-010 UI (Decided)**: C8 gameplay input disabled while a pausing panel is open; C9 hide rebinding rows; C10 enable minimap, remove skill tree / EXP; C3 deferred; C6 / C7 dropped | 01 §8 | Carry | 0 |
| A20261202-11 | decision | Record **DEC-011 Items (Decided)**: D9 no shop; N2 shared modifier source until demo end (extends DEC-006); E-2 delete `ResourceType`; D8 delete `PlatiumOre 0-5.asset`; N6 owner fixes level-up with coin; D6 / D7 / E-5 per §4 Q5 | 01 §7, §8 | Carry | 0 |
| A20261202-12 | decision | New **open DEC — dash rules**: (a) dash cooldown (none today, spam ≈ 40 % i-frames)? (b) Root blocks the dash input, not just its distance? (c) Stun (`IMovement.Lock`) blocks the dash? Recommended: (a) yes, knob after A2; (b) yes; (c) yes | §4 Q3; `PlayerMovement.cs:36-40`; `MovementBase.cs:1-20` (`CanMove` contract) | Carry (due 7 days) | 0 |
| A20261202-13 | plan | Update `sprint-25-daily-plan.md`: Wed log; S25-11 ✅ (STATIC, Closed with QA); S25-04 🟡 code done + **0.05d guard** (NOTE-20261203-3) from buffer; S25-10 🟡 (remainder deferred to Sprint 26 if §4 Q7 = defer); S25-12 🟡; S25-03 → **Thu first**; off-plan ≈0.3d (stat rename / E-4 / migration); scope check FAIL +33 %; verdict SLIPPED; QA run PARTIAL (0 runtime verifications, attended re-run Thu first, ≈0.1d from buffer); Sprint 26 backlog: A2, C8–C10, E-2, D8, N6, B1 `LogError` | §8; 01 §2 | Carry; plan unchanged | 0 |
| A20261202-14 | gdd | `character-system.md`: add the Dash state (table, priority Death > Dash > …, formula `MoveSpeed × DASH_POWER × window`, edge cases R1 / missing event / Slow-Haste / Root-Stun / spam, tuning knob `DASH_POWER` 2.5 constant → SO after A2, AC "one press = one dash ≈ 1.33 u, never stuck") | §5 row 1; `PlayerDashState.cs`; `GameConstants.cs:134-135` | Carry; GDD has no dash | 0 |
| A20261202-15 | gdd | `abilities-v2-system.md`: instant vital effects act on HP / Mana only (non-vital rows → HP in Editor), carry no `StatusType` (pending §4 Q2), Coin caveat; fix the AB-E12 clamp sentence (clamp only via `WithSource`); refresh AB-K1 Blessing / Avatar rows after §4 Q1 | `RecoveryReductionStatsEffect.cs:7-21`; `ModifierCurrentStatsEffect.cs:7-19`; `StatModifier.cs:44-54`; `EffectReceiverBase.cs:50-67` | Carry | 0 |
| A20261202-16 | doc | `stat-system.md:106-118`: new field names (`GetStatsModifiers` list; public `TargetStatType / Type / ImpactType / Value / Source`), `FormerlySerializedAs` removed, clamp only via `WithSource` | `StatModifier.cs:32-41`; `StatModifierGroup.cs:20` | Carry | 0 |
| A20261202-17 | gdd | `map-system.md`: door rule by room type (auto-open Shop / Rest / Treasure; Start via Champion pedestal; Buff per §4 Q4), B1 failed-spawn rule, N7 bonfire in upgrade rooms; fix `:19,28,44,406,468` | `RoomGeneraterController.cs:207-219,300-305` | Carry | 0 |
| A20261202-18 | doc | `docs/ui/ui-ux-flow.md` (+ `systems-index.md` row 16): C8, C9, C10, C3 deferred, C6 / C7 dropped | DEC-010 | Carry | 0 |
| A20261202-19 | gdd | `item-system.md`: `:134` → items share the receiver source until demo end, timed statuses own source (DEC-006, N2); no shop for the demo (D9); `ResourceType` to be removed (E-2); coin level-up (N6) noted as owner work | DEC-006; `New Recovery Effect Definition.asset` (`ResourceType: 1`) | Carry | 0 |
| A20261202-20 | qa-known-issue | (S4 update) Acknowledge what S3a already applied in `976d6cdd`: BUG-130 mapping removed from QA-PLY-06; R1 accepted on QA-PLY-09 (≤ 0.4 s, DEC-008); knockback distance / boss push mapped to BUG-133 (QA-ENT-11, QA-VIT-17 / QA-ENT-18); QA-ITEM-05 / -08 stale lines → DEC-006 N2; QA-ABL-0x.Paladin.Ultimate values → NOTE-20261203-1; QA-STATIC-03 rename leftovers → NOTE-20261203-5. Remaining from 04 §8: remove the QA-STATIC-03 BUG-105 / BUG-121 finding entries (findings gone, they only raise a false "regression?" remark); QA-STATIC-09 value-0 line after §4 Q6; QA-STATIC-02 / -10 stay FAIL (BUG-132) | `976d6cdd`, `4ec3564a`; 04 §8 | Carry; false remarks continue | 0 |
| A20261202-21 | other | (S4 update) QA harness: path rename in `QAStaticChecks.cs` and the `GameConstants` impact-map rule are **done** (S3a `976d6cdd`; QA-STATIC-03 / -09 show 0 "field renamed?" lines). Remaining: replace the removed `Dash: Exit` log probe with a state-machine probe and write suite code for QA-PLY-07 / -09 (dash spam / death timing) | 04 §1 group C, §6; `976d6cdd` | Carry; dash spam / timing uncovered | 0 |
| A20261202-22 | other | Owner: move the 36 untracked Erika buff files from the PM worktree to the owner folder and commit them there (§4 Q8) | 01 Preflight | Carry; files stay untracked | 0 |
| A20261202-23 | other | NOTE-20261203-6 → **Confirmed, S2 QA-tooling defect** (QA backlog, no game `BUG-NNN`): (1) owner re-runs the missing Play Mode groups **today** in an attended Editor (visible, session unlocked — `Tools > QA > Automation > Run P0 + P1`, or `run-weekly.ps1 -Project D:/Fork/Game-RPG -NoSprintMerge`); result feeds A20261202-1 / -2 / -3 / -5 tomorrow; (2) owner-compiled harness session (after S25-03): log at schedule / start of `QARunner.Advance`, `EditorApplication.update` fallback when `delayCall` has not fired in ~10 s, runner watchdog on log growth (~10 min) with resume via `-qaGroups` keeping partials, try `-WindowStyle Normal` | 04 Hang diagnosis; `QARunner.cs:88-91,100-116`; `run-weekly.ps1:148-159,299-315`; precedent `20261127-0228` | Carry; tonight's run may stall again and no fix is verified | 0 |
| A20261202-24 | decision | New open **DEC-012 — owner test scene inside the QA folder** (NOTE-20261203-7, S4). `QAPlayerFlowRunner` (Dev code) saves a tracked scene in `Assets/QA/Scenes/Test/`, a QA-owned, git-ignored folder the runner rebuilds; the night run deleted 3 tracked files. Options: (A) move `QAPlayerFlowRunner.ScenePath` to `Assets/Scenes/Main/Test/` and untrack the old path (Dev change, ≈0.05d); (B) runner restores tracked files under `Assets/QA/Scenes` before returning the owner branch (QA change, keeps a cross-owner folder); (C) accept — orchestrator keeps restoring with `git checkout HEAD`. Recommended: **A** (clean ownership line, no runner special case) | NOTE-20261203-7; `QAPlayerFlowRunner.cs:14`; 04 Run facts | Carry; relies on the orchestrator restore every night | 0 |
| A20261202-25 | bug-status | NOTE-20261203-4 → **Duplicate of BUG-133**: append the magnitude analysis (normalized direction × 0.1 s = 0.1 u, no authored strength value) to BUG-133; close the note | NOTE-20261203-4; `NegativeReceiverBase.cs:49-53`; A20261202-2 | Carry; note stays open | 0 |
| A20261202-26 | bug-status | NOTE-20261203-3 → **BUG-130 residual** (not a new bug): append "dash exits only on `AnimationEnd`, no fallback timer — soft-lock if the clip event is missed (Paladin override)"; acceptance for BUG-130 FIXED adds a max-duration guard (clip length + margin, ≈0.05d, S25-04 remainder). Halves already decided: `negativeReceiver` unchecked = A7 (no null checks, by design); death delay = R1 accepted. `Exit()` writing `IS_DASH = inputHandler.IsDash` and `Dash()` ignoring `CanMove` → covered by DEC A20261202-12 (b) / (c) | NOTE-20261203-3; `PlayerDashState.cs:27-42,58-64`; `PlayerMovement.cs:36-41` | Carry; note stays open | 0 |
| A20261202-27 | bug-status | NOTE-20261203-5 → **Resolved, no bug**: migration check confirmed by QA (QA-STATIC-03 0 renamed-key findings outside the baseline; `QAStaticChecks.cs` paths fixed in `976d6cdd`); leftovers (orphan `vitalModifiers: []`, stray `impactType: 0`) are harmless and mapped by S3a; they disappear on the next re-save. Close the note | 04 §1 group C, §2 migration row; `976d6cdd` known issues | Carry; note stays open | 0 |
| A20261201-12 | decision | (carried) DEC-007 4th Archer skill | `decision-log.md` DEC-007 (due 2026-12-08) | Carry | 1 |
<!-- Types: bug-new · bug-status · decision · doc · gdd · plan · qa-known-issue · rule · other.
     Carried items keep their original ID and show their age. -->

Totals: 28 items — bug-new 1 · bug-status 9 · decision 7 (6 new + 1 carried) · plan 1 · gdd 4 · doc 2 ·
qa-known-issue 1 · other 3. Tracked, not for decision: A20261201-22 (approved, deferred until the Archer kit is
done). Items carried > 7 days: 0.

S4 changes to S2 items: A20261202-1 (QA-STATIC-08 PASS added, Closed blocked), -2 / -4 / -5 (QA NOT RUN /
context added), -3 (condition not met → keep Open), -13 (QA re-run), -20 / -21 (S3a already applied most of
them). New in S4: -23 … -27.

Not proposed today (< 1 day old, triaged next run): NOTE-20261203-1 (S3 guess — Paladin data rewritten; waits
for §4 Q1: AB-E11 suggests the owner wanted these assets re-authored, so severity may be lower) and
NOTE-20261203-2 (S4 — `OnValidate` message / `SetDirty`, unclamped public `Value`, mutable shared SO fields;
item (2) waits for §4 Q6, item (1) for §4 Q2).
