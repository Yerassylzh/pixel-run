using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

/// <summary>
/// Centralized input system using Unity's new Input System package.
/// Supports keyboard (PC) and multi-touch (Mobile) without an Input Actions asset.
/// Singleton — access via InputManager.Instance.
/// </summary>
public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    // ─── Events ────────────────────────────────────────────────────────────────
    /// <summary>Fired when the player presses jump (Space / W / ↑ / tap).</summary>
    public event Action OnJumpPressed;

    /// <summary>Fired when the jump button is released.</summary>
    public event Action OnJumpReleased;

    /// <summary>Fired every frame there is horizontal input. Value is -1 or 1.</summary>
    public event Action<float> OnMoveInput;

    // ─── Inspector ─────────────────────────────────────────────────────────────
    [Header("Mobile")]
    [Tooltip("Minimum horizontal swipe distance in pixels to count as movement")]
    public float swipeThresholdPixels = 40f;

    [Tooltip("Maximum tap duration in seconds to count as a jump")]
    public float tapMaxDuration = 0.25f;

    // ─── Private ───────────────────────────────────────────────────────────────
    private bool _jumpWasHeld;

    // ─── Lifecycle ─────────────────────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        ReadKeyboard();
        ReadTouch();
    }

    // ─── Keyboard ──────────────────────────────────────────────────────────────
    private void ReadKeyboard()
    {
        Keyboard kb = Keyboard.current;
        // ── Jump ──
        bool jumpPressed = kb.spaceKey.wasPressedThisFrame ||
                           kb.wKey.wasPressedThisFrame     ||
                           kb.upArrowKey.wasPressedThisFrame;

        bool jumpReleased = kb.spaceKey.wasReleasedThisFrame ||
                            kb.wKey.wasReleasedThisFrame      ||
                            kb.upArrowKey.wasReleasedThisFrame;

        if (jumpPressed)  OnJumpPressed?.Invoke();
        if (jumpReleased) OnJumpReleased?.Invoke();

        // ── Horizontal ──
        float horizontal = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  horizontal = -1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) horizontal =  1f;

        if (horizontal != 0f) OnMoveInput?.Invoke(horizontal);
    }

    // ─── Touch ─────────────────────────────────────────────────────────────────
    private void ReadTouch()
    {
        foreach (Touch touch in Touch.activeTouches)
        {
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    // Stored per-finger in the Touch struct itself — no extra state needed
                    break;

                case TouchPhase.Moved:
                    float deltaX = touch.delta.x;
                    if (Mathf.Abs(deltaX) > swipeThresholdPixels * Time.deltaTime * 60f)
                    {
                        OnMoveInput?.Invoke(Mathf.Sign(deltaX));
                    }
                    break;

                case TouchPhase.Ended:
                    // Short tap with little movement → jump
                    bool shortTap  = touch.time < tapMaxDuration;
                    bool littleMov = touch.startScreenPosition.x - touch.screenPosition.x < swipeThresholdPixels;
                    if (shortTap && littleMov)
                    {
                        OnJumpPressed?.Invoke();
                        OnJumpReleased?.Invoke();
                    }
                    break;
            }
        }
    }
}
