using UnityEngine;

public enum BossAction
{
    Stand,
    Summon,
    Teleport,
    Skill,
    Approach,
    Attack,
    Retreat
}

/// <summary>What BossAnalyz sees this frame. Distances are in world units.</summary>
public struct BossSituation
{
    public float Distance;
    /// <summary>No wall between the boss and the player.</summary>
    public bool HasClearLine;

    public bool IsSummonReady;
    /// <summary>The summon is off cooldown but its cost is missing: no skill may spend it.</summary>
    public bool IsSavingForSummon;
    /// <summary>All skills of the phase, the summon not included.</summary>
    public int SkillCount;
    public int ReadySkillCount;
    public int ReadySkillsForSummon;
    /// <summary>The skill whose turn it is can be used at this distance.</summary>
    public bool HasSkillInReach;
    /// <summary>The rest after the last skill or summon is over.</summary>
    public bool IsSkillIntervalOver;
    public bool IsTeleportReady;
    public bool IsAttackReady;

    public float TeleportTriggerDistance;
    public float AttackRange;
    public float RangeHoldZone;
}

/// <summary>The priority list of a boss, without scene access so it can be unit tested. First match wins.</summary>
public static class BossDecision
{
    public static BossAction Choose(in BossSituation s)
    {
        if (s.IsSkillIntervalOver && s.IsSummonReady && s.ReadySkillCount >= Mathf.Min(s.ReadySkillsForSummon, s.SkillCount))
            return BossAction.Summon;
        if (s.IsTeleportReady && s.Distance < s.TeleportTriggerDistance) return BossAction.Teleport;
        // Skills ignore walls on purpose: only the weapon attack needs a clear line.
        if (s.IsSkillIntervalOver && !s.IsSummonReady && !s.IsSavingForSummon && s.HasSkillInReach) return BossAction.Skill;
        if (s.Distance > s.AttackRange || !s.HasClearLine) return BossAction.Approach;
        if (s.IsAttackReady) return BossAction.Attack;
        return s.Distance < s.AttackRange - s.RangeHoldZone ? BossAction.Retreat : BossAction.Stand;
    }
}
