---
name: pm-daily
description: "02:00 daily pipeline (scheduled task pm-daily, --auto). Reads the owner's confirmed personal note and the day's commits, then runs four hand-off stages as role subagents: Dev report (S1), GD/PM analysis + hand-off to QA (S2), QA knowledge update + cases + test run + QA report (S3), GD/PM final report with an approval list (S4). Analysis only: proposes changes, never applies them. Day-of-week extras: Saturday deep QA + weekly checks, Monday sprint close/open draft, 1st of month module audit. Replaces daily-standup, weekly-wrapup, doc-sync --auto, weekly-kickoff, module-quality-audit and qa-weekly-automation as scheduled routines."
argument-hint: "[work date YYYY-MM-DD, blank = auto-detect] [--auto] [--dry-run]"
user-invocable: true
allowed-tools: Read, Glob, Grep, Bash, Write, Edit, Agent
---

# PM Daily (02:00 pipeline)

> **Protocols**: `.claude/docs/daily-pipeline-protocol.md` (what), `.claude/docs/pm-routine-protocol.md`
> (how: PM worktree `D:/Fork/Game-RPG-pm`, one command per Bash call, `.md`-only writes, evidence tiers,
> run log), `.claude/rules/handoff-protocol.md` (roles), `.claude/rules/bug-inbox.md` (notes, never IDs).
> `--auto` = never ask a question. `--dry-run` = write the reports under the scratch folder named in the
> digest instead of `production/daily/`, commit nothing (used during the shadow rollout).

**Analysis only.** No stage edits game code, assets, GDDs, `docs/`, bug files, bug status, the decision log,
sprint plans or `.claude/`. Every wanted change is an approval item in `02-gdpm-report.md`.

## S0 — Preflight (orchestrator)

1. **Duplicate guard**: if `production/session-state/routine-log.md` already has a `pm-daily` row dated
   today with status `OK` or `PARTIAL`, append a `SKIPPED — duplicate firing` row and stop.
2. Fetch and prepare the PM worktree (protocol §2). Sync the owner's committed branch into `sprint-NN`
   exactly as the former `/daily-standup` step S did (`.claude/skills/daily-standup/SKILL.md`, step S).
3. Select work date(s) per daily-pipeline-protocol §3. Read `production/daily/personal-note.md` at the synced
   HEAD. Create `production/daily/<work date>/` for each unprocessed date (oldest first; run S1–S4 per date).
4. `bash .claude/scripts/compile-check.sh` and `bash .claude/scripts/editor-log.sh`; record the results.
5. Decide the day mode (protocol §5): weekday, Saturday extras, Monday week mode, 1st-of-month audit.

## S1 — Dev report (subagent `lead-programmer`)

Prompt the agent with: the personal note path, the commit range for the work date, the S0 results, the
template `.claude/docs/templates/daily/dev-report.md`, and the output path `01-dev-report.md`. It must:
- Map every commit to a note item; flag commits the note does not explain.
- Review the changed `.cs` against `.claude/rules/` (state machine, null safety, hot-path allocation,
  damage chain, R3.5 renamed keys, R3.6 `?.Invoke()`); each finding → an inbox note (Source `standup`)
  per `.claude/rules/bug-inbox.md`, listed in section 12.
- If no confirmed note exists for the date: first line `NOT CONFIRMED BY DEV`, sections from git only.

## S2 — GD/PM analysis (subagent `producer`, design section by `game-designer`)

Inputs and outputs per protocol §4. The agent writes `02-gdpm-report.md` (template `gdpm-report.md`,
`Stage: DRAFT`) and `03-handoff-to-qa.md` (template `handoff-to-qa.md`). It must:
- Classify the day's work: bugs fixed, features, design deviations, rule/process changes, doc debt.
- Build the affected-systems table from GDD `Dependencies` sections and `qa-automation/config/impact-map.json`.
- Turn every unclear point into a section-4 question and every wanted change into an approval item.
- Carry every undecided approval item from the previous `02-gdpm-report.md` (keep ID, add age).
- Age every open `DEC-NNN`; open inbox notes marked "Needs owner" without a DEC → `decision` approval item.
- Triage open inbox notes older than one day (re-read the cited code at HEAD): propose **Confirmed**
  (`bug-new` item), **Resolved** (cite commit), **Duplicate**, **Not a bug**, or **Needs owner**
  (`decision` item). No ID is allocated here.
