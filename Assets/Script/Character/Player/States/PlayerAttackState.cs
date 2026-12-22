using UnityEngine;

public class PlayerAttackState : PlayerUseWeaponState
{
    private float startAttackTime;
    private bool hasHit;

    public PlayerAttackState(Player player, string animBoolName) : base(player, animBoolName)
    {
    }

    public float StartAttackTime { get => startAttackTime; }

    public override void Enter()
    {
        base.Enter();
        Status = StatusAnimation.None;
        startAttackTime = startTime;
        hasHit = false;
        inputHandler.SetStatusAnimation(StatusAnimation.Start);
        weaponHolder.Attack();
        player.Anim.Play(animBoolName, 0, 0f);
        player.Anim.Update(0f);
    }
    public override void AnimationOnAction()
    {
        base.AnimationOnAction();
        weaponHolder.MakeDamage();
        hasHit = true;
    }
    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
        weaponHolder.EndDamage();
        isCanCancel = hasHit;   // never before the hit, even if a clip has its events in the wrong order
    }
    public override void AnimationEnd()
    {
        bool chain = (inputHandler.BufferIsAttack || inputHandler.IsAttack) && weaponHolder.CanChain();
        inputHandler.SetBufferAttack(false);
        if (chain)
        {
            // Same state, new stage: the window of the previous stage must not stay open.
            hasHit = false;
            isCanCancel = false;
            int stateHash = player.Anim.GetCurrentAnimatorStateInfo(0).fullPathHash;
            weaponHolder.Attack();
            player.Anim.Play(stateHash, 0, 0f);
            player.Anim.Update(0f);
            player.Anim.SetFloat(GameConstants.AnimationName.Parameter.DIRECTION, inputHandler.DirectionMouse);
            return;
        }
        base.AnimationEnd();
    }
    protected override void OnCancel() => weaponHolder.LockAttackUntilStageEnd();

    public override void LogicUpdate()
    {
        inputHandler.SetStatusAnimation(Status);
        base.LogicUpdate();
    }
    public override void Exit()
    {
        inputHandler.SetBufferAttack(false);
        inputHandler.SetStatusAnimation(StatusAnimation.None);
        base.Exit();
    }
}
