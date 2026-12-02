# Dev Daily Report — 2026-12-01

From: Dev · To: GD/PM · Work date: 2026-12-01 · Sprint: sprint-25 · HEAD: e169724c (merge of owner branch tip 9a0760c8)
Status: PARTIAL — note confirmed by owner 2026-12-01 23:19; static review done for the 6 `.cs` files, asset review partial (Archer/Mage WIP not reviewed in depth); nothing run in Play Mode.

## 0. Preflight (S0)

## S0 Preflight (pm-daily, run 2026-12-02 ~08:40 local, Wed — weekday mode)

| Check | Result |
|---|---|
| Duplicate guard | No `pm-daily` OK/PARTIAL row for a processed work date (2026-12-01 row is cut-over setup only) — proceed |
| Work date | 2026-12-01 (personal-note.md `Date:`), confirmed by owner 2026-12-01 23:19 |
| Fetch | OK |
| Sync | Owner local branch `origin/feature/fix-bug-sprint-25` merged `--no-ff` into `sprint-25` → `e169724c`, pushed |
| Compile check | COMPILED, HEAD `9a0760c8`, 32 s, no uncommitted changes |
| Editor.log | last written 2026-12-01 23:22; 0 `error CS`; 0 Play Mode entries; no `Assets/Script/` exception |
| fix-survival 7d | BUG-117 `83800891` PRESENT 17/17; no GONE |
| Day mode | Weekday (Wed) |
| QA worktree | none — runner uses owner folder when no Editor is running |

Summary table form: Sync owner commits OK · Compile COMPILED `9a0760c8` · Editor.log 0 `error CS`, 0 exceptions in `Assets/Script/`.

## 1. Summary
Three game commits: BUG-133 knockback move, an item null guard, and the Archer kit rework with deleted (GDD) and test assets. Static review finds that the BUG-133 change compiles but applies no knockback to anyone (interface split not implemented by `MovementBase`; enemy override skips the base). Owner did not test in Play Mode, so the claim stays unproven. `9a0760c8` "missed" is not in the note. Mage/Archer breakage is owner-accepted risk and is not reported.

## 2. Commits
| Hash | Branch | Message | Files | Item # |
|---|---|---|---|---|
| `6079d468` | owner | fix bug | CharacterInputBase, NegativeReceiverBase, IMovement, ItemController, ItemSpawner, MainGamePlay.unity | 3, 4 (scene change unexplained: -58 lines, a Trap instance) |
| `e4c73b45` | owner | update skill archer | Archer assets, StatusStatsEffect.cs, Status Status Config.asset, deleted (GDD) folders and Test assets | 5, 6, 7 |
| `9a0760c8` | owner | missed | Mage Chain Lightning.asset (+2/-2: `id` GUID and `DisplayName` filled) | NOT IN NOTE. Harmless: `AbilityDefinition.OnValidate` auto-fills an empty `id`; looks like an editor re-save left behind |
| `5fac9992`, `733691f4` | owner | personal note | `personal-note.md` | n/a |
| `2e30ce03`, `8e0b74da`, `3da4c5c4`, `25667476` | owner | pipeline / skills / process docs | `.claude/` | 1 |
| `7b4fdd9f`, `b2ab1dc9` | owner | repo cleanup, 3D art to `art-source/` | repo | 2 |
| `51d67704`, `48635c65` | owner | BUG-096 door fix and its revert (2026-12-01 03:27 / 03:30 UTC) | map code | NOT IN NOTE (net zero; item 1 does not cover them). BUG-096 remains unfixed |

## 3. Changes by system
| System | Files | What changed | Status |
|---|---|---|---|
| Damage / knockback | `NegativeReceiverBase.cs`, `CharacterInputBase.cs`, `IMovement.cs` | Knockback moved to `OnDamaged`, direction = victim minus attacker, `ApplyKnockback` split into `IMovement<TCore>` | Broken by reading: NOTE-20261202-1, -2 |
| Items | `ItemController.cs`, `ItemSpawner.cs` | Null effect skipped with warning; `objectPoolService` no longer serialized | OK. `GameLifetimeScope.cs:17` registers `ItemSpawner` and `:9` the pool, `[Inject] Construct` exists |
| Status | `StatusStatsEffect.cs`, `Status Status Config.asset` | StatusType 21-26 added | Consistent: 22 AttackSpeed, 24 MaxRange+PhysDmg, 26 Crit+CritDmg, 21 HP, 23 Defense+Evasion, 25 MaxRange+Crit match the enum comments |
| Archer kit | Hawk Eye, Piercing Shot assets, prefab | New effects. `Hawk Eye.asset` still has `Effects: []`; no Piercing Shot ability asset exists (only the projectile effect in `Effect/`) | WIP, owner-accepted |
| Assets deleted | (GDD) ability folders, `Item/Test.asset`, `Stat/Test.asset`, `Test.controller` | GUID sweep of `Assets/`: 0 references to the deleted ability and effect GUIDs, `Stat/Test`, `Test.controller`; 1 dangling reference to the item Test asset | NOTE-20261202-3 |
| Scene | `MainGamePlay.unity` | One `Trap.prefab` instance removed | NOTE-20261202-4 |

