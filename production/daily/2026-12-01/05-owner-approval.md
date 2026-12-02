# Owner Approval — 2026-12-01

Report: production/daily/2026-12-01/02-gdpm-report.md · Reviewed: 2026-12-02 (afternoon) · Session: /daily-review

## Section 4 answers

| Q | Owner answer |
|---|---|
| Q1 Trap removed from `MainGamePlay.unity` | Intended. Test the trap in `CombatTest.unity` |
| Q2 Hurt facing | The hurt animation faces the attacker; the push goes away from the attacker |
| Q3 Hit knockback strength | 0.3 u over 0.1 s; bosses are not pushed |
| Q4 4th Archer skill | Not decided — owner does not know the detailed mechanics yet (DEC-007, carried) |
| Q5 End of Mage / Archer WIP | When the owner finishes the 4 abilities; the owner will say so |
| Q6 Bug ID / system in commit messages | No. Commit messages stay as they are. `/dev-daily` must analyse each commit's diff and ask the owner which bug / system it touched (follow-up: check `/dev-daily` does this; any skill change is drafted for owner approval first) |
| Q7 Layer 7 → 6 in `9f90b230` deliberate? | No — owner will fix (BUG-137, S25-11) |
| Q8 Rule Q5 intended? | Yes (DEC-006) |
| Q9 Unmap QA-PLY-05.Mage from BUG-107 | Yes (A20261201-27) |

## Decisions

| Item | Decision | Owner note | Applied as |
|---|---|---|---|
| A20261201-24 | approved | Owner fixes the layer | BUG-137 created (S1); NOTE-20261202-5 → Triaged; plan S25-11 |
| A20261201-1 | approved | — | BUG-133 Status + 2026-12-02 section (stays Open) |
| A20261201-2 | approved | — | BUG-132 Status + 2026-12-02 section (stays Open) |
| A20261201-3 | approved | Option A | DEC-001 Decided A; `.claude/rules/bug-inbox.md` › Bug status rewritten |
| A20261201-4 | approved | + S25-12 (from A-11) and S25-13 (from A-33) | `sprint-25-daily-plan.md` updated |
| A20261201-5 | edited | Recipient only on Delivery; life steal later via a new Delivery type derived from `DeliveryEffectBase` with two recipient lists (target + caster); not scheduled, no current skill needs it | `abilities-v2-system.md`; backlog line (A-34) |
| A20261201-6 | approved | Facing toward attacker, push away, 0.3 u / 0.1 s, bosses immune | `character-system.md` |
| A20261201-7 | approved | WIP ends when the owner reports the 4 abilities done | QA: keep the `accepted: A20261201-7` known-issue entries |
| A20261201-8 | edited | No C key; stats panel opens only via bonfire interaction | DEC-002; UI / input docs; root `CLAUDE.md` not present in the owner folder (nothing to edit locally) |
| A20261201-9 | edited | Spawn in Move = intended; death must face the attack direction | DEC-003; BUG-138 created |
| A20261201-10 | approved | Yes, despawn before Game Over | DEC-004; S25-03 note |
| A20261201-11 | edited | Accept; add a sprint task to check the assets | DEC-005; plan S25-12 |
| A20261201-12 | carried | Mechanics not known yet | DEC-007 (Open) |
| A20261201-13 | approved | — | BUG-092 / BUG-118 sections; NOTE-20261128-2 → Triaged |
| A20261201-14 | approved | — | BUG-100 Status + section; NOTE-20261128-3 → Triaged |
| A20261201-15 | approved | — | BUG-126 → FIXED (STATIC), Fixed in `070bc0a5`; NOTE-20261128-4 → Triaged |
| A20261201-16 | approved | — | BUG-136 Status + section; NOTE-20261201-3 → Triaged |
| A20261201-17 | approved | — | BUG-130 section; NOTE-20261201-5 → Triaged |
| A20261201-18 | approved | — | `enemy-spawn-system.md`; NOTE-20261201-1 → Triaged |
| A20261201-19 | approved | — | `stat-system.md`; NOTE-20261201-2 → Triaged |
| A20261201-20 | approved | — | `docs/tech-debt-register.md`; NOTE-20261201-4 → Triaged |
| A20261201-21 | approved | — | `status-debuff-stat-combos.md`, `docs/systems/abilities/README.md` |
| A20261201-22 | approved (deferred) | Do it when the owner reports the Archer kit done | Not applied yet — tracked here |
| A20261201-23 | approved | — | `bug-inbox.md` and `sprint-25-daily-plan.md` headers |
| A20261201-25 | approved | — | DEC-006 |
| A20261201-26 | approved | — | For QA: unmap QA-ABL-01.Paladin.Utility from BUG-114 while BUG-137 stands |
| A20261201-27 | approved | — | For QA: unmap QA-PLY-05.Mage from BUG-107 |
| A20261201-28 | approved | — | For QA: remove BUG-132 mappings for unit `CommittedDropTables_…` and QA-STATIC-09 `Comsuable/Test`; keep QA-ENT-11 → BUG-133, QA-ITEM-10 → BUG-120 |
| A20261201-29 | approved | — | For QA / pipeline: runner merges `origin/qa/weekly-automation` before the run |
| A20261201-30 | rejected | Orchestrator error, not a tool defect; next runs pass `-Project D:/Fork/Game-RPG` | — |
| A20261201-31 | approved | — | For QA / pipeline: S3b passes `-Deep <systems>` from `03-handoff-to-qa.md` (or fix the change-scan base) |
| A20261201-32 | approved | — | For QA: a case failing on every run since a known commit is a regression, not flaky (`diff-results.ps1`) |
| A20261201-33 | approved | This sprint only QA-ENT-18 + QA-VIT-17 + ITEM-05 / -08 rewrite | Plan S25-13; other 7 planned cases next sprint |
| A20261201-34 (new) | approved | Backlog, not scheduled | Backlog below |

