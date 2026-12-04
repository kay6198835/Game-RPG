# Owner Approval — 2026-12-03

Report: production/daily/2026-12-03/02-gdpm-report.md · Reviewed: 2026-12-04 · Session: /daily-review

Owner answered the decision items and section-4 questions in chat, then approved every remaining item as
proposed ("approve all as proposed"). Q4 was answered later in the same review (A).

## Section 4 questions
| Q | Answer |
|---|---|
| Q1 `:78` dash branch | **B** — add `CanDash` there too (not the recommended A) |
| Q2 Stun producer | **B** — not applicable until a Stun ability exists (DEC-014) |
| Q3 per-time `StatusType` | **B** — allowed on per-time effects (DEC-015) |
| Q4 Friday scope | **A** (owner, later in the same review) — only the BUG-139 fix, the S25-03 remainder and the attended QA run; S25-05 / -06 / -08 / -12 / -13 to Sprint 26 |
| Q5 `StatModifier` mutability | **A** — tech debt until the demo (TD-055) |
| Q6 Hawk Eye sheets / Volley check | **A** — Sprint 26 |
| Q7 attended QA run | **B** — Friday, after the `:78` fix and the S25-03 remainder |
| Q8 night runner copy | **B** — merge the QA branch into the owner branch before each run (DEC-016; not the recommended A) |

## Decisions
| Item | Decision | Owner note | Applied as |
|---|---|---|---|
| A20261203-1 | approved | Confirm S2 | BUG-139 created; fix direction edited to option B (add `CanDash` at `:78`) |
| A20261203-2 | edited | Option B instead of A | DEC-008 R3 amended in `decision-log.md` |
| A20261203-3 | approved (B) | — | DEC-014 recorded, Decided; NOTE-20261204-2 archived |
| A20261203-4 | approved (B) | — | DEC-015 recorded, Decided; Dev change to Sprint 26 backlog |
| A20261203-5 | approved | Close | DEC-007 moved to Decided with the outcome |
| A20261203-6 | approved | — | BUG-086 → FIXED (STATIC), Fixed in `49c58e35` + `071a405f` |
| A20261203-7 | approved | — | BUG-122 → FIXED (STATIC), Fixed in `49c58e35` + `071a405f` |
| A20261203-8 | approved | — | BUG-065 HEAD state appended, stays Open |
| A20261203-9 | approved | — | BUG-096 → FIXED (STATIC), Fixed in `3cbb1ebb` |
| A20261203-10 | approved | — | NOTE-20261203-1 archived as Not a bug |
| A20261203-11 | approved | — | BUG-140 (S4) created; NOTE-20261203-2 archived |
| A20261203-12 | approved | Q5 = A | TD-055 added to `docs/tech-debt-register.md` + changelog |
| A20261203-13 | approved | — | NOTE-20261202-2 archived |
| A20261203-14 | approved | — | NOTE-20261203-6 updated: confirmed QA-tooling defect, stays open (QA backlog) |
| A20261203-15 | approved | — | `abilities-v2-system.md` catalogue replaced with the as-built kits; AB-K1 / AB-K2 / EC-23 / AC-46 retired |
| A20261203-16 | approved | — | `class-abilities-archer-mage.md` as-built banner, slot table, Dependencies rows |
| A20261203-17 | approved | DEC-015 = B | AB-E13 and the `RecoveryReductionPerTimeForDuration` row in `abilities-v2-system.md` |
| A20261203-18 | approved | Q1 = B, Q2 = B | `character-system.md` dash section and `EntityDeathState` edge case |
| A20261203-19 | approved | — | `.claude/rules/ai-code.md` death-state lines |
| A20261203-20 | approved | — | Dev task in the Sprint 26 backlog (daily plan log) |
| A20261203-21 | approved | — | `map-system.md` BUG-096 line, `item-system.md` D8 evidence; `ui-ux-flow.md` already marked `3cbb1ebb` (no change) |
| A20261203-22 | approved | — | For QA (next S3): WIP hold A20261201-7 ended; known issues listed in the item (AttackSpeed, player Defense / Evasion, `pierceCount` unread, no status UI / VFX, Mage placeholder VFX, Hawk Eye dir6 sprite, DEC-011 E-5) |
| A20261203-23 | approved | Q4 = A | Daily plan updated (verdict, burn, Thu statuses, Fri = BUG-139 / S25-03 remainder / attended run only, other Fri rows ✂️ → Sprint 26, log) |
| A20261203-24 | edited | Option B instead of A | DEC-016 recorded; pm-daily S3b skill edit left to the owner; NOTE-20261204-3 / -5 updated |
| A20261203-25 | approved | Q7 = B | Fri row in the daily plan |
| A20261203-26 | approved | — | For QA (next S3): the runner must never commit or reset the owner working tree (write an inbox note); NOTE-20261204-4 to the QA backlog |
| A20261203-27 | approved | — | For QA: `a9971cef` mappings ratified; map QA-STATIC-09 `New Recovery Effect Definition.asset: modifier 0 has value 0` as accepted (owner Q6 2026-12-02) |
| A20261201-22 | tracked | — | Folded into A20261203-15 (`(GDD)` cleanup listed); asset cleanup itself is Dev work |

## Applied changes
| File | Change | Commit |
|---|---|---|
| `production/decisions/decision-log.md` | DEC-007 closed, DEC-008 R3 amended, DEC-014 / 015 / 016 added | this commit |
| `production/qa/bugs/BUG-139.md`, `BUG-140.md` | new | this commit |
| `production/qa/bugs/BUG-086.md`, `BUG-122.md`, `BUG-096.md`, `BUG-065.md` | status / evidence | this commit |
| `production/qa/open-bugs.md` | regenerated (`bug-id.sh open`) | this commit |
| `production/qa/bug-inbox.md` | 5 notes archived (triaged 2026-12-04), 4 updated | this commit |
| `design/gdd/abilities-v2-system.md`, `class-abilities-archer-mage.md`, `character-system.md`, `map-system.md`, `item-system.md` + changelogs | GDD items | this commit |
| `docs/tech-debt-register.md` + changelog | TD-055 | this commit |
| `.claude/rules/ai-code.md` | death-state lines | this commit |
| `production/sprints/sprint-25-daily-plan.md` | plan item | this commit |

## Carried to next report
- None (Q4 answered later in the same review)
