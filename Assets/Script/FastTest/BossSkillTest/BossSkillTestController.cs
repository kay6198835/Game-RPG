using System.Collections;
using System.Collections.Generic;
using UIFlow;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;

// Drives the boss that the real room flow spawned (MazeController, RoomGeneraterController, EnemySpawner) and casts any
// of its skills on demand. A requested skill goes through BossInput like a command of BossAnalyz, so the real states,
// clips and effects run. It never spawns or despawns anything: the room owns the boss.
// After BossAnalyz (-10), to override its command, and before Boss.Update().
[DefaultExecutionOrder(-9)]
public class BossSkillTestController : MonoBehaviour
{
    [Tooltip("On: BossAnalyz plays the normal fight. Off: the boss only casts what is requested.")]
    [SerializeField] private bool isAIEnabled = true;
    [Tooltip("Hits land as usual, but the HP is refilled at once and a lethal hit does not kill.")]
    [SerializeField] private bool isPlayerImmortal = true;

    private readonly List<AbilityDefinition> abilities = new();
    private IPlayerService playerService;
    private IVitalComponent playerVital;
    private CharacterInputBase<Core> playerInput;

    private Boss boss;
    private BossInput input;
    private BossAnalyz analyz;
    private BossAbilityHolder holder;
    private BossVitalStats vital;
    private AbilityDefinition requested;
    private bool isCommandGiven;
    private bool isRefilling;

    public bool IsAIEnabled => isAIEnabled;
    public bool IsPlayerImmortal => isPlayerImmortal;
    public AbilityDefinition Requested => requested;
    /// <summary>Null until the boss room spawns the boss, and after its death.</summary>
    public Boss Boss => boss;
    public int Phase => input.Phase;
    public float HP => vital.GetCurrentStatValue(VitalStatType.HP);
    public float Mana => vital.GetCurrentStatValue(VitalStatType.Mana);
    public float PlayerDistance => Vector2.Distance(boss.transform.position, playerService.GetPlayerTransform().position);

    /// <summary>The summon, then the skills of the current phase.</summary>
    public IReadOnlyList<AbilityDefinition> Abilities
    {
        get
        {
            abilities.Clear();
            if (boss == null) return abilities;
            BossData data = boss.Data;
            if (data.Summon != null) abilities.Add(data.Summon);
            foreach (BossSkill skill in data.Skills)
            {
                if (skill.Ability != null) abilities.Add(skill.Ability);
            }
            return abilities;
        }
    }

    [Inject]
    public void Construct(IPlayerService playerService) => this.playerService = playerService;

    private void OnEnable()
    {
        EventManager.Resgister(EventID.ON_DONE_SPAWN_ENEMY, OnDoneSpawnEnemy);
        EventManager.Resgister(EventID.ON_ENEMY_DEATH, OnEnemyDeath);
    }

    private void OnDisable()
    {
        EventManager.UnResgister(EventID.ON_DONE_SPAWN_ENEMY, OnDoneSpawnEnemy);
        EventManager.UnResgister(EventID.ON_ENEMY_DEATH, OnEnemyDeath);
    }

    private void OnDestroy()
    {
        if (playerVital != null) playerVital.CurrentStatsChanged -= OnPlayerStatChanged;
    }

    // The room and the HUD must be ready first, as they are when the player walks in.
    private IEnumerator Start()
    {
        Transform player = playerService.GetPlayerTransform();
        playerInput = player.GetComponentInChildren<CharacterInputBase<Core>>(true);
        playerVital = player.GetComponentInChildren<IVitalComponent>(true);
        playerVital.CurrentStatsChanged += OnPlayerStatChanged;

        while (MazeController.Instance.RoomGrid.CurrentRoom == null
               || !SceneManager.GetSceneByName(SceneNames.GameplayUI).isLoaded) yield return null;
        yield return null;
        EnterBossRoom();
    }

    private void Update()
    {
        if (boss == null || input.IsDeath) return;
        if (!isAIEnabled) HoldStill();
        if (requested != null) UpdateRequest();
    }

    public bool IsReady(AbilityDefinition ability) => holder.IsReady(ability);

    /// <summary>Casts the ability as soon as the boss is free, whatever its cooldown and mana.</summary>
    public void Cast(AbilityDefinition ability)
    {
        requested = ability;
        isCommandGiven = false;
    }

    public void ToggleAI()
    {
        isAIEnabled = !isAIEnabled;
        if (boss != null) analyz.enabled = isAIEnabled;
    }

    public void TogglePlayerImmortal() => isPlayerImmortal = !isPlayerImmortal;

    public void ChangePhase()
    {
        if (boss != null) input.RequestPhaseChange();
    }

    /// <summary>Starts the whole run again.</summary>
    public void Restart()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        // The scene is not in the Build Settings, so SceneManager cannot load it.
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
            gameObject.scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#endif
    }

    // EnemySpawner emits this right after it applied the boss data. Every summoned minion emits it too.
    private void OnDoneSpawnEnemy(object _)
    {
        if (boss != null) return;
        boss = FindObjectOfType<Boss>();
        if (boss == null) return;
        input = boss.GetComponentInChildren<BossInput>(true);
        analyz = boss.GetComponentInChildren<BossAnalyz>(true);
        holder = boss.GetComponentInChildren<BossAbilityHolder>(true);
        vital = boss.GetComponentInChildren<BossVitalStats>(true);
        analyz.enabled = isAIEnabled;
        requested = null;
    }

    // Emits what the monument and then the door of the start room emit when the player uses them.
    private void EnterBossRoom()
    {
        Cell start = MazeController.Instance.GetCellStart();
        Cell end = MazeController.Instance.GetCellEnd();
        EventManager.Emit(EventID.ON_OPEN_DOOR);
        EventManager.Emit(EventID.ON_PLAYER_ON_DOOR, new Vector2(end.Column - start.Column, start.Row - end.Row));
    }

    // Runs inside the HP reduction, after VitalStatsBase flagged a lethal hit: clearing the flag here keeps the player
    // out of the death state, and the rest of the hit (animation, knockback) still plays.
    private void OnPlayerStatChanged(VitalStatType type)
    {
        if (!isPlayerImmortal || isRefilling || type != VitalStatType.HP) return;
        isRefilling = true;
        playerVital.Recovery(VitalStatType.HP, float.MaxValue);
        if (playerInput.IsDeath) playerInput.ReloadComponent();
        isRefilling = false;
    }

    // What BossAnalyz does besides choosing an action.
    private void HoldStill()
    {
        input.ClearCommands();
        input.SetAim(playerService.GetPlayerTransform().position);
        if (vital.HasReachedPhaseChange) input.RequestPhaseChange();
    }

    private void UpdateRequest()
    {
        BossState state = boss.StateMachine.CurrentState;
        if (isCommandGiven && state == boss.AbilityState)
        {
            requested = null;
            return;
        }
        if (state != boss.IdleState && state != boss.MoveState) return;

        holder.ResetCooldown(requested);
        vital.Recovery(VitalStatType.Mana, float.MaxValue);
        input.ClearCommands();
        input.SetSkill(requested);
        isCommandGiven = true;
    }

    private void OnEnemyDeath(object payload)
    {
        if (boss == null || !ReferenceEquals(payload, boss.gameObject)) return;
        analyz.enabled = true;
        boss = null;
        requested = null;
    }
}
