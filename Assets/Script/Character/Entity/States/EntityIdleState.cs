using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityIdleState : EntityBasicState
{
    private float idleTime;
    private float idleDurationTime;

    public EntityIdleState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {

    }
    public override void Enter()
    {
        base.Enter();
        // Idle can be left by a hit without reaching the timer reset below; start each visit from zero
        // so the look-around after a hit lasts the full IdleDurationTime.
        idleTime = 0f;
        idleDurationTime = entityData.IdleDurationTime(entityStats != null ? entityStats.GetStatValue(StatType.STR) : 0f);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
        if (entityFindTarget.HasTarget)
        {
            // Face the player while waiting, so the next attack and the view cone do not point at the last waypoint.
            entityInput.SetTarget(entityInput.TargetPosition());
            return;
        }
        idleTime += Time.deltaTime;
        if (idleTime >= idleDurationTime) stateMachine.ChangeState(entity.MoveState);
    }
}
