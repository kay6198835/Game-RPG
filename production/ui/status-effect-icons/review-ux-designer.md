# Phase 4 Review: Status Effect Icons (ux-designer, covering art-director consistency)

> **Date**: 2026-12-04
> **Reviewer**: ux-designer (also covering the art-director consistency check; art-director not spawned at team size "individual")
> **Method**: STATIC code review only. No Play Mode, no Profiler, no Editor run was available. Every "PASS" below is "PASS by reading"; runtime behaviour is unverified.
> **Spec**: `design/ux/status-effect-icons.md` · **Visual**: `production/ui/status-effect-icons/visual-design.md`
> **Owner overrides applied as the baseline**: `StatusType.None` hidden (DEC-015 pending); UI receives read-only `StatusIconData`, never `ActiveStatus`; strip follows HUDPanel in dialogue; enemy icon 48 canvas units at enemy canvas scale 0.005; enemy strip canvas sortingOrder 10.

## Verdict

**CONDITIONAL PASS** (no blocking defect found by reading; 5 minor FAILs; runtime unverified).

| Result | Count |
|---|---|
| Section 13 acceptance criteria: PASS (by reading) | 16 |
| Section 13 acceptance criteria: FAIL | 0 |
| Section 13 acceptance criteria: NEEDS PLAY MODE | 5 |
| Additional checks: FAIL (minor) | 5 |
| CONCERNS | 8 |

**Precondition for any runtime check**: the builder has not been run. There is no `Assets/SO/UIFlow/StatusIconConfig.asset`, no generated frame sprites, `Assets/Prefab/Enemy/EnemyPrefab.prefab` has a single Canvas and no `EnemyStatusStrip` (script GUID `8faba5a2...` not referenced by any prefab or scene), and no scene contains a `StatusIconStrip` node. Run `Tools/UI Flow/Status Icons/Generate Frame Sprites + Config`, `Tools/UI Flow/Status Icons/Add Strip To Enemy Prefab` and the GameplayUI build before QA.

## Accessibility

**Accessibility: NOT ASSESSED — no committed tier (`design/accessibility-requirements.md` absent).**

Findings against the ASSUMED Basic tier (spec Section 10), for information only:

| Check | Result | Evidence |
|---|---|---|
| Not color-only (polarity) | PASS by reading | Square vs chamfer sprites (`StatusIconConfig.Fill/Ring/RingThick(bool)`), debuffs row 0 / buffs row 1 (`StatusStripModel.Assign`) |
| Expiry not color-only | PASS by reading | Alpha blink + `RingThick` swap (`StatusIconSlot.SetExpiry`), no color change |
| Flash threshold (< 3 Hz) | PASS by reading | `blinkHz` `[Range(1, 2.5)]` + `OnValidate` clamp 2.5 (`StatusIconConfig.cs:45,99`) |
| Reduced Motion | PASS by reading (stand-in) | SO bool `reducedMotion` only; no player-facing setting yet (spec OQ-5) |
| Keyboard / gamepad: non-focusable | PASS by reading | No `Selectable`; `CanvasGroup.interactable/blocksRaycasts = false`; nested Canvases have no `GraphicRaycaster` |
| Text contrast (fallback, "+N") | PASS by reading | Tokens match visual-design (17.3:1 computed there) |
| Legibility at 1280x720 (player 29 px, enemy icons) | NEEDS PLAY MODE | Spec OQ-2 still open |
| Colorblind simulation | NOT DONE | visual-design CONCERN carried over (Color Oracle / Game View filter) |

## Section 13 Acceptance Criteria

### Data and events

| # | Criterion | Result | Evidence |
|---|---|---|---|
| 1 | `StatusesChanged` fires Added / Removed / Refreshed / Cleared; verified by a test | NEEDS PLAY MODE (partial) | Code fires all four (`EffectReceiverBase.cs:122,145,179,196`); `Removed` is suppressed during clear (`_clearingStatuses`), so Cleared fires once. `EffectReceiverStatusEventTests` covers Added, Refreshed, Cleared (and Cleared-when-empty). **Removed (expiry) has no test** — needs Time.time to advance; must be covered by QA Play Mode. |
| 2 | No UI code reads `ActiveStatuses` per frame | PASS | Grep: `ActiveStatuses` / `ActiveStatus` appear only in `EffectReceiverBase.cs`, `ActiveStatus.cs`, `IEffectReceiver.cs`. UI reads `StatusIconData` via `CopyStatuses` only on a dirty rebuild. |
| 3 | Player strip reads only via `IPlayerDataProvider` | PASS | `PlayerStatusStrip` uses `UIServices.Player.GetStatuses` / `.StatusesChanged`; the provider resolves `IStatusFeed` on `ON_PLAYER_READY` (`RealPlayerDataProvider.cs:196`). |

