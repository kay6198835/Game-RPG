# GD/PM Daily Report — 2026-12-03

From: GD/PM · To: Owner · Work date: 2026-12-03 (Thu) · Sprint: sprint-25 · Stage: FINAL (S4)
Inputs: 01-dev-report.md (confirmed by owner 2026-12-03 14:10, addenda 15:01 and 23:46), 04-qa-report.md (S3 PARTIAL,
run `20261204-0227`, QA commit `a9971cef`)
Build: `sprint-25` @ `7d936f26` (COMPILED `7e858948`, 35 s; Editor.log 48 `error CS` = TRANSIENT, not at HEAD).
Run date 2026-12-04 (Fri, weekday mode). fix-survival 7d: all PRESENT except BUG-130 `224b8ee5` PARTIAL —
intentional supersession (`a1b30b19` / `0904ea93`, empty `LogicUpdate`, accepted under NOTE-20261203-3); no action.

## 1. Executive summary
- Verdict: **SLIPPED** — last planned day of Sprint 25 (Fri) and the Must item S25-03 (death → Game Over) is only
  partly in: the per-frame death re-entry is fixed (`071a405f`), but DEC-004 despawn is not wired
  (`PlayerManager.Enable()` has no caller) and BUG-065 "no slide" / BUG-087 restart have no evidence. The playtest
  (S25-01, 32nd carry) is still ahead on Saturday. The S3 cap (CONCERNS at best, gameplay QA did not run) does not
  lift it; SLIPPED is already below the cap. · evidence: **STATIC + COMPILED + QA-AUTO partial** (STATIC 13 +
  SYSTEMS 30 cases and EditMode 101 / 101 on `7d936f26`; no Play Mode gameplay runtime — runner hang).
- **QA ran only half.** Run `20261204-0227` hung at SYSTEMS → VITALS on both attempts (NOTE-20261203-6, third night
  stall); 37 PASS / 1 FAIL (QA-STATIC-09, carried) / 4 KNOWN / 1 OBSERVED, 0 new game-code FAIL. Fix verification:
  1 PASS (BUG-096 0-enemy half), 1 FAIL (the stall itself), 9 NOT RUN — every death fix, DEC-013 and all 12 kit
  abilities still lack runtime evidence. The night run used the owner-branch runner copy, so the visible-window fix
  was never tested (NOTE-20261204-5). The runner also auto-committed the owner's uncommitted Mana Burn asset
  (`40d0004f`, undone by the orchestrator; owner folder unchanged). One attended run is the fastest way to evidence
  (§4 Q7, A20261203-25).
- Big content day: Mage, Archer and Paladin kits authored (12 abilities, data only, 0 missing guids). They end the
  Mage / Archer WIP hold — from tonight QA reports every class. S25-F1 is now ≈1.1d against a 0.75d cap.
- **The DEC-013 dash rules are not effective at HEAD.** `PlayerBasicState.cs:37` gates the dash with
  `CanDash`, but the old unguarded branch at `:78` (kept on purpose as DEC-008 R3) still enters the dash whenever
  no other input is active — cooldown, Root and lock are bypassed (NOTE-20261204-1, re-read at HEAD). And no code
  ever produces a Stun lock (NOTE-20261204-2). Both need an owner decision (§4 Q1, Q2).
- Owner-approved off-plan bundle `3cbb1ebb` (dash rules, B1 `LogError`, C8–C10, D6 / D8 / E-2) ≈0.3d; the
  PlatiumOre deletion is clean (guid sweep of the 6 deleted metas: 0 references in `Assets/`).
- Scope check: **FAIL** (+40 % items, ≈+52 % effort incl. the F1 overrun).
- Overdue: **none** — no approval item older than 7 days, no DEC older than 14 days (DEC-007 is 3 days old and
  can be closed today, A20261203-5).

## 2. Bugs fixed today
| Bug | Change | QA verification | Proposed status | Approval item |
|---|---|---|---|---|
| BUG-086 (S2) | `ON_PLAYER_DEATH` is emitted only in `PlayerDeathState.AnimationOnAction()` (`49c58e35`); `071a405f` moves the class from `PlayerDisadvantageState` to `PlayerState`, so the inherited `LogicUpdate` no longer calls `ChangeState(DeathState)` every frame (`PlayerDisadvantageState.cs:21-24` re-read) | QA-VIT-08 PASS in run `20261203-0907` **before** `071a405f`; `20261204-0227`: NOT RUN (VITALS not reached) | **FIXED (STATIC)**; Closed after QA-VIT-08 PASS × 3 classes at `7d936f26` (DEC-001) | A20261203-6 |
| BUG-122 (S1, PARTIAL) | Event on `AnimationOnAction`; every class Death clip carries the event (QA-STATIC-13 PASS 2026-12-03); re-entry gone (`071a405f`) | QA-VIT-07 PASS `20261203-0907` (pre-`071a405f`); `20261204-0227`: NOT RUN; QA-STATIC-13 PASS (static) | **FIXED (STATIC)**; Closed after QA-VIT-07 × 3 at HEAD + Game Over panel once | A20261203-7 |
| BUG-065 (S2) | No change in `PlayerDeathState` (no `StopMove`); the body is stopped by the previous state's exit: `PlayerMoveState.cs:32`, `PlayerTakeDamageState.cs:16`, `PlayerUseWeaponState.cs:19`, Dash `ExitDash()` (`PlayerMovement.cs:55`); a lethal hit has no knockback | NOT RUN `20261204-0227` (PLAYER not reached) | **Keep OPEN**; FIXED only after a QA "no slide" check (velocity ≈ 0 within 0.1 s of entering `PlayerDeathState`, every class, entered from Move and from Dash) | A20261203-8 |
| BUG-096 (S1) | `3cbb1ebb`: every `EnemySpawner` failure path and a 0-enemy combat room log `LogError` (DEC-009 B1); the Buff room is a `TreasureRoom` and auto-opens (owner Q4) | `20261204-0227`: **PASS** 0-enemy half (QA-MAP-10 OBSERVED as DEC-009 B1 requires — door stays shut; QA-MAP-06 PASS); NOT RUN: `EnemySpawner` `LogError` path (MAP-10 bypasses the spawner) and QA-MAP-11 manual door walk | **FIXED (STATIC)**; Closed after QA-MAP-11 (owner manual door walk) | A20261203-9 |
| BUG-130 (Closed) | `3cbb1ebb` adds `StartDashCooldown()` (`PlayerDashState.cs:25`) and the `CanDash` gate — not a BUG-130 change; the soft-lock fix is intact (fix-survival PARTIAL explained) | — | No change to BUG-130; the guard bypass is a new defect (A20261203-1) | A20261203-1 |

