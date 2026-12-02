---
name: daily-review
description: "Owner's morning review of the /pm-daily report (Owner → GD/PM). Walks the approval list item by item (approve / reject / edit / carry), then applies only approved items: bug IDs and bug status, decision log, GDD and doc edits, sprint plan and tracker, sprint branch on Monday, QA known issues. The single write point of the daily pipeline. Records production/daily/<date>/05-owner-approval.md."
argument-hint: "[work date YYYY-MM-DD, blank = newest unreviewed report]"
user-invocable: true
allowed-tools: Read, Glob, Grep, Bash, Write, Edit, AskUserQuestion
---

# Daily Review (owner approval and apply)

Protocols: `.claude/docs/daily-pipeline-protocol.md` §6, `.claude/rules/handoff-protocol.md` (H5),
`.claude/rules/bug-inbox.md` (this skill is the only bug-ID allocation point).

## Step 1 — Load
- Newest `production/daily/<date>/02-gdpm-report.md` without a `05-owner-approval.md` beside it (or the
  date given). If several are unreviewed, review oldest first.
- `git fetch` and work on the current sprint branch state; if the owner folder has uncommitted changes in
  files this review would touch, stop and ask.

## Step 2 — Present (chat, Vietnamese)
Executive summary, verdict, QA results, section-4 questions, then the approval list grouped by type, overdue
items first.

## Step 3 — Decide
Answer the section-4 questions with the owner first (their answers may change items). Then, with
`AskUserQuestion` (up to 4 items per call), each item: **Approve** · **Reject** (reason) · **Edit** (owner's
wording) · **Carry**. The owner may also say "approve all of type X".

## Step 4 — Apply approved items
| Type | Action |
|---|---|
| `bug-new` | `bash .claude/scripts/bug-id.sh next` → create `production/qa/bugs/BUG-NNN.md` (header: Title, Severity, Priority, System, Found by, Status, Fixed in), one at a time; move the inbox row to Triaged notes |
| `bug-status` | Edit the `**Status**` line of the bug file; cite the evidence |
| (after any bug change) | `bash .claude/scripts/bug-id.sh open` → write its stdout to `production/qa/open-bugs.md` with the Write tool |
| `decision` | Add or update `DEC-NNN` in `production/decisions/decision-log.md` (template `decision-entry.md`) |
| `doc` / `gdd` | Edit the doc; add the line to its `changelog/<doc>.CHANGELOG.md` when one exists; lint Mermaid with `py .claude/hooks/lint-mermaid.py <file>` if a diagram changed |
| `plan` | Update `sprint-NN.md` / daily plan; on Monday create `sprint-NN` from `origin/sprint-<NN-1>` and open the draft PR as the former `/weekly-kickoff` did |
| `qa-known-issue` | Record in `05` for QA (the QA branch owns `known-issues.json`; S3 applies it next run) |
| `rule` | Edit `.claude/rules/<file>.md` (interactive session, so the `.claude/` approval prompt is fine) |
| `other` | As worded |

Rejected and carried items are copied into `05` with the reason; carried items reappear in the next report.

## Step 5 — Record and commit
1. Write `production/daily/<date>/05-owner-approval.md` (template `owner-approval.md`).
2. Commit on a short branch per `.claude/docs/pm-routine-protocol.md` §3 (special changes):
   `pm/daily-review-<date>`, merged into `sprint-NN`. Message: `docs(daily-review): apply approvals <date>`.
3. Chat summary: applied N, rejected N, carried N, new bug IDs, decisions recorded.

## Do not
- Do not apply an item the owner did not approve.
- Do not edit game code or assets; a code fix is the owner's work (record it as a task in the plan instead).

## Next step
The owner works through the day's plan and runs `/dev-daily` in the evening; the next `/pm-daily` run
brings every carried item back with its age.