- Compute sprint progress from the daily plan, including off-plan work as scope creep.

## S3 — QA (subagent `qa-lead`)

Reads **only** `03-handoff-to-qa.md` and `qa-automation/`. It must:
1. Update `qa-automation/knowledge/system-state.md` (current behaviour per system) from the hand-off.
2. Add or change cases and break-case charters for the hand-off items (QA domain only).
3. Run `qa-automation/scripts/run-weekly.ps1 -Project <QA worktree>` (path: `production/plans/pm-daily-migration.md`
   Phase B.1; Saturday: add `-Deep ALL`). If the QA worktree path is not recorded yet, use the default project only when no Unity Editor process is
   running; otherwise `SKIPPED — Editor open`. A run that did not happen is reported as `NOT RUN`, never as 0 FAIL.
4. Verify each fix the hand-off lists; new failures → inbox notes (Source `qa-auto`).
5. Write `04-qa-report.md` (template `qa-report.md`). QA commits its own files on `qa/weekly-automation`
   as the runner already does.

## S4 — GD/PM final (subagent `producer`)

Merge `04-qa-report.md` into `02-gdpm-report.md` (section 13, verdict, approval list), set `Stage: FINAL`.
The verdict is capped at `CONCERNS` when S3 did not run, and on Monday when no playtest sheet was filled
last Saturday.

## Day-of-week extras (inside S2–S4, still analysis only)

- **Saturday**: `bash .claude/scripts/fix-survival.sh 30`, `bash .claude/scripts/bug-id.sh audit`,
  `bash .claude/scripts/doc-claims.sh` summary → approval items; `bash .claude/scripts/playtest-sheet.sh saturday`
  (the sheet itself is routine output); weekly retro draft at the end of `02`.
- **Weekdays**: `bash .claude/scripts/fix-survival.sh 7`.
- **Monday**: read the newest playtest sheet; close the sprint (velocity = estimate-days done / 4, carry-over);
  draft `sprint-NN.md` + daily plan content inside `02` as `plan` approval items, following the rules of the
  former `/weekly-kickoff` (capacity 4 d, carry-over first, playtest guard). Branch creation happens in
  `/daily-review` after approval.
- **1st of month**: run `/module-quality-audit` logic read-only; findings → approval items.

## Persist and notify

1. Commit `production/daily/<date>/*.md`, inbox notes and the playtest sheet as routine output
   (`chore(pm-daily): daily pipeline <work date>`) per protocol §3.
2. Append the run-log row with per-stage status.
3. Push notification: `Daily report <work date> ready — verdict <V>, <n> approval items, <m> overdue`.

## Output (chat, Vietnamese, under ~20 lines)
```
🌙 PM Daily — <work date> (run <today> 02:00)      mode: <weekday | Sat | Mon | +monthly>
S0 <OK/...> · S1 <...> · S2 <...> · S3 <...> · S4 <...>
📊 Verdict: <V> — <reason>                         evidence: <tier>
🐞 Fixes claimed <n> · QA verified <n> · new notes <n>
❓ Questions for owner: <n> · ✅ Approval items: <n> (overdue <n>)
📄 production/daily/<date>/02-gdpm-report.md
```

## Do not
- Do not apply any approval item. Do not allocate bug IDs. Do not edit `.claude/`, `CLAUDE.md`, code or assets.
- Do not report a stage as OK when it did not run.

## Next step
The owner runs `/daily-review` in the morning to approve, reject, edit or carry the approval list. After a
`--dry-run`, nothing is applied: compare the draft with the old routine output instead.
