# Dev change notes for QA automation — 2026-12-25

**From:** owner (dev), via an interactive session on `origin/feature/boss-lich` (HEAD `8c624360`).
**To:** the QA automation task and whoever maintains `Assets/QA/` and `qa-automation/`.
**Why:** a dev change breaks every scene that uses `CombatTestLifetimeScope` until one registration is added.
The owner decided that QA makes this fix.

Evidence tier: the game, EditMode test and QA assemblies compile outside Unity; the failure itself is STATIC
(read from code). Nothing below was run in Unity. The dev change is **not committed yet**: it only affects a run
once it is on the branch under test.

## 1. What changed

- `AbilityHolderBase.Construct` (`Assets/Script/Character/Base/AbilityHolderBase.cs`) now takes
  `(IObjectPoolService pool, RoomGridController roomGrid)`. Before: `(IObjectPoolService pool)`.
- The ability holder reads the centre of the current room from `RoomGridController.CurrentRoom` (new property).
  It fills `AbilityContext.RoomCenter`, used by the new `SpawnPositionType.CenterRoom` of `SpawnSummonEffect`.
- `IAbilityOwner` has a new method `Vector2 RoomCenter()`. The dev session already added it to `QAEffectCaster`
  in `Assets/QA/Runtime/Suites/QAEnemySuite.Behaviour.cs`, because the QA code did not compile without it.

## 2. What breaks (action needed)

`RoomGridController` is registered in `GameLifetimeScope` (scene `LoadRandomMap`) but not in
`CombatTestLifetimeScope`. VContainer treats an injected parameter as required, so spawning any character that has
an ability holder (player, enemy or boss) is expected to throw:

    VContainerException: No such registration of type: RoomGridController

| Affected | Why |
|---|---|
| QA groups `SYSTEMS`, `VITALS`, `ENEMY`, `PLAYER` | `QASceneBuilder.PlayerInfrastructure()` adds `CombatTestLifetimeScope` |
| `Assets/Scenes/Main/Test/CombatTest.unity` | uses the same scope |
| Not affected: `STATIC` group, `LoadRandomMap` | no character is injected / the controller is registered |

Until this is fixed, treat failures in those four groups as this test setup problem, not as new game bugs.

## 3. Suggested fix

This is the minimum that lets characters spawn again. It is a stopgap: section 5 is the direction the owner wants.

One place covers all of them: `CombatTestLifetimeScope.Configure()`
(`Assets/Script/FastTest/CombatTest/CombatTestLifetimeScope.cs`).

```csharp
// Test scenes have no rooms: an inactive controller only satisfies the ability holder's injection.
var rooms = new GameObject("RoomGridController (no rooms)");
rooms.SetActive(false);
builder.RegisterComponent(rooms.AddComponent<RoomGridController>());
```

- Keep the object **inactive**. When active, `RoomGridController.OnEnable()` listens to `ON_ENEMY_DEATH`,
  `ON_DONE_SPAWN_ENEMY` and other events, and its handlers use the current room, which is null here.
- Update the comment at the top of that file: it says `RoomGridController` is left out on purpose.
- The snippet compiles; it was not run.

## 4. What to expect after the fix

- Test scenes have no current room, so `CenterRoom` spawns the effect at the **caster's position**. This is by
  design, not a bug.
- The real room centre can only be checked in `LoadRandomMap`. Suggested check: cast an ability whose
  `Position Type` is `CenterRoom` in an uncleared room, then go back to a cleared room and cast again; both must
  spawn at the centre of the room the player is in.
- No ability asset uses `CenterRoom` yet, so that check needs a test asset first.
- `CenterRoom` does not check that the centre is walkable. In some maps the centre can be a wall.

## 5. Owner request — test in a complete environment

**Rule from the owner:** build a complete, game-like environment first, then run the tests. A missing setup step
must not produce a bug case that is really a configuration problem.

Today the test scope registers only part of what the game registers:

| Service | `GameLifetimeScope` | `CombatTestLifetimeScope` |
|---|---|---|
| `ObjectPoolManager`, `PlayerManager`, `IPlayerStatService` | yes | yes |
| `EnemySpawner`, `ItemSpawner` | yes | no |
| `RoomGeneraterController`, `RoomGridController`, `LevelManager` | yes | no |

What this means for QA (how to build it is QA's call):

1. **Same setup as the game.** The test environment should provide every service in `GameLifetimeScope`, with a real
   loaded room, so features that depend on the room (doors, waves, pathfinding, `CenterRoom`) run as in the game.
2. **Check the setup before the cases.** Confirm that the container builds, every service above resolves, the player
   spawns and a current room exists. If one check fails, stop that group and report a **setup failure**, with the
   missing part named; do not report its cases as FAIL.
3. **Classify before writing a note.** For errors such as `No such registration of type`, an unassigned reference or a
   missing manager, first check whether the same thing happens in `LoadRandomMap`. If it happens only in the test
   scene, fix the test setup and write no bug-inbox note.
4. **Keep both scopes in step.** When `GameLifetimeScope` gains a registration, update the test environment in the
   same change. A check that compares the two lists would catch this early.
5. **State deliberate gaps.** If a group leaves something out on purpose, list it in the report and mark the cases
   that need it NOT RUN with the reason.
