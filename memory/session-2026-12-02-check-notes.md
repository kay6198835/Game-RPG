# Session notes — 2026-12-02 (read-only check session)

Owner asked: check bugs / issues and report, **no code or asset changes** in this session.
This file is the only write, made at the owner's request so they can consolidate at the end of the session.
Not committed.

Checked on branch `origin/feature/fix-bug-sprint-25` (HEAD `1afb6586`), then re-checked against
`origin/sprint-25` (HEAD `c84e65a4`, 39 commits ahead). Evidence tier: STATIC unless a QA run is cited.

## 1. Topics checked

1. BUG-130 dash soft lock.
2. `dashPower` balance — which skill / agent to use.
3. BUG-096 rooms with no spawn marker — auto-open by RoomType.
4. UI/UX work left for the demo.
5. Item spawn + item effects.
6. Coin asset + item stat modifiers.

## 2. Key findings (still true at `origin/sprint-25` `c84e65a4`)

- **`dashPower: 0`** in `Assets/Prefab/Player/PlayerTest.prefab` (field added in `1afb6586`,
  `PlayerMovement.Dash()` = `direction.normalized * MoveSpeed * dashPower`). Dash velocity is 0.
  QA run `20261202-1104`: QA-PLY-06 x3 classes "dash moved the player only 0" — now a real game-side cause,
  in addition to the test-timing issue in `CaseDash()` (`QAPlayerFlowSuite.cs:268-298`).
- `PlayerDashState` still has no own `LogicUpdate()` → self re-entry while `IsDash` is up (0.1 s,
  `DASH_DURATION`); `IsDash` still checked before `IsDeath` (`PlayerBasicState.cs:31-41`);
  `negativeReceiver` still not null-checked (now also used in `Exit()`).
- Already done on `sprint-25`: `Exit()` restores the hurtbox (A6), the 4 `Debug.Log` lines removed (A8),
  null-effect guard in `ItemController.Interact()` (D5), `Test.asset` deleted (D4).
- **Recovery potion asset is broken:** `Assets/SO/Item/Effect/New Recovery Effect Definition.asset` stores
  its HP +10 under the removed key `vitalModifiers`; `statsModifiers` is empty, so the asset heals nothing.
  The code path works (QA-ITEM-07 PASS uses a runtime-built effect).
- Coin: `CoinModifierEffect` is concrete with `[CreateAssetMenu]`; `Coin Effect.asset` (coinAmount 10) exists;
  `WalletComponent` is on `PlayerTest.prefab`; QA-ITEM-06 PASS. **No ItemSO uses the coin effect and the
  depot has no coin item.** HUD does not show coin (`RealInventoryProvider.Gold` returns 0).
- Permanent stat items work (`ModifierMaxStatsEffect` → `AdjustMaxStats`). QA-ITEM-05 / QA-ITEM-08 FAIL
  because the tests expect one modifier source per item, while the owner's Q5 decision (2026-11-28) makes all
  permanent modifiers share the receiver as source. Test vs design mismatch.
- `Depot Item 1.asset`: Common 50 (BaseOrds) + Rare 50 (was `Test.asset`, now a missing reference). Rare tier is
  dropped from the roll → effective drop rate 50% (QA-ITEM-02 note confirms).
- `ItemPrefab.prefab` root scale is 5; `ItemSpawner.DropItem()` tweens to `Vector3.one`. First drop shrinks
  5 → 1; pooled re-spawns keep scale 1 with no tween. `CheckRate()` always returns true (depot already rolls
  "no drop").
- BUG-096: `AutoOpenRoomTypes` (Shop, Rest, Treasure) in `RoomGeneraterController.cs` (`9e5921c0`, already in
  `sprint-25`). Start room opens on Champion confirm. All 5 no-marker rooms covered. `51d67704` (open doors when
  nothing spawns) was reverted by `48635c65` at the owner's request.
- BUG-100 / BUG-123 look resolved in code (timed statuses use `ActiveStatus` as source; coin effect concrete).

## 3. Owner decisions (2026-12-02)

