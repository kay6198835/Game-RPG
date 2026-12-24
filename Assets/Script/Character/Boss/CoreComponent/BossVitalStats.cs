/// <summary>
/// Boss current stats. While the boss is invulnerable nothing lowers its HP, damage over time included.
/// </summary>
// IVitalComponent is listed again on purpose: VitalStatsBase.Reduction is not virtual, and re-implementing the
// interface is what sends calls made through it (hurtbox, effects, ability costs) to the method below.
public class BossVitalStats : VitalStatsBase<BossCore>, IVitalComponent<BossCore>
{
    private BossInput bossInput;

    public new void Reduction(VitalStatType vitalStatType, float amount)
    {
        if (vitalStatType == VitalStatType.HP && IsInvulnerable) return;
        base.Reduction(vitalStatType, amount);
    }

    private bool IsInvulnerable
    {
        get
        {
            if (bossInput == null) Core.GetCoreComponent(out bossInput);
            return bossInput != null && bossInput.IsInvulnerable;
        }
    }
}
