using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeathState : PlayerState
{
    public PlayerDeathState(Player player, string animBoolName) : base(player, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        player.Core.GetCoreComponent(out PlayerEffectReceiver effectReceiver);
        effectReceiver.ClearAllStatuses();
    }

    public override void AnimationOnAction()
    {
        base.AnimationOnAction();
        EventManager.Emit(EventID.ON_PLAYER_DEATH);
    }
}