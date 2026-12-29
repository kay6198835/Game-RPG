using UnityEngine;

/// <summary>
/// Approach, retreat and teleport, picked by BossInput. The boss always faces the player. A teleport runs to its
/// end: only death stops it. Teleport clip: OnAction on the frame the boss is gone, End on the last frame.
/// </summary>
public class BossMoveState : BossBasicState
{
    private static readonly int IsMoveBackHash = Animator.StringToHash("IsMoveBack");
    private static readonly int TeleportHash = Animator.StringToHash("Teleport");

    private BossNegativeReceiver receiver;
    private bool isTeleporting;
    private bool hasTeleported;
    private float teleportStartTime;
    private bool isMoveBack;

    public BossMoveState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        boss.Core.GetCoreComponent(out receiver);
        isTeleporting = false;
        isMoveBack = false;
        boss.Anim.SetBool(IsMoveBackHash, false);
        TryBeginTeleport();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (input.IsDeath)
        {
            stateMachine.ChangeState(boss.DeathState);
            return;
        }
        if (isTeleporting)
        {
            UpdateTeleport();
            return;
        }
        if (input.IsPhaseChange)
        {
            stateMachine.ChangeState(boss.PhaseChangeState);
            return;
        }
        if (TryBeginTeleport() || TryStartAction()) return;

        switch (input.MoveCommand)
        {
            case BossMoveCommand.Approach:
                movement.ChaseToTarget();
                break;
            case BossMoveCommand.Retreat:
                movement.FleeTarget();
                break;
            default:
                stateMachine.ChangeState(boss.IdleState);
                return;
        }
        movement.MoveToNodeTarget();
        FaceAim();
        if (isMoveBack == movement.IsMoveBack) return;
        isMoveBack = movement.IsMoveBack;
        boss.Anim.SetBool(IsMoveBackHash, isMoveBack);
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        if (!isTeleporting) movement.MoveForwardToTarget();
    }

    public override void AnimationOnAction()
    {
        base.AnimationOnAction();
        if (isTeleporting) Relocate();
    }

    public override void Exit()
    {
        if (isTeleporting)
        {
            isTeleporting = false;
            receiver.InvicisibleHurtbox(false);
            boss.Anim.SetBool(TeleportHash, false);
        }
        movement.Stop();
        base.Exit();
    }

    private bool TryBeginTeleport()
    {
        if (!input.IsTeleport || !movement.IsTeleportReady) return false;
        isTeleporting = true;
        hasTeleported = false;
        teleportStartTime = Time.time;
        Status = StatusAnimation.None;
        movement.BeginTeleport();
        receiver.InvicisibleHurtbox(true);
        FaceAim();
        boss.Anim.SetBool(TeleportHash, true);
        return true;
    }

    private void UpdateTeleport()
    {
        bool timedOut = Time.time - teleportStartTime >= boss.Data.TeleportTimeout;
        if (Status != StatusAnimation.End && !timedOut) return;
        Relocate();
        boss.IdleState.StandOnEnter(boss.Data.TeleportRecovery);
        stateMachine.ChangeState(boss.IdleState);
    }

    private void Relocate()
    {
        if (hasTeleported) return;
        hasTeleported = true;
        movement.TeleportAway();
    }
}
