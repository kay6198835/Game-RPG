using UnityEngine;

/// <summary>Hovers in place. Also the stand after a teleport and the invulnerable phase change.</summary>
public class BossIdleState : BossState
{
    private float nextStand;
    private float standUntil;
    private bool isChangingPhase;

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
        isChangingPhase = false;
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
        FaceAim();

        if (!isChangingPhase && input.IsPhaseChange) BeginPhaseChange();
        if (Time.time < standUntil) return;
        if (isChangingPhase) EndPhaseChange();

        if (input.IsTeleport && movement.IsTeleportReady)
        {
            stateMachine.ChangeState(boss.MoveState);
            return;
        }
        if (TryStartAction()) return;
        if (input.MoveCommand != BossMoveCommand.Stand) stateMachine.ChangeState(boss.MoveState);
    }

    public override void Exit()
    {
        if (isChangingPhase) input.SetInvulnerable(false);
        isChangingPhase = false;
        base.Exit();
    }

    private void BeginPhaseChange()
    {
        isChangingPhase = true;
        standUntil = Time.time + boss.Data.PhaseChangeDuration;
        input.SetInvulnerable(true);
        if (boss.Core.TryGetCapability(out BossSummonTracker summons)) summons.SummonElite();
        abilityHolder.RestartCooldown(boss.Data.SummonSlot);
    }

    private void EndPhaseChange()
    {
        isChangingPhase = false;
        input.SetInvulnerable(false);
        input.CompletePhaseChange();
    }
}
