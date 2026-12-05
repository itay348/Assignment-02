using UnityEngine;

/// <summary>
/// Attached to the Player's punch hitbox child GameObject.
/// Its Collider2D (set as IsTrigger) is enabled/disabled via the Player's Punch animation.
/// Deals damage once per punch when colliding with an Enemy.
/// </summary>
public class PunchHitbox : MonoBehaviour
{
    [Header("Hitbox Settings")]
    [SerializeField] private int damage = 50;
    [SerializeField] private string enemyTag = "Enemy";

    // Prevents a single punch animation from damaging the same enemy multiple times
    private bool hasHitThisPunch = false;

    private void OnValidate()
    {
        if (damage < 0)
        {
            damage = 0;
        }
    }

    private void OnEnable()
    {
        // Reset hit state if the animation toggles the GameObject active state
        hasHitThisPunch = false;
    }

    /// <summary>
    /// Resets the hit flag at the start of a new punch (needed when the animation toggles Collider2D.enabled).
    /// </summary>
    public void ResetHit()
    {
        hasHitThisPunch = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHitThisPunch || other == null)
        {
            return;
        }

        // Ignore trigger colliders (such as the enemy's attack detection range)
        if (other.isTrigger)
        {
            return;
        }

        if (!other.CompareTag(enemyTag))
        {
            return;
        }

        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
        {
            hasHitThisPunch = true;
            enemy.TakeHit(damage);
            return;
        }

        // Fallback in case the target has a Health component without EnemyController
        Health targetHealth = other.GetComponent<Health>();
        if (targetHealth != null)
        {
            hasHitThisPunch = true;
            targetHealth.TakeDamage(damage);
        }
    }
}
