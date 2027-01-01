using UnityEngine;

public class EntityNegativeReciver : NegativeReceiverBase<EntityCore>
{
    // Shared by all enemies: each query is read to the end before the next hit can start one.
    private static readonly Collider2D[] allyHits = new Collider2D[32];

    [Tooltip("Layer of the enemy hurtboxes alerted when this enemy is hit.")]
    [SerializeField] private LayerMask allyMask;

    private EntityUIController entityUIController;
    private EntityMovement entityMovement;
    private EntityInput entityInput;

    protected override void Start()
    {
        base.Start();
        Core.GetCoreComponent(out entityUIController);
        Core.GetCoreComponent(out entityMovement);
        Core.GetCoreComponent(out entityInput);
    }

    protected override void OnHit(Vector2 attackPosition) => NotifyAllies(attackPosition);

    /// <summary>Sends the idle enemies within ALERT_RADIUS to the attacker's position.</summary>
    private void NotifyAllies(Vector2 attackPosition)
    {
        if (EnemyManager.Instance == null) return;
        // A path ends at a cell center; a raw position would never count as reached.
        Node node = EnemyManager.Instance.GetNodeByPositionWorld(attackPosition);
        if (node == null) return;

        int count = Physics2D.OverlapCircleNonAlloc(
            Core.Entity.transform.position, GameConstants.SettingStats.ALERT_RADIUS, allyHits, allyMask);
        for (int i = 0; i < count; i++)
        {
            if (allyHits[i].TryGetComponent(out EntityNegativeReciver ally) && ally != this)
                ally.ReceiveAlert(node.WorldPosition);
        }
    }

    // Only stores the point; EntityBasicState changes state on its next update. Never passed on to others.
    private void ReceiveAlert(Vector2 point)
    {
        if (entityInput == null || entityInput.IsDeath || entityInput.IsLockTarget || entityInput.IsTakeDamage) return;
        // Attack, ability, take damage and death are not basic states.
        if (Core.Entity.StateMachine.CurrentState is not EntityBasicState) return;
        entityInput.SetInvestigatePoint(point);
    }

    protected override void OnDamaged(float finalDamage, Vector2 attackPosition)
    {
        base.OnDamaged(finalDamage, attackPosition);
        // NEED CHECK: removed — EntityUIController now redraws on IVitalComponent.CurrentStatsChanged.
        //entityUIController.UpdateUIHealth(UpdateUIHealth());
        entityMovement.SetPositionToCheck(attackPosition);
    }

    public float UpdateUIHealth()
    {
        return vital.GetCurrentStatValue(VitalStatType.HP) / stats.GetStatValue(StatType.HP);
    }    
}
