using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerBasicState
{
    public PlayerIdleState(Player player, string animBoolName) : base(player, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        playerMovement.SetVeclocity(Vector2.zero);
    }

    // Idle keeps the facing of the previous state (last move, dash, attack or hit); it does not follow the mouse.
    public override void LogicUpdate()
    {
        if (inputHandler.MoveVector != Vector2.zero)
        {
            stateMachine.ChangeState(player.MoveState);
            return;
        }
        base.LogicUpdate();
    }
}
