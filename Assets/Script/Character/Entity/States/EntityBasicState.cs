using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityBasicState : EntityAliveState
{
    protected EntityVitalStats entityVitalStats;
    protected EntityStatsHandler entityStats;
    public EntityBasicState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        entity.Core.GetCoreComponent(out entityVitalStats);
        entity.Core.GetCoreComponent(out entityStats);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (stateMachine.CurrentState != this) return;
        entityInput.DirectionMethod();
        entity.Anim.SetFloat(GameConstants.AnimationName.Parameter.DIRECTION, entityInput.DirectionLook);
        if (entityInput.IsTakeDamage)
        {
            if (entityData.FlinchOnHit)
            {
                stateMachine.ChangeState(entity.TakeDamageState);
                return;
            }
            // No hit reaction, but an unaware enemy still turns to the attacker. The flag is consumed so one
            // hit gives one response instead of one per frame while the flag is up.
            entityInput.ConsumeTakeDamage();
            if (!entityInput.IsLockTarget)
            {
                stateMachine.ChangeState(NextStateAfterHit());
                return;
            }
        }
        // An ally was hit nearby (EntityNegativeReciver). Already investigating: that state follows the new point itself.
        if (entityInput.HasInvestigatePoint && !entityInput.IsLockTarget && this != entity.InvestigateState)
        {
            stateMachine.ChangeState(entity.InvestigateState);
            return;
        }
        // Patrol has no state of its own: Idle, Move and Investigate each handle it.
        if (decision.Behavior == EntityBehavior.Patrol) return;
        // Optional component: not every enemy has abilities.
        if (decision.Behavior == EntityBehavior.Attack && abilityHolder != null && abilityHolder.TryDoAnyAbility())
        {
            stateMachine.ChangeState(entity.AbilityState);
            return;
        }
        EntityState next = StateFor(decision.Behavior);
        if (next != this) stateMachine.ChangeState(next);
    }
    public override void Exit()
    {
        base.Exit();
        entityVitalStats = null;
    }

}
