using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Player : CharacterBase<Core>
{
    #region State Variables

    [SerializeField] private PlayerIdleState idleState;
    [SerializeField] private PlayerMoveState moveState;
    [SerializeField] private PlayerDashState dashState;
    [SerializeField] private PlayerAttackState attackState;
    [SerializeField] private PlayerSkillWeaponState abilityState;
    [SerializeField] private PlayerEquidUnequid equidUnequidState;
    [SerializeField] private PlayerIntertorState intertorState;
    [SerializeField] private PlayerTakeDamageState takeDamageState;
    [SerializeField] private PlayerDeathState deathState;
    [SerializeField] private PlayerResourceReceiverState resourceReceiverState;
    #endregion

    [SerializeField] public PlayerStateMachine stateMachine = new PlayerStateMachine();
    [SerializeField] private PlayerData data;
    // [SerializeField] private BaseStatsSO stats;
    [SerializeField] private Animator anim;
    [SerializeField] private Rigidbody2D rigidbodyPlayer;


    #region Components

    public Animator Anim { get => anim; }
    public Rigidbody2D RigidbodyPlayer { get => rigidbodyPlayer; }
    public PlayerStateMachine StateMachine { get => stateMachine; }
    public PlayerIdleState IdleState { get => idleState; }
    public PlayerMoveState MoveState { get => moveState; }
    public PlayerDashState DashState { get => dashState; }
    public PlayerAttackState AttackState { get => attackState; }
    public PlayerEquidUnequid EquidUnequidState { get => equidUnequidState; }
    public PlayerIntertorState IntertorState { get => intertorState; }
    public PlayerSkillWeaponState AbilityState { get => abilityState; }
    public PlayerTakeDamageState TakeDamageState { get => takeDamageState; }
    public PlayerResourceReceiverState ResourceReceiverState { get => resourceReceiverState; }
    public PlayerDeathState DeathState { get => deathState; }
    public PlayerData Data { get => data; }
    // public BaseStatsSO Stats { get => stats; }

    #endregion

    #region Unity Callback Functions
    public override void Awake()
    {
        core = GetComponentInChildren<Core>();
        idleState = new PlayerIdleState(this, "Idle");
        moveState = new PlayerMoveState(this, "Move");
        dashState = new PlayerDashState(this, "Move");
        attackState = new PlayerAttackState(this, "Attack");
        equidUnequidState = new PlayerEquidUnequid(this, "EquidUnequid");
        intertorState = new PlayerIntertorState(this, "Interactor");
        abilityState = new PlayerSkillWeaponState(this, "Ability");
        takeDamageState = new PlayerTakeDamageState(this, "TakeDamage");
        deathState = new PlayerDeathState(this, "Death");
        resourceReceiverState = new PlayerResourceReceiverState(this, "EquidUnequid");
    }

    public override void Start()
    {
        anim = GetComponent<Animator>();
        rigidbodyPlayer = GetComponent<Rigidbody2D>();
        stateMachine.Initialize(idleState);
    }

    protected override IState CurrentState => stateMachine.CurrentState;
    #endregion

    #region Other Functions

    private void AnimationStart() => stateMachine.CurrentState.AnimationStart();
    private void AnimationTrigger() => stateMachine.CurrentState.AnimationTrigger();
    private void AnimationOnAction() => stateMachine.CurrentState.AnimationOnAction();
    private void AnimationOffAction() => stateMachine.CurrentState.AnimationOffAction();
    // A cancel leaves a clip early. If that clip still fires its end events in the same frame, they belong to the
    // state that was just left: a new dash would otherwise end at once. AnimationStart must still pass.
    private void AnimationFinishTrigger()
    {
        if (!stateMachine.CurrentState.EnteredThisFrame) stateMachine.CurrentState.AnimationFinishTrigger();
    }
    private void AnimationEnd()
    {
        if (!stateMachine.CurrentState.EnteredThisFrame) stateMachine.CurrentState.AnimationEnd();
    }

    public override void SetCharacterData(CharacterData data)
    {
        this.data = (PlayerData)data;
        gameObject.name = data.name;
        // A new controller resets its parameters; Idle no longer refreshes the facing, so carry it over.
        float facing = anim.GetFloat(GameConstants.AnimationName.Parameter.DIRECTION);
        anim.runtimeAnimatorController = data.animationController;
        anim.SetFloat(GameConstants.AnimationName.Parameter.DIRECTION, facing);
        stateMachine.Initialize(idleState);
        ApplyCharacterData();
    }


    #endregion
}