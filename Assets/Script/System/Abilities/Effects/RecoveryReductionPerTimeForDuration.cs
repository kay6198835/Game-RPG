using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Abilities/Effects/Recovery - Reduction Per Time For Duration")]
public class RecoveryReductionPerTimeForDuration : StatsEffectBase
{
    [SerializeField] private float perTime;
    [Range(1, 10)]
    [SerializeField] private int timeCount;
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
        // B6: one tick now, then every perTime seconds, timeCount ticks in all (duration = perTime x timeCount).
        // A refresh by the same skill extends the end and keeps the tick phase. perTime <= 0 is ignored.
        effectReceiver.ApplyStatus(new StatusRequest
        {
            Effect = this,
            StatusType = statusType,
            TickModifiers = statModifierGroup,
            TickInterval = perTime,
            Duration = perTime * timeCount,
            Context = context,
        });
    }
}
