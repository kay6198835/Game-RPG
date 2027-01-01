using UnityEngine;

/// <summary>
/// Walks to EntityInput.InvestigatePoint: along the hit direction after a hit from out of view
/// (EntityAliveState.NextStateAfterHit), or the attacker's position when an ally was hit (EntityNegativeReciver). Sees the player on the way → lock, and EntityDecision picks the next state; arrives or the path fails → Idle.
/// Plays the Move animation.
/// </summary>
public class EntityInvestigateState : EntityBasicState
{
    private Vector2 destination;

    public EntityInvestigateState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        entityMovement.StopMove();
        destination = entityInput.InvestigatePoint;
        entityMovement.MoveTo(destination);
    }

    public override void LogicUpdate()
    {
        // Death, take-damage and decision transitions, facing.
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
        if (entityInput.InvestigatePoint != destination)
        {
            destination = entityInput.InvestigatePoint;
            entityMovement.MoveTo(destination);
        }
        if (entityMovement.PathFailed || entityMovement.HasReachedEnd)
        {
            entity.StateMachine.ChangeState(entity.IdleState);
            return;
        }
        entityMovement.MoveToNodeTarget();
    }

    public override void PhysicsUpdate()
    {
        if (entityMovement != null) entityMovement.MoveForwardToTarget();
    }

    public override void Exit()
    {
        entityMovement.StopMove();
        entityInput.ClearInvestigatePoint();
        base.Exit();
    }
}
