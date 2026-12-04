# HUD Design: Status Effect Icons (Game-RPG)

> **Status**: Draft
> **Author**: ux-designer
> **Last Updated**: 2026-12-04
> **Game**: Game-RPG (Unity 2D top-down action roguelike). Scope of this file: the status effect icon element only, player HUD strip + enemy world-space strip.
> **Platform Targets**: PC (keyboard/mouse, gamepad). Steam Deck 1280x720 checked as the low-resolution case.
> **Related GDDs**: `design/gdd/abilities-v2-system.md` (StatusType, effects), GDD OQ-4 (stack limit, pending)
> **Accessibility Tier**: Basic (ASSUMPTION, see Section 10)
> **Style Reference**: none (no art bible HUD section). Border colors below are placeholders for art-director.
> **Template**: HUD Design (HUD variant)

> **Absent inputs (designed without them)**: `design/accessibility-requirements.md`, `player-journey.md`, `hud.md`, `interaction-patterns.md`. New patterns this spec introduces are listed in Section 14.

---

## 1. HUD Philosophy

Status icons answer one question: "what is affecting this character, and for how long?" The player must read that in a glance mid-combat, without stopping. Information is contextual: the strip occupies no space when no status is active.

**Visibility principle**: CONTEXTUAL. No active status means nothing is drawn. Debuffs win over buffs whenever space runs out.

**Rule of Necessity**: an icon earns its place when it is a live status entry with Duration > 0 on the receiver, and the player can act on it (dodge, wait it out, re-buff, focus the enemy).

---

## 2. Information Architecture

| Information | Always | Contextual | On Demand | Hidden | Reasoning |
|---|---|---|---|---|---|
| Player active statuses | | X | | | Only while at least one status is active |
| Enemy active statuses | | X | | | Only while the enemy has a status; strip is part of the enemy UI |
| Status name / description | | | (post-demo) | | Hover tooltip NOT needed for demo (icon + 2-letter fallback suffice) |
| Exact seconds remaining | | | | X | Radial fill + expiry blink are enough; numbers add clutter |
| Status tick interval | | | | X | Internal data, not player-facing |

---

## 3. Layout Zones

### 3.1 Player strip (HUDPanel, reference 1920x1080, Canvas Scaler match 0.5)

```
 StatusTopLeft
 ┌─────────────────────┐
 │ HP bar              │
 │ Mana bar            │
 │ [D][D][D][D][D]     │  row 1: debuffs (max 5)
 │ [B][B][B][B][+N]    │  row 2: buffs (max 5, last slot = +N chip)
 └─────────────────────┘
```

### 3.2 Zone table

| Zone | Position | Safe zone | Elements | Max simultaneous | Notes |
|---|---|---|---|---|---|
| StatusTopLeft / StatusIconStrip | Directly below mana bar, 8px gap, left-aligned with bars | Yes, inside existing StatusTopLeft margins | Player status icons | 10 slots (2 rows x 5) | New child of StatusTopLeft, grows downward only; never overlaps minimap (top-right), notifications (left-center) |
| Enemy StatusStrip | World-space, below enemy HP bar, centered | N/A (world space) | Enemy status icons | 4 + overflow chip | New component on enemy prefab |

Safe zone margins: PC windowed/fullscreen uses existing HUD margins, no change. Console safe zones not applicable (no console target).

---

## 4. Element Specifications

### 4.1 Overview

| Element | Zone | Always visible | Trigger | Data source | Update | Size | Min readable | Overlap priority | Accessibility alt |
|---|---|---|---|---|---|---|---|---|---|
| Player status icon | StatusTopLeft | No | >=1 active status | `PlayerEffectReceiver` via `IPlayerDataProvider` | Event + per-frame radial fill | 44x44 px ref (~2.3% screen W) | 29px at 720p | Below HP/mana | Border shape + expiry blink + 2-letter fallback |
| Overflow chip "+N" | Last slot of overflowing row | No | Active statuses > slot capacity | same | Event | 44x44 | 29px | Same as icons | Text "+N" (TMP) |
| Enemy status icon | World-space under enemy HP bar | No | Enemy has >=1 active status | `EntityEffectReceiver` | Event + per-frame fill | 24x24 canvas units (0.24 world units at scale 0.01) | ~20 screen px at default camera zoom (verify) | Below enemy HP bar | Same as player |

