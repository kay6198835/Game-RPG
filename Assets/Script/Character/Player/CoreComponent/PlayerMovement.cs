using UnityEngine;
using VContainer;

public class PlayerMovement : MovementBase<Core>
{
    IObjectResolver resolver;
    [SerializeField] SpawnMono dashEffectPrefab;
    GameObject dashEffectInstance;
    IObjectPoolService objectPoolManager;
    [Range(0.1f, 20f)]
    private float dashPower;
    [Inject]
    public void Construct(IObjectResolver resolver, IObjectPoolService objectPoolManager)
    {
        this.resolver = resolver;
        this.objectPoolManager = objectPoolManager;
    }
    public override void Setup()
    {
        base.Setup();
        dashPower = GameConstants.SettingStats.DASH_POWER;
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
        rb.velocity = direction.normalized * MoveSpeed * dashPower;
        dashEffectInstance = objectPoolManager.Spawn(dashEffectPrefab.gameObject, transform.position, Quaternion.identity);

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
