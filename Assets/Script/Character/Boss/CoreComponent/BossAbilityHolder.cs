using System.Collections.Generic;

/// <summary>
/// Boss abilities: the summon and skills of the current phase's BossData, any number of them, found by their AbilityDefinition.
/// </summary>
public class BossAbilityHolder : AbilityHolderBase<BossCore>
{
    protected override void EquipAbilities()
    {
        if (Core.Data is not BossData data) return;
        AddOnce(data.Summon);
        IReadOnlyList<BossSkill> skills = data.Skills;
        for (int i = 0; i < skills.Count; i++) AddOnce(skills[i].Ability);
    }

    /// <summary>
    /// The ability is off cooldown and affordable. Unlike TryDoAbility() it selects nothing and leaves the Animator
    /// alone, so it can be asked every frame. Ability Conditions are only checked by TryDoAbility().
    /// </summary>
    public bool IsReady(AbilityDefinition definition)
    {
        if (!IsOffCooldown(definition)) return false;
        var costs = definition.Costs;
        for (int i = 0; costs != null && i < costs.Count; i++)
        {
            if (costs[i] != null && costs[i].value > GetCurrentStatValue(costs[i].statType)) return false;
        }
        return true;
    }

    /// <summary>The boss has the ability and it is off cooldown, affordable or not.</summary>
    public bool IsOffCooldown(AbilityDefinition definition)
    {
        AbilityInstance ability = Find(definition);
        return ability != null && ability.CooldownRemaining <= 0f;
    }

    public bool TryDoAbility(AbilityDefinition definition) => TrySelect(Find(definition));

    /// <summary>Makes the ability ready now. Call it between two actions, not while it is being cast.</summary>
    public void ResetCooldown(AbilityDefinition definition) => Find(definition)?.ResetCooldown();

    private void AddOnce(AbilityDefinition definition)
    {
        if (definition != null && Find(definition) == null) AddAbility(definition);
    }

    private AbilityInstance Find(AbilityDefinition definition)
    {
        for (int i = 0; i < _abilities.Count; i++)
        {
            if (_abilities[i].Definition == definition) return _abilities[i];
        }
        return null;
    }
}
