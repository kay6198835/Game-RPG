using UnityEngine;

public abstract class ItemEffectDefinitionSO : ScriptableObject
{
    public abstract void Apply(ICharacter target);
}
