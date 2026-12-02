# Daily Summary — 2026-12-02 (Wed)

Date: 2026-12-02
Sprint: sprint-25
Branch: origin/feature/fix-bug-sprint-25
HEAD: 8ee8ebb6
Confirmed by owner: yes — 2026-12-02 22:54

Item IDs (A1, B1, C8, D1, E-4, N2, R1, Q5 ...) refer to the action list in
`memory/session-2026-12-02-check-notes.md` (commit `4f562301`).

## 1. Work done
| # | Item | Why | Commits / files | Status |
|---|---|---|---|---|
| 1 | Restore player hurtbox layer and enemy knockback; dash exit clears invincibility | BUG-137: `PlayerTest.prefab` › `Takedamage` was on layer 6 (Enemy), moved back to 7 (Player). BUG-133: `EntityNegativeReciver.OnDamaged` now calls `base.OnDamaged` (knockback). `PlayerDashState.Exit` calls `InvicisibleHurtbox(false)`; debug logs removed. `MovementBase` implements `IMovement<TCore>` | `f03a5d09` (13:55, on `sprint-25`): `PlayerTest.prefab`, `EntityNegativeReciver.cs`, `PlayerDashState.cs`, `MovementBase.cs` | done |
| 2 | A1: dash power becomes a constant | `GameConstants.SettingStats.DASH_POWER = 2.5`, assigned in `PlayerMovement.Setup()`; `[SerializeField]` removed (stale `dashPower: 0` in `PlayerTest.prefab` is now ignored) | `224b8ee5` | done |
| 3 | A5: death checked before dash | `PlayerBasicState.LogicUpdate` checks `IsDeath` before `IsDash` | `224b8ee5` | done |
| 4 | A4: dash exits only on AnimationEnd | `PlayerDashState.LogicUpdate()` is empty; fixes dash re-entering itself and being cut by other input. `a1b30b19` (exit on `!IsDash`) was superseded by `0904ea93` | `a1b30b19`, `0904ea93` | done |
| 5 | E-4: recovery effects accept HP/Mana only | `OnValidate()` of `ModifierCurrentStatsEffect` and `RecoveryReductionStatsEffect` switches any other stat to HP at authoring time | `24702638` | done |
| 6 | StatModifier / StatModifierGroup rewritten as public fields (serialized rename) | `StatModifier`: `targetStatType/type/value/impactType` → `TargetStatType/Type/Value/ImpactType`. `StatModifierGroup`: `statsModifiers` → `GetStatsModifiers`. No `[FormerlySerializedAs]`; 24 assets migrated by hand | `24702638`, `8ee8ebb6` | done |
| 7 | `Piercing Shot.asset` moved out of `Effect/` | Asset organisation | `24702638` | done |
| 8 | D1: health potion heals HP +24.1 | Data fix on the potion recovery effect asset | `8ee8ebb6` | done |

## 2. Bugs touched
| Bug / note | What was done | Tested in Play Mode? | Confidence |
|---|---|---|---|
| BUG-137 | Player hurtbox layer restored 6 → 7 in `PlayerTest.prefab` (`f03a5d09`) | no | high (static: layer value checked in diff) |
| BUG-133 | Enemy knockback: `EntityNegativeReciver.OnDamaged` calls base (`f03a5d09`) | no | medium |
| Dash self re-entry / cut by input (A4, A5) | `224b8ee5`, `0904ea93` | no | medium |
| Serialized field rename broke stat assets | 24 assets migrated (`8ee8ebb6`) | no | medium |
| E-4 non-HP/Mana recovery stat | auto-switch to HP in `OnValidate` | no | medium |
| D1 potion value | potion asset now HP +24.1 | no | medium |

## 3. Pending
- A2: final `DASH_POWER` value — waiting on a balance pass.
- D7 — deferred (later).
- C3 (stat upgrade UI) — deferred; bonfire covers stat upgrades.
- Shop — not built; coin is spent on stats at the bonfire (D9).

## 4. Risk accepted
| Risk | Why accepted | Until |
|---|---|---|
| Death during dash is applied only after the dash ends (up to 0.4 s late) — R1: dash does not check `IsDeath` itself | Dash exits only on AnimationEnd by design | demo |
| R3: redundant `IsDash` branch kept in `PlayerBasicState` | Owner choice, harmless | demo |
| A7 dropped: no null checks between core components | A missing core component is a setup bug and must surface | permanent |
| Serialized rename done without `[FormerlySerializedAs]` | Every affected asset (24) migrated in `8ee8ebb6`; any asset missed would load default values | until QA stat re-run |

