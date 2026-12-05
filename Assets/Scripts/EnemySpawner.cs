using UnityEngine;

/// <summary>
/// Spawns one randomly selected enemy type (Normal or Strong Prefab Variant)
/// at a scene-defined spawn point when the game starts.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform spawnPoint;

    private void Start()
    {
        SpawnRandomEnemy();
    }

    /// <summary>
    /// Selects a random enemy prefab from enemyPrefabs and instantiates it at spawnPoint.
    /// </summary>
    private void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError($"[{gameObject.name}] No enemy prefabs assigned to EnemySpawner!", this);
            return;
        }

        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject selectedPrefab = enemyPrefabs[randomIndex];

        if (selectedPrefab == null)
        {
            Debug.LogError($"[{gameObject.name}] Enemy prefab at index {randomIndex} is null!", this);
            return;
        }

        Vector3 targetPosition = spawnPoint != null ? spawnPoint.position : transform.position;
        if (spawnPoint == null)
        {
            Debug.LogWarning($"[{gameObject.name}] SpawnPoint is not assigned. Using spawner's own position.", this);
        }

        Instantiate(selectedPrefab, targetPosition, Quaternion.identity);
    }
}
