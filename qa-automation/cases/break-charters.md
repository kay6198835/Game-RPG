# Break-case charters

Exploratory sessions with a goal. Each charter names its oracle (what counts as broken), a time box, and
the AUTO / planned case that will take it over. A finding becomes an inbox note (`production/qa/bug-inbox.md`,
Source `qa-auto` for an automated run, `playtest` for a human session) — never a `BUG-NNN` file
(`.claude/rules/bug-inbox.md`, 2026-12-01: `/daily-review` is the only bug-ID allocator).

Result per charter: REPRODUCED / NOT REPRODUCED / CANNOT TEST (+ reason), with build hash and date.

## Hand-off 2026-12-02 (`sprint-25` @ `baa9c960`)

Do not report (hand-off section 5): death up to 0.4 s late when hit mid-dash (R1), the redundant `IsDash` branch
(R3), missing core-component null checks (A7), Mage / Archer abilities (A20261201-7), knockback 0.1 u / bosses
pushed (BUG-133 observation), Paladin Blessing / Avatar of Light values (NOTE-20261203-1).

| ID | Charter (explore … with … to discover …) | Setup | Oracle (broken when) | Time box | Taken over by | Result |
|---|---|---|---|---|---|---|
| BC-20261202-01 | Dash spam (A10): hold and mash Space on each class, with and without move input | CombatTest, Paladin / Archer / Mage; Inspector on the `Takedamage` collider | stuck in `PlayerDashState` > 0.6 s, a dash started from inside a dash, input dead after release; OBSERVED: share of time the hurtbox is off | 15 min | QA-PLY-07, MAN-PLY-11 | |
| BC-20261202-02 | A9 dash timing and the overridden Paladin dash clip (`Paladin_Dash_Skill.overrideController`): does `AnimationEnd` fire? | CombatTest, 10 presses per class, frame stepping | exit later than 0.6 s after the press; no `AnimationEnd` → permanent stuck (NOTE-20261203-3, no fallback timer) — report the stuck time | 15 min | QA-PLY-08 | |
| BC-20261202-03 | Lethal hit just before `AnimationOnAction` of a dash | CombatTest, player at 1 HP, enemy attack timed with Space | death later than 0.4 s after the hit, or no death (R1 allows ≤ 0.4 s) | 10 min | QA-PLY-09 | |
| BC-20261202-04 | Dash while rooted (MoveSpeed 0), slowed, stunned (`IMovement.Lock`) | CombatTest, a root / slow source or Inspector stat edit | rooted player moves; dash never ends; hurtbox stays off after the dash; invulnerable outside the OnAction..OffAction window | 15 min | QA-PLY-10 | |
| BC-20261202-05 | Hit during dash before the i-frames start: knockback and dash velocity both write the Rigidbody | CombatTest, enemy hit timed with Space | player ends far off the dash line, through a wall, or keeps sliding; record the end position | 10 min | MAN-PLY-08 | |
| BC-20261202-06 | Paladin Ultimate damage before / after `8ee8ebb6` (+100000 MagicDamage buff gone) | CombatTest, Paladin, enemy; damage with and without Avatar of Light | OBSERVED only: report the numbers, do not judge (owner question 02 §4 Q1) | 10 min | QA-ABL-01.Paladin.Ultimate | |

## Hand-off 2026-12-01 (`sprint-25` @ `c6a8addc`)

| ID | Charter (explore … with … to discover …) | Setup | Oracle (broken when) | Time box | Taken over by | Result |
|---|---|---|---|---|---|---|
| BC-20261201-01 | Lethal hit with no knockback and no take-damage state (`NegativeReceiverBase.cs:39` returns before `OnTakeDamage` / `OnDamaged`) | CombatTest; player at low HP vs an enemy; Paladin killing an enemy with one hit | death clip does not play to the end, `ON_PLAYER_DEATH` / `ON_ENEMY_DEATH` missing or doubled, the victim slides, the enemy keeps attacking after death | 15 min | QA-VIT-18, QA-VIT-07, QA-ENT-12 | |
| BC-20261201-02 | Hits during dash between `AnimationOnAction` and `AnimationOffAction`, and leaving dash early (hit, death) — BUG-130 / NOTE-20261201-5 points still in code | CombatTest, Paladin, an attacking enemy; Space while the hit lands; Space at 1 HP | HP lost during the invulnerable window, or the hurtbox stays off after the dash ends early (no HP lost on the next hits) | 20 min | QA-VIT-16, MAN-PLY-08, QA-PLY-09 / QA-PLY-10 (planned 2026-12-02) | |
| BC-20261201-03 | Multi-hit in one frame: two enemies hitting the player together, a Paladin ability hitting several enemies | CombatTest with 2-3 enemies; Consecrate on a group | NRE in `OnDamaged` / `OnTakeDamage`, HP lowered only once, a target stuck in the take-damage state | 15 min | QA-VIT-19 | |
| BC-20261201-04 | Pooled enemy re-spawn after being hit: movement state and turn-to-attacker | MainGamePlay: clear a room by hitting enemies from one side, enter the next room | re-spawned enemy faces / walks toward the old attacker position, cannot move, carries velocity, or spawns in a hurt / death pose (BUG-124 context) | 15 min | QA-ENT-19 | |
| BC-20261201-05 | S25-09 trap check: `CombatTest.unity` still places `Trap.prefab` (not launched from the main scene) | Rebuild CombatTest at `Assets/Scenes/Main/Test/`; walk the player into the trap; lure an enemy over it | NRE at `Trap.cs:28` (BUG-136 second half); trap fires on the player | 10 min | MAN-ABL-11 | |
| BC-20261201-06 | Item pickup immediately on spawn, before `SetDataItem()` (NOTE-20261202-2 second half, not triaged) | Kill an enemy standing on the player and press Q in the same frame; or spawn the drop prefab and `Interact` before data is set | NRE at `ItemController.cs:37` (`effects` null) → inbox note; a drop with no name / sprite | 10 min | QA-ITEM-14 | |
| BC-20261201-07 | BUG-132 drop sampling: many drops in a row on `Depot Item 1` | 20+ kills (or 20+ `ItemSpawner.DropItem` calls) | a nameless or invisible drop, an NRE; report the drop ratio (≈ 50 % expected, dead tier-50 row) | 15 min | QA-ITEM-13, MAN-ITEM-05 | |
