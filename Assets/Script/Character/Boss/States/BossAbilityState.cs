/// <summary>
/// Plays the ability TryStartAction() selected, stepped by the clips like the player's skill state. Three OnAction
/// events: pay the cost, cast (opens the Animator's Do part), execute. End only on the last part.
/// </summary>
public class BossAbilityState : BossUseWeaponState
{
    private const string StateSkillParameter = GameConstants.AnimationName.Parameter.STATE_SKILL;
    private const string DoAbilityParameter = GameConstants.AnimationName.Parameter.DO_ABILITY;

    public BossAbilityState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // A boss never charges: press and release at once.
        abilityHolder.StartHold();
        abilityHolder.CancelHold();
        AbilityDefinition ability = abilityHolder.CurrentDefinition;
        boss.Anim.speed = ability != null ? ability.CastSpeed : 1f;
        boss.Anim.SetFloat(StateSkillParameter, 0f);
        boss.Anim.SetBool(DoAbilityParameter, false);
    }

    public override void AnimationOnAction()
    {
        base.AnimationOnAction();
        AbilityState step = abilityHolder.CurrentAbilityState;
        if (step == AbilityState.Cast) boss.Anim.SetBool(DoAbilityParameter, true);
        abilityHolder.HandleInput();
    }

    public override void Exit()
    {
        boss.Anim.SetBool(DoAbilityParameter, false);
        base.Exit();
    }
}
