/// <summary>Plays the death clip; its OnAction event reports the death once.</summary>
public class BossDeathState : BossState
{
    private bool isReported;

    public BossDeathState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        boss.Core.GetCoreComponent(out BossEffectReceiver effectReceiver);
        effectReceiver.ClearAllStatuses();
        isReported = false;
        movement.Stop();
        FaceAim();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (isReported || Status != StatusAnimation.OnActivate) return;
        isReported = true;
        EventManager.Emit(EventID.ON_ENEMY_DEATH, boss.gameObject);
    }
}
