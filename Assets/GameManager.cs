using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // 1. Add TextMeshPro namespace

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private GameObject _gameOverCanvas;
    [SerializeField] private TextMeshProUGUI _healthText; // 2. Drag your UI text here

    private static int deathCount = 0;
    private int maxLives = 3;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        Time.timeScale = 1f;
        UpdateHealthUI(); // 3. Show starting lives when scene loads
    }

    public void GameOver()
    {
        deathCount++;
        UpdateHealthUI(); // 4. Update UI when player dies

        if (deathCount >= maxLives)
        {
            deathCount = 0;
            Time.timeScale = 1f;
            SceneManager.LoadScene("WhirlPool"); // Change to your target scene
            return;
        }

        _gameOverCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    private void UpdateHealthUI()
    {
        if (_healthText != null)
        {
            int livesLeft = maxLives - deathCount;
            _healthText.text = "Lives: " + livesLeft;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}