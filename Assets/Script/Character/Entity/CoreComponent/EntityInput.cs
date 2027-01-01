using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using VContainer;

public class EntityInput : CharacterInputBase<EntityCore>
{
    public override Vector2 AimDirection => directionLookVector;
    // Aim at the tracked target when there is one, otherwise straight ahead.
    public override Vector2 AimPoint => targetTransform != null
        ? (Vector2)targetTransform.position
        : (Vector2)transform.position + directionLookVector;

    [SerializeField] protected Vector2 spawnPoint;
    // [SerializeField] protected Entity entity;
    [SerializeField] protected Vector2 targetFowardPosition;
    [SerializeField] protected Transform targetTransform;
    [Header("State")]
    [SerializeField] protected bool isLockTarget = false;
    [Header("Direction Look")]
    [SerializeField] protected Vector2 directionLookVector;
    [SerializeField] protected int directionLook;
    [SerializeField] protected float directionLookAngle;
    [Header("Investigate")]
    [SerializeField] protected bool hasInvestigatePoint;
    [SerializeField] protected Vector2 investigatePoint;
    [Header("Skill")]
    [SerializeField] private SkillState state;
    [SerializeField] private SkillType skill;
    public enum SkillState
    {
        Start,
        Cast,
        Do,
    }
    public enum SkillType
    {
        Special,
        Ability
    }
    #region Read_Value
    public bool IsLockTarget { get => isLockTarget; }
    public Vector2 DirectionLookVector { get => directionLookVector; }
    //public float AngleSin { get => angleSin;}
    public float DirectionLookAngle { get => directionLookAngle; }
    public int DirectionLook { get => directionLook; }
    public Vector2 DirectionIsAttakedVector => hitDirectionVector;
    public int DirectionIsAttaked => hitDirection;
    public float DirectionIsAttakedAngle => hitDirectionAngle;
    public Vector2 SpawnPoint { get => spawnPoint; }
    public bool HasInvestigatePoint => hasInvestigatePoint;
    public Vector2 InvestigatePoint => investigatePoint;
    public SkillState State { get => state; }
    public SkillType Skill { get => skill; }

    public override int AimDirectionIndex => DirectionLook;
    #endregion

    private EntityFindTarget entityFind;
    [SerializeField] private IPlayerService _playerService;
    [Inject]
    public void Construct(IPlayerService playerService)
    {
        _playerService = playerService;
    }
    protected override void Start()
    {
        base.Start();
        Core.GetCoreComponent(out entityFind);
        this.spawnPoint = this.transform.position;
        targetTransform = _playerService.GetPlayerTransform();
    }

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        
        spawnPoint = this.transform.position;
        // A pooled enemy must not come back already locked on the player.
        isLockTarget = false;
        hasInvestigatePoint = false;
    }

    /// <summary>Turns the view (not only the sprite) toward the last hit; the view cone reads DirectionLookVector.</summary>
    public void FaceHitDirection()
    {
        if (hitDirectionVector.sqrMagnitude <= Mathf.Epsilon) return;
        targetFowardPosition = (Vector2)transform.position + hitDirectionVector;
        DirectionMethod();
    }

    public void ConsumeTakeDamage()
    {
        CancelInvoke(nameof(ResetTakeDamage));
        ResetTakeDamage();
    }

    public void SetInvestigatePoint(Vector2 point)
    {
        investigatePoint = point;
        hasInvestigatePoint = true;
    }

    public void ClearInvestigatePoint()
    {
        hasInvestigatePoint = false;
    }
    public void DirectionMethod()
    {
        // if (targetTransform != null)
        // {
        //     directionLookVector = (targetTransform.position - transform.position).normalized;
        // }
        // else
        // {

        // }
        directionLookVector = (targetFowardPosition - (Vector2)transform.position).normalized;

        AngleCalculate(directionLookVector, ref directionLookAngle, ref directionLook);
    }
    public void SetTarget(Vector2 targetPosition)
    {
        this.targetFowardPosition = targetPosition;
    }

    public void SetDirectionRadom()
    {
        directionLookAngle = Random.Range(0f, 360f);
        directionLookAngle = Mathf.Round(directionLookAngle / 45f) * 45f;
        float radian = directionLookAngle * Mathf.Deg2Rad;
        float x = Mathf.Cos(radian);
        float y = Mathf.Sin(radian);
        directionLookVector = new Vector2(x, y).normalized * 100f - (Vector2)transform.position;
    }
    public void TurnLeftOrRight()
    {
        bool isRight = Random.Range(0, 2) == 0;
        int bonusAngle = Random.Range(45, 90);
        if (isRight)
        {
            directionLookAngle += 90f;
        }
        else
        {
            directionLookAngle -= 90f;
        }
        //directionLookAngle = Mathf.Round(directionLookAngle / 45f) * 45f;
        float radian = directionLookAngle * Mathf.Deg2Rad;
        float x = Mathf.Cos(radian);
        float y = Mathf.Sin(radian);
        directionLookVector = new Vector2(x, y).normalized * 100f - (Vector2)transform.position;
    }
    public void SetLockTarget(bool isLockTarget)
    {
        this.isLockTarget = isLockTarget;
        if (isLockTarget) ClearInvestigatePoint();
    }

    /// <summary>True when the player is in the scene, locked or not. A dead player is only deactivated (pooled).</summary>
    public bool HasPlayer => targetTransform != null && targetTransform.gameObject.activeInHierarchy;

    /// <summary>The player's real position, independent of the lock. Detection reads this.</summary>
    public Vector2 PlayerPosition => targetTransform != null ? (Vector2)targetTransform.position : (Vector2)transform.position;

    /// <summary>The locked target's position; Vector2.zero when nothing is locked.</summary>
    public Vector3 TargetPosition()
    {
        if (!isLockTarget || targetTransform == null) return Vector2.zero;
        return targetTransform.position;
    }
}