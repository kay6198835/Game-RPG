using UnityEngine;

/// <summary>Boss weapon: the shared attack lifecycle plus the recovery between attacks.</summary>
public class BossWeaponHolder : WeaponHolderBase<BossCore>
{
    private float nextAttackTime;

    public bool IsAttackReady => CanAttack() && Time.time >= nextAttackTime;

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        nextAttackTime = 0f;
    }

    /// <summary>Starts the recovery (AttackSO.attackRate of the stage played).</summary>
    public void FinishAttack()
    {
        float recovery = weapon != null && weapon.CurrentStage != null ? weapon.CurrentStage.attackRate : 0f;
        nextAttackTime = Time.time + recovery;
    }
}
