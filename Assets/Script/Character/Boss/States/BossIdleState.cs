using UnityEngine;

/// <summary>Hovers in place. Also the stand after a teleport.</summary>
public class BossIdleState : BossBasicState
{
    private float nextStand;
    private float standUntil;

    public BossIdleState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    /// <summary>The next Enter stands still this long before it takes a command. Call right before ChangeState.</summary>
    public void StandOnEnter(float seconds) => nextStand = seconds;

    public override void Enter()
    {
        base.Enter();
        standUntil = Time.time + nextStand;
        nextStand = 0f;
        if (movement != null) movement.Stop();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (input.IsDeath)
        {
            stateMachine.ChangeState(boss.DeathState);
            return;
        }
        if (input.IsPhaseChange)
        {
            stateMachine.ChangeState(boss.PhaseChangeState);
            return;
        }
        FaceAim();
        if (Time.time < standUntil) return;

        if (input.IsTeleport && movement.IsTeleportReady)
        {
            stateMachine.ChangeState(boss.MoveState);
            return;
        }
        if (TryStartAction()) return;
        if (input.MoveCommand != BossMoveCommand.Stand) stateMachine.ChangeState(boss.MoveState);
    }
}
