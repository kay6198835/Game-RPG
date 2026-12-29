using System.Collections.Generic;

/// <summary>
/// Boss abilities: the summon and skills of the current phase's BossData, any number of them, found by their
/// AbilityDefinition. Cooldowns tick here every frame, so boss states must not call Processing() themselves.
/// </summary>
public class BossAbilityHolder : AbilityHolderBase<BossCore>
{
    private void Update()
    {
        Processing();
    }

    protected override void EquipAbilities()
    {
        if (Core.Data is not BossData data) return;
        AddOnce(data.Summon);
        IReadOnlyList<AbilityDefinition> skills = data.Skills;
        for (int i = 0; i < skills.Count; i++) AddOnce(skills[i]);
    }

    /// <summary>
    /// The ability is off cooldown and affordable. Unlike TryDoAbility() it selects nothing and leaves the Animator
    /// alone, so it can be asked every frame. Ability Conditions are only checked by TryDoAbility().
    /// </summary>
    public bool IsReady(AbilityDefinition definition)
    {
        AbilityInstance ability = Find(definition);
        if (ability == null || ability.CooldownRemaining > 0f) return false;
        var costs = ability.Definition.Costs;
        for (int i = 0; costs != null && i < costs.Count; i++)
        {
            if (costs[i] != null && costs[i].value > GetCurrentStatValue(costs[i].statType)) return false;
        }
        return true;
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
