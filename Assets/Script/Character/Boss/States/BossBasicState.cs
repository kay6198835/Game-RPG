/// <summary>
/// Shared part of Idle and Move, after PlayerBasicState and EntityBasicState: starts the action the input asks for.
/// </summary>
public abstract class BossBasicState : BossAliveState
{
    protected BossBasicState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    /// <summary>Starts the skill or the weapon attack the input asks for; false when neither can start now.</summary>
    protected bool TryStartAction()
    {
        if (input.IsSkill && abilityHolder.IsReady(input.Skill) && abilityHolder.TryDoAbility(input.Skill))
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
