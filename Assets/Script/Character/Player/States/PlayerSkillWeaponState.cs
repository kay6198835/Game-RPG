using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkillWeaponState : PlayerUseWeaponState
{
    private int stateIndex;
    public PlayerSkillWeaponState(Player player, string animBoolName) : base(player, animBoolName)
    {

    }

    public override void Enter()
    {
        base.Enter();
        stateIndex = 0;
        AbilityDefinition ability = abilityHolder.CurrentDefinition;
        player.Anim.speed = ability != null ? ability.CastSpeed : 1f;
        player.Anim.SetFloat(GameConstants.AnimationName.Parameter.STATE_SKILL, stateIndex);
        player.Anim.SetBool(GameConstants.AnimationName.Parameter.DO_ABILITY, false);
    }

    public override void AnimationStart()
    {
        base.AnimationStart();
    }

    public override void AnimationOnAction()
    {
        base.AnimationOnAction();
        // DoAB opens Cast -> Do; it must stay closed until Cast's own OnAction has run.
        switch (abilityHolder.CurrentAbilityState)
        {
            case AbilityState.Start: player.Anim.SetBool(GameConstants.AnimationName.Parameter.DO_ABILITY, false); break;
            case AbilityState.Cast: player.Anim.SetBool(GameConstants.AnimationName.Parameter.DO_ABILITY, !abilityHolder.IsHolding); break;
        }
        abilityHolder.HandleInput();
        Status = StatusAnimation.OffActivate;
    }

    public override void AnimationEnd()
    {
        base.AnimationEnd();
        switch (abilityHolder.CurrentAbilityState)
        {
            case AbilityState.Do:
                //base.LogicUpdate();
                break;
            case AbilityState.Exit:
                base.LogicUpdate();
                break;
        }
    }

    override public void LogicUpdate()
    {
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
        if (abilityHolder.CurrentAbilityState == AbilityState.Exit) TryCancel();
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public override void Exit()
    {
        player.Anim.speed = 1f;
        base.Exit();
    }
}
