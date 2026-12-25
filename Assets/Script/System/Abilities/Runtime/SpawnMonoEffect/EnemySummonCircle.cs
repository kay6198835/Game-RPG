using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// A CircleSummon that calls enemies. OnEnable draws them from the list of each phase, by rarity and weight like
/// RoomModel does; the Execute event spawns the ones drawn for the caster's phase. They count in the room like any enemy.
/// </summary>
public class EnemySummonCircle : SpawnSummonBase
{
    [Tooltip("One element per boss phase. A caster without phases uses the first.")]
    [SerializeField] private List<EnemySummonPhase> phases = new List<EnemySummonPhase>();
    [SerializeField, Min(1)] private int minEnemies = 1;
    [SerializeField, Min(1)] private int maxEnemies = 5;
    [Tooltip("Distance from the circle to each enemy when there is more than one.")]
    [SerializeField, Min(0f)] private float radius = 1f;

    private const int RarityRolls = 4;
    private const int BudgetPerLegendaryWeight = 2;
    // Same as RoomModel: the draw stops when this share of the budget, or less, is left.
    private const float BudgetLeftover = 0.1f;
    private const float FullTurn = 360f;
    private readonly List<EnemyModal> candidates = new List<EnemyModal>();

    // Every phase, because the pool enables the circle before Launch() tells who cast it.
    private void OnEnable()
    {
        for (int i = 0; i < phases.Count; i++) Prepare(phases[i]);
    }

    // The SubEffects are not run: a summon hits nobody.
    public override void Execute()
    {
        int phase = 1;
        Boss boss = _context.Caster.Transform.GetComponentInParent<Boss>();
        if (boss != null)
        {
            // A boss that died while the circle played must not add enemies to a room that may be cleared.
            if (boss.StateMachine.CurrentState == boss.DeathState) return;
            if (boss.Core.TryGetCapability(out BossInput input)) phase = input.Phase;
        }
        List<EnemyModal> ready = phases.Count > 0 ? phases[Mathf.Clamp(phase - 1, 0, phases.Count - 1)].Ready : null;
        if (ready == null || ready.Count == 0)
        {
            Debug.LogWarning($"[{nameof(EnemySummonCircle)}] {name}: phase {phase} has no enemy with a prefab.", this);
            return;
        }
        Summon(ready);
    }

    private void Summon(List<EnemyModal> ready)
    {
        Vector2 center = transform.position;
        int spawned = 0;
        for (int i = 0; i < ready.Count; i++)
        {
            EnemyModal picked = ready[i];
            Vector2 point = ready.Count == 1 ? center : PointAround(center, FullTurn / ready.Count * i, radius);
            GameObject enemy = _context.Services.Pool.Spawn(picked.Prefab, point, Quaternion.identity);
            if (enemy == null) continue;
            spawned++;
            // Same contract as EnemySpawner.ApplyData(): the data is applied after every spawn.
            if (!enemy.TryGetComponent(out Entity entity)) continue;
            EntityData data = picked.Data != null ? picked.Data : entity.Data;
            if (data != null) entity.SetCharacterData(data);
        }
        if (spawned > 0) EventManager.Emit(EventID.ON_DONE_SPAWN_ENEMY, spawned);
    }

    private void Prepare(EnemySummonPhase phase)
    {
        phase.Ready ??= new List<EnemyModal>();
        phase.Ready.Clear();
        int budget = Budget(phase.enemies);
        int left = budget;
        while (phase.Ready.Count < maxEnemies && (phase.Ready.Count < minEnemies || left > budget * BudgetLeftover))
        {
            EnemyModal picked = Pick(phase.enemies, left);
            if (picked == null) return;
            phase.Ready.Add(picked);
            left -= picked.weight;
        }
    }

    // Twice the weight of the heaviest Legendary; without a Legendary in the list, of its heaviest enemy.
    private static int Budget(List<EnemyModal> enemies)
    {
        int legendary = 0;
        int heaviest = 0;
        for (int i = 0; i < enemies.Count; i++)
        {
            EnemyModal enemy = enemies[i];
            if (enemy == null || enemy.Prefab == null) continue;
            heaviest = Mathf.Max(heaviest, enemy.weight);
            if (enemy.rarityTier == RarityTierEnemy.Legendary) legendary = Mathf.Max(legendary, enemy.weight);
        }
        return BudgetPerLegendaryWeight * (legendary > 0 ? legendary : heaviest);
    }

    // RoomModel's rule: an entry that fits in the budget passes with its rarity in percent, then one of those that
    // passed is drawn. When nothing passes after a few rolls every entry is a candidate, so the last one drawn
    // can go over the budget.
    private EnemyModal Pick(List<EnemyModal> enemies, int left)
    {
        candidates.Clear();
        for (int roll = 0; roll <= RarityRolls && candidates.Count == 0; roll++)
        {
            bool takeAll = roll == RarityRolls;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyModal enemy = enemies[i];
                if (enemy == null || enemy.Prefab == null) continue;
                if (takeAll || (enemy.weight <= left && Random.Range(0f, 100f) <= (int)enemy.rarityTier)) candidates.Add(enemy);
            }
        }
        return candidates.Count > 0 ? candidates[Random.Range(0, candidates.Count)] : null;
    }

    /// <summary>A point at this angle and distance, or the center when that point is behind a wall.</summary>
    public static Vector2 PointAround(Vector2 center, float angle, float distance)
    {
        Vector2 point = center + (Vector2)(Quaternion.Euler(0f, 0f, angle) * Vector2.down) * distance;
        PathfindingGrid grid = EnemyManager.Instance != null ? EnemyManager.Instance.Grid : null;
        return grid != null && grid.IsLineWalkable(center, point) ? point : center;
    }
}

[Serializable]
public class EnemySummonPhase
{
    public List<EnemyModal> enemies = new List<EnemyModal>();
    /// <summary>Drawn when the circle is enabled, spawned by its Execute event.</summary>
    [NonSerialized] public List<EnemyModal> Ready;
}
