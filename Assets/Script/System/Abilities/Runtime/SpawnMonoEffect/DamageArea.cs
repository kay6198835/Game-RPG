using System;
using UnityEngine;
public class DamageArea : SpawnSummonBase
{
    [SerializeField] private float radius = 2f;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private int maxTargets = 4;
    [SerializeField] private int randomIndex;
    private Collider2D[] _buffer;
    private float _hitRadius;
    private Vector3 _prefabScale;

    protected override void Awake()
    {
        base.Awake();
        _buffer = new Collider2D[maxTargets];
        _prefabScale = transform.localScale;
    }
    public override void Launch(float lifetime, AbilityContext context, Action<AbilityContext> callback)
    {
        base.Launch(lifetime, context, callback);
        // Read now: the context is shared and AreaRadius is restored before Execute runs.
        _hitRadius = context.AreaRadius > 0f ? context.AreaRadius : radius;
        // The object comes from the pool, so the scale is set on every launch.
        transform.localScale = radius > 0f ? _prefabScale * (_hitRadius / radius) : _prefabScale;
        randomIndex = UnityEngine.Random.Range(0, 10);
        animator.SetFloat("Index", randomIndex);
    }
    public override void Execute()
    {
        int n = Physics2D.OverlapCircleNonAlloc(transform.position, _hitRadius, _buffer, layerMask);
        for (int i = 0; i < n; i++)
        {
            if (!_buffer[i].TryGetComponent(out INegativeReceiver _)) continue;
            _context.Target = _buffer[i];
            base.Execute();
        }
    }
}