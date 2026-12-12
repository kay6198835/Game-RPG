using System;
using System.Collections;
using UnityEngine;
[CreateAssetMenu(menuName = "Game/Abilities/Effects/Spawn Summon Effect")]
public class SpawnSummonEffect : SpawnEffectBase
{

    [SerializeField] protected SpawnPositionType PositionType = SpawnPositionType.Origin;
    [SerializeField] protected SpawnRotationType RotationType = SpawnRotationType.Summon;
    // protected override float Angle(AbilityContext context)
    // {
    //     return 0;
    // }
    public override bool TryCast(AbilityContext context)
    {
        if (!base.TryCast(context)) return false;
        // PENDING (owner fixes later), 2026-11-26: the Casting phase is the power build-up phase, not the spawn.
        // Calling Apply here spawned the summon a second time (TryCast in Casting + Apply in Do) → every hit and
        // SubEffect ran twice (Rain Arrows, Consecrate). Apply is the only spawn until the Casting flow is redesigned.
        // base.Apply(context);
        return true;
    }

    //Callback
    protected override void Execute(AbilityContext currentContext)
    {
        ApplyOnHitEffects(currentContext);
    }
    protected override Vector2 SpawnPos(AbilityContext context)
    {
        switch (PositionType)
        {
            case SpawnPositionType.Origin:
                return context.Origin;
            case SpawnPositionType.Target:
                return context.TargetPoint;
            case SpawnPositionType.Caster:
                return context.Caster.Transform.position;
            default:
                return Vector2.zero;
        }
    }
    protected override float Angle(AbilityContext context)
    {
        Vector2 dir = new Vector2(context.Forward.x, context.Forward.y);
        switch (RotationType)
        {

            case SpawnRotationType.Direction:
                if (dir.sqrMagnitude < 0.01f)
                    dir = Vector2.right;
                dir.Normalize();
                float currentRotation = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                currentRotation = Mathf.Repeat(currentRotation, 360f);

                var dirIndex = Mathf.RoundToInt(currentRotation / 45f) % 8;
                var angleDirIndex = currentRotation - dirIndex * 45f;
                return angleDirIndex;
            case SpawnRotationType.Projectile:
                if (dir.sqrMagnitude < 0.01f)
                    dir = Vector2.right;
                dir.Normalize();
                return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            case SpawnRotationType.Summon:
                return 0;

            default:
                return 0;
        }
    }
}
[SerializeField]
public enum SpawnPositionType
{
    Origin, // player's position when cast
    Target, // mouse point when cast
    Caster, // abilityHolder's position when cast
}
public enum SpawnRotationType
{
    Projectile, // rotation to target point
    Summon, // rotation 0
    Direction, // rotation to direction vector, with small angle offset
}