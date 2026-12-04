# Visual Design: Status Effect Icons (Phase 2, /team-ui)

> **Author**: ux-designer, **covering the art-director role** (art-director not spawned at this team size). No art bible HUD section exists; values below are placeholder-grade and owned by art-director at the art pass (spec OQ-4).
> **Date**: 2026-12-04 · **Source spec**: `design/ux/status-effect-icons.md` (accepted as-is, not edited here)
> **Owner decisions applied**: `StatusType.None` statuses are HIDDEN until DEC-015 lands (so the fallback never renders "NO"); the UI binds a read-only DTO, never `ActiveStatus`; the strip follows HUDPanel visibility, including during dialogue.
> **Consistency target**: UIFlowBuilder flat placeholder style (black backings at 0.6-0.7 alpha, `UIKit.White` / `Rounded` sprites, TMP text, hotbar cooldown = black Radial360 Filled at 0.7).

## 1. Color tokens

| Token | Hex (RGBA) | Use | Note |
|---|---|---|---|
| `status.frame.buff` | `#6EE0A8FF` | Buff ring (square) | Light mint; relative luminance ~0.60 |
| `status.frame.debuff` | `#C0392BFF` | Debuff ring (chamfer) | Dark red; relative luminance ~0.14 |
| `status.backing` | `#0D0D14D9` (alpha 0.85) | Slot backing behind icon | Matches tooltip / dialogue backing hue; higher alpha than bars so the icon reads on any floor tile |
| `status.radial` | `#00000099` (alpha 0.6) | Elapsed-time overlay | Same black as hotbar cooldown; alpha 0.6 per spec tuning knob |
| `status.text` | `#F2F2F2FF` | 2-letter fallback, "+N" | Drawn ABOVE the radial so it never dims |
| `status.chip.frame` | row frame token | "+N" chip ring | Chip inherits its row's shape + color (polarity stays readable) |
| `status.highlight` | `#FFFFFFFF` | Refresh highlight ring (Reduced Motion) | 0.5s, then disabled |

## 2. Contrast check (WCAG relative luminance, computed)

| Pair | Ratio | Target | Result |
|---|---|---|---|
| `status.text` on backing (opaque) | 17.3:1 | 4.5:1 | PASS |
| `status.text` on backing composited over a white tile (worst case, 85% alpha) | 11.6:1 | 4.5:1 | PASS |
| Buff ring vs backing | 11.9:1 | 3:1 non-text (WCAG 1.4.11) | PASS |
| Debuff ring vs backing | 3.6:1 | 3:1 non-text | PASS (thin margin; do not darken debuff further) |
| Buff ring vs debuff ring (grayscale) | 3.3:1 | "distinguishable" | PASS: light ring vs dark ring |

- **Deuteranopia / protanopia**: red/green hue collapses to olive/yellow, but the luminance gap (light mint vs dark red) survives; protanopia darkens red further, widening the gap. Values are computed, not simulated: verify once with Color Oracle or a Game View colorblind filter (CONCERN).
- **Shape is primary**: square = buff, chamfered (octagon) = debuff, plus row separation (debuffs row 1). Color and luminance are only reinforcement.

## 3. Frame construction (buildable without new art)

**Chosen placeholder: Editor-generated sprites.** UIFlowBuilder already creates pixel textures in code (`UIKit`); extend it to write six 64x64 PNGs into a generated folder (e.g. `Assets/UI/Generated/Status/`), import as Sprite, **Image.type = Simple**, scaled to slot size:

| Sprite | Shape | Content |
|---|---|---|
| `StatusSquare_Fill` / `StatusChamfer_Fill` | square / octagon, chamfer leg 12px of 64 (ratio 0.1875) | solid white (tinted by token) |
| `StatusSquare_Ring` / `StatusChamfer_Ring` | same outline | hollow ring, 4px thick at 64 |
| `StatusSquare_RingThick` / `StatusChamfer_RingThick` | same outline | hollow ring, 9px thick at 64 |

Why generated and Simple: one batch-friendly sprite per layer, no Mask/stencil cost, chamfer proportion identical at 44 and 24. Rings sit ON TOP of the icon, so the icon never paints over the frame. Fill sprites are reused for the radial overlay (Filled, Radial360, clockwise, origin Top), so the radial is clipped to the same shape.

