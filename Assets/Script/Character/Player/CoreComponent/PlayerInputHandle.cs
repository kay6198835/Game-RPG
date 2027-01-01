using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : CharacterInputBase<Core>
{
    [SerializeField] protected bool isDash;
    public override Vector2 AimDirection => directionMouseVector;
    public override Vector2 AimPoint => mouseVector;

    #region Attribute
    public float starTime;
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
    public enum DisadvantageState
    {
        TakeDamaged,
    }
    [SerializeField] private PlayerInput playerInput;

    [SerializeField] private Vector2 moveVector;
    [SerializeField] private Vector2 mouseVector;
    [SerializeField] private Vector2 screenPos;

    [Header("Direction by Keyboard")]
    [SerializeField] private Vector2 directionKeyboardVector;
    [SerializeField] private float angleKeyboardDirection;
    [SerializeField] private int directionKeyboard;

    [Header("Direction by Externality")]
    [SerializeField] private Vector2 directionExternalityVector;
    [SerializeField] private float angleExternalityDirection;
    [SerializeField] private int directionExternality;

    [Header("Direction by Mouse")]
    [SerializeField] private Vector2 directionMouseVector;
    [SerializeField] private int directionMouse;
    [SerializeField] private float angleMouseDirection;
    [SerializeField] private float angleRotationPlayer;



    [Header("Bool Value")]
    [field: SerializeField] private bool bufferIsAttack = false;
    [SerializeField] private bool isDisadvantage;
    [SerializeField] private bool isEquip_Unequip = false;
    [SerializeField] private bool isInteractor = false;
    [SerializeField] private bool isResourceReceiver = false;

    [Header("Enum Value")]
    // [SerializeField] private SkillState state;
    // [SerializeField] private SkillType skill;
    [SerializeField] private DisadvantageState disadvantage;
    [SerializeField] private StatusAnimation statusAnimation;

    private Camera mainCamera;

    #region Get value 
    public bool IsDash { get => isDash; }
    public Vector2 MoveVector { get => moveVector; }
    public Vector2 MouseVector { get => mouseVector; }
    public Vector2 DirectionMouseVector { get => directionMouseVector; }
    public int DirectionMouse { get => directionMouse; }
    public float AngleRotationPlayer { get => angleRotationPlayer; }
    public float AngleLookDirection { get => angleMouseDirection; }
    // public SkillState State { get => state; }
    // public SkillType Skill { get => skill; }
    public PlayerInput PlayerInput { get => playerInput; }
    public bool IsDisadvantage { get => isDisadvantage; }
    public bool IsEquip_Unequip { get => isEquip_Unequip; }
    public bool IsInteractor { get => isInteractor; }
    public bool IsResourceReceiver { get => isResourceReceiver; }
    public Vector2 DirectionKeyboardVector { get => directionKeyboardVector; }
    public float AngleKeyboardDirection { get => angleKeyboardDirection; }
    public int DirectionKeyboard { get => directionKeyboard; }
    public Vector2 DirectionExternalityVector { get => directionExternalityVector; }
    public float AngleExternalityDirection { get => angleExternalityDirection; }
    public int DirectionExternality { get => directionExternality; }
    public bool BufferIsAttack { get => bufferIsAttack; }
    public override int AimDirectionIndex { get => directionMouse; }
    #endregion


    #endregion
    WeaponHolder weaponHolder;
    AbilityHolder abilityHolder;
    protected override void Awake()
    {
        base.Awake();
        playerInput = new PlayerInput();

    }
    protected override void Start()
    {
        base.Start();
        Core.GetCoreComponent(out weaponHolder);
        Core.GetCoreComponent(out abilityHolder);
        mainCamera = Camera.main;


    }
    // DEC-010 C8: no gameplay input while a pausing panel is open. Disabling the map cancels held actions.
    private void OnGamePausedChanged(bool paused)
    {
        if (paused) playerInput.Control.Disable();
        else playerInput.Control.Enable();
    }

    #region OnMethod
    protected void OnEnable()
    {
        UIFlow.UIEvents.GamePausedChanged += OnGamePausedChanged;
        if (!UIFlow.UIEvents.IsGamePaused) playerInput.Control.Enable();
        playerInput.Control.Movement.started += OnMove;
        playerInput.Control.Movement.performed += OnMove;
        playerInput.Control.Movement.canceled += OnMove;

        playerInput.Control.MousePosition.performed += OnDirection;

        playerInput.Control.Attack.started += OnAttack;
        playerInput.Control.Attack.canceled += OnAttack;

        playerInput.Control.Dash.started += OnDash;
        playerInput.Control.Dash.canceled += OnDash;

        playerInput.Control.PrimaryAbility.started += OnPrimaryAbility;
        playerInput.Control.PrimaryAbility.performed += OnPrimaryAbility;
        playerInput.Control.PrimaryAbility.canceled += OnPrimaryAbility;

        playerInput.Control.SecondaryAbility.started += OnSecondaryAbility;
        playerInput.Control.SecondaryAbility.performed += OnSecondaryAbility;
        playerInput.Control.SecondaryAbility.canceled += OnSecondaryAbility;

        playerInput.Control.UtilityAbility.started += OnUtilityAbility;
        playerInput.Control.UtilityAbility.performed += OnUtilityAbility;
        playerInput.Control.UtilityAbility.canceled += OnUtilityAbility;

        playerInput.Control.UltimateAbility.started += OnUltimateAbility;
        playerInput.Control.UltimateAbility.performed += OnUltimateAbility;
        playerInput.Control.UltimateAbility.canceled += OnUltimateAbility;

        // playerInput.Control.Block.started += OnAbilityWeapon;
        // playerInput.Control.Block.performed += OnAbilityWeapon;
        // playerInput.Control.Block.canceled += OnAbilityWeapon;

        playerInput.Control.EquipUnequip.started += OnEquipUnequip;
        playerInput.Control.EquipUnequip.canceled += OnEquipUnequip;


        playerInput.Control.Interactor.started += OnInteractor;
        playerInput.Control.Interactor.canceled += OnInteractor;
        playerInput.Control.ResourceReceiver.started += OnResourceReceiver;
        playerInput.Control.ResourceReceiver.canceled += OnResourceReceiver;
    }
    protected void OnDisable()
    {
        playerInput.Control.Movement.started -= OnMove;
        playerInput.Control.Movement.performed -= OnMove;
        playerInput.Control.Movement.canceled -= OnMove;

        playerInput.Control.MousePosition.performed -= OnDirection;

        playerInput.Control.Attack.started -= OnAttack;
        playerInput.Control.Attack.canceled -= OnAttack;

        playerInput.Control.Dash.started -= OnDash;
        playerInput.Control.Dash.canceled -= OnDash;

        // playerInput.Control.SkillWeapon.started -= OnSkillWeapon;
        // playerInput.Control.SkillWeapon.performed -= OnSkillWeapon;
        // playerInput.Control.SkillWeapon.canceled -= OnSkillWeapon;

        playerInput.Control.PrimaryAbility.started -= OnPrimaryAbility;
        playerInput.Control.PrimaryAbility.performed -= OnPrimaryAbility;
        playerInput.Control.PrimaryAbility.canceled -= OnPrimaryAbility;

        playerInput.Control.SecondaryAbility.started -= OnSecondaryAbility;
        playerInput.Control.SecondaryAbility.performed -= OnSecondaryAbility;
        playerInput.Control.SecondaryAbility.canceled -= OnSecondaryAbility;

        playerInput.Control.UtilityAbility.started -= OnUtilityAbility;
        playerInput.Control.UtilityAbility.performed -= OnUtilityAbility;
        playerInput.Control.UtilityAbility.canceled -= OnUtilityAbility;

        playerInput.Control.UltimateAbility.started -= OnUltimateAbility;
        playerInput.Control.UltimateAbility.performed -= OnUltimateAbility;
        playerInput.Control.UltimateAbility.canceled -= OnUltimateAbility;


        // playerInput.Control.Block.started -= OnAbilityWeapon;
        // playerInput.Control.Block.performed -= OnAbilityWeapon;
        // playerInput.Control.Block.canceled -= OnAbilityWeapon;

        playerInput.Control.EquipUnequip.started -= OnEquipUnequip;
        playerInput.Control.EquipUnequip.canceled -= OnEquipUnequip;


        playerInput.Control.Interactor.started -= OnInteractor;
        playerInput.Control.Interactor.canceled -= OnInteractor;
        UIFlow.UIEvents.GamePausedChanged -= OnGamePausedChanged;
        playerInput.Control.Disable();

    }
    private void OnDirection(InputAction.CallbackContext context)
    {
        mouseVector = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        directionMouseVector = (mouseVector - (Vector2)this.transform.position).normalized;
        AngleCalculate(directionMouseVector, ref angleMouseDirection, ref directionMouse);
        this.angleRotationPlayer = Vector2.SignedAngle(transform.right, directionMouseVector);
        this.angleRotationPlayer = (this.angleRotationPlayer + 360) % 360;
    }
    private void OnEquipUnequip(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isEquip_Unequip = true;
        }
        if (context.canceled)
        {
            isEquip_Unequip = false;
        }
    }
    private void OnInteractor(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isInteractor = true;

        }
        if (context.canceled)
        {
            isInteractor = false;
        }
    }
    private void OnResourceReceiver(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isResourceReceiver = true;

        }
        if (context.canceled)
        {
            isResourceReceiver = false;
        }
    }
    private void OnMove(InputAction.CallbackContext context)
    {
        mouseVector = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        moveVector = context.ReadValue<Vector2>();
        // Releasing the keys sends a zero vector, which resolves to a fixed direction: keep the last one instead.
        if (moveVector != Vector2.zero) AngleCalculateKeyboard(moveVector);
    }
    private void OnAttack(InputAction.CallbackContext context)
    {
        if (weaponHolder.Weapon == null) return;

        if (context.started)
        {
            if (core.Player.stateMachine.CurrentState is PlayerAttackState)
            {
                SetBufferAttack(true);
            }
            else if (weaponHolder.Weapon.CanAttack())
            {
                isAttack = true;
            }
        }
        if (context.canceled)
        {
            isAttack = false;
        }
    }

    void ResetFlagSkill()
    {
        isSkill = false;
        abilityHolder.CancelHold();
    }
    // Abilities come from PlayerData.AbilityBindings, not from the weapon: castable unarmed.
    private void OnAbility(InputAction.CallbackContext context, AbilitySlot slot)
    {
        if (context.started)
        {
            if (Core.Player.stateMachine.CurrentState is not (PlayerIdleState or PlayerMoveState)) return;
            if (abilityHolder.TryDoAbility(slot))
            {
                abilityHolder.StartHold();
                isSkill = true;
                if (abilityHolder.CurrentActivationType == AbilityActivationType.Active)
                {
                    CancelInvoke(nameof(ResetFlagSkill));
                    Invoke(nameof(ResetFlagSkill), Time.deltaTime);
                }

            }
        }
        else if (context.performed)
        {

        }
        else if (context.canceled)
        {
            if (!isSkill) return;
            abilityHolder.CancelHold();
            isSkill = false;
        }
    }
    protected void ResetDash()
    {
        isDash = false;
    }
    private void OnDash(InputAction.CallbackContext context)
    {
        if (Core.Player.stateMachine.CurrentState is PlayerDashState) return;
        if (context.started)
        {
            CancelInvoke(nameof(ResetDash));
            Invoke(nameof(ResetDash), GameConstants.SettingStats.DASH_DURATION);
            isDash = true;
        }
    }
    private void OnPrimaryAbility(InputAction.CallbackContext context)
    {
        OnAbility(context, AbilitySlot.Primary);
    }
    private void OnSecondaryAbility(InputAction.CallbackContext context)
    {
        OnAbility(context, AbilitySlot.Secondary);
    }
    private void OnUtilityAbility(InputAction.CallbackContext context)
    {
        OnAbility(context, AbilitySlot.Utility);
    }
    private void OnUltimateAbility(InputAction.CallbackContext context)
    {
        OnAbility(context, AbilitySlot.Ultimate);
    }
    private void OnAbilityWeapon(InputAction.CallbackContext context)
    {
        if (weaponHolder.Weapon == null)
        {
            return;
        }
        // skill = SkillType.Ability;
        // if (context.started)
        // {
        //     state = SkillState.Start;
        //     isSkill = true;
        //     weaponHolder.Weapon.SetAbility();
        //     //fix later
        //     //abilityHolder.SetCanUseAbility(true);
        // }
        // else if (context.performed)
        // {
        //     state = SkillState.Cast;
        // }
        // else if (context.canceled)
        // {
        //     state = SkillState.Do;
        //     isSkill = false;
        // }
    }
    public override void OnTakeDamage(Vector2 attackPosition)
    {
        base.OnTakeDamage(attackPosition);
        // The player keeps the hit direction in its "externality" facing, shared with interaction.
        directionExternalityVector = hitDirectionVector;
        AngleCalculateExternality(directionExternalityVector);
    }
    public void AngleCalculateKeyboard(Vector2 directionKeyboardVector)
    {
        AngleCalculate(directionKeyboardVector, ref angleKeyboardDirection, ref directionKeyboard);
    }
    public void AngleCalculateMouse(Vector2 directionMouseVector)
    {
        AngleCalculate(directionMouseVector, ref angleMouseDirection, ref directionMouse);
    }
    public void AngleCalculateExternality(Vector2 directionExternalityVector)
    {
        AngleCalculate(directionExternalityVector, ref angleExternalityDirection, ref directionExternality);
    }
    #endregion


    #region 
    // public bool GetBufferAttack()
    // {
    //     if (bufferIsAttack)
    //     {
    //         weaponHolder.Weapon.CheckCanAttack(core.Player);
    //     }
    //     return bufferIsAttack;
    // }

    public void SetBufferAttack(bool bufferIsAttack)
    {
        this.bufferIsAttack = bufferIsAttack;
    }
    public void ConsumeAttack() => isAttack = false;
    public void SetStatusAnimation(StatusAnimation statusAnimation)
    {
        this.statusAnimation = statusAnimation;
    }
    #endregion

}