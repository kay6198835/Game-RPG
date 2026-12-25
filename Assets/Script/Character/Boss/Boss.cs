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

    // Set from the phase change until the next spawn.
    private BossData phaseData;
    private bool hasPhaseParameter;
    private const string PhaseChangeBool = "PhaseChange";
    private readonly BossStateMachine stateMachine = new BossStateMachine();

    /// <summary>The data of the current phase.</summary>
    public BossData Data => phaseData != null ? phaseData : data;
    public Animator Anim => anim;
    public Rigidbody2D Rb => rb;
    public BossStateMachine StateMachine => stateMachine;
    /// <summary>The boss's own controller has the bool of the phase change state.</summary>
    public bool HasPhaseChangeClip { get; private set; }
    protected override IState CurrentState => stateMachine.CurrentState;

    public BossIdleState IdleState { get; private set; }
    public BossMoveState MoveState { get; private set; }
    public BossAttackState AttackState { get; private set; }
    public BossAbilityState AbilityState { get; private set; }
    public BossPhaseChangeState PhaseChangeState { get; private set; }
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
        PhaseChangeState = new BossPhaseChangeState(this, PhaseChangeBool);
        DeathState = new BossDeathState(this, "Death");
    }

    // A pooled boss is re-enabled still holding the state it died in.
    private void OnEnable()
    {
        phaseData = null;
        stateMachine.Initialize(IdleState);
        core.ReloadCore();
    }

    // Again on the first spawn: OnEnable ran before the core had collected its components.
    public override void Start()
    {
        base.Start();
        FindPhaseParameters();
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
        phaseData = null;
        gameObject.name = bossData.name;
        hasPhaseParameter = false;
        ApplyAnimatorController();
        FindPhaseParameters();
        ApplyCharacterData();
        stateMachine.Initialize(IdleState);
    }

    /// <summary>
    /// Switches to the next phase's data and equips its abilities, all ready. Not SetCharacterData(): that one
    /// refills HP and drops buffs and debuffs.
    /// </summary>
    public void ApplyNextPhaseData()
    {
        if (Data == null || Data.NextPhaseData == null) return;
        phaseData = Data.NextPhaseData;
        ApplyPhaseParameter();
        if (core.TryGetCapability(out BossAbilityHolder abilities)) abilities.SetAbility();
    }

    /// <summary>Puts the boss's own controller back after a weapon stage or an ability replaced it.</summary>
    public void ApplyAnimatorController()
    {
        if (data == null || data.animationController == null) return;
        anim.runtimeAnimatorController = data.animationController;
        ApplyPhaseParameter();
    }

    /// <summary>
    /// Selects the clips of the current phase. Written again after every controller swap, which can reset it, and
    /// never damped: a value between the two phases would blend their clips.
    /// </summary>
    public void ApplyPhaseParameter()
    {
        if (!hasPhaseParameter) return;
        anim.SetFloat(GameConstants.AnimationName.Parameter.PHASE, phaseData != null ? 2f : 1f);
    }

    // Looked up once per spawn: Animator.parameters allocates. The overrides share the boss's own controller.
    private void FindPhaseParameters()
    {
        hasPhaseParameter = false;
        HasPhaseChangeClip = false;
        foreach (AnimatorControllerParameter parameter in anim.parameters)
        {
            if (parameter.name == GameConstants.AnimationName.Parameter.PHASE)
                hasPhaseParameter = parameter.type == AnimatorControllerParameterType.Float;
            else if (parameter.name == PhaseChangeBool)
                HasPhaseChangeClip = parameter.type == AnimatorControllerParameterType.Bool;
        }
    }

    // Names are fixed by the animation events stored in the clips.
    private void AnimationStart() => stateMachine.CurrentState.AnimationStart();
    private void AnimationTrigger() => stateMachine.CurrentState.AnimationTrigger();
    private void AnimationOnAction() => stateMachine.CurrentState.AnimationOnAction();
    private void AnimationOffAction() => stateMachine.CurrentState.AnimationOffAction();
    private void AnimationFinishTrigger() => stateMachine.CurrentState.AnimationFinishTrigger();
    private void AnimationEnd() => stateMachine.CurrentState.AnimationEnd();
}
