using System;
using UnityEngine;

/// <summary>One skill of a boss and how far the player must be for it.</summary>
[Serializable]
public struct BossSkill
{
    [SerializeField] private AbilityDefinition ability;
    [Tooltip("Not used when the player is closer than this.")]
    [SerializeField, Min(0f)] private float minDistance;
    [Tooltip("Used only when the player is closer than this. 0 = up to the attack range.")]
    [SerializeField, Min(0f)] private float maxDistance;

    public AbilityDefinition Ability => ability;

    public BossSkill(AbilityDefinition ability, float minDistance = 0f, float maxDistance = 0f)
    {
        this.ability = ability;
        this.minDistance = minDistance;
        this.maxDistance = maxDistance;
    }

    public bool IsInReach(float distance, float attackRange)
    {
        if (distance < minDistance) return false;
        return maxDistance > 0f ? distance < maxDistance : distance <= attackRange;
    }
}