### Display

| # | Criterion | Result | Evidence |
|---|---|---|---|
| 4 | One icon per entry; same-key reapply = no second icon, pulse, radial reset | PASS | Receiver refreshes in place (same `Id`); `StatusIconSlot.ShowStatus` same-Id path updates `_endTime` only, so fill = `1 - clamp01(Duration/Duration)` = 0 next tick; pulse queued by Id (`StatusIconStrip.HandleChange` → `Rebuild` → `Pulse`). |
| 5 | Buffs / debuffs distinguishable in grayscale | PASS (generated-sprite path) | Shape + row; tokens give a light vs dark ring. Missing-sprite fallback fails visual-design, see FAIL-3. |
| 6 | Debuffs row 1, buffs row 2; order stable across refresh | PASS | `StatusStripModel.Assign`; tests `TwoRows_DebuffsRowZero_BuffsRowOne_InInsertionOrder`, `Refresh_KeepsOrder`. Receiver list order is insertion order, refresh does not move entries. |
| 7 | >5 in a group = 4 + "+N", correct N, debuffs never displaced | PASS | `Shown()` = `SlotsPerRow - 1` on overflow; overflow per row; test `Overflow_ShowsFourPlusN_PerRow_DebuffsNeverDisplacedByBuffs` (6 debuffs → 4 + 2, 7 buffs → 4 + 3). |
| 8 | Enemy: 3 + "+N" at 5+, 4 icons at exactly 4 | PASS | Single-row branch; test `SingleRow_Enemy_FourShowsFour_FiveShowsThreePlusTwo`. Chip takes the polarity of the first hidden entry. |
| 9 | Radial matches EndTime/Duration within one frame; fully covered at expiry | PASS | `StatusIconSlot.Tick` computes every LateUpdate; write threshold 0.002 (sub-pixel); `Clamp01` gives 1.0 at/after EndTime; icon leaves only on the `Removed` event. |
| 10 | Last 3 s: blink + thick border; no color change | PASS | `remaining <= ExpiryWarning` → `SetExpiry(true)` swaps Ring → RingThick; alpha cosine 0.45–1.0. Onset discontinuity: see FAIL-1. |
| 11 | Null Icon = frame + first two letters; Duration <= 0 = nothing | PASS | `FallbackFor` uppercases first two chars, cached per type (no alloc after first); editor-only one-time warning; `IsShown` filters `Duration <= 0` and `None`. |
| 12 | Strip invisible (no allocated draw) when empty | PASS | All slots `SetActive(false)` via `HideImmediate`; LateUpdate exits on `_visibleCount == 0`. |

### Lifecycle

| # | Criterion | Result | Evidence |
|---|---|---|---|
| 13 | Player and enemy death clear all icons; none on pool-reused enemy | NEEDS PLAY MODE | Code path is correct: death → `ClearAllStatuses` → `Cleared` → `_clearFirst` → `HideImmediate` (no per-icon animation, as spec 12); pool release → `OnDisable` → `ResetAll`; respawn → `ReloadComponent` clears, rebuild reads the snapshot in LateUpdate. Enemy strip is not on the prefab yet (builder not run). |
| 14 | No double subscribe after 10 respawns | PASS | `EnemyStatusStrip`: `_subscribed` guard covers the OnEnable + Start double call; OnDisable always unsubscribes and resets the flag. `PlayerStatusStrip`: OnEnable/OnDisable symmetric. Delegates cached once (no new delegate per enable). |
| 15 | Pause freezes fill and blink; resumes correctly | PASS | All animation and fill use `Time.time` (frozen at timeScale 0); EndTimes are also `Time.time`, so no drift. Confirm in Play Mode. |
| 16 | No overlap with HP/mana, minimap, hotbar, quests, notifications at 1080p and 720p | NEEDS PLAY MODE | Strip at (140, -116) in StatusTopLeft: 8 px under mana bar bottom (-108), 236x92 → bottom -208, inside the 600x220 container. It sits exactly on the ExpBar rect (y -116, h 10), which is only safe because ExpBar is hidden at runtime (DEC-010), see C-5. |

