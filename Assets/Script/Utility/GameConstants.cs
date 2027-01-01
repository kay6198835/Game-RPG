using System.Collections.Generic;
using UnityEngine;

public static class GameConstants
{
    #region Animation
    public static class AnimationName
    {
        public static readonly string IDLE = "Idle";
        public static readonly string MOVE = "Move";
        public static readonly string ATTACK = "Attack";
        public static readonly string EQUIP_UNEQUIP = "EquipUnequip";
        public static readonly string INTERACTOR = "Interactor";
        public static readonly string ABILITY = "Ability";
        public static readonly string TAKE_DAMAGE = "TakeDamage";

        public static class Parameter
        {
            public static readonly string DIRECTION = "Direction";
            public static readonly string PHASE = "PHS";
            public static readonly string IS_DASH = "IsDash";
            public const string STATE_SKILL = "StateSkill";
            public const string DO_ABILITY = "DoAB";
            public const string DIR = "Dir";
        }
    }
    #endregion

    #region Direction
    public static class Direction
    {
        public static class Vector
        {
            public static readonly Vector2 TOP = Vector2.up;
            public static readonly Vector2 RIGHT = Vector2.right;
            public static readonly Vector2 LEFT = Vector2.left;
            public static readonly Vector2 BOTTOM = Vector2.down;
            //Sub Direction
            public static readonly Vector2 TOP_RIGHT = (Vector2.up + Vector2.right).normalized;
            public static readonly Vector2 RIGHT_DOWN = (Vector2.right + Vector2.down).normalized;
            public static readonly Vector2 DOWN_LEFT = (Vector2.down + Vector2.left).normalized;
            public static readonly Vector2 LEFT_TOP = (Vector2.left + Vector2.up).normalized;
            public static readonly Vector2[] ALL =
            {
                TOP,
                RIGHT,
                LEFT,
                BOTTOM,
                TOP_RIGHT,
                RIGHT_DOWN,
                DOWN_LEFT,
                LEFT_TOP,
            };
        }
        //Main Direction
        public static class Name
        {
            public static readonly string TOP = "TOP";
            public static readonly string RIGHT = "RIGHT";
            public static readonly string LEFT = "LEFT";
            public static readonly string BOTTOM = "BOTTOM";
            //Sub Direction
            public static readonly string TOP_RIGHT = "TOP_RIGHT";
            public static readonly string RIGHT_DOWN = "RIGHT_DOWN";
            public static readonly string DOWN_LEFT = "DOWN_LEFT";
            public static readonly string LEFT_TOP = "LEFT_TOP";
        }
        public static readonly Dictionary<string, Vector2> NameToDirection = new Dictionary<string, Vector2>
        {
            { Name.TOP, Vector.TOP },
            { Name.RIGHT, Vector.RIGHT },
            { Name.LEFT, Vector.LEFT },
            { Name.BOTTOM, Vector.BOTTOM },
            { Name.TOP_RIGHT, Vector.TOP_RIGHT },
            { Name.RIGHT_DOWN, Vector.RIGHT_DOWN },
            { Name.DOWN_LEFT, Vector.DOWN_LEFT },
            { Name.LEFT_TOP, Vector.LEFT_TOP },
        };
        public static readonly Dictionary<Vector2, string> DirectionToName = new Dictionary<Vector2, string>
        {
            { Vector.TOP, Name.TOP },
            { Vector.RIGHT, Name.RIGHT },
            { Vector.LEFT, Name.LEFT },
            { Vector.BOTTOM, Name.BOTTOM },
            { Vector.TOP_RIGHT, Name.TOP_RIGHT },
            { Vector.RIGHT_DOWN, Name.RIGHT_DOWN },
            { Vector.DOWN_LEFT, Name.DOWN_LEFT },
            { Vector.LEFT_TOP, Name.LEFT_TOP },
        };
    }
    #endregion

    #region Input
    public static class Input
    {
        //public static readonly {{Type}} {{Name}} = Button_Name;
        public static readonly string VERTICAL = "Vertical";
        public static readonly string HORIZONTAL = "Horizontal";
        public static class Name
        {

        }
    }
    #endregion

    #region Route Asset
    public static class RouteAsset
    {
        //public static readonly string {{Name}} = (Resources){{Data\Skill_Ability}};
        public static class GO_PREFABS
        {
            // Tile Map
            public static string TILE_MAP_DOOR = "Tile_Spawn";
            public static string TILE_MAP_ROOM = "Tile_Spawn";
            public static string TILE_MAP_FLOOR = "Tile_Spawn";
        }
        public static class SO_DATAS
        {
            public static string DUNGEON_ROOM = "Tile_Spawn";
            // Tile Map
            public static string TILE_MAP_DOOR = "Tile_Spawn";
            public static string TILE_MAP_ROOM = "Tile_Spawn";
            public static string TILE_MAP_FLOOR = "Tile_Spawn";

        }
    }
    #endregion