| ID | Item | Decision |
|---|---|---|
| — | Dash model | `dashPower` scales velocity per frame; dash duration = time between `AnimationOnAction` and `AnimationOffAction` in the clip |
| A1 | `dashPower` value | Set `dashPower` to a constant in `Start()` |
| A2 | Balance pass for the constant (`/balance-check` + `systems-designer`) | Agreed |
| A3 | Slow / Root shorten the dash | Yes — dash follows `MoveSpeed` (model above) |
| A4 | Dash self re-entry | Owner asked for a detailed explanation |
| A5 | Check `IsDeath` before `IsDash` | Agreed |
| A6 | Restore hurtbox in `Exit()` | Agreed (already on `sprint-25`) |
| A7 | Null check on `negativeReceiver` | Agreed |
| A8 | Remove `Debug.Log` | Done |
| A9 | `CaseDash()` measurement timing | Note to QA |
| A10 | New dash-spam case QA-PLY-07 | Agreed |
| A11 | QA rerun + hand test, 3 classes | Agreed |
| B1 | Boss room with no boss / no marker | Must never auto-open: it is a bug (log as error), not a door rule |
| B2 | `ON_DONE_SPAWN_ENEMY` with 0 counts as cleared | Agreed |
| B3 | PuzzleRoom / SecretRoom | None planned now |
| B4 | Play Mode check of auto-open rooms | Not tested — make it a task note |
| B5 | Merge `9e5921c0` | Withdrawn: already in `sprint-25` |
| C1 | Archer / Mage death clip events | QA note already added by owner |
| C2 | Restart ownership note (BUG-087) | Owner asked for more context |
| C3 | Between-room upgrade screen | Pending — bonfire room already upgrades stats |
| C4 | Boss death → interactable → main menu | Agreed |
| C5 | Coin on HUD | Agreed |
| C6 | Pickup notification | Not needed; only the coin count must update |
| C7 | Damage numbers | Not needed |
| C8 | Input still live while paused | Owner asked for detail |
| C9 | Gameplay key rebinding not applied | Owner asked for detail |
| C10 | HUD leftovers | Minimap needed; remove skill tree and EXP |
| D1 | Recovery potion asset | Owner asked for detail |
| D2 | Coin ItemSO | Agreed |
| D3 | Depot rates | Owner asked for detail |
| D4 | `Test.asset` | Deleted |
| D5 | Null-effect guard | Owner asked for detail (guard already on `sprint-25`) |
| D6 | Drop scale tween | Owner asked for detail |
| D7 | `CheckRate()` | Owner asked for detail |
| D8 | Delete `PlatiumOre 0-5.asset` | Agreed |
| D9 | Where coin is spent | Buy stats at the bonfire; no shop yet, may not fit this phase |
| E1 | Inbox notes (dashPower 0, broken potion asset) | Agreed |
| E2 | Status proposals: BUG-096 Partial, BUG-123 / BUG-100 resolved in code | Agreed |
| E3 | Update `known-issues.json` for QA-PLY-06 after the case fix | Agreed |

## 4. New items found in the re-check

- N1: `dashPower: 0` confirmed on `sprint-25` (covered by A1).
- N2: QA-ITEM-05 / QA-ITEM-08 expect per-item modifier sources, against the owner's Q5 decision — QA case
  update or design change needed.
- N3: Depot keeps a missing reference in the Rare tier after `Test.asset` deletion.
- N4: `ItemSpawner` drops on every `ON_ENEMY_DEATH`, including enemies from `SpawnExtraEnemy`
  (summons / traps), if those emit the event — check.

## 5. Open — waiting on the owner

A4, C2, C8, C9, D1, D3, D5, D6, D7 explained in chat on 2026-12-02; owner decisions pending.

## 6. Updated action list (state at `origin/sprint-25` `c84e65a4` + owner decisions)

Bug status rule changed 2026-12-02 (DEC-001): Open → FIXED → Closed; IDs and status changes go through
`/daily-review` only.

