using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls Player movement, facing direction, and punching input.
/// Uses the Unity Input System (Keyboard & Mouse) as demonstrated in class.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool canMoveWhilePunching = false;

    [Header("Animation Settings")]
    [SerializeField] private string isWalkingParam = "IsWalking";
    [SerializeField] private string isPunchingParam = "IsPunching";
    [SerializeField] private string punchStateName = "PlayerPunch";

    [Header("Combat References")]
    [SerializeField] private PunchHitbox punchHitbox;

    private Rigidbody2D rb;
    private Animator animator;
    private Health health;

    private Vector2 movement = Vector2.zero;
    private float originalScaleX = 1f;
    private bool isPunching = false;
    private bool punchStartedThisFrame = false;

    private void OnValidate()
    {
        if (moveSpeed < 0f)
        {
            moveSpeed = 0f;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();

        if (rb == null)
        {
            Debug.LogError($"[{gameObject.name}] Missing Rigidbody2D component!", this);
        }

        if (animator == null)
        {
            Debug.LogError($"[{gameObject.name}] Missing Animator component!", this);
        }

        if (health == null)
        {
            Debug.LogError($"[{gameObject.name}] Missing Health component!", this);
        }

        if (punchHitbox == null)
        {
            // Try to find PunchHitbox on a child object automatically if not assigned
            punchHitbox = GetComponentInChildren<PunchHitbox>(true);
            if (punchHitbox == null)
            {
                Debug.LogWarning($"[{gameObject.name}] PunchHitbox reference is not assigned.", this);
            }
        }

        originalScaleX = Mathf.Abs(transform.localScale.x);
    }

    private void Update()
    {
        // Stop accepting input if the player is dead or the game has ended
        if ((health != null && health.IsDead) || (GameManager.Instance != null && GameManager.Instance.IsGameOver))
        {
            StopMovementAndAnimations();
            return;
        }

        ReadMovementInput();
        HandlePunchInput();
        UpdateAnimationsAndFacing();
    }

    private void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        rb.linearVelocity = Vector2.zero;

        // Prevent sliding while punching if movement during punch is disabled
        if (isPunching && !canMoveWhilePunching)
        {
            return;
        }

        rb.MovePosition(rb.position + Time.fixedDeltaTime * moveSpeed * movement);
    }

    /// <summary>
    /// Reads WASD keyboard input and normalizes diagonal movement.
    /// </summary>
    private void ReadMovementInput()
    {
        movement = Vector2.zero;

        if (Keyboard.current == null)
        {
            return;
        }

        float right = Keyboard.current.dKey.value;
        float left = Keyboard.current.aKey.value;
        float up = Keyboard.current.wKey.value;
        float down = Keyboard.current.sKey.value;

        movement += right * Vector2.right;
        movement += left * Vector2.left;
        movement += up * Vector2.up;
        movement += down * Vector2.down;

        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }
    }

    /// <summary>
    /// Handles left mouse click to trigger the punch animation and resets the punch state once finished.
    /// </summary>
    private void HandlePunchInput()
    {
        if (animator == null)
        {
            return;
        }

        // Check if the punch animation is still playing
        if (isPunching)
        {
            if (punchStartedThisFrame)
            {
                punchStartedThisFrame = false;
                return;
            }

            if (!UtilityFunctions.IsAnimationFinished(animator, punchStateName))
            {
                return;
            }

            // Punch animation has finished
            isPunching = false;
            animator.SetBool(isPunchingParam, false);
        }

        // Trigger a new punch on left mouse click
        bool leftClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        if (leftClicked)
        {
            StartPunch();
        }
    }

    /// <summary>
    /// Starts the punch animation and resets the hitbox so it can register a new hit.
    /// </summary>
    private void StartPunch()
    {
        isPunching = true;
        punchStartedThisFrame = true;

        if (punchHitbox != null)
        {
            punchHitbox.ResetHit();
        }

        if (animator != null)
        {
            animator.SetBool(isPunchingParam, true);
            animator.SetBool(isWalkingParam, false);
        }
    }

    /// <summary>
    /// Updates walking animation parameter and flips the sprite horizontally based on movement direction.
    /// </summary>
    private void UpdateAnimationsAndFacing()
    {
        if (isPunching && !canMoveWhilePunching)
        {
            return;
        }

        if (animator != null)
        {
            animator.SetBool(isWalkingParam, movement.sqrMagnitude > 0f);
        }

        // Flip the player only when moving horizontally (preserves last facing direction when idle)
        if (movement.x < 0f)
        {
            transform.localScale = new Vector3(-originalScaleX, transform.localScale.y, transform.localScale.z);
        }
        else if (movement.x > 0f)
        {
            transform.localScale = new Vector3(originalScaleX, transform.localScale.y, transform.localScale.z);
        }
    }

    /// <summary>
    /// Halts movement and resets animation parameters when the game ends.
    /// </summary>
    private void StopMovementAndAnimations()
    {
        movement = Vector2.zero;
        isPunching = false;

        if (animator != null)
        {
            animator.SetBool(isWalkingParam, false);
            animator.SetBool(isPunchingParam, false);
        }
    }
}
