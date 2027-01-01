using UnityEngine;

public interface IProjectilePayload
{
    /// <summary>
    /// Called once per valid hit, after the projectile has filtered by targetMask.
    /// attackPosition (where the attacker stood) and power are the values snapshotted at launch;
    /// the implementer decides what power means.
    /// </summary>
    void OnHit(Collider2D target, Vector2 attackPosition, float power);
}