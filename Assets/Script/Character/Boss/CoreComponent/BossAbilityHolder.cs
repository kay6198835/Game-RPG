using UnityEngine;

/// <summary>
/// Boss abilities. Cooldowns tick here every frame, so boss states must not call Processing() themselves.
/// </summary>
public class BossAbilityHolder : AbilityHolderBase<BossCore>
{
    private void Update()
    {
        Processing();
    }

    /// <summary>
    /// The slot is off cooldown and affordable. Unlike TryDoAbility() it selects nothing and leaves the Animator
    /// alone, so it can be asked every frame. Ability Conditions are only checked by TryDoAbility().
    /// </summary>
    public bool IsReady(AbilitySlot slot)
    {
        if (!_equipped.TryGetValue(slot, out AbilityInstance ability) || ability.CooldownRemaining > 0f) return false;
        var costs = ability.Definition.Costs;
        for (int i = 0; costs != null && i < costs.Count; i++)
        {
            if (costs[i] != null && costs[i].value > GetCurrentStatValue(costs[i].statType)) return false;
        }
        return true;
    }

    /// <summary>Makes the slot ready now. Call it between two actions, not while the slot is being cast.</summary>
    public void ResetCooldown(AbilitySlot slot)
    {
        if (!_equipped.TryGetValue(slot, out AbilityInstance ability)) return;
        Equip(new AbilityBinding { Slot = slot, Ability = ability.Definition });
    }
}
