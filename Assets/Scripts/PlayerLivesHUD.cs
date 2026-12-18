using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLivesHUD : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image heartImage;
    [SerializeField] private TMP_Text livesText;
    [SerializeField, Min(1)] private int blinkCount = 6;
    [SerializeField, Min(0.02f)] private float blinkInterval = 0.09f;

    private Coroutine blinkCoroutine;
    private Vector3 heartOriginalScale;

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogWarning("PlayerLivesHUD could not find PlayerHealth in the scene.", this);
            return;
        }

        heartOriginalScale = heartImage != null ? heartImage.transform.localScale : Vector3.one;
        playerHealth.LivesChanged += UpdateLives;
        playerHealth.LifeLost += BlinkHeart;
        UpdateLives(playerHealth.LivesRemaining);
    }

    private void OnDestroy()
    {
        if (playerHealth == null) return;

        playerHealth.LivesChanged -= UpdateLives;
        playerHealth.LifeLost -= BlinkHeart;
    }

    private void UpdateLives(int lives)
    {
        if (livesText != null)
            livesText.text = "x " + lives;
    }

    private void BlinkHeart()
    {
        if (heartImage == null) return;

        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        blinkCoroutine = StartCoroutine(BlinkRoutine());
    }

    private IEnumerator BlinkRoutine()
    {
        for (int i = 0; i < blinkCount; i++)
        {
            heartImage.enabled = i % 2 == 0;
            heartImage.transform.localScale = heartOriginalScale * (i % 2 == 0 ? 1.2f : 1f);
            yield return new WaitForSecondsRealtime(blinkInterval);
        }

        heartImage.enabled = true;
        heartImage.transform.localScale = heartOriginalScale;
        blinkCoroutine = null;
    }
}
