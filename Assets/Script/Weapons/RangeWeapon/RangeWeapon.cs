using UnityEngine;
using VContainer;

public class RangeWeapon : Weapon, IProjectilePayload
{
    [Header("Range")]
    [SerializeField] private Vector2 firePoint;
    [SerializeField] private float spawnOffset = 0.5f;
    private IObjectPoolService _objectPoolService;

    private float nextFireTime;
    private Vector2 attackAimPoint;

    private RangeWeaponStats StatsRange => stats as RangeWeaponStats;
    private RangeAttackSO CurrentRangeStage => currentStage as RangeAttackSO;

    [Inject]
    public void Construct(IObjectPoolService objectPoolService)
    {
        _objectPoolService = objectPoolService;
    }

    public override bool CanAttack() =>
        base.CanAttack() && StatsRange != null
        && _objectPoolService != null;

    public override bool CanChain()
    {
        if (!CanAttack()) return false;
        return StatsRange.AutoFire || CurrentStageIndex != 0;
    }

    public override void Equid(IWeaponHolder weaponHolder)
    {
        base.Equid(weaponHolder);
    }

    public override void OnAttackEnter(IWeaponHolder user)
    {
        base.OnAttackEnter(user);
        attackAimPoint = aim.AimPoint;
    }

    public override void OnActivate(float finalDamage)
    {
        var stage = CurrentRangeStage;
        if (holder == null || stage == null || stage.ProjectilePrefab == null) return;

        // Read on the fire event, not in OnAttackEnter: the attack clip moves the holder to the hand.
        Vector2 muzzle = holder.Transform.position;
        Vector2 attackPosition = holder.OwnerTransform.position;
        Vector2 shotDirection = Utility.AimFromMuzzle(muzzle, attackAimPoint, dirAttackt);
        firePoint = muzzle + shotDirection * spawnOffset;

        ProjectileConfig config = stage.ProjectileConfig;

        float baseAngle = Mathf.Atan2(shotDirection.y, shotDirection.x) * Mathf.Rad2Deg;
        float step = stage.ProjectileCount > 1
            ? stage.SpreadAngle / (stage.ProjectileCount - 1)
            : 0f;
        float startAngle = baseAngle - stage.SpreadAngle * 0.5f;

        for (int i = 0; i < stage.ProjectileCount; i++)
        {
            float angle = stage.ProjectileCount > 1 ? startAngle + step * i : baseAngle;
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            GameObject go = _objectPoolService.Spawn(stage.ProjectilePrefab, firePoint, rotation);

            if (go != null && go.TryGetComponent(out ProjectileBody body))
                body.Launch(rotation * Vector3.right, config, this, attackPosition, finalDamage);
        }
        nextFireTime = Time.time + stage.RecoveryTime;
    }

    // Reads only its arguments — never weapon state — so a shot in flight keeps the damage and the
    // attacker position it was fired with even after another shot, a stage change or an unequip.
    public void OnHit(Collider2D target, Vector2 attackPosition, float power)
    {
        if (target.TryGetComponent(out INegativeReceiver receiver))
            receiver.TakeDamage(power, attackPosition);
    }

    private void OnDrawGizmosSelected()
    {
        if (firePoint != null && currentStage != null)
        {
            Gizmos.DrawLine(firePoint,
                firePoint + firePoint * currentStage.attackRange);
        }
    }
}