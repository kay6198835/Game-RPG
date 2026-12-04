# Engine Notes: Status Effect Icons (Phase 3 prep, /team-ui)

> **Author**: ui-programmer. Also covers the **unity-ui-specialist** role (not spawned: team.size = individual).
> **Date**: 2026-12-04
> **Spec**: `design/ux/status-effect-icons.md` (Draft). Sections 4, 9.1, 12, 13 drive this file.
> **Engine**: Unity 2022.3.62f3 LTS, URP 2D, uGUI 1.0.0, TextMeshPro 3.0.7 (`docs/engine-reference/unity/VERSION.md`,
> risk LOW, all APIs below are long-standing uGUI/TMP APIs within the LLM knowledge window).
> **Status**: Notes only. No code written. Every code/asset change below needs the owner's go-ahead (Dev owns
> `Assets/Script/`, `Assets/SO/`, scenes, prefabs).

## 0. Owner decisions applied (override / extend the spec)

| # | Decision | Effect on implementation |
|---|---|---|
| a | `StatusType.None` statuses are hidden until DEC-015 is decided | Filter in ONE place: `StatusStripModel.IsShown(in StatusIconData)` returns false for `None` and for `Duration <= 0`. Flipping DEC-015 = one line. None is not routed to either row (`IsBuff()` returns false for None, so it would otherwise land in the debuff row). |
| b | UI receives a read-only DTO, never `ActiveStatus` | New `readonly struct StatusIconData` in `Assets/Script/Interface/`. The receiver copies into a caller-owned buffer. UI assemblies never see `ActiveStatus`, `StatModifierGroup` or `AbilityContext`. |
| c | Strip follows HUDPanel visibility in dialogue | Player strip is a child of `HUDPanel/StatusTopLeft`, so the HUDPanel `CanvasGroup` hides/fades it. Verified: `DialoguePanel` is built with `hidePrevious: false, pausesGame: true` (`UIFlowBuilder.Gameplay.cs:357`), so in dialogue the HUD stays visible and the strip is visible but frozen (timeScale 0 freezes `Time.time`). No strip-specific dialogue code. |

## 1. Framework choice

**uGUI (Canvas + Image + TextMeshProUGUI)**, not UI Toolkit.

- The whole in-game HUD (`GameplayUI.unity`, `HUDPanel`, `SkillHotbar`, `StatBar`) is uGUI, built by
  `Assets/Script/UIFlow/Editor/UIFlowBuilder.Gameplay.cs`. The enemy HP bar is a uGUI world-space Canvas inside
  `Assets/Prefab/Enemy/EnemyPrefab.prefab`.
- UI Toolkit in 2022.3 has no world-space panels; the enemy strip would need a second technology. One stack only.
- Radial fill = `Image.type = Filled`, `fillMethod = Radial360`, `fillClockwise = true`, `fillOrigin = Top`
  (same as the hotbar cooldown overlay built by `Filled(...)` in `UIKit`).

## 2. Data and event contract (closes spec 9.1 / OQ-7)

### 2.1 New interface file: `Assets/Script/Interface/IStatusFeed.cs`

```csharp
public enum StatusChangeKind { Added, Removed, Refreshed, Cleared }

/// Read-only view of one live status for display. Copied, never a reference into the registry.
public readonly struct StatusIconData
{
    public readonly int Id;            // stable per ActiveStatus for its whole life; never reused per receiver
    public readonly Sprite Icon;       // may be null -> 2-letter fallback
    public readonly StatusType Type;
    public readonly float EndTime;     // Time.time based
    public readonly float Duration;    // > 0 for every registry entry (ApplyStatus refuses <= 0)
    public StatusIconData(int id, Sprite icon, StatusType type, float endTime, float duration) { ... }
}

public interface IStatusFeed
{
    /// Fired after the registry changed. Cleared fires once (data = default), never per entry.
    event Action<StatusChangeKind, StatusIconData> StatusesChanged;
    /// Copies the live statuses into buffer (cleared first), in insertion order. Returns the count. No allocation
    /// when buffer capacity is enough.
    int CopyStatuses(List<StatusIconData> buffer);
}
```

