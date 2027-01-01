using UnityEngine;

public class PlayerMovement : MovementBase<Core>
{
    private float Evasion => statService != null ? statService.GetStatValue(StatType.Evasion) : 0f;

    public override void Setup()
    {
        base.Setup();
    }
    // Kept under its original (misspelt) name: five player states call it.
    public void SetVeclocity(Vector2 velocity)
    {
        SetVelocity(velocity);
    }

    // NEED CHECK: new 2026-11-04 — moves along a direction at the MoveSpeed stat (was computed in PlayerMoveState).
    /// <summary>Sets the velocity to direction × MoveSpeed stat; pass Vector2.zero to stop.</summary>
    public void Move(Vector2 direction)
    {
        SetVelocity(direction * MoveSpeed);
    }

    public void Dash(Vector2 direction)
    {
        float dashSpeed = MoveSpeed * GameConstants.SettingStats.DASH_MOVE_SPEED_FACTOR
            + Evasion * GameConstants.SettingStats.DASH_EVASION_FACTOR;
        rb.velocity = direction.normalized * dashSpeed;
    }

    private float nextDashTime;

    // DEC-013: Root (MoveSpeed 0) and Stun (a movement lock) block the dash input; a cooldown stops spamming.
    public bool CanDash => !IsLocked && MoveSpeed > 0f && Time.time >= nextDashTime;

    public void StartDashCooldown()
    {
        nextDashTime = Time.time + GameConstants.SettingStats.DASH_COOLDOWN;
    }

    public void ExitDash()
    {
        rb.velocity = Vector2.zero;
    }
}
