using UnityEngine;

/// <summary>
/// Base of every state except Death: leaves for DeathState as soon as the input reports the death, and ticks
/// the ability cooldowns and the statuses, so they run in every state.
/// A subclass that keeps working after base.LogicUpdate() must first check that it is still the current state.
/// </summary>
public abstract class EntityAliveState : EntityState
{
    protected EntityInput entityInput;
    protected EntityMovement entityMovement;
    protected EntityAbilityHolder abilityHolder;
    protected EntityEffectReceiver effectReceiver;

    protected EntityAliveState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        entity.Core.GetCoreComponent(out entityInput);
        entity.Core.GetCoreComponent(out entityMovement);
        entity.Core.GetCoreComponent(out abilityHolder);
        entity.Core.GetCoreComponent(out effectReceiver);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        // Before the death check: a lethal tick ends the state in the same frame.
        effectReceiver.ProcessStatuses();
        if (entityInput.IsDeath)
        {
            stateMachine.ChangeState(entity.DeathState);
            return;
        }
        // Optional component: not every enemy has abilities.
        if (abilityHolder != null) abilityHolder.Processing();
    }

    // Already locked: keep chasing. Otherwise turn the view toward the hit and look:
    // seen → lock and chase; blocked by an obstacle → Idle; out of view → investigate along the hit
    // direction, or Idle when no straight walkable point exists (see EntityMovement.TryPickInvestigatePoint).
    protected EntityState NextStateAfterHit(EntityFindTarget entityFindTarget)
    {
        if (entityInput.IsLockTarget || entityFindTarget == null) return entity.MoveState;

        entityInput.FaceHitDirection();
        entityFindTarget.DistanceToPlayer();
        switch (entityFindTarget.CheckView())
        {
            case EntityFindTarget.ViewResult.Seen:
                entityInput.SetLockTarget(true);
                return entity.MoveState;
            case EntityFindTarget.ViewResult.Blocked:
                return entity.IdleState;
        }

        float distance = entityData.InvestigateDistance(entityFindTarget.MaxRange);
        // MinRange can be 0 (Assasin): never investigate less than one grid cell.
        float minDistance = Mathf.Max(entityFindTarget.MinRange, 1f);
        if (entityMovement.TryPickInvestigatePoint(entityInput.DirectionIsAttakedVector, distance, minDistance, out Vector2 point))
        {
            entityInput.SetInvestigatePoint(point);
            return entity.InvestigateState;
        }
        return entity.IdleState;
    }

    public override void Exit()
    {
        base.Exit();
        entityInput = null;
        entityMovement = null;
        abilityHolder = null;
        effectReceiver = null;
    }
}
