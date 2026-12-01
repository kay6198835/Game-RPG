# Migration Plan — Daily Pipeline (pm-daily)

Approved by the owner on 2026-12-01 (all proposals, including: stored files in English, a dedicated QA worktree,
role subagents per stage, Monday 02:00 sprint close/open, Saturday 02:00 deep QA).
Process spec: `.claude/docs/daily-pipeline-protocol.md`.

## Phase A — Design (done 2026-12-01)

| File | Purpose |
|---|---|
| `.claude/docs/daily-pipeline-protocol.md` | Pipeline spec |
| `.claude/rules/handoff-protocol.md` | Roles, ownership, single write point |
| `.claude/docs/templates/daily/*.md` | 7 templates |
| `.claude/skills/dev-daily/`, `pm-daily/`, `daily-review/` | The three skills |
| `production/decisions/decision-log.md` | Decision log (DEC-001 seeded) |
| `production/daily/README.md` | Folder guide |
| `qa-automation/knowledge/system-state.md` | QA knowledge base (empty) |
| `.claude/rules/bug-inbox.md` | Bug-ID allocation moved to `/daily-review` |

## Phase B — Owner setup on the Windows machine

1. **QA worktree** (already exists on the owner's machine; no new clone). Record its path here:
   `QA worktree: <path — to be filled by the local setup session>`. Check with `git worktree list` that it is
   a worktree of this repo, that its `Library/` is built, and that `run-weekly.ps1 -Project <path>` touches
   nothing in `D:/Fork/Game-RPG`. A branch can be checked out in only one worktree, so the runner's
   `qa/weekly-automation` checkout must not also be checked out elsewhere.
2. **Scheduled task `pm-daily`**: daily at 02:00, working folder `D:/Fork/Game-RPG`, prompt:
   `Run /pm-daily --auto. Follow .claude/docs/daily-pipeline-protocol.md and .claude/docs/pm-routine-protocol.md.`
   Completion notification on.
3. Check that `gh` is on PATH for the Monday sprint PR (missing since sprint 24).

## Phase C — Shadow run (3–5 working days)

- Keep the old tasks running. Run `/pm-daily --dry-run` (by hand or as a second scheduled task at 03:00).
- Each morning compare the dry-run report with the old standup / QA output: anything the old routines caught
  that the new one missed → fix the skill before cut-over.
- Start using `/dev-daily` every evening from day 1 of the shadow run.

## Phase D — Cut-over

1. **Disable** (do not delete) the old scheduled tasks: `pm-daily-standup`, `pm-weekly-wrapup`,
   `pm-weekly-doc-truth`, `pm-weekly-kickoff`, `pm-monthly-module-audit`, `qa-weekly-automation`.
2. Switch `pm-daily` from `--dry-run` to `--auto`.
3. First `/daily-review` the next morning.

## Phase E — Clean-up (after 1–2 stable weeks)

- Delete the disabled tasks.
- Decide DEC-001 (bug status lifecycle) using the daily QA fix-verification data.
- Review cost and runtime of `pm-daily` (target: under 45 minutes per night); trim stages that add nothing.

## Rollback

Re-enable the old tasks; `pm-daily` writes only `production/daily/**`, inbox notes and the run log, so
nothing needs reverting.
