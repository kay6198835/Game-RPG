# Character Core — Changelog

Newest first. Entries before 2026-10-05 reconstructed from `CLAUDE.md` history, `docs/CHANGELOG-DOCS.md` and `git log`.

## 2026-12-29 — Ability slots are player-only
- **Commit:** `b12f9f78`, `a3b405e0` (PR kay6198835/Game-RPG#86, merged into `origin/feature/boss-lich` as `0e751310`)
- **Changed:** README row `AbilityHolderBase<T>`: the base holds a list, only the player uses `AbilitySlot`; `BossAbilityHolder` named. Details: `docs/systems/abilities/CHANGELOG.md`.

## 2026-11-22 — Hurtbox interface split, pooled player spawn, dash state, death event (doc-truth re-sync)
- **Commits:** `91c42d79` "add dash state" (2026-11-16), `49c58e35` "fix death flow" (2026-11-19), `19540dff` "knockback, update UI confirm" (2026-11-20), `be973605` "coding need check", `8005d27e` "update animation, asset" (2026-11-21), on `sprint-23`
- **Changed:** `INegativeReciver.cs` gains `INegativeReceiver<TCore>` (`InvicisibleHurtbox(bool)`); `NegativeReceiverBase<TCore>` implements only that one and requires a `BoxCollider2D` hurtbox; `PlayerManager` spawns the player through `IObjectPoolService.Spawn()`; `Player.Awake()` builds `PlayerDashState`; `PlayerDeathState` emits on `AnimationOnAction()`; `CharacterInputBase.OnTakeDamage()` applies knockback and `OnDeath()` is idempotent.
- **From → To:** "`NegativeReceiverBase<T> : INegativeReceiver` — the only implementer" → implements only `INegativeReceiver<T>` (BUG-135); "spawns it with `resolver.Instantiate`" → `IObjectPoolService.Spawn()` + pool injection; "nine states" → ten; "emits on `EndRangeTrigger`" → emits on `AnimationOnAction` (BUG-122 PARTIAL); Open issues: BUG-066 / 070 / 071 removed (FIXED per files), BUG-135 / 130 / 133 added.
- **Why:** not recorded in the commits (titles only).
- **Bugs:** BUG-135 (S1), BUG-122, BUG-130, BUG-133; inbox NOTE-20261122-1 (`PlayerManager.Enable()` / `Disable()` never called).

## 2026-11-07 — Death read from the input flag (doc-truth re-sync)
- **Commit:** `4097be4c` "Read death from the input flag instead of switching state in the receiver", `1c3a34fc` "fix flow" (2026-11-05, on `sprint-21`)
- **Changed:** `ICharacterInput` gains `IsDeath` / `OnDeath(Vector2)`; `CharacterInputBase` implements them and overrides `ReloadComponent()` (clears `isTakeDamage` / `isDeath`); `NegativeReceiverBase.TakeDamage()` calls `OnDeath()` on a lethal hit and the abstract `OnLethalHit()` is deleted (player `NegativeReciver` is now an empty shim); `PlayerBasicState` / `PlayerUseWeaponState` / `PlayerDisadvantageState` check `IsDeath` first and no longer read HP; `CharacterBase.Reborn()` reloads the input.
- **From → To:** README gains a "Death" paragraph; Open issues gain BUG-122 and the BUG-094 citation is corrected to BUG-104.
- **Why:** commit title. ⚠️ The vitals section is still not rewritten from source (carried).
- **Bugs:** BUG-122 (S1), BUG-086, BUG-087.

## 2026-11-05 — ApplyCharacterData, runtime stat clone (doc-truth re-sync, Data paragraph only)
- **Commit:** `6094aa10` "fix bug, add asset room, enemy, data" (2026-11-04, on `sprint-21`)
- **Changed:** `CharacterBase.ApplyCharacterData()` (stats → weapon → abilities → vitals → effects) used by `Player` and `Entity` `SetCharacterData()`; `CharacterData.CreateRuntimeStats()`; `StatHandlerBase` on a runtime clone with `IStatService<TCore>.ResignStatsChange()`; `VitalStatsBase` clamps current values when a max drops; `CharacterData.animationController` → `RuntimeAnimatorController` + `[FormerlySerializedAs("aima")]`; `MovementBase.MoveSpeed` from `StatType.MoveSpeed`.
- **From → To:** README Data paragraph named `DefaultWeapon` (`WeaponSO`) → `Weapon`, `animationController`, runtime clone. ⚠️ The vitals section (`VitalStatsBase` / `EffectReceiverBase` split) is still not rewritten from source — carried "Out of date" from 2026-10-31.
- **Why:** not recorded in the commit.
- **Bugs:** BUG-106, BUG-115, BUG-116 (look fixed in code; files Open).

## 2026-10-10 — ICharacter.SetCharacterData; PlayerIntertorState triggers interaction
- **Commits:** `221d54be` "logic open door at start room", merged into `sprint-18` by `42a81260` "update flow" (`c6cbc57a`)
- **Changed:** `ICharacter.cs:12`, `CharacterBase.cs:13`, `Player.cs:81-85`, `Entity.cs:78-82`, `PlayerIntertorState.cs`
- **From → To:**
  - `ICharacter` carried `Transform` only → also `void SetCharacterData(CharacterData)`, abstract on `CharacterBase`; `Player` / `Entity` cast unchecked and rename the GameObject
  - `PlayerIntertorState` only set the animator direction → resolves `Interactor` on `Enter()` and calls `Interactor.Intertion()` on `AnimationOnAction()`
- **Why:** the start-room Champion assigns the chosen `PlayerData` to the player (from `ChampitionController`). ⚠️ ADR-0005 Amendment 1 ("`Transform` only") is not amended.
- **Bugs:** NOTE-20261009-6 (Needs owner — unchecked casts)

## 2026-09-28 … 10-02 — Player spawned at runtime; ability input split
- **Commits:** `5b035b73` (runtime spawn, weapon injection), `9154763f` (state log), `3a395fe9` (input split), `0bc36406`
- **Changed:** player instantiation, input map, debug fields
- **From → To:**
  - Player prefab placed in the scene and registered in `GameLifetimeScope` → spawned by `PlayerManager.SpawnPlayer()` via `resolver.Instantiate`; nothing on the player is registered
  - Input `SkillWeapon` (`E`) → Utility slot → four actions `PrimaryAbility`/`SecondaryAbility`/`UtilityAbility`/`UltimateAbility` on keys `1`-`4`, routed through one `OnAbility(context, slot)`
  - `Block` (RMB) handler subscribed → subscription commented out
  - `StateMachine<T>` concrete → `abstract` + `[Serializable]`; `PlayerStateMachine` / `EntityStateMachine` `[Serializable]` (Inspector visibility)
  - `VitalStatsBase` → adds serialized `_currentHP` mirror updated after every change
  - `PlayerState.Enter()` → now `Debug.Log("Enter State: …")`
  - `WeaponHolder` → equips a `Weapon` found on its own GameObject at setup
- **Why:** player had to exist before the room loader could place it (start-room teleport, Bug #13); four ability slots needed four keys. Logging/debug fields: not recorded.
- **Bugs:** closes Bug #13 (with the map change); opens BUG-094.

## 2026-09-30 / 10-01 — Combo attack animation polish
- **Commits:** `9154763f`, `e8d117e3`
- **Changed:** attack animation assets and related input buffering (`PlayerInputHandler.bufferIsAttack` assignment fix)
- **From → To:** `this.BufferIsAttack = …` (property) → `this.bufferIsAttack = …` (field)
- **Why:** polish of the melee combo feel (commit message).
- **Bugs:** none.

## 2026-09-23 … 09-25 — ADR-0005 unified character contract (Amendments 1-3)
- **Commits:** `2aa225e4`, `b489f94f`, `8c3c350a`, `5007d3f6`, `38c4b620`, `e6d9603a`, `4e05da46`, `59d871a9`, `83954bc6`, `05e88133`, `4faf6233`, `f7d98b19`
- **Changed:** player and enemy components rebuilt on shared generic bases
- **From → To:**
  - Duplicate player/enemy implementations → `StatHandlerBase`, `VitalStatsBase`, `NegativeReceiverBase` (first named `DamageReceiverBase`), `WeaponHolderBase`, `AbilityHolderBase`, `MovementBase`, `CharacterInputBase`, `CharacterBase`, `CharacterData`
  - `ICharacter` empty, zero implementers → character-root identity marker carrying `Transform`
  - `ResourceReceiver : Interact, INegativeReceiver, IResourceReceiver` → `: Interact`, empty body; `IResourceReceiver.cs` deleted
  - `VitalComponent.cs` full class → two-line shim over `VitalStatsBase<Core>`
  - Abilities required an equipped weapon → independent of the weapon
- **Why:** one `AbilityDefinition` / weapon must run for player or enemy; remove the two-implementer ambiguity (BUG-081).
- **Bugs:** closes BUG-080, BUG-081; BUG-066 and BUG-070 become one site.

## 2026-09-08 — Player stat / vitals split
- **Commit:** `9b8d40f`
- **Changed:** `StatHandler` (max) + `VitalStatsComponent` (current) + `ResourceReceiver`
- **From → To:** `NegativeReciver` owning a private `currentHealth` → damage routed into `VitalStatsComponent.ReceiveReduction(StatType.HP, …)`
- **Why:** Sprint 12 stat refactor — single source for current values.
- **Bugs:** narrows Bug #6.

## 2026-09-03 — Folder reorganisation
- **Commit:** `1c0742e`
- **Changed:** seven system folders moved under `Assets/Script/System/`
- **From → To:** `Assets/Script/<System>/` → `Assets/Script/System/<System>/`
- **Why:** grouping (commit message "update folder").
- **Bugs:** none.
