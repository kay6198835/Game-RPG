using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Boss steering: A* path following like EntityMovement (approach and retreat), plus the teleport.
/// The target is always BossInput.AimPoint.
/// </summary>
public class BossMovement : MovementBase<BossCore>
{
    // Tried in order, starting from "straight away from the player".
    private static readonly float[] SearchAngles = { 0f, 45f, -45f, 90f, -90f, 135f, -135f };
    private const int RetreatAngleCount = 5;   // up to 90 degrees: a retreat never passes the player
    private const float MoveBackDeadZone = 0.1f;

    // Minimum time between two path requests, so a moving player does not trigger one per frame.
    [SerializeField, Range(0.05f, 1f)] private float repathInterval = 0.25f;

    private readonly List<Vector2> waypoints = new List<Vector2>();
    private int waypointIndex;
    private Vector2 destination;
    private bool hasDestination;
    private bool needsPath;
    private float nextRepathTime;
    // Raised whenever the path is dropped, so an answer requested before that is ignored.
    private int pathVersion;

    private Vector2 lastTargetCell;
    private bool hasTargetCell;
    private bool isRetreating;
    private float nextRetreatPickTime;
    private float nextTeleportTime;
    private BossInput input;

    /// <summary>The boss moves away from where it looks: the Animator plays the backward clip.</summary>
    public bool IsMoveBack { get; private set; }
    public bool IsTeleportReady => Time.time >= nextTeleportTime;

    private BossData Data => Core.Boss.Data;
    private static PathfindingGrid Grid => EnemyManager.Instance != null ? EnemyManager.Instance.Grid : null;
    private Vector2 Position => rb.position;
    private bool HasWaypoint => waypointIndex < waypoints.Count;

