# QA Knowledge — Current System State

Maintained by `/pm-daily` S3 (QA) from each day's `production/daily/<date>/03-handoff-to-qa.md`.
Purpose: QA's own picture of how each system behaves **now**, so cases and break cases test the current
design, not an old one. One section per system; each line cites the hand-off date it came from.

Format per system:

```
## <System>
- Expected behaviour: <rule> (GDD <file> §<section>) — since <date>
- Recent changes: <date> <change>
- Known issues / accepted risks: <item> (until <date>)
- Break-case ideas: <idea>
- Cases: <QA-XXX-NN, …>
```

_(Empty until the first `/pm-daily` run.)_
