using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

[RequireComponent(typeof(Tilemap), typeof(TilemapCollider2D))]
public sealed class SavePointCheckpoint : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float notificationDuration = 2f;

    private Tilemap tilemap;
    private readonly List<Vector3> checkpointPositions = new List<Vector3>();
    private GameObject notificationPanel;
    private Coroutine hideNotification;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        GetComponent<TilemapCollider2D>().isTrigger = true;
        BuildCheckpointPositions();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null) return;

        playerHealth.SetCheckpoint(GetCheckpointPosition(other.transform.position));
        ShowNotification();
    }

    private Vector3 GetCheckpointPosition(Vector3 playerPosition)
    {
        if (checkpointPositions.Count == 0) return transform.position;

        int nearestIndex = 0;
        float nearestDistance = float.PositiveInfinity;
        for (int i = 0; i < checkpointPositions.Count; i++)
        {
            float distance = (checkpointPositions[i] - playerPosition).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        return checkpointPositions[nearestIndex];
    }

    private void BuildCheckpointPositions()
    {
        if (tilemap == null) return;

        HashSet<Vector3Int> unvisited = new HashSet<Vector3Int>();
        foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
        {
            if (tilemap.HasTile(cell))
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
                    if (unvisited.Remove(connectedCell))
                        cellsToVisit.Enqueue(connectedCell);
                }
            }

            Vector3 checkpointPosition = tilemap.GetCellCenterWorld(lowestCell);
            checkpointPosition -= Vector3.up * tilemap.cellSize.y * 0.5f;
            checkpointPositions.Add(checkpointPosition);
        }
    }

    private void ShowNotification()
    {
        if (notificationPanel == null)
            CreateNotificationPanel();

        notificationPanel.SetActive(true);
        if (hideNotification != null)
            StopCoroutine(hideNotification);
        hideNotification = StartCoroutine(HideNotificationAfterDelay());
    }

    private void CreateNotificationPanel()
    {
        GameObject canvasObject = new GameObject("Save Point Notification", typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        notificationPanel = new GameObject("Save Point Banner", typeof(RectTransform), typeof(Image));
        notificationPanel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = notificationPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -48f);
        panelRect.sizeDelta = new Vector2(360f, 76f);

        Image background = notificationPanel.GetComponent<Image>();
        background.color = new Color(0.035f, 0.075f, 0.11f, 0.9f);
        background.raycastTarget = false;

        GameObject labelObject = new GameObject("Save Point Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(notificationPanel.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(12f, 4f);
        labelRect.offsetMax = new Vector2(-12f, -4f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.text = "save point";
        label.fontSize = 36f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color(1f, 0.84f, 0.38f, 1f);
        label.raycastTarget = false;

        notificationPanel.SetActive(false);
    }

    private IEnumerator HideNotificationAfterDelay()
    {
        yield return new WaitForSecondsRealtime(notificationDuration);
        if (notificationPanel != null)
            notificationPanel.SetActive(false);
        hideNotification = null;
    }
}
