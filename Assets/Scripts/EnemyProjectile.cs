using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 7f;
    public float lifeTime = 4f;

    private Rigidbody2D body;
    private Camera mainCamera;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null) return;

        Vector3 viewportPosition = mainCamera.WorldToViewportPoint(transform.position);
        if (viewportPosition.z < mainCamera.nearClipPlane || viewportPosition.z > mainCamera.farClipPlane ||
            viewportPosition.x < 0f || viewportPosition.x > 1f ||
            viewportPosition.y < 0f || viewportPosition.y > 1f)
            Destroy(gameObject);
    }

    public void Initialize(Vector2 direction, float projectileSpeed)
    {
        if (direction.sqrMagnitude < 0.001f) direction = Vector2.left;
        direction.Normalize();

        if (body == null) body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.linearVelocity = direction * projectileSpeed;
        transform.right = direction;
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<EnemyController>() != null) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null)
            health.TakeDamage();

        if (other.gameObject.layer == LayerMask.NameToLayer("Ground") || health != null ||
            other.attachedRigidbody == null)
            Destroy(gameObject);
    }
}
