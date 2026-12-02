# Weekly change impact

- Range: `e169724c80` (`e169724c80`) .. `origin/sprint-25` (`c6a8addcc3`)
- 4 commits (+2 merge commits), 20 files changed
- Systems that get a deep (P2) run this week: **none**
- The test results for these systems are in `report.md` next to this file (section "Changed this week").

## 1. What landed

| Commit | Date | Author | Subject | Files |
|---|---|---|---|---|
| `beee8dbf` | 2026-12-02 | Kay | Revert "chore(pm-daily): daily pipeline 2026-12-01" | 6 |
| `35d91fb1` | 2026-12-02 | Kay | docs(process): pm-daily finish-before-next rule, split S3 into prepare/run/report | 2 |
| `116d4d38` | 2026-12-02 | Kay | chore(pm-daily): daily pipeline 2026-12-01 | 6 |
| `38724ba8` | 2026-12-02 | Kay | test(qa): weekly automation run 20261202-0855 on origin/sprint-25 - FAIL | 12 |

## 2. Systems touched

| System | Files | Examples |
|---|---|---|
| DOCS | 8 | `.claude/docs/daily-pipeline-protocol.md`<br>`.claude/skills/pm-daily/SKILL.md`<br>`production/daily/2026-12-01/01-dev-report.md`<br>`production/daily/2026-12-01/02-gdpm-report.md`<br>... +4 |
| QA | 12 | `qa-automation/reports/20261202-0855/change-impact.json`<br>`qa-automation/reports/20261202-0855/report.md`<br>`qa-automation/reports/20261202-0855/results.json`<br>`qa-automation/reports/20261202-0855/run.log`<br>... +8 |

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
