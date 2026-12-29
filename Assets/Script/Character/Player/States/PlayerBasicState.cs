using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBasicState : PlayerAliveState
{
    protected WeaponHolder weaponHolder;
    protected Interactor interactor;
    protected VitalStatsComponent vitalStats;
    protected ResourceReceiver resourceReceiver;
    public PlayerBasicState(Player player, string animBoolName) : base(player, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        player.Core.GetCoreComponent(out weaponHolder);
        player.Core.GetCoreComponent(out interactor);
        player.Core.GetCoreComponent(out vitalStats);
        player.Core.GetCoreComponent(out resourceReceiver);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
        if (inputHandler.IsDash && playerMovement.CanDash)
        {
            stateMachine.ChangeState(player.DashState);
            return;
        }
        if (inputHandler.IsEquip_Unequip)
        {
            if (weaponHolder.FindInteraction())
            {
                stateMachine.ChangeState(player.EquidUnequidState);
                return;
            }
        }
        else if (inputHandler.IsInteractor)
        {
            if (interactor.FindInteraction())
            {
                stateMachine.ChangeState(player.IntertorState);
                return;
            }
        }
        else if (inputHandler.IsResourceReceiver)
        {
            if (resourceReceiver.FindInteraction())
            {
                stateMachine.ChangeState(player.ResourceReceiverState);
                return;
            }
        }
        // No weapon, no attack. Abilities are bound on PlayerData and do not need a weapon.
        else if (inputHandler.IsAttack && weaponHolder.Weapon != null && weaponHolder.CanAttack())
        {
            stateMachine.ChangeState(player.AttackState);
            return;
        }
        else if (inputHandler.IsSkill)
        {
            stateMachine.ChangeState(player.AbilityState);
            return;
        }
        else if (inputHandler.IsDash)
        {
            stateMachine.ChangeState(player.DashState);
            return;
        }
        if (inputHandler.IsTakeDamage)
        {
            stateMachine.ChangeState(player.TakeDamageState);
            return;
        }
    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public override void Exit()
    {
        base.Exit();
        weaponHolder = null;
        interactor = null;
        vitalStats = null;
        resourceReceiver = null;
    }
}
