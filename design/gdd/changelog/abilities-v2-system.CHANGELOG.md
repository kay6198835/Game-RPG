# Changelog — `abilities-v2-system.md`

Change log for [`design/gdd/abilities-v2-system.md`](../abilities-v2-system.md). The document itself is the **current official version**;
this file records **when** it changed, **what** changed (**from → to**) and **why**. Newest first.
Append entries by hand (template in `docs/systems/README.md`).

## 2026-12-29 — AB-CD4 withdrawn, AB-CD3 confirmed
- **From → To:** AB-CD4 CONFIRMED `[PLANNED]` (count in every state) → WITHDRAWN, text kept. AB-CD3 AS-BUILT → CONFIRMED: `Processing()` is called by the basic state and the ability state only. OQ-1 (a) → (b). EC-22, AC-38, AC-39 and the rule index follow.
- **Corrected in AB-CD3:** enemy weapon attack and player dash do not tick (they skip `base.LogicUpdate()`); line numbers.
- **Why:** owner decision 2026-12-29.
- **Evidence:** STATIC — not run in Unity. Bug-inbox NOTE-20261113-12 reports the old AB-CD4 and is left for `/daily-review` to close.

## 2026-12-29 — Boss cooldowns tick in the boss states (AB-CD3)
- **From → To:** AB-CD3, boss: every frame from `BossAbilityHolder.Update()` → Idle, Move and the ability state, like the player and enemies. Boss cooldowns now stop during a weapon attack and the phase change. AB-CD4 `[PLANNED]` (count in every state) is unchanged and still open.
- **Why:** owner decision 2026-12-29: `Processing()` is called by the basic state of every character, never by the component itself.
- **Evidence:** STATIC — not run in Unity.

