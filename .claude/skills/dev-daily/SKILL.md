---
name: dev-daily
description: "Owner's end-of-day hand-off (Dev → GD/PM). Collects the day's commits and uncommitted changes, drafts a daily summary, interviews the owner in rounds until nothing is missing (work items, bugs, pending, accepted risks, flow/rule/doc/design changes, decisions, playtest asks, WIP, tomorrow), then overwrites production/daily/personal-note.md and pushes it for the 02:00 /pm-daily run."
argument-hint: "[work date YYYY-MM-DD, blank = today]"
user-invocable: true
allowed-tools: Read, Glob, Grep, Bash, Write, Edit, AskUserQuestion
---

# Dev Daily (owner's evening hand-off)

Protocol: `.claude/docs/daily-pipeline-protocol.md` (H1 in `.claude/rules/handoff-protocol.md`).
This skill is interactive. It never edits code, GDDs, bug files or plans. It writes exactly one file:
`production/daily/personal-note.md` (template `.claude/docs/templates/daily/personal-note.md`).

## Step 1 — Collect (no questions yet)

Work date = argument, else today. Run in the owner folder (current working directory):

1. `git log --all --since="<work date> 00:00" --until="<work date + 1> 04:00" --pretty=format:"%h %D %s" --name-only`
   (until 04:00 so after-midnight commits belong to the evening they continue).
2. `git status --porcelain` — uncommitted and untracked files.
3. Group every changed path by system (folder under `Assets/Script/`, `Assets/SO/`, `design/gdd/`,
   `.claude/rules/`, `docs/`, other). Map systems to GDDs via `design/gdd/systems-index.md`
   and note which are `Approved` / `Designed`.
4. Extract bug IDs and note IDs from commit messages and diffs. Read the current sprint daily plan
   (`production/sprints/sprint-*-daily-plan.md`, newest) and mark which tasks the commits touch.
5. Draft every section of the template from this evidence, with gaps marked `?`.

## Step 2 — Interview the owner (rounds, `AskUserQuestion`, at most 4 questions per call)

Show a short Vietnamese summary of the draft first. Then ask, round by round, only what the evidence does
not already answer:

| Round | Topic | Must resolve |
|---|---|---|
| 1 | Work items | Purpose and status (done / partial / WIP / experiment) of each commit group |
| 2 | Bugs | Which bugs/notes were fixed, fully or partly, tested in Play Mode or not, confidence |
| 3 | Pending · risk accepted · decisions | What waits on what; risks accepted and until when; decisions taken today |
| 4 | Flow / rule / doc / design changes | Whether each change to an `Approved`/`Designed` system, a GDD, a rule or a doc is intended |
| 5 | To check in playtest | What the Saturday playtest should check; what is known broken and must not be reported |
| 6 | Tomorrow | Plan and blockers |

**Consistency checks — ask whenever one fails:**
- Every commit belongs to a work item; every work item has a status and a reason.
- A commit message says "fix"/"sửa" without a bug or note ID → ask which defect.
- Commit messages are free text (owner decision 2026-12-02: no bug ID / system convention required). So read
  every commit's diff, not only its message, and map it to bugs / notes / systems yourself; ask the owner when
  the mapping is not certain.
- A commit touches a system its message does not name (e.g. a trap commit that also changes the player prefab,
  layers or Physics settings — cause of BUG-137) → show a one-line summary of that file's diff and ask whether
  it was intended.
- Any prefab / scene / `ProjectSettings/` change to a layer, tag, collider, `LayerMask` or Physics collision
  setting → always list it and ask, even when the commit message explains the commit.
- A vague owner answer ("sửa dash", "update logic") → ask what exactly changed and what the player sees.
- A changed file in an `Approved` system → ask whether the design changed.
- Uncommitted changes exist → ask: commit now, or record as WIP (the 02:00 run cannot see them).
- The owner mentions a decision or risk in passing → confirm it belongs in sections 4 or 6.

Keep asking until every `?` in the draft is resolved or the owner says to leave it open (then it goes to
section 7, Open questions).

## Step 3 — Confirm and save

1. Show the final note (Vietnamese summary in chat, the stored note in English).
2. Ask: "Chốt note này?" — on yes, overwrite `production/daily/personal-note.md` with `Date:` = work date and
   `Confirmed by owner: yes — <time>`.
3. Commit only that file: `git add production/daily/personal-note.md`, then
   `git commit -m "docs(daily): personal note <work date>"`, then `git push` on the owner's current branch.
   If the branch has no upstream or the push fails, say so — the 02:00 sync only sees pushed or committed work.
4. Remind the owner of anything recorded as WIP.

## Language
Chat in Vietnamese with key English terms in parentheses. The stored note is English only.

## Do not
- Do not edit any file other than the personal note.
- Do not allocate bug IDs or change bug status (only `/daily-review` does).
- Do not save before the owner confirms.

## Next step
The scheduled `/pm-daily` run at 02:00 processes the pushed note. Next morning the owner runs
`/daily-review` to decide its approval list.
