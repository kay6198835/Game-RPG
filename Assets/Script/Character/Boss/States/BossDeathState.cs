/// <summary>Plays the death clip; its OnAction event removes the minions and reports the death once.</summary>
public class BossDeathState : BossState
{
    private bool isReported;

    public BossDeathState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        isReported = false;
        movement.Stop();
        FaceAim();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (isReported || Status != StatusAnimation.OnActivate) return;
        isReported = true;
        // Minions first: the room opens on the boss's death only when nothing else is counted.
        if (boss.Core.TryGetCapability(out BossSummonTracker summons)) summons.DespawnAll();
        EventManager.Emit(EventID.ON_ENEMY_DEATH, boss.gameObject);
    }
}