## 4. Claimed fixes
| Bug / note | Change | Dev tested? | Commit |
|---|---|---|---|
| BUG-133 | Knockback direction flipped, applied once in `NegativeReceiverBase.OnDamaged` | No | `6079d468`. Static: not effective (NOTE-20261202-1, -2). Applied-once, dead-target (lethal returns before `OnDamaged`) and dash (hurtbox disabled) checks pass by reading |
| BUG-132 | Test item asset deleted | No | `e4c73b45`. Nameless drop gone, but drop table keeps a missing slot (NOTE-20261202-3) |

## 5. Design deviations (code vs GDD)
| System | GDD section | Code now does | Intended? |
|---|---|---|---|
| Damage & Health (Designed) / Abilities v2 hurtbox pipeline line | hit pipeline | Knockback is applied by `NegativeReceiverBase.OnDamaged`, not `CharacterInputBase` | Yes (note item 3) |
| Abilities v2 / status docs | StatusType list | 6 new values 21-26 not listed in docs | Yes (note item 5) |
| Abilities v2 | AB-E5 / AB-E18 (CONFIRMED 2026-11-26) | Owner proposes `Recipient` only on Delivery; life steal needs its own Delivery. Contradicts the GDD | Proposal, needs a `gdd` approval item |

## 6. Rule / process / doc changes
| Path | Change | Intended scope |
|---|---|---|
| `.claude/rules/handoff-protocol.md`, dev-daily / pm-daily / daily-review skills, `.claude/docs/` | New Dev, GD/PM, QA daily pipeline | Whole process |
| `.gitignore`, repo cleanup | Junk untracked, 3D source art moved to ignored `art-source/` | Repo |

## 7. Pending and risk accepted
- S25-03 (BUG-122 remainder, BUG-086, BUG-065, death to Game Over) not touched; carried.
- Archer: Rain Arrows, Volley, Kick-back Trap not rebuilt; 4th skill undecided.
- Risk accepted: Mage and Archer abilities untested, until the owner finishes the kit rework.

## 8. Decisions taken by Dev
- `AbilityDefinition` made abstract and reverted to concrete the same evening (`377945b0` local, undone inside `e4c73b45`).
- Propose Recipient-on-Delivery-only as a GDD change.

## 9. Requests to GD/PM
- `gdd` approval item for the Recipient-on-Delivery-only proposal (AB-E5 / AB-E18).
- Update Damage & Health and Abilities v2 docs for knockback location and StatusType 21-26.
- Ideas, not scheduled: timed vital buff/debuff effect; stat-effect renames (`InstantVitalChange`, `VitalChangeOverTime`, `TimedStatModifier`, `TimedVitalModifier`).

## 10. For QA (from the note)
- Test hit knockback direction (BUG-133): Paladin hits an enemy and is hit by one; both pushed away from the attacker. Static review predicts no push at all.
- Known broken, do not report: Mage and Archer abilities.

## 11. Uncommitted / WIP (invisible to the pipeline)
None uncommitted. Archer kit in `e4c73b45` is WIP. Whether commits `51d67704` / `48635c65` are meant to be revisited: NOT ASSESSED — not in the note.

## 12. Static review findings (rules, null safety, state machine, hot path) → inbox notes
| Note | file:line | Finding |
|---|---|---|
| NOTE-20261202-1 | `NegativeReceiverBase.cs:23,52`; `IMovement.cs:26`; `MovementBase.cs:9` | `MovementBase` does not implement `IMovement<TCore>`, so `movement` is always null and no knockback is applied; dangling doc comment; unused `CharacterInputBase.movement` |
| NOTE-20261202-2 | `EntityNegativeReciver.cs:17-22` | Override omits `base.OnDamaged`, enemies never get knockback |
| NOTE-20261202-3 | `Depot Item 1.asset:18` | Missing reference to deleted item; effective drop rate 100 % to 50 % |
| NOTE-20261202-4 | `MainGamePlay.unity` | Trap instance removed, unexplained in note |

Not findings: attacker position is a `Vector2` value (no null risk); `ItemController` null guard is correct but `effects` itself is not null-checked (pre-existing). Knockback magnitude (unit vector for 0.1 s = 0.1 units) is the BUG-133 file's open "strength from data" point, not filed again. Hot-path allocation and state-machine rules: no change in the reviewed files.
