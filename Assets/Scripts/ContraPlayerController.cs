using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class ContraPlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 12f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.12f;
    public LayerMask groundLayer;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.2f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float moveInput;
    private int facing = 1;
    private float nextFireTime;
    private bool grounded;
    private bool crouching;
    private bool prone;
    private string currentState = "";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput > 0.01f) facing = 1;
        else if (moveInput < -0.01f) facing = -1;

        if (spriteRenderer != null)
            spriteRenderer.flipX = facing < 0;

        grounded = groundCheck != null &&
                   Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;

        crouching = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
        prone = Input.GetKey(KeyCode.LeftAlt);
        bool shooting = Input.GetMouseButton(0);
        bool aimingUp = Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W);

        if (grounded && Input.GetKeyDown(KeyCode.Space))
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (shooting && Time.time >= nextFireTime)
            Shoot(GetAimDirection(aimingUp, crouching));

        UpdateAnimation(shooting, aimingUp);
    }

    private void FixedUpdate()
    {
        float horizontal = (crouching || prone) ? 0f : moveInput;
        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
    }

    private Vector2 GetAimDirection(bool aimingUp, bool aimingDown)
    {
        if (aimingUp)
            return Mathf.Abs(moveInput) > 0.01f ? new Vector2(facing, 1f).normalized : Vector2.up;
        if (aimingDown && Mathf.Abs(moveInput) > 0.01f)
            return new Vector2(facing, -1f).normalized;
        return Vector2.right * facing;
    }

    private void Shoot(Vector2 direction)
    {
        if (bulletPrefab == null || firePoint == null) return;
        nextFireTime = Time.time + fireCooldown;
        GameObject bulletObject = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bulletObject.SendMessage("Initialize", direction, SendMessageOptions.DontRequireReceiver);
    }

    private void UpdateAnimation(bool shooting, bool aimingUp)
    {
        string target;
        if (!grounded)
            target = shooting ? "JumpShoot" : "Jump";
        else if (prone)
            target = shooting ? "ProneShoot" : "Prone";
        else if (crouching)
            target = shooting ? "CrouchShoot" : "Crouch";
        else if (aimingUp && shooting)
            target = Mathf.Abs(moveInput) > 0.01f ? "AimDiagUp" : "AimUp";
        else if (Mathf.Abs(moveInput) > 0.01f)
            target = shooting ? "RunShoot" : "Run";
        else
            target = shooting ? "Shoot" : "Idle";

        if (target == currentState) return;
        currentState = target;
        animator.Play(target, 0, 0f);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}


