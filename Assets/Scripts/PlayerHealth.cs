using System.Collections;
using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class PlayerHealth : MonoBehaviour
{
    [Min(1)] public int startingLives = 3;
    [Min(1)] public int hitsBeforeRespawn = 3;
    [Min(0.1f)] public float invulnerabilityTime = 1.25f;
    [Min(0f)] public float respawnDelay = 0.75f;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Vector3 spawnPosition;
    private float invulnerableUntil;
    private int hits;
    private int lives;
    private bool respawning;
    private bool gameOver;

    public int LivesRemaining => lives;
    public bool IsGameOver => gameOver;
    public event Action<int> LivesChanged;
    public event Action LifeLost;
    public event Action GameOver;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spawnPosition = transform.position;
        lives = Mathf.Max(1, startingLives + WeaponUpgradeProgress.ExtraLives);
    }

    public void SetCheckpoint(Vector3 checkpointPosition)
    {
        spawnPosition = checkpointPosition;
    }

    public void TakeDamage()
    {
        TakeDamage(1);
    }

    public void TakeDamage(int damageAmount)
    {
        if (respawning || gameOver || Time.time < invulnerableUntil) return;

        hits += Mathf.Max(1, damageAmount);
        invulnerableUntil = Time.time + invulnerabilityTime;
        StartCoroutine(FlashSprite());

        if (hits >= Mathf.Max(1, hitsBeforeRespawn))
            StartCoroutine(Respawn());
    }

    private IEnumerator FlashSprite()
    {
        while (Time.time < invulnerableUntil && !respawning)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.08f);
        }

        if (!respawning)
            spriteRenderer.enabled = true;
    }

    private IEnumerator Respawn()
    {
        respawning = true;
        if (lives > 0)
        {
            lives--;
            LivesChanged?.Invoke(lives);
            LifeLost?.Invoke();
        }

        if (lives <= 0)
        {
            gameOver = true;
            body.linearVelocity = Vector2.zero;
            spriteRenderer.enabled = false;
            GameOver?.Invoke();
            yield break;
        }

        spriteRenderer.enabled = false;
        body.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(respawnDelay);

        transform.position = spawnPosition;
        body.linearVelocity = Vector2.zero;
        hits = 0;
        invulnerableUntil = Time.time + invulnerabilityTime;
        spriteRenderer.enabled = true;
        respawning = false;
        StartCoroutine(FlashSprite());
    }
}
