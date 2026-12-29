using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// An effect that decides <b>who is hit</b> — spawn, area, wave, self (GDD AB-E15). Only a Delivery
/// goes in <see cref="AbilityDefinition.Effects"/>. Its <see cref="SubEffects"/> are Payloads (what happens
/// to the character that was hit) or other Deliveries (a chain, e.g. many positions → an area at each).
/// Never put a Delivery in its own chain: it would spawn forever.
/// </summary>
public abstract class DeliveryEffectBase : AbilityEffectDefinition
{
    // NEED CHECK: 2026-11-26 — moved here from AbilityEffectDefinition with the same name, so existing
    // spawn effect assets keep their list (GDD AB-E16).
    [SerializeField] protected List<AbilityEffectDefinition> SubEffects = new();

    /// <summary>
    /// Runs every SubEffect in list order. Without a <see cref="AbilityContext.Target"/> only the Deliveries
    /// run: a Payload needs a character. SubEffects skip TryCast and are never charged (AB-E6).
    /// </summary>
    protected void ApplyOnHitEffects(AbilityContext currentContext)
    {
        if (currentContext == null || SubEffects == null) return;
        bool hasTarget = currentContext.Target != null;
        for (int i = 0; i < SubEffects.Count; i++)
        {
            if (SubEffects[i] == null) continue;
            if (!hasTarget && SubEffects[i] is not DeliveryEffectBase) continue;
            SubEffects[i].Apply(currentContext);
        }
    }
}
