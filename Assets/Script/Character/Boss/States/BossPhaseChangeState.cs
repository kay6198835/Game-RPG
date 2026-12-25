using UnityEngine;

/// <summary>
/// The boss stands still and invulnerable for BossData.PhaseChangeDuration, then switches to the data of the next
/// phase. Takes no command. Entered from Idle or Move, so an attack, a skill or a teleport always ends first.
/// </summary>
public class BossPhaseChangeState : BossState
{
    private float endTime;

    // A controller without a phase change clip hovers with the Idle one.
    protected override string AnimBoolName => boss.HasPhaseChangeClip ? animBoolName : GameConstants.AnimationName.IDLE;

    public BossPhaseChangeState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        movement.Stop();
        endTime = Time.time + boss.Data.PhaseChangeDuration;
        input.SetInvulnerable(true);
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
        if (Time.time < endTime) return;

        input.CompletePhaseChange();
        boss.ApplyNextPhaseData();
        // The first summon of the new phase comes at once; the full cooldown runs from that cast.
        abilityHolder.ResetCooldown(boss.Data.SummonSlot);
        // Idle reads its first command next frame: one given for the old phase's slots is never used.
        stateMachine.ChangeState(boss.IdleState);
    }

    public override void Exit()
    {
        input.SetInvulnerable(false);
        base.Exit();
    }
}
