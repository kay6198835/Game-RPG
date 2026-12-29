/// <summary>
/// Base of every state except Death: leaves for DeathState as soon as the input reports the death, and ticks
/// the ability cooldowns, the regeneration and the statuses, so they run in every state.
/// A subclass that keeps working after base.LogicUpdate() must first check that it is still the current state.
/// </summary>
public abstract class PlayerAliveState : PlayerState
{
    protected PlayerInputHandler inputHandler;
    protected PlayerMovement playerMovement;
    protected AbilityHolder abilityHolder;
    protected IRegenResource<Core> regenResource;
    protected PlayerEffectReceiver effectReceiver;

    protected PlayerAliveState(Player player, string animBoolName) : base(player, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.Core.GetCoreComponent(out inputHandler);
        player.Core.GetCoreComponent(out playerMovement);
        player.Core.GetCoreComponent(out abilityHolder);
        player.Core.TryGetCapability(out regenResource);
        player.Core.GetCoreComponent(out effectReceiver);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        // Before the death check: a lethal tick ends the state in the same frame.
        effectReceiver.ProcessStatuses();
        if (inputHandler.IsDeath)
        {
            stateMachine.ChangeState(player.DeathState);
            return;
        }
        abilityHolder.Processing();
        regenResource.Regenning();
    }

    public override void Exit()
    {
        base.Exit();
        inputHandler = null;
        playerMovement = null;
        abilityHolder = null;
        regenResource = null;
        effectReceiver = null;
    }
}
