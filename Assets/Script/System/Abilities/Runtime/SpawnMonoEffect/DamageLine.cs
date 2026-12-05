using System;
using UnityEngine;
[RequireComponent(typeof(BoxCollider2D))]
public class DamageLine : SpawnSummonBase
{
    Vector2 spawnPosition;
    Quaternion spawnRotation;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private int maxTargets = 4;
    [SerializeField] private int randomIndex;
    private Collider2D[] _buffer;
    private BoxCollider2D lineAreaCollider;
    private ContactFilter2D _filter;
    protected override void Awake()
    {
        base.Awake();
        if (lineAreaCollider == null)
            lineAreaCollider = GetComponent<BoxCollider2D>();
        _buffer = new Collider2D[maxTargets];
        _filter = new ContactFilter2D { useLayerMask = true, layerMask = layerMask, useTriggers = true };
    }
    override public void Launch(float lifetime, AbilityContext context, Action<AbilityContext> callback)
    {
        base.Launch(lifetime, context, callback);
        Vector2 dir = ((Vector2)_context.Forward).normalized;
        spawnRotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.left, dir));

        Vector2 nearEdgeLocal = new Vector2(lineAreaCollider.offset.x + lineAreaCollider.size.x * 0.5f, lineAreaCollider.offset.y);
        Vector2 caster = _context.Caster.Transform.position;
        transform.rotation = spawnRotation;
        transform.position = caster - (Vector2)(spawnRotation * nearEdgeLocal);
    }

    public override void Execute()
    {
        int n = lineAreaCollider.OverlapCollider(_filter, _buffer);
        for (int i = 0; i < n; i++)
        {
            if (!_buffer[i].TryGetComponent(out INegativeReceiver _)) continue;
            _context.Target = _buffer[i];
            base.Execute();
        }
    }
}