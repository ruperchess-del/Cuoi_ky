using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class CoinPickup : MonoBehaviour
{
    private static Sprite coinSprite;

    private Vector3 startPosition;
    private Quaternion startRotation;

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

        SpriteRenderer renderer = coin.AddComponent<SpriteRenderer>();
        renderer.sprite = coinSprite;
        renderer.sortingOrder = 15;

        Rigidbody2D body = coin.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;

        CircleCollider2D pickupTrigger = coin.AddComponent<CircleCollider2D>();
        pickupTrigger.isTrigger = true;
        pickupTrigger.radius = 0.48f;

        coin.AddComponent<CoinPickup>();
    }

    private void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        Destroy(gameObject, 25f);
    }

    private void Update()
    {
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.08f);
        transform.rotation = startRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 2f) * 12f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<ContraPlayerController>() == null)
            return;

        CoinWallet.AddCoin();
        Destroy(gameObject);
    }
}
