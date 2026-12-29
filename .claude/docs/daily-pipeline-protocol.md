# Daily Pipeline Protocol (Dev → GD/PM → Owner)

> **2026-12-29 (owner decision):** the QA stage was removed together with the QA automation. The pipeline is now
> S0–S2; the former S4 (final report) is part of S2. File numbers `03` and `04` are retired, so `05` keeps its name.

Adopted 2026-12-01 (owner decision, approved in full). Replaces the separate scheduled routines
`pm-daily-standup`, `pm-weekly-wrapup`, `pm-weekly-doc-truth`, `pm-weekly-kickoff`,
`pm-monthly-module-audit` and `qa-weekly-automation` with **one** scheduled task, `pm-daily`, at 02:00.
Rollout steps: `production/plans/pm-daily-migration.md`. Role and write-ownership rules:
`.claude/rules/handoff-protocol.md`.

`.claude/docs/pm-routine-protocol.md` still governs **how** a routine works (PM worktree, command form,
`.md`-only writes, evidence tiers, run log). This file governs **what** the daily pipeline does.

## 1. The three skills

| Skill | When | Who drives | Writes |
|---|---|---|---|
| `/dev-daily` | Owner's evening, after work (Mon–Fri, or any day the owner worked) | Owner, interactive | `production/daily/personal-note.md` (overwritten), commit + push |
| `/pm-daily` | 02:00 every day, scheduled task `pm-daily` (`--auto`) | Unattended | `production/daily/<date>/01`, `02`, bug-inbox notes, run log |
| `/daily-review` | Owner's morning, or whenever the owner reads the report | Owner, interactive | The **only** write point for bug IDs, bug status, decision log, docs, sprint plan / tracker, `05-owner-approval.md` |

## 2. Flow

```
Evening        /dev-daily ──► personal-note.md (owner confirmed)
02:00          /pm-daily
                 S0 Preflight  (duplicate guard, fetch, sync owner commits, compile, Editor.log)
                 S1 Dev        personal note + git → 01-dev-report.md
                 S2 GD/PM      01 → 02-gdpm-report.md + approval list + push notification
Morning        /daily-review ──► owner approves A1…An ──► apply ──► 05-owner-approval.md
```

**S1–S2 are analysis only.** They never edit game code, assets, GDDs, ADRs, `docs/`, bug files, bug status,
the decision log or sprint plans. Every proposed change becomes a numbered **approval item** in
`02-gdpm-report.md` and is applied only by `/daily-review` after the owner approves it.

## 3. Which note is processed

At 02:00 the calendar date has already moved on, so the pipeline never selects work by "today".

- The **work date** is the `Date:` field in the header of `production/daily/personal-note.md`.
- The pipeline processes the note when its work date is later than the last work date with an `OK` or
  `PARTIAL` `pm-daily` row in `production/session-state/routine-log.md`.
- No unprocessed note, but commits exist since the last processed run → run S1 from git only and mark
  `01-dev-report.md` **`NOT CONFIRMED BY DEV`** on its first line. The work date is then the date of the
  newest of those commits.
- No unprocessed note and no new commits → S1–S2 `SKIPPED — no new work`; the scheduled extras (§5) still run.
- Catch-up: if a previous night failed, process every unprocessed work date oldest first, one folder each.

## 4. Stage contracts

Each stage runs as its own subagent with a role agent, and reads **only** its listed inputs. Stages run one at a time:
a stage starts only when the previous one has finished **every** task in its list (finish before next,
owner decision 2026-12-02). A subagent that stops at its turn limit is resumed until its tasks are done; running
out of turns, time or context is never a reason to skip or shorten a task. Only a real blocker (missing input
or access, Editor open, a failing tool or script, a git conflict) lets a stage stop early: it then writes its
file anyway with `STATUS: NOT RUN — <task>: <blocker>` (stage status `PARTIAL`), and the later stages continue.
Details: `.claude/skills/pm-daily/SKILL.md` "Stage completion rule".

| Stage | Agent | Inputs | Output |
|---|---|---|---|
| S0 Preflight | (orchestrator) | git, `routine-log.md`, `.claude/scripts/compile-check.sh`, `editor-log.sh` | Preflight block at the top of `01-dev-report.md` |
| S1 Dev | `lead-programmer` | `personal-note.md`, commits + diffs for the work date, S0 block | `01-dev-report.md` (template `daily/dev-report.md`) |
| S2 GD/PM | `producer` + `game-designer` (design alignment section) | `01-dev-report.md`, sprint plan + daily plan, `design/gdd/`, `systems-index.md`, `production/qa/open-bugs.md`, `bug-inbox.md`, newest `production/qa/playtests/` sheet, `production/decisions/decision-log.md`, previous `02-gdpm-report.md` (carried approval items) | `02-gdpm-report.md` (verdict, playtest checks, approval list), routine-log row, push notification |

Templates live in `.claude/docs/templates/daily/`.

## 5. Day-of-week modes (one scheduled task, 02:00 daily)

| Fires at | Mode |
|---|---|
| Tue–Sat 02:00 | Daily pipeline S0–S2 for the unprocessed work date(s) |
| Sat 02:00 (extra) | `fix-survival.sh 30`, full `doc-claims.sh` sweep (report only, findings become approval items), Saturday playtest sheet (`playtest-sheet.sh saturday`), weekly retro draft in `02` |
| Sun 02:00 | `SKIPPED — Sunday` unless an unprocessed personal note exists |
| Mon 02:00 | Week mode: read Saturday's playtest sheet, close the sprint (velocity, carry-over), draft the next sprint plan + daily plan as approval items, create the `sprint-NN` branch only after approval in `/daily-review`. Run the daily pipeline as well if a weekend note exists |
| 1st of month (extra) | `/module-quality-audit` in report-only mode; findings become approval items |

Weekly-only checks that used to live in `/weekly-wrapup` (code review of the week's `.cs`, inbox triage) now run
**daily** on the work date's changes.

## 6. Approval items

Every change S2 wants made is one row in the **Approval list** of `02-gdpm-report.md`:

| ID | Type | Proposed action | Evidence | Default if not approved |
|---|---|---|---|---|
| `A<date>-<n>` | `bug-new` · `bug-status` · `decision` · `doc` · `gdd` · `plan` · `rule` · `other` | one concrete action | file:line / note / playtest row | carry |

- Items not decided in `/daily-review` are carried to the next report with their age in days.
- An item carried more than 7 days goes to the top of the executive summary.

## 7. Notifications

S2 ends with a push notification: `Daily report <work date> ready — verdict <V>, <n> approval items,
<m> overdue decisions`. If the run fails before S2 finishes, the routine-log row says so and the next run reports it first.

## 8. Run log

One row per run in `production/session-state/routine-log.md`, routine name `pm-daily`, with the work date(s)
processed and each stage's status (`S0 OK · S1 OK · S2 PARTIAL — <blocker>`).

## 9. Language

Stored files are English only (`.claude/rules/language-reporting.md`), including the personal note: the owner
speaks Vietnamese in `/dev-daily`, the skill writes the note in English and shows a Vietnamese summary in chat.