**Zero-asset fallback (only if generated assets are refused)**: buff = `UIKit.White` frame image with the backing inset by the border width (underlay technique); debuff = square `Mask` (`showMaskGraphic` off) containing a 45-degree rotated square of side `(s - c) * sqrt(2)` (s = slot, c = chamfer leg; 48.1 for s 44, c 10). Costs stencil draws and breaks batching; not recommended. A plain rotated square (diamond) is NOT acceptable: it shrinks the icon area to 71%.

**Layer order per slot (back to front)**: Root (`CanvasGroup` for alpha/blink) > Backing (Fill) > Icon > Radial (Fill, Filled) > FallbackText (TMP) > Ring > RingThick (disabled) > Highlight (Ring, white, disabled). All `raycastTarget = false`.

## 4. Sizes and paddings

| Measure | Player (ref px, 1920x1080, match 0.5) | Enemy (canvas units, scale 0.01) |
|---|---|---|
| Slot | 44 x 44 | 24 x 24 |
| Ring (normal) | 3 (renders 2px at 720p, integer) | 1.5 |
| Ring (expiry thick) | 6 (renders 4px at 720p) | 3.4 |
| Chamfer leg | 8.25 | 4.5 |
| Icon (centered, preserveAspect) | 32 (6 inset) | 16 (4 inset) |
| Slot gap | 4 | 2 |
| Fallback / "+N" text | 16 bold, auto-size off | 9 bold (see OQ-2 legibility) |
| Strip offset | 8 below mana bar, left-aligned | 2 below enemy HP bar, centered |

Icon fit check: a 32px icon corner stays inside the thin chamfer ring; with the thick ring, the ring overlaps the icon's outermost corners. Acceptable because the ring draws on top and icon art keeps corners transparent (manifest rule).

## 5. Animation curves (Time.time, freezes on pause)

| Motion | Duration | Property | Curve |
|---|---|---|---|
| Appear | 0.15s | scale 0.6 -> 1, alpha 0 -> 1 | scale EaseOutBack (overshoot 1.2); alpha EaseOutQuad |
| Remove | 0.12s | alpha 1 -> 0 | EaseInQuad |
| Row slide | 0.10s | anchoredPosition.x | EaseOutCubic |
| Refresh pulse | 0.20s | scale 1 -> 1.15 (0.07s) -> 1 (0.13s) | EaseOutQuad up, EaseInOutQuad down; radial snaps to 0 at start |
| Expiry blink | loop while remaining <= 3s | CanvasGroup alpha 1.0 <-> 0.45 | cosine, 2 Hz: `a = 0.725 + 0.275 * cos(2pi * 2 * t)`; smooth, never a hard flash |
| Expiry ring | instant | RingThick on, Ring off | no tween |
| Reduced Motion | - | no scale/slide/blink | instant swaps; expiry = RingThick + alpha 0.7; refresh = Highlight ring 0.5s |

Curves live as `AnimationCurve` fields in the `StatusIconConfig` SO (spec Section 11), not hard-coded.

## 6. Asset manifest

| Asset | Placeholder (now) | Final art (later) |
|---|---|---|
| Status icon per `StatusType` (except None) | none: 2-letter fallback | 64x64 PNG, transparent corners (6px safe margin at 64 scale), white/light glyph readable on `#0D0D14`, no baked frame/background, Sprite, Point or Bilinear per art bible |
| Frame fill (square, chamfer) | Editor-generated 64x64, Simple | 64x64 PNG, 9-slice, borders 16px |
| Frame ring thin / thick (square, chamfer) | Editor-generated 64x64, Simple | 64x64 PNG 9-slice, borders 16px, ring 4 / 9px; may gain bevel/ornament if shape stays legible in grayscale |
| Highlight ring | reuses thin ring tinted white | same |
| Font | project TMP default (as UIFlowBuilder) | art bible HUD font, bold weight, Latin uppercase only needed |

Icon sprite source stays `AbilityDefinition` / status data `Icon` field via the DTO; no new data field required.
