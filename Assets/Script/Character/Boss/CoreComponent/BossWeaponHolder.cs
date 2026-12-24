using UnityEngine;

/// <summary>Boss weapon: the shared attack lifecycle plus the recovery between attacks and the attack count.</summary>
public class BossWeaponHolder : WeaponHolderBase<BossCore>
{
    private float nextAttackTime;

    /// <summary>Attacks done since the last rune / meteor cast.</summary>
    public int AttackCount { get; private set; }

    public bool IsAttackReady => CanAttack() && Time.time >= nextAttackTime;

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        nextAttackTime = 0f;
        AttackCount = 0;
    }

    /// <summary>Counts the attack and starts its recovery (AttackSO.attackRate of the stage played).</summary>
    public void FinishAttack()
    {
        AttackCount++;
        float recovery = weapon != null && weapon.CurrentStage != null ? weapon.CurrentStage.attackRate : 0f;
        nextAttackTime = Time.time + recovery;
    }

    public void ResetAttackCount() => AttackCount = 0;
}
