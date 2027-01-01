using System;
using System.Collections;
using UnityEngine;
using VContainer;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ProjectileBody : MonoBehaviour
{
    protected Rigidbody2D _rb;
    protected Collider2D _collider;
    protected IObjectPoolService _pool;
    protected ProjectileConfig _config;
    protected IProjectilePayload _payload;
    protected float _lifetime;
    protected Vector2 _attackPosition;
    protected float _power;

    [Inject]
    public void Construct(IObjectPoolService pool)
    {
        _pool = pool;
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _collider = GetComponent<Collider2D>();
        _collider.isTrigger = true;
    }

    /// <summary>
    /// Starts flight. The payload decides what a hit does; attackPosition and power are handed back to it unchanged.
    /// </summary>
    public void Launch(Vector2 direction, ProjectileConfig config,
                       IProjectilePayload payload, Vector2 attackPosition, float power = 0f)
    {
        _config = config;
        _payload = payload;
        _attackPosition = attackPosition;
        _power = power;
        _lifetime = config.lifetime;
        _rb.velocity = direction.normalized * config.speed;
        if (_lifetime > 0)
        {
            StartCoroutine(DespawnOneselfAffterDuration());
        }
    }

    protected virtual IEnumerator DespawnOneselfAffterDuration()
    {
        yield return new WaitForSeconds(_lifetime);
        _pool.Despawn(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        int layer = other.gameObject.layer;
        if (IsInMask(_config.blockMask, layer))
        {
            Despawn();
            return;
        }
        if (!IsInMask(_config.targetMask, layer)) return;


        _payload?.OnHit(other, _attackPosition, _power);

        Despawn();
    }

    // A pooled instance must never carry the previous shot's payload into its next life.
    private void OnDisable()
    {
        _payload = null;
        if (_rb != null) _rb.velocity = Vector2.zero;
    }

    private void Despawn()
    {
        _rb.velocity = Vector2.zero;
        _payload = null;

        // Only Pool.Spawn injects; a projectile placed in a scene by hand has no pool to return to.
        if (_pool == null)
        {
            Destroy(gameObject);
            return;
        }
        _pool.Despawn(gameObject);
    }

    private static bool IsInMask(LayerMask mask, int layer) => (mask.value & (1 << layer)) != 0;
}



[Serializable]
public struct ProjectileConfig
{
    [Range(1f, 60f)] public float speed;
    [Range(0.1f, 30f)] public float lifetime;
    public LayerMask targetMask;
    public LayerMask blockMask;
}