Why a separate interface instead of growing `IEffectReceiver`: `IEffectReceiver` is the write side used by
ability effects and `TrainingDummy`; the feed is the read side for UI. Separating them keeps every existing
`IEffectReceiver` implementer compiling (`TrainingDummy.cs` implements or references it, verify at code time).

### 2.2 Additive edits to owner WIP files (UNCOMMITTED changes present: keep the diff minimal)

`EffectReceiverBase.cs`, `ActiveStatus.cs` carry uncommitted owner WIP (git status 2026-12-04). Plan is
**additive only**, no line of existing logic is changed or moved. Implement only after the owner commits or
confirms the WIP is stable, so the diff stays reviewable.

`ActiveStatus.cs` (+1 line): `public int Id;`

`EffectReceiverBase.cs`:
- class declaration: add `, IStatusFeed`.
- fields: `private int _nextStatusId; private bool _clearing;`, the event.
- `ApplyStatus` refresh branch: after `EndTime = ...`, `Notify(StatusChangeKind.Refreshed, _statuses[i]);`
- `ApplyStatus` new branch: `Id = ++_nextStatusId` in the initializer; after `_statuses.Add(status)`,
  `Notify(StatusChangeKind.Added, status);`
- `RemoveStatusAt`: capture the entry before `RemoveAt`, then `if (!_clearing) Notify(Removed, removed);`
- `ClearAllStatuses`: `bool had = _statuses.Count > 0; _clearing = true; try { loop } finally { _clearing = false; }
  if (had) Notify(Cleared, default);` (covers death in `Update` and `ReloadComponent` respawn; no event when empty).
- `CopyStatuses(List<StatusIconData>)`: clear buffer, loop, `buffer.Add(ToData(_statuses[i]))`.
- `Notify` builds the struct and invokes the event. Handlers only set dirty flags (Section 4), so firing inside
  the `Update` expiry loop is re-entrancy safe: no handler calls back into the receiver.

Exception isolation: the event fires inside gameplay `Update` / `ApplyStatus`. Following the
`RealPlayerDataProvider.OnVitalsChanged` pattern, the **player provider forwarder** wraps its re-invoke in
`try/catch + Debug.LogException`. The enemy strip handler is a flag assignment and cannot throw.

### 2.3 Player path: `IPlayerDataProvider` (HUD never touches the player GameObject)

Add to `IPlayerDataProvider`:
```csharp
event Action<StatusChangeKind, StatusIconData> StatusesChanged;
int GetStatuses(List<StatusIconData> buffer);   // 0 when unbound
```
`RealPlayerDataProvider.Bind`: `_statusFeed = root.GetComponentInChildren<IStatusFeed>();` subscribe a forwarder;
after binding raise `StatusesChanged(Cleared, default)` so the strip rebuilds from the new snapshot (respawn =
new player). `Unbind`: unsubscribe, null the field, raise `Cleared`. Only one implementer of
`IPlayerDataProvider` exists (`RealPlayerDataProvider`), so no mock to update.

### 2.4 Enemy path

New core component `EnemyStatusStrip : EntityCoreComponent<EntityCore>` on the enemy prefab's existing
`UIController` / world `Canvas` branch. Resolves the feed with `Core.TryGetCapability(out IStatusFeed feed)` in
`Start` (Core is set in `Awake`/`Setup`; capability cache is built by `CoreBase`), subscribes in `OnEnable` when
the feed is known and in `Start` the first time (pool-safe: `OnEnable` runs before `Start` on first spawn, so
`Start` does the first subscribe; later pool re-enables use `OnEnable`). Unsubscribe in `OnDisable`. Guard with
a `_subscribed` bool so 10 respawns never double-subscribe (AC 13 lifecycle). On enable: mark dirty -> rebuild from
`CopyStatuses` snapshot. On disable: hide all slots, reset fill and anim state.

