using Other;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Movement : EntityComponent
{
    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Movement")]
    public float moveSpeed = 7f;

    [Header("Jump")]
    public float jumpForce = 7f;
    public int maxJumpCount = 2;

    [Header("Feel")]
    public float fallMultiplier = 2.5f;
    public float jumpUpMultiplier = 1.5f;
    
    [Header("Forgiveness")]
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.15f;

    [Header("Environment Check")]
    public Transform groundCheckPoint;
    public float groundCheckDistance = 0.15f;
    public float wallCheckDistance = 0.55f;
    public LayerMask groundLayer;

    [Header("Ledge Check (Climb)")]
    public Transform handTransform;
    public Transform shoulderCheckPoint;
    public LayerMask wallEdgeLayer;
    public float wallEdgeCheckDistance = 0.6f;
    public float backwardPushForce = 4f;
    public float fastFallForce = 15f;
    public float ledgeClimbCooldown = 1f;
    public float wallJumpLockoutTime = 0.2f;
    public float ledgeClimbSlideSpeed = 2f;
    
    [Header("Sprint (Dash)")]
    public float sprintSpeed = 20f;
    public float sprintDuration = 0.2f;
    public float sprintCooldown = 0.5f;

    [Header("Components")]
    public PlayerAttack playerAttack;

    [Header("Player Controller Info")]
    [SerializeField] private int maxHealth = 3;
    private int _health;

    public Rigidbody RB { get; private set; }
    public StateMachine StateMachine { get; private set; }
    
    public PlayerGroundedState GroundedState { get; private set; }
    public PlayerAirState AirState { get; private set; }
    public PlayerLedgeClimbState LedgeClimbState { get; private set; }
    public PlayerSprintState SprintState { get; private set; }

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _attackAction;
    private InputAction _sprintAction;

    [HideInInspector] public float MoveInputX;
    [HideInInspector] public float MoveInputY;
    
    [HideInInspector] public float CoyoteTimeCounter;
    [HideInInspector] public float JumpBufferCounter;
    [HideInInspector] public int JumpCount;
    [HideInInspector] public float LedgeClimbCooldownTimer;
    [HideInInspector] public float WallJumpLockoutTimer;
    [HideInInspector] public float SprintCooldownTimer;

    [HideInInspector] public bool IsGrounded;
    [HideInInspector] public bool WasGrounded;
    [HideInInspector] public bool IsWallAhead;
    [HideInInspector] public Ground CurrentGroundHit;
    [HideInInspector] public Ground CurrentWallEdgeHit;

    public bool IsChargingShot => playerAttack != null && playerAttack.IsChargingShot;
    public bool IsSprinting => StateMachine.CurrentState == SprintState;
    [HideInInspector] public float DefaultMass;
    [HideInInspector] public float DefaultDrag;

    private void Awake()
    {
        RB = GetComponent<Rigidbody>();
        var playerMap = inputActions.FindActionMap("Player", throwIfNotFound: true);
        _moveAction = playerMap.FindAction("Move", throwIfNotFound: true);
        _jumpAction = playerMap.FindAction("Jump", throwIfNotFound: true);
        _attackAction = playerMap.FindAction("Attack", throwIfNotFound: true);
        _sprintAction = playerMap.FindAction("Sprint", throwIfNotFound: true);
 
        StateMachine = new StateMachine();
        GroundedState = new PlayerGroundedState(this, StateMachine);
        AirState = new PlayerAirState(this, StateMachine);
        LedgeClimbState = new PlayerLedgeClimbState(this, StateMachine);
        SprintState = new PlayerSprintState(this, StateMachine);
    }

    private void OnEnable()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
        _attackAction.Enable();
        _sprintAction.Enable();
 
        _jumpAction.performed += OnJumpPerformed;
        _sprintAction.performed += OnSprintPerformed;

        _attackAction.performed += OnAttackPerformed;
        _attackAction.canceled  += OnAttackCanceled;
    }

    private void OnDisable()
    {
        _jumpAction.performed -= OnJumpPerformed;
        _sprintAction.performed -= OnSprintPerformed;
 
        _attackAction.performed -= OnAttackPerformed;
        _attackAction.canceled  -= OnAttackCanceled;

        _moveAction.Disable();
        _jumpAction.Disable();
        _attackAction.Disable();
        _sprintAction.Disable();
    }

    protected virtual void Start() 
    {
        DefaultMass = RB.mass;
        DefaultDrag = RB.linearDamping;

        StateMachine.Initialize(AirState);
        _health = maxHealth;
    }

    public override void ResetState()
    {
        base.ResetState();
        _health = maxHealth;
        
        if (RB != null)
        {
            RB.linearVelocity = Vector3.zero;
        }

        if (StateMachine != null && AirState != null)
        {
            StateMachine.ChangeState(AirState);
        }
    }

    private void Update()
    {
        if (Controller != null && Controller.IsStunned) return;

        ReadMoveInput();
        UpdateJumpBuffer();
        playerAttack?.ProcessShootingGraphics();

        if (LedgeClimbCooldownTimer > 0f)
            LedgeClimbCooldownTimer -= Time.deltaTime;

        if (WallJumpLockoutTimer > 0f)
            WallJumpLockoutTimer -= Time.deltaTime;

        if (SprintCooldownTimer > 0f)
            SprintCooldownTimer -= Time.deltaTime;
        
        StateMachine.CurrentState?.LogicUpdate();
    }

    private void FixedUpdate()
    {
        if (Controller != null && Controller.IsStunned) return;

        CheckEnvironment();
        StateMachine.CurrentState?.PhysicsUpdate();
    }

    private void ReadMoveInput()
    {
        Vector2 input = _moveAction.ReadValue<Vector2>();
        MoveInputX = input.x;
        MoveInputY = input.y;
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        JumpBufferCounter = jumpBufferTime;
    }

    private void UpdateJumpBuffer()
    {
        if (JumpBufferCounter > 0f)
            JumpBufferCounter -= Time.deltaTime;
    }

    public void ConsumeJumpBuffer()
    {
        JumpBufferCounter = 0f;
    }

    public bool HasBufferedJump => JumpBufferCounter > 0f;

    private void OnSprintPerformed(InputAction.CallbackContext ctx)
    {
        if (SprintCooldownTimer <= 0f && !IsChargingShot)
        {
            StateMachine.ChangeState(SprintState);
        }
    }

    private void CheckEnvironment()
    {
        WasGrounded = IsGrounded;
        
        Vector3 groundOrigin = groundCheckPoint != null ? groundCheckPoint.position : transform.position;
        Vector3 wallOrigin = shoulderCheckPoint != null ? shoulderCheckPoint.position : transform.position + Vector3.up * 1f;

        
        IsGrounded = Physics.Raycast(groundOrigin, Vector3.down, out RaycastHit groundHit, groundCheckDistance, groundLayer);
        CurrentGroundHit = IsGrounded ? groundHit.collider.GetComponent<Ground>() : null;

        
        IsWallAhead = Physics.Raycast(wallOrigin, transform.right, wallCheckDistance, groundLayer);

        
        bool hitWallEdge = Physics.Raycast(wallOrigin, transform.right, out RaycastHit wallHit, wallEdgeCheckDistance, wallEdgeLayer);
        CurrentWallEdgeHit = hitWallEdge ? wallHit.collider.GetComponent<Ground>() : null;

        Debug.DrawRay(groundOrigin, Vector3.down * groundCheckDistance, IsGrounded ? Color.green : Color.red);
        Debug.DrawRay(wallOrigin, transform.right * wallCheckDistance, IsWallAhead ? Color.yellow : Color.gray);
        Debug.DrawRay(wallOrigin, transform.right * wallEdgeCheckDistance, hitWallEdge ? Color.cyan : Color.red);
    }

    public void ApplyMovementVelocity()
    {
        Vector3 vel = RB.linearVelocity;
        
        float currentSpeed = moveSpeed;
        if (IsChargingShot)
        {
            currentSpeed = moveSpeed * 0.1f; 
        }

        vel.x = MoveInputX * currentSpeed;
        RB.linearVelocity = vel;

        if (MoveInputX > 0.01f)
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        else if (MoveInputX < -0.01f)
            transform.rotation = Quaternion.Euler(0f, -180f, 0f);
    }

    public void Jump(Vector3 forceBase)
    {
        Vector3 vel = RB.linearVelocity;
        vel.y = 0f; 
        RB.linearVelocity = vel;

        RB.AddForce(forceBase, ForceMode.Impulse);
        JumpCount++;
        ConsumeJumpBuffer();
        CoyoteTimeCounter = 0f;

        if (GameConfig.Instance != null && GameConfig.Instance.UseJuice) OnJump();
    }

    public void ExecuteJumpGravity()
    {
        float vy = RB.linearVelocity.y;

        if (vy < 0f)
            RB.AddForce(Vector3.up * Physics.gravity.y * (fallMultiplier - 1f), ForceMode.Acceleration);
        else if (vy > 0f)
            RB.AddForce(Vector3.up * Physics.gravity.y * (jumpUpMultiplier - 1f), ForceMode.Acceleration);
    }

    public void ResetJumpCount()
    {
        JumpCount = 0;
    }

    private void OnAttackPerformed(InputAction.CallbackContext ctx)
    {
        playerAttack?.OnAttackPerformed(this);
    }

    private void OnAttackCanceled(InputAction.CallbackContext ctx)
    {
        playerAttack?.OnAttackCanceled(this);
    }

    public void InteractWithGround()
    {
        CurrentGroundHit?.OnPlayerInteract(this);
        if (GameConfig.Instance != null && GameConfig.Instance.UseJuice) OnGround();
    }

    public void TriggerCoin()      => OnCoin();
    public void TriggerObstacle(int damage)
    {
        _health -= damage;

        if (_health <= 0)
        {
            OnDead();
            Respawn();
        }
        else
        {
            OnObstacle();
        }
    }

    private void Respawn()
    {
        _health = maxHealth;

        Transform startPoint = GameConfig.Instance?.StartPoint;
        if (startPoint != null)
            transform.position = startPoint.position;
    }

    protected virtual void OnJump()   { }
    protected virtual void OnGround() { }
    protected virtual void OnCoin()     { }
    protected virtual void OnObstacle() { }
    protected virtual void OnDead()     { }

    private void OnDrawGizmosSelected()
    {
        Vector3 groundOrigin = groundCheckPoint != null ? groundCheckPoint.position : transform.position;
        Vector3 wallOrigin = shoulderCheckPoint != null ? shoulderCheckPoint.position : transform.position + Vector3.up * 1f;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(groundOrigin, groundOrigin + Vector3.down * groundCheckDistance);
        Gizmos.DrawLine(wallOrigin, wallOrigin + transform.right * wallEdgeCheckDistance);
    }
}

