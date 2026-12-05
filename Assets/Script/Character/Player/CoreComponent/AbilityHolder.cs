// Registered in GameLifetimeScope by this concrete type; the [Inject] Construct lives on the base.
// Bindings are authored on PlayerData (CharacterData); the serialized list on this component is overwritten.
using UnityEngine;

public class AbilityHolder : AbilityHolderBase<Core>
{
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
