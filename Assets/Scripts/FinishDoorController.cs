using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinishDoorController : MonoBehaviour
{
    [SerializeField] private GameObject completionPanel;
    [SerializeField] private TMP_Text coinsCollectedText;
    [SerializeField] private TMP_Text livesRemainingText;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button againButton;
    [SerializeField] private Button menuButton;

    private bool completed;

    public bool IsCompleted => completed;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (completionPanel != null)
            completionPanel.SetActive(false);

        if (continueButton != null)
            continueButton.onClick.AddListener(ContinueToMapSelect);

        if (againButton != null)
            againButton.onClick.AddListener(PlayAgain);

        if (menuButton != null)
            menuButton.onClick.AddListener(ReturnToMenu);
    }

    private void OnDestroy()
    {
        if (continueButton != null)
            continueButton.onClick.RemoveListener(ContinueToMapSelect);

        if (againButton != null)
            againButton.onClick.RemoveListener(PlayAgain);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(ReturnToMenu);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (completed) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || player.IsGameOver) return;

        completed = true;
        if (coinsCollectedText != null)
            coinsCollectedText.text = "x " + CoinWallet.MapCoins;
        if (livesRemainingText != null)
            livesRemainingText.text = "x " + player.LivesRemaining;
        if (completionPanel != null)
            completionPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void ContinueToMapSelect()
    {
        Time.timeScale = 1f;
        MainMenuController.ShowStageSelectOnNextLoad();
        SceneManager.LoadScene("MainMenu");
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
