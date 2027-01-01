# HUD Skill Cost Plan: show what each skill costs on the hotbar

> **Status:** implemented 2027-01-02; Play Mode checks (section 5) still open · **Date:** 2027-01-02
> **Verified against:** `origin/feature/balance-game` `3871c5fa` plus the INT cost / cooldown scaling,
> by reading source, assets and the scene file. Compile and EditMode tests were run; Play Mode was not.
> **Related:** [abilities v2 GDD](../../design/gdd/abilities-v2-system.md) · [UI flow](../../docs/ui/ui-ux-flow.md)

## 1. Goal

Each hotbar slot shows the real cost of its skill. The number follows INT, and turns red when the player cannot pay.

**Design constraint (owner, 2027-01-02):** later skills will have varied costs, not only Mana. The HUD therefore
draws a **list of costs**, one entry per `StatCost`, and never a single hardcoded mana number.

## 2. What the player sees

| Case | Slot shows |
|---|---|
| Fireball, INT 18 | `8` in the Mana colour |
| Fireball, INT 35 | `12` in the Mana colour |
| Not enough Mana | the same number in red |
| Cost 0 or empty slot | nothing |
| Future skill: 20 Mana + 10 HP | two numbers, each in its own colour |

Position: top-right corner of the slot. The key label is bottom-left and the cooldown timer is centred.

## 3. Changes

| # | File | Change |
|---|---|---|
| 1 | `Assets/Script/UIFlow/Data/UIDataModels.cs` | New `SkillCostData` (type, amount, affordable); `SkillSlotData` gets a `costs` list |
| 2 | `Assets/Script/UIFlow/Services/Interfaces/IPlayerDataProvider.cs` | New event `HotbarCostsChanged` |
| 3 | `Assets/Script/UIFlow/Services/Real/RealPlayerDataProvider.cs` | Fill `costs` with `AbilityDefinition.GetCost(cost, holder)`, so the HUD and the payment use the same number. Refresh on a vital change and on an INT change |
| 4 | `Assets/Script/UIFlow/Gameplay/HUD/SkillHotbar.cs` | One `Cost` label lists every entry, each number in its own colour (rich text); colour per `VitalStatType` and the "cannot pay" colour are serialized fields; labels are rewritten only on `HotbarCostsChanged` |
| 5 | `Assets/Script/UIFlow/Gameplay/HUD/HUDPanel.cs` | Subscribe / unsubscribe `HotbarCostsChanged` |
| 6 | `Assets/Script/UIFlow/Editor/UIFlowBuilder.Gameplay.cs` | Create the same objects, so a scene rebuild keeps them |
| 7 | `Assets/Scenes/Main/GameplayUI.unity` | Under `SlotTemplate`: one `Cost` label, top-right |

INT needs its own subscription: items and buffs can change INT without touching HP or Mana, and before this change the
provider only listened to `CurrentStatsChanged`. `StatSheet.RecalculateAll()` already raises a change for INT, exposed by
`IStatService<Core>.ResignStatsChange`.

**Scene overlap:** the owner has an uncommitted change in `GameplayUI.unity`. It only turns `CoinLabel` and `CoinText`
inactive, so it does not touch the hotbar. Step 7 adds objects and leaves those lines alone. The scene must not be
open with unsaved changes in the Editor while the file is edited.

## 4. Notes for future cost types

These do not block the HUD work, because every player skill costs only Mana today. Settle each one before the first
skill that uses it.

| Cost | State today | Needed first |
|---|---|---|
| HP | Works, but the check allows paying the last HP: current HP equal to the cost leaves 0 HP, and 0 HP is death | Decide whether an HP cost may kill, or must leave 1 HP |
| Coin | `VitalStatType.Coin` exists, but `VitalStatsBase` never stores it, so its current value is always 0 and the skill can never be cast. Coins live in `WalletComponent` | Route the Coin check and payment to the wallet |
| Two entries of the same type | Each is checked alone, so 2 x 10 Mana passes with 10 Mana | Sum per type, or forbid it in `OnValidate` |
| Costs on an effect (`effect.Costs`) | Paid in the Cast step, neither checked by `TryStart()` nor scaled by INT. No player skill uses them | Decide whether the HUD adds them and whether INT scales them |
| Cost per second while holding, % of max HP / Mana, charges | Not supported by `StatCost` (flat number only) | A design rule, then a new field; the HUD label then needs a format (`5/s`, `10%`) |

INT raises only Mana costs. Any new type keeps its authored value until a design rule says otherwise.

## 5. Checks

1. Compile check and EditMode tests.
2. Mage, INT 18: slots show 8 / 15 / 20 / 50. INT 35: 12 / 23 / 30 / 76, and the Mana lost matches the label.
3. Add and remove an INT item and an INT buff: labels update at once, without casting.
4. Mana below the cost: label red; after regeneration it returns to normal.
5. Change class at a pedestal: labels match the new skills. An empty slot shows nothing.
6. Temporary test skill with Mana + HP costs: two labels, no overlap with the key or the timer.
7. `CoinLabel` and `CoinText` are still inactive in `GameplayUI.unity`.
