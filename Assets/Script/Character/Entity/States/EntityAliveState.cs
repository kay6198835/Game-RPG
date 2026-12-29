/// <summary>
/// Base of every state except Death: leaves for DeathState as soon as the input reports the death, and ticks
/// the ability cooldowns and the statuses, so they run in every state.
/// A subclass that keeps working after base.LogicUpdate() must first check that it is still the current state.
/// </summary>
public abstract class EntityAliveState : EntityState
{
    protected EntityInput entityInput;
    protected EntityMovement entityMovement;
    protected EntityAbilityHolder abilityHolder;
    protected EntityEffectReceiver effectReceiver;

    protected EntityAliveState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        entity.Core.GetCoreComponent(out entityInput);
        entity.Core.GetCoreComponent(out entityMovement);
        entity.Core.GetCoreComponent(out abilityHolder);
        entity.Core.GetCoreComponent(out effectReceiver);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        // Before the death check: a lethal tick ends the state in the same frame.
        effectReceiver.ProcessStatuses();
        if (entityInput.IsDeath)
        {
            stateMachine.ChangeState(entity.DeathState);
            return;
        }
        // Optional component: not every enemy has abilities.
        if (abilityHolder != null) abilityHolder.Processing();
    }

    public override void Exit()
    {
        base.Exit();
        entityInput = null;
        entityMovement = null;
        abilityHolder = null;
        effectReceiver = null;
    }
}
