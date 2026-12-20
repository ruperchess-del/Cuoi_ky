using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class CoinPickup : MonoBehaviour
{
    private static Sprite coinSprite;

    private Transform visualTransform;
    private Quaternion startVisualRotation;

    public static void Drop(Vector3 position)
    {
        if (coinSprite == null)
            coinSprite = Resources.Load<Sprite>("UI/coin");

        if (coinSprite == null)
        {
            Debug.LogError("Coin sprite is missing. Expected Assets/Resources/UI/coin.png.");
            return;
        }

        GameObject coin = new GameObject("Dropped Coin");
        coin.transform.position = position + Vector3.up * 0.35f;
        coin.transform.localScale = Vector3.one * 0.65f;

        GameObject visual = new GameObject("Coin Visual");
        visual.transform.SetParent(coin.transform, false);

        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = coinSprite;
        renderer.sortingOrder = 15;

        Rigidbody2D body = coin.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 1.25f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;

        CircleCollider2D groundCollider = coin.AddComponent<CircleCollider2D>();
        groundCollider.radius = 0.3f;

        CircleCollider2D pickupTrigger = coin.AddComponent<CircleCollider2D>();
        pickupTrigger.isTrigger = true;
        pickupTrigger.radius = 0.48f;

        coin.AddComponent<CoinPickup>();
    }

    private void Start()
    {
        visualTransform = transform.Find("Coin Visual");
        if (visualTransform != null)
            startVisualRotation = visualTransform.localRotation;
        Destroy(gameObject, 25f);
    }

    private void Update()
    {
        if (visualTransform != null)
            visualTransform.localRotation = startVisualRotation *
                                             Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 2f) * 12f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<ContraPlayerController>() == null)
            return;

        CoinWallet.AddCoin();
        Destroy(gameObject);
    }
}
