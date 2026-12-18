using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class ContraPlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 12f;
    [Min(1)] public int maxJumps = 2;
    public Transform groundCheck;
    public float groundCheckRadius = 0.12f;
    public LayerMask groundLayer;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.2f;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Camera gameCamera;
    private float moveInput;
    private int facing = 1;
    private Vector2 aimDirection = Vector2.right;
    private float nextFireTime;
    private int jumpsRemaining;
    private bool grounded;
    private bool blockedByObstacle;
    private bool crouching;
    private bool prone;
    private string currentState = "";
    private readonly RaycastHit2D[] movementHits = new RaycastHit2D[8];
    private ContactFilter2D movementFilter;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameCamera = Camera.main;
        fireCooldown = WeaponUpgradeProgress.ApplyFireRate(fireCooldown);
        jumpsRemaining = Mathf.Max(1, maxJumps);

        movementFilter = new ContactFilter2D();
        movementFilter.SetLayerMask(Physics2D.AllLayers);
        movementFilter.useTriggers = false;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput > 0.01f) facing = 1;
        else if (moveInput < -0.01f) facing = -1;

        aimDirection = GetMouseAimDirection();
        if (aimDirection.x > 0.05f) facing = 1;
        else if (aimDirection.x < -0.05f) facing = -1;

        if (spriteRenderer != null)
            spriteRenderer.flipX = facing < 0;

        grounded = groundCheck != null &&
                   Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;

        if (grounded && rb.linearVelocity.y <= 0.01f)
            jumpsRemaining = Mathf.Max(1, maxJumps);

        crouching = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
        prone = Input.GetKey(KeyCode.LeftAlt);
        bool shooting = Input.GetMouseButton(0);
        UpdateFirePoint(aimDirection, shooting);

        if (Input.GetKeyDown(KeyCode.Space) && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            grounded = false;
        }

        if (shooting && Time.time >= nextFireTime)
            Shoot(aimDirection);

        UpdateAnimation(shooting, aimDirection);
    }

    private void FixedUpdate()
    {
        float horizontal = (crouching || prone) ? 0f : moveInput;
        blockedByObstacle = false;
        float horizontalVelocity = horizontal * moveSpeed;

        if (Mathf.Abs(horizontalVelocity) > 0.01f)
        {
            float direction = Mathf.Sign(horizontalVelocity);
            float allowedSpeed = GetAllowedHorizontalSpeed(direction, Mathf.Abs(horizontalVelocity));
            horizontalVelocity = direction * allowedSpeed;
            blockedByObstacle = allowedSpeed < 0.05f;
        }

        rb.linearVelocity = new Vector2(horizontalVelocity, rb.linearVelocity.y);
        if (Mathf.Abs(horizontalVelocity) > 0.01f)
            rb.WakeUp();
    }

    private float GetAllowedHorizontalSpeed(float direction, float requestedSpeed)
    {
        if (bodyCollider == null || requestedSpeed <= 0f) return requestedSpeed;

        Vector2 castDirection = Vector2.right * direction;
        float fixedStep = Mathf.Max(Time.fixedDeltaTime, 0.001f);
        float castDistance = requestedSpeed * fixedStep + 0.02f;
        int hitCount = bodyCollider.Cast(castDirection, movementFilter, movementHits, castDistance);

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D hit = movementHits[i];
            if (hit.collider != null && hit.normal.x * direction < -0.5f)
            {
                float clearDistance = Mathf.Max(0f, hit.distance - 0.005f);
                requestedSpeed = Mathf.Min(requestedSpeed, clearDistance / fixedStep);
            }
        }

        return requestedSpeed;
    }

    private Vector2 GetMouseAimDirection()
    {
        if (gameCamera == null)
            gameCamera = Camera.main;

        if (gameCamera == null)
            return Vector2.right * facing;

        Vector3 mouseScreen = Input.mousePosition;
        mouseScreen.z = transform.position.z - gameCamera.transform.position.z;
        Vector2 mouseWorld = gameCamera.ScreenToWorldPoint(mouseScreen);
        Vector2 aimOrigin = (Vector2)transform.position + Vector2.up * 0.4f;
        Vector2 direction = mouseWorld - aimOrigin;

        if (direction.sqrMagnitude <= 0.001f)
            return Vector2.right * facing;

        float angle = Mathf.Atan2(direction.y, Mathf.Abs(direction.x)) * Mathf.Rad2Deg;
        float horizontalDirection = Mathf.Abs(direction.x) > 0.001f
            ? Mathf.Sign(direction.x)
            : facing;

        if (angle >= 67.5f) return Vector2.up;
        if (angle >= 22.5f) return new Vector2(horizontalDirection, 1f).normalized;
        if (angle <= -22.5f) return new Vector2(horizontalDirection, -1f).normalized;
        return new Vector2(horizontalDirection, 0f);
    }

    private void UpdateFirePoint(Vector2 direction, bool shooting)
    {
        if (firePoint == null) return;

        float side = direction.x < -0.001f ? -1f : direction.x > 0.001f ? 1f : facing;
        string aimState = GetAimAnimation(direction);
        Vector2 muzzleOffset;

        if (aimState == "AimUp")
            muzzleOffset = new Vector2(side * 0.5f, 1.12f);
        else if (aimState == "AimDiagUp")
            muzzleOffset = new Vector2(side * 0.75f, 1.0f);
        else if (aimState == "AimDiagDown")
            muzzleOffset = new Vector2(side * 0.63f, 0.25f);
        else if (shooting && !grounded)
            muzzleOffset = new Vector2(side * 0.85f, 0.58f);
        else if (shooting && prone)
            muzzleOffset = new Vector2(side * 1.2f, -0.28f);
        else if (shooting && crouching)
            muzzleOffset = new Vector2(side * 0.94f, 0.25f);
        else if (shooting && Mathf.Abs(moveInput) > 0.01f)
            muzzleOffset = new Vector2(side * 0.88f, 0.58f);
        else
            muzzleOffset = new Vector2(side * 0.72f, 0.52f);

        firePoint.position = (Vector2)transform.position + muzzleOffset;
    }

    private void Shoot(Vector2 direction)
    {
        if (bulletPrefab == null || firePoint == null) return;
        nextFireTime = Time.time + fireCooldown;
        GameObject bulletObject = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bulletObject.SendMessage("Initialize", direction, SendMessageOptions.DontRequireReceiver);
    }

    private void UpdateAnimation(bool shooting, Vector2 direction)
    {
        string target;
        string aimState = GetAimAnimation(direction);
        if (!grounded)
            target = shooting ? (aimState == "Shoot" ? "JumpShoot" : aimState) : "Jump";
        else if (shooting && aimState != "Shoot")
            target = aimState;
        else if (prone)
            target = shooting ? "ProneShoot" : "Prone";
        else if (crouching)
            target = shooting ? "CrouchShoot" : "Crouch";
        else if (!blockedByObstacle && Mathf.Abs(moveInput) > 0.01f)
            target = shooting ? "RunShoot" : "Run";
        else
            target = shooting ? "Shoot" : "Idle";

        if (target == currentState) return;
        currentState = target;
        animator.Play(target, 0, 0f);
    }

    private string GetAimAnimation(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, Mathf.Abs(direction.x)) * Mathf.Rad2Deg;
        if (angle >= 67.5f) return "AimUp";
        if (angle >= 22.5f) return "AimDiagUp";
        if (angle <= -22.5f) return "AimDiagDown";
        return "Shoot";
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}