| ID | Action | State |
|---|---|---|
| A1 | `PlayerMovement`: set `dashPower` from a constant in `Start()` (prefab value is 0 today) | To do — highest |
| A2 | `/balance-check` + `systems-designer` pick the constant (distance ≈ MoveSpeed × dashPower × 0.167 s) | To do |
| A3 | Dash follows `MoveSpeed`, so Slow / Root shorten it — record in the GDD | Decided |
| A4 | `PlayerDashState` own `LogicUpdate()`: no self re-entry, only `IsDeath` check | Explained — decision pending |
| A5 | `IsDeath` before `IsDash` in `PlayerBasicState.LogicUpdate()` | To do |
| A6 | Hurtbox restored in `Exit()` | Done on `sprint-25` |
| A7 | Null check on `negativeReceiver` in `AnimationOnAction`, `AnimationOffAction` and `Exit` | To do |
| A8 | Remove `Debug.Log` | Done |
| A9 | QA note: `CaseDash()` samples from the Space press | To do (QA note) |
| A10 | New case QA-PLY-07 dash spam | To do (QA) |
| A11 | QA rerun + hand test, 3 classes, after A1 / A4 / A5 / A7 | To do |
| B1 | Boss room with no boss / no marker: `LogError` (bug, never auto-open); optional data check at map load | To do; combat-room failure handling — decision pending |
| B2 | `ON_DONE_SPAWN_ENEMY` 0 counts as cleared | To do |
| B3 | Puzzle / Secret rooms | Dropped (none planned) |
| B4 | Play Mode check: Start / Shop / Rest / Buff rooms open | To do (task note) |
| B5 | Merge `9e5921c0` | Dropped (already in `sprint-25`) |
| C1 | Archer / Mage death clip events | QA note added by owner |
| C2 | Restart ownership note (BUG-087, S25-07) | Explained — decision pending |
| C3 | Between-room upgrade screen | Deferred (bonfire room covers it) |
| C4 | Boss death → interactable → `RequestReturnToMainMenu()` | To do |
| C5 | Coin count on HUD (`IWallet` + `CoinChanged`) | To do |
| C6 | Pickup notification | Dropped |
| C7 | Damage numbers | Dropped |
| C8 | Disable player input while a pausing panel is open | Explained — decision pending |
| C9 | Hide or apply gameplay key rebinding | Explained — decision pending |
| C10 | HUD: enable minimap; remove skill tree and EXP bar | To do |
| D1 | Re-author recovery potion asset (`statsModifiers`, HP, Flat 10, Recovery) | Explained — decision pending |
| D2 | Coin ItemSO using `Coin Effect.asset` | To do |
| D3 | Depot: remove the missing Rare reference, add coin + potion, set rates | Explained — decision pending |
| D4 | `Test.asset` | Done (deleted) |
| D5 | Null-effect guard | Done on `sprint-25`; residual (null list, partial apply) — decision pending |
| D6 | Drop scale tween (prefab scale 5 → tween to 1) | Explained — decision pending |
| D7 | `CheckRate()` delete or per-enemy multiplier; check drops from extra-spawned enemies (N4) | Explained — decision pending |
| D8 | Delete `PlatiumOre 0-5.asset` | To do |
| D9 | Coin spent on stats at the bonfire; shop out of this phase | Decided — bonfire coin purchase is the open task |
| N2 | QA-ITEM-05 / 08 vs Q5 shared source | Decision pending |
| E1 | Inbox notes: `dashPower` 0, broken potion asset | To do |
| E2 | Proposals for `/daily-review`: BUG-123, BUG-100 → FIXED; BUG-096 stays Open (partial) | To do |
| E3 | `known-issues.json` for QA-PLY-06 after A9 | To do |

## 7. Owner decisions, round 2 (2026-12-02)

| ID | Decision |
|---|---|
| A4 | Not needed — the state already leaves through `AnimationEnd`. Residual risk (re-entry inside the first 0.1 s can call `ExitDash()` right after `AnimationOnAction`) is left to the QA rerun / QA-PLY-07 to show |
| B1 | Any spawn failure (boss room or combat room) is a bug: `LogError`, never auto-open |
| C2 | Task: walk through the post-death UI/UX flow so the owner understands it, then decide restart (new map vs in-place), coin / stat reset, player despawn, input disable |
| C8 | Agreed — disable player input for every pausing panel (pause, stats, inventory, shop, dialogue, game over, …) |
| C9 | Hide gameplay key rows for now; owner to re-check later |
| D1 | Owner check, high priority — recovery potion asset |
| D3 | Owner check, high priority — depot contents and rates |
| D5 | Fix only if the effects involved belong to Mage / Archer (see note in chat: the guard is in the item pickup path, not class abilities) |
| D6 | Target scale 5; set scale to 0 before the tween |
| D7 | Leave as is; check later |
| N2 | Design follows Q5 until after the demo phase: all permanent item modifiers share one source. QA-ITEM-05 / 08 must be updated to match (QA note) and the item GDD records it (via `/daily-review`) |

## 8. New items found in round 2 (STATIC at `origin/sprint-25`)

- N5: B1 vs B2 conflict — if 0 spawned enemies is a bug (B1), "0 counts as cleared" (B2) would hide it.
- N6: Coin → stats loop does not work. `StatHandler.TryLevelup()` takes coin (`TryPayCoin`) but never raises
  the level, so `GetLevelUpStatsBonus()` (level − 1 − spent) never grows: the player pays and gets nothing.
  `UpgradeController` (the only caller) ignores the result and is not on any prefab or scene.