Not `ReloadComponent`-driven: `ReloadComponent` on the receiver already fires `Cleared` (via
`ClearAllStatuses`) when it had entries.

## 3. Shared view code (player and enemy use the same classes, two configs)

| Class | Kind | Role |
|---|---|---|
| `StatusStripModel` | plain C#, no UnityEngine.Object | Pure logic: filter (`None`, `Duration <= 0`), split debuff/buff, stable insertion order (by `Id` ascending = insertion order), capacity + overflow ("4 + +N" per row on player, "3 + +N" single row on enemy, exactly-capacity shows all). Output: fixed arrays of slot assignments + overflow counts. EditMode-testable. |
| `StatusIconSlot` | MonoBehaviour on each slot | Holds refs (frame Image, bg Image, icon Image, radial Image, inner-border Image, fallback TMP, CanvasGroup). `Bind(in StatusIconData, StatusIconConfig)`, `Tick(float now)`, `Hide()`. Owns per-slot anim state as plain floats (no coroutines, no tweens). |
| `StatusIconStrip` | MonoBehaviour | Fixed `StatusIconSlot[]` + overflow chip(s). Dirty-flag batching, applies model output to slots, drives `Tick` only while visible count > 0. Source-agnostic: fed by a small adapter. |
| `PlayerStatusStrip` | MonoBehaviour (UIFlow, HUD) | Adapter: subscribes `UIServices.Player.StatusesChanged` in `OnEnable`/`OnDisable` (rule `ui-code.md`), fills the strip from `GetStatuses`. |
| `EnemyStatusStrip` | `EntityCoreComponent<EntityCore>` | Adapter: subscribes the enemy `IStatusFeed` (Section 2.4). |
| `StatusIconConfig` | ScriptableObject | All tuning knobs of spec Section 11 + frame sprites/colours + Reduced Motion toggle. |

Two adapters instead of one generic strip that knows both sources: the HUD must stay on `IPlayerDataProvider`
(AC "Player strip reads only via IPlayerDataProvider"), the enemy must stay a core component (ADR-0005).

## 4. Update model: dirty flag, batching, per-frame cost

- Event handler: `_dirty = true;` and, for `Refreshed`, record `data.Id` into a fixed `int[8]` pulse queue
  (overflow drops the pulse, never allocates). `Cleared` sets `_clearedNoAnim = true` (spec: no per-icon removal
  animation on death).