## Backlog (A20261201-34, not scheduled)

- Timed buff / debuff effect for vital stats (MaxHP / MaxMana), working name `TimedVitalModifier`.
- Rename stat effects to be more intuitive: `RecoveryReductionStatsEffect` → `InstantVitalChange`,
  `RecoveryReductionPerTimeForDuration` → `VitalChangeOverTime`, `BuffDebuffStatsForDuration` → `TimedStatModifier`.
- Delivery with two recipients (target + caster) derived from `DeliveryEffectBase`, for life steal / on-hit caster
  effects (incl. heal = % of damage dealt). Build when a skill needs it (A20261201-5).

## Applied changes

| File | Change | Commit |
|---|---|---|
| `production/qa/bugs/BUG-137.md`, `BUG-138.md` | New bugs | (this commit) |
| `production/qa/bugs/BUG-092, 100, 118, 126, 130, 132, 133, 136.md` | Status lines / 2026-12-02 sections | (this commit) |
| `production/qa/open-bugs.md` | Regenerated (`bug-id.sh open`) | (this commit) |
| `production/qa/bug-inbox.md` | Header; 15 notes → Triaged (archive 2026-12-02); NOTE-20261202-2 / -4 updated, stay open | (this commit) |
| `production/decisions/decision-log.md` | DEC-001 decided; DEC-002 … DEC-006 decided; DEC-007 open | (this commit) |
| `.claude/rules/bug-inbox.md` | Bug status lifecycle per DEC-001 A | (this commit) |
| `production/sprints/sprint-25-daily-plan.md` | Header, verdict, burn, S25-02 ✅, S25-10 … S25-13, Wed plan, risks, daily log | (this commit) |
| GDDs / docs (A-5, A-6, A-8, A-18 … A-21) | See the doc changelogs | (this commit) |

## Carried to next report

- A20261201-12 (DEC-007, 4th Archer skill) — age 1 day
- A20261201-22 (approved, deferred until the Archer kit is done)
- NOTE-20261202-2 second half (`ItemController.effects` / NRE before `SetDataItem()`), NOTE-20261202-4 capture
  scenes — untriaged, next `/pm-daily`
