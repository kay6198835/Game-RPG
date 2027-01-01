using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EntityMoveState : EntityBasicState
{
    protected float moveTime;
    protected float moveDurationTime;
    protected Vector2 directionMoveVector;
    private float time;
    private float distance;
    private bool wasLocked;

    public EntityMoveState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {

    }
    public override void Enter()
    {
        base.Enter();
        moveDurationTime = entityData.MoveDurationTime(entityStats != null ? entityStats.GetStatValue(StatType.STR) : 0f);
        moveTime = startTime + moveDurationTime;
        wasLocked = false;
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
        switch (decision.Behavior)
        {
            case EntityBehavior.Patrol:
                time += Time.deltaTime;
                if (wasLocked || time >= 10)
                {
                    time = 0;
                    stateMachine.ChangeState(entity.IdleState);
                    return;
                }
                entityMovement.ToRandomPosition();
                break;
            case EntityBehavior.Flee:
                entityMovement.FleeTarget();
                break;
            default:
                entityMovement.ChaseToTarget();
                break;
        }
        wasLocked = decision.Behavior != EntityBehavior.Patrol;
        entityMovement.MoveToNodeTarget();
    }
    public override void DoChecks()
    {
        base.DoChecks();
    }
    public override void PhysicsUpdate()
    {
        if (entityMovement != null) entityMovement.MoveForwardToTarget();
    }
    public override void Exit()
    {
        entityMovement.StopMove();
        base.Exit();
    }
}
