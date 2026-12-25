using UnityEngine;

/// <summary>
/// SpawnSummonEffect that drops a random number of its Prefab, spread evenly around the position it would use.
/// </summary>
[CreateAssetMenu(menuName = "Game/Abilities/Effects/Spawn Many Summon Effect")]
public class SpawnManySummonEffect : SpawnSummonEffect
{
    [SerializeField, Min(1)] private int minCount = 1;
    [SerializeField, Min(1)] private int maxCount = 5;
    [Tooltip("Distance from the position to each spawned object.")]
    [SerializeField, Min(0f)] private float spreadRadius = 3f;

    public override void Apply(AbilityContext context)
    {
        if (Prefab == null || context?.Caster == null)
        {
            Debug.LogWarning($"[{nameof(SpawnManySummonEffect)}] {name}: Prefab is not assigned or the caster is missing.");
            return;
        }
        Vector2 center = SpawnPos(context);
        int count = Random.Range(minCount, Mathf.Max(minCount, maxCount) + 1);
        float firstAngle = Random.Range(0f, 360f);
        for (int i = 0; i < count; i++)
        {
            SpawnAt(context, EnemySummonCircle.PointAround(center, firstAngle + 360f / count * i, spreadRadius));
        }
    }
}
