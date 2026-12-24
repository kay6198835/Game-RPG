using UnityEngine;

/// <summary>Boss hurtbox: no damage while invulnerable, never knocked back.</summary>
public class BossNegativeReceiver : NegativeReceiverBase<BossCore>
{
    private BossInput bossInput;

    protected override void Start()
    {
        base.Start();
        Core.GetCoreComponent(out bossInput);
    }

    protected override float Mitigate(float amountDamage, StatType defenseType = StatType.Defense)
    {
        return bossInput.IsInvulnerable ? 0f : base.Mitigate(amountDamage, defenseType);
    }

    // The base applies the knockback here.
    protected override void OnDamaged(float finalDamage, Vector2 attackPosition)
    {
    }
}
