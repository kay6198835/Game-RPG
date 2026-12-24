using System;
using UnityEngine;

/// <summary>
/// Boss abilities. Cooldowns tick here every frame, so boss states must not call Processing() themselves.
/// </summary>
public class BossAbilityHolder : AbilityHolderBase<BossCore>
{
    private readonly float[] blockedUntil = new float[Slots.Length];

    private void Update()
    {
        Processing();
    }

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        Array.Clear(blockedUntil, 0, blockedUntil.Length);
    }

    /// <summary>
    /// The slot is off cooldown and affordable. Unlike TryDoAbility() it selects nothing and leaves the Animator
    /// alone, so it can be asked every frame. Ability Conditions are only checked by TryDoAbility().
    /// </summary>
    public bool IsReady(AbilitySlot slot)
    {
        if (Time.time < blockedUntil[(int)slot]) return false;
        if (!_equipped.TryGetValue(slot, out AbilityInstance ability) || ability.CooldownRemaining > 0f) return false;
        var costs = ability.Definition.Costs;
        for (int i = 0; costs != null && i < costs.Count; i++)
        {
            if (costs[i] != null && costs[i].value > GetCurrentStatValue(costs[i].statType)) return false;
        }
        return true;
    }

    /// <summary>Makes the slot wait its full cooldown from now, without using it.</summary>
    public void RestartCooldown(AbilitySlot slot)
    {
        if (!_equipped.TryGetValue(slot, out AbilityInstance ability)) return;
        blockedUntil[(int)slot] = Time.time + ability.Definition.Cooldown;
    }
}
