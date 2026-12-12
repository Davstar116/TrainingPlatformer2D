using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Horizontal Movement")]
    [SerializeField] private float _moveSpeed = 8f;

    [Header("Jump")]
    [SerializeField] private float _jumpForce = 12f;
    [SerializeField] private int _maxJumps = 2;

    [Header("Dash")]
    [SerializeField] private float _dashSpeed = 20f;
    [SerializeField] private float _dashDuration = 0.15f;
    [SerializeField] private float _dashCooldown = 0.4f;

    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask _groundLayer;

    [Header("Input")]
    [SerializeField] private InputAction _moveAction;
    [SerializeField] private InputAction _jumpAction;
    [SerializeField] private InputAction _dashAction;

    private Rigidbody2D _rb;
    private float _originalGravityScale;

    private float _moveInputX;
    private int _facingDirection = 1;

    private bool _isGrounded;
    private int _jumpRemaining;
    private bool _jumpRequested;

    private bool _canDash = true;
    private bool _isDashing;
    private bool _dashRequested;
    private int _dashDirection;
    private float _dashTimer;
    private float _dashCooldownTimer;

    private Collider2D _lastGroundCollider;
    private MovingPlatform2D _currentPlatform;
    private Vector2 _platformVelocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _originalGravityScale = _rb.gravityScale;
        _jumpRemaining = _maxJumps;
    }

    private void OnEnable()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
        _dashAction.Enable();
    }

    private void OnDisable()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
        _dashAction.Disable();
    }

    private void Update()
    {
        _moveInputX = _moveAction.ReadValue<float>();

        if (!_isDashing)
        {
            if (_moveInputX > 0.01f)
            {
                _facingDirection = 1;
            }
            else if (_moveInputX < -0.01f)
            {
                _facingDirection = -1;
            }
        }

        if (_jumpAction.WasPressedThisFrame())
        {
            _jumpRequested = true;
        }

        if (_dashAction.WasPressedThisFrame())
        {
            _dashRequested = true;
        }
    }

    private void FixedUpdate()
    {
        if (_dashCooldownTimer > 0f)
        {
            _dashCooldownTimer -= Time.fixedDeltaTime;
        }

        CheckGround();

        if (_isDashing)
        {
            UpdateDash();
            _jumpRequested = false;
            _dashRequested = false;
            return;
        }

        if (_dashRequested)
        {
            _dashRequested = false;

            if (_canDash && _dashCooldownTimer <= 0f)
            {
                StartDash();
                _jumpRequested = false;
                return;
            }
        }

        float targetVelocityX = _moveInputX * _moveSpeed + (_isGrounded ? _platformVelocity.x : 0f);
        float targetVelocityY = _rb.linearVelocity.y;

        if (_isGrounded && _currentPlatform != null && _platformVelocity.y < 0f && (_rb.linearVelocity.y - _platformVelocity.y) <= 0.01f)
        {
            targetVelocityY = _platformVelocity.y;
        }

        _rb.linearVelocity = new Vector2(_moveInputX * _moveSpeed, _rb.linearVelocity.y);

        if (_jumpRequested)
        {
            if (_jumpRemaining > 0)
            {
                ExecuteJump();
            }

            _jumpRequested = false;
        }
    }

    private void CheckGround()
    {
        if(_groundCheck == null)
        {
            return;
        }

        Collider2D groundCollider = Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer);
        _isGrounded = groundCollider != null;

        if (groundCollider != _lastGroundCollider)
        {
            _lastGroundCollider = groundCollider;
            _currentPlatform = groundCollider != null && groundCollider.TryGetComponent(out MovingPlatform2D plataform) ? plataform : null;
        }

        _platformVelocity = _currentPlatform != null ? _currentPlatform.CurrentVelocity : Vector2.zero;


        if (_isGrounded && !_isDashing)
        {
            float relativeVelocityY = _rb.linearVelocity.y - _platformVelocity.y;

            if (relativeVelocityY <= 0.01f)
            {
                _jumpRemaining = _maxJumps;
            }

            if (_dashCooldownTimer <= 0f)
            {
                _canDash = true;
            }
        }
    }

    private void ExecuteJump()
    {
        float jumpVelocityY = _jumpForce + Mathf.Max(0f, _platformVelocity.y);
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
        _jumpRemaining--;
    }

    private void StartDash()
    {
        _isDashing = true;
        _canDash = false;
        _dashDirection = _facingDirection;
        _dashTimer = _dashDuration;
        _rb.gravityScale = 0f;
        _rb.linearVelocity = new Vector2(_dashDirection * _dashSpeed, 0f);
    }

    private void UpdateDash()
    {
        _dashTimer -= Time.fixedDeltaTime;

        if (_dashTimer <= 0f)
        {
            EndDash();
            return;
        }

        _rb.linearVelocity = new Vector2(_dashDirection * _dashSpeed, 0f);
    }

    private void EndDash()
    {
        _isDashing = false;
        _dashCooldownTimer = _dashCooldown;
        _rb.gravityScale = _originalGravityScale;
        _rb.linearVelocity = Vector2.zero;
    }

    private void OnDrawGizmosSelected()
    {
        if (_groundCheck == null)
        {
            return;
        }

        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
    }
}
