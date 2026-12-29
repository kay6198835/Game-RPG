# Changelog — `ui-ux-flow.md`

Change log for [`docs/ui/ui-ux-flow.md`](../ui-ux-flow.md). The document itself is the **current official version**;
this file records **when** it changed, **what** changed (**from → to**) and **why**. Newest first.

Built 2026-10-05 from `git log --follow` and the per-document trail in `docs/CHANGELOG-DOCS.md`.
Where neither source states a reason, the entry says so instead of guessing. From 2026-10-05 on,
append entries by hand (template in `docs/systems/README.md`).

## 2026-12-29 — Ability slots are player-only
- **Commit:** `b12f9f78`, `a3b405e0` (PR kay6198835/Game-RPG#86, merged into `origin/feature/boss-lich` as `0e751310`)
- **From → To:** `AbilityHolderBase.AbilityCooldownStarted` → `AbilityHolder.AbilityCooldownStarted` (two places); the hotbar's boxes come from `HotbarSlots`, no longer from every `AbilitySlot` value.

## 2026-12-02 — daily-review A20261201-8: Stats panel has no C key
- Moved note, Hotkeys bullet and Stats panel bullet: "opened by C or the HUD [C] button" → opens only when the player interacts with a bonfire (`BonfireController` → `UIEvents.RequestStats()`); no C key, no HUD button in the design (owner, 2026-12-02). No Mermaid change.

## 2026-11-19 — Player death and boss death end-of-run flows
- **Commits:** `49c58e35` "fix death flow" (death event once); uncommitted `UIEvents.RequestReturnToMainMenu()` on `feature/fix-bug-sprint-23`
- **Changed:** banner, scene flow diagram, section 4 `UIEvents` row, 6.2 diagram, new 6.4 and 6.5, section 8 table and binding line, closing note of section 9
- **From → To:** `ON_PLAYER_DEATH` "every frame" → once from `PlayerDeathState.AnimationOnAction`; no boss-end flow → boss death → interact → `UIEvents.RequestReturnToMainMenu()` → main menu; `UIEvents` row listed five calls → all current calls
- **Why:** owner request to document the player-death UI flow before adding death UI, and to add a single call for the boss-room exit interaction (owner implements the interactable)

## 2026-10-10 — Scene path; ConfirnPanel noted (doc-sync --auto)
- **Commits:** `221d54be` "logic open door at start room", merged into `sprint-18` by `42a81260` "update flow" (`c6cbc57a`)
- **Changed:** banner, build-index table
- **From → To:** `Main/Test/LoadRandomMap` → `Main/LoadRandomMap`; banner notes the new `ConfirnPanel`.
- **Why:** the scene was moved and the panel was added in code.
- **⚠️ Out of date against code (found by doc-sync, not yet fixed):** sections 6-8 do not describe `ConfirnPanel` / `UIEvents.OnOpenConfirmPanel` — the panel has an open defect (BUG-102) and its labels are swapped, so a description now would document a bug.

## 2026-10-05 — Mock removal
- **Changed:** banner, scene flow, section 3 (flags → configuration), 6.2, 6.3, section 7 (removed), section 8 table, findings 6 and 8, "Working on it", file map
- **From → To:** five flags with a mock path → `skipLogin` + timings only; `GameplayMock` harness documented → removed; real-vs-mock table → what is wired today; finding 8 (stale provider after rebuild) → resolved; `WorldHealthBar` / `DamageNumber` kept but now have no caller (finding 6 still open)
- **Why:** owner request to remove mock and test-only flows before building the UI/UX on the real game
- **Bugs:** none

## 2026-10-05 — Game-completion phase (merged into the doc-sync layout)
- **Commit:** `cb0de496` (content); merge of `7d1b5c79` (change-log link)
- **Changed:** scope banner, flags, scenes, real-vs-mock table, findings
- **From → To:** flags default to mock → real game (only `skipLogin` on); character creation → removed; `StartScene` / `UISample` / pre-2026 UI assets → deleted; findings 1, 2, 5, 7 in section 9 → resolved. Merge conflict at the banner resolved by keeping the change-log link above `cb0de496`'s scope text and dropping the older `HEAD ae8be5e` scope line
- **Why:** "the UIFlow menu now starts the real dungeon and the HUD shows live player data" (commit message)
- **Bugs:** none

## 2026-10-05 — docs(ui): add end-to-end UI/UX flow reference for UIFlow
- **Commit:** `f8f180d0` (+372 / −0 lines)
- **Why:** Doc sync against HEAD `93ba6d8e` (38 commits, sprints 16-17) + per-system layout (`docs/CHANGELOG-DOCS.md`)
- **Changed:** 5 ADRs + 2 architecture notes, 2 diagrams, `ui-ux-flow.md`, `skill-reference.md`,
