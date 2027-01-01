// Registered in GameLifetimeScope by this concrete type; the [Inject] Construct lives on the base.
// Bindings are authored on PlayerData (CharacterData). AbilitySlot = key and hotbar box, so only the player has slots.
using System;
using System.Collections.Generic;
using UnityEngine;

public class AbilityHolder : AbilityHolderBase<Core>
{
    private readonly Dictionary<AbilitySlot, AbilityInstance> _equipped = new();

    /// <summary>An equipped ability started its cooldown: slot and full duration in seconds. Read by the HUD.</summary>
    public event Action<AbilitySlot, float> AbilityCooldownStarted;

    public override float AbilityHaste => Core.Data is PlayerData data ? data.HastePerInt * BonusIntelligence : 0f;
    public override float ManaCostIncrease => Core.Data is PlayerData data ? data.ManaCostPercentPerInt * BonusIntelligence : 0f;

    // INT above the class base: spent points, items and buffs.
    private float BonusIntelligence =>
        Mathf.Max(0f, GetCurrentStatValue(StatType.INT) - Core.Data.Stats.GetPrimaryBase(StatType.INT));

    protected override void EquipAbilities()
    {
        _equipped.Clear();
        List<AbilityBinding> bindings = Core.Data.AbilityBindings;
        for (int i = 0; i < bindings.Count; i++) Equip(bindings[i]);
    }

    public void Equip(AbilityBinding binding)
    {
        if (binding.Ability == null) return;

        Unequip(binding.Slot);
        AbilitySlot slot = binding.Slot;
        AbilityInstance instance = AddAbility(binding.Ability);
        instance.CooldownStarted += duration => AbilityCooldownStarted?.Invoke(slot, duration);
        _equipped[slot] = instance;
    }

    public void Unequip(AbilitySlot slot)
    {
        if (_equipped.Remove(slot, out AbilityInstance instance)) _abilities.Remove(instance);
    }

    public AbilityInstance GetAbility(AbilitySlot slot)
    {
        _equipped.TryGetValue(slot, out var instance);
        currentAbility = instance;
        if (currentAbility != null) ApplyAnimatorOverride(currentAbility.Definition);
        return instance;
    }

    public bool TryDoAbility(AbilitySlot slot)
    {
        return _equipped.TryGetValue(slot, out var instance) && TrySelect(instance);
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, 0.2f);
    }
}

[System.Serializable]
public class AbilityBinding
{
    public AbilitySlot Slot;
    public AbilityDefinition Ability;
}
