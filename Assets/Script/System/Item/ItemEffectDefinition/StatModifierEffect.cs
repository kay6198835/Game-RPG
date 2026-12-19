using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public abstract class StatModifierEffect : ItemEffectDefinitionSO
{
    [SerializeField] protected StatModifierGroup statModifierGroup;
    protected IEffectReceiver effectReceiver;

    /// <summary>Các modifier món đồ áp lên chỉ số — chỉ đọc, dùng để hiển thị buff/debuff trên UI.</summary>
    public StatModifierGroup StatModifierGroup => statModifierGroup;

    public override void Apply(ICharacter target)
    {
        target.Core.TryGetCapability(out effectReceiver);
    }

}
public enum TypeModifier
{
    Add,
    Subtract,
    Multiply,
    Divide
}