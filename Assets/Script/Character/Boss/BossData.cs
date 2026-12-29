using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tuning of one boss. HP and speed come from the stat profile, damage and attack recovery from
/// the weapon's AttackSO, skill cooldowns from each AbilityDefinition.
/// </summary>
[CreateAssetMenu(fileName = "newBossData", menuName = "Data/Boss Data/Base Data")]
public class BossData : CharacterData
{
    [Header("Attack range (value = DEX × multiplier)")]
    [Tooltip("The boss attacks when the player is at most this far.")]
    [SerializeField, Min(0f)] private float maxRangeMultiplier = 0.5f;
    [Tooltip("Near edge of the attack range. The boss approaches to the middle of min and max.")]
    [SerializeField, Min(0f)] private float minRangeMultiplier = 0.2f;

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
    [Tooltip("Data used after the phase change: its tuning, summon and skills. Stats, weapon and Animator stay those of the first data. Empty keeps this data.")]
    [SerializeField] private BossData nextPhaseData;

    [Header("Skills")]
    [SerializeField] private AbilityDefinition summon;
    [Tooltip("The summon also waits until this many of the Skills are off cooldown.")]
    [SerializeField, Min(0)] private int readySkillsForSummon = 2;
    [Tooltip("Skills used in turn, in this order, while the summon is on cooldown. Any number, each one once, without the summon.")]
    [SerializeField] private List<AbilityDefinition> skills = new List<AbilityDefinition>();
    [Tooltip("Seconds from the start of one skill or summon to the next: a random value between min and max.")]
    [SerializeField, Min(0f)] private float skillIntervalMin = 3f;
    [SerializeField, Min(0f)] private float skillIntervalMax = 5f;
    [Tooltip("None of the Skills when the player is closer than this. The far limit is the attack range.")]
    [SerializeField, Min(0f)] private float skillMinDistance = 3f;

    /// <summary>Farthest attack distance in world units: the boss's DEX × multiplier.</summary>
    public float MaxRange(float dexterity) => dexterity * maxRangeMultiplier;
    /// <summary>Near edge of the attack range: the boss's DEX × multiplier.</summary>
    public float MinRange(float dexterity) => dexterity * minRangeMultiplier;
    public float RetreatDistance => retreatDistance;
    public float RangeHoldZone => rangeHoldZone;
    public float TeleportTriggerDistance => teleportTriggerDistance;
    public float TeleportDistance => teleportDistance;
    public float TeleportCooldown => teleportCooldown;
    public float TeleportRecovery => teleportRecovery;
    public float TeleportTimeout => teleportTimeout;
    public float PhaseChangeHealthRatio => phaseChangeHealthRatio;
    public float PhaseChangeDuration => phaseChangeDuration;
    public BossData NextPhaseData => nextPhaseData;
    public AbilityDefinition Summon => summon;
    public int ReadySkillsForSummon => readySkillsForSummon;
    public IReadOnlyList<AbilityDefinition> Skills => skills;
    public float SkillIntervalMin => skillIntervalMin;
    public float SkillIntervalMax => skillIntervalMax;
    public float SkillMinDistance => skillMinDistance;
}
