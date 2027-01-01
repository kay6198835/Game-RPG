using System;
using System.Collections;
using UnityEngine;

public class SpiralEmitter : SpawnEffectMono
{
    [SerializeField] private SpawnProjectileBase projectile;
    [Min(1)]
    [SerializeField] private int arms = 4;
    [Min(0.05f)]
    [SerializeField] private float fireInterval = 0.15f;
    [SerializeField] private float turnSpeed = 60f;
    [SerializeField] private float projecttileLifetime = 1.5f;
    [Tooltip("Seconds it keeps firing before it despawns. Replaces the lifetime given by the spawner.")]
    [Min(0.1f)]
    [SerializeField] private float duration = 5f;

    private float _angle;
    private float _endTime;

    public override void Launch(float lifetime, AbilityContext context, Action<AbilityContext> callback)
    {
        base.Launch(duration, context, callback);
        _angle = 0f;
        _endTime = Time.time + _duration;
        StartCoroutine(Emit());
    }

    void OnDisable()
    {
        _context = null;
    }

    private IEnumerator Emit()
    {
        var wait = new WaitForSeconds(fireInterval);
        while (true)
        {
            Fire();
            _angle = Mathf.Repeat(_angle + turnSpeed * fireInterval, 360f);
            yield return wait;
        }
    }

    void On()
    {
        StartCoroutine(Emit());
    }


    private void Fire()
    {
        Vector3 previousForward = _context.Forward;
        for (int i = 0; i < arms; i++)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, _angle + i * 360f / arms);
            _context.Forward = rotation * Vector3.right;
            _context.Services.Pool
            .Spawn(projectile.gameObject, transform.position, rotation)
            .GetComponent<SpawnProjectileBase>().Launch(projecttileLifetime, _context, _callback);
        }
        _context.Forward = previousForward;
    }
}