- N7: `BonfireController` only opens the Stats panel (`UIEvents.RequestStats()`); its prefab is placed by the
  `Tile_Spawn_Bonfire` tile, found only in `StartRoom_Entrance.json`. `RestRoom_Campfire.json` has none.
  No script references `Tile_Spawn_Bonfire` — how the prefab is spawned needs a check.
- N8: Root (MoveSpeed −100%) makes dash distance 0 under A3 — confirm that is intended.

## 9. Owner decisions, round 3 (2026-12-02)

| ID | Decision |
|---|---|
| D5 | Check every item effect (results in section 10) |
| N6 | Owner will fix — coin-paid level-up is an unfinished feature |
| N7 | StartRoom bonfire is a test; the bonfire will live in the upgrade room |
| N5 | B2 dropped: 0 spawned enemies is itself a data-asset bug (same as B1) — `LogError`, never auto-open |
| N8 | Agreed — Root blocks dash |
| A1 / A2 | Agreed — `GameConstants.SettingStats.DASH_POWER`, drop `[SerializeField]` on `dashPower` |
| A4 | Owner questioned how self re-entry happens given the `OnDash` guard — explained again in chat (one press, flag up 0.1 s, inherited `LogicUpdate`, no same-state guard in `StateMachine.ChangeState`). Console check: one Space press prints `Dash: Exit` several times (`PlayerState.Exit` log). Decision pending |

## 10. Item effect check (D5, STATIC at `f8fd0cc3` = `sprint-25` + memory commits)

| Asset | Script | State |
|---|---|---|
| `Coin Effect.asset` | `CoinModifierEffect` (concrete) | OK, coinAmount 10; used by no item |
| `New Recovery Effect Definition.asset` | `ModifierCurrentStatsEffect` | BROKEN — data under removed key `vitalModifiers`, heals nothing (D1) |
| `New Stat Modifier Effect Definition.asset` | `ModifierMaxStatsEffect` | OK — STR +3, INT +1 Flat; used by `BaseOrds` (the only item in the depot) |
| `New Stat Modifier Effect Definition - Copy.asset` | `ModifierMaxStatsEffect` | OK — STR +5; orphan since `Test.asset` was deleted |

Code-side points:
- E-1: `CoinModifierEffect.wallet` and `StatModifierEffect.effectReceiver` are fields on a shared ScriptableObject;
  every pickup by any character writes them. Works today (reassigned on every `Apply`) but keeps a reference to a
  destroyed component after a scene change. Use a local variable.
- E-2: `ItemEffectDefinitionSO.ResourceType` has no reader — dead field.
- E-3: `ModifierCurrentStatsEffect` with PercentAdd / PercentMult heals a percent of the **current** value, not of
  max (`Utility.ModifierStatsCalculate` with `GetCurrentStatValue`): a 30% potion at low HP heals little. Design check.
- E-4: `AdjustCurrentStats` silently skips any target stat that is not HP / Mana (`VitalStatType` cast).
- E-5: `ItemController.effects` is `[SerializeField] IReadOnlyList<>` — not serializable; null unless
  `SetDataItem()` ran, so a hand-placed item throws in `Interact()`.
- None of the item effects is a Mage / Archer class ability; abilities use a separate path.

## 11. Owner decisions, round 4 (2026-12-02)

| ID | Decision | Priority |
|---|---|---|
| A4 | `PlayerDashState` inherits `PlayerState` directly (not `PlayerBasicState`), so the inherited `IsDash` check that re-enters Dash is gone. Follow the `PlayerDisadvantageState` pattern: fetch `inputHandler` and `playerMovement` in `Enter()`; own `LogicUpdate()` checks `IsDeath` → `DeathState` (covers A5 for Dash); exit stays on `AnimationEnd`; keep `ExitDash()` + hurtbox restore in `Exit()` | High (with A1) |
| D1 | `ModifierCurrentStatsEffect`: make the recovery item apply correctly (recovery asset data is under the removed `vitalModifiers` key — re-author into `statsModifiers`, HP, Flat 10, Recovery, or adjust the code) | High |
| E-3 | Percent recovery uses the current value, not max — decide and fix | High, not urgent |
| E-4 | `AdjustCurrentStats` silently skips non-HP / Mana targets — warn or support | High, not urgent |
| E-5 | Hand-placed item without `SetDataItem()` | Not a bug — setup error, dropped |
| E-2 | Remove `ItemEffectDefinitionSO.ResourceType` (no reader) | To do (check `ResourceType` enum users first: `ResourceReceiver.cs`) |

