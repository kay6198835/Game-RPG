/// <summary>
/// Plays the ability TryStartAction() selected, stepped by the clips like the player's skill state. Three OnAction
/// events: pay the cost, cast (opens the Animator's Do part), execute. End only on the last part.
/// </summary>
public class BossAbilityState : BossUseWeaponState
{
    private const string StateSkillParameter = "StateSkill";
    private const string DoAbilityParameter = "DoAB";

    private AbilitySlot slot;

    public BossAbilityState(Boss boss, string animBoolName) : base(boss, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        slot = input.SkillSlot;
        // A boss never charges: press and release at once.
        abilityHolder.StartHold();
        abilityHolder.CancelHold();
        boss.Anim.SetFloat(StateSkillParameter, 0f);
        boss.Anim.SetBool(DoAbilityParameter, false);
    }

    public override void AnimationOnAction()
    {
        base.AnimationOnAction();
        AbilityState step = abilityHolder.CurrentAbilityState;
        if (step == AbilityState.Cast) boss.Anim.SetBool(DoAbilityParameter, true);
        // Runes and meteor come after a number of attacks; the summon has only its cooldown.
        if (step == AbilityState.Do && slot != boss.Data.SummonSlot) weaponHolder.ResetAttackCount();
        abilityHolder.HandleInput();
    }

    public override void Exit()
    {
        boss.Anim.SetBool(DoAbilityParameter, false);
        base.Exit();
    }
}