- `LateUpdate`: if `_dirty`, one rebuild per frame regardless of how many events fired (spec 12 "Simultaneous
  events in one frame"). Rebuild = `CopyStatuses` into a pre-allocated `List<StatusIconData>(16)` buffer ->
  `StatusStripModel.Assign` -> diff against current slot Ids -> per slot: keep (Id unchanged, update EndTime),
  appear (new Id), remove (Id gone). Refresh pulse if Id is in the pulse queue.
- Radial + blink: same `LateUpdate`, **only when `_visibleCount > 0` or an anim is running**; early-return
  otherwise. One `fillAmount` write per visible slot, plus `CanvasGroup.alpha` for blink. Write only when the
  value changed by more than 0.002 to avoid needless canvas rebuilds.
- `fill = 1 - Mathf.Clamp01((EndTime - Time.time) / Duration)`. Clamp covers "elapsed past EndTime before the
  Removed event" (spec 12). Duration is guaranteed > 0 by the filter.
- Blink: `remaining <= cfg.ExpiryWarning` -> alpha toggles `1 / cfg.BlinkLowAlpha` at `cfg.BlinkHz` (default 2 Hz,
  clamped in `OnValidate` to < 3 Hz) using `Mathf.Repeat(Time.time * hz, 1f) < 0.5f`; thick inner border on.
- **`Time.time`** everywhere (not `unscaledTime`): matches the registry clock (`EndTime` uses `Time.time`), so pause
  (timeScale 0, dialogue, pause menu) freezes fill, blink and appear/remove anims, and resumes without drift.
- Zero allocations per frame: no LINQ, no `foreach` over interfaces, no string building. Fallback letters come from
  a static `string[]` cached per `StatusType` value on first use (built once from `ToString()`, editor-only
  one-time warning for null icon via a `HashSet<int>` guarded by `#if UNITY_EDITOR`). "+N" uses
  `TMP_Text.SetText("+{0}", n)` (zero-alloc numeric formatting).

## 5. Player strip widget hierarchy (built by the editor builder)

Parent: `HUDPanel/StatusTopLeft` (builder: anchored top-left at (30,-30), 600x170; Mana bar at y -86 height 22,
ExpBar hidden by DEC-010 at y -116). Strip anchor: top-left, x = 140 (aligned with bars), y = -86 - 22 - 8 = -116
(takes the hidden ExpBar line; the ExpBar is `SetActive(false)` at runtime, so no overlap). StatusTopLeft height
170 is too short for 2 rows of 44 (strip bottom at -116 - 92 = -208): grow StatusTopLeft to 220 in the builder
(verify notifications start at middle-left y 40, no overlap
at 1080 and 720, AC "overlaps no HUD element").

```
StatusTopLeft
 └─ StatusIconStrip            RectTransform 236x92, PlayerStatusStrip + StatusIconStrip
     ├─ DebuffRow              RectTransform, y = 0         (no LayoutGroup)
     │   ├─ Slot_0 .. Slot_4   44x44, x = i * (44 + 4)
     │   └─ (Slot_4 doubles as the "+N" chip: chip TMP child, shown instead of icon)
     └─ BuffRow                RectTransform, y = -(44 + 4)
         └─ Slot_0 .. Slot_4
Slot_i (StatusIconSlot, CanvasGroup)
 ├─ Frame       Image (square sprite for buff, chamfered sprite for debuff: from config)
 ├─ Background  Image (dark, alpha 0.55)
 ├─ Icon        Image (preserveAspect)
 ├─ Radial      Image Filled Radial360, black, alpha 0.6
 ├─ InnerBorder Image (thick border, expiry warning / refresh highlight), disabled by default
 └─ Label       TextMeshProUGUI (2-letter fallback or "+N"), autoSize off, 14+ px at ref
```

- **No LayoutGroup.** Slot positions are fixed and computed once in the builder (and re-applied by
  `StatusIconStrip.ApplyLayout()` from config in `Awake`/`OnValidate`). The "slide left" after removal animates
  `anchoredPosition.x` from the old slot x to the new one over `cfg.SlideTime`; no layout rebuild at all.
- Idle slots are **`SetActive(false)`** (no draw call, no rebuild, AC "no allocated draw when empty"), and use
  `CanvasGroup.alpha` only during animated appear/remove. Rule `ui-code.md` ("CanvasGroup for animated elements")
  is respected because SetActive happens only at the end of the remove anim / start of appear.
- Slots are pre-created (10 player, 4 enemy) at build time: no Instantiate/Destroy at runtime. The shared object
  pool service (`IObjectPoolService`, VContainer) is NOT used: UIFlow is not DI-composed (static `UIServices`),
  and fixed pre-allocated slots already meet spec 12. Deviation from spec 12 wording ("pooled via the existing
  object pool service"), same intent.
- Sub-canvas: put a nested `Canvas` (no GraphicRaycaster) on `StatusIconStrip`, so per-frame `fillAmount`/alpha
  changes rebuild only the strip's batch, not the whole GameplayCanvas (HP/mana/hotbar/quest).
- `raycastTarget = false` on every Image and TMP in the strip (builder sets it). No `Selectable`, so gamepad/
  keyboard navigation never reaches it.

## 6. Enemy strip under the world-space canvas

Verified in `Assets/Prefab/Enemy/EnemyPrefab.prefab`: child `UIController` (EntityUIController + Slider) under a
`Canvas` with `m_RenderMode: 2` (World Space), `m_LocalScale 0.005`, sizeDelta 100x100, `m_SortingOrder 0`,
sorting layer Default, `m_OverrideSorting 0`, no event camera. No prefab variants reference EnemyPrefab (grep of
the prefab GUID found none), so one prefab edit covers all spawned enemies.

- Hierarchy: `Canvas/StatusStrip` (EnemyStatusStrip + StatusIconStrip), single row, 4 slots, same slot layout as
  above, centred under the Slider. No nested canvas needed (one tiny canvas per enemy already).
- **Scale mismatch with spec**: spec 4.1 assumes canvas scale 0.01 ("24 canvas units = 0.24 world units"). The
  real canvas is 0.005, so 24 units = 0.12 world units (half the intended size). Config default for enemy icon
  size must be **48 canvas units** to hit the spec's 0.24 world units. Goes to ux-designer with OQ-2.
- **Sorting**: canvas order 0 on Default layer equals the enemy sprite's order 0 (prefab line 79), so draw order
  versus sprites is by camera distance / hierarchy and can flicker. The existing HP bar has the same setup. Do NOT
  change it silently: if Play Mode shows icons behind sprites, propose setting the Canvas `sortingOrder` (e.g. 50,
  as `WorldHealthBar` uses) as an explicit prefab change for owner approval.
- World canvas has no GraphicRaycaster requirement; `raycastTarget = false` anyway.
- Dead enemies: `Cleared` fires from the receiver's death clear; the strip hides all slots instantly. Pool release
  -> `OnDisable` hides and resets.

## 7. StatusIconConfig (ScriptableObject)

Asset: `Assets/SO/UIFlow/StatusIconConfig.asset` (next to `UIDebugConfig.asset`). Fields = spec Section 11 plus:
buff frame sprite, debuff (chamfered) frame sprite, buff/debuff frame colours (placeholders, OQ-4 art-director),
inner-border sprite, `ReducedMotion` bool (default false), editor `OnValidate` clamps (blink < 3 Hz, sizes in spec
ranges). Two layout blocks: `Player` (size 44, 5 per row, 2 rows) and `Enemy` (size 48 canvas units, 4 slots).
Referenced by `[SerializeField]` on each `StatusIconStrip` (builder wires it), not loaded from `Resources`.

Reduced Motion: no global setting exists (spec OQ-5). The SO toggle is the stand-in: when true, appear/remove/
slide are instant, refresh shows a 0.5 s static white border, expiry shows static thick border + alpha 0.7.
All anim durations also accept 0 = instant (spec 11). When a Settings option exists later, only the source of the
bool changes.

## 8. Builder vs hand edit (and what the owner clicks)

- **Player strip: via `UIFlowBuilder.Gameplay.cs` `BuildHud`** (new helper `BuildStatusStrip`). Reason: GameplayUI
  is generated; a hand edit is lost on the next "Build GameplayUI Only".
  **Risk**: re-running the builder regenerates the whole `GameplayUI.unity`. If the owner has hand-tuned that
  scene since the last build, those edits are lost. Owner must confirm before running it (diff the scene in git
  after the rebuild).
- **Enemy strip: new idempotent menu item** `Tools/UI Flow/Add Status Strip To Enemy Prefab` in a new partial
  `UIFlowBuilder.StatusStrip.cs`, using `PrefabUtility.LoadPrefabContents` / `SaveAsPrefabAsset` /
  `UnloadPrefabContents`. It adds `Canvas/StatusStrip` only if absent, never touches existing children, layers or
  masks. EnemyPrefab is not builder-generated, so "Build All" must NOT rebuild it.
- **Config asset**: created by the same menu item if missing (`AssetDatabase.CreateAsset`), or by
  Create > UIFlow > Status Icon Config.

Owner clicks in Editor (after code compiles):
1. `Tools/UI Flow/Add Status Strip To Enemy Prefab` (creates `StatusIconConfig.asset` if missing, patches EnemyPrefab).
2. `Tools/UI Flow/Build GameplayUI Only` (regenerates GameplayUI.unity with the strip). Check git diff of the scene.
3. Optional: assign frame sprites in `StatusIconConfig.asset` (until art exists the builder uses the UIKit
   white/rounded sprites; debuff chamfer falls back to a rotated-corner placeholder).
4. Play `LoadRandomMap.unity` (or `CombatTest.unity`), apply Mana Burn / a buff, check both strips.

Layer/prefab call-out: EnemyPrefab gains one child GameObject `StatusStrip` (UI layer inherited from Canvas, no
layer or mask change). GameplayUI.unity gains `StatusIconStrip` under StatusTopLeft and StatusTopLeft height grows.

## 9. Tests

- **EditMode `StatusStripModelTests`** (pure C#): None hidden; Duration <= 0 hidden; debuff row / buff row split;
  stable order across refresh; 5 = all shown, 6 = 4 + "+2"; debuffs never displaced by buffs; enemy 4 = 4 icons,
  5 = 3 + "+2".
- **EditMode `EffectReceiverStatusEventTests`**: AddComponent `PlayerEffectReceiver` on a bare GameObject (Awake/
  Setup does not run in EditMode, so `statHandler`/`input` are null; `ApplyStatus` uses `statHandler?.` and
  `IsDead` is false). Covers: Added fires once with correct DTO; same key reapply -> Refreshed, still one entry,
  same Id; `ClearAllStatuses` -> exactly one Cleared and no Removed; no event when empty; `CopyStatuses` order.
  `Removed` by expiry needs `Time.time` to advance -> not EditMode-testable; cover in a Play Mode / QA case
  (QA owns `Assets/QA/`, hand off via H2). Needs a `StatModifierGroup` constructible in tests (verify at code time;
  `StatSheetTests` already builds modifiers).

## 10. Gotchas checklist

- Canvas rebuild cost: any Graphic change dirties its whole Canvas batch -> nested Canvas on the player strip;
  write `fillAmount`/alpha only when changed; inactive slots are `SetActive(false)`.
- `raycastTarget = false` on all strip graphics (TMP included: `TextMeshProUGUI.raycastTarget`).
- No LayoutGroup / ContentSizeFitter anywhere in the strip.
- World canvas sorting order (Section 6); scale 0.005 vs spec 0.01.
- `OnEnable` before `Start` on first spawn: core capability may not be resolved yet; guarded subscribe.
- Re-entrancy: handlers never call into the receiver; event fires inside the receiver's reverse-for loop.
- `IsBuff()` returns false for None: filter None before row split (decision a).
- Pause: `Time.time` frozen -> fill/blink frozen; use the same clock for anim timers (not `unscaledDeltaTime`).
- Localization: no localization system exists. The only text is the 2-letter fallback (derived from the enum,
  not a player-facing word) and "+N" (numeric). No translatable string literal is added.
- Audio: none (display-only).
- Accessibility: no focus, shape-coded polarity, blink < 3 Hz, Reduced Motion toggle in config.

## 11. Open items raised by this prep

- WIP files (`EffectReceiverBase.cs`, `ActiveStatus.cs`) uncommitted: implementation waits for owner commit or OK.
- Enemy icon size: canvas scale 0.005 contradicts spec 4.1 math (ux-designer, OQ-2).
- Builder re-run overwrites GameplayUI.unity hand edits (owner to confirm none).
- Enemy canvas sorting order 0 ties with sprites (possible prefab change, owner approval).
- Spec 12 "pooled via existing object pool service" replaced by fixed pre-created slots (same intent; ux-designer FYI).
- `EffectReceiverBase.Update` has `_statuses[i] != _statuses[i]` (always false) after a tick; not UI scope, noted for
  the owner (candidate bug-inbox note if a tick kill ever leaves a stale index).
