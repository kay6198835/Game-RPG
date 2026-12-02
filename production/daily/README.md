# Daily Pipeline Folder

Process: `.claude/docs/daily-pipeline-protocol.md`.

| File | Written by | When |
|---|---|---|
| `personal-note.md` | `/dev-daily` (owner confirmed) | Owner's evening; overwritten each day, history in git |
| `<work date>/01-dev-report.md` | `/pm-daily` S1 (Dev) | 02:00 |
| `<work date>/02-gdpm-report.md` | `/pm-daily` S2 draft, S4 final (GD/PM) | 02:00 |
| `<work date>/03-handoff-to-qa.md` | `/pm-daily` S2 (GD/PM → QA) | 02:00 |
| `<work date>/04-qa-report.md` | `/pm-daily` S3 (QA → GD/PM) | 02:00 |
| `<work date>/05-owner-approval.md` | `/daily-review` (owner) | Owner's morning |

Reports 01–04 are analysis only. Changes to docs, bugs, decisions and plans happen only through
`05-owner-approval.md`.
