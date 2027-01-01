using UnityEngine;
using VContainer;

/// <summary>
/// Decides what the boss does: reads the situation every frame and writes one command to BossInput. The order of
/// the choices is BossDecision, the numbers are BossData.
/// </summary>
// Before Boss.Update(), so a state always reads the command of the same frame.
[DefaultExecutionOrder(-10)]
public class BossAnalyz : CoreComponentBase<BossCore>
{
    [Tooltip("Walls that block the weapon attack.")]
    [SerializeField] private LayerMask obstacles;

    private IPlayerService playerService;
    private Transform player;
    private ICharacterInput playerInput;

    private BossInput input;
    private BossMovement movement;
    private BossWeaponHolder weaponHolder;
    private BossAbilityHolder abilityHolder;
    private BossVitalStats vitalStats;
    private IStatService stats;

    private readonly BossSkillRotation rotation = new BossSkillRotation();
    private float nextSkillTime;
    private bool wasCasting;
    private int lastPhase = 1;

    private Boss Boss => Core.Boss;
    private Vector2 Position => Boss.transform.position;
    private float AttackRange => Boss.Data.MaxRange(stats.GetStatValue(StatType.DEX));

    [Inject]
    public void Construct(IPlayerService playerService)
    {
        this.playerService = playerService;
    }

    protected override void Start()
    {
        base.Start();
        Core.GetCoreComponent(out input);
        Core.GetCoreComponent(out movement);
        Core.GetCoreComponent(out weaponHolder);
        Core.GetCoreComponent(out abilityHolder);
        Core.GetCoreComponent(out vitalStats);
        Core.TryGetCapability(out stats);

        if (playerService == null)
        {
            Debug.LogError($"[{nameof(BossAnalyz)}] {Boss.name}: no {nameof(IPlayerService)}. Spawn the boss through the pool.", this);
            return;
        }
        player = playerService.GetPlayerTransform();
        if (player != null) playerInput = player.GetComponentInChildren<ICharacterInput>(true);
    }

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        rotation.Reset();
        nextSkillTime = 0f;
        wasCasting = false;
        lastPhase = 1;
    }

    private void Update()
    {
        input.ClearCommands();
        TrackSkills();
        if (input.IsDeath) return;

        if (vitalStats.HasReachedPhaseChange) input.RequestPhaseChange();
        if (!IsPlayerAlive())
        {
            input.ClearAim();
            return;
        }
        input.SetAim(player.position);
        if (input.IsPhaseChange || !CanTakeCommand()) return;
        Decide(Boss.Data);
    }

    private bool IsPlayerAlive()
    {
        return player != null && player.gameObject.activeInHierarchy && (playerInput == null || !playerInput.IsDeath);
    }

    private bool CanTakeCommand()
    {
        BossState state = Boss.StateMachine.CurrentState;
        return state == Boss.IdleState || state == Boss.MoveState;
    }

    // A command can be refused, so only a real cast counts as a use. The rest starts at its end, however long it was.
    private void TrackSkills()
    {
        if (input.Phase != lastPhase)
        {
            lastPhase = input.Phase;
            rotation.Reset();
            nextSkillTime = 0f;
        }

        bool isCasting = Boss.StateMachine.CurrentState == Boss.AbilityState;
        BossData data = Boss.Data;
        if (isCasting && !wasCasting) rotation.MarkUsed(data.Skills, input.Skill);
        if (!isCasting && wasCasting) nextSkillTime = Time.time + Random.Range(data.SkillIntervalMin, data.SkillIntervalMax);
        wasCasting = isCasting;
    }

    private void Decide(BossData data)
    {
        BossSituation situation = ReadSituation(data, out AbilityDefinition nextSkill);
        switch (BossDecision.Choose(in situation))
        {
            case BossAction.Summon:
                input.SetSkill(data.Summon);
                break;
            case BossAction.Teleport:
                input.SetTeleport();
                break;
            case BossAction.Skill:
                input.SetSkill(nextSkill);
                break;
            case BossAction.Approach:
                input.SetMove(BossMoveCommand.Approach);
                break;
            case BossAction.Attack:
                input.SetAttack();
                break;
            case BossAction.Retreat:
                input.SetMove(BossMoveCommand.Retreat);
                break;
        }
    }

    private BossSituation ReadSituation(BossData data, out AbilityDefinition nextSkill)
    {
        Vector2 toPlayer = (Vector2)player.position - Position;
        float distance = toPlayer.magnitude;
        float attackRange = AttackRange;
        nextSkill = rotation.Pick(data.Skills, distance, attackRange, abilityHolder, out int readySkillCount);
        bool isSummonReady = abilityHolder.IsReady(data.Summon);
        return new BossSituation
        {
            Distance = distance,
            HasClearLine = distance <= attackRange && !Physics2D.Raycast(Position, toPlayer, distance, obstacles),
            IsSummonReady = isSummonReady,
            IsSavingForSummon = !isSummonReady && abilityHolder.IsOffCooldown(data.Summon),
            SkillCount = data.Skills.Count,
            ReadySkillCount = readySkillCount,
            HasSkillInReach = nextSkill != null,
            ReadySkillsForSummon = data.ReadySkillsForSummon,
            IsSkillIntervalOver = Time.time >= nextSkillTime,
            IsTeleportReady = movement.IsTeleportReady,
            IsAttackReady = weaponHolder.IsAttackReady,
            TeleportTriggerDistance = data.TeleportTriggerDistance,
            AttackRange = attackRange,
            RangeHoldZone = data.RangeHoldZone,
        };
    }

    private void OnDrawGizmosSelected()
    {
        if (stats == null || Core == null || Boss.Data == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Position, AttackRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Position, Boss.Data.TeleportTriggerDistance);
        if (!input.HasTarget) return;
        Gizmos.DrawLine(Position, input.AimPoint);
    }
}