Other claims (not bugs): NOTE-20261203-8 (Piercing Shot debuff row) re-authored in `a68c0873` (already archived as
triaged); S25-12 Paladin zero-value / +100000 effects re-authored (`f9b5ad78`, `b99ac826`) — values are kit values,
the stat balance pass still owns final numbers. BUG-100 / BUG-113: no change; owner asks QA to verify (03 §2).

## 3. Affected systems — what else to check
| Changed system | Wired systems (GDD Dependencies / impact-map) | Risk | Check |
|---|---|---|---|
| Dash rules (`PlayerMovement`, `MovementBase`, `PlayerBasicState`, `PlayerDashState`, `GameConstants`) — PLY; risk rules `MovementBase` → ENT, PLY; `GameConstants` → VIT, ENT, MAP | `character-system.md` Dash section `:87,93-103` + Dependencies (Input 0.1 s `IsDash` window, Animation events, Damage & Health i-frames, Stat `MoveSpeed`); status effects (Root = MoveSpeed 0; the new kits apply Slow / Haste / Blur that change `MoveSpeed`) | **High** — DEC-013 rules bypassed at `:78`; Stun has no producer | QA-PLY-06 × 3 (regression), QA-PLY-07 (spam vs 0.5 s cooldown — expected FAIL), QA-PLY-10 (Root / direct `Lock`) |
| Mage / Archer / Paladin kits (`Assets/SO/Skill/**`, `Archer.asset`, 5 prefabs) — ABL; `.asset` → STATIC | `abilities-v2-system.md` Dependencies: Stat (reads PD / MD), Vitals (costs), Damage (`TakeDamage`), status registry (`EffectReceiverBase.ApplyStatus` / ticks), pooling (prefabs), Animation (overrides), HUD hotbar (`AbilityBindings`, `AbilityCooldownStarted`); `class-abilities-archer-mage.md` Dependencies (Status effects, Enemy AI must honour Slow) | **High** — first runtime of 12 abilities, first users of the per-time tick path (Burn, ManaBurn, Bleed, Regeneration), lifesteal relies on `Recipient = Caster`, placeholder area prefabs | QA-ABL-01 / -02 / -03 × 12, QA-UI-01 × 3, QA-STATIC-02 / -03 (new assets), enemy damage / slow observed values (03 §1) |
| Per-time vital effect (`RecoveryReductionPerTimeForDuration` `OnValidate`) — ABL | AB-E13 status auto-fill; status registry (`StatusType` None on the `ActiveStatus`); HUD status icons (stash WIP) | Medium — in the Editor the effect loses its status (Burn 11, ManaBurn 15, …); committed assets may still hold the old value (owner's local Mana Burn diff 15 → None keeps returning) | Tick counts and totals (03 §1); §4 Q3 |
| Death states (`EntityDeathState`, `PlayerDeathState`) — ENT, PLY; risk rule Entity → ITEM | Room clear (`RoomCell` counts `ON_ENEMY_DEATH`, `map-system.md`), item drops on enemy death (`ItemSpawner`), pool release (`EnemySpawner.ReleaseEnemy`), Game Over (`RealPlayerDataProvider`), `PlayerManager.DespawnPlayer` (never registered — DEC-004 open) | Medium — enemy death no longer calls `StopMove()` in `Enter()` | QA-VIT-07 / -08 × 3, QA-ENT death / release cases, QA-MAP room clear, QA-ITEM-02…04 |
| Spawner errors (`EnemySpawner`) — MAP → ENT | `map-system.md` B1; QA log scanning | Low (game) / **Medium (QA)** — a `LogError` by design may be read as a failure by the harness | QA-MAP-10 expectation = error logged, doors stay shut |
| Gameplay input pause (`UIEvents`, `UIManager`, `PlayerInputHandle`) — UI; risk rule `UIEvents` → PLY | Champion pick confirm panel (`UIEvents`), pause / settings / tab windows, input map enable / disable | Medium — a panel that never sends "unpaused" leaves the player frozen | QA-PLY-03 / -05 (champion pick flow), open / close each pausing panel then move |
| Demo UI cuts (`SettingsPanel`, `KeyBindings`, `SkillTreePanel`, `TabWindow`, `GameplayUIController`, `HUDPanel`, `CharacterPanel`) — UI | `docs/ui/ui-ux-flow.md` C9 / C10; HUD bindings | Low-Medium — removed HUD elements may still be referenced | QA-UI-*, no NRE on HUD / tab open, no K key, no EXP bar |
| Items (`ItemSpawner`, `ItemEffectDefinitionSO`, `ResourceReceiver`, PlatiumOre assets deleted) — ITEM → ENT | `item-system.md` D6, D8, E-2; drop on enemy death; pickup | Low — orphaned `ResourceType` keys in old item assets (harmless) | QA-ITEM-02…07, QA-STATIC-03 orphan-key lines |
| Art / animation (Erika buff, Hawk Eye 24 clips, Volley 16+ clips, PixelStatusFX, ≈384 pivots) — VISUAL | Ability overrides (Hawk Eye, Volley), sprite pivots y 0.425 → 0.5 (all Erika / Nightshade sprites) | Low-Medium — a pivot change shifts every sprite of those characters by 0.075 of the sprite height | Manual only; owner Play Mode look |
| QA harness (`Assets/Script/FastTest/QAProbe/**` deleted, dash probe) — QA | DEC-012 | Low | Compile already passes |

## 4. Unclear issues — double check with owner
| # | Question | Why it matters | Suggested answer |
|---|---|---|---|
| 1 | DEC-008 R3 kept the "redundant" `else if (inputHandler.IsDash)` branch at `PlayerBasicState.cs:78`. Since `3cbb1ebb` added `CanDash` only to the first branch (`:37`), that branch is the normal route into the dash when `CanDash` is false. Options: **A** delete the `:78` branch (R3 superseded by DEC-013) · **B** add `&& playerMovement.CanDash` at `:78` too · **C** keep it as it is (DEC-013 has no effect) | The cooldown, Root and lock block of DEC-013 do nothing in play; mashing Space keeps ≈40 % i-frames | **A** — one line, ≈0.02d, Friday; QA-PLY-07 / -10 prove it (A20261203-1, -2) |
| 2 | Stun (DEC-013 c) has no producer: nothing calls `IMovement.Lock()` and no ability uses `StatusType.Stun` (19). Options: **A** add the producer now (`EffectReceiverBase` locks / unlocks movement on a Stun status, ≈0.1d, Sprint 26) · **B** record DEC-013 (c) as "not applicable until a Stun ability exists"; QA tests Root and a direct `Lock()` only | A rule that nothing can trigger cannot be verified; no kit authors Stun | **B** — no Stun ability in the demo kits; build the producer with the first Stun ability (A20261203-3) |
| 3 | May a per-time vital effect (`RecoveryReductionPerTimeForDuration`: Burn, ManaBurn, Bleed, Regeneration) keep a `StatusType`? Options: **A** no — keep `OnValidate` forcing None (today) · **B** yes for per-time effects (they only touch HP / Mana anyway); instant effects stay None · **C** yes for all stat effects | The kit specs name these as statuses; the HUD status-icon work (stash) needs a type; the forced None differs between Editor and build and keeps re-dirtying the Mana Burn asset | **B** (A20261203-4) |
| 4 | Friday is the last sprint day. Spend it on the S25-03 remainder (DEC-004: register `PlayerManager.DespawnPlayer` on `ON_PLAYER_DEATH` — today `Enable()` has no caller; BUG-065 slide check) plus the `:78` fix, and nothing else? Options: **A** yes, only those two (then the attended QA run, Q7) · **B** also start S25-07 / Should items · **C** continue feature work | S25-03 is a Must at its 4th / 11th / 20th carry; S25-07 (BUG-087 restart note) depends on it | **A**: S25-03 remainder 0.1d + `:78` fix 0.02d; S25-07 and the Should items carry to Sprint 26 (A20261203-23) |
| 5 | NOTE-20261203-2 (3): `StatModifier` fields are now public and mutable on a shared ScriptableObject (`GetStatsModifiers` is a mutable `List`). Options: **A** accept as tech debt until the demo ships · **B** restore read-only properties now | Runtime code can silently edit shared balance data; going back means another serialized change | **A** — record in `docs/tech-debt-register.md` (A20261203-12); no migration this close to the demo |
| 6 | Hawk Eye per-direction sprite sheets and the Volley direction re-check: inside S25-F1 (already ≈1.1d of a 0.75d cap) or Sprint 26? Options: **A** Sprint 26 · **B** keep in S25-F1 this Friday | The feature cap is exceeded; Must work is still open | **A** — stop F1 for this sprint; move both to Sprint 26 (A20261203-23) |
| 7 | (S4, from QA) The night run never reached the gameplay tests, so none of today's fixes, the dash rules or the 12 new abilities has runtime proof. Will you run the QA runner once yourself (Editor closed, screen unlocked, ≈60–90 min)? Options: **A** now, before `/daily-review` · **B** once on Friday, after the `:78` fix and the S25-03 remainder are in · **C** no attended run; wait for a night run | Bugs can only be Closed with runtime evidence (DEC-001); night runs hang at the same point 3 nights out of 3 | **B** — one run covers the code that actually ships this sprint; today's FIXED (STATIC) items do not need it to be approved (A20261203-25) |
| 8 | (S4, from QA) The night run uses the runner script from your working branch, not the QA branch, so QA's runner fixes (e.g. the visible window) never take effect. Which copy should the night run use? Options: **A** always the QA-branch copy (`git show origin/qa/weekly-automation:…/run-weekly.ps1` to a temp file) · **B** merge the QA branch into your working branch before each run · **C** keep using your branch copy | Without A or B the stall fix (NOTE-20261203-6) cannot be tested at night and QA tooling fixes are invisible | **A** — no merge into your branch, QA owns the runner (A20261203-24, new DEC-016) |

## 5. Design alignment
Game-designer view (S2). Sources: `abilities-v2-system.md`, `class-abilities-archer-mage.md`,
`character-system.md`, three `memory/*-kit-quick-spec-2026-12-03.md`.

| System | Deviation | Proposal (update GDD / flag code) | Approval item |
|---|---|---|---|
| Abilities v2 — catalogue | `abilities-v2-system.md:283-347` still lists Archer / Mage as shells, AB-K1 "intentionally empty", AB-K2 Paladin test values (+100000 MagicDamage), EC-23 shell cast; Archer key 4 was `Rain Arrows`. Code / data now: 12 authored abilities; Archer key 4 (`Slot: 3`) = `Piercing Shot Ability.asset`; Rain Arrows and the `(GDD)` variants unbound | Update GDD: replace the catalogue with the as-built kits (cost / cooldown / effects per spec), retire AB-K1 / EC-23 and the AB-K2 test values, list the stats that no code reads yet (AttackSpeed, player Defense, Evasion) and `pierceCount` not read (EC-13 stays true). Clean up the `(GDD)` folders (carried A20261201-22, now unblocked) | A20261203-15 |
| Class kits | `class-abilities-archer-mage.md` M1–M4 / A1–A4 and "Unbound shell"; names differ (Thunderbolt = Chain Lightning asset, Frozen = Frost Nova asset); no Paladin section; Dependencies row "Status effects — None" while the B6 registry exists | Update GDD: per-ability rows from the specs, asset-name ↔ design-name map, Paladin pointer or section, Dependencies → status registry | A20261203-16 |
| Abilities v2 — AB-E13 | Per-time effects now carry no `StatusType` (`RecoveryReductionPerTimeForDuration.cs:22-23`), extending the instant-effect exception | Update GDD after §4 Q3 (A or B wording) | A20261203-17 |
| Character — dash | GDD `:87,101` says Root / Stun block the dash; code bypasses it at `:78`, and Stun has no producer | Flag code (A20261203-1); after §4 Q1 / Q2 add to the Dash section: "only one dash entry point (`:37`)"; Stun note per Q2 | A20261203-18 |
| Character — death states | `character-system.md:215-217` says `EntityDeathState` extends `EntityBasicState` and emits on `EndRangeTrigger`; code: `EntityState`, emits `ON_ENEMY_DEATH` once on `OnActivate` and clears `Status`; `PlayerDeathState : PlayerState` emits once on `AnimationOnAction`; no `StopMove` in either `Enter()` | Doc fix in the same GDD edit | A20261203-18 |
| Implemented decisions | DEC-009 B1, DEC-010 C8–C10, DEC-011 D6 / D8 / E-2 are now in code (`3cbb1ebb`); the docs written on 2026-12-03 describe them as decisions / Sprint 26 work | Mark them implemented (`3cbb1ebb`) in `map-system.md`, `docs/ui/ui-ux-flow.md`, `item-system.md`; the C10 minimap scene check stays open | A20261203-21 |

## 6. Pending and decision log
Ages counted to the run date 2026-12-04.

| DEC / item | Question | Age (days) | Status |
|---|---|---|---|
| DEC-007 | 4th Archer skill | 3 (raised 2026-12-01, due 2026-12-08) | Listed as Open with "decided, name from the next dev report". Owner note 2026-12-03: none of the three options; Piercing Shot replaces Rain Arrows in key 4; close it → A20261203-5 |
| A20261201-22 | AB-K1 / `(GDD)` folder cleanup | 3 | Approved, deferred until the Archer kit is done — the kit is done, folded into A20261203-15 |
| Q5 of 2026-12-02 (D6 / D7 / B3) | Wording | 2 | Answered by the decision log (DEC-009 B3, DEC-011 D6 / D7) — closed, no item |
| DEC-008 R3 vs DEC-013 | Keep the `:78` dash branch? | 0 | New → A20261203-2 (§4 Q1) |
| Stun producer | DEC-013 (c) | 0 | New → A20261203-3 (§4 Q2) |
| Per-time `StatusType` | AB-E13 | 0 (raised in the personal note) | New → A20261203-4 (§4 Q3) |
| Inbox "Needs owner" without a DEC | NOTE-20261204-2 (Stun) | 0 | → A20261203-3 |
| Night runner copy (S4, QA §7) | Which `run-weekly.ps1` copy S3b runs | 0 | New → DEC-016, A20261203-24 (§4 Q8) |
| Attended QA re-run (S4, QA §7) | Runtime evidence for 9 NOT RUN rows | 0 | New → A20261203-25 (§4 Q7) |
| DEC-001 … DEC-006, DEC-008 … DEC-013 | — | — | Decided |
| Previous report A20261202-1 … -27 | — | — | All decided on 2026-12-03 (05-owner-approval passes 1–4); nothing carried |

## 7. Risk register
| Risk | New / accepted / expiring | Impact | Mitigation |
|---|---|---|---|
| DEC-013 dash rules bypassed at `PlayerBasicState.cs:78` | New | Medium-High — dash spam ≈40 % i-frames; Root does not block; the GDD and the decision log say it is done | Delete the branch Friday (§4 Q1); QA-PLY-07 / -10 tonight show the FAIL first |
| S25-03 Must not finished on the last sprint day (BUG-065 at 20th carry; DEC-004 despawn unwired) | Existing, worsening | High — sprint goal misses again | Friday first 0.1d; nothing else before it |
| Playtest at 32nd carry | Existing | High | Sat 2026-12-05 0.1d reserved; QA run is an input, not a substitute |
| 12 new abilities never run in Play Mode; first users of the per-time tick path (BUG-092 / BUG-118 context) | New | Medium — a broken tick path hits 4 abilities at once | QA-ABL × 12 tonight; owner Editor pass (Console import errors) |
| Stats that no code reads (AttackSpeed, player Defense, Evasion) and `pierceCount` | Accepted by owner | Medium (feel) — Haste, Exhaust, IronSkin, Blur, Piercing Shot do less than their tooltips | Known-issue entries (A20261203-22); balance pass |
| Editor-only `OnValidate` rewrites (`statusType` None, non-vital → HP) on three effect classes, wrong log text, no `SetDirty` | Existing, widened (third class `071a405f`) | Medium — silent data drift between Editor, committed assets and builds | §4 Q3; A20261203-11 |
| Feature work over cap (F1 ≈1.1d / 0.75d) and ≈1.0d off-plan this week | Existing | High — 16th week of "feature done, Must open" | Stop F1 this sprint (§4 Q6) |
| Sprite pivot change on ≈384 Erika / Nightshade metas | New | Low-Medium — every sprite of those characters shifts; hurtbox / weapon offsets may look off | Owner Play Mode look; not testable by QA (VISUAL) |
| Uncommitted stash (status-icon data path) and a recurring local asset diff | Existing, worsened | Medium — the night runner auto-committed this diff as `40d0004f` "coding need check" on the owner branch (undone by the orchestrator) | Commit or drop after §4 Q3; runner must never commit owner files (A20261203-26) |
| Night QA runner hangs at SYSTEMS → VITALS (NOTE-20261203-6), 3 nights of 3 | Existing, confirmed | High — no gameplay runtime evidence from night runs; DEC-001 closures and the 12 kits wait on attended runs | Attended run Friday (A20261203-25); QA-branch runner copy (DEC-016); QA watchdog fix (A20261203-14) |

## 8. Sprint progress
Baseline `sprint-25-daily-plan.md` (after the 2026-12-03 review): Must 0.7d, Should 1.15d, Feature ≤ 0.75d,
buffer 1.0d. Effort below is a PM estimate from the diffs.

- Burn: **≈1.95d in plan done (claimed) / 2.6d planned** · Must: **≈0.4d / 0.7d** (S25-02 ✅, S25-11 ✅, S25-04 ✅,
  S25-03 🟡 re-entry only; S25-01 / Sat playtest ⬜) · Should: ≈0.45d / 1.15d (S25-10 🟡, S25-12 🟡, S25-13 🟡,
  S25-08 🟡 B1 done; S25-05 / -06 / -07 / -09 ⬜) · Feature S25-F1: **≈1.1d / 0.75d cap** (three kits + Archer art).
- Planned for Thu: S25-03 🟡 (death states only; despawn / slide not done) · S25-F1 ✅ over cap · S25-07 ⬜.
- Off-plan work today: ≈0.32d (`3cbb1ebb` 0.3d — approved in review but pulled forward from Sprint 26; legacy
  probe deletion 0.02d) of ≈1.1d output ≈ **30 %**. Week total off-plan ≈1.0d (Tue 0.4, Wed 0.3, Thu 0.32).
- Tasks moved: S25-03 ⬜ → 🟡 · S25-F1 🟡 → ✅ (cap exceeded; DEC-007 skill task dropped) · S25-12 ⬜ → 🟡 (Paladin
  assets re-authored; the 7-asset `impactType` check not reported) · S25-08 🟡 (B1 in) · S25-13 🟡 (dash cases by
  owner).
- **Scope check (`/scope-check sprint-25`):** baseline 15 items. Additions: BUG-132 fix, repo cleanup, pipeline
  set-up, stat rename + migration, E-4, the `3cbb1ebb` decision bundle, DEC-012 probe deletion = **7**; removed 1
  (DEC-007 4th-skill task) → net **+6 / 15 = +40 %**. By effort: off-plan ≈1.0d + F1 overrun ≈0.35d over 2.6d
  planned ≈ **+52 %**. **Scope Verdict: FAIL** — Significant Creep (Out of Control by effort).
  - Keep: `3cbb1ebb` (owner decisions, already in), the kits (demo combat content). Cut: none now. Defer to
    Sprint 26: S25-07, S25-05 / -06 / -09, Hawk Eye per-direction sheets, Stun producer (if §4 Q2 = A), AB-E13 code
    per Q3, OnValidate log fix. Flag: Sprint 26 kickoff (Monday) should cap the feature story at the planned value
    and count reviewed-but-unplanned work as scope, not buffer.
  - Run `/scope-check sprint-25` again after cuts are made to verify the verdict improves.

## 9. Bug trend
- Open: **34** (S1 5: BUG-087, -092, -096, -108, -122; S2 9; S3 14; S4 6) → **31** if A20261203-6 / -7 / -9 are
  approved (BUG-086, -122, -096 FIXED), **+2** if the two `bug-new` items are approved.
- New inbox notes today: **5** (NOTE-20261204-1 S2, NOTE-20261204-2 S4 from S1 static review; NOTE-20261204-3 S4,
  -4 S4, -5 S3 from QA, all runner tooling) + evidence appended to NOTE-20261203-2 and NOTE-20261203-6 · fixed
  claimed: **3** (BUG-086, BUG-122, BUG-096) + kit data · confirmed by QA on HEAD: **1 partial** (BUG-096 0-enemy
  half PASS); BUG-086 / -122 / -065 / -100 / -113 NOT RUN (earlier runtime PASS for QA-VIT-07 / -08 predates
  `071a405f`).
- Inbox triage (notes ≥ 1 day old, cited code re-read at `7d936f26`):
  - NOTE-20261202-2 → both halves already decided (drop-table half on BUG-132; NRE half Not a bug, A20261202-6
    rejected, DEC-011 E-5) — archive (A20261203-13).
  - NOTE-20261203-1 → **Not a bug** (by design, owner Q2 2026-12-03; Paladin data re-authored `f9b5ad78` /
    `b99ac826`) (A20261203-10).
  - NOTE-20261203-2 → (1) **Confirmed S4** (`bug-new`, A20261203-11): the log text and missing `SetDirty`, now in
    three classes (`ModifierCurrentStatsEffect.cs:15-16`, `RecoveryReductionStatsEffect.cs:15-16`,
    `RecoveryReductionPerTimeForDuration.cs:18-19`); (2) zero / negative `Value` rows → owner Q6 of 2026-12-02,
    stat balance pass (accepted); (3) public mutable fields → §4 Q5 / A20261203-12.
  - NOTE-20261203-6 → stall reproduced (both attempts, `20261204-0227`); window hypothesis untested
    (NOTE-20261204-5) → **Confirmed QA-tooling defect** (A20261203-14).
  - NOTE-20261204-3 / -4 / -5 (QA tooling, today) → QA backlog, no bug ID (A20261203-24, -26).
  - Early triage of today's notes (code re-read, no doubt): NOTE-20261204-1 → **Confirmed** (A20261203-1);
    NOTE-20261204-2 → **Needs owner** (A20261203-3).

## 10. Doc debt
| Doc | Out of date because | Approval item |
|---|---|---|
| `design/gdd/abilities-v2-system.md:283-347` (catalogue, AB-K1, AB-K2, EC-23), AB-E13 | Three kits authored; per-time `StatusType` | A20261203-15, -17 |
| `design/gdd/class-abilities-archer-mage.md` | Kits as built, names, Paladin, Dependencies | A20261203-16 |
| `design/gdd/character-system.md:87,101,215-217` | Dash bypass / Stun; death state base classes | A20261203-18 |
| `.claude/rules/ai-code.md:35-37,44` | Says `EntityDeathState : EntityBasicState`, emits on `EndRangeTrigger` / every loop — out of date since `071a405f` (`.claude/` path: owner edit) | A20261203-19 |
| `Assets/Script/Character/Player/States/PlayerDisadvantageState.cs:20` | Comment says `PlayerDeathState` derives from this class (Dev-owned) | A20261203-20 |
| `design/gdd/map-system.md`, `docs/ui/ui-ux-flow.md`, `design/gdd/item-system.md` | Decisions now implemented (`3cbb1ebb`) | A20261203-21 |
| `docs/tech-debt-register.md` | `StatModifier` public mutable fields (NOTE-20261203-2 (3)) | A20261203-12 |
| `qa-automation/cases/case-catalog.md` QA-PLY-10 | Expectation "rooted: 0 u moved and still leaves the dash" contradicts DEC-013 b (QA domain; told in 03 §6) | — (S3a) |

## 11. Rule / process impact
| Rule change | Code / docs covered | Re-check status |
|---|---|---|
| No `.claude/rules/` change today | — | — |
| Stale rule text `.claude/rules/ai-code.md` (State Machine Contract note, Spawning and Release bullet) | `EntityDeathState.cs` | A20261203-19; QA can check "one `ON_ENEMY_DEATH` per enemy death" (03 §6) |
| `/dev-daily` commit mapping | 01 mapped 47 commits; 3 flags (art `23a40ce8`, `46c8fcfe` not in note, late `7e858948`) | Working; the `:78` R3 / DEC-013 interaction was caught by S1 static review, not by the note |

## 12. Milestone / demo readiness
- `production/demo-checklist.md`: not re-read by S2 (last count 0 / 12 on 2026-12-01) · moved today: none closed (no
  runtime evidence on HEAD).
  - Item 1 (death → Game Over → restart): re-entry fixed; despawn (DEC-004) and restart (BUG-087) not done.
  - Combat focus: all three classes now have four real abilities — the first build where every class is playable
    end to end, pending tonight's QA-ABL run.

## 13. QA results (filled in S4)
Source: `04-qa-report.md` (S3 **PARTIAL**, `RUNNER_ERROR` exit 2), QA commit `a9971cef`.

- Run: `20261204-0227` on `7d936f26`, daily mode (change scan → deep P2 for ABL, ENT, ITEM, MAP, PLY, STATIC, UI,
  VIT). Compile OK; EditMode 101 / 101 PASS. Play Mode hung at SYSTEMS → VITALS on both attempts (90 min timeouts);
  only STATIC (13) and SYSTEMS (30) produced results: **37 PASS · 1 FAIL · 4 KNOWN · 0 SKIP · 1 OBSERVED**; 200 cases
  of the full set not run. Unity logs: `%LOCALAPPDATA%/GameRPG-QA/logs/20261204-0227-unity-run*.log`.
- New FAIL: **0** game-code. QA-STATIC-09 FAIL is carried (zero-value modifier, NOTE-20261203-2 item 2 → maps once
  A20261203-11 is approved). QA-STATIC-12 FAIL → **PASS** (all 12 abilities complete; costs / cooldowns match the
  hand-off). QA-STATIC-03 84 → 75 (PlatiumOre keys gone; +4 `ResourceType` orphan keys accepted under DEC-011 E-2).
- Fixes verified: **1 PASS / 1 FAIL / 9 NOT RUN** of 11 rows.

| Item | Result | Effect on approval list |
|---|---|---|
| BUG-096 | PASS — 0-enemy room keeps the door shut (QA-MAP-10 OBSERVED by design, QA-MAP-06 PASS); spawner `LogError` path and QA-MAP-11 NOT RUN | A20261203-9 unchanged: FIXED, Closed after QA-MAP-11 |
| NOTE-20261203-6 (stall) | FAIL — reproduced; visible window never applied | A20261203-14 → Confirmed QA-tooling defect |
| BUG-086, BUG-122 | NOT RUN (VITALS) — static QA-STATIC-13 PASS only | A20261203-6 / -7 stay FIXED (STATIC) |
| BUG-065 | NOT RUN (PLAYER) | A20261203-8 stays Open |
| BUG-100, BUG-113 | NOT RUN | no change |
| DEC-013 / NOTE-20261204-1 (QA-PLY-07, -10) | NOT RUN — bypass confirmed by code only | A20261203-1 stays static-confirmed |
| BUG-130 regression (QA-PLY-06) | NOT RUN | — |
| 12 kit abilities (QA-ABL-01…03) | NOT RUN (runtime); data PASS (QA-STATIC-12) | A20261203-22 still valid |
| Per-time ticks (BUG-092 / -118 context) | NOT RUN | — |

- New inbox notes (QA, runner tooling): NOTE-20261204-3 (runner merges only the local QA branch → push rejected,
  stale known-issues), NOTE-20261204-4 (Unity log path not in the report), NOTE-20261204-5 (night run uses the
  owner-branch runner copy). NOTE-20261203-6 updated.
- Side effects: runner auto-committed the owner's uncommitted Mana Burn asset as `40d0004f` "coding need check";
  orchestrator `reset --mixed 7e858948`, owner folder identical to before. No inbox note covers this yet
  (A20261203-26).
- Known-issue changes already applied by QA in `a9971cef`: QA-STATIC-02 / -10 `Depot Item 1` → BUG-132;
  QA-STATIC-03 `ResourceType` → accepted DEC-011 E-2; Rain Arrow `SubEffects` added to `static-baseline.txt`
  (A20261203-27 ratifies).
- Coverage gaps: every Play Mode gameplay group has no runtime evidence on `7d936f26`; the DEC-009 B1 spawner
  `LogError` path is untested by any case; Piercing Shot has no icon (visual).
- QA questions back to GD/PM: (1) run the QA-branch runner copy from now on? → §4 Q8 / A20261203-24; (2) attended
  re-run before `/daily-review`? → §4 Q7 / A20261203-25.

## 14. Suggested priorities for the next working day
1. **Delete `PlayerBasicState.cs:78`** (0.02d, if §4 Q1 = A) — makes DEC-013 real; tonight's QA-PLY-07 / -10 then
   re-check it.
2. **S25-03 remainder** (0.1d, Must): register `PlayerManager.DespawnPlayer` on death (DEC-004), check no slide
   (BUG-065), Game Over once for all three classes.
3. **Attended QA run** (≈60–90 min, Editor closed, screen unlocked; §4 Q7 = B): QA-branch runner copy with
   `-Deep PLY,VIT,ABL,ENT,ITEM -NoSprintMerge` — runtime rows for BUG-086 / -122 / -065 / -100 / -113, DEC-013,
   the 12 abilities and the per-time ticks. Commit or stash the Mana Burn asset first (runner auto-commit).
4. Owner Editor pass on the kits: Console import errors, each of the 12 abilities once in Play Mode, Volley
   directions 0–7, the sprite pivots.
5. Answer §4 Q2 / Q3 / Q8 (5 minutes) so the AB-E13 GDD edit, the Mana Burn asset diff and the night runner stop
   moving.
6. Close the Editor before 02:00; Saturday playtest prep (S25-01, 32nd carry).

## 15. Approval list
| ID | Type | Proposed action | Evidence | Default if not approved | Age (days) |
|---|---|---|---|---|---|
| A20261203-1 | bug-new | NOTE-20261204-1 → **Confirmed, S2** (relates to BUG-130, DEC-013): "`PlayerBasicState.LogicUpdate()` still enters `PlayerDashState` through the unguarded `else if (inputHandler.IsDash)` at `:78` when `CanDash` is false and no other input is active — dash cooldown, Root and movement-lock blocks have no effect". Fix direction per A20261203-2 (delete the branch). S4: QA-PLY-07 / -10 NOT RUN in `20261204-0227` (runner hang) — confirmed by code only | `PlayerBasicState.cs:37,78` re-read at `7d936f26`; `3cbb1ebb` changed only `:37`; `PlayerMovement.cs:46` | Carry; note stays open | 0 |
| A20261203-2 | decision | Amend **DEC-008 R3**: the redundant `IsDash` branch at `PlayerBasicState.cs:78` is removed, because since DEC-013 it bypasses `CanDash`. Options A delete · B add `CanDash` there · C keep (DEC-013 void). Recommended **A** | §4 Q1; DEC-008 Outcome (R3); DEC-013 Follow-up | Carry; DEC-013 stays ineffective | 0 |
| A20261203-3 | decision | New open **DEC-014 — Stun producer** (NOTE-20261204-2, Needs owner): A add `Lock` / `Unlock` on a Stun status in `EffectReceiverBase` (≈0.1d, Sprint 26) · B record DEC-013 (c) as not applicable until a Stun ability exists; QA tests Root and a direct `IMovement.Lock()` only. Recommended **B** | `MovementBase.cs:22,88-99`; grep `\.Lock(` in `Assets/Script`: 0 callers; no asset with `statusType: 19` (S1) | Carry (due 7 days) | 0 |
| A20261203-4 | decision | New open **DEC-015 — `StatusType` on per-time vital effects** (personal note §7 open question): A keep forced None · B allow on per-time effects (vital-only), instant effects stay None · C allow on all. Recommended **B**; then A20261203-17 and a code change in `RecoveryReductionPerTimeForDuration.OnValidate` (`:22-23`) | §4 Q3; `RecoveryReductionPerTimeForDuration.cs:10-24`; owner's local Mana Burn asset diff (15 → None) | Carry; the asset diff keeps returning | 0 |
| A20261203-5 | decision | Close **DEC-007** (Decided 2026-12-03): none of options A / B / C; the Archer binds four abilities — Hawk Eye, Kick-back Trap, Volley, **Piercing Shot** (key 4, replaces Rain Arrows, `a68c0873`); drop the 4th-skill task from S25-F1 | 01 §8; `Archer.asset:16-24` (`Slot: 3` = new Piercing Shot ability) | Carry; DEC-007 stays half-open | 0 |
| A20261203-6 | bug-status | BUG-086 → **FIXED (STATIC)**, Fixed in `49c58e35` + `071a405f`; append: emit only in `AnimationOnAction`, no per-frame `ChangeState(DeathState)` (base class `PlayerState`); QA-VIT-08 PASS `20261203-0907` predates `071a405f`. Closed after QA-VIT-08 PASS × 3 at HEAD | `PlayerDeathState.cs:5-19`; `PlayerDisadvantageState.cs:21-24` | Carry | 0 |
| A20261203-7 | bug-status | BUG-122 → **FIXED (STATIC)**; append: event on `AnimationOnAction`, every Death clip has it (QA-STATIC-13 PASS), re-entry removed (`071a405f`). Closed after QA-VIT-07 × 3 at HEAD and one Game Over panel per death | `PlayerDeathState.cs:15-19`; QA-STATIC-13 (2026-12-03) | Carry | 0 |
| A20261203-8 | bug-status | BUG-065: append the HEAD state (no `StopMove` in `PlayerDeathState`; previous state's exit stops the body: `PlayerMoveState.cs:32`, `PlayerTakeDamageState.cs:16`, `PlayerUseWeaponState.cs:19`, `PlayerMovement.ExitDash`); **stays Open** until QA "no slide" (velocity ≈ 0 within 0.1 s, entered from Move and Dash, three classes) | code at `7d936f26`; 03 §2 | Carry | 0 |
| A20261203-9 | bug-status | BUG-096 → **FIXED (STATIC)**, Fixed in `3cbb1ebb` (B1 `LogError` on every `EnemySpawner` failure / 0-enemy combat room; Buff room = `TreasureRoom` auto-opens). Closed after QA-MAP-11 manual door walk | DEC-009; `EnemySpawner.cs` (`3cbb1ebb`); `RoomGeneraterController.cs:300-305`; QA `20261204-0227`: 0-enemy half PASS (QA-MAP-10 OBSERVED, QA-MAP-06 PASS) | Carry | 0 |
| A20261203-10 | bug-status | NOTE-20261203-1 → **Not a bug** (by design, owner Q2 2026-12-03: instant recovery effects carry no status); Paladin data re-authored in `f9b5ad78` / `b99ac826`. Archive the note | 05-owner-approval 2026-12-02 Q2; 01 §4 | Carry; note stays open | 0 |
| A20261203-11 | bug-new | NOTE-20261203-2 (1) → **Confirmed, S4**: "Three `OnValidate` methods convert a non-vital modifier row to HP, then log the new value (always 'HP'), claim the row 'will be ignored', name `ModifierCurrentStatsEffect` in every class, and never call `SetDirty`, so the conversion is lost unless the asset is touched". Items (2) → stat balance pass (owner Q6, accepted), (3) → A20261203-12. Archive the note | `ModifierCurrentStatsEffect.cs:15-16`; `RecoveryReductionStatsEffect.cs:15-16`; `RecoveryReductionPerTimeForDuration.cs:18-19` (re-read) | Carry | 0 |
| A20261203-12 | doc | `docs/tech-debt-register.md`: new row — `StatModifier` public mutable fields and mutable `GetStatsModifiers` list on shared SOs (NOTE-20261203-2 (3)); revisit after the demo (§4 Q5 = A) | `StatModifier.cs:30-41`; `StatModifierGroup.cs` | Carry | 0 |
| A20261203-13 | bug-status | NOTE-20261202-2 → archive: drop-table half already on BUG-132 (2026-12-02); NRE half closed as Not a bug (A20261202-6 rejected, DEC-011 E-5) | 05-owner-approval 2026-12-02; DEC-011 | Carry; note stays in the open table | 0 |
| A20261203-14 | other | NOTE-20261203-6 (harness stall) → **Confirmed QA-tooling defect** (S2 by QA): hung at SYSTEMS → VITALS on both attempts of `20261204-0227`; 3 night stalls vs 0 in 8 day runs. QA backlog: `QARunner` watchdog / `update` fallback (needs an owner-compiled session). The window hypothesis is **untested** (the visible-window change `5d9058f7` never ran, NOTE-20261204-5) — re-test after DEC-016. Until fixed, night runs count as STATIC + SYSTEMS only; DEC-001 runtime closures come from attended runs | 04 §2, §3, §9; `%LOCALAPPDATA%/GameRPG-QA/logs/20261204-0227-unity-run*.log` | Carry; note stays open, night runs keep hanging | 0 |
| A20261203-15 | gdd | `abilities-v2-system.md`: replace the catalogue (`:283-347`) with the three as-built kits (cost, cooldown, effects per spec), retire AB-K1 / EC-23 shells and the AB-K2 test values, list stats no code reads (AttackSpeed, player Defense, Evasion) and `pierceCount`; Archer key 4 = Piercing Shot, Rain Arrows / `(GDD)` assets unbound (includes carried A20261201-22 folder cleanup) | Kit commits `e6177483`, `a68c0873`, `f9b5ad78`, `b99ac826`; three quick specs | Carry | 0 |
| A20261203-16 | gdd | `class-abilities-archer-mage.md`: M1–M4 / A1–A4 rows as built, asset ↔ design name map (Chain Lightning = Thunderbolt, Frost Nova = Frozen), Paladin section or pointer, drop "Unbound shell", Dependencies row Status effects → B6 registry | same; `class-abilities-archer-mage.md:504-521` | Carry | 0 |
| A20261203-17 | gdd | `abilities-v2-system.md` AB-E13: per-time effect `StatusType` rule per DEC-015 (A20261203-4) | `RecoveryReductionPerTimeForDuration.cs:22-23` | Carry | 0 |
| A20261203-18 | gdd | `character-system.md`: `:215-217` death states (`EntityDeathState : EntityState`, `ON_ENEMY_DEATH` once on `OnActivate`, `Status` cleared; `PlayerDeathState : PlayerState`, emit once on `AnimationOnAction`, no `StopMove`); Dash section `:87,101` — single dash entry point and the Stun note per A20261203-2 / -3 | `EntityDeathState.cs:1-19`; `PlayerDeathState.cs`; `071a405f` | Carry | 0 |
| A20261203-19 | rule | `.claude/rules/ai-code.md:35-37,44` (owner edit, `.claude/` path): `EntityDeathState : EntityState`, emits `ON_ENEMY_DEATH` once per `OnActivate` and resets `Status`; drop "emits again every loop" | `EntityDeathState.cs:12-18` | Carry; the rule teaches stale code | 0 |
| A20261203-20 | other | Dev task: fix the stale comment `PlayerDisadvantageState.cs:20` ("`PlayerDeathState` derives from this class") | `071a405f` | Carry | 0 |
| A20261203-21 | doc | Mark as implemented in `3cbb1ebb`: `map-system.md` (B1 `LogError`), `docs/ui/ui-ux-flow.md` (C8 input off while paused, C9, C10; minimap scene check open), `item-system.md` (D6 drop tween 0 → 5, D8 PlatiumOre deleted — 0 references by guid sweep, E-2 `ResourceType` removed) | `3cbb1ebb` stat; guid grep of 6 deleted metas: 0 hits | Carry | 0 |
| A20261203-22 | qa-known-issue | End the Mage / Archer WIP hold (A20261201-7; owner 01 §8) — QA reports all classes. Add known issues (not FAIL): AttackSpeed unread (Haste, Exhaust), player Defense / Evasion unread (IronSkin, Blur), `pierceCount` unread (Piercing Shot stops at first enemy), no status UI / VFX, Mage area placeholder VFX, Hawk Eye dir6 sprite in all directions; DEC-011 E-5 (pickup before `SetDataItem()` is a setup error) | 01 §7, §10; DEC-011 | Carry; WIP hold stays, kits unreported | 0 |
| A20261203-23 | plan | Update `sprint-25-daily-plan.md`: Thu log (kits, `3cbb1ebb`, `071a405f`, art); S25-03 🟡, S25-F1 ✅ over cap (≈1.1d / 0.75d), S25-12 🟡, S25-08 🟡; off-plan ≈0.32d (week ≈1.0d); scope check FAIL +40 % / +52 % effort; verdict SLIPPED; QA `20261204-0227` PARTIAL (runner hang); **Fri**: `:78` fix 0.02d (if A20261203-2 = A) + S25-03 remainder 0.1d (DEC-004 despawn, BUG-065), then one attended QA run (A20261203-25), nothing else; Sprint 26 backlog: S25-07, S25-05 / -06 / -09, Hawk Eye per-direction sheets, OnValidate log fix (A20261203-11), Stun producer (if DEC-014 = A), AB-E13 code (DEC-015) | §8 | Carry; plan unchanged | 0 |
| A20261203-24 | decision | New open **DEC-016 — which runner copy the night QA run uses** (NOTE-20261204-5, QA §7 Q1): today S3b runs `run-weekly.ps1` from the owner's working branch, so QA runner fixes (visible window `5d9058f7`) never take effect. Options A always run the QA-branch copy (`git show origin/qa/weekly-automation:qa-automation/scripts/run-weekly.ps1` to a temp file) · B merge the QA branch into the owner branch before each run · C keep the owner-branch copy. Recommended **A** (QA owns the runner; no merges into the owner branch). Applying A is a `.claude/skills/pm-daily` edit (owner). Also route NOTE-20261204-3 (local-only QA branch merge → push rejected) to the QA backlog | 04 §1 side effects, §3, §7; NOTE-20261204-3 / -5 | Carry (due 7 days); night runs stay on the stale runner | 0 |
| A20261203-25 | other | Owner runs **one attended QA run** on Friday after the `:78` fix and the S25-03 remainder (§4 Q7 = B): Editor closed, screen unlocked, QA-branch runner copy, `-Project D:/Fork/Game-RPG -Deep PLY,VIT,ABL,ENT,ITEM -NoSprintMerge`; commit or stash local asset changes first. Gives runtime rows for BUG-086 / -122 / -065 / -100 / -113, DEC-013 (QA-PLY-07 / -10), BUG-130 regression, 12 abilities, per-time ticks. Alternatives: A now before `/daily-review` · C wait for a night run | 04 §2 (9 NOT RUN), §9 | Carry; fixes stay FIXED (STATIC), no Closed this sprint | 0 |
| A20261203-26 | other | QA backlog (no bug ID): (1) the runner auto-commits the owner's uncommitted files (`40d0004f` "coding need check", undone by the orchestrator) — it must never commit or reset the owner working tree; QA writes an inbox note in the next S3; (2) NOTE-20261204-4 — put the Unity log path in the committed report and fix the stale `RUNNER ERROR` path | 04 §1 side effects, §3 | Carry; the next run may commit owner work again | 0 |
| A20261203-27 | qa-known-issue | Ratify the known-issue / baseline changes QA applied in `a9971cef`: QA-STATIC-02 / -10 `Depot Item 1` findings → BUG-132; QA-STATIC-03 `ResourceType` orphan keys → accepted DEC-011 E-2; Rain Arrow damage effect `SubEffects` → `static-baseline.txt`. If A20261203-11 is approved (item 2 → stat balance pass), map QA-STATIC-09 `New Recovery Effect Definition.asset: modifier 0 has value 0` as accepted (owner Q6 2026-12-02) | 04 §8 | Carry; QA reverts nothing, but the mappings stay unratified and STATIC-09 keeps failing | 0 |
| A20261201-22 | gdd | (carried, approved-deferred) AB-K1 / OQ-10 / `(GDD)` folder cleanup — unblocked now that the Archer kit is done; executed through A20261203-15 | decision-log DEC-007 follow-up | Tracked | 3 |
<!-- Types: bug-new · bug-status · decision · doc · gdd · plan · qa-known-issue · rule · other.
     Carried items keep their original ID and show their age. -->

Totals: 27 new items — bug-new 2 · bug-status 6 · decision 5 · gdd 4 · doc 2 · rule 1 · qa-known-issue 2 ·
plan 1 · other 4. Tracked, not for decision: A20261201-22 (3 days, folded into A20261203-15). Items carried > 7
days: 0. Decisions > 14 days: 0.
