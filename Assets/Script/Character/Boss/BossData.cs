using System;
using UnityEngine;

/// <summary>
/// Tuning of one boss. HP, speed and attack range come from the stat profile, damage and attack recovery from
/// the weapon's AttackSO, skill cooldowns from each AbilityDefinition.
/// </summary>
[CreateAssetMenu(fileName = "newBossData", menuName = "Data/Boss Data/Base Data")]
public class BossData : CharacterData
{
    [Header("Movement")]
    [Tooltip("Length of one retreat step, in world units.")]
    [SerializeField, Min(0.5f)] private float retreatDistance = 3f;
    [Tooltip("Margin at the edge of the attack range where the boss stands still instead of switching between approach and retreat.")]
    [SerializeField, Min(0f)] private float rangeHoldZone = 0.5f;

    [Header("Teleport")]
    [Tooltip("The boss teleports when the player is closer than this.")]
    [SerializeField, Min(0f)] private float teleportTriggerDistance = 2f;
    [SerializeField, Min(0.5f)] private float teleportDistance = 6f;
    [SerializeField, Min(0f)] private float teleportCooldown = 6f;
    [Tooltip("Seconds the boss stands still after a teleport.")]
    [SerializeField, Min(0f)] private float teleportRecovery = 0.8f;
    [Tooltip("Ends the teleport when its clip sends no End event in this time.")]
    [SerializeField, Min(0.1f)] private float teleportTimeout = 1.5f;

    [Header("Phase change")]
    [SerializeField, Range(0f, 1f)] private float phaseChangeHealthRatio = 0.5f;
    [SerializeField, Min(0f)] private float phaseChangeDuration = 2f;

    [Header("Skills (slots of Ability Bindings)")]
    [Tooltip("Weapon attacks between two rune / meteor casts.")]
    [SerializeField, Min(1)] private int attacksPerSkill = 2;
    [SerializeField] private AbilitySlot summonSlot = AbilitySlot.Primary;
    [SerializeField] private AbilitySlot slowRuneSlot = AbilitySlot.Secondary;
    [SerializeField] private AbilitySlot drainRuneSlot = AbilitySlot.Utility;
    [SerializeField] private AbilitySlot meteorSlot = AbilitySlot.Ultimate;

    [Header("Minions")]
    [SerializeField] private BossMinion commonMinion = new BossMinion();
    [SerializeField] private BossMinion eliteMinion = new BossMinion();
    [SerializeField, Min(0)] private int commonCountPhaseOne = 3;
    [Tooltip("Phase 2, while an elite is still alive.")]
    [SerializeField, Min(0)] private int commonCountWithElite = 2;
    [SerializeField, Min(0.5f)] private float summonRadius = 2f;

    public float RetreatDistance => retreatDistance;
    public float RangeHoldZone => rangeHoldZone;
    public float TeleportTriggerDistance => teleportTriggerDistance;
    public float TeleportDistance => teleportDistance;
    public float TeleportCooldown => teleportCooldown;
    public float TeleportRecovery => teleportRecovery;
    public float TeleportTimeout => teleportTimeout;
    public float PhaseChangeHealthRatio => phaseChangeHealthRatio;
    public float PhaseChangeDuration => phaseChangeDuration;
    public int AttacksPerSkill => attacksPerSkill;
    public AbilitySlot SummonSlot => summonSlot;
    public AbilitySlot SlowRuneSlot => slowRuneSlot;
    public AbilitySlot DrainRuneSlot => drainRuneSlot;
    public AbilitySlot MeteorSlot => meteorSlot;
    public BossMinion CommonMinion => commonMinion;
    public BossMinion EliteMinion => eliteMinion;
    public int CommonCountPhaseOne => commonCountPhaseOne;
    public int CommonCountWithElite => commonCountWithElite;
    public float SummonRadius => summonRadius;
}

[Serializable]
public class BossMinion
{
    public GameObject Prefab;
    [Tooltip("Empty keeps the prefab's own EntityData.")]
    public EntityData Data;
}