Enemy icons are below the template's 40px icon floor. Justification: up to several enemies on screen, world-space, secondary information. Flagged as OQ-2.

### 4.2 Detail blocks

**Status icon (player and enemy, one prefab-pattern, two sizes)**

- Visual: 1 icon per `ActiveStatus` entry. Layers back to front: border/frame (shape by type), background, `Icon` sprite, radial overlay. Buff = square frame, green-ish. Debuff = cut-corner (chamfered) frame, red-ish. Color is a reinforcement only; shape is the primary signal.
- Radial overlay: dark semi-transparent `Image` (Filled, Radial360, clockwise) that grows as time elapses. Fill amount (elapsed) = `1 - clamp01((EndTime - Time.time) / Duration)`. Icon starts fully clear, ends fully covered.
- Null `Icon`: slot shows the frame and the first two letters of `StatusType` (TMP, uppercase, e.g. "BU" for Burn), same radial and blink behavior.
- Duration <= 0: never shown (no slot allocated, no radial division by zero).
- Data: sprite + remaining time only. No numbers.
- Update: slot create/remove/refresh only on `StatusesChanged`. Only per-frame work = radial fill of visible icons (no list polling, no allocation).
- Appear: 0.15s scale 0.6 to 1 + alpha 0 to 1. Remove: 0.12s alpha 1 to 0, then remaining icons in the row slide left over 0.1s. Refresh (same key reapplied, EndTime extended): 0.2s scale pulse 1 to 1.15 to 1, radial snaps back to clear. All skippable (Reduced Motion on = instant swap, no pulse; refresh shows a single-frame 0.5s white border highlight instead).
- Expiry warning: when remaining <= 3s, icon alpha alternates 1.0 / 0.45 at 2 Hz (below the 3 Hz flash threshold) AND a thicker inner border is drawn. With Reduced Motion on: no blink, static thick inner border + alpha 0.7. Not color-based.
- Interaction: display-only. No focus, no raycast target (`raycastTarget = false` on all graphics), not reachable by keyboard or gamepad navigation.
- Player customization: none for demo (global HUD opacity later, see 10.5).

**Overflow chip**: appears when active count in a row exceeds capacity. Shows "+N" where N = hidden entries in that group. Not interactive.

**Ordering rules (decision)**
1. Debuffs row 1 (closest to HP bar, highest threat), buffs row 2. Reason: threat information gets priority position; debuff/buff separation is by row and by frame shape.
2. Inside a row: stable insertion order, oldest left. Refresh does not reorder (no jitter). Sorting by remaining time was rejected: icons would swap places constantly.
3. Row capacity 5. If a group has more than 5: show 4 + "+N" chip in slot 5. Debuffs and buffs overflow independently, so debuffs are never displaced by buffs.
4. Enemy strip: single row, max 4 slots. Debuffs first, then buffs, left to right. More than 4: 3 icons + "+N" chip.

---

## 5. HUD States by Gameplay Context

| Context | Shown | Hidden | Modified | Transition |
|---|---|---|---|---|
| Exploration / combat | Player strip when >=1 status; enemy strips for living enemies with statuses | Empty strips | None | Instant on `StatusesChanged` |
| Paused / menu open | Frozen as-is if HUD remains visible | None | Radial fill and blink freeze (driven by `Time.time`, which is frozen with timeScale 0) | Automatic |
| Bonfire stats panel open | Follows HUDPanel visibility | Whatever HUDPanel hides | CanvasGroup alpha with the HUD | HUDPanel's own transition |
| Player death | None | Whole strip (HUDPanel death state) | Receiver `Cleared` event releases icons | Instant |
| Enemy death | None | Strip released | `Cleared` + prefab pool release | Instant |
| Loading / room change | Strip cleared if receiver is reset | | | Rebind on new scene |

