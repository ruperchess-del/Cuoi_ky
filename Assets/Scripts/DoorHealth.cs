using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Collider2D))]
public class DoorHealth : MonoBehaviour
{
    [Min(1)] public int hitsToOpen = 5;
    private int hits;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<BulletController>() == null) return;

        hits++;
        Destroy(other.gameObject);

        if (hits >= hitsToOpen)
        {
            ClearBlockingTiles();
            Destroy(gameObject);
        }
    }

    private void ClearBlockingTiles()
    {
        Bounds opening = GetComponent<Collider2D>().bounds;
        opening.Expand(new Vector3(-0.08f, -0.12f, 0f));

        foreach (TilemapCollider2D tileCollider in FindObjectsByType<TilemapCollider2D>(FindObjectsSortMode.None))
        {
            Tilemap tilemap = tileCollider.GetComponent<Tilemap>();
            if (tilemap == null) continue;

            Vector3Int min = tilemap.WorldToCell(opening.min);
            Vector3Int max = tilemap.WorldToCell(opening.max);
            for (int x = min.x; x <= max.x; x++)
            for (int y = min.y; y <= max.y; y++)
                tilemap.SetTile(new Vector3Int(x, y, 0), null);
        }
    }
}