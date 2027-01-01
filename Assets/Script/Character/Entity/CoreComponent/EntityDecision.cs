using System;
using UnityEngine;

public enum EntityBehavior { Patrol, Chase, Attack, Wait, Flee }

[Serializable]
public struct EntityFlags
{
    public bool hasTarget;
    public bool isAttackReady;
    public bool hasObstacle;
    public bool isBlocked;
    public bool isTooFar;
    public bool isTooClose;
}

/// <summary>
/// Reads the other components into flags and turns the flags into one EntityBehavior. States only map the
/// behavior to a state (EntityAliveState.StateFor); they do not check ranges themselves.
/// </summary>
public class EntityDecision : EntityCoreComponent<EntityCore>
{
    [Tooltip("Extra distance outside MinRange / MaxRange before an enemy that is attacking or waiting leaves that range.")]
    [SerializeField, Min(0f)] private float rangeBuffer = 0.25f;

    [Header("Runtime (read only)")]
    [SerializeField] private EntityFlags flags;
    [SerializeField] private EntityBehavior behavior;

    private EntityFindTarget findTarget;
    private EntityWeaponHolder weaponHolder;

    public EntityBehavior Behavior => behavior;

    protected override void Start()
    {
        base.Start();
        Core.GetCoreComponent(out findTarget);
        Core.GetCoreComponent(out weaponHolder);
    }

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        flags = default;
        behavior = EntityBehavior.Patrol;
    }

    public void Evaluate()
    {
        ReadFlags();
        behavior = Choose(behavior, flags);
    }

    private void ReadFlags()
    {
        float buffer = IsHolding(behavior) ? rangeBuffer : 0f;
        flags.hasTarget = findTarget.HasTarget;
        flags.isAttackReady = weaponHolder != null && weaponHolder.CallAttack();
        flags.hasObstacle = findTarget.HasObstacle;
        flags.isBlocked = IsHolding(behavior) ? findTarget.IsBlocked : findTarget.HasObstacle;
        flags.isTooFar = findTarget.Distance > ChaseDistance(findTarget.MaxRange, buffer);
        flags.isTooClose = findTarget.Distance < FleeDistance(findTarget.MinRange, buffer);
    }

    public static bool IsHolding(EntityBehavior behavior) => behavior == EntityBehavior.Attack || behavior == EntityBehavior.Wait;

    public static float ChaseDistance(float maxRange, float buffer) => maxRange + buffer;

    // Half of MinRange at least: roles with MinRange below the buffer (FastSwarm 0.2) would never flee.
    public static float FleeDistance(float minRange, float buffer) => Mathf.Max(minRange - buffer, minRange * 0.5f);

    public static EntityBehavior Choose(EntityBehavior current, in EntityFlags flags)
    {
        if (!flags.hasTarget) return EntityBehavior.Patrol;
        // A flee in progress ignores obstacles, so running behind a wall does not flip to chasing and back.
        if (current == EntityBehavior.Flee && !flags.isAttackReady && flags.isTooClose) return EntityBehavior.Flee;
        if (flags.isBlocked || flags.isTooFar) return EntityBehavior.Chase;
        if (flags.isAttackReady && !flags.hasObstacle) return EntityBehavior.Attack;
        if (flags.isTooClose && !flags.isAttackReady) return EntityBehavior.Flee;
        return EntityBehavior.Wait;
    }
}
