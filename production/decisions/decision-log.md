# Decision Log

Every question that needs the owner lives here as `DEC-NNN` (`.claude/rules/handoff-protocol.md`).
Entries are added or changed only by `/daily-review` after approval. `/pm-daily` reads this file daily and
reports each open entry's age. Entry template: `.claude/docs/templates/daily/decision-entry.md`.

SLA: answer within 7 days · older than 14 days → top of the daily report · older than 28 days → decide, cut,
or record as accepted risk.

Migration: open bug-inbox notes marked "Needs owner" are proposed as `decision` approval items by the first
`/pm-daily` runs and land here once approved.

## Open

### DEC-001 — Bug status lifecycle: does "Fixed" need runtime confirmation before "Closed"?

| Field | Value |
|---|---|
| Raised | 2026-10-09 by owner (source: `.claude/rules/bug-inbox.md` › Bug status) |
| Decider | Owner (as PM) |
| Options | A: Fixed → Closed only after QA or playtest PASS (RUNTIME) · B: Fixed is final; Closed not used · C: keep current words, decide later |
| Due | 2026-10-16 (overdue; the daily pipeline now gives QA fix verification every day, which makes option A practical) |
| Status | Open |
| Outcome | — |
| Follow-up | Update `.claude/rules/bug-inbox.md` › Bug status |

## Decided

_(none yet)_