## 5. Changes to flow / rule / doc / design intent
- Dash mechanics — intended? yes — affects player movement (character-system GDD, dash section):
  - Distance ≈ MoveSpeed × DASH_POWER × 0.167 s ≈ 1.33 unit at MoveSpeed 3.2.
  - Dash window = between animation events OnAction and OffAction.
  - Dash exits only on AnimationEnd.
  - Death mid-dash goes to Death after the dash ends (≤ 0.4 s delay).
  - A3/N8: dash scales with MoveSpeed, so a Rooted player cannot dash.
- Recovery stat effects accept HP/Mana only; other stats auto-switch to HP in the Editor — intended? yes — affects abilities-v2 / stat-system GDD.
- Serialized field names of `StatModifier` and `StatModifierGroup` changed — intended? yes — affects stat system, items, weapons, abilities and the QA static checks.
- Prefab layer change: `PlayerTest.prefab` › `Takedamage` layer 6 → 7 — intended? yes (BUG-137 fix).

## 6. Decisions made today
Dash
- A2: run a balance pass to fix the `DASH_POWER` value.
- A3/N8: dash uses MoveSpeed, so Root blocks dash.
- R1: dash does not check `IsDeath` itself.
- R3: keep the redundant `IsDash` branch in `PlayerBasicState`.
- A7 dropped: a missing core component is a bug; no null checks between components.

Rooms
- B1: a spawn failure or a room spawning 0 enemies is a data bug: `LogError` and do not auto-open doors. B2 merged into B1.
- B3 dropped: there are no Puzzle or Secret rooms.
- N7: bonfires go in upgrade rooms. The bonfire in the Start room is for testing only.

UI
- C3 deferred: the bonfire handles stat upgrades.
- C6, C7 dropped: no pickup notification, no floating damage numbers.
- C8: disable player input whenever a pausing panel is open.
- C9: hide the gameplay key-rebinding rows for now.
- C10: enable the minimap; remove skill tree and EXP.

Items / coin
- D9: coin buys stats at the bonfire. No shop yet.
- N2: all items share one modifier source until the end of the demo (decision Q5).
- D6: dropped items have scale 5; the tween starts from 0.
- D7: later.
- E-5 dropped: a wrongly placed item is a setup error, not a bug.
- E-2: delete the `ResourceType` field and enum.
- D8: delete `PlatiumOre 0-5.asset`.
- N6: owner fixes level-up with coin himself.

## 7. Open questions / unsure
- None.

## 8. For QA
- Please test:
  - QA-PLY-06 on the 3 dash classes at `8ee8ebb6`: dash travels ≈ 1.33 unit along the move input, or toward the mouse when standing still; returns to Idle or Move; exactly one `Dash: Exit` log per Space press.
  - A9: `CaseDash()` must measure position from the moment Space is pressed. E3: update `known-issues.json` for QA-PLY-06.
  - A10: add new case QA-PLY-07 for dash spamming.
  - N2: update QA-ITEM-05/08 to the shared-modifier-source design.
  - Serialized rename: `QAStaticChecks.cs` lines 446, 458, 459 still read the old field names — switch to `TargetStatType/Type/Value/ImpactType` and `GetStatsModifiers`. Re-run stat cases for items, weapons and abilities.
  - D1: QA-ITEM-07 should also check the real potion asset (HP +24.1).
  - C1: events in the Archer and Mage death clips (owner sent a note).
  - B4: Play Mode check that Start, Shop, Rest and Buff rooms open their doors.
  - BUG-137 / BUG-133: re-run the hurtbox and knockback cases (QA-ENT-11) on `f03a5d09`.
- Known broken, do not report:
  - Death applied up to 0.4 s late when dying mid-dash (accepted, R1).

## 9. Uncommitted / WIP
- `Assets/Script/System/StatSystem/StatModifier.cs` — removes the unused `[NonSerialized] public object source` field (code uses `Source`). Owner commits it tonight.

## 10. Tomorrow plan and blockers
- Plan: implement every item decided today — B1 (LogError, no auto-open), C8, C9, C10, D6, E-2, D8, N6.
- Blockers: none.
