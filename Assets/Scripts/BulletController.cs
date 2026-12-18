using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BulletController : MonoBehaviour
{
    public float speed = 14f;
    public float lifeTime = 2f;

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

    public void Initialize(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f) direction = Vector2.right;
        direction.Normalize();

        if (body == null) body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.linearVelocity = direction * speed;
        transform.right = direction;

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyController enemy = other.GetComponentInParent<EnemyController>();
        if (enemy != null || other.gameObject.tag == "Enemy")
        {
            if (enemy != null)
                enemy.TakeDamage(WeaponUpgradeProgress.BulletDamage);
            else
            {
                CoinPickup.Drop(other.transform.position);
                Destroy(other.gameObject);
            }

            Destroy(gameObject);
            return;
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
            Destroy(gameObject);
    }
}
