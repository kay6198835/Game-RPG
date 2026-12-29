using System.Collections.Generic;

/// <summary>
/// Enemy Abilities v2 owner — same AbilityDefinitions and runtime as the player, bindings from EntityData
/// (CharacterData), tried in list order; their Slot is not used. Optional: add it to an enemy prefab. Not registered in VContainer; Pool.Spawn() injects it.
/// </summary>
public class EntityAbilityHolder : AbilityHolderBase<EntityCore>
{
    protected override void EquipAbilities()
    {
        List<AbilityBinding> bindings = Core.Data.AbilityBindings;
        for (int i = 0; i < bindings.Count; i++)
        {
            if (bindings[i].Ability != null) AddAbility(bindings[i].Ability);
        }
    }

    /// <summary>Selects the first equipped ability, in list order, that can start now.</summary>
    public bool TryDoAnyAbility()
    {
        for (int i = 0; i < _abilities.Count; i++)
        {
            if (TrySelect(_abilities[i])) return true;
        }
        return false;
    }
}
