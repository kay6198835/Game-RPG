# Hand-off Protocol (Design, Dev, QA, PM)

Adopted 2026-12-01 (owner decision). The pipeline that runs it: `.claude/docs/daily-pipeline-protocol.md`.

## Roles and what each owns

| Role | Played by | Owns (only this role edits) |
|---|---|---|
| Dev | Owner, programmer agents in interactive sessions | `Assets/Script/`, `Assets/SO/`, scenes, prefabs, `production/daily/personal-note.md` |
| GD/PM | `/pm-daily` S2 + S4 (`producer`, `game-designer`), applied through `/daily-review` | `design/gdd/`, `docs/`, `production/sprints/`, `production/decisions/`, bug files and bug status |
| QA | `/pm-daily` S3 (`qa-lead`), Friday-style runner, owner's Saturday playtest | `qa-automation/`, `Assets/QA/`, `production/qa/playtests/` |

A role never edits a file another role owns. It hands off a document instead.

## The five hand-offs

| # | From → To | Document | Gate |
|---|---|---|---|
| H1 | Dev → GD/PM | `personal-note.md` → `01-dev-report.md` | Owner confirmed the note in `/dev-daily` (otherwise `NOT CONFIRMED BY DEV`) |
| H2 | GD/PM → QA | `03-handoff-to-qa.md` | Every changed system listed with expected behaviour and test priority |
| H3 | QA → GD/PM | `04-qa-report.md` + inbox notes | Every claimed fix has a verification row (PASS / FAIL / NOT RUN + reason) |
| H4 | GD/PM → Owner | `02-gdpm-report.md` approval list | Every proposed change is an approval item with evidence |
| H5 | Owner → GD/PM | `05-owner-approval.md` | Only approved items are applied |

## Single write point

- Bug IDs, bug status, the decision log, GDD / doc edits, sprint plans and `open-bugs.md` change **only** in
  `/daily-review`, after the owner approves the item (`.claude/rules/bug-inbox.md`).
- `/pm-daily` stages write only their own report files, inbox notes and (QA) the QA domain.

## Design changes and rule changes

- A code change that contradicts a GDD is reported in `01` (Design deviations) and becomes a `gdd` approval
  item: either the GDD is updated (living document, `.claude/rules/design-docs.md`) or the code is flagged.
- A change under `.claude/rules/` is reported in `01` (Rule / process changes). S2 lists the code and docs the
  rule covers, and QA re-checks them when the rule is testable.

## Decisions

Every open question that needs the owner goes into `production/decisions/decision-log.md` as `DEC-NNN`
(through an approval item), not into scattered "Needs owner" notes. Default answer time is 7 days; older
than 14 days goes to the top of the daily report; older than 28 days must be decided, cut, or recorded as an
accepted risk.