## 2026-12-29 — Ability slots are player-only; boss abilities (AB-N9)
- **Commit:** `b12f9f78`, `a3b405e0` (PR kay6198835/Game-RPG#86, merged into `origin/feature/boss-lich` as `0e751310`)
- **Changed:** Overview, AB-D3, AB-D4, AB-G1, AB-CD2, AB-CD3, AB-CD5, AB-N2, AB-N3, Dependencies, rule index (CONFIRMED 45 → 47, AS-BUILT 38 → 37, total 89 → 90); AB-N9 and AC-51 added; `AbilityHolderBase.cs` line references refreshed.
- **From → To:**
  - AB-D4: "a character has at most one ability per `AbilitySlot`" → slots belong to the player only; enemies and bosses own a list of any length.
  - AB-N3: an enemy tries Primary, Secondary, Utility, Ultimate → it tries `AbilityBindings` in list order.
  - Boss abilities: not documented → `BossData.Summon` + `Skills`, found by `AbilityDefinition`.
- **Why:** a boss phase was capped at four abilities by the player's key slots, and a new enum value would have added an empty box to the player's hotbar (owner decision 2026-12-29).
- **Evidence:** STATIC — not run in Unity.

## 2026-12-04 — daily-review A20261203-15 / -17: as-built kits, AB-K1 / AB-K2 retired, AB-E13 per-time exception
- Ability Catalogue "as authored on `origin/sprint-22`" (Paladin test values, Archer / Mage shells) → the three as-built kits of 2026-12-03 (`e6177483`, `a68c0873`, `f9b5ad78`, `b99ac826`) with cost, cooldown, delivery and payloads; known gaps listed (AttackSpeed, player Defense, Evasion, `pierceCount` unread). AB-K1, AB-K2, EC-23 and AC-46 retired; the `(GDD)` assets listed for cleanup (A20261201-22). Archer key 4 = Piercing Shot (DEC-007 closed).
- AB-E13: per-time vital effects may carry a `StatusType` (DEC-015 = B); the `RecoveryReductionPerTimeForDuration` row notes it. Code still forces None (Dev change pending). Owner approval 2026-12-04.

## 2026-12-02 — AB-E17 wording aligned with AB-E5
- AB-E17: "Its Payloads use `Recipient = Target` like any other" → "Its Payloads apply to `ctx.Target` — at that moment the caster — like any other Payload (AB-E5)". No behaviour change. Owner request 2026-12-02.

## 2026-12-02 — daily-review A20261201-5: `Recipient` only on Delivery (AB-E5 rewritten, AB-E18 withdrawn, EC-20 removed, OQ-19 added)
- AB-E5 AS-BUILT "every effect names a `Recipient`" → CONFIRMED `[PLANNED]` "`Recipient` only on Delivery; a Payload always applies to `ctx.Target`"; AB-E18 withdrawn (text kept); EC-20 and the `DamageEffect` Caster warning dropped; `Recipient` tuning row moved to Delivery; OQ-19 (life steal → new Delivery with `TargetEffects` / `CasterEffects`, not scheduled); rule index (PLANNED 9 → 10, AS-BUILT 39 → 38, WITHDRAWN 3 → 4). Owner approval 2026-12-02. Code still has `Recipient` on every effect (change pending, not scheduled).

## 2026-11-28 — Status registry (AB-E22), OQ-4 status part closed, AB-E20 point 7
- **Commit:** `sprint-24`, 2026-11-28 — the commit that adds this entry
- **Changed:** AB-E22 added; AB-E20 point 7 (map change) reworded as a rule, non-death disable behaviour recorded; catalogue rows `BuffDebuffStatsForDuration`, `RecoveryReductionPerTimeForDuration`; OQ-4 note; rule index (CONFIRMED 44 → 45, total 88 → 89).
- **From → To:**
  - OQ-4 note "stacking of on-hit statuses is being decided … owner leaning `AbilityInstance`" → decided: key `(AbilityInstance, effect asset)`, same key refreshes the time only (tick phase kept), other keys coexist and stack, no limits until after the demo; `StatusType` is a label. OQ-4 stays open for the `TryCast()` side-effect question.
  - Catalogue: `BuffDebuffStatsForDuration` "own pooled source per application" → one registry status; `RecoveryReductionPerTimeForDuration` "does nothing" → ticks run.
  - AB-E20 (7): "keeping statuses across maps needs a save / restore that does not exist yet" → map change loses every status, accepted; a non-death disable keeps statuses with end times running.
- **Why:** owner decisions 2026-11-27/28 (session item B6; map change and disable behaviour confirmed 2026-11-28); code `bb142acc`, `00cc9e56`.
- **Evidence:** STATIC — not compiled.
- **Bugs:** none created.

## 2026-11-28 — AB-E9, AB-E10, AB-E11 withdrawn
- **Commit:** `sprint-24`, 2026-11-28 — the commit that adds this entry
- **Changed:** the three rows tagged WITHDRAWN (text kept as *Was*); rule index (CONFIRMED 47 → 44, PLANNED 12 → 9, new WITHDRAWN row 3; total 88 unchanged).
- **From → To:** `StatusType` one per ability, passed through `AbilityContext`, deciding the impact, validated, also on items → `StatusType` stays on each stat effect (read by the auto-fill, AB-E13), the direction is each row's `impactType` (AB-E12), no validation, items have no `StatusType`.
- **Why:** owner, 2026-11-28 — the status config auto-fill is in use again (AB-E13) and A1 put the direction on each row, so the block went against the current design; items stay plain stat changes.
- **Evidence:** STATIC (no code change; the code already matched the "To" side).
- **Bugs:** none.

## 2026-11-28 — Cleanup only on death (AB-E20), Max HP change (AB-E21), caster stats at hit (AB-S12)
- **Commit:** `sprint-24`, 2026-11-28 — the commit that adds this entry
- **Changed:** AB-E20 rewritten and no longer `[PLANNED]`; AB-E21 and AB-S12 added; rule index (CONFIRMED 45 → 47, PLANNED 13 → 12, total 86 → 88).
- **From → To:**
  - AB-E20: effects cleaned up when the character is disabled (`OnDisable` / `ReloadComponent`) → statuses cleared **only on death** (player and enemy), plus `ReloadComponent` as a respawn safety net; a non-death disable keeps them (their end times keep running; one expired while inactive ends on re-enable). Map change rebuilds the player, so statuses are lost there (no save / restore yet).
  - AB-E21 (new): the current `OnMaxStatChanged` behaviour is the rule — max up keeps the current value, max down clamps it, Max ≤ 0 kills.
  - AB-S12 (new): `DamageEffect` reads the caster's scaling stat at each hit, no snapshot at cast.
- **Why:** owner decisions 2026-11-28 (session items 18, 19, 20); code for AB-E20 changed in the same working tree (`EffectReceiverBase`: `OnDisable` removed, death check in `Update`).
- **Evidence:** STATIC — not compiled.
- **Bugs:** none created.

## 2026-11-28 — AB-E13 matches the code: status config auto-fill kept as a helper
- **Commit:** `sprint-24`, 2026-11-28 — the commit that adds this entry
- **Changed:** AB-E13 rewritten and no longer `[PLANNED]`; rule index (PLANNED 14 → 13).
- **From → To:** "Status config is PENDING … no auto-fill, no auto-match" (the Inspector auto-fill was to be switched off) → the config is reference data plus an Inspector helper: `AutoAssignStatusStatsEffect` and `SyncModifiersFromStatusType` stay (rows rebuilt only when `statusType` changes), the config is never read at runtime, nothing validates the rows / class / impact, a misfit is a game-design error.
- **Why:** the GDD said "no auto-fill" while the code still auto-fills; the owner kept the helper on 2026-11-26 ("the system only supports up to there") and asked on 2026-11-28 to fix the docs, not the code.
- **Evidence:** STATIC — read from `Assets/Script/System/Abilities/Effects/StatEffectBase.cs` at `78270214`.
- **Bugs:** none created.

## 2026-11-26 — StatModifier: magnitude + serialized impactType (AB-E12 replaced, AB-E11 note)
- **Commit:** `sprint-24`, 2026-11-26 — the commit that adds this entry
- **Changed:** AB-E12 rewritten and no longer `[PLANNED]`; AB-E11 "Today" note; rule index (PLANNED 15 → 14).
- **From → To:**
  - AB-E12 (2026-11-25, temporary): values always positive, one conversion point before `AddModifiersFromSource`, `StatSheet` reads the sign of `Value` → `value` is a magnitude in 0…999, `impactType` is serialized on every row, every reader of `Value` applies the sign from `ImpactType`.
  - Code at `85899a52`: `impactType` removed, `ImpactType` = sign of `value` → `impactType` field restored with `[SerializeField]`.
  - Value range: unbounded → 0.1 … 999. Percent Reduction behaviour (zero / negative stat, Max HP ≤ 0 kills) written into AB-E12 for game design; code does not block it.
  - AB-E11: `SyncModifiersFromStatusType` is the whole support; a hand-set `impactType` against `statusType` is a design error (no validation planned).
- **Why:** owner decision 2026-11-26 (session item A1).
- **Bugs:** none created.

## 2026-11-26 — Delivery / Payload, SelfApplyEffect, dead guard, cleanup rule (AB-E15…E20)
- **Commit:** `85899a52` (`sprint-24`)
- **Changed:** six rules added to §7 — AB-E15 (Delivery / Payload), AB-E16 (`SubEffects` only on a Delivery), AB-E17 (`SelfApplyEffect`), AB-E18 (Payload keeps `Recipient`, no nesting), AB-E19 (dead character takes no new effect), AB-E20 (cleanup on disable, `[PLANNED]`); §7 intro; AB-E5, AB-E6 reworded; catalogue gains `SelfApplyEffect`, `DamageEffect` row says what it does with no target; Tuning Knobs `SubEffects[]` row; AC-49, AC-50; note on AB-E11 (A1 working tree) and OQ-4 (status registry key, not decided); rule index (80 → 86, CONFIRMED 39 → 45, PLANNED 14 → 15).
- **From → To:**
  - Any effect could sit in `AbilityDefinition.Effects` or in another effect's `SubEffects` → `Effects` holds Delivery effects, `SubEffects` (now on `DeliveryEffectBase` only) holds Payloads; no Delivery inside a Delivery.
  - Blessing / Avatar of Light put their stat effects directly in `Effects` with `Recipient = Caster` → one `SelfApplyEffect` each, payloads `Recipient = Target`.
  - A dead receiver still took buffs / debuffs until the despawn → refused (`EffectReceiverBase.IsDead`).
  - No cleanup rule → `OnDisable` / `ReloadComponent` clear everything, data only (AB-E20, not built yet).
  - Earlier "DamageEffect in Effects is an error" validation in `AbilityDefinition` → removed at owner request (a `DamageEffect` is a SubEffect by design); `DamageEffect` with no target now returns silently.
- **Why:** owner decisions 2026-11-26 (session items 1, 4, A2, B1, B3, B4, B5).
- **Not decided (kept out of the rules):** A1 (`StatModifier` sign flow), B2 (typed lists), B6 / OQ-4 (status registry key).
- **Bugs:** none created.

## 2026-11-25 — DamageEffect (AB-S11 added, AB-S7 implemented)
- **Commit:** `b001d78e` (`sprint-24`)
- **Changed:** AB-S11 added (CONFIRMED); AB-S7 no longer `[PLANNED]`; AB-S3, AB-S6, AB-S8 reworded; effect catalogue gains `DamageEffect`; Formulas, Tuning Knobs, AC-40, Ability Catalogue note; rule index (79 → 80, PLANNED 15 → 14).
- **From → To:** damage computed inside each spawn effect / spawned object → one `DamageEffect` SO, through `IEffectReceiver.ApplyDamage` into the hurtbox pipeline (TakeDamage state). HP loss without a state change → `RecoveryReductionStatsEffect` / `RecoveryReductionPerTimeForDuration` (`AdjustCurrentStats`).
- **Why:** owner decision 2026-11-25 (session).
- **Bugs:** none created.

## 2026-11-25 — Status & stat effect rules (AB-E8 … AB-E14)
- **Commit:** `b001d78e` (`sprint-24`)
- **Changed:** seven rules added to §7 (all CONFIRMED `[PLANNED]`); effect catalogue rows for `RecoveryReductionStatsEffect` and `RecoveryReductionPerTimeForDuration` re-read against code; rule index (72 → 79).
- **From → To:**
  - `StatusType` on each stat effect, stats auto-filled from the status config → one `StatusType` per `AbilityDefinition`, passed at runtime via `AbilityContext`; config is reference only; stats picked by hand (AB-E9, E10, E13).
  - Direction from `StatModifier.impactType` (vital) or the value's sign (stat) → `ImpactType` derived from the status, values always positive, signed once in the receiver — **temporary** (AB-E11, E12).
  - Tick effect → new `AdjustCurrentPerTimeForDuration`; a mixed status is two effects in one ability (AB-E14). Stat vs vital written down (AB-E8).
  - Catalogue: `RecoveryReductionStatsEffect` "no-op" → runs, but Reductions load as Recovery; `RecoveryReductionPerTimeForDuration` "throws" → empty body, does nothing.
- **Why:** owner decisions 2026-11-25 (session).
- **Bugs:** none created. Findings in `docs/systems/abilities/README.md` Open issues (2026-11-25 rows).

## 2026-11-13 — Three follow-up confirmations on AB-G7 and AB-L7
- **Commit:** not committed (working tree on `sprint-22`)
- **Changed:** AB-L7, AB-G7, AB-CD1, the cooldown formula, AC-44, EC-8.
- **From → To:**
  - AB-L7: "an interrupted cast starts no cooldown *(inferred)*" → **interrupted after the cost was paid: the ability goes on cooldown for its full `Cooldown`; interrupted before the cost was paid: nothing spent and no cooldown** (second follow-up the same day); the inference is removed.
  - AB-L7: player only → **player and enemy**: an enemy hit while casting is interrupted too.
  - AB-G7: the reading "a held key pressed during another action does not start the cast on return to Idle / Move" is confirmed and written into the rule.
- **Why:** owner answers to the three points the previous entry had marked as the author's reading.
- **Bugs:** none created. Bug-inbox NOTE-20261113-13 amended.

## 2026-11-13 — Owner answered the remaining questions (second round)
- **Commit:** not committed (working tree on `sprint-22`)
- **Changed:** eleven rules re-tagged and reworded, one rule added (AB-S10), two OPEN rules annotated as parked; Open Questions rows struck through or marked pending / deferred; acceptance criteria section E emptied, section F extended (AC-42 … AC-48), AC-13 demoted to "build behaviour"; edge cases EC-6, EC-7, EC-8, EC-23; rule index; status line.
- **From → To:**
  - AB-G7 OPEN → CONFIRMED `[PLANNED]`: abilities activate only in Idle / Move; a press elsewhere does nothing (OQ-14).
  - AB-L9 OPEN → CONFIRMED: the player's animator controller is not restored after a cast (OQ-13). Matches code. The enemy restore (`EntityAbilityState.cs:74-80`) stays AS-BUILT; the owner asked to review it.
  - AB-L7 AS-BUILT → CONFIRMED `[PLANNED]`: a hit interrupts the cast; an unpaid cost is not charged, a paid cost stays spent (OQ-18). "No cooldown" is inferred from AB-CD1 and marked as such.
  - AB-K1 OPEN → CONFIRMED: Archer / Mage slots are empty on purpose in this phase (OQ-10).
  - AB-K2 OPEN → CONFIRMED: Paladin values are temporary test values (OQ-11).
  - AB-H4 AS-BUILT → CONFIRMED, AB-H5 OPEN → CONFIRMED `[PLANNED]`: hold as long as wanted; the value is the time held, capped at `MaxHoldTime`, measured at release (OQ-5). The missing implementation is BUG-083 (already open — no new note).
  - AB-H6 OPEN → CONFIRMED: `Hold` vs `Active` is the designer's choice per ability (OQ-6).
  - AB-G8 AS-BUILT → CONFIRMED `[PLANNED]`: aim is taken at key release (OQ-15).
  - AB-S10 new, CONFIRMED: attack position = the caster's position; the real impact point if it is not complicated (OQ-7b).
  - AB-S8 AS-BUILT → CONFIRMED: three despawn ways — on hit, on lifetime end, on an animation-end event (OQ-17).
  - AB-N7 OPEN → CONFIRMED `[PLANNED]`: an enemy's ability hits the player (OQ-8).
  - AB-E3 stays OPEN — pending: `TryCast()` is reserved for the stacking logic of held effects and sub-effects, design not settled (OQ-4).
  - AB-D6 stays OPEN — deferred: `Passive` = innate effect, not designed in this phase (OQ-12). OQ-9 (enemy hold) deferred until the demo is done.
  - Counts: 19 / 43 / 9 of 71 → **31 CONFIRMED (8 of them `[PLANNED]`) / 39 AS-BUILT / 2 OPEN of 72**; open questions 14 → **3**, all parked.
- **Why:** owner decisions in the review session, 2026-11-13.
- **Bugs:** none created. Bug-inbox NOTE-20261113-7, -8, -11 amended with the decisions; NOTE-20261113-13 added (AB-L7 and AB-G8 not in code; owner decision on hold values relates to BUG-083).

## 2026-11-13 — Owner decided OQ-1, OQ-2, OQ-3, OQ-7 and OQ-16
- **Commit:** not committed (working tree on `sprint-22`)
- **Changed:** five rules re-tagged and reworded; Open Questions rows struck through with the decision; acceptance criteria AC-O1 / AC-O2 / AC-O6 replaced by a new section F (AC-37 … AC-41); edge cases EC-3, EC-9, EC-22; rule index; a `[PLANNED]` note under "How to read".
- **From → To:**
  - AB-CD4 OPEN → CONFIRMED `[PLANNED]`: cooldowns and hold timers count in every state (OQ-1, option a). Code still counts only in Idle / Move / ability state.
  - AB-C3 OPEN → CONFIRMED `[PLANNED]`: an HP cost needs `HP > cost`; it can never bring HP to 0 (OQ-2, option a). Code still allows `HP == cost`.
  - AB-L8 OPEN → CONFIRMED: dying between Start and Do loses the cost, no refund (OQ-3, option a). Matches code.
  - AB-S7 OPEN → CONFIRMED `[PLANNED]`: `damage = baseDamage + coefficient × stat`, stat and coefficient authored per effect; Rain Arrows through the callback (OQ-7, option a). Fields do not exist yet. The hit-position sub-question is split out as OQ-7b.
  - AB-D5 AS-BUILT → CONFIRMED: cooldowns reset on class pick and respawn (OQ-16, option a). Matches code.
  - Counts: 14 / 44 / 13 → **19 CONFIRMED / 43 AS-BUILT / 9 OPEN**; open questions 18 → **14** (13 left + OQ-7b).
- **Why:** owner decision in the review session, 2026-11-13 ("OQ 1, 2, 3, 7, 16: as recommended").
- **Bugs:** none created. Bug-inbox NOTE-20261113-6 amended, NOTE-20261113-12 added (code differs from AB-CD4).

## 2026-11-13 — GDD created (reverse-documented from code)
- **Commit:** not committed (working tree on `sprint-22`, base `origin/sprint-22` `a8725a77`; owner asked for local changes only)
- **Changed:** new document. 71 tagged rules (14 CONFIRMED, 44 AS-BUILT, 13 OPEN), the ability catalogue per class as authored, 23 edge cases, 36 acceptance criteria plus 6 held back on open rules, 18 open questions with options and a recommendation each.
- **From → To:** (no GDD for Abilities v2; `skill-ability-system.md` described the deleted v1) → `abilities-v2-system.md` is the design record for abilities; `skill-ability-system.md` is marked superseded and kept as history.
- **Why:** QA needs a written, checkable source for test cases. Abilities v2 has been the only ability path since 2026-11-04 (`6094aa10`) and had no GDD (`systems-index.md` row 25, demo checklist item 21, BUG-052).
- **Sources read:** `Assets/Script/System/Abilities/**`, `Character/Base/AbilityHolderBase.cs`, `EffectReceiverBase.cs`, `VitalStatsBase.cs`, `PlayerSkillWeaponState.cs`, `PlayerBasicState.cs`, `PlayerInputHandle.cs`, `EntityAbilityState.cs`, `EntityBasicState.cs`; ability and effect assets under `Assets/SO/Skill/{Paladin,Archer,Mage}/`; `Paladin.asset`, `Archer.asset`, `Mage.asset`, the 11 `EntityData` assets; prefabs `Slash-VFX-GO`, `Lightning`, `RainArrows`, `RuneCircle`; bug files BUG-068, 069, 071, 072, 075, 076, 078, 079, 083, 089, 109, 117, 118; ADR-0005.
- **Evidence tier:** STATIC. Nothing was run in Play Mode; no `.cs`, scene, prefab or ScriptableObject was changed. Not verified: the animation-event layout of the ability clips, and what releases `RuneCircle` / `Lightning` (both stated in the document).
- **Bugs:** no bug ID created. Bug-inbox notes NOTE-20261113-6 … -11 added.