    protected override void Start()
    {
        base.Start();
        Core.GetCoreComponent(out input);
    }

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        ClearImpacts();
        StopMove();
        nextTeleportTime = 0f;
    }

    #region Approach / retreat
    /// <summary>Paths to the middle of the attack range; picks a new point only when the player changes grid cell.</summary>
    public void ChaseToTarget()
    {
        if (!input.HasTarget || Grid == null) return;
        if (isRetreating) StopMove();
        if (!TargetChangedCell()) return;

        Vector2 target = input.AimPoint;
        Vector2 standOff = target - input.AimDirection * PreferredDistance;
        Node node = Grid.GetNode(standOff);
        // A stand-off point behind a wall would leave the boss waiting there without seeing the player.
        bool canStand = node != null && node.Walkable && Grid.IsLineWalkable(node.WorldPosition, target);
        SetDestination(canStand ? node.WorldPosition : target);
    }

    /// <summary>Paths away from the player; keeps the picked point until it is reached.</summary>
    public void FleeTarget()
    {
        if (!input.HasTarget || Grid == null) return;
        if (isRetreating && hasDestination && !IsNear(destination)) return;
        if (Time.time < nextRetreatPickTime) return;
        nextRetreatPickTime = Time.time + repathInterval;

        StopMove();
        if (!TryFindPointAway(Data.RetreatDistance, RetreatAngleCount, true, out Vector2 point)) return;
        isRetreating = true;
        SetDestination(point);
    }

    /// <summary>Advances along the path and requests a new one when needed. Call every frame while moving.</summary>
    public void MoveToNodeTarget()
    {
        if (!hasDestination) return;
        if (HasWaypoint && IsNear(waypoints[waypointIndex])) waypointIndex++;
        if (needsPath || (!HasWaypoint && !IsNear(destination))) RequestPath();
        UpdateMoveBack();
    }

    /// <summary>Moves one physics step towards the current waypoint. Call from FixedUpdate.</summary>
    public void MoveForwardToTarget()
    {
        if (!HasWaypoint || !CanMove) return;
        Vector2 waypoint = waypoints[waypointIndex];
        // MoveTowards never oversteps, so the boss does not bounce around the point.
        rb.MovePosition(Vector2.MoveTowards(Position, waypoint, MoveSpeed * SpeedMultiplier * Time.fixedDeltaTime));
    }

    public override void Stop()
    {
        // Boss.OnEnable can enter Idle before this component has found its body.
        if (rb != null) base.Stop();
        StopMove();
    }

    private void StopMove()
    {
        waypoints.Clear();
        waypointIndex = 0;
        hasDestination = false;
        needsPath = false;
        hasTargetCell = false;
        isRetreating = false;
        IsMoveBack = false;
        nextRepathTime = 0f;
        pathVersion++;
    }

    private float PreferredDistance
    {
        get
        {
            if (statService == null) return 0f;
            float dexterity = statService.GetStatValue(StatType.DEX);
            return (Data.MinRange(dexterity) + Data.MaxRange(dexterity)) * 0.5f;
        }
    }

    private void SetDestination(Vector2 point)
    {
        destination = point;
        hasDestination = true;
        needsPath = true;
    }

    private void RequestPath()
    {
        if (Time.time < nextRepathTime) return;
        nextRepathTime = Time.time + repathInterval;
        needsPath = false;
        int version = pathVersion;
        EnemyManager.Instance.RequestPath(new PathRequest(Position, destination, path =>
        {
            if (version == pathVersion) ApplyPath(path);
        }));
    }

    private void ApplyPath(NavPath path)
    {
        if (!path.Success || path.Waypoints.Count == 0) return;
        waypoints.Clear();
        waypoints.AddRange(path.Waypoints);
        // The first waypoint is the cell the boss already stands in.
        waypointIndex = waypoints.Count > 1 ? 1 : 0;
    }

    private bool TargetChangedCell()
    {
        Node node = Grid.GetNode(input.AimPoint);
        if (node == null) return false;
        if (hasTargetCell && node.WorldPosition == lastTargetCell) return false;
        hasTargetCell = true;
        lastTargetCell = node.WorldPosition;
        return true;
    }

    // Between -deadzone and +deadzone (moving sideways) the last value stays, so the clip does not flicker.
    private void UpdateMoveBack()
    {
        if (!HasWaypoint) return;
        float dot = Vector2.Dot((waypoints[waypointIndex] - Position).normalized, input.AimDirection);
        if (dot < -MoveBackDeadZone) IsMoveBack = true;
        else if (dot > MoveBackDeadZone) IsMoveBack = false;
    }

    private bool IsNear(Vector2 point)
    {
        float padding = GameConstants.SettingStats.PADDING_NODE_VALUE;
        return (point - Position).sqrMagnitude < padding * padding;
    }
    #endregion

    #region Teleport
    /// <summary>Stops the boss and starts the cooldown, also when no free point is found afterwards.</summary>
    public void BeginTeleport()
    {
        Stop();
        nextTeleportTime = Time.time + Data.TeleportCooldown;
    }

    /// <summary>Puts the boss on a free point away from the player; stays in place when there is none.</summary>
    public void TeleportAway()
    {
        if (Grid == null || !TryFindPointAway(Data.TeleportDistance, SearchAngles.Length, false, out Vector2 point)) return;
        rb.position = point;
        rb.transform.position = point;
    }
    #endregion

    // Full distance first, then half of it, each over the search angles.
    private bool TryFindPointAway(float distance, int angleCount, bool needsClearLine, out Vector2 point)
    {
        Vector2 away = -input.AimDirection;
        for (int step = 0; step < 2; step++, distance *= 0.5f)
        {
            for (int i = 0; i < angleCount; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, SearchAngles[i]) * away;
                Node node = Grid.GetNode(Position + direction * distance);
                if (node == null || !node.Walkable) continue;
                if (needsClearLine && !Grid.IsLineWalkable(Position, node.WorldPosition)) continue;
                point = node.WorldPosition;
                return true;
            }
        }
        point = Position;
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (!HasWaypoint || rb == null) return;
        Gizmos.color = Color.cyan;
        Vector2 from = Position;
        for (int i = waypointIndex; i < waypoints.Count; i++)
        {
            Gizmos.DrawLine(from, waypoints[i]);
            from = waypoints[i];
        }
        Gizmos.color = IsMoveBack ? Color.red : Color.green;
        Gizmos.DrawWireSphere(destination, 0.15f);
    }
}
