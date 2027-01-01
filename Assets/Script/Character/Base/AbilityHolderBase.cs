using System.Collections.Generic;
using UnityEngine;
using VContainer;

/// <summary>
/// Shared Abilities v2 owner of Player, Entity and Boss: holds the equipped abilities, any number of them, and
/// drives the Start → Cast → Do → Exit instance. Which abilities are equipped and how one is chosen (player: slot,
/// boss: definition, enemy: list order) belongs to the subclass. Aim comes from ICharacterInput and costs from
/// IVitalComponent, so the same AbilityDefinition runs on every side.
/// </summary>
public abstract class AbilityHolderBase<TCore> : CoreComponentBase<TCore>, IAbilityOwner where TCore : CoreBase
{
    [field: SerializeField] public bool IsHolding { get; protected set; }
    [SerializeField] protected AbilityInstance currentAbility;

    protected readonly List<AbilityInstance> _abilities = new();
    protected IObjectPoolService objectPoolService;
    private RoomGridController roomGrid;
    protected IAbilityServices services;
    protected IVitalComponent<TCore> vital;
    protected IStatService statService;
    protected ICharacterInput input;
    protected Animator animator;

    public Transform Transform => this.transform;
    public AbilityState CurrentAbilityState => currentAbility?.State ?? AbilityState.Start;
    public AbilityActivationType CurrentActivationType => currentAbility.Definition.ActivationType;
    public AbilityDefinition CurrentDefinition => currentAbility?.Definition;

    // Lazy: a pooled enemy runs Awake before Pool.Spawn() injects it, so the pool is not known yet in Setup().
    protected IAbilityServices Services => services ??= new AbilityServices(objectPoolService);
    protected IVitalComponent<TCore> Vital
    {
        get
        {
            if (vital == null) Core.TryGetCapability(out vital);
            return vital;
        }
    }
    protected IStatService StatService
    {
        get
        {
            if (statService == null) Core.TryGetCapability(out statService);
            return statService;
        }
    }
    protected ICharacterInput CharacterInput
    {
        get
        {
            if (input == null) Core.TryGetCapability(out input);
            return input;
        }
    }
    protected Animator Animator => animator != null ? animator : (animator = GetComponentInParent<Animator>());

    [Inject]
    public void Construct(IObjectPoolService pool, RoomGridController roomGrid)
    {
        objectPoolService = pool;
        this.roomGrid = roomGrid;
    }

    /// <summary>Adds every ability of the current CharacterData, never of the weapon. The old ones are already gone.</summary>
    protected abstract void EquipAbilities();

    protected override void Start()
    {
        base.Start();
    }

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        IsHolding = false;
    }

    /// <summary>Re-equips every ability from CharacterData, dropping the previous data's abilities first.</summary>
    public void SetAbility()
    {
        _abilities.Clear();
        currentAbility = null;
        EquipAbilities();
    }

    /// <summary>Ticks cooldowns and hold timers. Called by the character's alive state, never by the holder.</summary>
    public void Processing()
    {
        float dt = Time.deltaTime;

        for (int i = 0; i < _abilities.Count; i++)
        {
            _abilities[i].Tick(dt);
        }
    }

    public float GetCurrentStatValue(VitalStatType statType)
    {
        return Vital.GetCurrentStatValue(statType);
    }

    public float GetCurrentStatValue(StatType statType)
    {
        return StatService.GetStatValue(statType);
    }
    public virtual float AbilityHaste => 0f;
    public virtual float ManaCostIncrease => 0f;

    public void PayCost(VitalStatType statType, float amount)
    {
        Vital.Reduction(statType, amount);
    }
    public Vector2 DirectorForward()
    {
        return CharacterInput.AimDirection;
    }
    public int DirectorForwardIndex()
    {
        return CharacterInput.AimDirectionIndex;
    }
    public Vector2 TargetPosition()
    {
        return CharacterInput.AimPoint;
    }
    /// <summary>Centre of the current room; the caster's position while no room is loaded.</summary>
    public Vector2 RoomCenter()
    {
        RoomCell room = roomGrid != null ? roomGrid.CurrentRoom : null;
        return room != null ? room.transform.position : transform.position;
    }

    protected AbilityInstance AddAbility(AbilityDefinition definition)
    {
        var instance = new AbilityInstance(definition, this, Services);
        _abilities.Add(instance);
        return instance;
    }

    /// <summary>Makes the ability the current one; false when it is null or cannot start now.</summary>
    protected bool TrySelect(AbilityInstance instance)
    {
        if (instance == null) return false;
        currentAbility = instance;
        if (!currentAbility.CanStart()) return false;
        ApplyAnimatorOverride(currentAbility.Definition);

        return true;
    }

    public void HandleInput()
    {
        if (currentAbility == null) return;
        var instance = currentAbility;
        var def = instance.Definition;
        if (def == null)
            return;
        switch (instance.State)
        {
            case AbilityState.Start:
                instance.ActivateInstant();
                break;
            case AbilityState.Cast:
                instance.CastInstant();
                break;
            case AbilityState.Do:
                instance.DoInstant();
                break;
            case AbilityState.Exit:
                instance.Exit();
                break;
        }
    }

    public void ChangeNextState()
    {
        if (currentAbility == null) return;
        var instance = currentAbility;
        switch (instance.State)
        {
            case AbilityState.Start:
                instance.ChangeState(AbilityState.Cast);
                break;
            case AbilityState.Cast:
                instance.ChangeState(AbilityState.Do);
                break;
            case AbilityState.Do:
                instance.ChangeState(AbilityState.Exit);
                break;
            case AbilityState.Exit:
                break;
        }
    }

    public void StartHold()
    {
        IsHolding = true;
        currentAbility.StartHold();
        currentAbility.ChangeState(AbilityState.Start);
    }

    public void CancelHold()
    {
        IsHolding = false;
        currentAbility.CancelHold();
    }

    protected void ApplyAnimatorOverride(AbilityDefinition definition)
    {
        if (definition.AnimatorOverride == null) return;
        Animator.runtimeAnimatorController = definition.AnimatorOverride;
    }
}
