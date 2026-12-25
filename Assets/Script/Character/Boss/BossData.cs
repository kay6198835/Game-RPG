using System.Collections.Generic;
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
    [Tooltip("Data used after the phase change: its tuning and Ability Bindings. Stats, weapon and Animator stay those of the first data. Empty keeps this data.")]
    [SerializeField] private BossData nextPhaseData;

    [Header("Skills (slots of Ability Bindings)")]
    [SerializeField] private AbilitySlot summonSlot = AbilitySlot.Primary;
    [Tooltip("The summon also waits until this many skills of the Skill Order are off cooldown.")]
    [SerializeField, Min(0)] private int readySkillsForSummon = 2;
    [Tooltip("Skills used in turn while the summon is on cooldown. Without the summon.")]
    [SerializeField] private List<AbilitySlot> skillOrder = new List<AbilitySlot> { AbilitySlot.Secondary, AbilitySlot.Utility, AbilitySlot.Ultimate };
    [Tooltip("Seconds from the start of one skill or summon to the next: a random value between min and max.")]
    [SerializeField, Min(0f)] private float skillIntervalMin = 3f;
    [SerializeField, Min(0f)] private float skillIntervalMax = 5f;
    [Tooltip("No skill of the Skill Order when the player is closer than this. The far limit is the attack range.")]
    [SerializeField, Min(0f)] private float skillMinDistance = 3f;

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
    public AbilitySlot SummonSlot => summonSlot;
    public int ReadySkillsForSummon => readySkillsForSummon;
    public IReadOnlyList<AbilitySlot> SkillOrder => skillOrder;
    public float SkillIntervalMin => skillIntervalMin;
    public float SkillIntervalMax => skillIntervalMax;
    public float SkillMinDistance => skillMinDistance;
}
