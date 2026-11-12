using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BulletController : MonoBehaviour
{
    public float speed = 14f;
    public float lifeTime = 2f;

    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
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
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground") || other.gameObject.tag == "Enemy")
            Destroy(gameObject);

        if (other.gameObject.tag == "Enemy")
            Destroy(other.gameObject);
    }
}