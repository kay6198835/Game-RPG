using UnityEngine;

[CreateAssetMenu(fileName = "newEntityData", menuName = "Data/Entity Data/Base Data")]
public class EntityData : CharacterData
{
    // Stats, ability bindings and the weapon (was `weaponSO`) live on CharacterData, shared with PlayerData.
    [Header("Entity Component")]
    [SerializeField] private LayerMask layerMask;
    // NEED CHECK: removed — the enemy controller now lives on CharacterData.animationController (player style).
    //[SerializeField] private AnimatorOverrideController aima;

    // NEED CHECK: 2026-11-09 (stat split) — rangeView / angleView / idleDurationTime / moveDurationTime were
    // cached here by OnValidate from the authored asset (and read 0 when the asset was not recalculated yet).
    // They are now computed from the enemy's own stats, so buffs and debuffs reach them.
    [Header("Multipliers (value = stat × multiplier)")]
    [SerializeField, Min(0f)] private float maxRangeMultiplier = 0.25f;  // × DEX, attack when the target is at most this far
    [SerializeField, Min(0f)] private float minRangeMultiplier = 0.05f;  // × DEX, back off when the target is closer
    [SerializeField] private float rangeViewMultiplier = 1.2f;   // × MaxRange
    [SerializeField] private float angleMultiplier = 1.5f;       // × INT, capped at 360
    [SerializeField] private float idleMultiplier = 0.1f;        // × STR
    [SerializeField] private float moveMultiplier = 0.5f;        // × STR

    // Hit while not locked and the attacker is out of view: walk this far along the hit direction.
    [Header("Investigate on hit (distance = RangeView × random[min, max])")]
    [SerializeField, Range(0f, 2f)] private float investigateMinMultiplier = 0.5f;
    [SerializeField, Range(0f, 2f)] private float investigateMaxMultiplier = 1f;

    [Header("Hit reaction")]
    [Tooltip("Off: hits never interrupt this enemy (no TakeDamage state). It still loses HP and notices the attacker.")]
    [SerializeField] private bool flinchOnHit = true;

    public LayerMask LayerMask => layerMask;
    public bool FlinchOnHit => flinchOnHit;

    /// <summary>Farthest attack distance in world units: the character's DEX × multiplier.</summary>
    public float MaxRange(float dexterity) => dexterity * maxRangeMultiplier;

    /// <summary>Distance under which the entity backs off: the character's DEX × multiplier.</summary>
    public float MinRange(float dexterity) => dexterity * minRangeMultiplier;

    /// <summary>Investigate distance: RangeView × a random multiplier in [min, max].</summary>
    public float InvestigateDistance(float maxRange)
    {
        float min = Mathf.Min(investigateMinMultiplier, investigateMaxMultiplier);
        float max = Mathf.Max(investigateMinMultiplier, investigateMaxMultiplier);
        return RangeView(maxRange) * Random.Range(min, max);
    }

    /// <summary>Detection range: MaxRange × multiplier.</summary>
    public float RangeView(float maxRange) => maxRange * rangeViewMultiplier;

    /// <summary>View cone in degrees: the character's INT × multiplier, capped at 360.</summary>
    public float AngleView(float intelligence) => Mathf.Min(360f, intelligence * angleMultiplier);

    /// <summary>Idle time in seconds: the character's STR × multiplier.</summary>
    public float IdleDurationTime(float strength) => strength * idleMultiplier;

    /// <summary>Wander time in seconds: the character's STR × multiplier.</summary>
    public float MoveDurationTime(float strength) => strength * moveMultiplier;
}
