using UnityEngine;

/// <summary>
/// Hit from out of view: walk straight to EntityInput.InvestigatePoint (picked by EntityTakeDamageState along
/// the hit direction). Sees the player on the way → lock, and EntityDecision picks the next state; arrives or the path fails → Idle.
/// Plays the Move animation.
/// </summary>
public class EntityInvestigateState : EntityBasicState
{
    public EntityInvestigateState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        entityMovement.StopMove();
        entityMovement.MoveTo(entityInput.InvestigatePoint);
    }

    public override void LogicUpdate()
    {
        // Death, take-damage and decision transitions, facing.
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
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
