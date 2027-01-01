using UnityEngine;

public class EntityFindTarget : EntityCoreComponent<EntityCore>
{
    [Header("Target")]
    [SerializeField] private Transform target;

    // NEED CHECK: was a serialized field, 0 on EnemyPrefab and assigned nowhere, so IsInFOV() never saw a
    // target (inbox NOTE-20261104-6). Detection range is EntityData.rangeCheckFieldOfView, per role
    // (owner decision 2026-11-04; briefly MaxRange the same day). Must stay >= MaxRange.
    //[SerializeField] private float range;
    private float range => Core != null ? Core.Entity.Data.RangeView(MaxRange) : 0f;
    private float fieldOfView => Core != null ? (Core.Entity.Data.AngleView(statService != null ? statService.GetStatValue(StatType.INT) : 0f)) : 0f;
    [Tooltip("Seconds the line to the player must stay blocked before IsBlocked; stops flicker at wall corners.")]
    [SerializeField, Range(0f, 1f)] private float blockedDelay = 0.15f;
    private float blockedTime;

    [SerializeField] private LayerMask player;
    [SerializeField] private LayerMask obstracles;

    [SerializeField] private Collider2D collider;
    [SerializeField] private float distanceToPlayer = float.MaxValue;

    // NEED CHECK: removed — one value on the shared EnemyPrefab (0.5 / 1) for every role. Now per-role stats.
    //[Header("Attack Range")]
    //[Range(0, 20)]
    //[SerializeField] private float minRange;
    //[Range(0, 20)]
    //[SerializeField] private float maxRange;

    [SerializeField] private EntityInput entityInput;
    private IStatService statService;

    private float Dexterity => statService != null ? statService.GetStatValue(StatType.DEX) : 0f;
    /// <summary>EntityData.MinRange: the entity backs off when the target is closer than this.</summary>
    public float MinRange => Core != null ? Core.Entity.Data.MinRange(Dexterity) : 0f;
    /// <summary>EntityData.MaxRange: the entity attacks when the target is at most this far.</summary>
    public float MaxRange => Core != null ? Core.Entity.Data.MaxRange(Dexterity) : 0f;

    /// <summary>Distance to the player as of the last DistanceToPlayer() call.</summary>
    public float Distance => distanceToPlayer;

    /// <summary>An obstacle stands between the entity and the locked player this frame.</summary>
    public bool HasObstacle { get; private set; }

    /// <summary>HasObstacle without a break for blockedDelay seconds.</summary>
    public bool IsBlocked => HasObstacle && blockedTime >= blockedDelay;

    public Transform Target => target;

    public float FieldOfView => fieldOfView;
    public float Range => range;
    public bool isLockTargetConfig;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();

