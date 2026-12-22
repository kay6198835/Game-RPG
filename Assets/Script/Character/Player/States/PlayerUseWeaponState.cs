using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUseWeaponState : PlayerState
{
    protected PlayerMovement playerMovement;
    protected PlayerInputHandler inputHandler;
    protected WeaponHolder weaponHolder;
    /// <summary>Cancel window: the rest of the clip may be skipped by dashing or moving. Opened by a subclass.</summary>
    protected bool isCanCancel;
    public PlayerUseWeaponState(Player player, string animBoolName) : base(player, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        isCanCancel = false;
        player.Core.GetCoreComponent(out playerMovement);
        player.Core.GetCoreComponent(out inputHandler);
        player.Core.GetCoreComponent(out weaponHolder);
        playerMovement.SetVeclocity(Vector2.zero);
        player.Anim.SetFloat(GameConstants.AnimationName.Parameter.DIRECTION, inputHandler.DirectionMouse);
    }
    public override void Exit()
    {
        base.Exit();
        playerMovement = null;
        inputHandler = null;
        weaponHolder = null;
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (inputHandler.IsDeath)
        {
            stateMachine.ChangeState(player.DeathState);
            return;
        }
        if (isCanCancel && TryCancel()) return;
        if (Status == StatusAnimation.End)
        {
            if (inputHandler.MoveVector == Vector2.zero)
            {
                stateMachine.ChangeState(player.IdleState);
                return;
            }
            else
            {
                stateMachine.ChangeState(player.MoveState);
                return;
            }
        }
    }

    // Dash first. Moving cancels only when no attack is held or buffered, so it never drops the combo.
    private bool TryCancel()
    {
        PlayerState next = null;
        if (inputHandler.IsDash && playerMovement.CanDash) next = player.DashState;
        else if (inputHandler.MoveVector != Vector2.zero && !inputHandler.IsAttack && !inputHandler.BufferIsAttack)
            next = player.MoveState;
        if (next == null) return false;

        OnCancel();
        stateMachine.ChangeState(next);
        return true;
    }

    /// <summary>Runs just before the state is left through the cancel window.</summary>
    protected virtual void OnCancel() { }
}
