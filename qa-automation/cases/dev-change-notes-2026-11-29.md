# Dev change notes for QA automation — 2026-11-29

**From:** owner (dev), via an interactive session on `sprint-25`.
**To:** the Friday QA automation task and whoever maintains `Assets/QA/` and `qa-automation/`.
**Why:** (1) QA-PLY-06 (dash, BUG-130) looks like it now fails for a test-side reason, not a game-side one.
(2) The owner changed the dash direction (local, uncommitted). (3) The owner proposes a dash-spam case.
**QA decides** whether and how to act on each item; nothing here is a required change.

Evidence tier: STATIC (read from code at `sprint-24` / `sprint-25` `9f90b230` plus the owner's uncommitted
`PlayerDashState.cs`). Nothing below was run in Unity.
Bug status is still changed only by the Saturday triage; this file does not close any bug.

## 1. QA-PLY-06 — probable test-side defect (please confirm)

Run `20261127-0228` reports only `dash moved the player only 0`; the `stuck in PlayerDashState for 4s` line is
gone since `b0cfe539` (Dash state + `IsDash` in the Paladin / Archer / Mage controllers). The soft lock looks
fixed; the remaining FAIL looks like a measurement-timing issue in `CaseDash()`
(`Assets/QA/Runtime/Suites/QAPlayerFlowSuite.cs:268-298`):

| Time after Space | Game (Paladin dash clip `Paladin_Dash_dir0.anim`) | Test |
|---|---|---|
| 0.0 s | enters `PlayerDashState` | `KeyDown(Space)`, `WatchFor(0.3)` |
| 0.1 s | `AnimationOnAction` — velocity set | still in the first `WatchFor` (entry check only) |
| 0.267 s | `AnimationOffAction` — velocity 0 | — |
| 0.3 s | — | `KeyUp`, second `WatchFor(0.3)` |
| 0.4 s | `AnimationEnd` — leaves to Idle / Move | — |
| 0.6 s | already Idle | distance loop starts, but runs only `while (CurrentState is PlayerDashState)` → 0 iterations → `farthest = 0` |

`QASuite.WatchFor()` (`QASuite.cs:59-69`) always waits the full duration, so the distance loop starts 0.6 s
after the press, after a 0.4 s dash has ended. The `towardAim >= farthest * 0.7` check passes only because
both are 0.

Second, smaller point: the case aims and presses Space with no movement key held. At `9f90b230`,
`PlayerDashState.AnimationOnAction()` dashes along `inputHandler.MoveVector`, which is zero when no movement key
is held. See §2 — the owner's local change makes a standing dash follow the aim, which matches what the case
expects.

Suggested direction (QA's call): sample position every frame from the Space press (inside the two watch
windows), and check `known-issues.json` → `^QA-PLY-06\.` (BUG-130) once the case is corrected.

## 2. Owner change — dash direction (local, not committed yet)

`Assets/Script/Character/Player/States/PlayerDashState.cs` (owner folder, uncommitted at the time of writing):

- `Enter()` stores the direction once: movement keys held → `MoveVector` / `DirectionKeyboard`; no movement key →
  `DirectionMouseVector` / `AimDirectionIndex` (dash toward the aim).
- `AnimationOnAction()` dashes along that stored vector.

Expected once committed: a standing dash moves toward the aim point (QA-PLY-06 step 3 becomes meaningful); a
moving dash still follows the movement keys. Possible extra case: dash while holding a movement key opposite to
the aim → moves along the keys, not the aim.

## 3. Proposed new case — dash spam (QA decides ID, priority, thresholds)

Owner request: check that pressing Space repeatedly, including mid-dash, keeps dash stable.
Suggested ID `QA-PLY-07.<Class>`, P1, registered after QA-PLY-06.

**Steps (suggestion):** class picked, idle, aim 3 units right; 8 Space taps about 0.08 s apart (hold 2 frames,
release 3), so several land mid-dash; sample every frame during the taps and up to 4 s after.

| # | Check (suggestion) | Catches |
|---|---|---|
| 1 | Player moved ≥ 0.3 | spam cancels the dash entirely |
| 2 | Peak `Rigidbody2D` speed ≤ 2 × MoveSpeed (+10 %) | dash velocity stacking |
| 3 | Back to Idle / Move within 4 s | soft lock under spam |
| 4 | Player hurtbox `BoxCollider2D` enabled afterwards | permanent invulnerability (see §4 item 3) |
| 5 | Velocity ≈ 0 afterwards | sliding |
| 6 | No `LogType.Exception` during the case | NRE from re-entry (see §4 items 1, 4) |
| 7 | Hold D 0.3 s afterwards → player moves right | control lost after spam |
| — | Observe: dash entries per 8 taps, farthest distance | compare with a single dash |

Expected from code reading (not run): a tap that lands mid-dash makes `PlayerDashState` re-enter itself
(item 1 in §4); `Exit()` calls `ExitDash()` (velocity 0) and the clip does not restart, so
`AnimationOnAction` does not fire again — the dash is likely **cut short** rather than locked. Checks 1 / 3
may still pass; the Observe line would show a shorter distance than a single dash.

A draft implementation exists in the owner's session (not committed); QA may write its own.

## 4. Latent dash issues — still in code at `9f90b230` (from BUG-130, triage 2026-11-21)

Report each as REPRODUCED / NOT REPRODUCED / CANNOT TEST if a case touches it. Do not fix game code.

1. `PlayerDashState` does not override `LogicUpdate()`; the inherited `PlayerBasicState.LogicUpdate()` checks
   `IsDash` first (`PlayerBasicState.cs:31`) and calls `ChangeState(player.DashState)` on itself every frame
   while `IsDash` is true (`DASH_DURATION` 0.1 s, `PlayerInputHandle.cs:308-316`).
2. `IsDash` is checked before `IsDeath` (`PlayerBasicState.cs:31` vs `:37`): Space while dying enters Dash first.
3. The hurtbox is re-enabled only in `AnimationOffAction()`; `Exit()` does not call `InvicisibleHurtbox(false)`.
4. `negativeReceiver.InvicisibleHurtbox(...)` has no null check (`PlayerDashState.cs:22,27`).
