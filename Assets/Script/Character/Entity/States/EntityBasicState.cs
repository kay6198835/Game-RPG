using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityBasicState : EntityAliveState
{
    protected EntityWeaponHolder weaponHolder;
    protected EntityFindTarget entityFindTarget;
    protected EntityVitalStats entityVitalStats;
    protected EntityStatsHandler entityStats;
    public EntityBasicState(Entity etity, EntityStateMachine stateMachine, EntityData entityData, string animBoolName) : base(etity, stateMachine, entityData, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        entity.Core.GetCoreComponent(out weaponHolder);
        entity.Core.GetCoreComponent(out entityFindTarget);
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
                stateMachine.ChangeState(NextStateAfterHit(entityFindTarget));
                return;
            }
        }
        // Optional component: enemies without EntityAbilityHolder behave exactly as before.
        if (abilityHolder != null)
        {
            if (entityFindTarget.HasTarget && entityFindTarget.IsInRangeAttack() && abilityHolder.TryDoAnyAbility())
            {
                stateMachine.ChangeState(entity.AbilityState);
                return;
            }
        }
        // No weapon, no attack: CallAttack() is false while nothing is equipped.
        if (weaponHolder != null && weaponHolder.CallAttack() && entityFindTarget.IsInRangeAttack())
        {
            entity.StateMachine.ChangeState(entity.AttackState);
            return;
        }
        entityFindTarget.DistanceToPlayer();
        entityFindTarget.FindTargetMethod();
    }
    public override void Exit()
    {
        base.Exit();
        weaponHolder = null;
        entityFindTarget = null;
        entityVitalStats = null;
    }

}
