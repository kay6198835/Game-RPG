using UnityEngine;

public class PlayerAttackState : PlayerUseWeaponState
{
    private float startAttackTime;
    private bool isChain;

    public PlayerAttackState(Player player, string animBoolName) : base(player, animBoolName)
    {
    }

    public float StartAttackTime { get => startAttackTime; }

    public override void Enter()
    {
        base.Enter();
        Status = StatusAnimation.None;
        startAttackTime = startTime;
        inputHandler.SetStatusAnimation(StatusAnimation.Start);
        weaponHolder.Attack();
        player.Anim.Play(animBoolName, 0, 0f);
        player.Anim.Update(0f);
    }

    public override void LogicUpdate()
    {
        inputHandler.SetStatusAnimation(Status);
        base.LogicUpdate();
        isChain = (inputHandler.BufferIsAttack || inputHandler.IsAttack) && weaponHolder.CanChain();
    }

    public override void AnimationOnAction()
    {
        base.AnimationOnAction();
        weaponHolder.MakeDamage();
    }
    public override void AnimationFinishTrigger()
    {

        //need check
        weaponHolder.EndDamage();
        base.AnimationFinishTrigger();
        if (isMove || isDash)
        {
            stateMachine.ChangeState(player.MoveState);
        }
        if (isChain) return;
    }
    public override void AnimationEnd()
    {
        inputHandler.SetBufferAttack(false);
        if (isChain)
        {
            int stateHash = player.Anim.GetCurrentAnimatorStateInfo(0).fullPathHash;
            weaponHolder.Attack();
            player.Anim.Play(stateHash, 0, 0f);
            player.Anim.Update(0f);
            player.Anim.SetFloat(GameConstants.AnimationName.Parameter.DIRECTION, inputHandler.DirectionMouse);
            return;
        }
        base.AnimationEnd();
    }

    public override void Exit()
    {
        inputHandler.SetBufferAttack(false);
        inputHandler.SetStatusAnimation(StatusAnimation.None);
        base.Exit();
    }
}
