using UnityEngine;

/// <summary>
/// Attached to a child GameObject of the Enemy with a Trigger Collider2D.
/// Detects when the Player enters or exits the Enemy's attack range using OnTriggerEnter2D / OnTriggerExit2D.
/// </summary>
public class EnemyAttackRange : MonoBehaviour
{
    [Header("Range Detection Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private EnemyController enemyController;

    private void Awake()
    {
        if (enemyController == null)
        {
            enemyController = GetComponentInParent<EnemyController>();
        }

        if (enemyController == null)
        {
            Debug.LogError($"[{gameObject.name}] Could not find EnemyController on parent!", this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null || other.isTrigger)
        {
            return;
        }

        if (other.CompareTag(playerTag) && enemyController != null)
        {
            enemyController.OnPlayerEnteredRange(other.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == null || other.isTrigger)
        {
            return;
        }

        if (other.CompareTag(playerTag) && enemyController != null)
        {
            enemyController.OnPlayerExitedRange();
        }
    }
}
