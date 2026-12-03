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

Last update: hand-off **2026-12-02** (build `sprint-25` @ `baa9c960`, compiled; nothing Play-Mode tested by Dev,
every claim static). Earlier: hand-off 2026-12-01 (`c6a8addc`); S3c triage of run `20261202-1104`. Run
`20261202-0855` (`38724ba8`) is history only. Break-case charters: `qa-automation/cases/break-charters.md`.
Cases marked "planned" in the catalog have no suite code yet; S3a may only rename identifiers in
`Assets/QA/` (no new C# logic without a compile check), so planned checks run as the listed MANUAL rows and
charters and S3b reports them NOT RUN (reason: planned, no suite code).

## Do not report (hand-off 2026-12-02 section 5)

| Item | Until |
|---|---|
| R1: death applied up to 0.4 s late when hit mid-dash (`PlayerDashState.LogicUpdate` empty by design) — KNOWN on QA-PLY-09 only, > 0.4 s is a FAIL | owner A2 balance pass |
| R3: redundant `IsDash` branch `PlayerBasicState.cs:78` | permanent (no case, never a FAIL) |
| A7: no null checks between core components | permanent (no case) |
| Mage / Archer abilities incl. Hawk Eye `Effects: []`, Piercing Shot | owner marks A20261201-7 done |
| Knockback 0.1 u instead of 0.3 u, bosses pushed | BUG-133 open (observation) |
| Paladin Blessing / Avatar of Light values 0.1 | owner answer NOTE-20261203-1 (02 §4 Q1) |

## PLY — Dash (current behaviour, hand-off 2026-12-02)

- Expected behaviour: one Space press = one dash. `PlayerBasicState` checks death **before** dash. Dash speed =
  `MoveSpeed × DASH_POWER` (`GameConstants`, const 2.5, no longer a serialized field; the stale `dashPower: 0`
  prefab key is harmless). Movement only between `AnimationOnAction` and `AnimationOffAction` (hurtbox off in
  that window); `LogicUpdate()` is empty, so the dash leaves **only** on `AnimationEnd` → Idle (no move input)
  or Move. `Exit()` re-enables the hurtbox and stops the velocity. Distance ≈ 1.33 u (MoveSpeed ≈ 3.2 × 2.5 ×
  0.167 s), tolerance ± 0.3 u per class MoveSpeed; exit within ≤ 0.6 s of the press. Direction = move input if
  held, else the mouse direction. Root / MoveSpeed 0 → 0 u. `OnDash` ignores Space while in `PlayerDashState`
  (no re-entry; no cooldown — design question 02 §4 Q3). All class controllers (Paladin, Archer, Mage,
  Player) carry `IsDash` — since 2026-12-02 (`f03a5d09`, `224b8ee5`, `a1b30b19`, `0904ea93`). No GDD section yet
  (A20261202-14).
- Recent changes: the three `Debug.Log` per dash (incl. `Dash: Exit`) removed → judge via the state machine
  probe only.
- Known issues / accepted risks: R1, R3 (above). No fallback timer: a dash clip without `AnimationEnd` (e.g. the
  `Paladin_Dash_Skill.overrideController` override) = permanent stuck (NOTE-20261203-3).
- Fix verification: A4 / A5 / BUG-130 → QA-PLY-06 on 3 classes (P0); BUG-130 mapping removed from
  `known-issues.json` (E3).
- Break-case ideas: spam (A10), timing (A9), override clip, rooted / slowed / locked, lethal hit before
  OnAction, hit before i-frames (knockback + dash velocity on one Rigidbody).
- Cases: QA-PLY-06.<Class>, QA-PLY-07…10 (planned), QA-VIT-16, MAN-PLY-08, MAN-PLY-10, MAN-PLY-11; charters
  BC-20261202-01…05.

## STAT — Stat modifiers (current behaviour, hand-off 2026-12-02)

- Expected behaviour: `StatModifier` public serialized fields `TargetStatType`, `Type`, `ImpactType`, `Value`
  (Range 0.1…999 in the Inspector); `Source` is a public non-serialized `object`. `StatModifierGroup` holds one
  public list `GetStatsModifiers`. Sign from `ImpactType`, `Value` is a magnitude (`stat-system.md` › ImpactType,
  AB-E12). The clamp 0.1…999 happens only in the constructor / `WithSource()` (max-stat path); the
  current-HP / Mana path reads the authored `Value` raw, so a `Value: 0` row is a no-op — since 2026-12-02
  (`24702638`, `baa9c960`).
- Recent changes: renamed with **no `[FormerlySerializedAs]`**; 24 assets migrated (`8ee8ebb6`: 10 enemy weapon
  stats, `Range Weapon Stats`, `Mage Weapon Stats`, `SnS_Stat`, item effects, Hawk Eye / Piercing Shot /
  Paladin effects). S1 grep: 0 old keys left. Every weapon, item and ability keeps its numbers except the
  3 Paladin assets (ABL).
- QA harness: `QAStaticChecks.cs` property paths renamed to `statModifierGroup.GetStatsModifiers`, `Value`,
  `TargetStatType` (S3a 2026-12-02); before that QA-STATIC-09 read nothing.
- Known issues: leftovers `vitalModifiers: []`, stray `impactType: 0` (NOTE-20261203-5, KNOWN on QA-STATIC-03
  findings only).
- Cases: QA-STAT-01…07, QA-STAT-10, QA-STATIC-03, QA-STATIC-04, QA-STATIC-09, QA-VIT-01…05 / -09…-13,
  QA-ENT-14, QA-CMB-* (weapon damage must equal the 2026-12-01 run), QA-ITEM-05 / -07 / -08.

## MAP — Room doors (hand-off 2026-12-02, B4)

- Expected behaviour: combat rooms open on the last death (`RoomCell` → `ON_ROOM_CLEARED`, `ON_OPEN_DOOR`);
  Shop / Rest / Treasure auto-open by type (`RoomGeneraterController.cs:302-304`); Start opens after the
  Champion pedestal pick. No `RoomType` named "Buff" exists — report what happens (OBSERVED). No map code changed
  on 2026-12-02.
- Cases: QA-MAP-01, -08, -09, -10, QA-MAP-11 (planned), MAN-MAP-10.

## VIT — Damage / hurtbox (player and shared base)

- Expected behaviour: `NegativeReceiverBase.TakeDamage` order is fixed: dead target ignores the hit →
  `Mitigate` → HP `Reduction` → if lethal, return (no take-damage state, no knockback; death comes from HP 0)
  → `input.OnTakeDamage(attackPosition)` → `OnDamaged` hook (`character-system.md` › Damage Rule;
  Abilities v2 AB-E7: `DamageEffect` feeds the same hurtbox pipeline) — since 2026-11-04, confirmed 2026-12-01.
- Expected behaviour (knockback, intended): victim pushed **away** from the attacker, direction
  `victim − attacker`, applied from `NegativeReceiverBase.OnDamaged` through `IMovement<TCore>.ApplyKnockback`
  for `TAKE_DAMAGE_FLAG_DURATION` — since 2026-12-01 (BUG-133 fix attempt).
- Actual by static review (2026-12-01): no knockback at all (no `IMovement<TCore>` implementer).
- **2026-12-02 (`f03a5d09`):** knockback wired — `MovementBase<TCore>` implements `IMovement<TCore>`, so the
  hurtbox finds the movement capability; `EntityNegativeReciver.OnDamaged` now calls `base.OnDamaged`. Player
  and enemy are pushed **away** from the attacker on a non-lethal hit, none on a lethal hit. Code gives ≈ 0.1 u
  (GDD 0.3 u over 0.1 s) and pushes bosses too (GDD: immune) → BUG-133 stays open: PASS on direction, distance /
  boss are observations mapped to BUG-133. A wrong direction or no push is a FAIL.
- **2026-12-02 hurtbox layer (BUG-137, `f03a5d09`):** `PlayerTest.prefab` › `Takedamage` `m_Layer` back to
  **7 (Player)**; no layer mask changed. Enemy weapons (mask Player) hit the player again; Paladin attacks no
  longer hit the Paladin. Dash `Exit()` re-enables the hurtbox.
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
- Known issues / accepted risks: superseded 2026-12-02 — the latent dash points are fixed in code (hurtbox
  re-enabled in `Exit()`, death checked before dash); BUG-130 fix claimed, QA-PLY-06 no longer KNOWN. Current
  dash behaviour: section "PLY — Dash" above.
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
- 2026-12-02 (`f03a5d09`): enemy knockback now live (≈ 0.1 u, away from the attacker) while
  `SetPositionToCheck` turns the enemy; QA-ENT-11's "does not move" drift check is expected to FAIL as KNOWN
  BUG-133 — S3c reads the drift as the push and checks its sign. Re-run QA-ENT-08 × 10 (BUG-137, expect PASS)
  and QA-ENT-11 (BUG-133) at `f03a5d09` or later. A* path following vs knockback velocity is a regression
  watch.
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
- 2026-12-02 (hand-off, N2 / DEC-006): **confirmed** — permanent item modifiers share the receiver as source
  until demo end. QA-ITEM-05 / -08 expected changed (catalog); the stale suite lines are KNOWN `WIP DEC-006 N2`
  (findings-scoped) until the suite is rewritten.
- 2026-12-02 potion (`8ee8ebb6`): `New Recovery Effect Definition.asset` = Mana Flat Recovery `Value: 0` (no-op)
  + HP Flat Recovery **+24.1**; expected HP +24.1 at pickup, capped at max, Mana unchanged. No committed item
  references this effect (guid `7b391542…`), so it cannot drop in a run. QA-STATIC-09 now reads the rows and is
  expected to flag the Mana `Value: 0` row.
- 2026-12-02 E-4 (`24702638`): `ModifierCurrentStatsEffect` / `RecoveryReductionStatsEffect` `OnValidate` turns
  every non-vital row (not HP / Mana / Coin) into an HP row; `RecoveryReductionStatsEffect` also forces
  `statusType = None` and clears the status config. An instant recovery / reduction acts on HP or Mana only.
- Break-case ideas: pickup in the spawn frame; 20+ drops in a row (no nameless / invisible item, no NRE).
- Cases: QA-ITEM-01…12, QA-ITEM-05 / -08 (expected changed 2026-12-02), QA-ITEM-07.RealPotion (planned),
  MAN-ITEM-06, QA-ITEM-10 (expected changed), QA-ITEM-13 (new), QA-ITEM-14 (new), QA-STATIC-02,
  QA-STATIC-09, QA-STATIC-10, MAN-ITEM-02, MAN-ITEM-05 (new); charter BC-20261201-06.

## ABL — Abilities v2

- Expected behaviour: Paladin abilities hit through `DamageEffect` → hurtbox pipeline (AB-E7) and never hit the
  Paladin (BUG-137 cascade).
- 2026-12-02 (`8ee8ebb6`, NOTE-20261203-1): Blessing `Paladin Recovery Reduction Stats Effect` = **HP +0.1
  Recovery** (was a MagicDamage / ManaRegen 0 no-op); Avatar of Light `Recovery Stat Effect` = two HP +0.1 rows;
  `Gain For Time Effect` = status **Blur (12)**, Evasion +0.1 and MoveSpeed +0.1 for 20 s (was ArcaneSurge,
  MagicDamage +100000). Record the observed numbers in QA-ABL-01 / -02.Paladin.Utility / .Ultimate, never judge
  them (owner question 02 §4 Q1).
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
- 2026-12-02: rules QA can test — layer rule (every hurtbox Player = 7 / Enemy = 6, every weapon / ability /
  trap mask consistent; QA-STATIC-08 enemy side, QA-STATIC-17 planned); serialized rename rule (QA-STATIC-03:
  0 old keys except NOTE-20261203-5 leftovers). C1: Archer / Mage death clips — QA-STATIC-13 count per class
  goes into the 04 report (KNOWN BUG-122). 36 untracked Erika buff assets in the PM worktree are not part of the
  build; the QA run must not pick them up (the runner works from `qa/weekly-automation` + the sprint merge).
- Cases: QA-STATIC-01, -02, -03, -06, -08, -09, -10, -13, QA-STATIC-14…17 (planned).

## QA config — 2026-12-02

- `impact-map.json`: new rule `Assets/Script/Utility/GameConstants` → PLY (risks VIT, ENT, MAP).
- `known-issues.json`: QA-PLY-06 BUG-130 entry removed (E3); added R1 (QA-PLY-09), BUG-133 distance / boss
  (QA-VIT-17 / QA-ENT-18 findings), DEC-006 N2 (QA-ITEM-05 / -08 source lines), NOTE-20261203-1 (Paladin
  Ultimate value line), NOTE-20261203-5 (QA-STATIC-03 rename leftovers); QA-ENT-11 note updated.

## UI — HP bars

- Expected behaviour: player HUD and enemy HP bar redraw on `CurrentStatsChanged` after every hit
  (impact-map VIT → UI).
- Cases: QA-VIT-02, MAN-UI-01, MAN-CMB-04.

## QA tooling

- 2026-12-01: `CombatTestSceneBuilder.ScenePath` moved `Assets/QA/Scenes/Test/CombatTest.unity` →
  `Assets/Scenes/Main/Test/CombatTest.unity`. The QA runner builds its own `Assets/QA/Scenes/QA_*.unity` and
  does not load CombatTest, so the run is not blocked by the move; the manual checklist path is updated.
  `CombatTest.unity` still places `Trap.prefab` (BUG-136 second half, S25-09 trap check, charter BC-20261201-05).
- 2026-12-03 (run `20261203-0234`, S3c): the Editor stalled twice at the SYSTEMS → VITALS transition (deferred
  `delayCall` in `QARunner.OnPlayModeChanged` never ran; no exception) → RUNNER_ERROR, VITALS / ENEMY / PLAYER
  not run (NOTE-20261203-6). Until the harness has a fallback + stall watchdog, re-run missing groups by hand
  with the Editor visible (`Tools > QA > Automation > Run P0 + P1`, or `run-weekly.ps1` in daytime).
  `QAPlayerFlowRunner` (Dev side) saves into `Assets/QA/Scenes/Test/`, tracked on the owner branch; the QA run
  deletes it (NOTE-20261203-7).

## QA config — 2026-12-03 (S3c)

- `static-baseline.txt`: QA-STATIC-09 potion info lines `HP +10` → `Mana +0`, `HP +24.1` (data changed in
  `8ee8ebb6`); 7 lines removed that no longer occur at `baa9c960` (potion orphan keys / "no modifier", 3 Paladin
  `SubEffects` orphan keys), so a return of them fails again. `modifier 0 has value 0` deliberately not
  baselined (NOTE-20261203-2, untriaged) → QA-STATIC-09 stays FAIL.
- `known-issues.json`: QA-STATIC-13 BUG-122 entry removed — Archer / Mage death clips now send
  `AnimationOnAction` (QA-STATIC-13 PASS, run `20261203-0234`); a FAIL must show.
- STATIC verdicts at `baa9c960`: QA-STATIC-08 PASS (player hurtbox layer 7, 10 role masks hit it — BUG-137
  STATIC side); QA-STATIC-03 0 renamed-key findings outside baseline (migration complete; leftovers per
  NOTE-20261203-5); E-4 asset scan (S3c, read-only): 4 recovery assets, every row HP / Mana.
