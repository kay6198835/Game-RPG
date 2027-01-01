using System.Collections.Generic;

/// <summary>
/// Picks the next skill of a boss: the one unused for the longest time, in list order while none has been used. A skill
/// skipped for its cooldown or distance keeps its turn, so it comes as soon as it can be used.
/// When only its cost is missing, nothing is picked: the boss saves up instead of spending on a cheaper skill.
/// </summary>
public class BossSkillRotation
{
    // Per skill, the number of the cast that used it last; 0 = never.
    private readonly List<int> lastUse = new List<int>();
    private int useCount;

    public void Reset()
    {
        lastUse.Clear();
        useCount = 0;
    }

    public void MarkUsed(IReadOnlyList<BossSkill> skills, AbilityDefinition ability)
    {
        Fit(skills.Count);
        for (int i = 0; i < skills.Count; i++)
        {
            if (skills[i].Ability != ability) continue;
            lastUse[i] = ++useCount;
            return;
        }
    }

    /// <summary>Null when no skill can be used at this distance now, or while saving up. readyCount ignores the distance.</summary>
    public AbilityDefinition Pick(IReadOnlyList<BossSkill> skills, float distance, float attackRange,
        BossAbilityHolder abilityHolder, out int readyCount)
    {
        Fit(skills.Count);
        readyCount = 0;
        int picked = -1;
        for (int i = 0; i < skills.Count; i++)
        {
            if (!abilityHolder.IsOffCooldown(skills[i].Ability)) continue;
            if (abilityHolder.IsReady(skills[i].Ability)) readyCount++;
            if (!skills[i].IsInReach(distance, attackRange)) continue;
            if (picked < 0 || lastUse[i] < lastUse[picked]) picked = i;
        }
        return picked >= 0 && abilityHolder.IsReady(skills[picked].Ability) ? skills[picked].Ability : null;
    }

    private void Fit(int count)
    {
        while (lastUse.Count < count) lastUse.Add(0);
    }
}
