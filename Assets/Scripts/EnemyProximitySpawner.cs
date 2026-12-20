using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public sealed class EnemyProximitySpawner : MonoBehaviour
{
    [SerializeField] private EnemyController scuttlerPrefab;
    [SerializeField, Min(0.1f)] private float detectionRange = 5f;
    [SerializeField] private float spawnVerticalOffset = -0.5f;
    [SerializeField, Min(0f)] private float chaseSpeed = 3.2f;

    private sealed class SpawnSite
    {
        public Vector3 position;
        public bool spawned;
    }

    private readonly List<SpawnSite> spawnSites = new List<SpawnSite>();
    private Tilemap markerTilemap;
    private ContraPlayerController player;

    private void Awake()
    {
        markerTilemap = GetComponent<Tilemap>();
        BuildSpawnSites();
    }

    private void Start()
    {
        player = FindFirstObjectByType<ContraPlayerController>();
    }

    private void Update()
    {
        if (player == null)
            player = FindFirstObjectByType<ContraPlayerController>();
        if (player == null || scuttlerPrefab == null) return;

        float detectionRangeSquared = detectionRange * detectionRange;
        Vector2 playerPosition = player.transform.position;
        foreach (SpawnSite site in spawnSites)
        {
            if (site.spawned || ((Vector2)site.position - playerPosition).sqrMagnitude > detectionRangeSquared)
                continue;

            EnemyController scuttler = Instantiate(scuttlerPrefab, site.position, Quaternion.identity);
            scuttler.ChasePlayer(player, chaseSpeed);
            site.spawned = true;
        }
    }

    private void BuildSpawnSites()
    {
        if (markerTilemap == null) return;

        HashSet<Vector3Int> unvisited = new HashSet<Vector3Int>();
        foreach (Vector3Int cell in markerTilemap.cellBounds.allPositionsWithin)
        {
            if (markerTilemap.HasTile(cell))
                unvisited.Add(cell);
        }

        Vector3Int[] neighbours =
        {
            Vector3Int.right,
            Vector3Int.left,
            Vector3Int.up,
            Vector3Int.down
        };

        Queue<Vector3Int> cellsToVisit = new Queue<Vector3Int>();
        while (unvisited.Count > 0)
        {
            Vector3Int firstCell = default;
            foreach (Vector3Int cell in unvisited)
            {
                firstCell = cell;
                break;
            }

            Vector3Int lowestCell = firstCell;
            unvisited.Remove(firstCell);
            cellsToVisit.Enqueue(firstCell);

            while (cellsToVisit.Count > 0)
            {
                Vector3Int currentCell = cellsToVisit.Dequeue();
                if (currentCell.y < lowestCell.y ||
                    (currentCell.y == lowestCell.y && currentCell.x < lowestCell.x))
                    lowestCell = currentCell;

                foreach (Vector3Int neighbour in neighbours)
                {
                    Vector3Int connectedCell = currentCell + neighbour;
                    if (!unvisited.Remove(connectedCell)) continue;
                    cellsToVisit.Enqueue(connectedCell);
                }
            }

            Vector3 spawnPosition = markerTilemap.GetCellCenterWorld(lowestCell);
            spawnPosition.y += spawnVerticalOffset;
            spawnSites.Add(new SpawnSite { position = spawnPosition });
        }
    }
}
