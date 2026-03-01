using System;
using UnityEngine;

/// <summary>
/// Handles player physics, movement, jumping, and broadcasts game-state events.
/// Depends on InputManager for input — no direct Input calls here.
/// Requires a Rigidbody2D and a Collider2D on this GameObject.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    // ─── Events ────────────────────────────────────────────────────────────────
    /// <summary>Player left the ground and started jumping.</summary>
    public event Action OnJumped;

    /// <summary>Player landed back on a solid surface.</summary>
    public event Action OnLanded;

    /// <summary>Player died (spike / void). Passes death position.</summary>
    public event Action<Vector2> OnDied;

    /// <summary>Player walked into a portal. Passes the portal's level ID.</summary>
    public event Action<string> OnLevelComplete;

    /// <summary>Player's horizontal velocity changed. Passes current velocity.</summary>
    public event Action<float> OnSpeedChanged;

    // ─── Inspector ─────────────────────────────────────────────────────────────
    [Header("Movement")]
    public float moveSpeed = 14f;

    [Header("Jumping")]
    public float jumpForce = 22f;

    [Tooltip("Extra downward force applied while falling to make jumps feel snappier")]
    public float fallGravityMultiplier = 4f;

    [Tooltip("Downward multiplier when jump button is released early (short jumps)")]
    public float lowJumpMultiplier = 3f;

    [Header("Ground Detection")]
    [Tooltip("Minimum upward normal to count as a floor (1.0 = perfectly flat). 0.7 handles gentle slopes.")]
    public float groundNormalThreshold = 0.7f;

    [Tooltip("How long (seconds) to stay 'grounded' after losing floor contact. Bridges tile seam gaps.")]
    public float groundedGracePeriod = 0.08f;

    // ─── Private State ─────────────────────────────────────────────────────────
    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _sprite;
    private bool _isGrounded;
    private bool _wasGrounded;
    private bool _jumpRequested;
    private bool _jumpHeld;
    private float _horizontalInput;
    private int _groundContactCount;
    private float _groundedGraceTimer; // Stays > 0 for a short window after losing contact

    // Animator parameter name constants
    private static readonly int AnimRunning = Animator.StringToHash("running");
    private static readonly int AnimJumping = Animator.StringToHash("jumping");

    // ─── Lifecycle ─────────────────────────────────────────────────────────────
    private void Awake()
    {
        _rb       = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _sprite   = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        // Subscribe in Start() (not OnEnable) so InputManager.Instance is guaranteed
        // to exist — all Awake() calls finish before any Start() runs.
        if (InputManager.Instance == null)
        {
            Debug.LogError("[PlayerController] InputManager not found! " +
                           "Add an InputManager GameObject to the scene.");
            return;
        }
        InputManager.Instance.OnJumpPressed  += HandleJumpPressed;
        InputManager.Instance.OnJumpReleased += HandleJumpReleased;
        InputManager.Instance.OnMoveInput    += HandleMoveInput;
    }

    private void OnDisable()
    {
        if (InputManager.Instance == null) return;
        InputManager.Instance.OnJumpPressed  -= HandleJumpPressed;
        InputManager.Instance.OnJumpReleased -= HandleJumpReleased;
        InputManager.Instance.OnMoveInput    -= HandleMoveInput;
    }

    private void Update()
    {
        _wasGrounded = _isGrounded;

        if (_groundContactCount > 0)
        {
            // Actively touching a floor — reset grace timer
            _groundedGraceTimer = groundedGracePeriod;
            _isGrounded = true;
        }
        else
        {
            // No contact — count down grace period before going airborne
            _groundedGraceTimer -= Time.deltaTime;
            _isGrounded = _groundedGraceTimer > 0f;
        }

        if (_isGrounded && !_wasGrounded)
            OnLanded?.Invoke();
    }

    private void FixedUpdate()
    {
        ApplyMovement();
        ApplyJump();
        ApplyBetterGravity();
    }

    // ─── Input Callbacks ───────────────────────────────────────────────────────
    private void HandleJumpPressed()
    {
        _jumpRequested = true;
        _jumpHeld = true;
    }

    private void HandleJumpReleased()
    {
        _jumpHeld = false;
    }

    private void HandleMoveInput(float direction)
    {
        _horizontalInput = direction;
    }

    // ─── Ground Detection (contact normals) ────────────────────────────────────
    // Instead of scanning with OverlapBox, we count how many floor contacts the
    // Rigidbody currently has. A contact counts as "floor" when its normal points
    // sufficiently upward (Y >= groundNormalThreshold).

    private void OnCollisionStay2D(Collision2D col)
    {
        // Reset count at the start of each pass so it doesn't accumulate over frames
        _groundContactCount = 0;
        foreach (ContactPoint2D contact in col.contacts)
        {
            if (contact.normal.y >= groundNormalThreshold)
            {
                _groundContactCount++;
                break;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        // When a collider leaves, re-count from scratch to stay accurate
        _groundContactCount = 0;
    }


    // ─── Physics ───────────────────────────────────────────────────────────────
    private void ApplyMovement()
    {
        float prevVx = _rb.linearVelocity.x;
        _rb.linearVelocity = new Vector2(_horizontalInput * moveSpeed, _rb.linearVelocity.y);

        // Reset horizontal input each FixedUpdate so the player stops when no input comes in
        _horizontalInput = 0f;

        bool isMoving  = Mathf.Abs(_rb.linearVelocity.x) > 0.1f;

        // Update Animator — running only fires if grounded AND moving
        if (_animator != null)
        {
            _animator.SetBool(AnimRunning, isMoving && _isGrounded);
            _animator.SetBool(AnimJumping, !_isGrounded);
        }

        // Flip sprite to face movement direction
        if (_sprite != null && Mathf.Abs(_rb.linearVelocity.x) > 0.1f)
        {
            _sprite.flipX = _rb.linearVelocity.x < 0;
        }

        if (Mathf.Abs(_rb.linearVelocity.x - prevVx) > 0.01f)
        {
            OnSpeedChanged?.Invoke(_rb.linearVelocity.x);
        }
    }

    private void ApplyJump()
    {
        if (_jumpRequested && _isGrounded)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
            _jumpRequested = false;
            OnJumped?.Invoke();
        }
        else
        {
            _jumpRequested = false; // Clear stale request if not grounded
        }
    }

    /// <summary>
    /// Makes falling feel much snappier and jump height variable by modifying gravity
    /// depending on whether the player is ascending / descending and holding the button.
    /// </summary>
    private void ApplyBetterGravity()
    {
        if (_rb.linearVelocity.y < 0)
        {
            // Falling — apply extra downward gravity
            _rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallGravityMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (_rb.linearVelocity.y > 0 && !_jumpHeld)
        {
            // Rising but button released — cut the jump short
            _rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    // ─── Public API (called by game systems, not input) ───────────────────────
    /// <summary>Call this when the player touches a Spike tile.</summary>
    public void TriggerDeath()
    {
        OnDied?.Invoke(transform.position);
        // Optionally disable movement here until respawn
        _rb.linearVelocity = Vector2.zero;
        enabled = false;
    }

    /// <summary>Call this when the player enters a Portal tile.</summary>
    public void TriggerLevelComplete(string nextLevelId)
    {
        OnLevelComplete?.Invoke(nextLevelId);
        enabled = false;
    }

    // ─── Debug ─────────────────────────────────────────────────────────────────
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.15f);
    }
}