### Accessibility / performance

| # | Criterion | Result | Evidence |
|---|---|---|---|
| 17 | Reduced Motion removes all Section 10.3 motion | PASS | Appear instant, remove instant, slide instant, pulse → 0.5 s Highlight ring, blink → RingThick + alpha 0.7. Driven by SO bool (OQ-5 stand-in). |
| 18 | Blink never exceeds 3 Hz | PASS | Range 1–2.5 + `OnValidate` clamp. |
| 19 | Non-interactive, raycastTarget off | PASS | `UIKit.Img` default `raycast = false`, `UIKit.Txt` sets false; slot CanvasGroup blocks no raycasts; no `GraphicRaycaster` added to either nested Canvas. |
| 20 | Zero GC per frame with 10 icons | NEEDS PLAY MODE | By reading: `Tick` allocates nothing; source/handler delegates cached; `_buffer` reused; TMP `SetText("+{0}", int)` is non-alloc; events carry a struct. Profiler confirmation required. |
| 21 | Legible at 1280x720 (player and enemy) | NEEDS PLAY MODE | Spec OQ-2. |

## Additional checks requested

| Check | Result | Notes |
|---|---|---|
| Ordering and overflow math | PASS | See AC 6–8. |
| Refresh pulse + radial reset | PASS | 0.2 s, peak 1.15 at 0.35 (= 0.07 s), EaseOutQuad up / EaseInOutQuad down, matches visual-design §5. |
| Expiry blink 2 Hz + thick border | PASS with FAIL-1 | Phase tied to global `Time.time`. |
| Reduced Motion | PASS | AC 17. |
| Null-icon 2-letter fallback | PASS | Label drawn above Radial (layer order matches visual-design §3). |
| raycastTarget off | PASS | AC 19. |
| No per-frame allocation, no ActiveStatuses polling | PASS by reading | AC 2, 20. |
| Subscribe / unsubscribe symmetry, pool safety | PASS | AC 14; see C-3, C-4 for edge cases. |
| Cleared on death and on rebind (`ON_PLAYER_READY`) | PASS | `Bind` → `Unbind` fires Cleared (if a feed was bound) and `Bind` fires Cleared again; strip hides instantly, then rebuilds from the new feed's snapshot. Provider wraps the invoke in try/catch so a UI exception cannot break the receiver loop. |
| Pause freeze (Time.time) | PASS | AC 15. |
| Color tokens vs visual-design | PASS | buff `#6EE0A8` = (0.431, 0.878, 0.659); debuff `#C0392B` = (0.753, 0.224, 0.169); backing `#0D0D14` a 0.85; radial black a 0.6; text `#F2F2F2`; highlight white. All exact. |
| Frame construction (art-director consistency) | PASS | 64x64 generated, 4x supersampled; chamfer leg 12, ring 4 / 9 px as specified; Simple image; Radial uses the polarity Fill sprite (origin Top, clockwise), so the radial is clipped to the frame shape. |
| Sizes (art-director consistency) | PASS except FAIL-4 | Player 44 / gap 4 / icon 32 / font 16 match. Enemy at scale 0.005: slot 48, gap 4, font 18, offset 4 = visual-design values x2. Icon 34 does not (should be 32). |
| Animation curves in SO (visual-design §5) | FAIL-2 | Hard-coded easing functions. |
| Remove-then-slide sequencing (spec 4.2) | FAIL-5 | Slide runs concurrently with the fade. |
| Keyboard / gamepad: non-focusable | PASS | AC 19. |
| Enemy sorting | PASS | Strip Canvas `overrideSorting`, order 10; parent enemy canvas is on sorting layer 0 (Default), so the override (also layer Default) is consistent. |

## FAILs

