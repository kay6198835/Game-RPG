using UnityEngine;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Shared weapon-using layer of Player and Entity: holds the equipped <see cref="Weapon"/> and drives
/// its attack lifecycle (CanAttack → Attack → MakeDamage → EndDamage → CanChain). Damage is computed
/// from the owner's current stats, so the same weapon works on either side. No weapon, no attack:
/// every attack entry point returns false / does nothing while <see cref="Weapon"/> is null.
/// </summary>
public abstract class WeaponHolderBase<TCore> : CoreComponentBase<TCore>, IWeaponHolder where TCore : CoreBase
{
    [SerializeField] protected Weapon weapon;

    protected IStatService statService;
    protected ICharacterInput input;
    private Animator animator;
    private ICharacter<TCore> owner;
    private IObjectResolver resolver;
    private IObjectPoolService objectPoolManager;

    public Weapon Weapon => weapon;
    public float AttackSpeed => StatService != null
        ? Mathf.Clamp(StatService.GetStatValue(StatType.AttackSpeed),
            GameConstants.SettingStats.ATTACK_SPEED_MIN, GameConstants.SettingStats.ATTACK_SPEED_MAX)
        : 1f;
    public Transform Transform => transform;
    public Transform OwnerTransform => Owner != null ? Owner.Transform : transform;
    public Animator Animator => animator != null ? animator : (animator = GetComponentInParent<Animator>());
    // Resolved lazily: EnemySpawner calls SetCharacterData() -> EquipDefaultWeapon() right after spawn,
    // before Start() has run, and the weapon reads Aim inside Equid().
    public IAimProvider Aim => Input;
    protected ICharacterInput Input => input ??= Core != null && Core.TryGetCapability(out ICharacterInput i) ? i : null;
    protected IStatService StatService => statService ??= Core != null && Core.TryGetCapability(out IStatService s) ? s : null;
    private ICharacter<TCore> Owner => owner ??= GetComponentInParent<ICharacter<TCore>>();

    [Inject]
    public void Construct(IObjectResolver resolver, IObjectPoolService objectPoolManager)
    {
        this.resolver = resolver;
        this.objectPoolManager = objectPoolManager;
    }

    protected override void Start()
    {
        base.Start();
        Core.TryGetCapability(out statService);
        Core.TryGetCapability(out input);
    }

    /// <summary>Replaces the held weapon with CharacterData.Weapon; leaves the character unarmed when the data has none.</summary>
    // Same for Player and Entity. Called on every SetCharacterData(), so the old weapon is unequipped
    // (drops its stat bonus, clears holder/aim) before it goes back to the pool.
    public void EquipDefaultWeapon()
    {
        if (weapon != null)
        {
            weapon.UnEquid(this);
            objectPoolManager.Despawn(weapon.gameObject);
            weapon = null;
        }
        Weapon prefab = Core.Data != null ? Core.Data.Weapon : null;
        if (prefab == null) return;
        GameObject instance = objectPoolManager.Spawn(prefab.gameObject, OwnerTransform.position, Quaternion.identity);
        if (instance == null || !instance.TryGetComponent(out Weapon spawned)) return;
        resolver?.InjectGameObject(instance);
        weapon = spawned;
        weapon.Equid(this);
    }

    /// <summary>Starts one attack stage on the equipped weapon. Safe to call repeatedly to chain.</summary>
    public void Attack()
    {
        if (weapon == null) return;
        weapon.OnAttackEnter(this);
    }

    public bool CanAttack() => weapon != null && weapon.CanAttack();

    public bool CanChain() => weapon != null && weapon.CanChain();

    public void MakeDamage()
    {
        if (weapon == null) return;
        weapon.OnActivate(CalculateCurrentDamage());
    }

    public void EndDamage()
    {
        if (weapon == null) return;
        weapon.OnDeactivate();
    }

    protected virtual float CalculateCurrentDamage()
    {
        IStatService stats = StatService;
        float finalDamage = (stats != null ? stats.GetStatValue(StatType.PhysicalDamage) : 0f)
            + weapon.CurrentStage.attackDamage;
        if (stats != null && Utility.RollChance(stats.GetStatValue(StatType.CritChance)))
            finalDamage = finalDamage * stats.GetStatValue(StatType.CritDamage) / 100;
        return finalDamage;
    }
}
