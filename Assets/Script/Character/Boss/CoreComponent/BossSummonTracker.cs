using System.Collections.Generic;
using UnityEngine;
using VContainer;

/// <summary>
/// Spawns the boss's minions and remembers which are alive. Each one is counted in the room like any enemy, so
/// the doors open only when the boss and every minion are gone.
/// </summary>
public class BossSummonTracker : CoreComponentBase<BossCore>
{
    private struct Minion
    {
        public GameObject Instance;
        public bool IsElite;
    }

    private readonly List<Minion> minions = new List<Minion>();
    private IObjectPoolService pool;

    public int AliveCount => minions.Count;

    public bool HasElite
    {
        get
        {
            for (int i = 0; i < minions.Count; i++)
            {
                if (minions[i].IsElite) return true;
            }
            return false;
        }
    }

    private BossData Data => Core.Boss.Data;

    [Inject]
    public void Construct(IObjectPoolService pool)
    {
        this.pool = pool;
    }

    private void OnEnable() => EventManager.Resgister(EventID.ON_ENEMY_DEATH, OnEnemyDeath);

    private void OnDisable()
    {
        EventManager.UnResgister(EventID.ON_ENEMY_DEATH, OnEnemyDeath);
        minions.Clear();
    }

    /// <summary>One use of the summon skill: commons in phase 1; in phase 2 an elite, or commons while one lives.</summary>
    public void SummonWave(int phase)
    {
        if (phase <= 1) Summon(Data.CommonMinion, Data.CommonCountPhaseOne, false);
        else if (HasElite) Summon(Data.CommonMinion, Data.CommonCountWithElite, false);
        else SummonElite();
    }

    public void SummonElite() => Summon(Data.EliteMinion, 1, true);

    /// <summary>
    /// Removes every living minion. Call before the boss's own ON_ENEMY_DEATH, while the boss still counts:
    /// the room must reach 0 on the boss, not here.
    /// </summary>
    public void DespawnAll()
    {
        int removed = minions.Count;
        if (removed == 0) return;
        for (int i = 0; i < removed; i++) pool.Despawn(minions[i].Instance);
        minions.Clear();
        // Not ON_ENEMY_DEATH: that one would also drop an item for each minion.
        EventManager.Emit(EventID.ON_DONE_SPAWN_ENEMY, -removed);
    }

    private void Summon(BossMinion minion, int count, bool isElite)
    {
        if (minion == null || minion.Prefab == null)
        {
            Debug.LogWarning($"[{nameof(BossSummonTracker)}] {Core.Boss.name}: no {(isElite ? "elite" : "common")} minion prefab in {nameof(BossData)}.", this);
            return;
        }
        int spawned = 0;
        for (int i = 0; i < count; i++)
        {
            GameObject instance = pool.Spawn(minion.Prefab, SpawnPoint(360f / count * i), Quaternion.identity);
            if (instance == null) continue;
            // Same contract as EnemySpawner.ApplyData(): the data is applied after every spawn.
            if (instance.TryGetComponent(out Entity entity))
            {
                EntityData data = minion.Data != null ? minion.Data : entity.Data;
                if (data != null) entity.SetCharacterData(data);
            }
            minions.Add(new Minion { Instance = instance, IsElite = isElite });
            spawned++;
        }
        if (spawned > 0) EventManager.Emit(EventID.ON_DONE_SPAWN_ENEMY, spawned);
    }

    // A point around the boss, or the boss's own place when that point is a wall.
    private Vector2 SpawnPoint(float angle)
    {
        Vector2 center = Core.Boss.transform.position;
        Vector2 point = center + (Vector2)(Quaternion.Euler(0f, 0f, angle) * Vector2.down) * Data.SummonRadius;
        PathfindingGrid grid = EnemyManager.Instance != null ? EnemyManager.Instance.Grid : null;
        return grid != null && grid.IsLineWalkable(center, point) ? point : center;
    }

    private void OnEnemyDeath(object payload)
    {
        if (payload is not GameObject dead) return;
        for (int i = minions.Count - 1; i >= 0; i--)
        {
            if (minions[i].Instance == dead) minions.RemoveAt(i);
        }
    }
}
