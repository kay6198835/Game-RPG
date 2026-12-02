# QA Knowledge — Current System State

Maintained by `/pm-daily` S3 (QA) from each day's `production/daily/<date>/03-handoff-to-qa.md`.
Purpose: QA's own picture of how each system behaves **now**, so cases and break cases test the current
design, not an old one. One section per system; each line cites the hand-off date it came from.

Format per system:

```
## <System>
- Expected behaviour: <rule> (GDD <file> §<section>) — since <date>
- Recent changes: <date> <change>
- Known issues / accepted risks: <item> (until <date>)
- Break-case ideas: <idea>
- Cases: <QA-XXX-NN, …>
```

Last update: hand-off 2026-12-01 (build `sprint-25` @ `c6a8addc`); S3c triage of run `20261202-1104` added
2026-12-02 notes under ENT and ITEM. Previous QA run `20261202-0855`
(`38724ba8`, FAIL, built from the reverted pipeline run) is history only. Break-case charters:
`qa-automation/cases/break-charters.md`. Cases marked "planned" in the catalog have no suite code yet
(it lives in `Assets/QA/`, outside this stage's worktree); until it is written their checks run as the
listed MANUAL rows and charters, and S3b reports them NOT RUN with that reason.

## VIT — Damage / hurtbox (player and shared base)

- Expected behaviour: `NegativeReceiverBase.TakeDamage` order is fixed: dead target ignores the hit →
  `Mitigate` → HP `Reduction` → if lethal, return (no take-damage state, no knockback; death comes from HP 0)
  → `input.OnTakeDamage(attackPosition)` → `OnDamaged` hook (`character-system.md` › Damage Rule;
  Abilities v2 AB-E7: `DamageEffect` feeds the same hurtbox pipeline) — since 2026-11-04, confirmed 2026-12-01.
- Expected behaviour (knockback, intended): victim pushed **away** from the attacker, direction
  `victim − attacker`, applied from `NegativeReceiverBase.OnDamaged` through `IMovement<TCore>.ApplyKnockback`
  for `TAKE_DAMAGE_FLAG_DURATION` — since 2026-12-01 (BUG-133 fix attempt).
- Actual by static review (2026-12-01): **no knockback at all** — no class implements `IMovement<TCore>`, so
  `movement` is null; even if wired, the push is a unit vector for 0.1 s (about 0.1 u). BUG-133 is expected to
  FAIL and must be reported as FAIL in the fix-verification table, not hidden as KNOWN.
- Recent changes: 2026-12-01 `6079d468` knockback moved from `CharacterInputBase` into
  `NegativeReceiverBase.OnDamaged`; `ApplyKnockback` moved to `IMovement<TCore>`; `hitDirectionVector`
  (hurt-animation facing) flipped to `victim − attacker` in `CharacterInputBase.OnTakeDamage`.
- Known issues / accepted risks: BUG-133 (knockback, open); hurt facing toward / away from the attacker is an
  open design question (02 §4 Q2) — record as OBSERVED, never PASS / FAIL on facing alone (until design decides).
- Break-case ideas: lethal hit (no take-damage, death still plays); multi-hit in one frame (NRE in
  `OnDamaged`?); hit during the dash windows (BUG-130 / NOTE-20261201-5).
- Cases: QA-VIT-06, -07, -08, -13, -14, -15, -16, QA-VIT-17 (new), QA-VIT-18 (new), MAN-CMB-10 (changed),
  MAN-VIT-02 (new); charters BC-20261201-01, -02, -03.

## PLY — Player states

- Expected behaviour: a non-lethal hit enters `PlayerTakeDamageState` and returns to Idle / Move; input works
  after the hit; dash makes the hurtbox invulnerable between `AnimationOnAction` and `AnimationOffAction`
  — since 2026-11-21, regression scope 2026-12-01.
- Recent changes: 2026-12-01 `PlayerInputHandle.OnTakeDamage` copies the flipped `hitDirectionVector` into
  `directionExternalityVector`.
- Known issues / accepted risks: BUG-130 dash (QA-PLY-06 KNOWN); latent dash points (hurtbox not re-enabled in
  `Exit()`, `IsDash` checked before `IsDeath`) still in code.
- Break-case ideas: hit mid-dash, then leave dash early by a hit or death → hurtbox stuck off?
- Cases: QA-PLY-06, QA-VIT-14, QA-VIT-16, QA-VIT-18, MAN-PLY-08; charter BC-20261201-02.

## ENT — Enemy

- Expected behaviour: after a non-lethal hit the enemy enters `EntityTakeDamageState`, then turns toward the
  attacker (`EntityMovement.SetPositionToCheck(attackPosition)`) and reacts (chase / idle / investigate);
  chase, attack, death and room clear unchanged — since 2026-11-19, confirmed 2026-12-01.
- Recent changes: 2026-12-01 `EntityNegativeReciver.OnDamaged` override does **not** call the base → no enemy
  knockback even after `IMovement<TCore>` gets an implementer.
- Known issues / accepted risks: BUG-133 (no enemy knockback). QA-ENT-11 asserts "does not move while taking
  damage" (drift < 0.05): it PASSes while knockback is absent and will FAIL (KNOWN BUG-133) once a push exists;
  QA-ENT-18 is the case that judges the push direction. When BUG-133 is fixed, QA-ENT-11's drift check must be
  relaxed to "only along the push".
- Run `20261202-0855` history: every QA-ENT-08.<Role> FAILed because the player hurtbox sat on layer Enemy (6)
  in that build; compare on `c6a8addc` and list only new FAILs as new.
- 2026-12-02 (S3c, run `20261202-1104` on `c6a8addc`): carried, not new. Cause found: `9f90b230` (2026-11-29)
  moved `PlayerTest.prefab` › `Takedamage` from layer Player (7) to Enemy (6); enemy masks are 128, so no enemy
  damages the player (QA-ENT-08 × 10, QA-STATIC-08). Player weapons / abilities target layer 6, so the Paladin
  most likely hits himself and dies (QA-CMB-02 / -03, QA-ABL-01.Paladin.*, cascade into QA-PLY-03 / -05.Archer).
  Inbox NOTE-20261202-5. Re-check all of these on the first build that restores the layer.
- BUG-133 measured (run `20261202-1104`): QA-ENT-11 PASS, enemy drift < 0.05 u during the take-damage state →
  no enemy knockback at all (fix claim FAIL); the old wrong-way push (0.1 u, KNOWN in `20261127-0228`) is gone.
- Break-case ideas: pooled re-spawn after being hit (movement state and turn-to-attacker reset?); two enemies
  hit in one frame.
- Cases: QA-ENT-01…17, QA-ENT-08.<Role>, QA-ENT-18 (new), QA-ENT-19 (new), MAN-ENT-11, MAN-ENT-09;
  charters BC-20261201-03, -04.

## CMB — Basic attacks

- Expected behaviour: basic attacks of every class reach and damage; the hit path ends in
  `NegativeReceiverBase.TakeDamage` — confirmed 2026-12-01.
- Known issues / accepted risks: BUG-105 (CMB-01), BUG-095 (Archer arrow), BUG-127 (Mage bolt), BUG-103
  (RecoveryTime). Archer / Mage **basic attacks are not** covered by the WIP acceptance — keep testing.
- Cases: QA-CMB-01…06.<Class>, MAN-CMB-01…04.

## ITEM — Items

- Expected behaviour: an item drops on enemy death (when the roll hits) and applies its effects on pickup; a
  null effect in an item's list is skipped with a warning and the item is still collected (`ON_COLLECT_ITEM`
  once); `ItemSpawner.objectPoolService` comes from VContainer (`GameLifetimeScope.cs:17`, `[Inject]
  Construct`), no longer serialized — since 2026-12-01.