---

## 6. Information Hierarchy

| Element | Tier | Reasoning | If hidden |
|---|---|---|---|
| Player debuff icons | MUST KEEP | Direct threat to survival | Screen/character feedback VFX only |
| Player buff icons | SHOULD KEEP | Informs expiry timing | Overflowed into "+N" |
| Overflow chip | SHOULD KEEP | Tells the player something is hidden | N/A |
| Enemy status strip | SHOULD KEEP | Confirms ability effects landed (mana burn, chain lightning) | Hit VFX |
| Exact seconds | ALWAYS HIDE | Clutter | Radial + blink |

---

## 7. Visual Budget

| Constraint | Limit | Method | Estimate | Status |
|---|---|---|---|---|
| Player strip footprint | <= 5 x 2 slots = (5x44 + 4x4) x (2x44 + 4) = 236 x 92 px at ref | Rect measure at 1920x1080 | 236 x 92 px (~0.6% of screen) | To verify |
| Simultaneous visible icons | Player 10 slots, enemies 4 each | Count visible, non-faded | Typical 0-4 player | To verify |
| Icon background opacity | <= 65% | Dark backing image alpha | 55% | To verify |
| Min contrast, fallback letters | 4.5:1 vs icon background | Contrast check | White text on dark backing | To verify |
| Per-frame cost | Radial fill of visible icons only; 0 allocations; no layout group rebuilds | Profiler | One `fillAmount` write per visible icon | To verify |
| Center-screen occupancy | 0 (player strip top-left; enemy strips follow enemies) | Layout check | 0 | To verify |

---

## 8. Feedback & Notification Systems

Status icons are state display, not notifications. No toast is generated. Application feedback (hit VFX, SFX) belongs to the ability system. Appear/remove/refresh animations are the only feedback this element owns (Section 4.2). Notification queue rules: not applicable.

---

## 9. Platform Adaptation

| Platform | Resolution range | Input | Notes |
|---|---|---|---|
| PC | 1280x720 to 3840x2160, Canvas Scaler 1920x1080 match 0.5 | KB/M, gamepad | Display-only, input-agnostic |
| Steam Deck | 1280x720 | Gamepad | Player icon renders ~29px, enemy icons ~16-20px: verify legibility (OQ-2) |

HUD repositioning: not required for demo (no console target). Strip position fixed under HP/mana bars.

### 9.1 Required data and event contract (GAP to close before UI work)

`EffectReceiverBase` has no change notification. UI must not poll `ActiveStatuses`. Requirement for Dev:

- Add `event Action<StatusChange> StatusesChanged` on `EffectReceiverBase` (shared by `PlayerEffectReceiver` and `EntityEffectReceiver`), where `StatusChange` = kind (`Added`, `Removed`, `Refreshed`, `Cleared`) + the affected `ActiveStatus` (null for `Cleared`).
- Fire on: new key added; same-key reapply (EndTime refreshed); expiry/removal; death clearing (`Cleared` once, not per entry).
- Player: expose through `IPlayerDataProvider` (event + snapshot of `ActiveStatuses`). The HUD never references the player GameObject.
- Enemy: new core component on the enemy prefab (`StatusStripController` or similar) resolves `EntityEffectReceiver` via `GetCoreComponent`, subscribes in enable, unsubscribes in disable (pool-safe).
- On bind (HUD open, enemy spawn from pool), build the strip once from the current `ActiveStatuses` snapshot, then rely on events.
- `StatusType.IsBuff()` decides frame shape and row. `Duration <= 0` entries are skipped at bind and on event.

