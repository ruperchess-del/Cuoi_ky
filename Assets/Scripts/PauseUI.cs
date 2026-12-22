using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button returnButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button menuButton;

    private bool paused;
    private FinishDoorController finishDoor;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (returnButton != null)
            returnButton.onClick.AddListener(ResumeGame);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetMap);

        if (menuButton != null)
            menuButton.onClick.AddListener(ReturnToMenu);
    }

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        finishDoor = FindFirstObjectByType<FinishDoorController>();
    }

    private void Update()
    {
        if (playerHealth != null && playerHealth.IsGameOver)
            return;

        if (finishDoor != null && finishDoor.IsCompleted)
            return;

        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (paused)
            ResumeGame();
        else
            PauseGame();
    }

    private void OnDestroy()
    {
        if (returnButton != null)
            returnButton.onClick.RemoveListener(ResumeGame);

        if (resetButton != null)
            resetButton.onClick.RemoveListener(ResetMap);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(ReturnToMenu);
    }

    private void PauseGame()
    {
        paused = true;
        if (pausePanel != null)
            pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void ResumeGame()
    {
        paused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void ResetMap()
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
