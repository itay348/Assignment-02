using System.Collections;
using UnityEngine;

/// <summary>
/// Controls Enemy AI behavior: chasing the player, attacking on a coroutine cooldown
/// when inside range, reacting to hits (canceling the attack coroutine and resetting its timer),
/// playing idle/punch/hurt/die animations, and handling the optional death blink bonus.
/// </summary>
public class EnemyController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private bool spriteFacesLeft = true;
    [SerializeField] private float verticalChaseOffset = 0f;
    [SerializeField] private Collider2D arenaBounds;
    [SerializeField] private float boundsPadding = 0.2f;

    [Header("Combat Settings")]
    [SerializeField] private int attackDamage = 30;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float maxAttackVerticalDiff = 0.1f;
    [SerializeField] private string playerTag = "Player";

    [Header("Animation Settings")]
    [SerializeField] private string isPunchingParam = "IsPunching";
    [SerializeField] private string isHurtParam = "IsHurt";
    [SerializeField] private string isDeadParam = "IsDead";
    [SerializeField] private string punchStateName = "EnemyPunch";
    [SerializeField] private string hurtStateName = "EnemyHurt";
    [SerializeField] private string dieStateName = "EnemyDie";

    [Header("Bonus: Death Blink Effect")]
    [SerializeField] private bool enableDeathBlinkBonus = true;
    [SerializeField] private float deathBlinkDuration = 1f;
    [SerializeField] private float deathBlinkInterval = 0.125f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Health health;
    private Collider2D bodyCollider;

    private Transform playerTransform;
    private Health playerHealth;

    private bool isPlayerInRange = false;
    private bool isAttacking = false;
    private bool isHurt = false;
    private bool isDying = false;

    private Coroutine attackCoroutine;
    private Coroutine hurtCoroutine;

    private float originalScaleX = 1f;

    private void OnValidate()
    {
        if (moveSpeed < 0f) moveSpeed = 0f;
        if (attackDamage < 0) attackDamage = 0;
        if (attackCooldown < 0f) attackCooldown = 0f;
        if (deathBlinkDuration < 0f) deathBlinkDuration = 0f;
        if (deathBlinkInterval <= 0.01f) deathBlinkInterval = 0.01f;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<Health>();
        bodyCollider = GetComponent<Collider2D>();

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

        originalScaleX = Mathf.Abs(transform.localScale.x);
    }

    private void Start()
    {
        FindPlayerAtRuntime();

        if (arenaBounds == null)
        {
            arenaBounds = FindFirstObjectByType<EdgeCollider2D>();
        }
    }

    private void FixedUpdate()
    {
        if (!CanChasePlayer())
        {
            return;
        }

        MoveTowardPlayer();
    }

    /// <summary>
    /// Finds the Player in the scene at runtime using its tag.
    /// </summary>
    private void FindPlayerAtRuntime()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObject == null)
        {
            Debug.LogWarning($"[{gameObject.name}] Could not find a GameObject with tag '{playerTag}'.", this);
            return;
        }

        playerTransform = playerObject.transform;
        playerHealth = playerObject.GetComponent<Health>();

        if (playerHealth == null)
        {
            Debug.LogWarning($"[{gameObject.name}] Player object is missing a Health component.", this);
        }
    }

    private float GetBodyCenterY()
    {
        if (bodyCollider != null && bodyCollider.enabled)
        {
            return bodyCollider.bounds.center.y;
        }

        return transform.position.y;
    }

    private bool IsVerticallyAlignedWithPlayer()
    {
        if (playerTransform == null) return false;
        float targetY = playerTransform.position.y + verticalChaseOffset;
        return Mathf.Abs(targetY - GetBodyCenterY()) <= maxAttackVerticalDiff;
    }

    /// <summary>
    /// Determines whether the enemy is allowed to chase the player right now.
    /// </summary>
    private bool CanChasePlayer()
    {
        if (rb == null || playerTransform == null) return false;
        if (isDying || (health != null && health.IsDead)) return false;
        if (isHurt || isAttacking) return false;
        if (isPlayerInRange && IsVerticallyAlignedWithPlayer()) return false;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return false;

        return true;
    }

    /// <summary>
    /// Moves the enemy toward the player and updates its horizontal facing direction.
    /// </summary>
    private void MoveTowardPlayer()
    {
        float targetY = playerTransform.position.y + verticalChaseOffset;
        float yDiff = targetY - GetBodyCenterY();
        float step = Time.fixedDeltaTime * moveSpeed;

        Vector2 moveDelta;
        if (isPlayerInRange)
        {
            // Already within horizontal attack range: only align vertically so we don't push the player
            float moveY = Mathf.Clamp(yDiff, -step, step);
            moveDelta = new Vector2(0f, moveY);
        }
        else
        {
            Vector2 direction = new Vector2(playerTransform.position.x - rb.position.x, yDiff).normalized;
            moveDelta = step * direction;
        }

        Vector2 nextPosition = rb.position + moveDelta;

        if (arenaBounds != null)
        {
            Bounds arena = arenaBounds.bounds;

            if (bodyCollider != null && bodyCollider.enabled)
            {
                Vector2 delta = nextPosition - rb.position;
                Bounds body = bodyCollider.bounds;

                float minX = body.min.x + delta.x;
                float maxX = body.max.x + delta.x;
                float minY = body.min.y + delta.y;
                float maxY = body.max.y + delta.y;

                if (minX < arena.min.x) nextPosition.x += arena.min.x - minX;
                else if (maxX > arena.max.x) nextPosition.x -= maxX - arena.max.x;

                if (minY < arena.min.y) nextPosition.y += arena.min.y - minY;
                else if (maxY > arena.max.y) nextPosition.y -= maxY - arena.max.y;
            }
            else
            {
                nextPosition.x = Mathf.Clamp(nextPosition.x, arena.min.x + boundsPadding, arena.max.x - boundsPadding);
                nextPosition.y = Mathf.Clamp(nextPosition.y, arena.min.y + boundsPadding, arena.max.y - boundsPadding);
            }
        }

        rb.MovePosition(nextPosition);

        FacePlayer();
    }

    /// <summary>
    /// Flips the enemy horizontally to face the player while keeping its visual body anchored in place
    /// (prevents the off-center sprite from jumping/teleporting on flip).
    /// </summary>
    private void FacePlayer()
    {
        if (playerTransform == null)
        {
            return;
        }

        float bodyCenterX = (bodyCollider != null && bodyCollider.enabled) ? bodyCollider.bounds.center.x : transform.position.x;
        float deltaX = playerTransform.position.x - bodyCenterX;
        float facingMultiplier = spriteFacesLeft ? -1f : 1f;

        float currentScaleX = transform.localScale.x;
        float targetScaleX = currentScaleX;

        if (deltaX < -0.1f)
        {
            targetScaleX = -originalScaleX * facingMultiplier;
        }
        else if (deltaX > 0.1f)
        {
            targetScaleX = originalScaleX * facingMultiplier;
        }

        if (!Mathf.Approximately(currentScaleX, targetScaleX))
        {
            float offsetX = bodyCollider != null ? bodyCollider.offset.x : 0f;
            float shiftX = offsetX * (currentScaleX - targetScaleX);

            transform.localScale = new Vector3(targetScaleX, transform.localScale.y, transform.localScale.z);

            if (!Mathf.Approximately(shiftX, 0f))
            {
                Vector3 newPos = transform.position + new Vector3(shiftX, 0f, 0f);
                transform.position = newPos;
                if (rb != null)
                {
                    rb.position = new Vector2(newPos.x, newPos.y);
                }
            }
        }
    }

    /// <summary>
    /// Called by EnemyAttackRange when the player enters attack range.
    /// </summary>
    public void OnPlayerEnteredRange(GameObject playerObject)
    {
        if (isDying || (health != null && health.IsDead))
        {
            return;
        }

        if (playerObject != null && playerTransform == null)
        {
            playerTransform = playerObject.transform;
            playerHealth = playerObject.GetComponent<Health>();
        }

        isPlayerInRange = true;

        // Only start attacking if not currently hurt or dying
        if (!isHurt && attackCoroutine == null)
        {
            StartAttackCoroutine(waitBeforeFirstAttack: false);
        }
    }

    /// <summary>
    /// Called by EnemyAttackRange when the player leaves attack range.
    /// Stops attacking so the enemy resumes chasing.
    /// </summary>
    public void OnPlayerExitedRange()
    {
        isPlayerInRange = false;
        StopAttackCoroutine();
    }

    /// <summary>
    /// Applies damage to this enemy, cancels any active attack coroutine (resetting its timer),
    /// and plays either the hurt animation or the death sequence.
    /// </summary>
    public void TakeHit(int damage)
    {
        if (isDying || (health != null && health.IsDead))
        {
            return;
        }

        if (health != null)
        {
            health.TakeDamage(damage);
        }

        // Getting hurt always cancels the attack coroutine and resets its cooldown timer
        StopAttackCoroutine();

        if (health != null && health.IsDead)
        {
            StartDeathSequence();
        }
        else
        {
            StartHurtSequence();
        }
    }

    /// <summary>
    /// Starts the repeating attack coroutine.
    /// </summary>
    private void StartAttackCoroutine(bool waitBeforeFirstAttack)
    {
        StopAttackCoroutine();
        attackCoroutine = StartCoroutine(AttackRoutine(waitBeforeFirstAttack));
    }

    /// <summary>
    /// Safely stops the attack coroutine and resets the punching animation state.
    /// </summary>
    private void StopAttackCoroutine()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        isAttacking = false;

        if (animator != null)
        {
            animator.SetBool(isPunchingParam, false);
        }
    }

    /// <summary>
    /// Coroutine that plays the punch animation, deals damage to the player,
    /// returns to idle, and waits for attackCooldown seconds between attacks.
    /// </summary>
    private IEnumerator AttackRoutine(bool waitBeforeFirstAttack)
    {
        // If recovering from being hurt, wait the full cooldown first (timer was reset)
        if (waitBeforeFirstAttack)
        {
            yield return new WaitForSeconds(attackCooldown);
        }

        while (isPlayerInRange && !isHurt && !isDying && (health == null || !health.IsDead))
        {
            // Stop attacking if the game is already over
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                break;
            }

            // Wait until the enemy has lined up vertically with the player before swinging
            if (!IsVerticallyAlignedWithPlayer())
            {
                yield return null;
                continue;
            }

            FacePlayer();

            // Start punch animation
            isAttacking = true;
            if (animator != null)
            {
                animator.SetBool(isPunchingParam, true);
            }

            // Wait one frame so the Animator enters the punch state before checking completion
            yield return null;

            while (animator != null && !UtilityFunctions.IsAnimationFinished(animator, punchStateName))
            {
                yield return null;
            }

            // Deal damage if the player is still in range, vertically aligned, and alive when the punch completes
            if (isPlayerInRange && IsVerticallyAlignedWithPlayer() && playerHealth != null && !playerHealth.IsDead)
            {
                playerHealth.TakeDamage(attackDamage);
            }

            // Return to idle animation while waiting for the next attack
            isAttacking = false;
            if (animator != null)
            {
                animator.SetBool(isPunchingParam, false);
            }

            // Wait 2 seconds (attackCooldown) between attacks
            yield return new WaitForSeconds(attackCooldown);
        }

        attackCoroutine = null;
    }

    /// <summary>
    /// Starts (or restarts) the hurt animation coroutine.
    /// </summary>
    private void StartHurtSequence()
    {
        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
        }

        hurtCoroutine = StartCoroutine(HurtRoutine());
    }

    /// <summary>
    /// Plays the hurt animation until completion, then resumes idle/attacking if player is in range.
    /// </summary>
    private IEnumerator HurtRoutine()
    {
        isHurt = true;

        if (animator != null)
        {
            animator.SetBool(isHurtParam, true);
        }

        // Wait one frame so the Animator transitions into the hurt state
        yield return null;

        while (animator != null && !UtilityFunctions.IsAnimationFinished(animator, hurtStateName))
        {
            yield return null;
        }

        // Hurt finished -> return to idle
        if (animator != null)
        {
            animator.SetBool(isHurtParam, false);
        }

        isHurt = false;
        hurtCoroutine = null;

        // If player is still in range, restart attack coroutine with a reset cooldown timer
        if (isPlayerInRange && !isDying && (GameManager.Instance == null || !GameManager.Instance.IsGameOver))
        {
            StartAttackCoroutine(waitBeforeFirstAttack: true);
        }
    }

    /// <summary>
    /// Stops all combat coroutines and starts the death animation sequence.
    /// </summary>
    private void StartDeathSequence()
    {
        isDying = true;
        isHurt = false;
        isPlayerInRange = false;

        StopAttackCoroutine();

        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
            hurtCoroutine = null;
        }

        // Disable collision so the dead enemy stays on the ground without blocking the player
        if (bodyCollider != null)
        {
            bodyCollider.enabled = false;
        }

        StartCoroutine(DeathRoutine());
    }

    /// <summary>
    /// Plays the die animation, keeps the enemy on the ground,
    /// and optionally runs the 1-second blink-and-disappear bonus effect.
    /// </summary>
    private IEnumerator DeathRoutine()
    {
        if (animator != null)
        {
            animator.SetBool(isHurtParam, false);
            animator.SetBool(isPunchingParam, false);
            animator.SetBool(isDeadParam, true);
        }

        // Wait one frame for the Animator to enter the die state
        yield return null;

        // Wait until the die animation finishes
        while (animator != null && !UtilityFunctions.IsAnimationFinished(animator, dieStateName))
        {
            yield return null;
        }

        // Bonus (5%): Blink a few times for 1 second and then disappear
        if (enableDeathBlinkBonus && spriteRenderer != null)
        {
            yield return StartCoroutine(BlinkAndDisappearRoutine());
        }
    }

    /// <summary>
    /// Blinks the enemy sprite on and off for deathBlinkDuration seconds, then destroys the GameObject.
    /// </summary>
    private IEnumerator BlinkAndDisappearRoutine()
    {
        float elapsed = 0f;

        while (elapsed < deathBlinkDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(deathBlinkInterval);
            elapsed += deathBlinkInterval;
        }

        spriteRenderer.enabled = false;
        Destroy(gameObject);
    }
}
