using System;
using UnityEngine;
[CreateAssetMenu(menuName = "Item SO/Effect/StatModifier/ Adjust Current Stats")]
public class ModifierCurrentStatsEffect : StatModifierEffect
{

    public void OnValidate()
    {
        if (statModifierGroup.GetStatsModifiers != null && statModifierGroup.GetStatsModifiers.Count > 0)
        {
            foreach (var modifier in statModifierGroup.GetStatsModifiers)
            {
                bool isVitalType = Enum.IsDefined(typeof(VitalStatType), (VitalStatType)modifier.TargetStatType);
                if (isVitalType) continue;
                modifier.TargetStatType = StatType.HP;
                Debug.LogWarning($"[{name}] ModifierCurrentStatsEffect has a modifier for {modifier.TargetStatType}, which is not a VitalStatType. This modifier will be ignored.", this);
            }
        }
    }
    public override void Apply(ICharacter target)
    {
        base.Apply(target);
        if (effectReceiver != null)
        {
            effectReceiver.AdjustCurrentStats(statModifierGroup);
        }
    }
}

