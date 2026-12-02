---
paths:
  - "**/*.md"
---

# Bug Inbox and Bug IDs

Adopted 2026-10-09 (owner decision). Replaces every earlier practice of allocating a bug ID at the
moment a defect is noticed. Cause: two writers allocated BUG-093…095 independently (BUG-101).

## One rule

**A `BUG-NNN` ID is allocated only by `/daily-review`, for a `bug-new` approval item the owner approved**
(changed 2026-12-01 from "Saturday `/weekly-wrapup` only"; `.claude/docs/daily-pipeline-protocol.md`).
Every other writer — `/pm-daily`, `/dev-daily`, `/doc-sync`, `/module-quality-audit`, `/bug-triage`,
`/bug-report`, `/code-review`, any script, any interactive session — records a suspected defect as a
**note** in `production/qa/bug-inbox.md` and never creates a `production/qa/bugs/BUG-*.md` file.

**Transition:** cut over on 2026-12-01 (`production/plans/pm-daily-migration.md` Phase D). From that date
`/daily-review` is the only allocator; the Saturday `/weekly-wrapup` routine (scheduled task
`pm-weekly-wrapup`) is disabled and allocates no IDs. Exactly one allocator is active at any time.

Why: one writer only (cause: BUG-101). A note is proposed for confirmation by `/pm-daily` S2 only once
it is at least one day old and re-read at HEAD, so a defect the owner fixes the same day never gets an ID.

## Writing a note (any day, any writer)

Append a row to the **Open notes** table of `production/qa/bug-inbox.md`:

| Field | Content |
|---|---|
| Note | `NOTE-YYYYMMDD-N` — date of writing + running number for that day. Never reused. Before numbering, search the **whole** inbox (Open notes, text archives, Triaged notes) for `NOTE-<today>-` and take the next free number — another routine may have used `-1` earlier that day (2026-11-28: wrap-up and doc-sync) |
| Source | who wrote it: `standup`, `wrapup`, `doc-sync`, `module-audit`, `compile-check`, `editor-log`, `fix-survival`, `playtest`, `owner`, `session`, `qa-auto` (Friday automated QA run, `qa/weekly-automation`) |
| Severity guess | S1–S4 (a guess; triage decides) |
| Where | `file:line`, asset path, or playtest step |
| What | one or two sentences, evidence first |
| Evidence tier | `STATIC` (read code) · `LOG` (Editor.log) · `COMPILED` (batchmode) · `RUNTIME` (played, by hand or by the automated QA run in Play Mode) |

- Before adding, search the inbox and `production/qa/bugs/` for the same defect; if it is already
  there, add the new evidence to that note or bug instead.
- A compile failure or any S1 suspicion is still only a note, **and** it is the first line of that
  day's standup digest.
- A note may cite an existing bug ID (`relates to BUG-096`); it may never invent one.

## Daily triage (`/pm-daily` S2 proposes, `/daily-review` applies)

For every open note, `/pm-daily` S2 proposes one outcome as an approval item; `/daily-review` applies the
approved outcome and moves the row to **Triaged notes** with the decision:

| Outcome | Action |
|---|---|
| **Confirmed** | `bash .claude/scripts/bug-id.sh next` → create `production/qa/bugs/BUG-NNN.md` first, then cite the ID anywhere else |
| **Resolved in week** | the code no longer shows it; record the commit |
| **Duplicate** | append the evidence to the existing bug file |
| **Not a bug / by design** | record the reason |
| **Needs owner** | cannot be decided from code or playtest; carry to next week and list it in the wrap-up digest |

`/daily-review` allocates IDs in one pass after all items are decided, so two notes confirmed in the same run get consecutive
numbers. Three-digit format: `BUG-103`, never `BUG-0103`.

## Citing IDs elsewhere

- Cite only IDs whose file exists. `bash .claude/scripts/bug-id.sh audit` lists violations.
- When `CLAUDE.md` or a doc disagrees with a bug file, the bug file wins; fix the doc, never renumber
  the file.
- Historical IDs below BUG-052 (`#1–#17`, `BUG-033…046`) predate the bug-file register and stay as
  they are.

## Bug status

Decided 2026-12-02 (DEC-001, option A): **Open → FIXED → Closed**. A code fix (claimed by the owner or seen in
code, STATIC / COMPILED) sets **FIXED** and cites the commit in `**Fixed in**`. A bug becomes **Closed** only
after RUNTIME evidence: a QA run case PASS (`/pm-daily` S3 fix-verification table) or a filled playtest sheet.
A FIXED bug whose verification FAILs goes back to **Open** with the evidence appended. Keep the `**Status**`
line in the header of every bug file.
