public class EntityDeathState : EntityState
{
    public EntityDeathState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        entity.Core.GetCoreComponent(out EntityEffectReceiver effectReceiver);
        effectReceiver.ClearAllStatuses();
    }

    public override void LogicUpdate()
    {
        if (Status == StatusAnimation.OnActivate)
        {
            EventManager.Emit(EventID.ON_ENEMY_DEATH, entity.gameObject);
            Status = StatusAnimation.None;
        }
    }
}
