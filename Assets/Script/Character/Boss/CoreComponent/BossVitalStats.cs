using UnityEngine;

/// <summary>
/// Boss current stats. While the boss is invulnerable nothing lowers its HP, damage over time included. In phase 1
/// the HP stops at the phase change threshold, so a boss busy with an attack cannot die before it has changed phase.
/// </summary>
// IVitalComponent is listed again on purpose: VitalStatsBase.Reduction is not virtual, and re-implementing the
// interface is what sends calls made through it (hurtbox, effects, ability costs) to the method below.
public class BossVitalStats : VitalStatsBase<BossCore>, IVitalComponent<BossCore>, IRegenResource<BossCore>
{
    // Float error must not leave the boss just above the threshold: it could neither change phase nor die.
    private const float ThresholdTolerance = 0.01f;

    private const float ManaRegenInterval = 1f;

    private BossInput bossInput;
    private float nextManaRegenTime;

    /// <summary>Mana only. Called by BossAliveState: the boss is attacking or casting most of the fight.</summary>
    public void Regenning()
    {
        if (statHandler == null || Time.time < nextManaRegenTime) return;
        nextManaRegenTime = Time.time + ManaRegenInterval;
        float regen = statHandler.GetStatValue(StatType.ManaRegen);
        if (regen <= 0f || GetCurrentStatValue(VitalStatType.Mana) >= statHandler.GetStatValue(StatType.Mana)) return;
        Recovery(VitalStatType.Mana, regen * ManaRegenInterval);
    }

    /// <summary>HP is down to the threshold and the phase change has not been done yet.</summary>
    public bool HasReachedPhaseChange
    {
        get
        {
            float floor = PhaseChangeFloor;
            return floor > 0f && GetCurrentStatValue(VitalStatType.HP) <= floor + ThresholdTolerance;
        }
    }

    public new void Reduction(VitalStatType vitalStatType, float amount)
    {
        if (vitalStatType == VitalStatType.HP)
        {
            if (IsInvulnerable) return;
            amount = LimitToFloor(GetCurrentStatValue(VitalStatType.HP), amount, PhaseChangeFloor);
            if (amount <= 0f) return;
        }
        base.Reduction(vitalStatType, amount);
    }

    /// <summary>The part of the damage that does not take HP below the floor.</summary>
    public static float LimitToFloor(float current, float amount, float floor)
    {
        return Mathf.Min(amount, Mathf.Max(0f, current - floor));
    }

    private bool IsInvulnerable => BossInput != null && BossInput.IsInvulnerable;

    // 0 = no limit: phase 2, or a boss with a single phase.
    private float PhaseChangeFloor
    {
        get
        {
            BossData data = Core.Boss.Data;
            if (data == null || data.NextPhaseData == null || BossInput == null || BossInput.Phase != 1) return 0f;
            return statHandler.GetStatValue(StatType.HP) * data.PhaseChangeHealthRatio;
        }
    }

    private BossInput BossInput
    {
        get
        {
            if (bossInput == null) Core.GetCoreComponent(out bossInput);
            return bossInput;
        }
    }
}
