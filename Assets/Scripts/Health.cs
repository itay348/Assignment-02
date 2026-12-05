using UnityEngine;

/// <summary>
/// Shared health component used by both the Player and Enemies.
/// Handles taking damage, clamping health at 0, logging health changes,
/// and notifying the GameManager when the character dies.
/// </summary>
public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    /// <summary>
    /// Returns the character's current health value.
    /// </summary>
    public int CurrentHealth => currentHealth;

    /// <summary>
    /// Returns true if the character's health has reached 0.
    /// </summary>
    public bool IsDead => currentHealth <= 0;

    private void OnValidate()
    {
        // Prevent invalid maxHealth values in the Inspector
        if (maxHealth < 1)
        {
            maxHealth = 1;
        }
    }

    private void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.LogWarning($"[{gameObject.name}] maxHealth must be greater than 0. Resetting to 100.", this);
            maxHealth = 100;
        }

        currentHealth = maxHealth;
    }

    /// <summary>
    /// Reduces health by the given damage amount, clamps it to a minimum of 0,
    /// logs the updated health, and notifies the GameManager upon death.
    /// </summary>
    public void TakeDamage(int damage)
    {
        // Ignore invalid damage values
        if (damage <= 0)
        {
            Debug.LogWarning($"[{gameObject.name}] Ignored non-positive damage value: {damage}", this);
            return;
        }

        // Do not apply further damage if already dead
        if (IsDead)
        {
            return;
        }

        // Subtract damage and ensure health never drops below 0
        currentHealth = Mathf.Max(0, currentHealth - damage);

        // Log the new health value whenever it changes
        Debug.Log($"{gameObject.name} health changed to: {currentHealth}");

        // Notify the GameManager if this character just died
        if (IsDead)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnCharacterDied(gameObject);
            }
            else
            {
                Debug.LogWarning("GameManager.Instance is missing in the scene.", this);
            }
        }
    }
}
