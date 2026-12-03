# Weekly change impact

- Range: `41af2f9a79` (`41af2f9a79`) .. `origin/sprint-25` (`dc6721f9ee`)
- 3 commits (+2 merge commits), 15 files changed
- Systems that get a deep (P2) run this week: **none**
- The test results for these systems are in `report.md` next to this file (section "Changed this week").

## 1. What landed

| Commit | Date | Author | Subject | Files |
|---|---|---|---|---|
| `8f00eca8` | 2026-12-03 | Kay | chore(pm-daily): dash re-run results 2026-12-02 (Paladin/Archer PASS, Mage FAIL) | 2 |
| `95209f05` | 2026-12-03 | Kay | test(qa): weekly automation run 20261203-1038 on origin/sprint-25 - FAIL | 12 |
| `d0e5d086` | 2026-12-03 | Kay | test(qa): CaseDash samples from the Space press (A9) | 1 |

## 2. Systems touched

| System | Files | Examples |
|---|---|---|
| DOCS | 2 | `production/daily/2026-12-02/02-gdpm-report.md`<br>`production/daily/2026-12-02/04-qa-report.md` |
| QA | 13 | `Assets/QA/Runtime/Suites/QAPlayerFlowSuite.cs`<br>`qa-automation/reports/20261203-1038/change-impact.json`<br>`qa-automation/reports/20261203-1038/report.md`<br>`qa-automation/reports/20261203-1038/results.json`<br>... +9 |

## 3. Interaction risks (re-checked by the deep run)

None matched.

## 4. New and deleted

**New runtime scripts (0)** - a script not named in `qa-automation/cases/case-catalog.md` is marked *no case yet*:

- none

**New assets (0)**:

- none

**Deleted (0)**:

- none

## 5. Suggested new cases

Filled in by the Friday Claude task (part C). Until then: one case per *no case yet* script above, AUTO when
the result is a number, state or event, MANUAL when it needs eyes (animation, VFX, layout, feel).
