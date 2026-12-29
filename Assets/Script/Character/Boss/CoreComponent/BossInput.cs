using UnityEngine;

public enum BossMoveCommand
{
    Stand,
    Approach,
    Retreat
}

/// <summary>
/// What the boss wants to do this frame, the way PlayerInputHandler holds the player's keys. BossAnalyz writes
/// it through the Set methods; every other component and state only reads it.
/// </summary>
public class BossInput : CharacterInputBase<BossCore>
{
    [Header("Aim")]
    [SerializeField] private bool hasTarget;
    [SerializeField] private Vector2 aimPoint;
    [SerializeField] private Vector2 aimDirection = Vector2.down;
    [SerializeField] private float aimAngle;
    [SerializeField] private int aimDirectionIndex;

    [Header("Commands")]
    [SerializeField] private BossMoveCommand moveCommand;
    [SerializeField] private bool isTeleport;
    [SerializeField] private AbilityDefinition skill;

    [Header("Phase")]
    [SerializeField] private int phase = 1;
    [SerializeField] private bool isPhaseChange;
    [SerializeField] private bool isInvulnerable;

    public override Vector2 AimDirection => aimDirection;
    public override Vector2 AimPoint => hasTarget ? aimPoint : (Vector2)transform.position + aimDirection;
    public override int AimDirectionIndex => aimDirectionIndex;

    public bool HasTarget => hasTarget;
    public BossMoveCommand MoveCommand => moveCommand;
    public bool IsTeleport => isTeleport;
    /// <summary>The skill or summon to cast. Kept after the command is cleared.</summary>
    public AbilityDefinition Skill => skill;
    /// <summary>1 or 2.</summary>
    public int Phase => phase;
    /// <summary>The boss has to change phase; it does so once its current action has ended.</summary>
    public bool IsPhaseChange => isPhaseChange;
    /// <summary>The boss takes no damage now. Set by the state, not by BossAnalyz.</summary>
    public bool IsInvulnerable => isInvulnerable;

    public void SetAim(Vector2 targetPosition)
    {
        hasTarget = true;
        aimPoint = targetPosition;
        Vector2 toTarget = targetPosition - (Vector2)transform.position;
        // Standing exactly on the target gives no direction: keep the last one.
        if (toTarget.sqrMagnitude <= Mathf.Epsilon) return;
        aimDirection = toTarget.normalized;
        AngleCalculate(aimDirection, ref aimAngle, ref aimDirectionIndex);
    }

    public void ClearAim() => hasTarget = false;

    /// <summary>Drops every command of the last frame. Aim and phase stay.</summary>
    public void ClearCommands()
    {
        moveCommand = BossMoveCommand.Stand;
        isTeleport = false;
        isAttack = false;
        isSkill = false;
    }

    public void SetMove(BossMoveCommand command) => moveCommand = command;
    public void SetTeleport() => isTeleport = true;
    public void SetAttack() => isAttack = true;

    public void SetSkill(AbilityDefinition definition)
    {
        skill = definition;
        isSkill = true;
    }

    /// <summary>Stays set until CompletePhaseChange(); ignored after the phase has changed.</summary>
    public void RequestPhaseChange()
    {
        if (phase == 1) isPhaseChange = true;
    }

    public void CompletePhaseChange()
    {
        phase = 2;
        isPhaseChange = false;
    }

    public void SetInvulnerable(bool value) => isInvulnerable = value;

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        ClearCommands();
        ClearAim();
        phase = 1;
        isPhaseChange = false;
        isInvulnerable = false;
    }
}
