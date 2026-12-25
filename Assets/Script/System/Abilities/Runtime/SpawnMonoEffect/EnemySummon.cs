using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Spawns one enemy at <see cref="AbilityContext.TargetPoint"/>, so a WavePointEmitter gives one per point. The tier is
/// rolled first and then one of its enemies, like DepotItem does. The enemy counts in the room.
/// </summary>
[CreateAssetMenu(menuName = "Game/Abilities/Effects/Enemy Summon Effect")]
public class EnemySummon : DeliveryEffectBase
{
    [Tooltip("Spawned for every entry; the entry's data makes it that enemy.")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private List<EnemySummonEntry> enemies = new List<EnemySummonEntry>();

    // The value of a tier is its rate in percent.
    private static readonly RarityTierEnemy[] Tiers =
        { RarityTierEnemy.Common, RarityTierEnemy.Rare, RarityTierEnemy.Epic, RarityTierEnemy.Legendary };

    // The SubEffects are not run: a summon hits nobody.
    public override void Apply(AbilityContext context)
    {
        if (context?.Caster == null) return;
        // A boss that died after the cast must not add enemies to a room that may be cleared.
        Boss boss = context.Caster.Transform.GetComponentInParent<Boss>();
        if (boss != null && boss.StateMachine.CurrentState == boss.DeathState) return;

        EntityData data = RollEnemy();
        if (enemyPrefab == null || data == null)
        {
            Debug.LogWarning($"[{nameof(EnemySummon)}] {name}: the enemy prefab is not assigned or no entry has data.", this);
            return;
        }
        GameObject enemy = context.Services.Pool.Spawn(enemyPrefab, PointInRoom(context), Quaternion.identity);
        if (enemy == null) return;
        // Same contract as EnemySpawner.ApplyData(): the data is applied after every spawn.
        if (enemy.TryGetComponent(out Entity entity)) entity.SetCharacterData(data);
        EventManager.Emit(EventID.ON_DONE_SPAWN_ENEMY, 1);
    }

    // Unlike DepotItem there is no "nothing" band: the rates of the tiers that have an enemy share the whole roll.
    private EntityData RollEnemy()
    {
        float total = 0f;
        for (int i = 0; i < Tiers.Length; i++)
        {
            if (PickOfTier(Tiers[i]) != null) total += (int)Tiers[i];
        }
        float roll = Random.Range(0f, total);
        EntityData picked = null;
        for (int i = 0; i < Tiers.Length; i++)
        {
            EntityData ofTier = PickOfTier(Tiers[i]);
            if (ofTier == null) continue;
            picked = ofTier;
            roll -= (int)Tiers[i];
            if (roll < 0f) break;
        }
        return picked;
    }

    // Reservoir sampling: even odds inside the tier, empty entries skipped, no allocation.
    private EntityData PickOfTier(RarityTierEnemy tier)
    {
        EntityData chosen = null;
        int seen = 0;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].rarity != tier || enemies[i].data == null) continue;
            seen++;
            if (Random.Range(0, seen) == 0) chosen = enemies[i].data;
        }
        return chosen;
    }

    // An enemy inside a wall cannot be reached, and the doors would never open.
    private static Vector2 PointInRoom(AbilityContext context)
    {
        Vector2 point = context.TargetPoint;
        PathfindingGrid grid = EnemyManager.Instance != null ? EnemyManager.Instance.Grid : null;
        return grid == null || grid.IsLineWalkable(point, point) ? point : (Vector2)context.Caster.Transform.position;
    }
}

[Serializable]
public class EnemySummonEntry
{
    public RarityTierEnemy rarity = RarityTierEnemy.Common;
    public EntityData data;
}