| ID | Where | Problem | Fix |
|---|---|---|---|
| FAIL-1 | `StatusIconSlot.cs:248` | Blink phase uses absolute `Time.time`, so at the moment the warning starts alpha can jump from 1.0 straight to any value down to 0.45 (one hard step). visual-design §5 requires "smooth, never a hard flash". | Anchor the phase to the warning start: `cos(2π · BlinkHz · (now - (_endTime - ExpiryWarning)))`, which starts at 1.0 and stays pause-safe. |
| FAIL-2 | `StatusIconSlot.cs:197,216-217,341-353`; `StatusIconConfig.cs` | Easing curves (EaseOutBack 1.2, EaseOutQuad, EaseInOutQuad, EaseOutCubic), appear start scale 0.6 and the 0.35 pulse split are hard-coded. visual-design §5: "Curves live as AnimationCurve fields in the StatusIconConfig SO, not hard-coded." | Add `AnimationCurve` fields (appearScale, appearAlpha, remove, slide, pulse) plus `appearStartScale` to `StatusIconConfig`, evaluate with `curve.Evaluate(t)` (no alloc). Or record the deviation and amend visual-design. |
| FAIL-3 | `StatusIconSlot.cs:299-306,320` | Missing-sprite fallback rotates the full-size backing 45 degrees (diamond). visual-design §3 says a plain rotated square is NOT acceptable; at 44 px its diagonal (~62 px) also spills over the 4 px gap into neighbouring slots. In the same path the Highlight has a null sprite and renders as a white full-slot quad over the icon on refresh (Reduced Motion), and expiry shows no thick border (alpha only). | Treat missing frame sprites as a configuration error: `Debug.LogError` once and keep a square backing for both polarities (row separation still carries polarity), disable Highlight when its sprite is null; or implement the zero-asset fallback described in visual-design §3. |
| FAIL-4 | `StatusIconConfig.cs:25` | Enemy `iconSize = 34`; visual-design gives icon 16 at scale 0.01, i.e. 32 at 0.005 (inset 8). 34 leaves a 7-unit inset, so the thick ring overlaps more of the icon. | Set `iconSize = 32f`, or record the deviation in visual-design §4. |
| FAIL-5 | `StatusIconStrip.cs:152` (via `StatusIconSlot.SlideTo`) | Spec 4.2: remove = 0.12 s fade, **then** neighbours slide over 0.1 s. The code starts the slide in the same frame as the fade, so a sliding icon passes over the fading one. | Start the slide after `RemoveTime` (e.g. `_slideStart = now + config.RemoveTime`, hold x while `t < 0`), or keep the concurrent motion and amend the spec (it is snappier; owner choice). |

## CONCERNS

| ID | Concern |
|---|---|
| C-1 | Builder not run: no `StatusIconConfig.asset`, no generated sprites, enemy prefab and GameplayUI scene have no strip. Nothing in this review can be seen in Play Mode until the three builder steps run. Any prefab/scene change must be called out (CLAUDE.md, BUG-137 rule): the enemy patch adds a nested Canvas (order 10) to `EnemyPrefab`. |
| C-2 | Overflow transition: when a row goes from 5 to 6 entries, the 5th icon fades out in slot 5 while the "+N" chip appears in the same slot, overlapping for 0.12 s. Same for chip → icon. Consider hiding the displaced icon instantly when a chip takes its slot. |
| C-3 | `EnemyStatusStrip.Subscribe` (`EnemyStatusStrip.cs:42`) fails silently if `TryGetCapability<IStatusFeed>` fails in both OnEnable and Start: the strip never works and nothing is logged. Add an editor-only warning in Start when still unsubscribed. |
| C-4 | `PlayerStatusStrip` caches `UIServices.Player.GetStatuses` in Awake but re-reads `UIServices.Player` in OnEnable/OnDisable. If the provider is ever swapped (mock services), the unsubscribe targets a different instance and the source points to the old one. Cache the provider instance once in Awake. |
| C-5 | Player strip occupies the ExpBar rect (y -116). Safe only while ExpBar stays hidden (DEC-010). If EXP returns, the strip must move to -132. |
| C-6 | Strip keeps ticking (radial/blink writes) while HUDPanel is at alpha 0 (dialogue, panels), because UIPanel hides via CanvasGroup, not SetActive. Cheap (own Canvas), but it is per-frame work on an invisible element. |
| C-7 | Test gap: no automated test for the `Removed` event, slot pulse/radial reset, or strip rebuild (`StatusIconStrip` / `StatusIconSlot` are untested). QA Play Mode case needed for AC 1, 4, 10, 13, 14. |
| C-8 | Reduced Motion exists only as an SO bool (OQ-5) and the accessibility tier is uncommitted (OQ-6); run `/ux-design accessibility` before calling this element accessibility-complete. Colorblind simulation from visual-design is still not done. |