## 12. FINAL action list (supersedes sections 6 and the decision tables above)

### High priority
| ID | Action | Owner |
|---|---|---|
| A1 | `GameConstants.SettingStats.DASH_POWER`; set `dashPower` from it in `PlayerMovement.Start()`; drop `[SerializeField]` (prefab value is 0 today) | Dev |
| A4 | `PlayerDashState` inherits `PlayerState`: fetch `inputHandler` + `playerMovement` in `Enter()`, own `LogicUpdate()` with `IsDeath` → `DeathState`, exit on `AnimationEnd`, `Exit()` keeps `ExitDash()` + hurtbox restore | Dev |
| A7 | Null check on `negativeReceiver` (`AnimationOnAction`, `AnimationOffAction`, `Exit`) | Dev |
| A5 | `IsDeath` before `IsDash` in `PlayerBasicState.LogicUpdate()` | Dev |
| A11 | QA rerun + hand test, 3 classes, after A1 / A4 / A5 / A7 | QA + owner |
| B1 | Any spawn failure or 0 spawned enemies (boss or combat room) → `LogError`, never auto-open (B2 merged here) | Dev |
| D1 | Recovery item through `ModifierCurrentStatsEffect` must apply (asset data under removed `vitalModifiers`) | Dev — owner check |
| D3 | Depot: remove the missing Rare reference, add coin + potion, set rates | Dev — owner check |
| N6 | Coin-paid level-up: `StatHandler.TryLevelup()` takes coin but never raises the level | Dev (owner) |
| C2 | Walk through the post-death UI/UX flow, then decide restart / reset / despawn / input | Owner |
| E1 | Inbox notes: `dashPower` 0, broken recovery asset | Session / pm-daily |
| E-3 | Percent recovery uses current value, not max (not urgent) | Dev / design |
| E-4 | `AdjustCurrentStats` silently skips non-HP / Mana targets (not urgent) | Dev |

### Normal
| ID | Action | Owner |
|---|---|---|
| A2 | `/balance-check` + `systems-designer` pick `DASH_POWER` (distance ≈ MoveSpeed × DASH_POWER × 0.167 s) | Design |
| A9 | QA note: `CaseDash()` samples from the Space press | QA |
| A10 | New case QA-PLY-07 dash spam | QA |
| E3 | `known-issues.json` QA-PLY-06 after A9 | QA |
| N2 | QA-ITEM-05 / 08 follow Q5 (shared source until after the demo); item GDD records it | QA + `/daily-review` |
| B4 | Play Mode check: Start / Shop / Rest / Buff rooms open | QA / owner |
| C4 | Boss death → interactable → `RequestReturnToMainMenu()` | Dev |
| C5 | Coin count on HUD (`IWallet` + `CoinChanged`) | Dev |
| C8 | Disable player input while any pausing panel is open | Dev |
| C9 | Hide gameplay key rows in Settings (owner re-checks later) | Dev |
| C10 | HUD: enable minimap; remove skill tree tab, K key, EXP bar and Character-tab EXP line | Dev |
| D2 | Coin ItemSO using `Coin Effect.asset` | Dev |
| D6 | Drop tween: target scale 5, start from 0 | Dev |
| D8 | Delete `PlatiumOre 0-5.asset` | Dev |
| E-2 | Remove `ItemEffectDefinitionSO.ResourceType` and the unused `ResourceType` enum | Dev |
| E2 | `/daily-review` proposals: BUG-123, BUG-100 → FIXED; BUG-096 stays Open | GD/PM |

### Later / deferred
C3 (bonfire room covers upgrades), D7 (`CheckRate()`), N7 (bonfire moves to the upgrade room), D9 shop (not this phase).

### Not decided yet
E-1 (SO-cached `wallet` / `effectReceiver` → local variables); orphan `New Stat Modifier Effect Definition - Copy.asset` (keep or delete).

### Decided, no work
A3 / N8 (dash follows MoveSpeed; Root blocks dash), D9 (coin buys stats at the bonfire).

### Done
A6 (hurtbox restored in `Exit()`), A8 (`Debug.Log` removed), C1 (QA note), D4 (`Test.asset` deleted), D5 (null-effect guard + item effect check).

### Dropped
B2, B3, B5, C6, C7, E-5.