        Core.GetCoreComponent(out entityInput);
        // DEX (MinRange / MaxRange) and INT (view cone).
        Core.TryGetCapability(out statService);
    }

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        HasObstacle = false;
        blockedTime = 0f;
    }

    protected void OnEnable()
    {
        EventManager.Resgister(EventID.ON_ENEMY_DEATH, CaptureNotifications);
    }

    protected void OnDisable()
    {
        EventManager.UnResgister(EventID.ON_ENEMY_DEATH, CaptureNotifications);
    }

    #region Target

    public bool HasTarget =>
        entityInput != null &&
        entityInput.IsLockTarget == true;

    /// <summary>Refreshes and returns the distance to the real player position (lock or not).</summary>
    public float DistanceToPlayer()
    {
        if (entityInput == null || !entityInput.HasPlayer)
            return distanceToPlayer = float.MaxValue;

        return distanceToPlayer = Vector2.Distance(
            Core.Entity.transform.Position2D(),
            entityInput.PlayerPosition);
    }

    #endregion

    #region FOV

    /// <summary>
    /// Checks whether a position is inside the entity's detection range and view cone. No side effects.
    /// </summary>
    private bool IsInFOV(Vector2 targetPosition)
    {
        Vector2 origin = transform.position;
        Vector2 direction = targetPosition - origin;

        if (direction.sqrMagnitude > range * range)
            return false;

        if (direction.sqrMagnitude <= Mathf.Epsilon)
            return true;

        Vector2 forward = entityInput.DirectionLookVector;
        // No facing yet (spawned, or standing on its own look point): treat as all-round vision.
        if (forward.sqrMagnitude <= Mathf.Epsilon)
            return true;

        float minDot = Mathf.Cos(fieldOfView * 0.5f * Mathf.Deg2Rad);
        return Vector2.Dot(forward.normalized, direction.normalized) >= minDot;
    }

    public enum ViewResult
    {
        Seen,       // in range and view cone, nothing in between
        Blocked,    // in range and view cone, but an obstacle is in between
        OutOfView,  // out of range or outside the view cone
    }

    /// <summary>What the entity sees of the player now: range, view cone, then the obstacle raycast.</summary>
    public ViewResult CheckView()
    {
        if (entityInput == null || !entityInput.HasPlayer)
            return ViewResult.OutOfView;

        Vector2 targetPosition = entityInput.PlayerPosition;

        if (!IsInFOV(targetPosition))
            return ViewResult.OutOfView;

        return FindWall(targetPosition - (Vector2)transform.position) ? ViewResult.Blocked : ViewResult.Seen;
    }

    /// <summary>
    /// Whether the player can be seen now: range, view cone and no obstacle in between.
    /// </summary>
    public bool CanDetectTarget() => CheckView() == ViewResult.Seen;

    #endregion

    #region Find Target

    /// <summary>Locks the player when seen. Distance never releases the lock, only the player leaving the scene does.</summary>
    public void FindTargetMethod()
    {
        if (entityInput == null) return;

        if (!entityInput.HasPlayer)
        {
            entityInput.SetLockTarget(false);
            return;
        }
        if (HasTarget) return;

        if (isLockTargetConfig || CanDetectTarget())
            entityInput.SetLockTarget(true);
    }

    #endregion

    #region Obstacle

    /// <summary>Refreshes HasObstacle / IsBlocked. Called every frame by EntityAliveState.</summary>
    public void CheckObstacle()
    {
        HasObstacle = HasTarget && FindWall(entityInput.PlayerPosition - (Vector2)transform.position);
        blockedTime = HasObstacle ? blockedTime + Time.deltaTime : 0f;
    }

    private bool FindWall(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction.normalized,
            direction.magnitude,
            obstracles);

        return hit.collider != null;
    }

    #endregion

    #region Debug

    private void OnDrawGizmos()
    {
        // Detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            range);

        // FOV
        DrawFOVGizmo();
    }

    private void DrawFOVGizmo()
    {
        Vector3 origin = transform.position;

        Vector2 forward = entityInput != null && entityInput.DirectionLookVector.sqrMagnitude > Mathf.Epsilon
            ? entityInput.DirectionLookVector.normalized
            : (Vector2)transform.right;

        Vector2 leftDirection =
            Quaternion.Euler(
                0f,
                0f,
                fieldOfView * 0.5f) * forward;

        Vector2 rightDirection =
            Quaternion.Euler(
                0f,
                0f,
                -fieldOfView * 0.5f) * forward;

        Gizmos.color = Color.cyan;

        Gizmos.DrawLine(
            origin,
            origin + (Vector3)leftDirection * range);

        Gizmos.DrawLine(
            origin,
            origin + (Vector3)rightDirection * range);
    }

    #endregion

    #region Catch Enemy Death
    private void CheckRangeCapNoti()
    {
        float rangeCapNoti = range;
        if (DistanceToPlayer() < rangeCapNoti)
        {
            entityInput.SetLockTarget(true);
        }
    }

    private void CaptureNotifications(object obj = null)
    {
        if (entityInput == null || HasTarget) return;
        CheckRangeCapNoti();
    }
    #endregion
}
