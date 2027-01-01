using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleSummon : SpawnSummonBase
{
    [SerializeField] public SpawnEffectMono spawnPrefab;
    public override void Execute()
    {
        SpawnEffectMono spawn = _context.Services.Pool.
        Spawn(spawnPrefab.gameObject, transform.position, Quaternion.identity)
        .GetComponent<SpawnEffectMono>();
        spawn.Launch(0, _context, _callback);
    }
}
