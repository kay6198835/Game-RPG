# Break-case charters

Exploratory sessions with a goal. Each charter names its oracle (what counts as broken), a time box, and
the AUTO / planned case that will take it over. A finding becomes an inbox note (`production/qa/bug-inbox.md`,
Source `qa-auto` for an automated run, `playtest` for a human session) — never a `BUG-NNN` file
(`.claude/rules/bug-inbox.md`, 2026-12-01: `/daily-review` is the only bug-ID allocator).

Result per charter: REPRODUCED / NOT REPRODUCED / CANNOT TEST (+ reason), with build hash and date.

## Hand-off 2026-12-03 (`sprint-25` @ `7d936f26`, run 2026-12-04)

Do not report (hand-off section 5): AttackSpeed / Defense mitigation / Evasion not read, Piercing Shot does not
pierce, no status UI / VFX, Hawk Eye dir6 sprite, Volley timing, first-pass kit numbers (report mismatches with
§1 only), R1 (≤ 0.4 s), BUG-133 strength / bosses, pickup before `SetDataItem()` on a hand-placed item (DEC-011
E-5), spawner `LogError` (DEC-009 B1), `ActiveStatus.Type` None (DEC-015), Stun only via `IMovement.Lock()`
(DEC-014). **Not** on that list: the dash cooldown / Root / Lock bypass (NOTE-20261204-1) — a real FAIL. All three
classes are in scope (WIP hold A20261201-7 ended).

| ID | Charter (explore … with … to discover …) | Setup | Oracle (broken when) | Time box | Taken over by | Result |
|---|---|---|---|---|---|---|
| BC-20261203-01 | Space exactly when the 0.5 s cooldown ends, and on the same frame as an ability key (1-4) | CombatTest, each class; frame stepping | two dash entries for one press, a dash and a cast entering together, stuck state; record whether the cooldown holds at all (NOTE-20261204-1: `PlayerBasicState.cs:78` bypass) and the exact input sequence if it does | 15 min | QA-PLY-07, QA-PLY-10 | |
| BC-20261203-02 | Avatar of Light at full HP, then Regeneration while taking damage | CombatTest, Paladin, an attacking enemy | HP above max at any frame; Regen tick count ≠ 10 or total ≠ +80 (minus clamp); stats (Defense 39, Evasion 18.5) not back after 10 s | 10 min | QA-ABL-04.Regeneration | |
| BC-20261203-03 | Fireball the same enemy twice inside 5 s | CombatTest, Mage, one enemy with high HP | two Burns at once, more than 5 + refresh ticks, a tick at or after the end; re-hit does not refresh the end time | 10 min | QA-ABL-05.Fireball, QA-ABL-04.Burn | |
| BC-20261203-04 | Thunderbolt (Chain Lightning) on an enemy with 0 Mana | CombatTest, Mage; enemy Mana 0 (or drained by a first cast) | Mana below 0, an exception, ManaBurn ticks ≠ 6 × −10 on a Mana enemy | 10 min | QA-ABL-04.ManaBurn | |
| BC-20261203-05 | DoT kill: Burn / Bleed tick deals the lethal damage | MainGamePlay combat room; Mage Fireball, Archer Kick-back Trap | `ON_ENEMY_DEATH` ≠ 1, room counter wrong (door does not open at the last death or opens early), status list not cleared on the pooled re-spawn, enemy slides after death | 15 min | QA-ENT-20 | |
| BC-20261203-06 | Kick-back Trap placed, room cleared before anyone steps in | MainGamePlay, Archer; clear the room with basic attacks | trap still present after 15 s, NRE when it despawns or when the next room loads, trap fires on the player | 15 min | QA-ABL-01.Archer.Secondary (note) | |
| BC-20261203-07 | Open and close each pausing panel during a dash and during a cast | MainGamePlay, each class; bonfire stats panel, Settings, any other pausing panel | move / attack / ability / dash works while a panel is open; input does not come back after close; dash or cast frozen half-way | 15 min | QA-UI-03 | |
| BC-20261203-08 | Die while a timed buff (Hawk Eye Haste, Paladin Blessing) is active, then restart | MainGamePlay, Archer and Paladin | the buff (MoveSpeed / PD) carried into the new run; a buff expiry after death throws | 10 min | QA-VIT-20.<Class> | |
| BC-20261203-09 | Player death per class (BUG-086 / BUG-122 / BUG-065): standing, holding a direction, mid-dash | CombatTest or MainGamePlay, Paladin / Archer / Mage, lethal hit | `PlayerDeathState` entered more than once, `ON_PLAYER_DEATH` ≠ 1, Game Over panel twice or never, position change after death ≥ 0.05 u (slide), death mid-dash > 0.4 s late | 20 min | QA-VIT-20.<Class> | |
| BC-20261203-10 | BUG-113: gear with +HP, small hit, heal | MainGamePlay, gear with +HP / +Mana; enemy HP bar | HUD max excludes the gear; heal clamps at the base max or exceeds the gear max; enemy HP bar above 100 % | 10 min | QA-UI-02 | |
| BC-20261203-11 | Demo UI cuts: Settings, every tab, K key, HUD | MainGamePlay | a Skill tab, K opens anything, an EXP bar / line, an NRE on HUD or tab open, Settings shows non-UI keys | 10 min | QA-UI-04 | |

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
| BC-20261201-06 | Item pickup immediately on spawn, before `SetDataItem()` (NOTE-20261202-2 second half, not triaged) | Kill an enemy standing on the player and press Q in the same frame; or spawn the drop prefab and `Interact` before data is set | NRE at `ItemController.cs:37` (`effects` null) → OBSERVED for a hand-placed item (DEC-011 E-5, 2026-12-03), inbox note only for an ItemSpawner drop; a drop with no name / sprite | 10 min | QA-ITEM-15 (renumbered 2026-12-03) | |
| BC-20261201-07 | BUG-132 drop sampling: many drops in a row on `Depot Item 1` | 20+ kills (or 20+ `ItemSpawner.DropItem` calls) | a nameless or invisible drop, an NRE; report the drop ratio (≈ 50 % expected, dead tier-50 row) | 15 min | QA-ITEM-13, MAN-ITEM-05 | |