---

## 10. Accessibility

**ASSUMPTION**: Accessibility tier = Basic, because `design/accessibility-requirements.md` does not exist. Recommend running `/ux-design accessibility` to record the tier and replace this assumption. Any stricter tier may add requirements (e.g. text scale, high contrast).

### 10.1 Colorblind

| Element | Color-only risk | Fix |
|---|---|---|
| Buff vs debuff frame | Green vs red | Square vs cut-corner frame shape; debuffs in a separate row |
| Expiry warning | Color change | Alpha blink + thick inner border, no color change |
| Null-icon fallback | N/A | 2-letter text |

### 10.2 Text scaling

Only text is the 2-letter fallback and "+N" chip, fixed-size inside a fixed 44px slot (TMP, auto-size disabled, min 14px at ref). Text scale setting does not exist for demo; slots are architecturally fixed-size and do not reflow.

### 10.3 Motion

| Motion | Severity | Disabled by Reduced Motion | Replacement |
|---|---|---|---|
| Appear scale/fade | Mild | Yes (when setting exists) | Instant show |
| Remove fade + slide | Mild | Yes | Instant removal, no slide |
| Refresh pulse | Mild | Yes | 0.5s white border highlight |
| Expiry blink (2 Hz) | Moderate | Yes | Static thick border + alpha 0.7 |

Blink rate 2 Hz, under 3 flashes/second. If no Reduced Motion setting exists at implementation time, this is an open question (OQ-5).

### 10.4 Subtitles: not applicable.

### 10.5 Opacity controls: Global HUD opacity (if added later) must scale the strip through the HUDPanel CanvasGroup. No element-specific setting.

---

## 11. Tuning Knobs

All in a ScriptableObject (`StatusIconConfig` or similar), not hard-coded.

| Parameter | Value | Range | Notes |
|---|---|---|---|
| Player icon size (ref px) | 44 | 36-56 | Lower bound set by 720p legibility |
| Player slots per row / rows | 5 / 2 | 4-8 / 1-3 | Overflow chip occupies last slot |
| Enemy slots | 4 | 3-6 | |
| Enemy icon size (canvas units) | 24 | 20-32 | Legibility vs clutter |
| Expiry warning threshold (s) | 3 | 1.5-5 | |
| Blink rate (Hz) / low alpha | 2 / 0.45 | 1-2.5 / 0.3-0.6 | Keep under 3 Hz |
| Appear / remove / slide / pulse (s) | 0.15 / 0.12 / 0.1 / 0.2 | 0-0.3 | 0 = instant |
| Radial overlay alpha | 0.6 | 0.4-0.8 | |
| Fill update rate | Every frame | Every frame / 30 Hz | Could throttle if profiler requires |

---

## 12. Pooling, Lifecycle, Edge Cases

- **Pooling**: icon prefab pooled via the existing object pool service; strips own a fixed list of slot objects (10 player, 4+chip enemy), pre-created at bind. Enemy slots are created with the enemy prefab and reused through enemy pooling. No Instantiate/Destroy at runtime.
- **Subscription**: subscribe on enable, unsubscribe on disable. Enemy pool release: unsubscribe, hide all slots, reset fill and animation state (kill running tweens). Re-spawn rebuilds from snapshot.
- **Death**: `Cleared` event releases all icons at once, no per-icon removal animation. Dead enemies show no strip.
- **Duration <= 0**: never shown (no slot, no division).
- **Icon null**: frame + 2-letter fallback; log a one-time warning in editor only (no per-frame logging).
- **Many statuses**: row capacity + "+N" (Section 4.2). Stack limit pending GDD OQ-4; strip handles any count. If same-key stacking is introduced later, one icon per entry keeps working; a stack-count badge is out of scope.
- **Pause**: `Time.time` stops, so fill and blink freeze with it; resumes without drift.
- **Refresh**: only EndTime changes; icon stays in position, radial resets, pulse plays.
- **Simultaneous events in one frame**: batch redraw once per frame (dirty flag), not once per event.
- **Elapsed past EndTime before removal event**: clamp fill to [0,1]; icon removed on the `Removed` event only.
- **Camera / enemy off-screen**: strip is a child of the enemy world-space canvas; nothing extra to cull.
- **Tooltip / name on hover**: NOT needed for demo (no pointer focus, display-only). Post-demo candidate.

