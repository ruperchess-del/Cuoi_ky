using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text coinsCollectedText;
    [SerializeField] private Button againButton;
    [SerializeField] private Button returnButton;

    private PlayerController playerController;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (againButton != null)
            againButton.onClick.AddListener(PlayAgain);

        if (returnButton != null)
            returnButton.onClick.AddListener(ReturnToMenu);
    }

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogWarning("GameOverUI could not find PlayerHealth in the scene.", this);
            return;
        }

        playerController = playerHealth.GetComponent<PlayerController>();
        playerHealth.GameOver += ShowGameOver;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.GameOver -= ShowGameOver;

        if (againButton != null)
            againButton.onClick.RemoveListener(PlayAgain);

        if (returnButton != null)
            returnButton.onClick.RemoveListener(ReturnToMenu);
    }

    private void ShowGameOver()
    {
        if (coinsCollectedText != null)
            coinsCollectedText.text = "x " + CoinWallet.MapCoins;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (playerController != null)
            playerController.enabled = false;

        Time.timeScale = 0f;
    }

    private void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
