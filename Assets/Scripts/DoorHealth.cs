using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DoorHealth : MonoBehaviour
{
    [Min(1)] public int hitsToOpen = 5;
    private int hits;
    private bool opened;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (opened) return;
        if (other.GetComponent<BulletController>() == null) return;

        hits++;
        Destroy(other.gameObject);

        if (hits >= hitsToOpen)
        {
            opened = true;
            Destroy(gameObject);
        }
    }
}
