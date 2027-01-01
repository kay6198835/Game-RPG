using System;
using UnityEngine;

[RequireComponent(typeof(ProjectileBody))]
public class SpawnProjectileBase : SpawnEffectMono, IProjectilePayload
{
    [Range(1, 30)]
    [SerializeField] protected float speed;
    [SerializeField] protected LayerMask targetMask;
    [SerializeField] protected LayerMask blockMask;
    [SerializeField, Range(0, 10)] protected int pierceCount;
    [Tooltip("Only for a projectile with one clip per direction (float \"Dir\", 0-7). Use RotationType = Direction on its spawn effect.")]
    [SerializeField] protected Animator directionAnimator;
    [Tooltip("Fly from the spawn point to the target point. Off: fly parallel to the caster's aim.")]
    [SerializeField] protected bool aimFromSpawnPoint;

    protected ProjectileBody _body;

    protected virtual void Awake()
    {
        _body = GetComponent<ProjectileBody>();
    }

    public override void Launch(float lifetime,
                                AbilityContext context, Action<AbilityContext> execute)
    {
        // Lifetime is owned by the body; 0 stops SpawnMono from starting a second despawn coroutine.
        base.Launch(0f, context, execute);

        var config = new ProjectileConfig
        {
            speed = speed,
            lifetime = lifetime,
            targetMask = targetMask,
            blockMask = blockMask,
        };
        Vector2 direction = aimFromSpawnPoint
            ? Utility.AimFromMuzzle(transform.position, context.TargetPoint, context.Forward)
            : (Vector2)context.Forward;
        _body.Launch(direction, config, this, context.Origin);
        if (directionAnimator != null)
        {
            directionAnimator.SetFloat(GameConstants.AnimationName.Parameter.DIR, context.DirectionIndex);
            directionAnimator.Update(0f);
        }
    }

    public void OnHit(Collider2D target, Vector2 attackPosition, float power)
    {
        if (_context == null || _callback == null) return;
        // Set-then-invoke: always assign (null for a non-hurtbox) so a stale target is never reused.
        _context.Target = target.TryGetComponent(out INegativeReceiver _) ? target : null;
        _callback.Invoke(_context);
    }
}