    #region Setup Stats
    public static class SettingStats
    {
        public static float LENGTH_ROOM = 10;
        public static float LENGTH_CELL = 1;
        public static float GAME_SCALE = 3;
        public static float PADDING_DOOR_TELE_SCALE = 2f * LENGTH_ROOM / 10;
        public static float PADDING_NODE_VALUE = 0.15f;
        public static int LEVEL_MAX = 50;
        public static float DASH_DURATION = 0.1f;
        public static float DASH_MOVE_SPEED_FACTOR = 3.5f;
        public static float DASH_EVASION_FACTOR = 0.35f;
        // Seconds taken off a weapon's ComboRecovery per point of DEX + STR.
        public static float COMBO_RECOVERY_REDUCTION_FACTOR = 0.005f;
        public static float COMBO_RECOVERY_MIN = 0.01f;
        // DEC-013: placeholder until the stat balance pass sets the value.
        public static float DASH_COOLDOWN = 0.5f;
        public static float TAKE_DAMAGE_FLAG_DURATION = 0.1f;
        // World units around a hit enemy in which idle enemies go to look at the attacker's position.
        public static float ALERT_RADIUS = 6f;
        public static float WAVE_DELAY = 1.5f;
        // Each shop reroll raises the next price by this share: 0.3 = 30%.
        public const float REROLL_COST_GROWTH_FACTOR = 0.3f;
        // World units below the shrine where a bought item drops.
        public const float SHOP_ITEM_DROP_OFFSET = 3f;
    }
    #endregion

    #region Formula
    public static class Formula
    {
        // Percent stats and rates are stored as 0-100: 5 = 5%.
        public const float PERCENT = 100f;
        // Defense that halves the damage: damage x 100 / (100 + defense).
        public const float DEFENSE_SCALE = 100f;
        // Haste that halves the cooldown: cooldown x 100 / (100 + haste).
        public const float HASTE_SCALE = 100f;
    }
    #endregion

    #region Dics Type-Name
    public static readonly Dictionary<RoomType, string> RoomTypeNames = new Dictionary<RoomType, string>{
        { RoomType.NormalRoom,   "NormalRoom"   },
        { RoomType.StartRoom,    "StartRoom"    },
        { RoomType.BossRoom,     "BossRoom"     },
        { RoomType.CombatRoom,   "CombatRoom"   },
        { RoomType.TreasureRoom, "TreasureRoom" },
        { RoomType.ShopRoom,     "ShopRoom"     },
        { RoomType.RestRoom,     "RestRoom"     },
        { RoomType.PuzzleRoom,   "PuzzleRoom"   },
        { RoomType.SecretRoom,   "SecretRoom"   },
        { RoomType.ExitRoom,     "ExitRoom"     },
    };
    #endregion

    #region Layer name
    public static class LayerName
    {
        public const string PLAYER = "Player";
    }
    #endregion

    #region UI text
    public static class UIText
    {
        public const string NO_CLASS = "Chưa chọn class";
    }
    #endregion

    #region Tile name
    public static class TileName
    {
        public static string ROOM = "Tile_Room";
        public static string DOOR = "Tile_Door";
        public static string FLOOR = "Tile_Floor";
        public static string SPAWN = "Tile_Spawn_Enemy";
    }
    #endregion

    public static readonly Dictionary<StatType, string> StatTypeName = new Dictionary<StatType, string>
    {
        { StatType.INT, "INT" },
        { StatType.STR, "STR" },
        { StatType.DEX, "DEX" },
        { StatType.VIT, "VIT" },
        { StatType.LUK, "LUK" },
        { StatType.HP, "HP" },
        { StatType.Mana, "Mana" },
        { StatType.PhysicalDamage, "Physical Damage" },
        { StatType.MagicDamage, "Magic Damage" },
        { StatType.Defense, "Defense" },
        { StatType.AttackSpeed, "Attack Speed" },
        { StatType.CritChance, "Crit Chance" },
        { StatType.CritDamage, "Crit Damage" },
        { StatType.MoveSpeed, "Move Speed" },
        { StatType.HPRegen, "HP Regen" },
        { StatType.ManaRegen, "Mana Regen" },
        { StatType.Evasion, "Evasion" },
        // NEED CHECK: StatsViewDTO indexes this dictionary unguarded — every StatType needs an entry.
    };
}