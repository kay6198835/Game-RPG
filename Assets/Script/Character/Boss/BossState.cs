using UnityEngine;

/// <summary>Base of every boss state: drives the state's Animator bool and records its animation events.</summary>
public abstract class BossState : IState
{
    protected readonly Boss boss;
    protected readonly BossStateMachine stateMachine;
    protected readonly string animBoolName;
    protected float startTime;

    protected BossInput input;
    protected BossMovement movement;
    protected BossWeaponHolder weaponHolder;
    protected BossAbilityHolder abilityHolder;

    /// <summary>Must not change between Enter and Exit.</summary>
    protected virtual string AnimBoolName => animBoolName;
    public StatusAnimation Status { get; protected set; } = StatusAnimation.None;

    protected BossState(Boss boss, string animBoolName)
    {
        this.boss = boss;
        this.stateMachine = boss.StateMachine;
        this.animBoolName = animBoolName;
    }

    // The components can still be missing on the very first Enter (Boss.OnEnable runs before the core has
    // collected them); Boss.Start enters the state again before the first LogicUpdate.
    public virtual void Enter()
    {
        boss.Core.GetCoreComponent(out input);
        boss.Core.GetCoreComponent(out movement);
        boss.Core.GetCoreComponent(out weaponHolder);
        boss.Core.GetCoreComponent(out abilityHolder);
        Status = StatusAnimation.None;
        startTime = Time.time;
        boss.ApplyPhaseParameter();
        boss.Anim.SetBool(AnimBoolName, true);
    }

    public virtual void Exit()
    {
        boss.Anim.SetBool(AnimBoolName, false);
        Status = StatusAnimation.None;
    }

    public virtual void LogicUpdate()
    {
    }

    public virtual void PhysicsUpdate()
    {
    }

    public virtual void AnimationStart() => Status = StatusAnimation.Start;
    public virtual void AnimationTrigger() => Status = StatusAnimation.StartRangeTrigger;
    public virtual void AnimationOnAction() => Status = StatusAnimation.OnActivate;
    public virtual void AnimationOffAction() => Status = StatusAnimation.OffActivate;
    public virtual void AnimationFinishTrigger() => Status = StatusAnimation.EndRangeTrigger;
    public virtual void AnimationEnd() => Status = StatusAnimation.End;

    protected void FaceAim()
    {
        boss.Anim.SetFloat(GameConstants.AnimationName.Parameter.DIRECTION, input.AimDirectionIndex);
    }

    /// <summary>Starts the skill or the weapon attack the input asks for; false when neither can start now.</summary>
    protected bool TryStartAction()
    {
        if (input.IsSkill && abilityHolder.IsReady(input.SkillSlot) && abilityHolder.TryDoAbility(input.SkillSlot))
        {
            stateMachine.ChangeState(boss.AbilityState);
            return true;
        }
        if (input.IsAttack && weaponHolder.IsAttackReady)
        {
            stateMachine.ChangeState(boss.AttackState);
            return true;
        }
        return false;
    }
}
