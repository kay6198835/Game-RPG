# Weekly change impact

- Range: `ddd92501b1` (`ddd92501b1`) .. `origin/sprint-25` (`41af2f9a79`)
- 6 commits (+4 merge commits), 32 files changed
- Systems that get a deep (P2) run this week: **none**
- The test results for these systems are in `report.md` next to this file (section "Changed this week").

## 1. What landed

| Commit | Date | Author | Subject | Files |
|---|---|---|---|---|
| `41af2f9a` | 2026-12-03 | Kay | chore(pm-daily): correct dash QA result 2026-12-02 (test defect) | 2 |
| `31f8dc95` | 2026-12-03 | Kay | docs(daily-review): Q2 answer, A20261202-6 rejected, DEC-009 Buff room fix | 2 |
| `3b3b8625` | 2026-12-03 | Kay | docs(daily-review): apply approvals 2026-12-02 (decisions) | 2 |
| `46c8fcfe` | 2026-12-03 | Kay | chore(qa): remove legacy player-flow probe tool | 15 |
| `9a884b0b` | 2026-12-03 | Kay | chore(pm-daily): QA re-run addendum 2026-12-02 | 3 |
| `de283e8d` | 2026-12-03 | Kay | test(qa): weekly automation run 20261203-0907 on origin/sprint-25 - FAIL | 12 |

## 2. Systems touched

| System | Files | Examples |
|---|---|---|
| DOCS | 5 | `production/daily/2026-12-02/02-gdpm-report.md`<br>`production/daily/2026-12-02/04-qa-report.md`<br>`production/daily/2026-12-02/05-owner-approval.md`<br>`production/decisions/decision-log.md`<br>... +1 |
| QA | 27 | `Assets/QA/Scenes/Test.meta`<br>`Assets/QA/Scenes/Test/QAPlayerFlow.unity`<br>`Assets/QA/Scenes/Test/QAPlayerFlow.unity.meta`<br>`Assets/Script/FastTest/QAProbe.meta`<br>... +23 |

## 3. Interaction risks (re-checked by the deep run)

None matched.

## 4. New and deleted

**New runtime scripts (0)** - a script not named in `qa-automation/cases/case-catalog.md` is marked *no case yet*:

- none

**New assets (0)**:

- none

**Deleted (6)**:

- `Assets/QA/Scenes/Test/QAPlayerFlow.unity`
- `Assets/Script/FastTest/QAProbe/Editor/GameRPG.QAProbe.Editor.asmdef`
- `Assets/Script/FastTest/QAProbe/Editor/QAPlayerFlowRunner.cs`
- `Assets/Script/FastTest/QAProbe/QAInputDriver.cs`
- `Assets/Script/FastTest/QAProbe/QAPlayerFlowProbe.cs`
- `Assets/Script/FastTest/QAProbe/QAProbeTarget.cs`

## 5. Suggested new cases

Filled in by the Friday Claude task (part C). Until then: one case per *no case yet* script above, AUTO when
the result is a number, state or event, MANUAL when it needs eyes (animation, VFX, layout, feel).
