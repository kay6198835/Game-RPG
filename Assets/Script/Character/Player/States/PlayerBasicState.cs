using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBasicState : PlayerState
{
    protected WeaponHolder weaponHolder;
    protected Interactor interactor;
    protected AbilityHolder abilityHolder;
    protected IRegenResource<Core> regenResource;
    protected PlayerInputHandler inputHandler;
    protected PlayerMovement playerMovement;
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
        player.Core.GetCoreComponent(out abilityHolder);
        player.Core.TryGetCapability(out regenResource);
        player.Core.GetCoreComponent(out inputHandler);
        player.Core.GetCoreComponent(out playerMovement);
        player.Core.GetCoreComponent(out vitalStats);
        player.Core.GetCoreComponent(out resourceReceiver);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        // NEED CHECK: 2026-11-05 — death is read from the input flag, first, no longer from VitalStatsComponent HP.
        if (inputHandler.IsDeath)
        {
            stateMachine.ChangeState(player.DeathState);
            return;
        }
        if (inputHandler.IsDash && playerMovement.CanDash)
        {
            stateMachine.ChangeState(player.DashState);
            return;
        }
        abilityHolder.Processing();
        regenResource.Regenning();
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
        else if (inputHandler.IsAttack && weaponHolder.Weapon != null && weaponHolder.CanAttack() && weaponHolder.IsAttackReady)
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
        abilityHolder = null;
        inputHandler = null;
        playerMovement = null;
        vitalStats = null;
        resourceReceiver = null;
        regenResource = null;
    }
}