---

## 13. Acceptance Criteria

**Data and events**
- [ ] `EffectReceiverBase.StatusesChanged` fires for Added, Removed, Refreshed and Cleared; verified by a unit/Play Mode test
- [ ] No UI code reads `ActiveStatuses` per frame (code review + grep); only radial fill runs per frame
- [ ] Player strip reads only via `IPlayerDataProvider`

**Display**
- [ ] One icon per `ActiveStatus` entry; same-key reapply shows no second icon, plays pulse, resets radial
- [ ] Buffs and debuffs distinguishable in grayscale (frame shape + row)
- [ ] Debuffs in row 1, buffs in row 2; insertion order stable across refresh
- [ ] More than 5 in a group shows 4 + "+N" with correct N; debuffs never displaced by buffs
- [ ] Enemy strip shows max 3 icons + "+N" at 5+ statuses (4 icons when exactly 4)
- [ ] Radial fill matches `EndTime`/`Duration` within one frame; fully covered at expiry
- [ ] Last 3s: blink + thick border visible; no color change used
- [ ] Null `Icon` shows frame + first two letters; `Duration <= 0` shows nothing
- [ ] Strip invisible (no allocated draw) when no statuses

**Lifecycle**
- [ ] Player and enemy death clear all icons; no icons remain on pool-reused enemy
- [ ] Re-enabling an enemy does not double-subscribe (one icon per status after 10 respawns)
- [ ] Pause freezes fill and blink; unpausing continues correctly
- [ ] Strip overlaps no HUD element (HP/mana, minimap, hotbar, quests, notifications) at 1920x1080 and 1280x720

**Accessibility / performance**
- [ ] Reduced Motion (when available) removes all animations in 10.3
- [ ] Blink never exceeds 3 Hz
- [ ] Icons non-interactive: not focusable by keyboard/gamepad, `raycastTarget` off
- [ ] Zero GC allocations per frame with 10 icons active (Profiler)
- [ ] Icons legible at 1280x720 (player and enemy)

---

## 14. New Patterns Introduced (no interaction-patterns.md exists)

1. Display-only HUD strip with fixed pre-allocated slots and event-driven rebuild.
2. Shape-coded polarity (square = buff, cut-corner = debuff) as the standard for status polarity.
3. Radial elapsed-time overlay for timed state.
4. "+N" overflow chip.
5. Two-letter text fallback for missing sprites.
6. World-space enemy status strip as a prefab core component.

---

## 15. Open Questions

| Question | Owner | Deadline | Resolution |
|---|---|---|---|
| OQ-1: Stack limit per target (GDD OQ-4); changes max entries and may need a stack-count badge | game-designer | Before implementation | Open |
| OQ-2: Enemy icon legibility at default camera zoom and 720p (24 canvas units) | ui-programmer + ux-designer | First Play Mode pass | Open |
| OQ-3: Should permanent statuses (Duration <= 0, e.g. passive auras) be shown? Current rule: never | game-designer | Before implementation | Open |
| OQ-4: Border colors and frame art | art-director | Before art pass | Open |
| OQ-5: Reduced Motion setting does not exist yet; keep animations skippable via config until it does | owner | Post-demo | Open |
| OQ-6: Confirm accessibility tier (run `/ux-design accessibility`) | owner | Before approval | Open |
| OQ-7: `StatusesChanged` event owner and signature (Dev owns `Assets/Script/`) | Dev | Before UI work | Open |
