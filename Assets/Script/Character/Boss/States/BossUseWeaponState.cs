/// <summary>
/// Shared part of the weapon attack and the skills, after PlayerUseWeaponState without the cancel: stand still,
/// face the aim once, leave on the clip's End event.
/// </summary>
public abstract class BossUseWeaponState : BossAliveState
{
    protected BossUseWeaponState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        movement.Stop();
        FaceAim();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
        if (Status == StatusAnimation.End) stateMachine.ChangeState(boss.IdleState);
    }

    public override void Exit()
    {
        // The weapon stage or the ability replaced the controller.
        boss.ApplyAnimatorController();
        base.Exit();
    }
}
