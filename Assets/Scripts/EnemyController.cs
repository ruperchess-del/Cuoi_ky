using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public class EnemyController : MonoBehaviour
{
    private sealed class SentryVisualSet
    {
        public Sprite body;
        public Sprite gun;
        public Vector2 gunAnchor;
    }

    public enum EnemyKind
    {
        Patroller,
        Raider,
        Sentry,
        Scuttler
    }

    public EnemyKind kind = EnemyKind.Patroller;
    public float moveSpeed = 1.5f;
    public float patrolDistance = 4.5f;
    public float detectionRange = 9f;
    public float fireInterval = 1.7f;
    public float projectileSpeed = 7f;
    public float raiderProjectileHeight = 0.4f;
    [Min(1)] public int projectileDamage = 1;
    [Min(1)] public int contactDamage = 1;
    [Min(1f)] public float projectileRangeMultiplier = 1f;
    public Sprite projectileSprite;
    [Min(1)] public int hitPoints = 2;

    [SerializeField] private float walkFramesPerSecond = 9f;
    [SerializeField] private float sentryGunTurnSpeed = 540f;

    private static readonly Dictionary<Sprite, SentryVisualSet> SentryVisualCache =
        new Dictionary<Sprite, SentryVisualSet>();

    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private SpriteRenderer spriteRenderer;
    private Transform visualRoot;
    private Transform sentryGunPivot;
    private Sprite[] walkFrames;
    private ContraPlayerController player;
    private float startX;
    private float nextShotTime;
    private float walkFrameTimer;
    private int walkFrameIndex;
    private int facing = -1;
    private int currentHitPoints;
    private bool chasePlayer;
    private bool dead;

    private void Awake()
    {
        currentHitPoints = Mathf.Max(1, hitPoints);
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        SpriteRenderer rootRenderer = GetComponent<SpriteRenderer>();
        Sprite sourceSprite = rootRenderer.sprite;
        startX = transform.position.x;

        if (kind == EnemyKind.Sentry)
        {
            // Keep the root renderer enabled for Sentry. Its body is stationary; only
            // the extracted gun needs a child transform that can rotate independently.
            spriteRenderer = rootRenderer;
            visualRoot = transform;
            facing = 1;
            body.gravityScale = 0f;
            body.constraints |= RigidbodyConstraints2D.FreezePositionY;
            SetupSentryGun(sourceSprite);
        }
        else
        {
            spriteRenderer = CreateVisualRenderer(rootRenderer);
            LoadWalkAnimation();
        }
    }

    private void Start()
    {
        player = FindFirstObjectByType<ContraPlayerController>();
        nextShotTime = Time.time + 0.75f;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (dead) return;

        if (kind == EnemyKind.Sentry)
        {
            UpdateSentry();
            return;
        }

        UpdateWalker();
    }

    public void TakeDamage(int damage)
    {
        if (dead) return;

        currentHitPoints -= Mathf.Max(1, damage);
        if (currentHitPoints > 0) return;

        dead = true;
        CoinPickup.Drop(transform.position);
        Destroy(gameObject);
    }

    public void ChasePlayer(ContraPlayerController target, float chaseSpeed)
    {
        player = target;
        chasePlayer = target != null;
        moveSpeed = Mathf.Max(0f, chaseSpeed);

        if (target == null || spriteRenderer == null) return;

        facing = target.transform.position.x >= transform.position.x ? 1 : -1;
        spriteRenderer.flipX = facing < 0;
    }

    public void ApplyDifficultyMultipliers(float healthMultiplier, float rangeMultiplier, float damageMultiplier)
    {
        float healthScale = Mathf.Max(1f, healthMultiplier);
        float rangeScale = Mathf.Max(1f, rangeMultiplier);
        float damageScale = Mathf.Max(1f, damageMultiplier);

        hitPoints = Mathf.Max(1, Mathf.RoundToInt(hitPoints * healthScale));
        currentHitPoints = Mathf.Max(1, Mathf.RoundToInt(currentHitPoints * healthScale));
        detectionRange *= rangeScale;
        projectileRangeMultiplier *= rangeScale;
        projectileDamage = Mathf.Max(1, Mathf.RoundToInt(projectileDamage * damageScale));
        contactDamage = Mathf.Max(1, Mathf.RoundToInt(contactDamage * damageScale));
    }

    private void UpdateWalker()
    {
        if (kind == EnemyKind.Scuttler && chasePlayer && player != null)
        {
            float horizontalDistance = player.transform.position.x - transform.position.x;
            if (Mathf.Abs(horizontalDistance) > 0.05f)
                facing = horizontalDistance > 0f ? 1 : -1;

            body.linearVelocity = new Vector2(
                Mathf.Abs(horizontalDistance) > 0.05f ? facing * Mathf.Abs(moveSpeed) : 0f,
                body.linearVelocity.y);
            spriteRenderer.flipX = facing < 0;
            UpdateWalkAnimation();
            return;
        }

        float patrolRadius = Mathf.Max(0f, patrolDistance);
        if (transform.position.x <= startX - patrolRadius)
        {
            facing = 1;
        }
        else if (transform.position.x >= startX + patrolRadius)
        {
            facing = -1;
        }

        body.linearVelocity = new Vector2(facing * Mathf.Abs(moveSpeed), body.linearVelocity.y);
        spriteRenderer.flipX = facing < 0;
        if (kind == EnemyKind.Raider)
            UpdateRaiderShooting();
        UpdateWalkAnimation();
    }

    private void UpdateRaiderShooting()
    {
        if (player == null) return;

        Vector2 toPlayer = player.transform.position - transform.position;
        if (Mathf.Abs(toPlayer.x) > detectionRange) return;

        int shotDirection = Mathf.Abs(toPlayer.x) > 0.05f
            ? (toPlayer.x > 0f ? 1 : -1)
            : facing;
        spriteRenderer.flipX = shotDirection < 0;

        if (Time.time >= nextShotTime)
        {
            Vector2 muzzlePosition = (Vector2)transform.position +
                                     new Vector2(shotDirection * 0.62f, raiderProjectileHeight);
            FireProjectile(muzzlePosition, Vector2.right * shotDirection);
        }
    }

    private void UpdateSentry()
    {
        body.linearVelocity = Vector2.zero;
        if (player == null)
        {
            UpdateSentryGun(Vector2.zero, false);
            return;
        }

        Vector2 toPlayer = player.transform.position - transform.position;
        bool playerInRange = Mathf.Abs(toPlayer.x) <= detectionRange;

        if (playerInRange)
            facing = toPlayer.x >= 0f ? 1 : -1;

        spriteRenderer.flipX = facing < 0;
        UpdateSentryGun(toPlayer, playerInRange);

        if (!playerInRange) return;

        if (Time.time >= nextShotTime)
        {
            Vector2 muzzlePosition = GetSentryMuzzlePosition();
            FireAtPlayer((Vector2)player.transform.position - muzzlePosition);
        }
    }

    private void FireAtPlayer(Vector2 direction)
    {
        FireProjectile(GetSentryMuzzlePosition(), direction);
    }

    private void FireProjectile(Vector2 muzzlePosition, Vector2 direction)
    {
        nextShotTime = Time.time + fireInterval;
        if (projectileSprite == null || direction.sqrMagnitude < 0.001f) return;

        GameObject projectile = new GameObject("EnemyBolt");
        projectile.transform.position = muzzlePosition;

        SpriteRenderer projectileRenderer = projectile.AddComponent<SpriteRenderer>();
        projectileRenderer.sprite = projectileSprite;
        projectileRenderer.sortingOrder = 10;

        Rigidbody2D projectileBody = projectile.AddComponent<Rigidbody2D>();
        projectileBody.gravityScale = 0f;
        projectileBody.constraints = RigidbodyConstraints2D.FreezeRotation;

        CircleCollider2D projectileCollider = projectile.AddComponent<CircleCollider2D>();
        projectileCollider.isTrigger = true;

        EnemyProjectile controller = projectile.AddComponent<EnemyProjectile>();
        controller.Initialize(direction, projectileSpeed, projectileDamage, projectileRangeMultiplier);
    }

    private SpriteRenderer CreateVisualRenderer(SpriteRenderer source)
    {
        GameObject visualObject = new GameObject("Animated Visual");
        visualRoot = visualObject.transform;
        visualRoot.SetParent(transform, false);

        SpriteRenderer visualRenderer = visualObject.AddComponent<SpriteRenderer>();
        visualRenderer.sprite = source.sprite;
        visualRenderer.sharedMaterials = source.sharedMaterials;
        visualRenderer.color = source.color;
        visualRenderer.flipX = source.flipX;
        visualRenderer.flipY = source.flipY;
        visualRenderer.sortingLayerID = source.sortingLayerID;
        visualRenderer.sortingOrder = source.sortingOrder;
        visualRenderer.maskInteraction = source.maskInteraction;
        visualRenderer.spriteSortPoint = source.spriteSortPoint;
        visualRenderer.drawMode = source.drawMode;
        visualRenderer.size = source.size;
        visualRenderer.tileMode = source.tileMode;
        source.enabled = false;
        return visualRenderer;
    }

    private void LoadWalkAnimation()
    {
        string spriteSheetName = "Raider_Run";
        if (kind == EnemyKind.Patroller)
            spriteSheetName = "Mireling_Run";
        else if (kind == EnemyKind.Scuttler)
            spriteSheetName = "Scuttler_Run";

        walkFrames = Resources.LoadAll<Sprite>("Animations/" + spriteSheetName);
        Array.Sort(walkFrames, (left, right) => string.CompareOrdinal(left.name, right.name));

        if (walkFrames.Length > 0)
            spriteRenderer.sprite = walkFrames[0];
    }

    private void UpdateWalkAnimation()
    {
        if (walkFrames == null || walkFrames.Length < 2) return;

        if (Mathf.Abs(body.linearVelocity.x) < 0.05f)
        {
            walkFrameTimer = 0f;
            walkFrameIndex = 0;
            spriteRenderer.sprite = walkFrames[0];
            return;
        }

        walkFrameTimer += Time.deltaTime;
        float frameDuration = 1f / Mathf.Max(1f, walkFramesPerSecond);
        while (walkFrameTimer >= frameDuration)
        {
            walkFrameTimer -= frameDuration;
            walkFrameIndex = (walkFrameIndex + 1) % walkFrames.Length;
        }

        spriteRenderer.sprite = walkFrames[walkFrameIndex];
    }

    private void SetupSentryGun(Sprite sourceSprite)
    {
        if (sourceSprite == null) return;

        bool hasCachedVisuals = SentryVisualCache.TryGetValue(sourceSprite, out SentryVisualSet visualSet) &&
                                visualSet != null && visualSet.body != null && visualSet.gun != null;
        if (!hasCachedVisuals)
        {
            visualSet = BuildSentryVisualSet(sourceSprite);
            if (visualSet == null) return;
            SentryVisualCache[sourceSprite] = visualSet;
        }

        spriteRenderer.sprite = visualSet.body;

        Vector2 spriteOrigin = sourceSprite.rect.position + sourceSprite.pivot;
        Vector2 gunAnchorLocal = (visualSet.gunAnchor - spriteOrigin) / sourceSprite.pixelsPerUnit;
        GameObject gunObject = new GameObject("Rotating Gun");
        sentryGunPivot = gunObject.transform;
        sentryGunPivot.SetParent(visualRoot, false);
        sentryGunPivot.localPosition = new Vector3(gunAnchorLocal.x, gunAnchorLocal.y, 0f);

        SpriteRenderer gunRenderer = gunObject.AddComponent<SpriteRenderer>();
        gunRenderer.sprite = visualSet.gun;
        gunRenderer.sharedMaterials = spriteRenderer.sharedMaterials;
        gunRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
        gunRenderer.sortingOrder = spriteRenderer.sortingOrder + 1;
    }

    private static SentryVisualSet BuildSentryVisualSet(Sprite sourceSprite)
    {
        Texture2D sourceTexture = sourceSprite.texture;
        if (!sourceTexture.isReadable)
        {
            Debug.LogError("Sentry.png must have Read/Write enabled to animate its gun.", sourceSprite);
            return null;
        }

        int width = sourceTexture.width;
        int height = sourceTexture.height;
        int gunLeft = Mathf.Min(33, width - 1);
        int gunBottom = Mathf.Max(0, height - 1 - 17);
        int gunTop = Mathf.Min(height - 1, height - 1 - 12);
        Color32[] sourcePixels = sourceTexture.GetPixels32();
        Color32[] bodyPixels = (Color32[])sourcePixels.Clone();
        Color32[] gunPixels = new Color32[sourcePixels.Length];

        for (int y = gunBottom; y <= gunTop; y++)
        {
            for (int x = gunLeft; x < width; x++)
            {
                int pixelIndex = y * width + x;
                bodyPixels[pixelIndex] = new Color32(0, 0, 0, 0);
                gunPixels[pixelIndex] = sourcePixels[pixelIndex];
            }
        }

        Texture2D bodyTexture = CreatePixelTexture(width, height, bodyPixels, sourceTexture.filterMode, "Sentry Body");
        Texture2D gunTexture = CreatePixelTexture(width, height, gunPixels, sourceTexture.filterMode, "Sentry Gun");
        Vector2 bodyPivot = new Vector2(
            sourceSprite.pivot.x / sourceSprite.rect.width,
            sourceSprite.pivot.y / sourceSprite.rect.height);
        Sprite bodySprite = Sprite.Create(
            bodyTexture, sourceSprite.rect, bodyPivot, sourceSprite.pixelsPerUnit, 0, SpriteMeshType.FullRect);

        Vector2 gunAnchor = new Vector2(33f, height - 14.5f);
        Vector2 gunPivot = new Vector2(gunAnchor.x / width, gunAnchor.y / height);
        Sprite gunSprite = Sprite.Create(
            gunTexture, new Rect(0f, 0f, width, height), gunPivot,
            sourceSprite.pixelsPerUnit, 0, SpriteMeshType.FullRect);

        return new SentryVisualSet
        {
            body = bodySprite,
            gun = gunSprite,
            gunAnchor = gunAnchor
        };
    }

    private static Texture2D CreatePixelTexture(
        int width, int height, Color32[] pixels, FilterMode filterMode, string textureName)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            name = textureName,
            filterMode = filterMode,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(pixels);
        texture.Apply();
        return texture;
    }

    private void UpdateSentryGun(Vector2 toPlayer, bool aimAtPlayer)
    {
        if (sentryGunPivot == null) return;

        Vector3 anchor = sentryGunPivot.localPosition;
        anchor.x = Mathf.Abs(anchor.x) * facing;
        sentryGunPivot.localPosition = anchor;
        sentryGunPivot.localScale = new Vector3(facing, 1f, 1f);

        float targetAngle = 0f;
        if (aimAtPlayer)
        {
            float upwardAngle = Mathf.Atan2(toPlayer.y, Mathf.Abs(toPlayer.x)) * Mathf.Rad2Deg;
            targetAngle = Mathf.Clamp(upwardAngle * facing, -85f, 85f);
        }

        float angle = Mathf.MoveTowardsAngle(
            sentryGunPivot.localEulerAngles.z,
            targetAngle,
            sentryGunTurnSpeed * Time.deltaTime);
        sentryGunPivot.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private Vector2 GetSentryMuzzlePosition()
    {
        if (sentryGunPivot != null)
            return sentryGunPivot.TransformPoint(new Vector3(0.42f, -0.03f, 0f));

        return (Vector2)transform.position + new Vector2(facing * 0.68f, 0.42f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TurnAwayFromBlockingCollision(collision);

        if (collision.collider.GetComponent<ContraPlayerController>() == null) return;

        PlayerHealth health = collision.collider.GetComponent<PlayerHealth>();
        if (health != null)
            health.TakeDamage(contactDamage);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TurnAwayFromBlockingCollision(collision);
    }

    private void TurnAwayFromBlockingCollision(Collision2D collision)
    {
        if (kind == EnemyKind.Sentry || bodyCollider == null) return;

        float centerX = bodyCollider.bounds.center.x;
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);
            if (Mathf.Abs(contact.normal.x) < 0.5f) continue;

            int directionAwayFromContact = contact.point.x >= centerX ? -1 : 1;
            if (facing == directionAwayFromContact) continue;

            facing = directionAwayFromContact;
            spriteRenderer.flipX = facing < 0;
            body.linearVelocity = new Vector2(facing * Mathf.Abs(moveSpeed), body.linearVelocity.y);
            return;
        }
    }
}
