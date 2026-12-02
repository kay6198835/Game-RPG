using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Abilities/Effects/Recovery - Reduction Stats Effect")]
public class RecoveryReductionStatsEffect : StatsEffectBase
{
    public override void OnValidate()
    {
        if (statModifier.GetStatsModifiers != null && statModifier.GetStatsModifiers.Count > 0)
        {
            foreach (var modifier in statModifier.GetStatsModifiers)
            {
                bool isVitalType = Enum.IsDefined(typeof(VitalStatType), (VitalStatType)modifier.TargetStatType);
                if (isVitalType) continue;
                modifier.TargetStatType = StatType.HP;
                Debug.LogWarning($"[{name}] ModifierCurrentStatsEffect has a modifier for {modifier.TargetStatType}, which is not a VitalStatType. This modifier will be ignored.", this);
            }
        }
        statusType = StatusType.None;
        statusStatsEffect = null;
    }
    protected override void ApplyImpact(IEffectReceiver effectReceiver, StatModifierGroup statModifierGroup, AbilityContext context)
    {
        effectReceiver.AdjustCurrentStats(statModifierGroup, context);
    }
}
