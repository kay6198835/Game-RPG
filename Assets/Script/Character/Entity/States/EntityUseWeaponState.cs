using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityUseWeaponState : EntityAliveState
{
    public EntityUseWeaponState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        entityMovement.StopMove();
        entity.Anim.SetFloat(GameConstants.AnimationName.Parameter.DIRECTION, entityInput.DirectionLook);
    }
    public override void Exit()
    {
        // The weapon stage or the ability's AnimatorOverride replaced the controller; restore the enemy's own.
        // NEED CHECK: was entityData.Aima.
        entity.Anim.runtimeAnimatorController = entityData.animationController;
        base.Exit();
    }

    // The attack or ability plays to its end first; the subclass evaluates once before it leaves.
    protected override void UpdateDecision()
    {
    }
}
