using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityTakeDamageState : EntityDisadvantageState
{
    public override void Enter()
    {
        base.Enter();
        entityMovement.StopMove();
        entity.Anim.SetFloat(GameConstants.AnimationName.Parameter.DIRECTION, entityInput.DirectionIsAttaked);
    }
    public EntityTakeDamageState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
        if (Status == StatusAnimation.EndRangeTrigger)
        {
            stateMachine.ChangeState(NextStateAfterHit());
        }
    }
}
