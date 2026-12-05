using TMPro;
using UnityEngine;

/// <summary>
/// Singleton GameManager responsible for tracking win/lose conditions
/// and displaying the centered end-of-game UI message ("You Won" / "You Lose").
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TMP_Text resultText;

    [Header("Messages")]
    [SerializeField] private string winMessage = "You Won";
    [SerializeField] private string loseMessage = "You Lose";

    [Header("Tags")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string enemyTag = "Enemy";

    /// <summary>
    /// Returns true once either the player or the enemy has been defeated.
    /// </summary>
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        // Singleton setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        IsGameOver = false;

        // Hide the result message at the start of the game
        if (resultText != null)
        {
            resultText.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[GameManager] Result Text (TMP_Text) is not assigned in the Inspector.", this);
        }
    }

    /// <summary>
    /// Called by the shared Health component whenever a character's health reaches 0.
    /// </summary>
    public void OnCharacterDied(GameObject deadCharacter)
    {
        if (IsGameOver || deadCharacter == null)
        {
            return;
        }

        if (deadCharacter.CompareTag(enemyTag))
        {
            ShowResult(winMessage);
        }
        else if (deadCharacter.CompareTag(playerTag))
        {
            ShowResult(loseMessage);
        }
    }

    /// <summary>
    /// Marks the game as over and displays the given message on screen.
    /// </summary>
    private void ShowResult(string message)
    {
        IsGameOver = true;

        if (resultText != null)
        {
            resultText.text = message;
            resultText.gameObject.SetActive(true);
        }

        Debug.Log($"Game Over: {message}");
    }
}
