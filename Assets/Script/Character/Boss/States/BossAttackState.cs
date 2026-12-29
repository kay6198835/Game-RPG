/// <summary>One weapon attack. Clip events: OnAction deals the damage, FinishTrigger ends it, End leaves the state.</summary>
public class BossAttackState : BossUseWeaponState
{
    public BossAttackState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        weaponHolder.Attack();
        // Attack() swapped the Animator controller, which can reset its parameters.
        boss.ApplyPhaseParameter();
        boss.Anim.SetBool(animBoolName, true);
        FaceAim();
        boss.Anim.Play(animBoolName, 0, 0f);
        boss.Anim.Update(0f);
    }

    public override void AnimationOnAction()
    {
        base.AnimationOnAction();
        weaponHolder.MakeDamage();
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
        weaponHolder.EndDamage();
    }

    public override void Exit()
    {
        weaponHolder.EndDamage();
        weaponHolder.FinishAttack();
        base.Exit();
    }
}
