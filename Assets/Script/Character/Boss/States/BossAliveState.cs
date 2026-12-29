/// <summary>
/// Base of every state except Death: leaves for DeathState as soon as the input reports the death, and ticks
/// the ability cooldowns, the regeneration and the statuses, so they run in every state.
/// A subclass that keeps working after base.LogicUpdate() must first check that it is still the current state.
/// </summary>
public abstract class BossAliveState : BossState
{
    protected IRegenResource<BossCore> regenResource;
    protected BossEffectReceiver effectReceiver;

    protected BossAliveState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        boss.Core.TryGetCapability(out regenResource);
        boss.Core.GetCoreComponent(out effectReceiver);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        // Before the death check: a lethal tick ends the state in the same frame.
        effectReceiver.ProcessStatuses();
        if (input.IsDeath)
        {
            stateMachine.ChangeState(boss.DeathState);
            return;
        }
        abilityHolder.Processing();
        regenResource.Regenning();
    }
}
