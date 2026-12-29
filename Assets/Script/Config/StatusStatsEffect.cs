using System;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "newStatusStatsEffect", menuName = "Data/Config/Status Stats Effect")]
public class StatusStatsEffect : ScriptableObject
{
    public List<StatusStats> statusStatsEffects;
}
[Serializable]
public class StatusStats{
    public StatusType statusType;
    public Sprite Icon;
    public List<StatType> statType;
}

// Serialized as int: never renumber a member once assets use it.
// Even value = buff, odd value = debuff (None = 0 is neither). See StatusTypeExtensions.IsBuff.
public enum StatusType
{
    None = 0,

    [Header("Buff (even)")]
    // ----- Buff: giá trị chẵn -----
    // Icon names: Assets/Sprite/VFX/StatusEffect/icons/PNG/. One icon = one stat where the icon names one.
    Haste = 2,          // Duration  MoveSpeed +                     icon Buff/Movement Speed up
    Might = 4,          // Duration  PhysicalDamage +                icon Buff/Attack up
    ArcaneSurge = 6,    // Duration  MagicDamage +                   icon Buff/Magic Attack up
    IronSkin = 8,       // Duration  Defense +                       icon Buff/Defense Up
    EagleEye = 10,      // Duration  CritChance +                    icon Buff/Critical
    Blur = 12,          // Duration  Evasion +                       icon Buff/Lightness
    Regeneration = 14,  // Tick      HP + per tick                   icon Buff/HP Recovery
    ManaSpring = 16,    // Tick      Mana + per tick                 icon Buff/MP Recovery
    Heal = 18,          // Instant   current HP +                    icon Buff/HP Recovery (never shown)
    ManaSurge = 20,     // Instant   current Mana +                  icon Buff/MP Recovery (never shown)
    // Archer kit
    RapidFire = 22,     // Duration  AttackSpeed +                   icon Buff/Attack Speed up
    Longshot = 24,      // Duration  DEX + (range)                    icon Buff/Focus_v1
    Deadeye = 26,       // Duration  CritDamage +                    icon Buff/Critical Attack
    // Added 2026-12-04 to cover the icon set
    SuperArmor = 28,    // Duration  Defense +                       icon Buff/Super Armor
    Clarity = 30,       // Duration  ManaRegen +                     icon Buff/Cast Speed up (no cast-speed stat)

    [Header("Debuff (odd)")]
    // ----- Debuff: giá trị lẻ -----
    Slow = 1,           // Duration  MoveSpeed -                     icon Debuff/Slow
    Weaken = 3,         // Duration  PhysicalDamage -                icon Debuff/Attack Down
    ArmorBreak = 5,     // Duration  Defense -                       icon Debuff/Defense Down
    Exhaust = 7,        // Duration  AttackSpeed -                   icon Status Effects/Weaken
    GrievousWound = 9,  // Duration  HPRegen -100%                   icon Status Effects/Disease
    Burn = 11,          // Tick      HP - per tick, HPRegen -        icon Status Effects/Burn_v1|v2
    Poison = 13,        // Tick      HP - per tick, PhysicalDamage - icon Status Effects/Poison
    ManaBurn = 15,      // Tick      Mana - per tick                 icon Status Effects/Shock_v1
    Knockback = 17,     // Instant   IMovement.ApplyKnockback        icon none (never shown)
    Stun = 19,          // Duration  IMovement.Lock (needs AI/state-machine block)  icon Status Effects/Stun
    // Archer kit
    Bleed = 21,         // Tick      HP - per tick                   icon Status Effects/bleed_v1..v3
    HuntersMark = 23,   // Duration  Defense -, Evasion -            icon Status Effects/Curse
    Blind = 25,         // Duration  DEX - (range), CritChance -      icon Debuff/Blind
    // Added 2026-12-04 to cover the icon set
    MagicWeaken = 27,   // Duration  MagicDamage -                   icon Debuff/Magic Attack Down
    DeadlyPoison = 29,  // Tick      HP - per tick, PhysicalDamage - icon Status Effects/Deadly Poison
    Freeze = 31,        // Duration  MoveSpeed -                     icon Status Effects/Freeze_v1|v2
    Darkness = 33,      // Duration  DEX - (range)                    icon Status Effects/Darkness_v1|v2
}

public static class StatusTypeExtensions
{
    public static bool IsBuff(this StatusType type) => type != StatusType.None && (int)type % 2 == 0;
}