- Recent changes: 2026-12-01 `ItemController.Interact` null-effect skip (removes the BUG-120 crash path);
  `ItemSpawner` injection; `e4c73b45` deleted `Item/Comsuable/Test.asset` (BUG-132 fix claim).
- Known issues / accepted risks: `Depot Item 1.asset` still has a tier-50 row pointing at the deleted asset
  (missing guid `17e6d265…`, line 18) → about half of all rolls drop nothing (report the ratio, do not hide it).
  Pickup before `SetDataItem()` may NRE at `ItemController.cs:37` (`effects` null) — NOTE-20261202-2 second
  half, not triaged; report as an inbox note if seen.
- 2026-12-02 (S3c): permanent item modifiers share the receiver as source since `00cc9e56` (owner Q5,
  2026-11-28, `EffectReceiverBase.cs:72-75`): QA-ITEM-05 ("one new source per item") and QA-ITEM-08 ("each
  pickup removable on its own") FAIL on stale expectations; suite change pending GD/PM confirmation of Q5.
  BUG-132 (run `20261202-1104`): no nameless / invisible drop (QA-ITEM-02 drops `Item Test` with a sprite, unit
  `CommittedDropTables_` PASS, no `Test.asset` finding) but the dead tier-50 row remains (QA-STATIC-02 guid
  `17e6d265…`, QA-STATIC-10 "tier Rare 50 % but no item") → half the rolls drop nothing.
- Break-case ideas: pickup in the spawn frame; 20+ drops in a row (no nameless / invisible item, no NRE).
- Cases: QA-ITEM-01…12, QA-ITEM-10 (expected changed), QA-ITEM-13 (new), QA-ITEM-14 (new), QA-STATIC-02,
  QA-STATIC-09, QA-STATIC-10, MAN-ITEM-02, MAN-ITEM-05 (new); charter BC-20261201-06.

## ABL — Abilities v2

- Expected behaviour: Paladin abilities unchanged (damage through `DamageEffect` → hurtbox pipeline, AB-E7).
- Recent changes: 2026-12-01 `e4c73b45`, `9a0760c8` Archer Hawk Eye / Piercing Shot rebuilt, `(GDD)` folders
  deleted, Chain Lightning id + name set.
- Known issues / accepted risks: **Mage abilities (all slots) and Archer abilities are owner-accepted WIP**
  (Hawk Eye `Effects: []`, Piercing Shot has no ability asset, Rain Arrows / Volley / Kick-back Trap effects
  not rebuilt; NOTE-20261202-3) until the owner marks the rework done (approval item A20261201-7). Their
  failing cases are KNOWN via `accepted` entries in `config/known-issues.json`; never deleted.
- Cases: QA-ABL-01…03.<Class>.<Slot>, QA-ENT-17, QA-STATIC-12, MAN-ABL-06.

## STATIC — Status config / assets / scenes

- Expected behaviour: `StatusType` values unique, even = buff, odd = debuff, one `Status Status Config.asset`
  row each, no existing value renumbered (AB-E13). New 2026-12-01: Bleed 21, HuntersMark 23, Blind 25
  (debuffs); RapidFire 22, Longshot 24, Deadeye 26 (buffs).
- Recent changes: 2026-12-01 scene-placed `Trap` removed from `MainGamePlay.unity`; junk removed and 3D source
  art moved to the ignored `art-source/` (`7b4fdd9f`, `b2ab1dc9`).
- Known issues / accepted risks: 45 `*_capture.unity` tool scenes now have missing references (BUG-128
  context, NOTE-20261202-4, until next triage) — report, not a new gameplay FAIL.
- Cases: QA-STATIC-01, -02, -03, -06, -09, -10, QA-STATIC-14 (new), QA-STATIC-15 (new).

## UI — HP bars

- Expected behaviour: player HUD and enemy HP bar redraw on `CurrentStatsChanged` after every hit
  (impact-map VIT → UI).
- Cases: QA-VIT-02, MAN-UI-01, MAN-CMB-04.

## QA tooling

- 2026-12-01: `CombatTestSceneBuilder.ScenePath` moved `Assets/QA/Scenes/Test/CombatTest.unity` →
  `Assets/Scenes/Main/Test/CombatTest.unity`. The QA runner builds its own `Assets/QA/Scenes/QA_*.unity` and
  does not load CombatTest, so the run is not blocked by the move; the manual checklist path is updated.
  `CombatTest.unity` still places `Trap.prefab` (BUG-136 second half, S25-09 trap check, charter BC-20261201-05).
