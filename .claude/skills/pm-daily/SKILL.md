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

## Stage completion rule (finish before next)

Adopted 2026-12-02 (owner decision). Cause: on 2026-12-02 the S1 and S3 subagents hit their turn limit, the
orchestrator told them to "stop and write the report", S3 never updated cases or `system-state.md`, and S4 ran
anyway — two half-finished stages instead of finished ones.

1. **One stage at a time, one task at a time.** A stage is done only when every task in its list is done and
   its output file exists. The next stage does not start before that. Inside a stage, tasks run in the listed
   order and each is finished before the next begins.
2. **A turn limit is not a failure.** When a subagent stops at its turn limit, the orchestrator sends it
   `continue — finish the remaining tasks: <list>` (SendMessage) and repeats until every task is done. Never
   tell it to skip, shorten or "write what you have". If the same task makes no progress across 3 resumes,
   treat it as a blocker (rule 3).
3. **Only a real blocker justifies `NOT RUN`**: missing input or access, Unity Editor open, a tool or script
   that fails, a git conflict. The output then names the blocked task and the blocker
   (`NOT RUN — <task>: <blocker>`), the stage status is `PARTIAL`, and later stages continue (protocol §4).
   Running out of turns, time or context is never a blocker.
4. **Small task lists.** Give each subagent at most about 4 tasks; split a bigger stage into sub-stages (S3a /
   S3b / S3c below). The orchestrator pre-digests large inputs (for example the FAIL list of a QA run grouped
   by system and case ID) so the subagent does not spend its turns reading raw files.
5. **Status is honest.** A stage is `OK` only when every task finished; the run-log row lists each stage's status.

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

## S3 — QA (three sub-stages, in order; each finished before the next)

QA reads **only** `03-handoff-to-qa.md` and `qa-automation/`. QA-domain edits are made in a worktree checked
out detached at `origin/qa/weekly-automation` (`D:/Fork/Game-RPG-qainbox`, sparse checkout must include
`/qa-automation/`), never in the owner folder.

**S3a — Prepare (subagent `qa-lead`)**
1. Update `qa-automation/knowledge/system-state.md` (current behaviour per system) from the hand-off.
2. Add or change cases and break-case charters for the hand-off items (QA domain only), so the run in S3b
   already covers them. Cases that test owner-accepted WIP (hand-off "known broken") become KNOWN, not deleted.
3. Commit (`test(qa): pm-daily S3a cases + system-state <work date>`) and push to `qa/weekly-automation`.

**S3b — Run (orchestrator)**
1. `qa-automation/scripts/run-weekly.ps1 -Project <QA worktree> -NoSprintMerge` (path: `production/plans/pm-daily-migration.md`
   Phase B.1; Saturday: add `-Deep ALL`), run in the background and wait for it. If the QA worktree path is not
   recorded yet, use the default project only when no Unity Editor process is running; otherwise
   `SKIPPED — Editor open`. A run that did not happen is reported as `NOT RUN`, never as 0 FAIL.
   `-NoSprintMerge`: the PM worktree holds uncommitted reports at this point; the QA branch is merged in Persist.
2. After the run, `git -C D:/Fork/Game-RPG status --porcelain` must match the state before the run. Tracked
   files the runner deleted under `Assets/QA/Scenes` (known runner defect, 2026-11-27 and 2026-12-02) are
   restored with `git -C D:/Fork/Game-RPG checkout HEAD -- <paths>` and listed in `04` and the run log.
3. Pre-digest the results for S3c: totals, and the new FAIL / flaky list grouped by system with case IDs.

**S3c — Analyse and report (subagent `qa-lead`)**
1. Group the new FAILs by root cause: owner-accepted WIP, test defect / stale baseline, real regression.
2. Verify each fix the hand-off lists (PASS / FAIL / NOT RUN + reason, case IDs); new failures → inbox notes
   (Source `qa-auto`).
3. Fix test defects and baselines found in step 1 (QA domain only), commit and push to `qa/weekly-automation`.
4. Write `04-qa-report.md` (template `qa-report.md`).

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
2. When S3b ran: merge the QA branch into the sprint branch from the PM worktree
   (`git -C D:/Fork/Game-RPG-pm merge --no-ff origin/qa/weekly-automation -m "Merge qa/weekly-automation into sprint-NN (pm-daily <work date>)"`,
   then push). A conflict → `merge --abort`, report it, leave the merge to the owner.
3. Append the run-log row with per-stage status.
4. Push notification: `Daily report <work date> ready — verdict <V>, <n> approval items, <m> overdue`.

## Output (chat, Vietnamese)
```
🌙 PM Daily — <work date> (run <today> 02:00)      mode: <weekday | Sat | Mon | +monthly>
S0 <OK/...> · S1 <...> · S2 <...> · S3 <...> · S4 <...>
📊 Verdict: <V> — <reason>                         evidence: <tier>
🐞 Fixes claimed <n> · QA verified <n> (PASS / FAIL / NOT RUN) · new notes <n>

⚠️ Needs your decision (<n>, overdue <m>):
| ID | Question / proposed action (one line) | Options | Recommended |
|---|---|---|---|
<one row per item that needs the owner, see the rules below>
Other approval items: <type> <n> · <type> <n> · …   (approve in /daily-review)

📄 production/daily/<date>/02-gdpm-report.md → approve with /daily-review
```

Rules for the "Needs your decision" table (owner decision 2026-12-02: the owner must be able to decide from the
chat report alone, without opening the file):
- Always list in full: every `decision` item, every section-4 question, every `bug-new` with severity S1 / S2,
  and every item carried more than 7 days. Overdue items (> 14 days, > 28 days) first.
- Each row says **what is being decided** in plain words, the options, and the recommendation. Never only an ID
  (wrong: "DEC-001 overdue 54 days"; right: "DEC-001 — must a FIXED bug pass QA / playtest before Closed? —
  A yes · B no Closed · C later — recommend A").
- Every other approval item is counted by type on the "Other approval items" line.
- The table may make the output longer than 20 lines; completeness wins over length.

## Do not
- Do not apply any approval item. Do not allocate bug IDs. Do not edit `.claude/`, `CLAUDE.md`, code or assets.
- Do not report a stage as OK when it did not run or did not finish every task.
- Do not name an item that needs the owner by its ID alone in the chat output — state the question, options and
  recommendation (Output rules).
- Do not start the next stage while the current one has unfinished tasks; do not tell a subagent at its turn
  limit to skip or shorten work — resume it (Stage completion rule).

## Next step
The owner runs `/daily-review` in the morning to approve, reject, edit or carry the approval list. After a
`--dry-run`, nothing is applied: compare the draft with the old routine output instead.
