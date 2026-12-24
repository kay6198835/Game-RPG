using UnityEngine;

/// <summary>
/// Root of a boss: owns the state machine and forwards animation events to the current state.
/// Separate from Entity, so boss changes never reach the common enemies.
/// </summary>
public class Boss : CharacterBase<BossCore>
{
    [SerializeField] private BossData data;
    [SerializeField] private Animator anim;
    [SerializeField] private Rigidbody2D rb;

    private readonly BossStateMachine stateMachine = new BossStateMachine();

    public BossData Data => data;
    public Animator Anim => anim;
    public Rigidbody2D Rb => rb;
    public BossStateMachine StateMachine => stateMachine;
    protected override IState CurrentState => stateMachine.CurrentState;

    public BossIdleState IdleState { get; private set; }
    public BossMoveState MoveState { get; private set; }
    public BossAttackState AttackState { get; private set; }
    public BossAbilityState AbilityState { get; private set; }
    public BossDeathState DeathState { get; private set; }

    public override void Awake()
    {
        core = GetComponentInChildren<BossCore>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        ApplyAnimatorController();

        IdleState = new BossIdleState(this, "Idle");
        MoveState = new BossMoveState(this, "Move");
        AttackState = new BossAttackState(this, "Attack");
        AbilityState = new BossAbilityState(this, "Ability");
        DeathState = new BossDeathState(this, "Death");
    }

    // A pooled boss is re-enabled still holding the state it died in.
    private void OnEnable()
    {
        stateMachine.Initialize(IdleState);
        core.ReloadCore();
    }

    // Again on the first spawn: OnEnable ran before the core had collected its components.
    public override void Start()
    {
        base.Start();
        stateMachine.Initialize(IdleState);
    }

    // Called by the spawner after every spawn, pooled re-use included.
    public override void SetCharacterData(CharacterData data)
    {
        if (data is not BossData bossData)
        {
            Debug.LogError($"[{nameof(Boss)}] {name}: SetCharacterData needs a {nameof(BossData)}, got {(data != null ? data.GetType().Name : "null")}.", this);
            return;
        }
        this.data = bossData;
        gameObject.name = bossData.name;
        ApplyAnimatorController();
        ApplyCharacterData();
        stateMachine.Initialize(IdleState);
    }

    /// <summary>Puts the boss's own controller back after a weapon stage or an ability replaced it.</summary>
    public void ApplyAnimatorController()
    {
        if (data == null || data.animationController == null) return;
        anim.runtimeAnimatorController = data.animationController;
    }

    // Names are fixed by the animation events stored in the clips.
    private void AnimationStart() => stateMachine.CurrentState.AnimationStart();
    private void AnimationTrigger() => stateMachine.CurrentState.AnimationTrigger();
    private void AnimationOnAction() => stateMachine.CurrentState.AnimationOnAction();
    private void AnimationOffAction() => stateMachine.CurrentState.AnimationOffAction();
    private void AnimationFinishTrigger() => stateMachine.CurrentState.AnimationFinishTrigger();
    private void AnimationEnd() => stateMachine.CurrentState.AnimationEnd();
}
